using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class LocalFunctionTests : SyntaxTest
{
    [Fact]
    public Task StaticFunction() => Check(
        """
        public static int Run(int x)
        {
            static int Square(int n) => n * n;
            return Square(x) + Square(x + 1);
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          function Square(n) {
            return Math.imul(n, n);
          }
          return Square(x) + Square(x + 1 | 0) | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ReadsCapture() => Check(
        """
        public static int Run(int x)
        {
            int Read() => x + 1;
            return Read();
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          function Read() {
            return x + 1 | 0;
          }
          return Read();
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task WritesCapture() => Check(
        """
        public static int Run(int x)
        {
            int Next() => ++x;
            return Next() * 10 + Next();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.x = $source.x;
            return $c;
          }
        }

        export function Run(x) {
          x = x | 0;
          function Next(arg0) {
            const value = arg0.get().x + 1 | 0;
            arg0.get().x = value | 0;
            return value;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          return Math.imul(Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })), 10) + Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task Recursive() => Check(
        """
        public static int Run(int x)
        {
            static int Sum(int n) => n <= 0 ? 0 : n + Sum(n - 1);
            return Sum(x);
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          function Sum(n) {
            return (n | 0) > 0 ? n + Sum(n - 1 | 0) | 0 : 0;
          }
          return Sum(x);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task RecursiveWithCapture() => Check(
        """
        public static int Run(int x)
        {
            int Add(int n) => n == 0 ? x : Add(n - 1) + x;
            return Add(3);
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          function Add(n) {
            return n ? Add(n - 1 | 0) + x | 0 : x;
          }
          return Add(3);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task SiblingCalls() => Check(
        """
        public static int Run(int x)
        {
            int Next() => x++;
            int Pair() => Next() * 10 + Next();
            return Pair();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.x = $source.x;
            return $c;
          }
        }

        export function Run(x) {
          x = x | 0;
          function Next(arg0) {
            const x = arg0.get().x;
            arg0.get().x = x + 1 | 0;
            return x;
          }
          function Pair(arg0) {
            return Math.imul(Next(arg0), 10) + Next(arg0) | 0;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          return Pair(CreateReference(() => value, $v => {
            value = Clone($v, value);
          }));
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task NestedFunctions() => Check(
        """
        public static int Run(int x)
        {
            int Outer(int y)
            {
                int Inner(int z) => x + y + z;
                return Inner(3);
            }

            return Outer(x + 1);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.x = $source.x;
            return $c;
          }
        }

        class Probe$Closure0_1 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_1", "System.ValueType", "System.Object"], Probe$Closure0_1.prototype, Probe$Closure0_1.$copy);
          }
          y = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_1;
            $c.y = $source.y;
            return $c;
          }
        }

        function $local$Run$Inner$0_1(z, arg1, arg2) {
          return (arg1.get().x + arg2.get().y | 0) + z | 0;
        }
        function $local$Run$Outer$0_0(y, arg1) {
          let value = new Probe$Closure0_1;
          value.y = y | 0;
          return $local$Run$Inner$0_1(3, arg1, CreateReference(() => value, $v => {
            value = Clone($v, value);
          }));
        }
        export function Run(x) {
          x = x | 0;
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          return $local$Run$Outer$0_0(value.x + 1 | 0, CreateReference(() => value, $v => {
            value = Clone($v, value);
          }));
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task GenericLocal() => Check(
        """
        public static int Run(int x)
        {
            static T Identity<T>(T n) => n;
            return Identity(x) + Identity(1);
        }
        """,
        """
        function $local$Run$Identity$0_0(n) {
          return n;
        }
        export function Run(x) {
          x = x | 0;
          return $local$Run$Identity$0_0(x) + $local$Run$Identity$0_0(1) | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task MutualRecursion() => Check(
        """
        public static int Run(int x)
        {
            static bool Even(int n) => n <= 0 || Odd(n - 1);
            static bool Odd(int n) => n > 0 && Even(n - 1);
            return Even(x) ? 1 : 0;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          function Even(n) {
            return ((n | 0) <= 0 || Odd(n - 1 | 0)) | 0;
          }
          function Odd(n) {
            return ((n | 0) > 0 && Even(n - 1 | 0)) | 0;
          }
          return (Even(x) | 0) !== 0 ? 1 : 0;
        }

        """u8,
        [-3, 0, 1, 4]);
}
