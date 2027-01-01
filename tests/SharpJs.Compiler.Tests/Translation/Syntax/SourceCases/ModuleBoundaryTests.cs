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
          x |= 0;
          return Pair(x + 2 | 0, x);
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
          left |= 0;
          right |= 0;
          return left * 10 + right | 0;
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
          x |= 0;
          const value = get_Value();
          Add(x);
          return value * 10 + get_Value() | 0;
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
          n |= 0;
          set_Value(get_Value() + n | 0);
        }
        export function get_Value() {
          return $backing$Value;
        }
        function set_Value(value) {
          $backing$Value = value;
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
          return calls = calls + 1 | 0;
        }
        export function Run(x) {
          x |= 0;
          return Read() * 100 + Next() + x | 0;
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
        import { Read as Read$1 } from "./a.js";
        import { Read as Read$2 } from "./b.js";

        export function Run(x) {
          x |= 0;
          function Read(n) {
            return n * 2 | 0;
          }
          return Read$1(x) * 100 + Read$2(x) * 10 + Read(x) | 0;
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
          n |= 0;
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
          n |= 0;
          return n - 1 | 0;
        }

        """));

    [Fact]
    public Task ImportHiddenByIntermediateParameter() => Check(
        """
        public static int Run(int x)
        {
            int Outer(int Read, int y)
            {
                int Inner(int n) => A.Read(n) + y + x;
                return Inner(3) + Read;
            }
            return Outer(x + 1, 4);
        }
        """,
        """
        import { Read as Read$1 } from "./a.js";

        export function Run(x) {
          x |= 0;
          function Outer(Read, y) {
            function Inner(n) {
              return Read$1(n) + y + x | 0;
            }
            return Inner(3) + Read | 0;
          }
          return Outer(x + 1 | 0, 4);
        }

        """u8,
        [-1, 0, 3, int.MaxValue],
        ("""
        [SharpJs.Web.Chunk("a.js")]
        public static class A
        {
            public static int Read(int n) => n + 1;
        }
        """, "a.js",
        """
        export function Read(n) {
          n |= 0;
          return n + 1 | 0;
        }

        """));

    [Fact]
    public Task SeparateScopesKeepImportAndLocalNames() => Check(
        """
        static int Local(int x)
        {
            int Read(int n) => n * 2;
            return Read(x);
        }
        public static int Run(int x) => Local(x) + A.Read(x);
        """,
        """
        import { Read } from "./a.js";

        function Local(x) {
          function Read(n) {
            return n * 2 | 0;
          }
          return Read(x);
        }
        export function Run(x) {
          x |= 0;
          return Local(x) + Read(x) | 0;
        }

        """u8,
        [-1, 0, 3, int.MaxValue],
        ("""
        [SharpJs.Web.Chunk("a.js")]
        public static class A
        {
            public static int Read(int n) => n + 1;
        }
        """, "a.js",
        """
        export function Read(n) {
          n |= 0;
          return n + 1 | 0;
        }

        """));

    [Fact]
    public Task CallbackReadsCapturedState() => Check(
        """
        public static int Run(int x) => Apply.Twice(n => n + x++, x);
        """,
        """
        import { Twice } from "./apply.js";
        import { BindDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          $lambda$Run$0(n) {
            const x = this.x;
            this.x = x + 1 | 0;
            return n + x | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          return Twice(BindDelegate(value, value.$lambda$Run$0, "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>"), value.x);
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
          n |= 0;
          const value = EnsureNotNull(map)(n);
          return map(value);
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
        import { Next } from "./steps.js";

        export async function Run(x) {
          x |= 0;
          return await Next(await Next(x));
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
        import { StartAsync } from "./bcl/TaskModule.js";

        export function Next(x) {
          x |= 0;
          return StartAsync(() => x + 1 | 0, "System.Threading.Tasks.Task<System.Int32>");
        }

        """));
}
