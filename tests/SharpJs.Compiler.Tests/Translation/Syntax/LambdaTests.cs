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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0_0(n) {
            return Math.imul(n, 2);
          }
        }

        export function Run(x) {
          x = x | 0;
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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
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
          $lambda$Run$0(n) {
            return n + EnsureNotNull(this).x | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          return CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1)(5);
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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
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
          $lambda$Run$0() {
            const x = EnsureNotNull(this).x;
            EnsureNotNull(this).x = x + 1 | 0;
          }
          $lambda$Run$1() {
            return EnsureNotNull(this).x;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value2 = Probe$Closure0_0.$new();
          value2.x = x | 0;
          const callback = CreateDelegate(value2, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/void|", "System.Action", 1, 0);
          const callback2 = CreateDelegate(value2, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__1|32/0/0/int32|", "System.Func<System.Int32>", 1, 0);
          const value = callback2();
          callback();
          return Math.imul(value, 10) + callback2() | 0;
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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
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
          $lambda$Run$0(n) {
            const value = n + EnsureNotNull(this).x | 0;
            return Math.imul(value, value);
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          return CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1)(2);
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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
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
          $lambda$Run$0(n) {
            return n + EnsureNotNull(this).x | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          return CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1)(2);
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
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(a) {
            const value = Probe$Closure0_1.$new();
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
          static $new() {
            const $o = new Probe$Closure0_1;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$1(b) {
            return (EnsureNotNull(this).a + b | 0) + EnsureNotNull(EnsureNotNull(this).CS$_3C_3E8__locals1).x | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          return EnsureNotNull(CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/System.Func`2<int32,int32><int32>|", "System.Func<System.Int32, System.Func<System.Int32, System.Int32>>", 2, 1)(2))(3);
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
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            return EnsureNotNull(this).i + EnsureNotNull(this).x | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const array = CreateArray(null, 3, "System.Func<System.Int32>", null);
          value.i = 0;
          while ((value.i | 0) < 3) {
            const value3 = array;
            const i2 = value.i;
            let merged = value.$callback0;
            if ((merged ?? null) === null) {
              const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/int32|", "System.Func<System.Int32>", 1, 0);
              const value2 = callback;
              value.$callback0 = callback;
              merged = value2;
            }
            SetArrayElement(value3, i2, merged, false);
            const i = value.i;
            value.i = i + 1 | 0;
          }
          return Math.imul(EnsureNotNull(GetArrayElement(array, 0, false))(), 10) + EnsureNotNull(GetArrayElement(array, 2, false))() | 0;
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
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            return EnsureNotNull(this).n;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Create("System.Collections.Generic.List<System.Func<System.Int32>>", null);
          const array = new Int32Array(2);
          array[0] = x;
          array[1] = x + 1 | 0;
          for (let i = 0; i < (array.length | 0); i++) {
            const value2 = Probe$Closure0_0.$new();
            const value3 = array[i];
            value2.n = value3 | 0;
            Add(value, CreateDelegate(value2, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/int32|", "System.Func<System.Int32>", 1, 0));
          }
          return Math.imul(EnsureNotNull(GetItem(value, 0))(), 10) + EnsureNotNull(GetItem(value, 1))() | 0;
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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.Object"], Box.prototype, null);
          }
          _3Cn_3EP = 0;
          static $new(n) {
            const $o = new Box;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          Add(y) {
            return EnsureNotNull(this)._3Cn_3EP + y | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          return CreateDelegate(Box.$new(x), ($t, ...$a) => Box.prototype.Add.call($t, ...$a), "[Example]Probe/Box::Add|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1)(3);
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
          x = x | 0;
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
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            const n = EnsureNotNull(this).n;
            EnsureNotNull(this).n = n + EnsureNotNull(this).x | 0;
          }
          $lambda$Run$1() {
            const n = EnsureNotNull(this).n;
            EnsureNotNull(this).n = Math.imul(n, 2) | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0_0(n) {
            return n + 1 | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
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
          return merged2 + Math.imul(10, x) | 0;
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
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Counter$0() {
            const value = EnsureNotNull(this).n + 1 | 0;
            EnsureNotNull(this).n = value | 0;
            return value;
          }
        }

        function Counter(n) {
          const value = Probe$Closure0_0.$new();
          value.n = n | 0;
          return CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Counter$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Counter>b__0|32/0/0/int32|", "System.Func<System.Int32>", 1, 0);
        }
        export function Run(x) {
          x = x | 0;
          const value = Counter(x);
          return Math.imul(EnsureNotNull(value)(), 10) + EnsureNotNull(value)() | 0;
        }

        """u8,
        [-3, 0, 1, 4]);
}
