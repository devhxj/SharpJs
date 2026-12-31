using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class SuspendedReceiverTests : SyntaxTest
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            var b = a;
            int r = b.Next(x);
            await Task.Yield();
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
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.N = x;
          await 0;
          const r = a.Next(x);
          await 0;
          return r * 10 + a.N | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(a);
            await Task.Yield();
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
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        function Call(b) {
          return EnsureNotNull(b).Next(2);
        }
        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.N = x;
          await 0;
          const r = Call(a);
          await 0;
          return r * 10 + a.N | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(ref a);
            await Task.Yield();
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
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        function Call(b) {
          return EnsureNotNull(b.get()).Next(2);
        }
        export async function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          let a = c;
          await 0;
          const r = Call(CreateReference(() => a, $v => {
            a = $v;
          }));
          await 0;
          return r * 10 + EnsureNotNull(a).N | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(in a);
            await Task.Yield();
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
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        function Call(b) {
          return EnsureNotNull(b.get()).Next(2);
        }
        export async function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          let a = c;
          await 0;
          const r = Call(CreateReference(() => a, $v => {
            a = $v;
          }));
          await 0;
          return r * 10 + EnsureNotNull(a).N | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            I b = a;
            int r = b.Next(1) * 10 + b.Next(2);
            await Task.Yield();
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
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.N = x;
          await 0;
          const r = a.$i$Example_Probe_2FI$Next(1) * 10 + a.$i$Example_Probe_2FI$Next(2) | 0;
          await 0;
          return r * 10 + a.N | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(a);
            await Task.Yield();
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
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        function Call(b) {
          return EnsureNotNull(b).$i$Example_Probe_2FI$Next(2);
        }
        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.N = x;
          await 0;
          const r = Call(a);
          await 0;
          return r * 10 + a.N | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(a);
            await Task.Yield();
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
            const value = this.N + v | 0;
            this.N = value;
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
        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.N = x;
          await 0;
          const r = Call(a);
          await 0;
          return r * 10 + a.N | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(ref a);
            await Task.Yield();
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
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        function Call(b) {
          return EnsureNotNull(b.get()).$i$Example_Probe_2FI$Next(2);
        }
        export async function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          let a = c;
          await 0;
          const r = Call(CreateReference(() => a, $v => {
            a = $v;
          }));
          await 0;
          return r * 10 + EnsureNotNull(a).N | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(in a);
            await Task.Yield();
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
            const value = this.N + v | 0;
            this.N = value;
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
        export async function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          let a = c;
          await 0;
          const r = Call(CreateReference(() => a, $v => {
            a = $v;
          }));
          await 0;
          return r * 10 + EnsureNotNull(a).N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassDelegate() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            Func<int, int> b = a.Next;
            int r = b(1) * 10 + b(2);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Next(v) {
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.N = x;
          await 0;
          const callback = CreateDelegate(a, ($t, ...$a) => EnsureNotNull($t).Next(...$a), "[Example]Probe/C::Next|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          const r = callback(1) * 10 + callback(2) | 0;
          await 0;
          return r * 10 + a.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassClosure() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            Func<int, int> b = v => a.Next(v);
            int r = b(1) * 10 + b(2);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure2_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass2_0", "System.Object"], Probe$Closure2_0.prototype, null);
          }
          a = null;
          $lambda$Run$0(v) {
            return EnsureNotNull(EnsureNotNull(this).a).Next(v);
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Next(v) {
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const value = new Probe$Closure2_0;
          const c = new C;
          c.N = x;
          value.a = c;
          await 0;
          const r = value.$lambda$Run$0(1) * 10 + value.$lambda$Run$0(2) | 0;
          await 0;
          return r * 10 + EnsureNotNull(value.a).N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassLocal() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int Call() => a.Next(x);
            int r = Call() + Call();
            await Task.Yield();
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
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          function Call() {
            return a.Next(x);
          }
          const a = new C;
          a.N = x;
          await 0;
          const r = Call() + Call() | 0;
          await 0;
          return r * 10 + a.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassForeach() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = 0;
            foreach (var b in new[]
            {
                a,
                a
            }

            )
                r += b.Next(1);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Next(v) {
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.N = x;
          await 0;
          let r = 0;
          const array = CreateArray(null, 2, "Probe/C", null);
          SetArrayElement(array, 0, a, false);
          SetArrayElement(array, 1, a, false);
          for (let i = 0; i < array.length; i++) {
            r = r + EnsureNotNull(GetArrayElement(array, i, false)).Next(1) | 0;
          }
          await 0;
          return r * 10 + a.N | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            object b = a;
            int r = ((C)b).Next(2);
            await Task.Yield();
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
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.N = x;
          await 0;
          const r = a.Next(2);
          await 0;
          return r * 10 + a.N | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            object b = a;
            int r = b is I item ? item.Next(x) : 0;
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Run$State2 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__2", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State2.prototype, Probe$Run$State2.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $local$a$2 = null;
          $local$r$3 = 0;
          $state = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State2;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$local$a$2 = $source.$local$a$2;
            $c.$local$r$3 = $source.$local$r$3;
            $c.$state = $source.$state;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let value3;
            let result;
            let result2;
            let merged;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1;
                    break $join0;
                  }
                  const c = new C;
                  const x2 = this.x;
                  c.N = x2 | 0;
                  this.$local$a$2 = c;
                  result2 = Yield();
                  result = GetAwaiter(result2);
                  if (!IsAwaiterCompleted(result)) {
                    this.$state = 0;
                    this.$awaiter1 = result;
                    AwaitAsync(CreateReference(() => this.$builder, $v => {
                      this.$builder = $v;
                    }), CreateReference(() => result, $v => {
                      result = $v;
                    }), this, $sm => $sm.MoveNext());
                    return;
                  }
                } else {
                  result = this.$awaiter1;
                  this.$awaiter1 = null;
                  this.$state = -1;
                }
                GetAwaiterResult(result);
                const a = this.$local$a$2;
                const reference = CreateReference(() => this, $v => {
                  Clone($v, this);
                });
                const i = IsInstance(a, "Probe/I");
                if (i === null || !(value3 = i, 1)) {
                  merged = 0;
                } else {
                  const x = this.x;
                  merged = EnsureNotNull(value3).$i$Example_Probe_2FI$Next(x);
                }
                reference.get().$local$r$3 = merged | 0;
                result2 = Yield();
                result = GetAwaiter(result2);
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              GetAwaiterResult(result);
              value2 = this.$local$r$3 * 10 + EnsureNotNull(this.$local$a$2).N | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2;
              this.$local$a$2 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2;
            this.$local$a$2 = null;
            SetAsyncResult(this.$builder, value2);
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Next(v) {
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        export function Run(x) {
          x |= 0;
          let value = new Probe$Run$State2;
          value.$builder = CreateAsyncBuilder();
          value.x = x;
          value.$state = -1;
          StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
            value.$builder = $v;
          }), value, $sm => $sm.MoveNext());
          return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassElement() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            C[] items = [a];
            int r = items[0].Next(2) * 10 + items[0].N;
            await Task.Yield();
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
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.N = x;
          await 0;
          const r = a.Next(2) * 10 + a.N | 0;
          await 0;
          return r * 10 + a.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassList() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            List<C> items = new()
            {
                a
            };
            int r = items[0].Next(2) * 10 + items[0].N;
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Next(v) {
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.N = x;
          await 0;
          const value = Create("System.Collections.Generic.List<Probe/C>", null);
          Add(value, a);
          const r = EnsureNotNull(GetItem(value, 0)).Next(2) * 10 + EnsureNotNull(GetItem(value, 0)).N | 0;
          await 0;
          return r * 10 + a.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassTuple() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            var b = (Item: a, Delta: 2);
            int r = b.Item.Next(b.Delta) * 10 + b.Item.N;
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Run$State2 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__2", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State2.prototype, Probe$Run$State2.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $local$a$2 = null;
          $local$r$3 = 0;
          $state = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State2;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$local$a$2 = $source.$local$a$2;
            $c.$local$r$3 = $source.$local$r$3;
            $c.$state = $source.$state;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            let result2;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1;
                    break $join0;
                  }
                  const c = new C;
                  const x = this.x;
                  c.N = x | 0;
                  this.$local$a$2 = c;
                  result2 = Yield();
                  result = GetAwaiter(result2);
                  if (!IsAwaiterCompleted(result)) {
                    this.$state = 0;
                    this.$awaiter1 = result;
                    AwaitAsync(CreateReference(() => this.$builder, $v => {
                      this.$builder = $v;
                    }), CreateReference(() => result, $v => {
                      result = $v;
                    }), this, $sm => $sm.MoveNext());
                    return;
                  }
                } else {
                  result = this.$awaiter1;
                  this.$awaiter1 = null;
                  this.$state = -1;
                }
                GetAwaiterResult(result);
                const a = this.$local$a$2;
                this.$local$r$3 = EnsureNotNull(a).Next(2) * 10 + EnsureNotNull(a).N | 0;
                result2 = Yield();
                result = GetAwaiter(result2);
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              GetAwaiterResult(result);
              value2 = this.$local$r$3 * 10 + EnsureNotNull(this.$local$a$2).N | 0;
            } catch ($caught) {
              const value3 = $caught;
              this.$state = -2;
              this.$local$a$2 = null;
              SetAsyncException(this.$builder, value3);
              return;
            }
            this.$state = -2;
            this.$local$a$2 = null;
            SetAsyncResult(this.$builder, value2);
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Next(v) {
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        export function Run(x) {
          x |= 0;
          let value = new Probe$Run$State2;
          value.$builder = CreateAsyncBuilder();
          value.x = x;
          value.$state = -1;
          StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
            value.$builder = $v;
          }), value, $sm => $sm.MoveNext());
          return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassIndexer() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = a[x++] += x;
            await Task.Yield();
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
          get_Item(i) {
            return this.N + i | 0;
          }
          set_Item(i, value) {
            this.N = value - i | 0;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.N = x;
          await 0;
          const value = x;
          x = value + 1 | 0;
          const value2 = a.get_Item(value) + x | 0;
          a.set_Item(value, value2);
          await 0;
          return value2 * 10 + a.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassProperty() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = a.N++ + ++a.N;
            await Task.Yield();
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
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.N = x;
          await 0;
          const n = a.N;
          a.N = n + 1 | 0;
          const value = a.N + 1 | 0;
          a.N = value;
          await 0;
          return (n + value) * 10 + a.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassArgumentOrder() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = a.Next(a.N++);
            await Task.Yield();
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
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.N = x;
          await 0;
          const n = a.N;
          a.N = n + 1 | 0;
          const r = a.Next(n);
          await 0;
          return r * 10 + a.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassReceiverReplacement() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = a.Next((a = new C { N = 7 }).N);
            await Task.Yield();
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
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.N = x;
          await 0;
          const c = new C;
          c.N = 7;
          const n = c.N;
          const r = a.Next(n);
          await 0;
          return r * 10 + c.N | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            dynamic b = a;
            int r = (int)b.Next(x);
            await Task.Yield();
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
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        DynamicRegisterMember(C.prototype, 1708, "Next", "Next", 1, null, ["System.Int32"], [1], "System.Int32", [["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"]], null, null, false);

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.N = x;
          await 0;
          const r = DynamicConvert(DynamicInvokeMember(a, "Next", null, null, [x], ["System.Int32"], null), "System.Int32", 16, 1, null);
          await 0;
          return r * 10 + a.N | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            var b = a;
            int r = b.Next(x);
            await Task.Yield();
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
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          let c2 = new C;
          c2.N = x;
          let a = Clone(c2);
          await 0;
          let c = Clone(a);
          const r = c.Next(x);
          await 0;
          return r * 10 + a.N | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(a);
            await Task.Yield();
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
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        function Call(b) {
          return b.Next(2);
        }
        export async function Run(x) {
          x |= 0;
          let c = new C;
          c.N = x;
          let a = Clone(c);
          await 0;
          const r = Call(Clone(a));
          await 0;
          return r * 10 + a.N | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(ref a);
            await Task.Yield();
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
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        function Call(b) {
          return b.get().Next(2);
        }
        export async function Run(x) {
          x |= 0;
          let c = new C;
          c.N = x;
          let a = Clone(c);
          await 0;
          const r = Call(CreateReference(() => a, $v => {
            a = Clone($v, a);
          }));
          await 0;
          return r * 10 + a.N | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(in a);
            await Task.Yield();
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
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        function Call(b) {
          let c = Clone(b.get());
          return c.Next(2);
        }
        export async function Run(x) {
          x |= 0;
          let c = new C;
          c.N = x;
          let a = Clone(c);
          await 0;
          const r = Call(CreateReference(() => a, $v => {
            a = Clone($v, a);
          }));
          await 0;
          return r * 10 + a.N | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            I b = a;
            int r = b.Next(1) * 10 + b.Next(2);
            await Task.Yield();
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
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        export async function Run(x) {
          x |= 0;
          let c = new C;
          c.N = x;
          let a = Clone(c);
          await 0;
          const value = Box("Probe/C", a, true);
          const r = value.$i$Example_Probe_2FI$Next(1) * 10 + value.$i$Example_Probe_2FI$Next(2) | 0;
          await 0;
          return r * 10 + a.N | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(a);
            await Task.Yield();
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
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        function Call(b) {
          return EnsureNotNull(b).$i$Example_Probe_2FI$Next(2);
        }
        export async function Run(x) {
          x |= 0;
          let c = new C;
          c.N = x;
          let a = Clone(c);
          await 0;
          const r = Call(Box("Probe/C", a, true));
          await 0;
          return r * 10 + a.N | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(a);
            await Task.Yield();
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
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        function Call(b) {
          return b.Next(2);
        }
        export async function Run(x) {
          x |= 0;
          let c = new C;
          c.N = x;
          let a = Clone(c);
          await 0;
          const r = Call(Clone(a));
          await 0;
          return r * 10 + a.N | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(ref a);
            await Task.Yield();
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
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        function Call(b) {
          return b.get().Next(2);
        }
        export async function Run(x) {
          x |= 0;
          let c = new C;
          c.N = x;
          let a = Clone(c);
          await 0;
          const r = Call(CreateReference(() => a, $v => {
            a = Clone($v, a);
          }));
          await 0;
          return r * 10 + a.N | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(in a);
            await Task.Yield();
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
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        function Call(b) {
          let c = Clone(b.get());
          return c.Next(2);
        }
        export async function Run(x) {
          x |= 0;
          let c = new C;
          c.N = x;
          let a = Clone(c);
          await 0;
          const r = Call(CreateReference(() => a, $v => {
            a = Clone($v, a);
          }));
          await 0;
          return r * 10 + a.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructDelegate() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            Func<int, int> b = a.Next;
            int r = b(1) * 10 + b(2);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, Clone, UnboxReference } from "./bcl/RuntimeModule.js";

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
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          let c = new C;
          c.N = x;
          let a = Clone(c);
          await 0;
          const callback = CreateDelegate(Box("Probe/C", a, true), ($t, $p1) => {
            const $v0 = UnboxReference($t, "Probe/C");
            return $v0.get().Next($p1);
          }, "[Example]Probe/C::Next|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          const r = callback(1) * 10 + callback(2) | 0;
          await 0;
          return r * 10 + a.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructClosure() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            Func<int, int> b = v => a.Next(v);
            int r = b(1) * 10 + b(2);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure2_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass2_0", "System.Object"], Probe$Closure2_0.prototype, null);
          }
          a = new C;
          $lambda$Run$0(v) {
            return EnsureNotNull(this).a.Next(v);
          }
        }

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
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const value = new Probe$Closure2_0;
          let c = new C;
          c.N = x;
          const value2 = Clone(c);
          value.a = Clone(value2, value.a);
          await 0;
          const r = value.$lambda$Run$0(1) * 10 + value.$lambda$Run$0(2) | 0;
          await 0;
          return r * 10 + value.a.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructLocal() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int Call() => a.Next(x);
            int r = Call() + Call();
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure2_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass2_0", "System.ValueType", "System.Object"], Probe$Closure2_0.prototype, Probe$Closure2_0.$copy);
          }
          a = new C;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure2_0;
            $c.a = Clone($source.a, $c.a);
            $c.x = $source.x;
            return $c;
          }
        }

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
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          function Call(arg0) {
            return arg0.get().a.Next(arg0.get().x);
          }
          let value = new Probe$Closure2_0;
          value.x = x;
          let c = new C;
          c.N = value.x | 0;
          value.a = Clone(c, value.a);
          await 0;
          const r = Call(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) + Call(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) | 0;
          await 0;
          return r * 10 + value.a.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructForeach() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = 0;
            foreach (var b in new[]
            {
                a,
                a
            }

            )
                r += b.Next(1);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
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
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          let copy = new C;
          let c = new C;
          c.N = x;
          let a = Clone(c);
          await 0;
          let r = 0;
          const array = CreateArray(null, 2, "Probe/C", () => new C);
          SetArrayElement(array, 0, a, true);
          SetArrayElement(array, 1, a, true);
          for (let i = 0; i < array.length; i++) {
            copy = Clone(GetArrayElement(array, i, false), copy);
            r = r + copy.Next(1) | 0;
          }
          await 0;
          return r * 10 + a.N | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            object b = a;
            int r = ((C)b).Next(2);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, Clone, UnboxAny } from "./bcl/RuntimeModule.js";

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
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          let c2 = new C;
          c2.N = x;
          let a = Clone(c2);
          await 0;
          let c = UnboxAny(Box("Probe/C", a, true), "Probe/C", true);
          const r = c.Next(2);
          await 0;
          return r * 10 + a.N | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            object b = a;
            int r = b is I item ? item.Next(x) : 0;
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, Clone, CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Run$State2 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__2", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State2.prototype, Probe$Run$State2.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $local$a$2 = new C;
          $local$r$3 = 0;
          $state = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State2;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$local$a$2 = Clone($source.$local$a$2, $c.$local$a$2);
            $c.$local$r$3 = $source.$local$r$3;
            $c.$state = $source.$state;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let value4;
            let copy = new C;
            let result;
            let result2;
            let merged;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1;
                    break $join0;
                  }
                  copy = Clone(new C, copy);
                  copy.N = this.x | 0;
                  const value6 = Clone(copy);
                  this.$local$a$2 = Clone(value6, this.$local$a$2);
                  result2 = Yield();
                  result = GetAwaiter(result2);
                  if (!IsAwaiterCompleted(result)) {
                    this.$state = 0;
                    this.$awaiter1 = result;
                    AwaitAsync(CreateReference(() => this.$builder, $v => {
                      this.$builder = $v;
                    }), CreateReference(() => result, $v => {
                      result = $v;
                    }), this, $sm => $sm.MoveNext());
                    return;
                  }
                } else {
                  result = this.$awaiter1;
                  this.$awaiter1 = null;
                  this.$state = -1;
                }
                GetAwaiterResult(result);
                const value3 = Box("Probe/C", this.$local$a$2, true);
                const reference = CreateReference(() => this, $v => {
                  Clone($v, this);
                });
                const i = IsInstance(value3, "Probe/I");
                if (i === null || !(value4 = i, 1)) {
                  merged = 0;
                } else {
                  const x = this.x;
                  merged = EnsureNotNull(value4).$i$Example_Probe_2FI$Next(x);
                }
                reference.get().$local$r$3 = merged | 0;
                result2 = Yield();
                result = GetAwaiter(result2);
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              GetAwaiterResult(result);
              value2 = this.$local$r$3 * 10 + this.$local$a$2.N | 0;
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2;
            SetAsyncResult(this.$builder, value2);
          }
        }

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
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        export function Run(x) {
          x |= 0;
          let value = new Probe$Run$State2;
          value.$builder = CreateAsyncBuilder();
          value.x = x;
          value.$state = -1;
          StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
            value.$builder = $v;
          }), value, $sm => $sm.MoveNext());
          return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructElement() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            C[] items = [a];
            int r = items[0].Next(2) * 10 + items[0].N;
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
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
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          let c = new C;
          c.N = x;
          let a = Clone(c);
          await 0;
          const array = CreateArray(null, 1, "Probe/C", () => new C);
          SetArrayElement(array, 0, a, true);
          const r = GetArrayElement(array, 0, false).Next(2) * 10 + GetArrayElement(array, 0, false).N | 0;
          await 0;
          return r * 10 + a.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructList() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            List<C> items = new()
            {
                a
            };
            int r = items[0].Next(2) * 10 + items[0].N;
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/ListT1Module.js";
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
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          let c2 = new C;
          c2.N = x;
          let a = Clone(c2);
          await 0;
          const value = Create("System.Collections.Generic.List<Probe/C>", "Probe/C");
          Add(value, Clone(a));
          let c = Clone(GetItem(value, 0));
          const r = c.Next(2) * 10 + GetItem(value, 0).N | 0;
          await 0;
          return r * 10 + a.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructTuple() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            var b = (Item: a, Delta: 2);
            int r = b.Item.Next(b.Delta) * 10 + b.Item.N;
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        class Probe$Run$State2 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__2", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State2.prototype, Probe$Run$State2.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $local$a$2 = new C;
          $local$r$3 = 0;
          $state = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State2;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$local$a$2 = Clone($source.$local$a$2, $c.$local$a$2);
            $c.$local$r$3 = $source.$local$r$3;
            $c.$state = $source.$state;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let copy = TupleCreate("System.ValueTuple<Probe/C, System.Int32>", 1, [new C, 0]);
            let copy2 = new C;
            let result;
            let result2;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1;
                    break $join0;
                  }
                  copy2 = Clone(new C, copy2);
                  copy2.N = this.x | 0;
                  const value4 = Clone(copy2);
                  this.$local$a$2 = Clone(value4, this.$local$a$2);
                  result2 = Yield();
                  result = GetAwaiter(result2);
                  if (!IsAwaiterCompleted(result)) {
                    this.$state = 0;
                    this.$awaiter1 = result;
                    AwaitAsync(CreateReference(() => this.$builder, $v => {
                      this.$builder = $v;
                    }), CreateReference(() => result, $v => {
                      result = $v;
                    }), this, $sm => $sm.MoveNext());
                    return;
                  }
                } else {
                  result = this.$awaiter1;
                  this.$awaiter1 = null;
                  this.$state = -1;
                }
                GetAwaiterResult(result);
                copy = Clone(TupleCreate("System.ValueTuple<Probe/C, System.Int32>", 1, [Clone(this.$local$a$2), 2]), copy);
                this.$local$r$3 = TupleGet(copy, 1).Next(TupleGet(copy, 2)) * 10 + TupleGet(copy, 1).N | 0;
                result2 = Yield();
                result = GetAwaiter(result2);
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              GetAwaiterResult(result);
              value2 = this.$local$r$3 * 10 + this.$local$a$2.N | 0;
            } catch ($caught) {
              const value3 = $caught;
              this.$state = -2;
              SetAsyncException(this.$builder, value3);
              return;
            }
            this.$state = -2;
            SetAsyncResult(this.$builder, value2);
          }
        }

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
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        export function Run(x) {
          x |= 0;
          let value = new Probe$Run$State2;
          value.$builder = CreateAsyncBuilder();
          value.x = x;
          value.$state = -1;
          StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
            value.$builder = $v;
          }), value, $sm => $sm.MoveNext());
          return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructIndexer() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = a[x++] += x;
            await Task.Yield();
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
          get_Item(i) {
            return this.N + i | 0;
          }
          set_Item(i, value) {
            this.N = value - i | 0;
          }
        }

        export async function Run(x) {
          x |= 0;
          let c = new C;
          c.N = x;
          let a = Clone(c);
          await 0;
          const value = x;
          x = value + 1 | 0;
          const value2 = a.get_Item(value) + x | 0;
          a.set_Item(value, value2);
          await 0;
          return value2 * 10 + a.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructProperty() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = a.N++ + ++a.N;
            await Task.Yield();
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
        }

        export async function Run(x) {
          x |= 0;
          let c = new C;
          c.N = x;
          let a = Clone(c);
          await 0;
          const n = a.N;
          a.N = n + 1 | 0;
          const value = a.N + 1 | 0;
          a.N = value;
          await 0;
          return (n + value) * 10 + a.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructArgumentOrder() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = a.Next(a.N++);
            await Task.Yield();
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
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          let c = new C;
          c.N = x;
          let a = Clone(c);
          await 0;
          const n = a.N;
          a.N = n + 1 | 0;
          const r = a.Next(n);
          await 0;
          return r * 10 + a.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructReceiverReplacement() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = a.Next((a = new C { N = x + 7 }).N);
            await Task.Yield();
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
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          let c2 = new C;
          c2.N = x;
          let a = Clone(c2);
          await 0;
          let c = new C;
          c.N = x + 7 | 0;
          const value = Clone(c);
          const copy = Clone(value);
          a = Clone(value, a);
          const r = a.Next(copy.N);
          await 0;
          return r * 10 + a.N | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            dynamic b = a;
            int r = (int)b.Next(x);
            await Task.Yield();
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
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        DynamicRegisterMember(C.prototype, 1708, "Next", "Next", 1, null, ["System.Int32"], [1], "System.Int32", [["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"]], null, null, false);

        export async function Run(x) {
          x |= 0;
          let c = new C;
          c.N = x;
          let a = Clone(c);
          await 0;
          const r = DynamicConvert(DynamicInvokeMember(Box("Probe/C", a, true), "Next", null, null, [x], ["System.Int32"], null), "System.Int32", 16, 1, null);
          await 0;
          return r * 10 + a.N | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            var b = a;
            int r = b.Next(x);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const r = a.Next(x);
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(a);
            await Task.Yield();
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
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        function Call(b) {
          return EnsureNotNull(b).Next(2);
        }
        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const r = Call(a);
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(ref a);
            await Task.Yield();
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
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        function Call(b) {
          return EnsureNotNull(b.get()).Next(2);
        }
        export async function Run(x) {
          x |= 0;
          const c = new C;
          c.set_N(x);
          let a = c;
          await 0;
          const r = Call(CreateReference(() => a, $v => {
            a = $v;
          }));
          await 0;
          return r * 10 + EnsureNotNull(a).get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(in a);
            await Task.Yield();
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
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        function Call(b) {
          return EnsureNotNull(b.get()).Next(2);
        }
        export async function Run(x) {
          x |= 0;
          const c = new C;
          c.set_N(x);
          let a = c;
          await 0;
          const r = Call(CreateReference(() => a, $v => {
            a = $v;
          }));
          await 0;
          return r * 10 + EnsureNotNull(a).get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            I b = a;
            int r = b.Next(1) * 10 + b.Next(2);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const r = a.$i$Example_Probe_2FI$Next(1) * 10 + a.$i$Example_Probe_2FI$Next(2) | 0;
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(a);
            await Task.Yield();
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
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        function Call(b) {
          return EnsureNotNull(b).$i$Example_Probe_2FI$Next(2);
        }
        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const r = Call(a);
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(a);
            await Task.Yield();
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
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value = this.get_N() + v | 0;
            this.set_N(value);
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
        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const r = Call(a);
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(ref a);
            await Task.Yield();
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
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        function Call(b) {
          return EnsureNotNull(b.get()).$i$Example_Probe_2FI$Next(2);
        }
        export async function Run(x) {
          x |= 0;
          const c = new C;
          c.set_N(x);
          let a = c;
          await 0;
          const r = Call(CreateReference(() => a, $v => {
            a = $v;
          }));
          await 0;
          return r * 10 + EnsureNotNull(a).get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(in a);
            await Task.Yield();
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
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value = this.get_N() + v | 0;
            this.set_N(value);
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
        export async function Run(x) {
          x |= 0;
          const c = new C;
          c.set_N(x);
          let a = c;
          await 0;
          const r = Call(CreateReference(() => a, $v => {
            a = $v;
          }));
          await 0;
          return r * 10 + EnsureNotNull(a).get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordDelegate() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            Func<int, int> b = a.Next;
            int r = b(1) * 10 + b(2);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const callback = CreateDelegate(a, ($t, ...$a) => EnsureNotNull($t).Next(...$a), "[Example]Probe/C::Next|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          const r = callback(1) * 10 + callback(2) | 0;
          await 0;
          return r * 10 + a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordClosure() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            Func<int, int> b = v => a.Next(v);
            int r = b(1) * 10 + b(2);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure2_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass2_0", "System.Object"], Probe$Closure2_0.prototype, null);
          }
          a = null;
          $lambda$Run$0(v) {
            return EnsureNotNull(EnsureNotNull(this).a).Next(v);
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const value = new Probe$Closure2_0;
          const c = new C;
          c.set_N(x);
          value.a = c;
          await 0;
          const r = value.$lambda$Run$0(1) * 10 + value.$lambda$Run$0(2) | 0;
          await 0;
          return r * 10 + EnsureNotNull(value.a).get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordLocal() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int Call() => a.Next(x);
            int r = Call() + Call();
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          function Call() {
            return a.Next(x);
          }
          const a = new C;
          a.set_N(x);
          await 0;
          const r = Call() + Call() | 0;
          await 0;
          return r * 10 + a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordForeach() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = 0;
            foreach (var b in new[]
            {
                a,
                a
            }

            )
                r += b.Next(1);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          let r = 0;
          const array = CreateArray(null, 2, "Probe/C", null);
          SetArrayElement(array, 0, a, false);
          SetArrayElement(array, 1, a, false);
          for (let i = 0; i < array.length; i++) {
            r = r + EnsureNotNull(GetArrayElement(array, i, false)).Next(1) | 0;
          }
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            object b = a;
            int r = ((C)b).Next(2);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const r = a.Next(2);
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            object b = a;
            int r = b is I item ? item.Next(x) : 0;
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Run$State2 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__2", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State2.prototype, Probe$Run$State2.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $local$a$2 = null;
          $local$r$3 = 0;
          $state = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State2;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$local$a$2 = $source.$local$a$2;
            $c.$local$r$3 = $source.$local$r$3;
            $c.$state = $source.$state;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let value3;
            let result;
            let result2;
            let merged;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1;
                    break $join0;
                  }
                  const c = new C;
                  const x2 = this.x;
                  c.set_N(x2);
                  this.$local$a$2 = c;
                  result2 = Yield();
                  result = GetAwaiter(result2);
                  if (!IsAwaiterCompleted(result)) {
                    this.$state = 0;
                    this.$awaiter1 = result;
                    AwaitAsync(CreateReference(() => this.$builder, $v => {
                      this.$builder = $v;
                    }), CreateReference(() => result, $v => {
                      result = $v;
                    }), this, $sm => $sm.MoveNext());
                    return;
                  }
                } else {
                  result = this.$awaiter1;
                  this.$awaiter1 = null;
                  this.$state = -1;
                }
                GetAwaiterResult(result);
                const a = this.$local$a$2;
                const reference = CreateReference(() => this, $v => {
                  Clone($v, this);
                });
                const i = IsInstance(a, "Probe/I");
                if (i === null || !(value3 = i, 1)) {
                  merged = 0;
                } else {
                  const x = this.x;
                  merged = EnsureNotNull(value3).$i$Example_Probe_2FI$Next(x);
                }
                reference.get().$local$r$3 = merged | 0;
                result2 = Yield();
                result = GetAwaiter(result2);
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              GetAwaiterResult(result);
              value2 = this.$local$r$3 * 10 + EnsureNotNull(this.$local$a$2).get_N() | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2;
              this.$local$a$2 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2;
            this.$local$a$2 = null;
            SetAsyncResult(this.$builder, value2);
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        export function Run(x) {
          x |= 0;
          let value = new Probe$Run$State2;
          value.$builder = CreateAsyncBuilder();
          value.x = x;
          value.$state = -1;
          StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
            value.$builder = $v;
          }), value, $sm => $sm.MoveNext());
          return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordElement() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            C[] items = [a];
            int r = items[0].Next(2) * 10 + items[0].N;
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const r = a.Next(2) * 10 + a.get_N() | 0;
          await 0;
          return r * 10 + a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordList() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            List<C> items = new()
            {
                a
            };
            int r = items[0].Next(2) * 10 + items[0].N;
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const value = Create("System.Collections.Generic.List<Probe/C>", null);
          Add(value, a);
          const r = EnsureNotNull(GetItem(value, 0)).Next(2) * 10 + EnsureNotNull(GetItem(value, 0)).get_N() | 0;
          await 0;
          return r * 10 + a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordTuple() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            var b = (Item: a, Delta: 2);
            int r = b.Item.Next(b.Delta) * 10 + b.Item.N;
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Run$State2 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__2", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State2.prototype, Probe$Run$State2.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $local$a$2 = null;
          $local$r$3 = 0;
          $state = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State2;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$local$a$2 = $source.$local$a$2;
            $c.$local$r$3 = $source.$local$r$3;
            $c.$state = $source.$state;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            let result2;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1;
                    break $join0;
                  }
                  const c = new C;
                  const x = this.x;
                  c.set_N(x);
                  this.$local$a$2 = c;
                  result2 = Yield();
                  result = GetAwaiter(result2);
                  if (!IsAwaiterCompleted(result)) {
                    this.$state = 0;
                    this.$awaiter1 = result;
                    AwaitAsync(CreateReference(() => this.$builder, $v => {
                      this.$builder = $v;
                    }), CreateReference(() => result, $v => {
                      result = $v;
                    }), this, $sm => $sm.MoveNext());
                    return;
                  }
                } else {
                  result = this.$awaiter1;
                  this.$awaiter1 = null;
                  this.$state = -1;
                }
                GetAwaiterResult(result);
                const a = this.$local$a$2;
                this.$local$r$3 = EnsureNotNull(a).Next(2) * 10 + EnsureNotNull(a).get_N() | 0;
                result2 = Yield();
                result = GetAwaiter(result2);
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              GetAwaiterResult(result);
              value2 = this.$local$r$3 * 10 + EnsureNotNull(this.$local$a$2).get_N() | 0;
            } catch ($caught) {
              const value3 = $caught;
              this.$state = -2;
              this.$local$a$2 = null;
              SetAsyncException(this.$builder, value3);
              return;
            }
            this.$state = -2;
            this.$local$a$2 = null;
            SetAsyncResult(this.$builder, value2);
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export function Run(x) {
          x |= 0;
          let value = new Probe$Run$State2;
          value.$builder = CreateAsyncBuilder();
          value.x = x;
          value.$state = -1;
          StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
            value.$builder = $v;
          }), value, $sm => $sm.MoveNext());
          return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordIndexer() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = a[x++] += x;
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          get_Item(i) {
            return this.get_N() + i | 0;
          }
          set_Item(i, value) {
            this.set_N(value - i | 0);
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const value = x;
          x = value + 1 | 0;
          const value2 = a.get_Item(value) + x | 0;
          a.set_Item(value, value2);
          await 0;
          return value2 * 10 + a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordProperty() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = a.N++ + ++a.N;
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const n = a.get_N();
          a.set_N(n + 1 | 0);
          const value = a.get_N() + 1 | 0;
          a.set_N(value);
          await 0;
          return (n + value) * 10 + a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordArgumentOrder() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = a.Next(a.N++);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const n = a.get_N();
          a.set_N(n + 1 | 0);
          const r = a.Next(n);
          await 0;
          return r * 10 + a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordReceiverReplacement() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = a.Next((a = new C { N = 7 }).N);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const c = new C;
          c.set_N(7);
          const n = c.get_N();
          const r = a.Next(n);
          await 0;
          return r * 10 + c.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            dynamic b = a;
            int r = (int)b.Next(x);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { DynamicConvert, DynamicInvokeMember, DynamicRegisterMember } from "./bcl/DynamicModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        DynamicRegisterMember(C.prototype, 1708, "Next", "Next", 1, null, ["System.Int32"], [1], "System.Int32", [["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"]], null, null, false);

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const r = DynamicConvert(DynamicInvokeMember(a, "Next", null, null, [x], ["System.Int32"], null), "System.Int32", 16, 1, null);
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            var b = a;
            int r = b.Next(x);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          let c2 = new C;
          c2.set_N(x);
          let a = Clone(c2);
          await 0;
          let c = Clone(a);
          const r = c.Next(x);
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(a);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        function Call(b) {
          return b.Next(2);
        }
        export async function Run(x) {
          x |= 0;
          let c = new C;
          c.set_N(x);
          let a = Clone(c);
          await 0;
          const r = Call(Clone(a));
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(ref a);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        function Call(b) {
          return b.get().Next(2);
        }
        export async function Run(x) {
          x |= 0;
          let c = new C;
          c.set_N(x);
          let a = Clone(c);
          await 0;
          const r = Call(CreateReference(() => a, $v => {
            a = Clone($v, a);
          }));
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(in a);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        function Call(b) {
          let c = Clone(b.get());
          return c.Next(2);
        }
        export async function Run(x) {
          x |= 0;
          let c = new C;
          c.set_N(x);
          let a = Clone(c);
          await 0;
          const r = Call(CreateReference(() => a, $v => {
            a = Clone($v, a);
          }));
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            I b = a;
            int r = b.Next(1) * 10 + b.Next(2);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        export async function Run(x) {
          x |= 0;
          let c = new C;
          c.set_N(x);
          let a = Clone(c);
          await 0;
          const value = Box("Probe/C", a, true);
          const r = value.$i$Example_Probe_2FI$Next(1) * 10 + value.$i$Example_Probe_2FI$Next(2) | 0;
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(a);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        function Call(b) {
          return EnsureNotNull(b).$i$Example_Probe_2FI$Next(2);
        }
        export async function Run(x) {
          x |= 0;
          let c = new C;
          c.set_N(x);
          let a = Clone(c);
          await 0;
          const r = Call(Box("Probe/C", a, true));
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(a);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        function Call(b) {
          return b.Next(2);
        }
        export async function Run(x) {
          x |= 0;
          let c = new C;
          c.set_N(x);
          let a = Clone(c);
          await 0;
          const r = Call(Clone(a));
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(ref a);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        function Call(b) {
          return b.get().Next(2);
        }
        export async function Run(x) {
          x |= 0;
          let c = new C;
          c.set_N(x);
          let a = Clone(c);
          await 0;
          const r = Call(CreateReference(() => a, $v => {
            a = Clone($v, a);
          }));
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(in a);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        function Call(b) {
          let c = Clone(b.get());
          return c.Next(2);
        }
        export async function Run(x) {
          x |= 0;
          let c = new C;
          c.set_N(x);
          let a = Clone(c);
          await 0;
          const r = Call(CreateReference(() => a, $v => {
            a = Clone($v, a);
          }));
          await 0;
          return r * 10 + a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructDelegate() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            Func<int, int> b = a.Next;
            int r = b(1) * 10 + b(2);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, Clone, UnboxReference } from "./bcl/RuntimeModule.js";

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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          let c = new C;
          c.set_N(x);
          let a = Clone(c);
          await 0;
          const callback = CreateDelegate(Box("Probe/C", a, true), ($t, $p1) => {
            const $v0 = UnboxReference($t, "Probe/C");
            return $v0.get().Next($p1);
          }, "[Example]Probe/C::Next|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          const r = callback(1) * 10 + callback(2) | 0;
          await 0;
          return r * 10 + a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructClosure() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            Func<int, int> b = v => a.Next(v);
            int r = b(1) * 10 + b(2);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure2_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass2_0", "System.Object"], Probe$Closure2_0.prototype, null);
          }
          a = new C;
          $lambda$Run$0(v) {
            return EnsureNotNull(this).a.Next(v);
          }
        }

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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const value = new Probe$Closure2_0;
          let c = new C;
          c.set_N(x);
          const value2 = Clone(c);
          value.a = Clone(value2, value.a);
          await 0;
          const r = value.$lambda$Run$0(1) * 10 + value.$lambda$Run$0(2) | 0;
          await 0;
          return r * 10 + value.a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructLocal() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int Call() => a.Next(x);
            int r = Call() + Call();
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure2_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass2_0", "System.ValueType", "System.Object"], Probe$Closure2_0.prototype, Probe$Closure2_0.$copy);
          }
          a = new C;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure2_0;
            $c.a = Clone($source.a, $c.a);
            $c.x = $source.x;
            return $c;
          }
        }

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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          function Call(arg0) {
            return arg0.get().a.Next(arg0.get().x);
          }
          let value = new Probe$Closure2_0;
          value.x = x;
          let c = new C;
          c.set_N(value.x);
          value.a = Clone(c, value.a);
          await 0;
          const r = Call(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) + Call(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) | 0;
          await 0;
          return r * 10 + value.a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructForeach() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = 0;
            foreach (var b in new[]
            {
                a,
                a
            }

            )
                r += b.Next(1);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          let copy = new C;
          let c = new C;
          c.set_N(x);
          let a = Clone(c);
          await 0;
          let r = 0;
          const array = CreateArray(null, 2, "Probe/C", () => new C);
          SetArrayElement(array, 0, a, true);
          SetArrayElement(array, 1, a, true);
          for (let i = 0; i < array.length; i++) {
            copy = Clone(GetArrayElement(array, i, false), copy);
            r = r + copy.Next(1) | 0;
          }
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            object b = a;
            int r = ((C)b).Next(2);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, Clone, UnboxAny } from "./bcl/RuntimeModule.js";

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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          let c2 = new C;
          c2.set_N(x);
          let a = Clone(c2);
          await 0;
          let c = UnboxAny(Box("Probe/C", a, true), "Probe/C", true);
          const r = c.Next(2);
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            object b = a;
            int r = b is I item ? item.Next(x) : 0;
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, Clone, CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Run$State2 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__2", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State2.prototype, Probe$Run$State2.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $local$a$2 = new C;
          $local$r$3 = 0;
          $state = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State2;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$local$a$2 = Clone($source.$local$a$2, $c.$local$a$2);
            $c.$local$r$3 = $source.$local$r$3;
            $c.$state = $source.$state;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let value4;
            let copy = new C;
            let result;
            let result2;
            let merged;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1;
                    break $join0;
                  }
                  copy = Clone(new C, copy);
                  copy.set_N(this.x);
                  const value6 = Clone(copy);
                  this.$local$a$2 = Clone(value6, this.$local$a$2);
                  result2 = Yield();
                  result = GetAwaiter(result2);
                  if (!IsAwaiterCompleted(result)) {
                    this.$state = 0;
                    this.$awaiter1 = result;
                    AwaitAsync(CreateReference(() => this.$builder, $v => {
                      this.$builder = $v;
                    }), CreateReference(() => result, $v => {
                      result = $v;
                    }), this, $sm => $sm.MoveNext());
                    return;
                  }
                } else {
                  result = this.$awaiter1;
                  this.$awaiter1 = null;
                  this.$state = -1;
                }
                GetAwaiterResult(result);
                const value3 = Box("Probe/C", this.$local$a$2, true);
                const reference = CreateReference(() => this, $v => {
                  Clone($v, this);
                });
                const i = IsInstance(value3, "Probe/I");
                if (i === null || !(value4 = i, 1)) {
                  merged = 0;
                } else {
                  const x = this.x;
                  merged = EnsureNotNull(value4).$i$Example_Probe_2FI$Next(x);
                }
                reference.get().$local$r$3 = merged | 0;
                result2 = Yield();
                result = GetAwaiter(result2);
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              GetAwaiterResult(result);
              value2 = this.$local$r$3 * 10 + this.$local$a$2.get_N() | 0;
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2;
            SetAsyncResult(this.$builder, value2);
          }
        }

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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        export function Run(x) {
          x |= 0;
          let value = new Probe$Run$State2;
          value.$builder = CreateAsyncBuilder();
          value.x = x;
          value.$state = -1;
          StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
            value.$builder = $v;
          }), value, $sm => $sm.MoveNext());
          return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructElement() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            C[] items = [a];
            int r = items[0].Next(2) * 10 + items[0].N;
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          let c = new C;
          c.set_N(x);
          let a = Clone(c);
          await 0;
          const array = CreateArray(null, 1, "Probe/C", () => new C);
          SetArrayElement(array, 0, a, true);
          const r = GetArrayElement(array, 0, false).Next(2) * 10 + GetArrayElement(array, 0, false).get_N() | 0;
          await 0;
          return r * 10 + a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructList() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            List<C> items = new()
            {
                a
            };
            int r = items[0].Next(2) * 10 + items[0].N;
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/ListT1Module.js";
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          let c3 = new C;
          c3.set_N(x);
          let a = Clone(c3);
          await 0;
          const value2 = Create("System.Collections.Generic.List<Probe/C>", "Probe/C");
          Add(value2, Clone(a));
          let c2 = Clone(GetItem(value2, 0));
          const value = c2.Next(2) * 10 | 0;
          let c = Clone(GetItem(value2, 0));
          const r = value + c.get_N() | 0;
          await 0;
          return r * 10 + a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructTuple() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            var b = (Item: a, Delta: 2);
            int r = b.Item.Next(b.Delta) * 10 + b.Item.N;
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        class Probe$Run$State2 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__2", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State2.prototype, Probe$Run$State2.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $local$a$2 = new C;
          $local$r$3 = 0;
          $state = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State2;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$local$a$2 = Clone($source.$local$a$2, $c.$local$a$2);
            $c.$local$r$3 = $source.$local$r$3;
            $c.$state = $source.$state;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let copy = TupleCreate("System.ValueTuple<Probe/C, System.Int32>", 1, [new C, 0]);
            let copy2 = new C;
            let result;
            let result2;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1;
                    break $join0;
                  }
                  copy2 = Clone(new C, copy2);
                  copy2.set_N(this.x);
                  const value4 = Clone(copy2);
                  this.$local$a$2 = Clone(value4, this.$local$a$2);
                  result2 = Yield();
                  result = GetAwaiter(result2);
                  if (!IsAwaiterCompleted(result)) {
                    this.$state = 0;
                    this.$awaiter1 = result;
                    AwaitAsync(CreateReference(() => this.$builder, $v => {
                      this.$builder = $v;
                    }), CreateReference(() => result, $v => {
                      result = $v;
                    }), this, $sm => $sm.MoveNext());
                    return;
                  }
                } else {
                  result = this.$awaiter1;
                  this.$awaiter1 = null;
                  this.$state = -1;
                }
                GetAwaiterResult(result);
                copy = Clone(TupleCreate("System.ValueTuple<Probe/C, System.Int32>", 1, [Clone(this.$local$a$2), 2]), copy);
                this.$local$r$3 = TupleGet(copy, 1).Next(TupleGet(copy, 2)) * 10 + TupleGet(copy, 1).get_N() | 0;
                result2 = Yield();
                result = GetAwaiter(result2);
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              GetAwaiterResult(result);
              value2 = this.$local$r$3 * 10 + this.$local$a$2.get_N() | 0;
            } catch ($caught) {
              const value3 = $caught;
              this.$state = -2;
              SetAsyncException(this.$builder, value3);
              return;
            }
            this.$state = -2;
            SetAsyncResult(this.$builder, value2);
          }
        }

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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export function Run(x) {
          x |= 0;
          let value = new Probe$Run$State2;
          value.$builder = CreateAsyncBuilder();
          value.x = x;
          value.$state = -1;
          StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
            value.$builder = $v;
          }), value, $sm => $sm.MoveNext());
          return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructIndexer() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = a[x++] += x;
            await Task.Yield();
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
          get_Item(i) {
            return this.get_N() + i | 0;
          }
          set_Item(i, value) {
            this.set_N(value - i | 0);
          }
        }

        export async function Run(x) {
          x |= 0;
          let c = new C;
          c.set_N(x);
          let a = Clone(c);
          await 0;
          const value = x;
          x = value + 1 | 0;
          const value2 = a.get_Item(value) + x | 0;
          a.set_Item(value, value2);
          await 0;
          return value2 * 10 + a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructProperty() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = a.N++ + ++a.N;
            await Task.Yield();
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
        }

        export async function Run(x) {
          x |= 0;
          let c = new C;
          c.set_N(x);
          let a = Clone(c);
          await 0;
          const n = a.get_N();
          a.set_N(n + 1 | 0);
          const value = a.get_N() + 1 | 0;
          a.set_N(value);
          await 0;
          return (n + value) * 10 + a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructArgumentOrder() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = a.Next(a.N++);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          let c = new C;
          c.set_N(x);
          let a = Clone(c);
          await 0;
          const n = a.get_N();
          a.set_N(n + 1 | 0);
          const r = a.Next(n);
          await 0;
          return r * 10 + a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructReceiverReplacement() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = a.Next((a = new C { N = x + 7 }).N);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          let c3 = new C;
          c3.set_N(x);
          let a = Clone(c3);
          await 0;
          let c2 = new C;
          c2.set_N(x + 7 | 0);
          const value = Clone(c2);
          const copy = Clone(value);
          a = Clone(value, a);
          let c = Clone(copy);
          const r = a.Next(c.get_N());
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            dynamic b = a;
            int r = (int)b.Next(x);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        DynamicRegisterMember(C.prototype, 1708, "Next", "Next", 1, null, ["System.Int32"], [1], "System.Int32", [["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"]], null, null, false);

        export async function Run(x) {
          x |= 0;
          let c = new C;
          c.set_N(x);
          let a = Clone(c);
          await 0;
          const r = DynamicConvert(DynamicInvokeMember(Box("Probe/C", a, true), "Next", null, null, [x], ["System.Int32"], null), "System.Int32", 16, 1, null);
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            var b = a;
            int r = b.Next(x);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const r = a.Next(x);
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(a);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        function Call(b) {
          return EnsureNotNull(b).Next(2);
        }
        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const r = Call(a);
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(ref a);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        function Call(b) {
          return EnsureNotNull(b.get()).Next(2);
        }
        export async function Run(x) {
          x |= 0;
          const c = new C;
          c.set_N(x);
          let a = c;
          await 0;
          const r = Call(CreateReference(() => a, $v => {
            a = $v;
          }));
          await 0;
          return r * 10 + EnsureNotNull(a).get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(in a);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        function Call(b) {
          return EnsureNotNull(b.get()).Next(2);
        }
        export async function Run(x) {
          x |= 0;
          const c = new C;
          c.set_N(x);
          let a = c;
          await 0;
          const r = Call(CreateReference(() => a, $v => {
            a = $v;
          }));
          await 0;
          return r * 10 + EnsureNotNull(a).get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            I b = a;
            int r = b.Next(1) * 10 + b.Next(2);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const r = a.$i$Example_Probe_2FI$Next(1) * 10 + a.$i$Example_Probe_2FI$Next(2) | 0;
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(a);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        function Call(b) {
          return EnsureNotNull(b).$i$Example_Probe_2FI$Next(2);
        }
        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const r = Call(a);
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(a);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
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
        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const r = Call(a);
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(ref a);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        function Call(b) {
          return EnsureNotNull(b.get()).$i$Example_Probe_2FI$Next(2);
        }
        export async function Run(x) {
          x |= 0;
          const c = new C;
          c.set_N(x);
          let a = c;
          await 0;
          const r = Call(CreateReference(() => a, $v => {
            a = $v;
          }));
          await 0;
          return r * 10 + EnsureNotNull(a).get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(in a);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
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
        export async function Run(x) {
          x |= 0;
          const c = new C;
          c.set_N(x);
          let a = c;
          await 0;
          const r = Call(CreateReference(() => a, $v => {
            a = $v;
          }));
          await 0;
          return r * 10 + EnsureNotNull(a).get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyDelegate() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            Func<int, int> b = a.Next;
            int r = b(1) * 10 + b(2);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const callback = CreateDelegate(a, ($t, ...$a) => EnsureNotNull($t).Next(...$a), "[Example]Probe/C::Next|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          const r = callback(1) * 10 + callback(2) | 0;
          await 0;
          return r * 10 + a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyClosure() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            Func<int, int> b = v => a.Next(v);
            int r = b(1) * 10 + b(2);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure2_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass2_0", "System.Object"], Probe$Closure2_0.prototype, null);
          }
          a = null;
          $lambda$Run$0(v) {
            return EnsureNotNull(EnsureNotNull(this).a).Next(v);
          }
        }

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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const value = new Probe$Closure2_0;
          const c = new C;
          c.set_N(x);
          value.a = c;
          await 0;
          const r = value.$lambda$Run$0(1) * 10 + value.$lambda$Run$0(2) | 0;
          await 0;
          return r * 10 + EnsureNotNull(value.a).get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyLocal() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int Call() => a.Next(x);
            int r = Call() + Call();
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          function Call() {
            return a.Next(x);
          }
          const a = new C;
          a.set_N(x);
          await 0;
          const r = Call() + Call() | 0;
          await 0;
          return r * 10 + a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyForeach() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = 0;
            foreach (var b in new[]
            {
                a,
                a
            }

            )
                r += b.Next(1);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          let r = 0;
          const array = CreateArray(null, 2, "Probe/C", null);
          SetArrayElement(array, 0, a, false);
          SetArrayElement(array, 1, a, false);
          for (let i = 0; i < array.length; i++) {
            r = r + EnsureNotNull(GetArrayElement(array, i, false)).Next(1) | 0;
          }
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            object b = a;
            int r = ((C)b).Next(2);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const r = a.Next(2);
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            object b = a;
            int r = b is I item ? item.Next(x) : 0;
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Run$State2 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__2", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State2.prototype, Probe$Run$State2.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $local$a$2 = null;
          $local$r$3 = 0;
          $state = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State2;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$local$a$2 = $source.$local$a$2;
            $c.$local$r$3 = $source.$local$r$3;
            $c.$state = $source.$state;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let value3;
            let result;
            let result2;
            let merged;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1;
                    break $join0;
                  }
                  const c = new C;
                  const x2 = this.x;
                  c.set_N(x2);
                  this.$local$a$2 = c;
                  result2 = Yield();
                  result = GetAwaiter(result2);
                  if (!IsAwaiterCompleted(result)) {
                    this.$state = 0;
                    this.$awaiter1 = result;
                    AwaitAsync(CreateReference(() => this.$builder, $v => {
                      this.$builder = $v;
                    }), CreateReference(() => result, $v => {
                      result = $v;
                    }), this, $sm => $sm.MoveNext());
                    return;
                  }
                } else {
                  result = this.$awaiter1;
                  this.$awaiter1 = null;
                  this.$state = -1;
                }
                GetAwaiterResult(result);
                const a = this.$local$a$2;
                const reference = CreateReference(() => this, $v => {
                  Clone($v, this);
                });
                const i = IsInstance(a, "Probe/I");
                if (i === null || !(value3 = i, 1)) {
                  merged = 0;
                } else {
                  const x = this.x;
                  merged = EnsureNotNull(value3).$i$Example_Probe_2FI$Next(x);
                }
                reference.get().$local$r$3 = merged | 0;
                result2 = Yield();
                result = GetAwaiter(result2);
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              GetAwaiterResult(result);
              value2 = this.$local$r$3 * 10 + EnsureNotNull(this.$local$a$2).get_N() | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2;
              this.$local$a$2 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2;
            this.$local$a$2 = null;
            SetAsyncResult(this.$builder, value2);
          }
        }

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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        export function Run(x) {
          x |= 0;
          let value = new Probe$Run$State2;
          value.$builder = CreateAsyncBuilder();
          value.x = x;
          value.$state = -1;
          StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
            value.$builder = $v;
          }), value, $sm => $sm.MoveNext());
          return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyElement() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            C[] items = [a];
            int r = items[0].Next(2) * 10 + items[0].N;
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const r = a.Next(2) * 10 + a.get_N() | 0;
          await 0;
          return r * 10 + a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyList() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            List<C> items = new()
            {
                a
            };
            int r = items[0].Next(2) * 10 + items[0].N;
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/ListT1Module.js";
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const value = Create("System.Collections.Generic.List<Probe/C>", null);
          Add(value, a);
          const r = EnsureNotNull(GetItem(value, 0)).Next(2) * 10 + EnsureNotNull(GetItem(value, 0)).get_N() | 0;
          await 0;
          return r * 10 + a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyTuple() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            var b = (Item: a, Delta: 2);
            int r = b.Item.Next(b.Delta) * 10 + b.Item.N;
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Run$State2 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__2", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State2.prototype, Probe$Run$State2.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $local$a$2 = null;
          $local$r$3 = 0;
          $state = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State2;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$local$a$2 = $source.$local$a$2;
            $c.$local$r$3 = $source.$local$r$3;
            $c.$state = $source.$state;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            let result2;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1;
                    break $join0;
                  }
                  const c = new C;
                  const x = this.x;
                  c.set_N(x);
                  this.$local$a$2 = c;
                  result2 = Yield();
                  result = GetAwaiter(result2);
                  if (!IsAwaiterCompleted(result)) {
                    this.$state = 0;
                    this.$awaiter1 = result;
                    AwaitAsync(CreateReference(() => this.$builder, $v => {
                      this.$builder = $v;
                    }), CreateReference(() => result, $v => {
                      result = $v;
                    }), this, $sm => $sm.MoveNext());
                    return;
                  }
                } else {
                  result = this.$awaiter1;
                  this.$awaiter1 = null;
                  this.$state = -1;
                }
                GetAwaiterResult(result);
                const a = this.$local$a$2;
                this.$local$r$3 = EnsureNotNull(a).Next(2) * 10 + EnsureNotNull(a).get_N() | 0;
                result2 = Yield();
                result = GetAwaiter(result2);
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              GetAwaiterResult(result);
              value2 = this.$local$r$3 * 10 + EnsureNotNull(this.$local$a$2).get_N() | 0;
            } catch ($caught) {
              const value3 = $caught;
              this.$state = -2;
              this.$local$a$2 = null;
              SetAsyncException(this.$builder, value3);
              return;
            }
            this.$state = -2;
            this.$local$a$2 = null;
            SetAsyncResult(this.$builder, value2);
          }
        }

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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export function Run(x) {
          x |= 0;
          let value = new Probe$Run$State2;
          value.$builder = CreateAsyncBuilder();
          value.x = x;
          value.$state = -1;
          StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
            value.$builder = $v;
          }), value, $sm => $sm.MoveNext());
          return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyIndexer() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = a[x++] += x;
            await Task.Yield();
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
          get_Item(i) {
            return this.get_N() + i | 0;
          }
          set_Item(i, value) {
            this.set_N(value - i | 0);
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const value = x;
          x = value + 1 | 0;
          const value2 = a.get_Item(value) + x | 0;
          a.set_Item(value, value2);
          await 0;
          return value2 * 10 + a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyProperty() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = a.N++ + ++a.N;
            await Task.Yield();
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
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const n = a.get_N();
          a.set_N(n + 1 | 0);
          const value = a.get_N() + 1 | 0;
          a.set_N(value);
          await 0;
          return (n + value) * 10 + a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyArgumentOrder() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = a.Next(a.N++);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const n = a.get_N();
          a.set_N(n + 1 | 0);
          const r = a.Next(n);
          await 0;
          return r * 10 + a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyReceiverReplacement() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = a.Next((a = new C { N = 7 }).N);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const c = new C;
          c.set_N(7);
          const n = c.get_N();
          const r = a.Next(n);
          await 0;
          return r * 10 + c.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            dynamic b = a;
            int r = (int)b.Next(x);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        DynamicRegisterMember(C.prototype, 1708, "Next", "Next", 1, null, ["System.Int32"], [1], "System.Int32", [["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"]], null, null, false);

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const r = DynamicConvert(DynamicInvokeMember(a, "Next", null, null, [x], ["System.Int32"], null), "System.Int32", 16, 1, null);
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            var b = a;
            int r = b.Next(x);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          let c2 = new C;
          c2.set_N(x);
          let a = Clone(c2);
          await 0;
          let c = Clone(a);
          const r = c.Next(x);
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(a);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        function Call(b) {
          return b.Next(2);
        }
        export async function Run(x) {
          x |= 0;
          let c = new C;
          c.set_N(x);
          let a = Clone(c);
          await 0;
          const r = Call(Clone(a));
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(ref a);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        function Call(b) {
          return b.get().Next(2);
        }
        export async function Run(x) {
          x |= 0;
          let c = new C;
          c.set_N(x);
          let a = Clone(c);
          await 0;
          const r = Call(CreateReference(() => a, $v => {
            a = Clone($v, a);
          }));
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(in a);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        function Call(b) {
          let c = Clone(b.get());
          return c.Next(2);
        }
        export async function Run(x) {
          x |= 0;
          let c = new C;
          c.set_N(x);
          let a = Clone(c);
          await 0;
          const r = Call(CreateReference(() => a, $v => {
            a = Clone($v, a);
          }));
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            I b = a;
            int r = b.Next(1) * 10 + b.Next(2);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        export async function Run(x) {
          x |= 0;
          let c = new C;
          c.set_N(x);
          let a = Clone(c);
          await 0;
          const value = Box("Probe/C", a, true);
          const r = value.$i$Example_Probe_2FI$Next(1) * 10 + value.$i$Example_Probe_2FI$Next(2) | 0;
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(a);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        function Call(b) {
          return EnsureNotNull(b).$i$Example_Probe_2FI$Next(2);
        }
        export async function Run(x) {
          x |= 0;
          let c = new C;
          c.set_N(x);
          let a = Clone(c);
          await 0;
          const r = Call(Box("Probe/C", a, true));
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(a);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        function Call(b) {
          return b.Next(2);
        }
        export async function Run(x) {
          x |= 0;
          let c = new C;
          c.set_N(x);
          let a = Clone(c);
          await 0;
          const r = Call(Clone(a));
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(ref a);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        function Call(b) {
          return b.get().Next(2);
        }
        export async function Run(x) {
          x |= 0;
          let c = new C;
          c.set_N(x);
          let a = Clone(c);
          await 0;
          const r = Call(CreateReference(() => a, $v => {
            a = Clone($v, a);
          }));
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(in a);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        function Call(b) {
          let c = Clone(b.get());
          return c.Next(2);
        }
        export async function Run(x) {
          x |= 0;
          let c = new C;
          c.set_N(x);
          let a = Clone(c);
          await 0;
          const r = Call(CreateReference(() => a, $v => {
            a = Clone($v, a);
          }));
          await 0;
          return r * 10 + a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValuePropertyDelegate() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            Func<int, int> b = a.Next;
            int r = b(1) * 10 + b(2);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, Clone, UnboxReference } from "./bcl/RuntimeModule.js";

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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          let c = new C;
          c.set_N(x);
          let a = Clone(c);
          await 0;
          const callback = CreateDelegate(Box("Probe/C", a, true), ($t, $p1) => {
            const $v0 = UnboxReference($t, "Probe/C");
            return $v0.get().Next($p1);
          }, "[Example]Probe/C::Next|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          const r = callback(1) * 10 + callback(2) | 0;
          await 0;
          return r * 10 + a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValuePropertyClosure() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            Func<int, int> b = v => a.Next(v);
            int r = b(1) * 10 + b(2);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure2_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass2_0", "System.Object"], Probe$Closure2_0.prototype, null);
          }
          a = new C;
          $lambda$Run$0(v) {
            return EnsureNotNull(this).a.Next(v);
          }
        }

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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const value = new Probe$Closure2_0;
          let c = new C;
          c.set_N(x);
          const value2 = Clone(c);
          value.a = Clone(value2, value.a);
          await 0;
          const r = value.$lambda$Run$0(1) * 10 + value.$lambda$Run$0(2) | 0;
          await 0;
          return r * 10 + value.a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValuePropertyLocal() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int Call() => a.Next(x);
            int r = Call() + Call();
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure2_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass2_0", "System.ValueType", "System.Object"], Probe$Closure2_0.prototype, Probe$Closure2_0.$copy);
          }
          a = new C;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure2_0;
            $c.a = Clone($source.a, $c.a);
            $c.x = $source.x;
            return $c;
          }
        }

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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          function Call(arg0) {
            return arg0.get().a.Next(arg0.get().x);
          }
          let value = new Probe$Closure2_0;
          value.x = x;
          let c = new C;
          c.set_N(value.x);
          value.a = Clone(c, value.a);
          await 0;
          const r = Call(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) + Call(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) | 0;
          await 0;
          return r * 10 + value.a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValuePropertyForeach() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = 0;
            foreach (var b in new[]
            {
                a,
                a
            }

            )
                r += b.Next(1);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          let copy = new C;
          let c = new C;
          c.set_N(x);
          let a = Clone(c);
          await 0;
          let r = 0;
          const array = CreateArray(null, 2, "Probe/C", () => new C);
          SetArrayElement(array, 0, a, true);
          SetArrayElement(array, 1, a, true);
          for (let i = 0; i < array.length; i++) {
            copy = Clone(GetArrayElement(array, i, false), copy);
            r = r + copy.Next(1) | 0;
          }
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            object b = a;
            int r = ((C)b).Next(2);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, Clone, UnboxAny } from "./bcl/RuntimeModule.js";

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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          let c2 = new C;
          c2.set_N(x);
          let a = Clone(c2);
          await 0;
          let c = UnboxAny(Box("Probe/C", a, true), "Probe/C", true);
          const r = c.Next(2);
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            object b = a;
            int r = b is I item ? item.Next(x) : 0;
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, Clone, CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Run$State2 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__2", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State2.prototype, Probe$Run$State2.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $local$a$2 = new C;
          $local$r$3 = 0;
          $state = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State2;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$local$a$2 = Clone($source.$local$a$2, $c.$local$a$2);
            $c.$local$r$3 = $source.$local$r$3;
            $c.$state = $source.$state;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let value4;
            let copy = new C;
            let result;
            let result2;
            let merged;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1;
                    break $join0;
                  }
                  copy = Clone(new C, copy);
                  copy.set_N(this.x);
                  const value6 = Clone(copy);
                  this.$local$a$2 = Clone(value6, this.$local$a$2);
                  result2 = Yield();
                  result = GetAwaiter(result2);
                  if (!IsAwaiterCompleted(result)) {
                    this.$state = 0;
                    this.$awaiter1 = result;
                    AwaitAsync(CreateReference(() => this.$builder, $v => {
                      this.$builder = $v;
                    }), CreateReference(() => result, $v => {
                      result = $v;
                    }), this, $sm => $sm.MoveNext());
                    return;
                  }
                } else {
                  result = this.$awaiter1;
                  this.$awaiter1 = null;
                  this.$state = -1;
                }
                GetAwaiterResult(result);
                const value3 = Box("Probe/C", this.$local$a$2, true);
                const reference = CreateReference(() => this, $v => {
                  Clone($v, this);
                });
                const i = IsInstance(value3, "Probe/I");
                if (i === null || !(value4 = i, 1)) {
                  merged = 0;
                } else {
                  const x = this.x;
                  merged = EnsureNotNull(value4).$i$Example_Probe_2FI$Next(x);
                }
                reference.get().$local$r$3 = merged | 0;
                result2 = Yield();
                result = GetAwaiter(result2);
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              GetAwaiterResult(result);
              value2 = this.$local$r$3 * 10 + this.$local$a$2.get_N() | 0;
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2;
            SetAsyncResult(this.$builder, value2);
          }
        }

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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        export function Run(x) {
          x |= 0;
          let value = new Probe$Run$State2;
          value.$builder = CreateAsyncBuilder();
          value.x = x;
          value.$state = -1;
          StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
            value.$builder = $v;
          }), value, $sm => $sm.MoveNext());
          return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValuePropertyElement() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            C[] items = [a];
            int r = items[0].Next(2) * 10 + items[0].N;
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          let c = new C;
          c.set_N(x);
          let a = Clone(c);
          await 0;
          const array = CreateArray(null, 1, "Probe/C", () => new C);
          SetArrayElement(array, 0, a, true);
          const r = GetArrayElement(array, 0, false).Next(2) * 10 + GetArrayElement(array, 0, false).get_N() | 0;
          await 0;
          return r * 10 + a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValuePropertyList() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            List<C> items = new()
            {
                a
            };
            int r = items[0].Next(2) * 10 + items[0].N;
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/ListT1Module.js";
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          let c3 = new C;
          c3.set_N(x);
          let a = Clone(c3);
          await 0;
          const value2 = Create("System.Collections.Generic.List<Probe/C>", "Probe/C");
          Add(value2, Clone(a));
          let c2 = Clone(GetItem(value2, 0));
          const value = c2.Next(2) * 10 | 0;
          let c = Clone(GetItem(value2, 0));
          const r = value + c.get_N() | 0;
          await 0;
          return r * 10 + a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValuePropertyTuple() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            var b = (Item: a, Delta: 2);
            int r = b.Item.Next(b.Delta) * 10 + b.Item.N;
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        class Probe$Run$State2 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__2", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State2.prototype, Probe$Run$State2.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $local$a$2 = new C;
          $local$r$3 = 0;
          $state = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State2;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$local$a$2 = Clone($source.$local$a$2, $c.$local$a$2);
            $c.$local$r$3 = $source.$local$r$3;
            $c.$state = $source.$state;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let copy = TupleCreate("System.ValueTuple<Probe/C, System.Int32>", 1, [new C, 0]);
            let copy2 = new C;
            let result;
            let result2;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1;
                    break $join0;
                  }
                  copy2 = Clone(new C, copy2);
                  copy2.set_N(this.x);
                  const value4 = Clone(copy2);
                  this.$local$a$2 = Clone(value4, this.$local$a$2);
                  result2 = Yield();
                  result = GetAwaiter(result2);
                  if (!IsAwaiterCompleted(result)) {
                    this.$state = 0;
                    this.$awaiter1 = result;
                    AwaitAsync(CreateReference(() => this.$builder, $v => {
                      this.$builder = $v;
                    }), CreateReference(() => result, $v => {
                      result = $v;
                    }), this, $sm => $sm.MoveNext());
                    return;
                  }
                } else {
                  result = this.$awaiter1;
                  this.$awaiter1 = null;
                  this.$state = -1;
                }
                GetAwaiterResult(result);
                copy = Clone(TupleCreate("System.ValueTuple<Probe/C, System.Int32>", 1, [Clone(this.$local$a$2), 2]), copy);
                this.$local$r$3 = TupleGet(copy, 1).Next(TupleGet(copy, 2)) * 10 + TupleGet(copy, 1).get_N() | 0;
                result2 = Yield();
                result = GetAwaiter(result2);
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              GetAwaiterResult(result);
              value2 = this.$local$r$3 * 10 + this.$local$a$2.get_N() | 0;
            } catch ($caught) {
              const value3 = $caught;
              this.$state = -2;
              SetAsyncException(this.$builder, value3);
              return;
            }
            this.$state = -2;
            SetAsyncResult(this.$builder, value2);
          }
        }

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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export function Run(x) {
          x |= 0;
          let value = new Probe$Run$State2;
          value.$builder = CreateAsyncBuilder();
          value.x = x;
          value.$state = -1;
          StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
            value.$builder = $v;
          }), value, $sm => $sm.MoveNext());
          return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValuePropertyIndexer() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = a[x++] += x;
            await Task.Yield();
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
          get_Item(i) {
            return this.get_N() + i | 0;
          }
          set_Item(i, value) {
            this.set_N(value - i | 0);
          }
        }

        export async function Run(x) {
          x |= 0;
          let c = new C;
          c.set_N(x);
          let a = Clone(c);
          await 0;
          const value = x;
          x = value + 1 | 0;
          const value2 = a.get_Item(value) + x | 0;
          a.set_Item(value, value2);
          await 0;
          return value2 * 10 + a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValuePropertyProperty() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = a.N++ + ++a.N;
            await Task.Yield();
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
        }

        export async function Run(x) {
          x |= 0;
          let c = new C;
          c.set_N(x);
          let a = Clone(c);
          await 0;
          const n = a.get_N();
          a.set_N(n + 1 | 0);
          const value = a.get_N() + 1 | 0;
          a.set_N(value);
          await 0;
          return (n + value) * 10 + a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValuePropertyArgumentOrder() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = a.Next(a.N++);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          let c = new C;
          c.set_N(x);
          let a = Clone(c);
          await 0;
          const n = a.get_N();
          a.set_N(n + 1 | 0);
          const r = a.Next(n);
          await 0;
          return r * 10 + a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValuePropertyReceiverReplacement() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = a.Next((a = new C { N = x + 7 }).N);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          let c3 = new C;
          c3.set_N(x);
          let a = Clone(c3);
          await 0;
          let c2 = new C;
          c2.set_N(x + 7 | 0);
          const value = Clone(c2);
          const copy = Clone(value);
          a = Clone(value, a);
          let c = Clone(copy);
          const r = a.Next(c.get_N());
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            dynamic b = a;
            int r = (int)b.Next(x);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        DynamicRegisterMember(C.prototype, 1708, "Next", "Next", 1, null, ["System.Int32"], [1], "System.Int32", [["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"]], null, null, false);

        export async function Run(x) {
          x |= 0;
          let c = new C;
          c.set_N(x);
          let a = Clone(c);
          await 0;
          const r = DynamicConvert(DynamicInvokeMember(Box("Probe/C", a, true), "Next", null, null, [x], ["System.Int32"], null), "System.Int32", 16, 1, null);
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            var b = a;
            int r = b.Next(x);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          value = 0;
          get_N() {
            return this.value + 1 | 0;
          }
          set_N(value) {
            this.value = value * 2 | 0;
          }
          Next(v) {
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const r = a.Next(x);
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(a);
            await Task.Yield();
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
            return this.value + 1 | 0;
          }
          set_N(value) {
            this.value = value * 2 | 0;
          }
          Next(v) {
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        function Call(b) {
          return EnsureNotNull(b).Next(2);
        }
        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const r = Call(a);
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(ref a);
            await Task.Yield();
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
            return this.value + 1 | 0;
          }
          set_N(value) {
            this.value = value * 2 | 0;
          }
          Next(v) {
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        function Call(b) {
          return EnsureNotNull(b.get()).Next(2);
        }
        export async function Run(x) {
          x |= 0;
          const c = new C;
          c.set_N(x);
          let a = c;
          await 0;
          const r = Call(CreateReference(() => a, $v => {
            a = $v;
          }));
          await 0;
          return r * 10 + EnsureNotNull(a).get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(in a);
            await Task.Yield();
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
            return this.value + 1 | 0;
          }
          set_N(value) {
            this.value = value * 2 | 0;
          }
          Next(v) {
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        function Call(b) {
          return EnsureNotNull(b.get()).Next(2);
        }
        export async function Run(x) {
          x |= 0;
          const c = new C;
          c.set_N(x);
          let a = c;
          await 0;
          const r = Call(CreateReference(() => a, $v => {
            a = $v;
          }));
          await 0;
          return r * 10 + EnsureNotNull(a).get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            I b = a;
            int r = b.Next(1) * 10 + b.Next(2);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          value = 0;
          get_N() {
            return this.value + 1 | 0;
          }
          set_N(value) {
            this.value = value * 2 | 0;
          }
          Next(v) {
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const r = a.$i$Example_Probe_2FI$Next(1) * 10 + a.$i$Example_Probe_2FI$Next(2) | 0;
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(a);
            await Task.Yield();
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
            return this.value + 1 | 0;
          }
          set_N(value) {
            this.value = value * 2 | 0;
          }
          Next(v) {
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        function Call(b) {
          return EnsureNotNull(b).$i$Example_Probe_2FI$Next(2);
        }
        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const r = Call(a);
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(a);
            await Task.Yield();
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
            return this.value + 1 | 0;
          }
          set_N(value) {
            this.value = value * 2 | 0;
          }
          Next(v) {
            const value = this.get_N() + v | 0;
            this.set_N(value);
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
        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const r = Call(a);
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(ref a);
            await Task.Yield();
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
            return this.value + 1 | 0;
          }
          set_N(value) {
            this.value = value * 2 | 0;
          }
          Next(v) {
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        function Call(b) {
          return EnsureNotNull(b.get()).$i$Example_Probe_2FI$Next(2);
        }
        export async function Run(x) {
          x |= 0;
          const c = new C;
          c.set_N(x);
          let a = c;
          await 0;
          const r = Call(CreateReference(() => a, $v => {
            a = $v;
          }));
          await 0;
          return r * 10 + EnsureNotNull(a).get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(in a);
            await Task.Yield();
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
            return this.value + 1 | 0;
          }
          set_N(value) {
            this.value = value * 2 | 0;
          }
          Next(v) {
            const value = this.get_N() + v | 0;
            this.set_N(value);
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
        export async function Run(x) {
          x |= 0;
          const c = new C;
          c.set_N(x);
          let a = c;
          await 0;
          const r = Call(CreateReference(() => a, $v => {
            a = $v;
          }));
          await 0;
          return r * 10 + EnsureNotNull(a).get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AccessorDelegate() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            Func<int, int> b = a.Next;
            int r = b(1) * 10 + b(2);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          value = 0;
          get_N() {
            return this.value + 1 | 0;
          }
          set_N(value) {
            this.value = value * 2 | 0;
          }
          Next(v) {
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const callback = CreateDelegate(a, ($t, ...$a) => EnsureNotNull($t).Next(...$a), "[Example]Probe/C::Next|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          const r = callback(1) * 10 + callback(2) | 0;
          await 0;
          return r * 10 + a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AccessorClosure() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            Func<int, int> b = v => a.Next(v);
            int r = b(1) * 10 + b(2);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure2_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass2_0", "System.Object"], Probe$Closure2_0.prototype, null);
          }
          a = null;
          $lambda$Run$0(v) {
            return EnsureNotNull(EnsureNotNull(this).a).Next(v);
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          value = 0;
          get_N() {
            return this.value + 1 | 0;
          }
          set_N(value) {
            this.value = value * 2 | 0;
          }
          Next(v) {
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const value = new Probe$Closure2_0;
          const c = new C;
          c.set_N(x);
          value.a = c;
          await 0;
          const r = value.$lambda$Run$0(1) * 10 + value.$lambda$Run$0(2) | 0;
          await 0;
          return r * 10 + EnsureNotNull(value.a).get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AccessorLocal() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int Call() => a.Next(x);
            int r = Call() + Call();
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          value = 0;
          get_N() {
            return this.value + 1 | 0;
          }
          set_N(value) {
            this.value = value * 2 | 0;
          }
          Next(v) {
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          function Call() {
            return a.Next(x);
          }
          const a = new C;
          a.set_N(x);
          await 0;
          const r = Call() + Call() | 0;
          await 0;
          return r * 10 + a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AccessorForeach() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = 0;
            foreach (var b in new[]
            {
                a,
                a
            }

            )
                r += b.Next(1);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          value = 0;
          get_N() {
            return this.value + 1 | 0;
          }
          set_N(value) {
            this.value = value * 2 | 0;
          }
          Next(v) {
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          let r = 0;
          const array = CreateArray(null, 2, "Probe/C", null);
          SetArrayElement(array, 0, a, false);
          SetArrayElement(array, 1, a, false);
          for (let i = 0; i < array.length; i++) {
            r = r + EnsureNotNull(GetArrayElement(array, i, false)).Next(1) | 0;
          }
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            object b = a;
            int r = ((C)b).Next(2);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          value = 0;
          get_N() {
            return this.value + 1 | 0;
          }
          set_N(value) {
            this.value = value * 2 | 0;
          }
          Next(v) {
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const r = a.Next(2);
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            object b = a;
            int r = b is I item ? item.Next(x) : 0;
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Run$State2 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__2", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State2.prototype, Probe$Run$State2.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $local$a$2 = null;
          $local$r$3 = 0;
          $state = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State2;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$local$a$2 = $source.$local$a$2;
            $c.$local$r$3 = $source.$local$r$3;
            $c.$state = $source.$state;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let value3;
            let result;
            let result2;
            let merged;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1;
                    break $join0;
                  }
                  const c = new C;
                  const x2 = this.x;
                  c.set_N(x2);
                  this.$local$a$2 = c;
                  result2 = Yield();
                  result = GetAwaiter(result2);
                  if (!IsAwaiterCompleted(result)) {
                    this.$state = 0;
                    this.$awaiter1 = result;
                    AwaitAsync(CreateReference(() => this.$builder, $v => {
                      this.$builder = $v;
                    }), CreateReference(() => result, $v => {
                      result = $v;
                    }), this, $sm => $sm.MoveNext());
                    return;
                  }
                } else {
                  result = this.$awaiter1;
                  this.$awaiter1 = null;
                  this.$state = -1;
                }
                GetAwaiterResult(result);
                const a = this.$local$a$2;
                const reference = CreateReference(() => this, $v => {
                  Clone($v, this);
                });
                const i = IsInstance(a, "Probe/I");
                if (i === null || !(value3 = i, 1)) {
                  merged = 0;
                } else {
                  const x = this.x;
                  merged = EnsureNotNull(value3).$i$Example_Probe_2FI$Next(x);
                }
                reference.get().$local$r$3 = merged | 0;
                result2 = Yield();
                result = GetAwaiter(result2);
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              GetAwaiterResult(result);
              value2 = this.$local$r$3 * 10 + EnsureNotNull(this.$local$a$2).get_N() | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2;
              this.$local$a$2 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2;
            this.$local$a$2 = null;
            SetAsyncResult(this.$builder, value2);
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          value = 0;
          get_N() {
            return this.value + 1 | 0;
          }
          set_N(value) {
            this.value = value * 2 | 0;
          }
          Next(v) {
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        export function Run(x) {
          x |= 0;
          let value = new Probe$Run$State2;
          value.$builder = CreateAsyncBuilder();
          value.x = x;
          value.$state = -1;
          StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
            value.$builder = $v;
          }), value, $sm => $sm.MoveNext());
          return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AccessorElement() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            C[] items = [a];
            int r = items[0].Next(2) * 10 + items[0].N;
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          value = 0;
          get_N() {
            return this.value + 1 | 0;
          }
          set_N(value) {
            this.value = value * 2 | 0;
          }
          Next(v) {
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const r = a.Next(2) * 10 + a.get_N() | 0;
          await 0;
          return r * 10 + a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AccessorList() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            List<C> items = new()
            {
                a
            };
            int r = items[0].Next(2) * 10 + items[0].N;
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          value = 0;
          get_N() {
            return this.value + 1 | 0;
          }
          set_N(value) {
            this.value = value * 2 | 0;
          }
          Next(v) {
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const value = Create("System.Collections.Generic.List<Probe/C>", null);
          Add(value, a);
          const r = EnsureNotNull(GetItem(value, 0)).Next(2) * 10 + EnsureNotNull(GetItem(value, 0)).get_N() | 0;
          await 0;
          return r * 10 + a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AccessorTuple() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            var b = (Item: a, Delta: 2);
            int r = b.Item.Next(b.Delta) * 10 + b.Item.N;
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Run$State2 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__2", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State2.prototype, Probe$Run$State2.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $local$a$2 = null;
          $local$r$3 = 0;
          $state = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State2;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$local$a$2 = $source.$local$a$2;
            $c.$local$r$3 = $source.$local$r$3;
            $c.$state = $source.$state;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            let result2;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1;
                    break $join0;
                  }
                  const c = new C;
                  const x = this.x;
                  c.set_N(x);
                  this.$local$a$2 = c;
                  result2 = Yield();
                  result = GetAwaiter(result2);
                  if (!IsAwaiterCompleted(result)) {
                    this.$state = 0;
                    this.$awaiter1 = result;
                    AwaitAsync(CreateReference(() => this.$builder, $v => {
                      this.$builder = $v;
                    }), CreateReference(() => result, $v => {
                      result = $v;
                    }), this, $sm => $sm.MoveNext());
                    return;
                  }
                } else {
                  result = this.$awaiter1;
                  this.$awaiter1 = null;
                  this.$state = -1;
                }
                GetAwaiterResult(result);
                const a = this.$local$a$2;
                this.$local$r$3 = EnsureNotNull(a).Next(2) * 10 + EnsureNotNull(a).get_N() | 0;
                result2 = Yield();
                result = GetAwaiter(result2);
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              GetAwaiterResult(result);
              value2 = this.$local$r$3 * 10 + EnsureNotNull(this.$local$a$2).get_N() | 0;
            } catch ($caught) {
              const value3 = $caught;
              this.$state = -2;
              this.$local$a$2 = null;
              SetAsyncException(this.$builder, value3);
              return;
            }
            this.$state = -2;
            this.$local$a$2 = null;
            SetAsyncResult(this.$builder, value2);
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          value = 0;
          get_N() {
            return this.value + 1 | 0;
          }
          set_N(value) {
            this.value = value * 2 | 0;
          }
          Next(v) {
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export function Run(x) {
          x |= 0;
          let value = new Probe$Run$State2;
          value.$builder = CreateAsyncBuilder();
          value.x = x;
          value.$state = -1;
          StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
            value.$builder = $v;
          }), value, $sm => $sm.MoveNext());
          return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AccessorIndexer() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = a[x++] += x;
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          value = 0;
          get_N() {
            return this.value + 1 | 0;
          }
          set_N(value) {
            this.value = value * 2 | 0;
          }
          get_Item(i) {
            return this.get_N() + i | 0;
          }
          set_Item(i, value) {
            this.set_N(value - i | 0);
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const value = x;
          x = value + 1 | 0;
          const value2 = a.get_Item(value) + x | 0;
          a.set_Item(value, value2);
          await 0;
          return value2 * 10 + a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AccessorProperty() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = a.N++ + ++a.N;
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          value = 0;
          get_N() {
            return this.value + 1 | 0;
          }
          set_N(value) {
            this.value = value * 2 | 0;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const n = a.get_N();
          a.set_N(n + 1 | 0);
          const value = a.get_N() + 1 | 0;
          a.set_N(value);
          await 0;
          return (n + value) * 10 + a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AccessorArgumentOrder() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = a.Next(a.N++);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          value = 0;
          get_N() {
            return this.value + 1 | 0;
          }
          set_N(value) {
            this.value = value * 2 | 0;
          }
          Next(v) {
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const n = a.get_N();
          a.set_N(n + 1 | 0);
          const r = a.Next(n);
          await 0;
          return r * 10 + a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AccessorReceiverReplacement() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = a.Next((a = new C { N = 7 }).N);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          value = 0;
          get_N() {
            return this.value + 1 | 0;
          }
          set_N(value) {
            this.value = value * 2 | 0;
          }
          Next(v) {
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const c = new C;
          c.set_N(7);
          const n = c.get_N();
          const r = a.Next(n);
          await 0;
          return r * 10 + c.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            dynamic b = a;
            int r = (int)b.Next(x);
            await Task.Yield();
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
          value = 0;
          get_N() {
            return this.value + 1 | 0;
          }
          set_N(value) {
            this.value = value * 2 | 0;
          }
          Next(v) {
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        DynamicRegisterMember(C.prototype, 1708, "Next", "Next", 1, null, ["System.Int32"], [1], "System.Int32", [["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"]], null, null, false);

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const r = DynamicConvert(DynamicInvokeMember(a, "Next", null, null, [x], ["System.Int32"], null), "System.Int32", 16, 1, null);
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            var b = a;
            int r = b.Next(x);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor(seed) {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
            this.N = seed | 0;
          }
          N = 0;
          Next(v) {
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C(2);
          a.N = x;
          await 0;
          const r = a.Next(x);
          await 0;
          return r * 10 + a.N | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(a);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor(seed) {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
            this.N = seed | 0;
          }
          N = 0;
          Next(v) {
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        function Call(b) {
          return EnsureNotNull(b).Next(2);
        }
        export async function Run(x) {
          x |= 0;
          const a = new C(2);
          a.N = x;
          await 0;
          const r = Call(a);
          await 0;
          return r * 10 + a.N | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(ref a);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor(seed) {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
            this.N = seed | 0;
          }
          N = 0;
          Next(v) {
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        function Call(b) {
          return EnsureNotNull(b.get()).Next(2);
        }
        export async function Run(x) {
          x |= 0;
          const c = new C(2);
          c.N = x;
          let a = c;
          await 0;
          const r = Call(CreateReference(() => a, $v => {
            a = $v;
          }));
          await 0;
          return r * 10 + EnsureNotNull(a).N | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(in a);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor(seed) {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
            this.N = seed | 0;
          }
          N = 0;
          Next(v) {
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        function Call(b) {
          return EnsureNotNull(b.get()).Next(2);
        }
        export async function Run(x) {
          x |= 0;
          const c = new C(2);
          c.N = x;
          let a = c;
          await 0;
          const r = Call(CreateReference(() => a, $v => {
            a = $v;
          }));
          await 0;
          return r * 10 + EnsureNotNull(a).N | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            I b = a;
            int r = b.Next(1) * 10 + b.Next(2);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor(seed) {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
            this.N = seed | 0;
          }
          N = 0;
          Next(v) {
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C(2);
          a.N = x;
          await 0;
          const r = a.$i$Example_Probe_2FI$Next(1) * 10 + a.$i$Example_Probe_2FI$Next(2) | 0;
          await 0;
          return r * 10 + a.N | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(a);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor(seed) {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
            this.N = seed | 0;
          }
          N = 0;
          Next(v) {
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        function Call(b) {
          return EnsureNotNull(b).$i$Example_Probe_2FI$Next(2);
        }
        export async function Run(x) {
          x |= 0;
          const a = new C(2);
          a.N = x;
          await 0;
          const r = Call(a);
          await 0;
          return r * 10 + a.N | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(a);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor(seed) {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
            this.N = seed | 0;
          }
          N = 0;
          Next(v) {
            const value = this.N + v | 0;
            this.N = value;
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
        export async function Run(x) {
          x |= 0;
          const a = new C(2);
          a.N = x;
          await 0;
          const r = Call(a);
          await 0;
          return r * 10 + a.N | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(ref a);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor(seed) {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
            this.N = seed | 0;
          }
          N = 0;
          Next(v) {
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        function Call(b) {
          return EnsureNotNull(b.get()).$i$Example_Probe_2FI$Next(2);
        }
        export async function Run(x) {
          x |= 0;
          const c = new C(2);
          c.N = x;
          let a = c;
          await 0;
          const r = Call(CreateReference(() => a, $v => {
            a = $v;
          }));
          await 0;
          return r * 10 + EnsureNotNull(a).N | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(in a);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor(seed) {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
            this.N = seed | 0;
          }
          N = 0;
          Next(v) {
            const value = this.N + v | 0;
            this.N = value;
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
        export async function Run(x) {
          x |= 0;
          const c = new C(2);
          c.N = x;
          let a = c;
          await 0;
          const r = Call(CreateReference(() => a, $v => {
            a = $v;
          }));
          await 0;
          return r * 10 + EnsureNotNull(a).N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PrimaryDelegate() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            Func<int, int> b = a.Next;
            int r = b(1) * 10 + b(2);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor(seed) {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
            this.N = seed | 0;
          }
          N = 0;
          Next(v) {
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C(2);
          a.N = x;
          await 0;
          const callback = CreateDelegate(a, ($t, ...$a) => EnsureNotNull($t).Next(...$a), "[Example]Probe/C::Next|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          const r = callback(1) * 10 + callback(2) | 0;
          await 0;
          return r * 10 + a.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PrimaryClosure() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            Func<int, int> b = v => a.Next(v);
            int r = b(1) * 10 + b(2);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure2_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass2_0", "System.Object"], Probe$Closure2_0.prototype, null);
          }
          a = null;
          $lambda$Run$0(v) {
            return EnsureNotNull(EnsureNotNull(this).a).Next(v);
          }
        }

        class C {
          constructor(seed) {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
            this.N = seed | 0;
          }
          N = 0;
          Next(v) {
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const value = new Probe$Closure2_0;
          const c = new C(2);
          c.N = x;
          value.a = c;
          await 0;
          const r = value.$lambda$Run$0(1) * 10 + value.$lambda$Run$0(2) | 0;
          await 0;
          return r * 10 + EnsureNotNull(value.a).N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PrimaryLocal() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int Call() => a.Next(x);
            int r = Call() + Call();
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor(seed) {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
            this.N = seed | 0;
          }
          N = 0;
          Next(v) {
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          function Call() {
            return a.Next(x);
          }
          const a = new C(2);
          a.N = x;
          await 0;
          const r = Call() + Call() | 0;
          await 0;
          return r * 10 + a.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PrimaryForeach() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = 0;
            foreach (var b in new[]
            {
                a,
                a
            }

            )
                r += b.Next(1);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor(seed) {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
            this.N = seed | 0;
          }
          N = 0;
          Next(v) {
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C(2);
          a.N = x;
          await 0;
          let r = 0;
          const array = CreateArray(null, 2, "Probe/C", null);
          SetArrayElement(array, 0, a, false);
          SetArrayElement(array, 1, a, false);
          for (let i = 0; i < array.length; i++) {
            r = r + EnsureNotNull(GetArrayElement(array, i, false)).Next(1) | 0;
          }
          await 0;
          return r * 10 + a.N | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            object b = a;
            int r = ((C)b).Next(2);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor(seed) {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
            this.N = seed | 0;
          }
          N = 0;
          Next(v) {
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C(2);
          a.N = x;
          await 0;
          const r = a.Next(2);
          await 0;
          return r * 10 + a.N | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            object b = a;
            int r = b is I item ? item.Next(x) : 0;
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Run$State2 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__2", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State2.prototype, Probe$Run$State2.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $local$a$2 = null;
          $local$r$3 = 0;
          $state = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State2;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$local$a$2 = $source.$local$a$2;
            $c.$local$r$3 = $source.$local$r$3;
            $c.$state = $source.$state;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let value3;
            let result;
            let result2;
            let merged;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1;
                    break $join0;
                  }
                  const c = new C(2);
                  const x2 = this.x;
                  c.N = x2 | 0;
                  this.$local$a$2 = c;
                  result2 = Yield();
                  result = GetAwaiter(result2);
                  if (!IsAwaiterCompleted(result)) {
                    this.$state = 0;
                    this.$awaiter1 = result;
                    AwaitAsync(CreateReference(() => this.$builder, $v => {
                      this.$builder = $v;
                    }), CreateReference(() => result, $v => {
                      result = $v;
                    }), this, $sm => $sm.MoveNext());
                    return;
                  }
                } else {
                  result = this.$awaiter1;
                  this.$awaiter1 = null;
                  this.$state = -1;
                }
                GetAwaiterResult(result);
                const a = this.$local$a$2;
                const reference = CreateReference(() => this, $v => {
                  Clone($v, this);
                });
                const i = IsInstance(a, "Probe/I");
                if (i === null || !(value3 = i, 1)) {
                  merged = 0;
                } else {
                  const x = this.x;
                  merged = EnsureNotNull(value3).$i$Example_Probe_2FI$Next(x);
                }
                reference.get().$local$r$3 = merged | 0;
                result2 = Yield();
                result = GetAwaiter(result2);
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              GetAwaiterResult(result);
              value2 = this.$local$r$3 * 10 + EnsureNotNull(this.$local$a$2).N | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2;
              this.$local$a$2 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2;
            this.$local$a$2 = null;
            SetAsyncResult(this.$builder, value2);
          }
        }

        class C {
          constructor(seed) {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
            this.N = seed | 0;
          }
          N = 0;
          Next(v) {
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        export function Run(x) {
          x |= 0;
          let value = new Probe$Run$State2;
          value.$builder = CreateAsyncBuilder();
          value.x = x;
          value.$state = -1;
          StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
            value.$builder = $v;
          }), value, $sm => $sm.MoveNext());
          return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PrimaryElement() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            C[] items = [a];
            int r = items[0].Next(2) * 10 + items[0].N;
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor(seed) {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
            this.N = seed | 0;
          }
          N = 0;
          Next(v) {
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C(2);
          a.N = x;
          await 0;
          const r = a.Next(2) * 10 + a.N | 0;
          await 0;
          return r * 10 + a.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PrimaryList() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            List<C> items = new()
            {
                a
            };
            int r = items[0].Next(2) * 10 + items[0].N;
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor(seed) {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
            this.N = seed | 0;
          }
          N = 0;
          Next(v) {
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C(2);
          a.N = x;
          await 0;
          const value = Create("System.Collections.Generic.List<Probe/C>", null);
          Add(value, a);
          const r = EnsureNotNull(GetItem(value, 0)).Next(2) * 10 + EnsureNotNull(GetItem(value, 0)).N | 0;
          await 0;
          return r * 10 + a.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PrimaryTuple() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            var b = (Item: a, Delta: 2);
            int r = b.Item.Next(b.Delta) * 10 + b.Item.N;
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Run$State2 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__2", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State2.prototype, Probe$Run$State2.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $local$a$2 = null;
          $local$r$3 = 0;
          $state = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State2;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$local$a$2 = $source.$local$a$2;
            $c.$local$r$3 = $source.$local$r$3;
            $c.$state = $source.$state;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            let result2;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1;
                    break $join0;
                  }
                  const c = new C(2);
                  const x = this.x;
                  c.N = x | 0;
                  this.$local$a$2 = c;
                  result2 = Yield();
                  result = GetAwaiter(result2);
                  if (!IsAwaiterCompleted(result)) {
                    this.$state = 0;
                    this.$awaiter1 = result;
                    AwaitAsync(CreateReference(() => this.$builder, $v => {
                      this.$builder = $v;
                    }), CreateReference(() => result, $v => {
                      result = $v;
                    }), this, $sm => $sm.MoveNext());
                    return;
                  }
                } else {
                  result = this.$awaiter1;
                  this.$awaiter1 = null;
                  this.$state = -1;
                }
                GetAwaiterResult(result);
                const a = this.$local$a$2;
                this.$local$r$3 = EnsureNotNull(a).Next(2) * 10 + EnsureNotNull(a).N | 0;
                result2 = Yield();
                result = GetAwaiter(result2);
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              GetAwaiterResult(result);
              value2 = this.$local$r$3 * 10 + EnsureNotNull(this.$local$a$2).N | 0;
            } catch ($caught) {
              const value3 = $caught;
              this.$state = -2;
              this.$local$a$2 = null;
              SetAsyncException(this.$builder, value3);
              return;
            }
            this.$state = -2;
            this.$local$a$2 = null;
            SetAsyncResult(this.$builder, value2);
          }
        }

        class C {
          constructor(seed) {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
            this.N = seed | 0;
          }
          N = 0;
          Next(v) {
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        export function Run(x) {
          x |= 0;
          let value = new Probe$Run$State2;
          value.$builder = CreateAsyncBuilder();
          value.x = x;
          value.$state = -1;
          StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
            value.$builder = $v;
          }), value, $sm => $sm.MoveNext());
          return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PrimaryIndexer() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = a[x++] += x;
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor(seed) {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
            this.N = seed | 0;
          }
          N = 0;
          get_Item(i) {
            return this.N + i | 0;
          }
          set_Item(i, value) {
            this.N = value - i | 0;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C(2);
          a.N = x;
          await 0;
          const value = x;
          x = value + 1 | 0;
          const value2 = a.get_Item(value) + x | 0;
          a.set_Item(value, value2);
          await 0;
          return value2 * 10 + a.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PrimaryProperty() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = a.N++ + ++a.N;
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor(seed) {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
            this.N = seed | 0;
          }
          N = 0;
        }

        export async function Run(x) {
          x |= 0;
          const a = new C(2);
          a.N = x;
          await 0;
          const n = a.N;
          a.N = n + 1 | 0;
          const value = a.N + 1 | 0;
          a.N = value;
          await 0;
          return (n + value) * 10 + a.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PrimaryArgumentOrder() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = a.Next(a.N++);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor(seed) {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
            this.N = seed | 0;
          }
          N = 0;
          Next(v) {
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C(2);
          a.N = x;
          await 0;
          const n = a.N;
          a.N = n + 1 | 0;
          const r = a.Next(n);
          await 0;
          return r * 10 + a.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PrimaryReceiverReplacement() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = a.Next((a = new C { N = 7 }).N);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor(seed) {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
            this.N = seed | 0;
          }
          N = 0;
          Next(v) {
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C(2);
          a.N = x;
          await 0;
          const c = new C(2);
          c.N = 7;
          const n = c.N;
          const r = a.Next(n);
          await 0;
          return r * 10 + c.N | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            dynamic b = a;
            int r = (int)b.Next(x);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { DynamicConvert, DynamicInvokeMember, DynamicRegisterMember } from "./bcl/DynamicModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor(seed) {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
            this.N = seed | 0;
          }
          N = 0;
          Next(v) {
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        DynamicRegisterMember(C.prototype, 1708, "Next", "Next", 1, null, ["System.Int32"], [1], "System.Int32", [["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"]], null, null, false);

        export async function Run(x) {
          x |= 0;
          const a = new C(2);
          a.N = x;
          await 0;
          const r = DynamicConvert(DynamicInvokeMember(a, "Next", null, null, [x], ["System.Int32"], null), "System.Int32", 16, 1, null);
          await 0;
          return r * 10 + a.N | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            var b = a;
            int r = b.Next(x);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const r = a.Next(x);
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(a);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        function Call(b) {
          return EnsureNotNull(b).Next(2);
        }
        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const r = Call(a);
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(ref a);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        function Call(b) {
          return EnsureNotNull(b.get()).Next(2);
        }
        export async function Run(x) {
          x |= 0;
          const c = new C;
          c.set_N(x);
          let a = c;
          await 0;
          const r = Call(CreateReference(() => a, $v => {
            a = $v;
          }));
          await 0;
          return r * 10 + EnsureNotNull(a).get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(in a);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        function Call(b) {
          return EnsureNotNull(b.get()).Next(2);
        }
        export async function Run(x) {
          x |= 0;
          const c = new C;
          c.set_N(x);
          let a = c;
          await 0;
          const r = Call(CreateReference(() => a, $v => {
            a = $v;
          }));
          await 0;
          return r * 10 + EnsureNotNull(a).get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            I b = a;
            int r = b.Next(1) * 10 + b.Next(2);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const r = a.$i$Example_Probe_2FI$Next(1) * 10 + a.$i$Example_Probe_2FI$Next(2) | 0;
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(a);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        function Call(b) {
          return EnsureNotNull(b).$i$Example_Probe_2FI$Next(2);
        }
        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const r = Call(a);
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(a);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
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
        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const r = Call(a);
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(ref a);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        function Call(b) {
          return EnsureNotNull(b.get()).$i$Example_Probe_2FI$Next(2);
        }
        export async function Run(x) {
          x |= 0;
          const c = new C;
          c.set_N(x);
          let a = c;
          await 0;
          const r = Call(CreateReference(() => a, $v => {
            a = $v;
          }));
          await 0;
          return r * 10 + EnsureNotNull(a).get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = Call(in a);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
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
        export async function Run(x) {
          x |= 0;
          const c = new C;
          c.set_N(x);
          let a = c;
          await 0;
          const r = Call(CreateReference(() => a, $v => {
            a = $v;
          }));
          await 0;
          return r * 10 + EnsureNotNull(a).get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task VirtualDelegate() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            Func<int, int> b = a.Next;
            int r = b(1) * 10 + b(2);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const callback = CreateDelegate(a, ($t, ...$a) => EnsureNotNull($t).Next(...$a), "[Example]Probe/C::Next|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          const r = callback(1) * 10 + callback(2) | 0;
          await 0;
          return r * 10 + a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task VirtualClosure() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            Func<int, int> b = v => a.Next(v);
            int r = b(1) * 10 + b(2);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure2_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass2_0", "System.Object"], Probe$Closure2_0.prototype, null);
          }
          a = null;
          $lambda$Run$0(v) {
            return EnsureNotNull(EnsureNotNull(this).a).Next(v);
          }
        }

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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const value = new Probe$Closure2_0;
          const c = new C;
          c.set_N(x);
          value.a = c;
          await 0;
          const r = value.$lambda$Run$0(1) * 10 + value.$lambda$Run$0(2) | 0;
          await 0;
          return r * 10 + EnsureNotNull(value.a).get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task VirtualLocal() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int Call() => a.Next(x);
            int r = Call() + Call();
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          function Call() {
            return a.Next(x);
          }
          const a = new C;
          a.set_N(x);
          await 0;
          const r = Call() + Call() | 0;
          await 0;
          return r * 10 + a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task VirtualForeach() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = 0;
            foreach (var b in new[]
            {
                a,
                a
            }

            )
                r += b.Next(1);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          let r = 0;
          const array = CreateArray(null, 2, "Probe/C", null);
          SetArrayElement(array, 0, a, false);
          SetArrayElement(array, 1, a, false);
          for (let i = 0; i < array.length; i++) {
            r = r + EnsureNotNull(GetArrayElement(array, i, false)).Next(1) | 0;
          }
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            object b = a;
            int r = ((C)b).Next(2);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const r = a.Next(2);
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            object b = a;
            int r = b is I item ? item.Next(x) : 0;
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Run$State2 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__2", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State2.prototype, Probe$Run$State2.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $local$a$2 = null;
          $local$r$3 = 0;
          $state = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State2;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$local$a$2 = $source.$local$a$2;
            $c.$local$r$3 = $source.$local$r$3;
            $c.$state = $source.$state;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let value3;
            let result;
            let result2;
            let merged;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1;
                    break $join0;
                  }
                  const c = new C;
                  const x2 = this.x;
                  c.set_N(x2);
                  this.$local$a$2 = c;
                  result2 = Yield();
                  result = GetAwaiter(result2);
                  if (!IsAwaiterCompleted(result)) {
                    this.$state = 0;
                    this.$awaiter1 = result;
                    AwaitAsync(CreateReference(() => this.$builder, $v => {
                      this.$builder = $v;
                    }), CreateReference(() => result, $v => {
                      result = $v;
                    }), this, $sm => $sm.MoveNext());
                    return;
                  }
                } else {
                  result = this.$awaiter1;
                  this.$awaiter1 = null;
                  this.$state = -1;
                }
                GetAwaiterResult(result);
                const a = this.$local$a$2;
                const reference = CreateReference(() => this, $v => {
                  Clone($v, this);
                });
                const i = IsInstance(a, "Probe/I");
                if (i === null || !(value3 = i, 1)) {
                  merged = 0;
                } else {
                  const x = this.x;
                  merged = EnsureNotNull(value3).$i$Example_Probe_2FI$Next(x);
                }
                reference.get().$local$r$3 = merged | 0;
                result2 = Yield();
                result = GetAwaiter(result2);
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              GetAwaiterResult(result);
              value2 = this.$local$r$3 * 10 + EnsureNotNull(this.$local$a$2).get_N() | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2;
              this.$local$a$2 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2;
            this.$local$a$2 = null;
            SetAsyncResult(this.$builder, value2);
          }
        }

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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        export function Run(x) {
          x |= 0;
          let value = new Probe$Run$State2;
          value.$builder = CreateAsyncBuilder();
          value.x = x;
          value.$state = -1;
          StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
            value.$builder = $v;
          }), value, $sm => $sm.MoveNext());
          return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task VirtualElement() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            C[] items = [a];
            int r = items[0].Next(2) * 10 + items[0].N;
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const r = a.Next(2) * 10 + a.get_N() | 0;
          await 0;
          return r * 10 + a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task VirtualList() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            List<C> items = new()
            {
                a
            };
            int r = items[0].Next(2) * 10 + items[0].N;
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/ListT1Module.js";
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const value = Create("System.Collections.Generic.List<Probe/C>", null);
          Add(value, a);
          const r = EnsureNotNull(GetItem(value, 0)).Next(2) * 10 + EnsureNotNull(GetItem(value, 0)).get_N() | 0;
          await 0;
          return r * 10 + a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task VirtualTuple() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            var b = (Item: a, Delta: 2);
            int r = b.Item.Next(b.Delta) * 10 + b.Item.N;
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Run$State2 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__2", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State2.prototype, Probe$Run$State2.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $local$a$2 = null;
          $local$r$3 = 0;
          $state = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State2;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$local$a$2 = $source.$local$a$2;
            $c.$local$r$3 = $source.$local$r$3;
            $c.$state = $source.$state;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            let result2;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1;
                    break $join0;
                  }
                  const c = new C;
                  const x = this.x;
                  c.set_N(x);
                  this.$local$a$2 = c;
                  result2 = Yield();
                  result = GetAwaiter(result2);
                  if (!IsAwaiterCompleted(result)) {
                    this.$state = 0;
                    this.$awaiter1 = result;
                    AwaitAsync(CreateReference(() => this.$builder, $v => {
                      this.$builder = $v;
                    }), CreateReference(() => result, $v => {
                      result = $v;
                    }), this, $sm => $sm.MoveNext());
                    return;
                  }
                } else {
                  result = this.$awaiter1;
                  this.$awaiter1 = null;
                  this.$state = -1;
                }
                GetAwaiterResult(result);
                const a = this.$local$a$2;
                this.$local$r$3 = EnsureNotNull(a).Next(2) * 10 + EnsureNotNull(a).get_N() | 0;
                result2 = Yield();
                result = GetAwaiter(result2);
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              GetAwaiterResult(result);
              value2 = this.$local$r$3 * 10 + EnsureNotNull(this.$local$a$2).get_N() | 0;
            } catch ($caught) {
              const value3 = $caught;
              this.$state = -2;
              this.$local$a$2 = null;
              SetAsyncException(this.$builder, value3);
              return;
            }
            this.$state = -2;
            this.$local$a$2 = null;
            SetAsyncResult(this.$builder, value2);
          }
        }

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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export function Run(x) {
          x |= 0;
          let value = new Probe$Run$State2;
          value.$builder = CreateAsyncBuilder();
          value.x = x;
          value.$state = -1;
          StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
            value.$builder = $v;
          }), value, $sm => $sm.MoveNext());
          return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task VirtualIndexer() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = a[x++] += x;
            await Task.Yield();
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
          get_Item(i) {
            return this.get_N() + i | 0;
          }
          set_Item(i, value) {
            this.set_N(value - i | 0);
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const value = x;
          x = value + 1 | 0;
          const value2 = a.get_Item(value) + x | 0;
          a.set_Item(value, value2);
          await 0;
          return value2 * 10 + a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task VirtualProperty() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = a.N++ + ++a.N;
            await Task.Yield();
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
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const n = a.get_N();
          a.set_N(n + 1 | 0);
          const value = a.get_N() + 1 | 0;
          a.set_N(value);
          await 0;
          return (n + value) * 10 + a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task VirtualArgumentOrder() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = a.Next(a.N++);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const n = a.get_N();
          a.set_N(n + 1 | 0);
          const r = a.Next(n);
          await 0;
          return r * 10 + a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task VirtualReceiverReplacement() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            int r = a.Next((a = new C { N = 7 }).N);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const c = new C;
          c.set_N(7);
          const n = c.get_N();
          const r = a.Next(n);
          await 0;
          return r * 10 + c.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C
            {
                N = x
            };
            await Task.Yield();
            dynamic b = a;
            int r = (int)b.Next(x);
            await Task.Yield();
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
            const value = this.get_N() + v | 0;
            this.set_N(value);
            return value;
          }
        }

        DynamicRegisterMember(C.prototype, 1708, "Next", "Next", 1, null, ["System.Int32"], [1], "System.Int32", [["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"]], null, null, false);

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.set_N(x);
          await 0;
          const r = DynamicConvert(DynamicInvokeMember(a, "Next", null, null, [x], ["System.Int32"], null), "System.Int32", 16, 1, null);
          await 0;
          return r * 10 + a.get_N() | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C<int>
            {
                N = x
            };
            await Task.Yield();
            var b = a;
            int r = b.Next(x);
            await Task.Yield();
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
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.N = x;
          await 0;
          const r = a.Next(x);
          await 0;
          return r * 10 + a.N | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C<int>
            {
                N = x
            };
            await Task.Yield();
            int r = Call(a);
            await Task.Yield();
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
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        function Call(b) {
          return EnsureNotNull(b).Next(2);
        }
        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.N = x;
          await 0;
          const r = Call(a);
          await 0;
          return r * 10 + a.N | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C<int>
            {
                N = x
            };
            await Task.Yield();
            int r = Call(ref a);
            await Task.Yield();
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
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        function Call(b) {
          return EnsureNotNull(b.get()).Next(2);
        }
        export async function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          let a = c;
          await 0;
          const r = Call(CreateReference(() => a, $v => {
            a = $v;
          }));
          await 0;
          return r * 10 + EnsureNotNull(a).N | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C<int>
            {
                N = x
            };
            await Task.Yield();
            int r = Call(in a);
            await Task.Yield();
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
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        function Call(b) {
          return EnsureNotNull(b.get()).Next(2);
        }
        export async function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          let a = c;
          await 0;
          const r = Call(CreateReference(() => a, $v => {
            a = $v;
          }));
          await 0;
          return r * 10 + EnsureNotNull(a).N | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C<int>
            {
                N = x
            };
            await Task.Yield();
            I b = a;
            int r = b.Next(1) * 10 + b.Next(2);
            await Task.Yield();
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
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.N = x;
          await 0;
          const r = a.$i$Example_Probe_2FI$Next(1) * 10 + a.$i$Example_Probe_2FI$Next(2) | 0;
          await 0;
          return r * 10 + a.N | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C<int>
            {
                N = x
            };
            await Task.Yield();
            int r = Call(a);
            await Task.Yield();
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
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        function Call(b) {
          return EnsureNotNull(b).$i$Example_Probe_2FI$Next(2);
        }
        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.N = x;
          await 0;
          const r = Call(a);
          await 0;
          return r * 10 + a.N | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C<int>
            {
                N = x
            };
            await Task.Yield();
            int r = Call(a);
            await Task.Yield();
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
            const value = this.N + v | 0;
            this.N = value;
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
        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.N = x;
          await 0;
          const r = Call(a);
          await 0;
          return r * 10 + a.N | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C<int>
            {
                N = x
            };
            await Task.Yield();
            int r = Call(ref a);
            await Task.Yield();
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
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        function Call(b) {
          return EnsureNotNull(b.get()).$i$Example_Probe_2FI$Next(2);
        }
        export async function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          let a = c;
          await 0;
          const r = Call(CreateReference(() => a, $v => {
            a = $v;
          }));
          await 0;
          return r * 10 + EnsureNotNull(a).N | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C<int>
            {
                N = x
            };
            await Task.Yield();
            int r = Call(in a);
            await Task.Yield();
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
            const value = this.N + v | 0;
            this.N = value;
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
        export async function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          let a = c;
          await 0;
          const r = Call(CreateReference(() => a, $v => {
            a = $v;
          }));
          await 0;
          return r * 10 + EnsureNotNull(a).N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task GenericDelegate() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C<int>
            {
                N = x
            };
            await Task.Yield();
            Func<int, int> b = a.Next;
            int r = b(1) * 10 + b(2);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C<System.Int32>", "Probe/I", "System.Object"], C.prototype, null, "Probe/C<int32>");
          }
          Data = 0;
          N = 0;
          Next(v) {
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.N = x;
          await 0;
          const callback = CreateDelegate(a, ($t, ...$a) => EnsureNotNull($t).Next(...$a), "[Example]Probe/C`1::Next|32/0/1/int32<int32>|<int32>", "System.Func<System.Int32, System.Int32>", 2, 1);
          const r = callback(1) * 10 + callback(2) | 0;
          await 0;
          return r * 10 + a.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task GenericClosure() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C<int>
            {
                N = x
            };
            await Task.Yield();
            Func<int, int> b = v => a.Next(v);
            int r = b(1) * 10 + b(2);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure2_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass2_0", "System.Object"], Probe$Closure2_0.prototype, null);
          }
          a = null;
          $lambda$Run$0(v) {
            return EnsureNotNull(EnsureNotNull(this).a).Next(v);
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C<System.Int32>", "Probe/I", "System.Object"], C.prototype, null, "Probe/C<int32>");
          }
          Data = 0;
          N = 0;
          Next(v) {
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const value = new Probe$Closure2_0;
          const c = new C;
          c.N = x;
          value.a = c;
          await 0;
          const r = value.$lambda$Run$0(1) * 10 + value.$lambda$Run$0(2) | 0;
          await 0;
          return r * 10 + EnsureNotNull(value.a).N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task GenericLocal() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C<int>
            {
                N = x
            };
            await Task.Yield();
            int Call() => a.Next(x);
            int r = Call() + Call();
            await Task.Yield();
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
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          function Call() {
            return a.Next(x);
          }
          const a = new C;
          a.N = x;
          await 0;
          const r = Call() + Call() | 0;
          await 0;
          return r * 10 + a.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task GenericForeach() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C<int>
            {
                N = x
            };
            await Task.Yield();
            int r = 0;
            foreach (var b in new[]
            {
                a,
                a
            }

            )
                r += b.Next(1);
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C<System.Int32>", "Probe/I", "System.Object"], C.prototype, null, "Probe/C<int32>");
          }
          Data = 0;
          N = 0;
          Next(v) {
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.N = x;
          await 0;
          let r = 0;
          const array = CreateArray(null, 2, "Probe/C<System.Int32>", null);
          SetArrayElement(array, 0, a, false);
          SetArrayElement(array, 1, a, false);
          for (let i = 0; i < array.length; i++) {
            r = r + EnsureNotNull(GetArrayElement(array, i, false)).Next(1) | 0;
          }
          await 0;
          return r * 10 + a.N | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C<int>
            {
                N = x
            };
            await Task.Yield();
            object b = a;
            int r = ((C<int>)b).Next(2);
            await Task.Yield();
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
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.N = x;
          await 0;
          const r = a.Next(2);
          await 0;
          return r * 10 + a.N | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C<int>
            {
                N = x
            };
            await Task.Yield();
            object b = a;
            int r = b is I item ? item.Next(x) : 0;
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Run$State2 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__2", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State2.prototype, Probe$Run$State2.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $local$a$2 = null;
          $local$r$3 = 0;
          $state = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State2;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$local$a$2 = $source.$local$a$2;
            $c.$local$r$3 = $source.$local$r$3;
            $c.$state = $source.$state;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let value3;
            let result;
            let result2;
            let merged;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1;
                    break $join0;
                  }
                  const c = new C;
                  const x2 = this.x;
                  c.N = x2 | 0;
                  this.$local$a$2 = c;
                  result2 = Yield();
                  result = GetAwaiter(result2);
                  if (!IsAwaiterCompleted(result)) {
                    this.$state = 0;
                    this.$awaiter1 = result;
                    AwaitAsync(CreateReference(() => this.$builder, $v => {
                      this.$builder = $v;
                    }), CreateReference(() => result, $v => {
                      result = $v;
                    }), this, $sm => $sm.MoveNext());
                    return;
                  }
                } else {
                  result = this.$awaiter1;
                  this.$awaiter1 = null;
                  this.$state = -1;
                }
                GetAwaiterResult(result);
                const a = this.$local$a$2;
                const reference = CreateReference(() => this, $v => {
                  Clone($v, this);
                });
                const i = IsInstance(a, "Probe/I");
                if (i === null || !(value3 = i, 1)) {
                  merged = 0;
                } else {
                  const x = this.x;
                  merged = EnsureNotNull(value3).$i$Example_Probe_2FI$Next(x);
                }
                reference.get().$local$r$3 = merged | 0;
                result2 = Yield();
                result = GetAwaiter(result2);
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              GetAwaiterResult(result);
              value2 = this.$local$r$3 * 10 + EnsureNotNull(this.$local$a$2).N | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2;
              this.$local$a$2 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2;
            this.$local$a$2 = null;
            SetAsyncResult(this.$builder, value2);
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C<System.Int32>", "Probe/I", "System.Object"], C.prototype, null, "Probe/C<int32>");
          }
          Data = 0;
          N = 0;
          Next(v) {
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        export function Run(x) {
          x |= 0;
          let value = new Probe$Run$State2;
          value.$builder = CreateAsyncBuilder();
          value.x = x;
          value.$state = -1;
          StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
            value.$builder = $v;
          }), value, $sm => $sm.MoveNext());
          return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task GenericElement() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C<int>
            {
                N = x
            };
            await Task.Yield();
            C<int>[] items = [a];
            int r = items[0].Next(2) * 10 + items[0].N;
            await Task.Yield();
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
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.N = x;
          await 0;
          const r = a.Next(2) * 10 + a.N | 0;
          await 0;
          return r * 10 + a.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task GenericList() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C<int>
            {
                N = x
            };
            await Task.Yield();
            List<C<int>> items = new()
            {
                a
            };
            int r = items[0].Next(2) * 10 + items[0].N;
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C<System.Int32>", "Probe/I", "System.Object"], C.prototype, null, "Probe/C<int32>");
          }
          Data = 0;
          N = 0;
          Next(v) {
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.N = x;
          await 0;
          const value = Create("System.Collections.Generic.List<Probe/C<System.Int32>>", null);
          Add(value, a);
          const r = EnsureNotNull(GetItem(value, 0)).Next(2) * 10 + EnsureNotNull(GetItem(value, 0)).N | 0;
          await 0;
          return r * 10 + a.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task GenericTuple() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C<int>
            {
                N = x
            };
            await Task.Yield();
            var b = (Item: a, Delta: 2);
            int r = b.Item.Next(b.Delta) * 10 + b.Item.N;
            await Task.Yield();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Run$State2 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__2", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State2.prototype, Probe$Run$State2.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $local$a$2 = null;
          $local$r$3 = 0;
          $state = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State2;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$local$a$2 = $source.$local$a$2;
            $c.$local$r$3 = $source.$local$r$3;
            $c.$state = $source.$state;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            let result2;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1;
                    break $join0;
                  }
                  const c = new C;
                  const x = this.x;
                  c.N = x | 0;
                  this.$local$a$2 = c;
                  result2 = Yield();
                  result = GetAwaiter(result2);
                  if (!IsAwaiterCompleted(result)) {
                    this.$state = 0;
                    this.$awaiter1 = result;
                    AwaitAsync(CreateReference(() => this.$builder, $v => {
                      this.$builder = $v;
                    }), CreateReference(() => result, $v => {
                      result = $v;
                    }), this, $sm => $sm.MoveNext());
                    return;
                  }
                } else {
                  result = this.$awaiter1;
                  this.$awaiter1 = null;
                  this.$state = -1;
                }
                GetAwaiterResult(result);
                const a = this.$local$a$2;
                this.$local$r$3 = EnsureNotNull(a).Next(2) * 10 + EnsureNotNull(a).N | 0;
                result2 = Yield();
                result = GetAwaiter(result2);
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              GetAwaiterResult(result);
              value2 = this.$local$r$3 * 10 + EnsureNotNull(this.$local$a$2).N | 0;
            } catch ($caught) {
              const value3 = $caught;
              this.$state = -2;
              this.$local$a$2 = null;
              SetAsyncException(this.$builder, value3);
              return;
            }
            this.$state = -2;
            this.$local$a$2 = null;
            SetAsyncResult(this.$builder, value2);
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C<System.Int32>", "Probe/I", "System.Object"], C.prototype, null, "Probe/C<int32>");
          }
          Data = 0;
          N = 0;
          Next(v) {
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        export function Run(x) {
          x |= 0;
          let value = new Probe$Run$State2;
          value.$builder = CreateAsyncBuilder();
          value.x = x;
          value.$state = -1;
          StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
            value.$builder = $v;
          }), value, $sm => $sm.MoveNext());
          return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task GenericIndexer() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C<int>
            {
                N = x
            };
            await Task.Yield();
            int r = a[x++] += x;
            await Task.Yield();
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
          get_Item(i) {
            return this.N + i | 0;
          }
          set_Item(i, value) {
            this.N = value - i | 0;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.N = x;
          await 0;
          const value = x;
          x = value + 1 | 0;
          const value2 = a.get_Item(value) + x | 0;
          a.set_Item(value, value2);
          await 0;
          return value2 * 10 + a.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task GenericProperty() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C<int>
            {
                N = x
            };
            await Task.Yield();
            int r = a.N++ + ++a.N;
            await Task.Yield();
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
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.N = x;
          await 0;
          const n = a.N;
          a.N = n + 1 | 0;
          const value = a.N + 1 | 0;
          a.N = value;
          await 0;
          return (n + value) * 10 + a.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task GenericArgumentOrder() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C<int>
            {
                N = x
            };
            await Task.Yield();
            int r = a.Next(a.N++);
            await Task.Yield();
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
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.N = x;
          await 0;
          const n = a.N;
          a.N = n + 1 | 0;
          const r = a.Next(n);
          await 0;
          return r * 10 + a.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task GenericReceiverReplacement() => Check(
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

        public static async Task<int> Run(int x)
        {
            var a = new C<int>
            {
                N = x
            };
            await Task.Yield();
            int r = a.Next((a = new C<int> { N = 7 }).N);
            await Task.Yield();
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
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.N = x;
          await 0;
          const c = new C;
          c.N = 7;
          const n = c.N;
          const r = a.Next(n);
          await 0;
          return r * 10 + c.N | 0;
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

        public static async Task<int> Run(int x)
        {
            var a = new C<int>
            {
                N = x
            };
            await Task.Yield();
            dynamic b = a;
            int r = (int)b.Next(x);
            await Task.Yield();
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
            const value = this.N + v | 0;
            this.N = value;
            return value;
          }
        }

        DynamicRegisterMember(C.prototype, 1708, "Next", "Next", 1, null, ["System.Int32"], [1], "System.Int32", [["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"]], null, null, false);

        export async function Run(x) {
          x |= 0;
          const a = new C;
          a.N = x;
          await 0;
          const r = DynamicConvert(DynamicInvokeMember(a, "Next", null, null, [x], ["System.Int32"], null), "System.Int32", 16, 1, null);
          await 0;
          return r * 10 + a.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
