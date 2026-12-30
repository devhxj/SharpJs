using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax.SourceCases;

public sealed class IndirectInvocationTests : SyntaxTest
{
    [Fact]
    public Task CallConditional() => Check(
        """
        static int Negate(int n) => -n;

        static int Twice(int n) => n * 2;

        public static unsafe int Run(int x)
        {
            delegate*<int, int> f = x < 0 ? &Negate : &Twice;
            return f(x);
        }
        """,
        """
        import { ResolveFunctionPointer } from "./bcl/MemoryModule.js";

        function Negate(n) {
          return -n | 0;
        }
        export function Run(x) {
          x = x | 0;
          return ResolveFunctionPointer(x >= 0 ? {
            fn: Twice,
            arity: 1,
            key: "[Example]Probe::Twice|0/0/1/int32<int32>|"
          } : {
            fn: Negate,
            arity: 1,
            key: "[Example]Probe::Negate|0/0/1/int32<int32>|"
          })(x);
        }
        function Twice(n) {
          return Math.imul(n, 2);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CallPass() => Check(
        """
        static int Negate(int n) => -n;

        static int Twice(int n) => n * 2;

        public static unsafe int Run(int x)
        {
            static int Call(delegate*<int, int> f, int value) => f(value);
            return Call(&Twice, x);
        }
        """,
        """
        import { ResolveFunctionPointer } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          function Call(f, value) {
            return ResolveFunctionPointer(f)(value);
          }
          return Call({
            fn: Twice,
            arity: 1,
            key: "[Example]Probe::Twice|0/0/1/int32<int32>|"
          }, x);
        }
        function Twice(n) {
          return Math.imul(n, 2);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CallReturn() => Check(
        """
        static int Negate(int n) => -n;

        static int Twice(int n) => n * 2;

        public static unsafe int Run(int x)
        {
            static delegate*<int, int> Get(bool b) => b ? &Negate : &Twice;
            return Get(x == 0)(x);
        }
        """,
        """
        import { ResolveFunctionPointer } from "./bcl/MemoryModule.js";

        function Negate(n) {
          return -n | 0;
        }
        export function Run(x) {
          x = x | 0;
          function Get(b) {
            return b ? {
              fn: Negate,
              arity: 1,
              key: "[Example]Probe::Negate|0/0/1/int32<int32>|"
            } : {
              fn: Twice,
              arity: 1,
              key: "[Example]Probe::Twice|0/0/1/int32<int32>|"
            };
          }
          return ResolveFunctionPointer(Get(x === 0 ? 1 : 0))(x);
        }
        function Twice(n) {
          return Math.imul(n, 2);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CallReassign() => Check(
        """
        static int Negate(int n) => -n;

        static int Twice(int n) => n * 2;

        public static unsafe int Run(int x)
        {
            delegate*<int, int> f = &Negate;
            int first = f(x);
            f = &Twice;
            return first * 10 + f(x);
        }
        """,
        """
        import { ResolveFunctionPointer } from "./bcl/MemoryModule.js";

        function Negate(n) {
          return -n | 0;
        }
        export function Run(x) {
          x = x | 0;
          return Math.imul(ResolveFunctionPointer({
            fn: Negate,
            arity: 1,
            key: "[Example]Probe::Negate|0/0/1/int32<int32>|"
          })(x), 10) + ResolveFunctionPointer({
            fn: Twice,
            arity: 1,
            key: "[Example]Probe::Twice|0/0/1/int32<int32>|"
          })(x) | 0;
        }
        function Twice(n) {
          return Math.imul(n, 2);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CallRef() => Check(
        """
        static int Negate(int n) => -n;

        static int Twice(int n) => n * 2;

        public static unsafe int Run(int x)
        {
            static void Inc(ref int n) => n++;
            delegate*<ref int, void> p = &Inc;
            p(ref x);
            return x;
        }
        """,
        """
        import { ResolveFunctionPointer } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";

        function $local$Run$Inc$2_0(n) {
          const value = n.get();
          n.set(value + 1 | 0);
        }
        export function Run(x) {
          x = x | 0;
          const reference = CreateReference(() => x, $v => {
            x = $v | 0;
          });
          ResolveFunctionPointer({
            fn: $local$Run$Inc$2_0,
            arity: 1,
            key: "[Example]Probe::<Run>g__Inc|2_0|0/0/1/void<int32&>|"
          })(reference);
          return x;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CallGeneric() => Check(
        """
        static int Negate(int n) => -n;

        static int Twice(int n) => n * 2;

        public static unsafe int Run(int x)
        {
            static T Identity<T>(T n) => n;
            delegate*<int, int> f = &Identity<int>;
            return f(x);
        }
        """,
        """
        import { ResolveFunctionPointer } from "./bcl/MemoryModule.js";

        function $local$Run$Identity$2_0(n) {
          return n;
        }
        export function Run(x) {
          x = x | 0;
          return ResolveFunctionPointer({
            fn: $local$Run$Identity$2_0,
            arity: 1,
            key: "[Example]Probe::<Run>g__Identity|2_0|16/1/1/!!0<!!0>|::<int32>"
          })(x);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CallNull() => Check(
        """
        static int Negate(int n) => -n;

        static int Twice(int n) => n * 2;

        public static unsafe int Run(int x)
        {
            delegate*<int, int> f = x < 0 ? null : &Twice;
            return f == null ? 7 : f(x);
        }
        """,
        """
        import { ResolveFunctionPointer } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x >= 0 ? {
            fn: Twice,
            arity: 1,
            key: "[Example]Probe::Twice|0/0/1/int32<int32>|"
          } : 0;
          return value ? ResolveFunctionPointer(value)(x) : 7;
        }
        function Twice(n) {
          return Math.imul(n, 2);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
