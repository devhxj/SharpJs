using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class LambdaTests : SyntaxTest
{
    [Fact]
    public Task StaticLambda() => Check(
        """
        public static int Run(int x)
        {
            Func<int, int> f = static n => n * 2;
            return f(x);
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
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
          $lambda$Run$0_0(n) {
            return n * 2 | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          return (Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1))(x);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ExpressionCapture() => Check(
        """
        public static int Run(int x)
        {
            Func<int, int> add = n => n + x;
            return add(5);
        }
        """,
        """
        class Probe$Closure0_0 {
          x = 0;
          $lambda$Run$0(n) {
            return n + this.x | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          return value.$lambda$Run$0(5);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task SharedCapture() => Check(
        """
        public static int Run(int x)
        {
            Action inc = () => x++;
            Func<int> read = () => x;
            int before = read();
            inc();
            return before * 10 + read();
        }
        """,
        """
        class Probe$Closure0_0 {
          x = 0;
          $lambda$Run$0() {
            const x = this.x;
            this.x = x + 1 | 0;
          }
          $lambda$Run$1() {
            return this.x;
          }
        }

        export function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const value = value2.$lambda$Run$1();
          value2.$lambda$Run$0();
          return value * 10 + value2.$lambda$Run$1() | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task BlockLambda() => Check(
        """
        public static int Run(int x)
        {
            Func<int, int> f = n =>
            {
                int a = n + x;
                return a * a;
            };
            return f(2);
        }
        """,
        """
        class Probe$Closure0_0 {
          x = 0;
          $lambda$Run$0(n) {
            const value = n + this.x | 0;
            return Math.imul(value, value);
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          return value.$lambda$Run$0(2);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task AnonymousDelegate() => Check(
        """
        public static int Run(int x)
        {
            Func<int, int> f = delegate (int n)
            {
                return n + x;
            };
            return f(2);
        }
        """,
        """
        class Probe$Closure0_0 {
          x = 0;
          $lambda$Run$0(n) {
            return n + this.x | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          return value.$lambda$Run$0(2);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task NestedLambda() => Check(
        """
        public static int Run(int x)
        {
            Func<int, Func<int, int>> make = a => b => a + b + x;
            return make(2)(3);
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          $lambda$Run$0(a) {
            const value = new Probe$Closure0_1;
            value.CS$_3C_3E8__locals1 = this;
            value.a = a | 0;
            return CreateDelegate(value, ($t, ...$a) => Probe$Closure0_1.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_1::<Run>b__1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          }
        }

        class Probe$Closure0_1 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_1", "System.Object"], Probe$Closure0_1.prototype, null);
          }
          CS$_3C_3E8__locals1 = null;
          a = 0;
          $lambda$Run$1(b) {
            return this.a + b + EnsureNotNull(this.CS$_3C_3E8__locals1).x | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          return EnsureNotNull(value.$lambda$Run$0(2))(3);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ForCapturedVariable() => Check(
        """
        public static int Run(int x)
        {
            Func<int>[] f = new Func<int>[3];
            for (int i = 0; i < 3; i++)
                f[i] = () => i + x;
            return f[0]() * 10 + f[2]();
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          $callback0 = null;
          i = 0;
          x = 0;
          $lambda$Run$0() {
            return EnsureNotNull(this).i + EnsureNotNull(this).x | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const array = CreateArray(null, 3, "System.Func<System.Int32>", null);
          value.i = 0;
          while ((value.i | 0) < 3) {
            SetArrayElement(array, value.i, value.$callback0 ??= CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/int32|", "System.Func<System.Int32>", 1, 0), false);
            const i = value.i;
            value.i = i + 1 | 0;
          }
          return EnsureNotNull(GetArrayElement(array, 0, false))() * 10 + EnsureNotNull(GetArrayElement(array, 2, false))() | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ForeachFreshVariable() => Check(
        """
        public static int Run(int x)
        {
            var f = new List<Func<int>>();
            foreach (var n in new[]
            {
                x,
                x + 1
            }

            )
                f.Add(() => n);
            return f[0]() * 10 + f[1]();
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Add, Create, GetItem } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          n = 0;
          $lambda$Run$0() {
            return this.n;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = Create("System.Collections.Generic.List<System.Func<System.Int32>>", null);
          const array = Int32Array.of(x, x + 1);
          for (let i = 0; i < array.length; i++) {
            const value2 = new Probe$Closure0_0;
            const value3 = array[i];
            value2.n = value3;
            Add(value, CreateDelegate(value2, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/int32|", "System.Func<System.Int32>", 1, 0));
          }
          return EnsureNotNull(GetItem(value, 0))() * 10 + EnsureNotNull(GetItem(value, 1))() | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task InstanceMethodGroup() => Check(
        """
        sealed class Box(int n)
        {
            public int Add(int y) => n + y;
        }

        public static int Run(int x)
        {
            Func<int, int> f = new Box(x).Add;
            return f(3);
        }
        """,
        """
        class Box {
          constructor(n) {
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          Add(y) {
            return this._3Cn_3EP + y | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          return new Box(x).Add(3);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task StaticMethodGroup() => Check(
        """
        static int Next(int n) => n + 1;

        public static int Run(int x)
        {
            Func<int, int> f = Next;
            return f(x);
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";

        class Probe$Delegates {
          static $cached$Next$0 = null;
        }

        function Next(n) {
          return n + 1 | 0;
        }
        export function Run(x) {
          x |= 0;
          return (Probe$Delegates.$cached$Next$0 ??= CreateDelegate(null, Next, "[Example]Probe::Next|0/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 1, 1))(x);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task CombineAndRemove() => Check(
        """
        public static int Run(int x)
        {
            int n = 0;
            Action a = () => n += x;
            Action b = () => n *= 2;
            Action both = a + b;
            both();
            both -= b;
            both();
            return n;
        }
        """,
        """
        import { CombineDelegates, CreateDelegate, RemoveDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          n = 0;
          x = 0;
          $lambda$Run$0() {
            const n = this.n;
            this.n = n + this.x | 0;
          }
          $lambda$Run$1() {
            const n = this.n;
            this.n = n * 2 | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          value.n = 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/void|", "System.Action", 1, 0);
          const callback2 = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__1|32/0/0/void|", "System.Action", 1, 0);
          const action = CastClass(CombineDelegates(callback, callback2), "System.Action");
          EnsureNotNull(action)();
          EnsureNotNull(CastClass(RemoveDelegate(action, callback2), "System.Action"))();
          return value.n;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task NullConditionalInvoke() => Check(
        """
        public static int Run(int x)
        {
            Func<int, int> f = x < 0 ? null : n => n + 1;
            return (f?.Invoke(x++) ?? 7) + 10 * x;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback0_0 = null;
          static $singleton = null;
          static {
            Probe$Lambdas.$singleton = new Probe$Lambdas;
          }
          $lambda$Run$0_0(n) {
            return n + 1 | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          let merged;
          let merged2;
          if (x >= 0) {
            merged = Probe$Lambdas.$callback0_0;
            if ((merged ?? null) === null) {
              merged = CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
              Probe$Lambdas.$callback0_0 = merged;
            }
          } else {
            merged = null;
          }
          if ((merged ?? null) === null) {
            merged2 = 7;
          } else {
            const value = x;
            x = value + 1 | 0;
            merged2 = EnsureNotNull(merged)(value);
          }
          return merged2 + 10 * x | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task EscapingClosure() => Check(
        """
        static Func<int> Counter(int n) => () => ++n;

        public static int Run(int x)
        {
            var next = Counter(x);
            return next() * 10 + next();
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          n = 0;
          $lambda$Counter$0() {
            const value = this.n + 1 | 0;
            this.n = value;
            return value;
          }
        }

        function Counter(n) {
          const value = new Probe$Closure0_0;
          value.n = n | 0;
          return CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Counter$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Counter>b__0|32/0/0/int32|", "System.Func<System.Int32>", 1, 0);
        }
        export function Run(x) {
          x |= 0;
          const value = Counter(x);
          return EnsureNotNull(value)() * 10 + EnsureNotNull(value)() | 0;
        }

        """u8,
        [-3, 0, 1, 4]);
}
