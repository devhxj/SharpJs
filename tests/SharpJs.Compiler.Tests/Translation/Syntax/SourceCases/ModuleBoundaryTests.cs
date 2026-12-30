using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax.SourceCases;

public sealed class ModuleBoundaryTests : SyntaxTest
{
    [Fact]
    public Task NamedArgumentsAcrossModules() => Check(
        """
        public static int Run(int x) => Numbers.Pair(right: x++, left: ++x);
        """,
        """
        import { Pair } from "./numbers.js";

        export function Run(x) {
          x = x | 0;
          const value3 = x;
          x = value3 + 1 | 0;
          const value = value3;
          const value2 = x + 1 | 0;
          x = value2;
          return Pair(value2, value);
        }

        """u8,
        [-2, 0, 3],
        ("""
        [SharpJs.Web.Chunk("numbers.js")]
        public static class Numbers
        {
            public static int Pair(int left, int right) => left * 10 + right;
        }
        """, "numbers.js",
        """
        export function Pair(left, right) {
          left = left | 0;
          right = right | 0;
          return Math.imul(left, 10) + right | 0;
        }

        """));

    [Fact]
    public Task SharedStaticState() => Check(
        """
        public static int Run(int x)
        {
            var before = Counter.Value;
            Counter.Add(x);
            return before * 10 + Counter.Value;
        }
        """,
        """
        import { Add, get_Value } from "./counter.js";

        export function Run(x) {
          x = x | 0;
          const value = get_Value();
          Add(x);
          return Math.imul(value, 10) + get_Value() | 0;
        }

        """u8,
        [1, 2, -3, 0],
        ("""
        [SharpJs.Web.Chunk("counter.js")]
        public static class Counter
        {
            public static int Value { get; private set; } = 7;
            public static void Add(int n) => Value += n;
        }
        """, "counter.js",
        """
        import { CreateTypeInitializationError } from "./bcl/ExceptionModule.js";

        let $backing$Value = 0;
        (() => {
          try {
            $backing$Value = 7;
          } catch ($initCause) {
            throw CreateTypeInitializationError("Counter", $initCause);
          }
        })();

        export function Add(n) {
          n = n | 0;
          set_Value(get_Value() + n | 0);
        }
        export function get_Value() {
          return $backing$Value;
        }
        function set_Value(value) {
          $backing$Value = value | 0;
        }

        """));

    [Fact]
    public Task InitializationRunsOnce() => Check(
        """
        static int calls;
        public static int Next() => ++calls;
        public static int Run(int x) => Seed.Read() * 100 + Next() + x;
        """,
        """
        import { Read } from "./seed.js";

        var calls = calls ?? 0;

        export function Next() {
          calls ??= 0;
          const value = calls + 1 | 0;
          calls = value | 0;
          return value;
        }
        export function Run(x) {
          x = x | 0;
          return (Math.imul(Read(), 100) + Next() | 0) + x | 0;
        }

        """u8,
        [0, 1, 0],
        ("""
        [SharpJs.Web.Chunk("seed.js")]
        public static class Seed
        {
            static readonly int initial;
            static Seed() => initial = Probe.Next();
            public static int Read() => initial;
        }
        """, "seed.js",
        """
        import { CreateTypeInitializationError } from "./bcl/ExceptionModule.js";
        import { Next } from "./probe.js";

        let initial = 0;
        (() => {
          try {
            initial = Next() | 0;
          } catch ($initCause) {
            throw CreateTypeInitializationError("Seed", $initCause);
          }
        })();

        export function Read() {
          return initial;
        }

        """));

    [Fact]
    public Task ImportNameCollision() => Check(
        """
        public static int Run(int x)
        {
            int Read(int n) => n * 2;
            return A.Read(x) * 100 + B.Read(x) * 10 + Read(x);
        }
        """,
        """
        import { Read } from "./a.js";
        import { Read as Read$1 } from "./b.js";

        export function Run(x) {
          x = x | 0;
          function Read$a2fc3a17(n) {
            return Math.imul(n, 2);
          }
          return (Math.imul(Read(x), 100) + Math.imul(Read$1(x), 10) | 0) + Read$a2fc3a17(x) | 0;
        }

        """u8,
        [-1, 0, 3],
        ("""
        [SharpJs.Web.Chunk("a.js")]
        public static class A
        {
            public static int Read(int n) => n + 1;
        }
        """, "a.js",
        """
        export function Read(n) {
          n = n | 0;
          return n + 1 | 0;
        }

        """),
        ("""
        [SharpJs.Web.Chunk("b.js")]
        public static class B
        {
            public static int Read(int n) => n - 1;
        }
        """, "b.js",
        """
        export function Read(n) {
          n = n | 0;
          return n - 1 | 0;
        }

        """));

    [Fact]
    public Task CallbackReadsCapturedState() => Check(
        """
        public static int Run(int x) => Apply.Twice(n => n + x++, x);
        """,
        """
        import { Twice } from "./apply.js";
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
            const x = EnsureNotNull(this).x;
            EnsureNotNull(this).x = x + 1 | 0;
            return n + x | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          return Twice(CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), value.x);
        }

        """u8,
        [-3, 0, 2],
        ("""
        [SharpJs.Web.Chunk("apply.js")]
        public static class Apply
        {
            public static int Twice(System.Func<int, int> map, int n) => map(map(n));
        }
        """, "apply.js",
        """
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        export function Twice(map, n) {
          n = n | 0;
          const value = EnsureNotNull(map)(n);
          return EnsureNotNull(map)(value);
        }

        """));

    [Fact]
    public Task AwaitAcrossModules() => Check(
        """
        public static async Task<int> Run(int x)
        {
            int first = await Steps.Next(x);
            return await Steps.Next(first);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask } from "./bcl/TaskModule.js";
        import { Next } from "./steps.js";

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  result = GetAwaiter(Next(this.x));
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
                  this.$state = -1 | 0;
                }
                result = GetAwaiter(Next(GetAwaiterResult(result)));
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
              value2 = GetAwaiterResult(result);
            } catch ($caught) {
              const value3 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value3);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value2);
          }
        }

        export function Run(x) {
          x = x | 0;
          let value = new Probe$Run$State0;
          value.$builder = CreateAsyncBuilder();
          value.x = x | 0;
          value.$state = -1 | 0;
          StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
            value.$builder = $v;
          }), value, $sm => $sm.MoveNext());
          return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
        }

        """u8,
        [-3, 0, 2],
        ("""
        using System.Threading.Tasks;

        [SharpJs.Web.Chunk("steps.js")]
        public static class Steps
        {
            public static async Task<int> Next(int x)
            {
                await Task.Yield();
                return x + 1;
            }
        }
        """, "steps.js",
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Steps$Next$State0 {
          constructor() {
            RegisterType(this, ["Steps/<Next>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Steps$Next$State0.prototype, Steps$Next$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Steps$Next$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            let value3;
            const value = this.$state;
            try {
              if (value) {
                value3 = Yield();
                result = GetAwaiter(value3);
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
                this.$state = -1 | 0;
              }
              GetAwaiterResult(result);
              value2 = this.x + 1 | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value2);
          }
        }

        export function Next(x) {
          x = x | 0;
          let value = new Steps$Next$State0;
          value.$builder = CreateAsyncBuilder();
          value.x = x | 0;
          value.$state = -1 | 0;
          StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
            value.$builder = $v;
          }), value, $sm => $sm.MoveNext());
          return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
        }

        """));
}
