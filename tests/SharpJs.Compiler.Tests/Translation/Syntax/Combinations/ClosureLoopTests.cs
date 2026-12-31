using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class ClosureLoopTests : SyntaxTest
{
    [Fact]
    public Task LocalRead() => Check(
        """
        public static int Run(int x)
        {
            int F(int y) => x + y;
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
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
          x |= 0;
          function F(y, arg1) {
            return arg1.get().x + y | 0;
          }
          const value$ref = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          let value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i], value$ref) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LambdaRead() => Check(
        """
        public static int Run(int x)
        {
            Func<int, int> F = y => x + y;
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        class Probe$Closure0_0 {
          x = 0;
          $lambda$Run$0(y) {
            return this.x + y | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + value.$lambda$Run$0(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AnonymousRead() => Check(
        """
        public static int Run(int x)
        {
            Func<int, int> F = delegate (int y)
            {
                return x + y;
            };
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        class Probe$Closure0_0 {
          x = 0;
          $lambda$Run$0(y) {
            return this.x + y | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + value.$lambda$Run$0(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MethodGroupRead() => Check(
        """
        public static int Run(int x)
        {
            int Next(int y) => x + y;
            Func<int, int> F = Next;
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        class Probe$Closure0_0 {
          x = 0;
          $local$Run$Next$0(y) {
            return this.x + y | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + value.$local$Run$Next$0(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedLambdaRead() => Check(
        """
        public static int Run(int x)
        {
            Func<int, Func<int, int>> make = k => y => k + (x + y);
            var F = make(x++);
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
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
          $lambda$Run$0(k) {
            const value = new Probe$Closure0_1;
            value.CS$_3C_3E8__locals1 = this;
            value.k = k | 0;
            return CreateDelegate(value, ($t, ...$a) => Probe$Closure0_1.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_1::<Run>b__1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          }
        }

        class Probe$Closure0_1 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_1", "System.Object"], Probe$Closure0_1.prototype, null);
          }
          CS$_3C_3E8__locals1 = null;
          k = 0;
          $lambda$Run$1(y) {
            return this.k + (EnsureNotNull(this.CS$_3C_3E8__locals1).x + y) | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          const value2 = value.$lambda$Run$0(x2);
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + EnsureNotNull(value2)(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedLocalRead() => Check(
        """
        public static int Run(int x)
        {
            int F(int y)
            {
                int Inner() => x + y;
                return Inner();
            }

            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            function Inner() {
              return x + y | 0;
            }
            return Inner();
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SharedRead() => Check(
        """
        public static int Run(int x)
        {
            int Offset() => x++;
            int F(int y) => Offset() + (x + y);
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            return Offset() + (x + y) | 0;
          }
          function Offset() {
            const x2 = x;
            x = x2 + 1 | 0;
            return x2;
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EscapingRead() => Check(
        """
        public static int Run(int x)
        {
            Func<int, int> Make()
            {
                return y => x + y;
            }

            var F = Make();
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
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
          $local$Run$Make$0() {
            return CreateDelegate(this, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          }
          $lambda$Run$1(y) {
            return this.x + y | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const value2 = value.$local$Run$Make$0();
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + EnsureNotNull(value2)(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecursiveRead() => Check(
        """
        public static int Run(int x)
        {
            int F(int y) => y > 0 ? F(y - 1) + (x + y) : x;
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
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
          x |= 0;
          function F(y, arg1) {
            return (y | 0) <= 0 ? arg1.get().x : F(y - 1 | 0, arg1) + (arg1.get().x + y) | 0;
          }
          const value$ref = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          let value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i], value$ref) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FinallyRead() => Check(
        """
        public static int Run(int x)
        {
            int F(int y)
            {
                try
                {
                    return x + y;
                }
                finally
                {
                    x += 2;
                }
            }

            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            try {
              return x + y | 0;
            } finally {
              x = x + 2 | 0;
            }
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalPostInc() => Check(
        """
        public static int Run(int x)
        {
            int F(int y) => x++ + y;
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            const x2 = x;
            x = x2 + 1 | 0;
            return x2 + y | 0;
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LambdaPostInc() => Check(
        """
        public static int Run(int x)
        {
            Func<int, int> F = y => x++ + y;
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        class Probe$Closure0_0 {
          x = 0;
          $lambda$Run$0(y) {
            const x = this.x;
            this.x = x + 1 | 0;
            return x + y | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + value.$lambda$Run$0(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AnonymousPostInc() => Check(
        """
        public static int Run(int x)
        {
            Func<int, int> F = delegate (int y)
            {
                return x++ + y;
            };
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        class Probe$Closure0_0 {
          x = 0;
          $lambda$Run$0(y) {
            const x = this.x;
            this.x = x + 1 | 0;
            return x + y | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + value.$lambda$Run$0(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MethodGroupPostInc() => Check(
        """
        public static int Run(int x)
        {
            int Next(int y) => x++ + y;
            Func<int, int> F = Next;
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        class Probe$Closure0_0 {
          x = 0;
          $local$Run$Next$0(y) {
            const x = this.x;
            this.x = x + 1 | 0;
            return x + y | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + value.$local$Run$Next$0(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedLambdaPostInc() => Check(
        """
        public static int Run(int x)
        {
            Func<int, Func<int, int>> make = k => y => k + (x++ + y);
            var F = make(x++);
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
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
          $lambda$Run$0(k) {
            const value = new Probe$Closure0_1;
            value.CS$_3C_3E8__locals1 = this;
            value.k = k | 0;
            return CreateDelegate(value, ($t, ...$a) => Probe$Closure0_1.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_1::<Run>b__1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          }
        }

        class Probe$Closure0_1 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_1", "System.Object"], Probe$Closure0_1.prototype, null);
          }
          CS$_3C_3E8__locals1 = null;
          k = 0;
          $lambda$Run$1(y) {
            const k = this.k;
            const x = EnsureNotNull(this.CS$_3C_3E8__locals1).x;
            EnsureNotNull(this.CS$_3C_3E8__locals1).x = x + 1 | 0;
            return k + (x + y) | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          const value2 = value.$lambda$Run$0(x2);
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + EnsureNotNull(value2)(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedLocalPostInc() => Check(
        """
        public static int Run(int x)
        {
            int F(int y)
            {
                int Inner() => x++ + y;
                return Inner();
            }

            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            function Inner() {
              const x2 = x;
              x = x2 + 1 | 0;
              return x2 + y | 0;
            }
            return Inner();
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SharedPostInc() => Check(
        """
        public static int Run(int x)
        {
            int Offset() => x++;
            int F(int y) => Offset() + (x++ + y);
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            const value = Offset();
            const x2 = x;
            x = x2 + 1 | 0;
            return value + (x2 + y) | 0;
          }
          function Offset() {
            const x2 = x;
            x = x2 + 1 | 0;
            return x2;
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EscapingPostInc() => Check(
        """
        public static int Run(int x)
        {
            Func<int, int> Make()
            {
                return y => x++ + y;
            }

            var F = Make();
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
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
          $local$Run$Make$0() {
            return CreateDelegate(this, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          }
          $lambda$Run$1(y) {
            const x = this.x;
            this.x = x + 1 | 0;
            return x + y | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const value2 = value.$local$Run$Make$0();
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + EnsureNotNull(value2)(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecursivePostInc() => Check(
        """
        public static int Run(int x)
        {
            int F(int y) => y > 0 ? F(y - 1) + (x++ + y) : x;
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            if ((y | 0) <= 0) {
              return x;
            }
            const value = F(y - 1 | 0);
            const x2 = x;
            x = x2 + 1 | 0;
            return value + (x2 + y) | 0;
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FinallyPostInc() => Check(
        """
        public static int Run(int x)
        {
            int F(int y)
            {
                try
                {
                    return x++ + y;
                }
                finally
                {
                    x += 2;
                }
            }

            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            try {
              const x2 = x;
              x = x2 + 1 | 0;
              return x2 + y | 0;
            } finally {
              x = x + 2 | 0;
            }
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalMultiply() => Check(
        """
        public static int Run(int x)
        {
            int F(int y) => x *= y;
            int sum = 0;
            foreach (int i in new[]
            {
                x & 3,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            return x = Math.imul(x, y);
          }
          let total = 0;
          const array = Int32Array.of(x & 3, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LambdaMultiply() => Check(
        """
        public static int Run(int x)
        {
            Func<int, int> F = y => x *= y;
            int sum = 0;
            foreach (int i in new[]
            {
                x & 3,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        class Probe$Closure0_0 {
          x = 0;
          $lambda$Run$0(y) {
            const value = Math.imul(this.x, y);
            this.x = value;
            return value;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(value.x & 3, 1, 2);
          for (const item of array) {
            total = total * 5 + value.$lambda$Run$0(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AnonymousMultiply() => Check(
        """
        public static int Run(int x)
        {
            Func<int, int> F = delegate (int y)
            {
                return x *= y;
            };
            int sum = 0;
            foreach (int i in new[]
            {
                x & 3,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        class Probe$Closure0_0 {
          x = 0;
          $lambda$Run$0(y) {
            const value = Math.imul(this.x, y);
            this.x = value;
            return value;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(value.x & 3, 1, 2);
          for (const item of array) {
            total = total * 5 + value.$lambda$Run$0(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MethodGroupMultiply() => Check(
        """
        public static int Run(int x)
        {
            int Next(int y) => x *= y;
            Func<int, int> F = Next;
            int sum = 0;
            foreach (int i in new[]
            {
                x & 3,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        class Probe$Closure0_0 {
          x = 0;
          $local$Run$Next$0(y) {
            const value = Math.imul(this.x, y);
            this.x = value;
            return value;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(value.x & 3, 1, 2);
          for (const item of array) {
            total = total * 5 + value.$local$Run$Next$0(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedLambdaMultiply() => Check(
        """
        public static int Run(int x)
        {
            Func<int, Func<int, int>> make = k => y => k + (x *= y);
            var F = make(x++);
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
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
          $lambda$Run$0(k) {
            const value = new Probe$Closure0_1;
            value.CS$_3C_3E8__locals1 = this;
            value.k = k | 0;
            return CreateDelegate(value, ($t, ...$a) => Probe$Closure0_1.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_1::<Run>b__1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          }
        }

        class Probe$Closure0_1 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_1", "System.Object"], Probe$Closure0_1.prototype, null);
          }
          CS$_3C_3E8__locals1 = null;
          k = 0;
          $lambda$Run$1(y) {
            const k = this.k;
            const value2 = this.CS$_3C_3E8__locals1;
            const value = Math.imul(EnsureNotNull(this.CS$_3C_3E8__locals1).x, y);
            EnsureNotNull(value2).x = value;
            return k + value | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          const value2 = value.$lambda$Run$0(x2);
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + EnsureNotNull(value2)(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedLocalMultiply() => Check(
        """
        public static int Run(int x)
        {
            int F(int y)
            {
                int Inner() => x *= y;
                return Inner();
            }

            int sum = 0;
            foreach (int i in new[]
            {
                x & 3,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            function Inner() {
              return x = Math.imul(x, y);
            }
            return Inner();
          }
          let total = 0;
          const array = Int32Array.of(x & 3, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SharedMultiply() => Check(
        """
        public static int Run(int x)
        {
            int Offset() => x++;
            int F(int y) => Offset() + (x *= y);
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            const value2 = Offset();
            const value = Math.imul(x, y);
            x = value;
            return value2 + value | 0;
          }
          function Offset() {
            const x2 = x;
            x = x2 + 1 | 0;
            return x2;
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EscapingMultiply() => Check(
        """
        public static int Run(int x)
        {
            Func<int, int> Make()
            {
                return y => x *= y;
            }

            var F = Make();
            int sum = 0;
            foreach (int i in new[]
            {
                x & 3,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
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
          $local$Run$Make$0() {
            return CreateDelegate(this, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          }
          $lambda$Run$1(y) {
            const value = Math.imul(this.x, y);
            this.x = value;
            return value;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const value2 = value.$local$Run$Make$0();
          let total = 0;
          const array = Int32Array.of(value.x & 3, 1, 2);
          for (const item of array) {
            total = total * 5 + EnsureNotNull(value2)(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecursiveMultiply() => Check(
        """
        public static int Run(int x)
        {
            int F(int y) => y > 0 ? F(y - 1) + (x *= y) : x;
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            if ((y | 0) <= 0) {
              return x;
            }
            const value2 = F(y - 1 | 0);
            const value = Math.imul(x, y);
            x = value;
            return value2 + value | 0;
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FinallyMultiply() => Check(
        """
        public static int Run(int x)
        {
            int F(int y)
            {
                try
                {
                    return x *= y;
                }
                finally
                {
                    x += 2;
                }
            }

            int sum = 0;
            foreach (int i in new[]
            {
                x & 3,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            try {
              return x = Math.imul(x, y);
            } finally {
              x = x + 2 | 0;
            }
          }
          let total = 0;
          const array = Int32Array.of(x & 3, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalCaptureWrite() => Check(
        """
        public static int Run(int x)
        {
            int F(int y) => x += y + 1;
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            return x = x + (y + 1) | 0;
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LambdaCaptureWrite() => Check(
        """
        public static int Run(int x)
        {
            Func<int, int> F = y => x += y + 1;
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        class Probe$Closure0_0 {
          x = 0;
          $lambda$Run$0(y) {
            const value = this.x + (y + 1) | 0;
            this.x = value;
            return value;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + value.$lambda$Run$0(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AnonymousCaptureWrite() => Check(
        """
        public static int Run(int x)
        {
            Func<int, int> F = delegate (int y)
            {
                return x += y + 1;
            };
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        class Probe$Closure0_0 {
          x = 0;
          $lambda$Run$0(y) {
            const value = this.x + (y + 1) | 0;
            this.x = value;
            return value;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + value.$lambda$Run$0(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MethodGroupCaptureWrite() => Check(
        """
        public static int Run(int x)
        {
            int Next(int y) => x += y + 1;
            Func<int, int> F = Next;
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        class Probe$Closure0_0 {
          x = 0;
          $local$Run$Next$0(y) {
            const value = this.x + (y + 1) | 0;
            this.x = value;
            return value;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + value.$local$Run$Next$0(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedLambdaCaptureWrite() => Check(
        """
        public static int Run(int x)
        {
            Func<int, Func<int, int>> make = k => y => k + (x += y + 1);
            var F = make(x++);
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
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
          $lambda$Run$0(k) {
            const value = new Probe$Closure0_1;
            value.CS$_3C_3E8__locals1 = this;
            value.k = k | 0;
            return CreateDelegate(value, ($t, ...$a) => Probe$Closure0_1.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_1::<Run>b__1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          }
        }

        class Probe$Closure0_1 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_1", "System.Object"], Probe$Closure0_1.prototype, null);
          }
          CS$_3C_3E8__locals1 = null;
          k = 0;
          $lambda$Run$1(y) {
            const k = this.k;
            const value2 = this.CS$_3C_3E8__locals1;
            const value = EnsureNotNull(this.CS$_3C_3E8__locals1).x + (y + 1) | 0;
            EnsureNotNull(value2).x = value;
            return k + value | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          const value2 = value.$lambda$Run$0(x2);
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + EnsureNotNull(value2)(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedLocalCaptureWrite() => Check(
        """
        public static int Run(int x)
        {
            int F(int y)
            {
                int Inner() => x += y + 1;
                return Inner();
            }

            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            function Inner() {
              return x = x + (y + 1) | 0;
            }
            return Inner();
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SharedCaptureWrite() => Check(
        """
        public static int Run(int x)
        {
            int Offset() => x++;
            int F(int y) => Offset() + (x += y + 1);
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            const value2 = Offset();
            const value = x + (y + 1) | 0;
            x = value;
            return value2 + value | 0;
          }
          function Offset() {
            const x2 = x;
            x = x2 + 1 | 0;
            return x2;
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EscapingCaptureWrite() => Check(
        """
        public static int Run(int x)
        {
            Func<int, int> Make()
            {
                return y => x += y + 1;
            }

            var F = Make();
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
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
          $local$Run$Make$0() {
            return CreateDelegate(this, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          }
          $lambda$Run$1(y) {
            const value = this.x + (y + 1) | 0;
            this.x = value;
            return value;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const value2 = value.$local$Run$Make$0();
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + EnsureNotNull(value2)(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecursiveCaptureWrite() => Check(
        """
        public static int Run(int x)
        {
            int F(int y) => y > 0 ? F(y - 1) + (x += y + 1) : x;
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            if ((y | 0) <= 0) {
              return x;
            }
            const value2 = F(y - 1 | 0);
            const value = x + (y + 1) | 0;
            x = value;
            return value2 + value | 0;
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FinallyCaptureWrite() => Check(
        """
        public static int Run(int x)
        {
            int F(int y)
            {
                try
                {
                    return x += y + 1;
                }
                finally
                {
                    x += 2;
                }
            }

            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            try {
              return x = x + (y + 1) | 0;
            } finally {
              x = x + 2 | 0;
            }
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalShortCircuit() => Check(
        """
        public static int Run(int x)
        {
            int F(int y) => x > 0 && ++x > 1 ? y : x;
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            if ((x | 0) > 0) {
              const value = x + 1 | 0;
              x = value;
              if (value > 1) {
                return y;
              }
            }
            return x;
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LambdaShortCircuit() => Check(
        """
        public static int Run(int x)
        {
            Func<int, int> F = y => x > 0 && ++x > 1 ? y : x;
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        class Probe$Closure0_0 {
          x = 0;
          $lambda$Run$0(y) {
            if ((this.x | 0) > 0) {
              const value = this.x + 1 | 0;
              this.x = value;
              if (value > 1) {
                return y;
              }
            }
            return this.x;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + value.$lambda$Run$0(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AnonymousShortCircuit() => Check(
        """
        public static int Run(int x)
        {
            Func<int, int> F = delegate (int y)
            {
                return x > 0 && ++x > 1 ? y : x;
            };
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        class Probe$Closure0_0 {
          x = 0;
          $lambda$Run$0(y) {
            if ((this.x | 0) > 0) {
              const value = this.x + 1 | 0;
              this.x = value;
              if (value > 1) {
                return y;
              }
            }
            return this.x;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + value.$lambda$Run$0(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MethodGroupShortCircuit() => Check(
        """
        public static int Run(int x)
        {
            int Next(int y) => x > 0 && ++x > 1 ? y : x;
            Func<int, int> F = Next;
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        class Probe$Closure0_0 {
          x = 0;
          $local$Run$Next$0(y) {
            if ((this.x | 0) > 0) {
              const value = this.x + 1 | 0;
              this.x = value;
              if (value > 1) {
                return y;
              }
            }
            return this.x;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + value.$local$Run$Next$0(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedLambdaShortCircuit() => Check(
        """
        public static int Run(int x)
        {
            Func<int, Func<int, int>> make = k => y => k + (x > 0 && ++x > 1 ? y : x);
            var F = make(x++);
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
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
          $lambda$Run$0(k) {
            const value = new Probe$Closure0_1;
            value.CS$_3C_3E8__locals1 = this;
            value.k = k | 0;
            return CreateDelegate(value, ($t, ...$a) => Probe$Closure0_1.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_1::<Run>b__1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          }
        }

        class Probe$Closure0_1 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_1", "System.Object"], Probe$Closure0_1.prototype, null);
          }
          CS$_3C_3E8__locals1 = null;
          k = 0;
          $lambda$Run$1(y) {
            let merged;
            let k;
            $join0: {
              k = this.k;
              if ((EnsureNotNull(this.CS$_3C_3E8__locals1).x | 0) > 0) {
                const value = EnsureNotNull(this.CS$_3C_3E8__locals1).x + 1 | 0;
                EnsureNotNull(this.CS$_3C_3E8__locals1).x = value;
                if (value > 1) {
                  merged = y;
                  break $join0;
                }
              }
              merged = EnsureNotNull(this.CS$_3C_3E8__locals1).x;
            }
            return k + merged | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          const value2 = value.$lambda$Run$0(x2);
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + EnsureNotNull(value2)(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedLocalShortCircuit() => Check(
        """
        public static int Run(int x)
        {
            int F(int y)
            {
                int Inner() => x > 0 && ++x > 1 ? y : x;
                return Inner();
            }

            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            function Inner() {
              if ((x | 0) > 0) {
                const value = x + 1 | 0;
                x = value;
                if (value > 1) {
                  return y;
                }
              }
              return x;
            }
            return Inner();
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SharedShortCircuit() => Check(
        """
        public static int Run(int x)
        {
            int Offset() => x++;
            int F(int y) => Offset() + (x > 0 && ++x > 1 ? y : x);
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            let merged;
            let value2;
            $join0: {
              value2 = Offset();
              if ((x | 0) > 0) {
                const value = x + 1 | 0;
                x = value;
                if (value > 1) {
                  merged = y;
                  break $join0;
                }
              }
              merged = x;
            }
            return value2 + merged | 0;
          }
          function Offset() {
            const x2 = x;
            x = x2 + 1 | 0;
            return x2;
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EscapingShortCircuit() => Check(
        """
        public static int Run(int x)
        {
            Func<int, int> Make()
            {
                return y => x > 0 && ++x > 1 ? y : x;
            }

            var F = Make();
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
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
          $local$Run$Make$0() {
            return CreateDelegate(this, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          }
          $lambda$Run$1(y) {
            if ((this.x | 0) > 0) {
              const value = this.x + 1 | 0;
              this.x = value;
              if (value > 1) {
                return y;
              }
            }
            return this.x;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const value2 = value.$local$Run$Make$0();
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + EnsureNotNull(value2)(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecursiveShortCircuit() => Check(
        """
        public static int Run(int x)
        {
            int F(int y) => y > 0 ? F(y - 1) + (x > 0 && ++x > 1 ? y : x) : x;
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            let merged;
            let value2;
            $join0: {
              if ((y | 0) <= 0) {
                return x;
              }
              value2 = F(y - 1 | 0);
              if ((x | 0) > 0) {
                const value = x + 1 | 0;
                x = value;
                if (value > 1) {
                  merged = y;
                  break $join0;
                }
              }
              merged = x;
            }
            return value2 + merged | 0;
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FinallyShortCircuit() => Check(
        """
        public static int Run(int x)
        {
            int F(int y)
            {
                try
                {
                    return x > 0 && ++x > 1 ? y : x;
                }
                finally
                {
                    x += 2;
                }
            }

            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            let merged;
            try {
              $join0: {
                if ((x | 0) > 0) {
                  const value = x + 1 | 0;
                  x = value;
                  if (value > 1) {
                    merged = y;
                    break $join0;
                  }
                }
                merged = x;
              }
              return merged;
            } finally {
              x = x + 2 | 0;
            }
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalConditional() => Check(
        """
        public static int Run(int x)
        {
            int F(int y) => y > 0 ? x++ : --x;
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            if ((y | 0) <= 0) {
              return x = x - 1 | 0;
            } else {
              const x2 = x;
              x = x2 + 1 | 0;
              return x2;
            }
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LambdaConditional() => Check(
        """
        public static int Run(int x)
        {
            Func<int, int> F = y => y > 0 ? x++ : --x;
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        class Probe$Closure0_0 {
          x = 0;
          $lambda$Run$0(y) {
            if ((y | 0) <= 0) {
              const value = this.x - 1 | 0;
              this.x = value;
              return value;
            } else {
              const x = this.x;
              this.x = x + 1 | 0;
              return x;
            }
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + value.$lambda$Run$0(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AnonymousConditional() => Check(
        """
        public static int Run(int x)
        {
            Func<int, int> F = delegate (int y)
            {
                return y > 0 ? x++ : --x;
            };
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        class Probe$Closure0_0 {
          x = 0;
          $lambda$Run$0(y) {
            if ((y | 0) <= 0) {
              const value = this.x - 1 | 0;
              this.x = value;
              return value;
            } else {
              const x = this.x;
              this.x = x + 1 | 0;
              return x;
            }
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + value.$lambda$Run$0(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MethodGroupConditional() => Check(
        """
        public static int Run(int x)
        {
            int Next(int y) => y > 0 ? x++ : --x;
            Func<int, int> F = Next;
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        class Probe$Closure0_0 {
          x = 0;
          $local$Run$Next$0(y) {
            if ((y | 0) <= 0) {
              const value = this.x - 1 | 0;
              this.x = value;
              return value;
            } else {
              const x = this.x;
              this.x = x + 1 | 0;
              return x;
            }
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + value.$local$Run$Next$0(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedLambdaConditional() => Check(
        """
        public static int Run(int x)
        {
            Func<int, Func<int, int>> make = k => y => k + (y > 0 ? x++ : --x);
            var F = make(x++);
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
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
          $lambda$Run$0(k) {
            const value = new Probe$Closure0_1;
            value.CS$_3C_3E8__locals1 = this;
            value.k = k | 0;
            return CreateDelegate(value, ($t, ...$a) => Probe$Closure0_1.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_1::<Run>b__1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          }
        }

        class Probe$Closure0_1 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_1", "System.Object"], Probe$Closure0_1.prototype, null);
          }
          CS$_3C_3E8__locals1 = null;
          k = 0;
          $lambda$Run$1(y) {
            let merged;
            const k = this.k;
            if ((y | 0) <= 0) {
              const value = EnsureNotNull(this.CS$_3C_3E8__locals1).x - 1 | 0;
              EnsureNotNull(this.CS$_3C_3E8__locals1).x = value;
              merged = value;
            } else {
              const x = EnsureNotNull(this.CS$_3C_3E8__locals1).x;
              EnsureNotNull(this.CS$_3C_3E8__locals1).x = x + 1 | 0;
              merged = x;
            }
            return k + merged | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          const value2 = value.$lambda$Run$0(x2);
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + EnsureNotNull(value2)(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedLocalConditional() => Check(
        """
        public static int Run(int x)
        {
            int F(int y)
            {
                int Inner() => y > 0 ? x++ : --x;
                return Inner();
            }

            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            function Inner() {
              if ((y | 0) <= 0) {
                return x = x - 1 | 0;
              } else {
                const x2 = x;
                x = x2 + 1 | 0;
                return x2;
              }
            }
            return Inner();
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SharedConditional() => Check(
        """
        public static int Run(int x)
        {
            int Offset() => x++;
            int F(int y) => Offset() + (y > 0 ? x++ : --x);
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            let merged;
            const value2 = Offset();
            if ((y | 0) <= 0) {
              const value = x - 1 | 0;
              x = value;
              merged = value;
            } else {
              const x2 = x;
              x = x2 + 1 | 0;
              merged = x2;
            }
            return value2 + merged | 0;
          }
          function Offset() {
            const x2 = x;
            x = x2 + 1 | 0;
            return x2;
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EscapingConditional() => Check(
        """
        public static int Run(int x)
        {
            Func<int, int> Make()
            {
                return y => y > 0 ? x++ : --x;
            }

            var F = Make();
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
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
          $local$Run$Make$0() {
            return CreateDelegate(this, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          }
          $lambda$Run$1(y) {
            if ((y | 0) <= 0) {
              const value = this.x - 1 | 0;
              this.x = value;
              return value;
            } else {
              const x = this.x;
              this.x = x + 1 | 0;
              return x;
            }
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const value2 = value.$local$Run$Make$0();
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + EnsureNotNull(value2)(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecursiveConditional() => Check(
        """
        public static int Run(int x)
        {
            int F(int y) => y > 0 ? F(y - 1) + (y > 0 ? x++ : --x) : x;
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            let merged;
            if ((y | 0) <= 0) {
              return x;
            }
            const value2 = F(y - 1 | 0);
            if ((y | 0) <= 0) {
              const value = x - 1 | 0;
              x = value;
              merged = value;
            } else {
              const x2 = x;
              x = x2 + 1 | 0;
              merged = x2;
            }
            return value2 + merged | 0;
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FinallyConditional() => Check(
        """
        public static int Run(int x)
        {
            int F(int y)
            {
                try
                {
                    return y > 0 ? x++ : --x;
                }
                finally
                {
                    x += 2;
                }
            }

            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            let merged;
            try {
              if ((y | 0) <= 0) {
                const value = x - 1 | 0;
                x = value;
                merged = value;
              } else {
                const x2 = x;
                x = x2 + 1 | 0;
                merged = x2;
              }
              return merged;
            } finally {
              x = x + 2 | 0;
            }
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalSwitch() => Check(
        """
        public static int Run(int x)
        {
            int F(int y) => y switch
            {
                0 => x,
                1 => ++x,
                _ => --x
            };
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            switch (y | 0) {
              case 0:
                return x;
              case 1:
                return x = x + 1 | 0;
              default:
                return x = x - 1 | 0;
            }
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LambdaSwitch() => Check(
        """
        public static int Run(int x)
        {
            Func<int, int> F = y => y switch
            {
                0 => x,
                1 => ++x,
                _ => --x
            };
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        class Probe$Closure0_0 {
          x = 0;
          $lambda$Run$0(y) {
            switch (y | 0) {
              case 0:
                return this.x;
              case 1: {
                const value2 = this.x + 1 | 0;
                this.x = value2;
                return value2;
              }
              default: {
                const value = this.x - 1 | 0;
                this.x = value;
                return value;
              }
            }
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + value.$lambda$Run$0(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AnonymousSwitch() => Check(
        """
        public static int Run(int x)
        {
            Func<int, int> F = delegate (int y)
            {
                return y switch
                {
                    0 => x,
                    1 => ++x,
                    _ => --x
                };
            };
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        class Probe$Closure0_0 {
          x = 0;
          $lambda$Run$0(y) {
            switch (y | 0) {
              case 0:
                return this.x;
              case 1: {
                const value2 = this.x + 1 | 0;
                this.x = value2;
                return value2;
              }
              default: {
                const value = this.x - 1 | 0;
                this.x = value;
                return value;
              }
            }
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + value.$lambda$Run$0(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MethodGroupSwitch() => Check(
        """
        public static int Run(int x)
        {
            int Next(int y) => y switch
            {
                0 => x,
                1 => ++x,
                _ => --x
            };
            Func<int, int> F = Next;
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        class Probe$Closure0_0 {
          x = 0;
          $local$Run$Next$0(y) {
            switch (y | 0) {
              case 0:
                return this.x;
              case 1: {
                const value2 = this.x + 1 | 0;
                this.x = value2;
                return value2;
              }
              default: {
                const value = this.x - 1 | 0;
                this.x = value;
                return value;
              }
            }
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + value.$local$Run$Next$0(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedLambdaSwitch() => Check(
        """
        public static int Run(int x)
        {
            Func<int, Func<int, int>> make = k => y => k + (y switch
            {
                0 => x,
                1 => ++x,
                _ => --x
            });
            var F = make(x++);
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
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
          $lambda$Run$0(k) {
            const value = new Probe$Closure0_1;
            value.CS$_3C_3E8__locals1 = this;
            value.k = k | 0;
            return CreateDelegate(value, ($t, ...$a) => Probe$Closure0_1.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_1::<Run>b__1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          }
        }

        class Probe$Closure0_1 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_1", "System.Object"], Probe$Closure0_1.prototype, null);
          }
          CS$_3C_3E8__locals1 = null;
          k = 0;
          $lambda$Run$1(y) {
            let result;
            const k = this.k;
            switch (y | 0) {
              case 0:
                result = EnsureNotNull(this.CS$_3C_3E8__locals1).x;
                break;
              case 1: {
                const value = EnsureNotNull(this.CS$_3C_3E8__locals1).x + 1 | 0;
                EnsureNotNull(this.CS$_3C_3E8__locals1).x = value;
                result = value;
                break;
              }
              default: {
                const value2 = EnsureNotNull(this.CS$_3C_3E8__locals1).x - 1 | 0;
                EnsureNotNull(this.CS$_3C_3E8__locals1).x = value2;
                result = value2;
              }
            }
            return k + result | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          const value2 = value.$lambda$Run$0(x2);
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + EnsureNotNull(value2)(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedLocalSwitch() => Check(
        """
        public static int Run(int x)
        {
            int F(int y)
            {
                int Inner() => y switch
                {
                    0 => x,
                    1 => ++x,
                    _ => --x
                };
                return Inner();
            }

            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            function Inner() {
              switch (y | 0) {
                case 0:
                  return x;
                case 1:
                  return x = x + 1 | 0;
                default:
                  return x = x - 1 | 0;
              }
            }
            return Inner();
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SharedSwitch() => Check(
        """
        public static int Run(int x)
        {
            int Offset() => x++;
            int F(int y) => Offset() + (y switch
            {
                0 => x,
                1 => ++x,
                _ => --x
            });
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            let result;
            const value = Offset();
            switch (y | 0) {
              case 0:
                result = x;
                break;
              case 1: {
                const value3 = x + 1 | 0;
                x = value3;
                result = value3;
                break;
              }
              default: {
                const value2 = x - 1 | 0;
                x = value2;
                result = value2;
              }
            }
            return value + result | 0;
          }
          function Offset() {
            const x2 = x;
            x = x2 + 1 | 0;
            return x2;
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EscapingSwitch() => Check(
        """
        public static int Run(int x)
        {
            Func<int, int> Make()
            {
                return y => y switch
                {
                    0 => x,
                    1 => ++x,
                    _ => --x
                };
            }

            var F = Make();
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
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
          $local$Run$Make$0() {
            return CreateDelegate(this, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          }
          $lambda$Run$1(y) {
            switch (y | 0) {
              case 0:
                return this.x;
              case 1: {
                const value2 = this.x + 1 | 0;
                this.x = value2;
                return value2;
              }
              default: {
                const value = this.x - 1 | 0;
                this.x = value;
                return value;
              }
            }
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const value2 = value.$local$Run$Make$0();
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + EnsureNotNull(value2)(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecursiveSwitch() => Check(
        """
        public static int Run(int x)
        {
            int F(int y) => y > 0 ? F(y - 1) + (y switch
            {
                0 => x,
                1 => ++x,
                _ => --x
            }) : x;
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            let result;
            if ((y | 0) <= 0) {
              return x;
            }
            const value = F(y - 1 | 0);
            switch (y | 0) {
              case 0:
                result = x;
                break;
              case 1: {
                const value3 = x + 1 | 0;
                x = value3;
                result = value3;
                break;
              }
              default: {
                const value2 = x - 1 | 0;
                x = value2;
                result = value2;
              }
            }
            return value + result | 0;
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FinallySwitch() => Check(
        """
        public static int Run(int x)
        {
            int F(int y)
            {
                try
                {
                    return y switch
                    {
                        0 => x,
                        1 => ++x,
                        _ => --x
                    };
                }
                finally
                {
                    x += 2;
                }
            }

            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            try {
              switch (y | 0) {
                case 0:
                  return x;
                case 1:
                  return x = x + 1 | 0;
                default:
                  return x = x - 1 | 0;
              }
            } finally {
              x = x + 2 | 0;
            }
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalNested() => Check(
        """
        public static int Run(int x)
        {
            int F(int y) => (x + y) * (x - y);
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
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
          x |= 0;
          function F(y, arg1) {
            return Math.imul(arg1.get().x + y, arg1.get().x - y);
          }
          const value$ref = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          let value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i], value$ref) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LambdaNested() => Check(
        """
        public static int Run(int x)
        {
            Func<int, int> F = y => (x + y) * (x - y);
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        class Probe$Closure0_0 {
          x = 0;
          $lambda$Run$0(y) {
            return Math.imul(this.x + y, this.x - y);
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + value.$lambda$Run$0(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AnonymousNested() => Check(
        """
        public static int Run(int x)
        {
            Func<int, int> F = delegate (int y)
            {
                return (x + y) * (x - y);
            };
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        class Probe$Closure0_0 {
          x = 0;
          $lambda$Run$0(y) {
            return Math.imul(this.x + y, this.x - y);
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + value.$lambda$Run$0(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MethodGroupNested() => Check(
        """
        public static int Run(int x)
        {
            int Next(int y) => (x + y) * (x - y);
            Func<int, int> F = Next;
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        class Probe$Closure0_0 {
          x = 0;
          $local$Run$Next$0(y) {
            return Math.imul(this.x + y, this.x - y);
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + value.$local$Run$Next$0(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedLambdaNested() => Check(
        """
        public static int Run(int x)
        {
            Func<int, Func<int, int>> make = k => y => k + ((x + y) * (x - y));
            var F = make(x++);
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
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
          $lambda$Run$0(k) {
            const value = new Probe$Closure0_1;
            value.CS$_3C_3E8__locals1 = this;
            value.k = k | 0;
            return CreateDelegate(value, ($t, ...$a) => Probe$Closure0_1.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_1::<Run>b__1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          }
        }

        class Probe$Closure0_1 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_1", "System.Object"], Probe$Closure0_1.prototype, null);
          }
          CS$_3C_3E8__locals1 = null;
          k = 0;
          $lambda$Run$1(y) {
            return this.k + Math.imul(EnsureNotNull(this.CS$_3C_3E8__locals1).x + y, EnsureNotNull(this.CS$_3C_3E8__locals1).x - y) | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          const value2 = value.$lambda$Run$0(x2);
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + EnsureNotNull(value2)(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedLocalNested() => Check(
        """
        public static int Run(int x)
        {
            int F(int y)
            {
                int Inner() => (x + y) * (x - y);
                return Inner();
            }

            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            function Inner() {
              return Math.imul(x + y, x - y);
            }
            return Inner();
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SharedNested() => Check(
        """
        public static int Run(int x)
        {
            int Offset() => x++;
            int F(int y) => Offset() + ((x + y) * (x - y));
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            return Offset() + Math.imul(x + y, x - y) | 0;
          }
          function Offset() {
            const x2 = x;
            x = x2 + 1 | 0;
            return x2;
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EscapingNested() => Check(
        """
        public static int Run(int x)
        {
            Func<int, int> Make()
            {
                return y => (x + y) * (x - y);
            }

            var F = Make();
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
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
          $local$Run$Make$0() {
            return CreateDelegate(this, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          }
          $lambda$Run$1(y) {
            return Math.imul(this.x + y, this.x - y);
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const value2 = value.$local$Run$Make$0();
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + EnsureNotNull(value2)(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecursiveNested() => Check(
        """
        public static int Run(int x)
        {
            int F(int y) => y > 0 ? F(y - 1) + ((x + y) * (x - y)) : x;
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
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
          x |= 0;
          function F(y, arg1) {
            return (y | 0) <= 0 ? arg1.get().x : F(y - 1 | 0, arg1) + Math.imul(arg1.get().x + y, arg1.get().x - y) | 0;
          }
          const value$ref = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          let value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i], value$ref) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FinallyNested() => Check(
        """
        public static int Run(int x)
        {
            int F(int y)
            {
                try
                {
                    return (x + y) * (x - y);
                }
                finally
                {
                    x += 2;
                }
            }

            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            try {
              return Math.imul(x + y, x - y);
            } finally {
              x = x + 2 | 0;
            }
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalCoalesce() => Check(
        """
        public static int Run(int x)
        {
            int F(int y) => (x < 0 ? (int? )null : x) ?? y;
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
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
          x |= 0;
          function F(y, arg1) {
            return ((arg1.get().x | 0) >= 0 ? arg1.get().x : null) ?? y;
          }
          const value$ref = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          let value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i], value$ref) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LambdaCoalesce() => Check(
        """
        public static int Run(int x)
        {
            Func<int, int> F = y => (x < 0 ? (int? )null : x) ?? y;
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        class Probe$Closure0_0 {
          x = 0;
          $lambda$Run$0(y) {
            return ((this.x | 0) >= 0 ? this.x : null) ?? y;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + value.$lambda$Run$0(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AnonymousCoalesce() => Check(
        """
        public static int Run(int x)
        {
            Func<int, int> F = delegate (int y)
            {
                return (x < 0 ? (int? )null : x) ?? y;
            };
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        class Probe$Closure0_0 {
          x = 0;
          $lambda$Run$0(y) {
            return ((this.x | 0) >= 0 ? this.x : null) ?? y;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + value.$lambda$Run$0(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MethodGroupCoalesce() => Check(
        """
        public static int Run(int x)
        {
            int Next(int y) => (x < 0 ? (int? )null : x) ?? y;
            Func<int, int> F = Next;
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        class Probe$Closure0_0 {
          x = 0;
          $local$Run$Next$0(y) {
            return ((this.x | 0) >= 0 ? this.x : null) ?? y;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + value.$local$Run$Next$0(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedLambdaCoalesce() => Check(
        """
        public static int Run(int x)
        {
            Func<int, Func<int, int>> make = k => y => k + ((x < 0 ? (int? )null : x) ?? y);
            var F = make(x++);
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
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
          $lambda$Run$0(k) {
            const value = new Probe$Closure0_1;
            value.CS$_3C_3E8__locals1 = this;
            value.k = k | 0;
            return CreateDelegate(value, ($t, ...$a) => Probe$Closure0_1.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_1::<Run>b__1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          }
        }

        class Probe$Closure0_1 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_1", "System.Object"], Probe$Closure0_1.prototype, null);
          }
          CS$_3C_3E8__locals1 = null;
          k = 0;
          $lambda$Run$1(y) {
            return this.k + (((EnsureNotNull(this.CS$_3C_3E8__locals1).x | 0) >= 0 ? EnsureNotNull(this.CS$_3C_3E8__locals1).x : null) ?? y) | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          const value2 = value.$lambda$Run$0(x2);
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + EnsureNotNull(value2)(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedLocalCoalesce() => Check(
        """
        public static int Run(int x)
        {
            int F(int y)
            {
                int Inner() => (x < 0 ? (int? )null : x) ?? y;
                return Inner();
            }

            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            function Inner() {
              return ((x | 0) >= 0 ? x : null) ?? y;
            }
            return Inner();
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SharedCoalesce() => Check(
        """
        public static int Run(int x)
        {
            int Offset() => x++;
            int F(int y) => Offset() + ((x < 0 ? (int? )null : x) ?? y);
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            return Offset() + (((x | 0) >= 0 ? x : null) ?? y) | 0;
          }
          function Offset() {
            const x2 = x;
            x = x2 + 1 | 0;
            return x2;
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EscapingCoalesce() => Check(
        """
        public static int Run(int x)
        {
            Func<int, int> Make()
            {
                return y => (x < 0 ? (int? )null : x) ?? y;
            }

            var F = Make();
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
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
          $local$Run$Make$0() {
            return CreateDelegate(this, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          }
          $lambda$Run$1(y) {
            return ((this.x | 0) >= 0 ? this.x : null) ?? y;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const value2 = value.$local$Run$Make$0();
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + EnsureNotNull(value2)(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecursiveCoalesce() => Check(
        """
        public static int Run(int x)
        {
            int F(int y) => y > 0 ? F(y - 1) + ((x < 0 ? (int? )null : x) ?? y) : x;
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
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
          x |= 0;
          function F(y, arg1) {
            if ((y | 0) <= 0) {
              return arg1.get().x;
            }
            return F(y - 1 | 0, arg1) + (((arg1.get().x | 0) >= 0 ? arg1.get().x : null) ?? y) | 0;
          }
          const value$ref = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          let value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i], value$ref) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FinallyCoalesce() => Check(
        """
        public static int Run(int x)
        {
            int F(int y)
            {
                try
                {
                    return (x < 0 ? (int? )null : x) ?? y;
                }
                finally
                {
                    x += 2;
                }
            }

            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            let result = null;
            let merged;
            try {
              if ((x | 0) >= 0) {
                merged = x;
              } else {
                result = null;
                merged = null;
              }
              result = merged;
              return result ?? y;
            } finally {
              x = x + 2 | 0;
            }
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalTuple() => Check(
        """
        public static int Run(int x)
        {
            int F(int y) => (x++, y).Item1 + y;
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            const x2 = x;
            x = x2 + 1 | 0;
            return x2 + y | 0;
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LambdaTuple() => Check(
        """
        public static int Run(int x)
        {
            Func<int, int> F = y => (x++, y).Item1 + y;
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        class Probe$Closure0_0 {
          x = 0;
          $lambda$Run$0(y) {
            const x = this.x;
            this.x = x + 1 | 0;
            return x + y | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + value.$lambda$Run$0(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AnonymousTuple() => Check(
        """
        public static int Run(int x)
        {
            Func<int, int> F = delegate (int y)
            {
                return (x++, y).Item1 + y;
            };
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        class Probe$Closure0_0 {
          x = 0;
          $lambda$Run$0(y) {
            const x = this.x;
            this.x = x + 1 | 0;
            return x + y | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + value.$lambda$Run$0(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MethodGroupTuple() => Check(
        """
        public static int Run(int x)
        {
            int Next(int y) => (x++, y).Item1 + y;
            Func<int, int> F = Next;
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        class Probe$Closure0_0 {
          x = 0;
          $local$Run$Next$0(y) {
            const x = this.x;
            this.x = x + 1 | 0;
            return x + y | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + value.$local$Run$Next$0(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedLambdaTuple() => Check(
        """
        public static int Run(int x)
        {
            Func<int, Func<int, int>> make = k => y => k + ((x++, y).Item1 + y);
            var F = make(x++);
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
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
          $lambda$Run$0(k) {
            const value = new Probe$Closure0_1;
            value.CS$_3C_3E8__locals1 = this;
            value.k = k | 0;
            return CreateDelegate(value, ($t, ...$a) => Probe$Closure0_1.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_1::<Run>b__1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          }
        }

        class Probe$Closure0_1 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_1", "System.Object"], Probe$Closure0_1.prototype, null);
          }
          CS$_3C_3E8__locals1 = null;
          k = 0;
          $lambda$Run$1(y) {
            const k = this.k;
            const x = EnsureNotNull(this.CS$_3C_3E8__locals1).x;
            EnsureNotNull(this.CS$_3C_3E8__locals1).x = x + 1 | 0;
            return k + (x + y) | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          const value2 = value.$lambda$Run$0(x2);
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + EnsureNotNull(value2)(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedLocalTuple() => Check(
        """
        public static int Run(int x)
        {
            int F(int y)
            {
                int Inner() => (x++, y).Item1 + y;
                return Inner();
            }

            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            function Inner() {
              const x2 = x;
              x = x2 + 1 | 0;
              return x2 + y | 0;
            }
            return Inner();
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SharedTuple() => Check(
        """
        public static int Run(int x)
        {
            int Offset() => x++;
            int F(int y) => Offset() + ((x++, y).Item1 + y);
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            const value = Offset();
            const x2 = x;
            x = x2 + 1 | 0;
            return value + (x2 + y) | 0;
          }
          function Offset() {
            const x2 = x;
            x = x2 + 1 | 0;
            return x2;
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EscapingTuple() => Check(
        """
        public static int Run(int x)
        {
            Func<int, int> Make()
            {
                return y => (x++, y).Item1 + y;
            }

            var F = Make();
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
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
          $local$Run$Make$0() {
            return CreateDelegate(this, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          }
          $lambda$Run$1(y) {
            const x = this.x;
            this.x = x + 1 | 0;
            return x + y | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const value2 = value.$local$Run$Make$0();
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + EnsureNotNull(value2)(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecursiveTuple() => Check(
        """
        public static int Run(int x)
        {
            int F(int y) => y > 0 ? F(y - 1) + ((x++, y).Item1 + y) : x;
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            if ((y | 0) <= 0) {
              return x;
            }
            const value = F(y - 1 | 0);
            const x2 = x;
            x = x2 + 1 | 0;
            return value + (x2 + y) | 0;
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FinallyTuple() => Check(
        """
        public static int Run(int x)
        {
            int F(int y)
            {
                try
                {
                    return (x++, y).Item1 + y;
                }
                finally
                {
                    x += 2;
                }
            }

            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            try {
              const x2 = x;
              x = x2 + 1 | 0;
              return x2 + y | 0;
            } finally {
              x = x + 2 | 0;
            }
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalMask() => Check(
        """
        public static int Run(int x)
        {
            int F(int y) => (x << y) ^ x;
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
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
          x |= 0;
          function F(y, arg1) {
            return arg1.get().x << y ^ arg1.get().x;
          }
          const value$ref = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          let value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i], value$ref) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LambdaMask() => Check(
        """
        public static int Run(int x)
        {
            Func<int, int> F = y => (x << y) ^ x;
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        class Probe$Closure0_0 {
          x = 0;
          $lambda$Run$0(y) {
            return this.x << y ^ this.x;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + value.$lambda$Run$0(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AnonymousMask() => Check(
        """
        public static int Run(int x)
        {
            Func<int, int> F = delegate (int y)
            {
                return (x << y) ^ x;
            };
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        class Probe$Closure0_0 {
          x = 0;
          $lambda$Run$0(y) {
            return this.x << y ^ this.x;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + value.$lambda$Run$0(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MethodGroupMask() => Check(
        """
        public static int Run(int x)
        {
            int Next(int y) => (x << y) ^ x;
            Func<int, int> F = Next;
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        class Probe$Closure0_0 {
          x = 0;
          $local$Run$Next$0(y) {
            return this.x << y ^ this.x;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + value.$local$Run$Next$0(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedLambdaMask() => Check(
        """
        public static int Run(int x)
        {
            Func<int, Func<int, int>> make = k => y => k + ((x << y) ^ x);
            var F = make(x++);
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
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
          $lambda$Run$0(k) {
            const value = new Probe$Closure0_1;
            value.CS$_3C_3E8__locals1 = this;
            value.k = k | 0;
            return CreateDelegate(value, ($t, ...$a) => Probe$Closure0_1.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_1::<Run>b__1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          }
        }

        class Probe$Closure0_1 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_1", "System.Object"], Probe$Closure0_1.prototype, null);
          }
          CS$_3C_3E8__locals1 = null;
          k = 0;
          $lambda$Run$1(y) {
            return this.k + (EnsureNotNull(this.CS$_3C_3E8__locals1).x << y ^ EnsureNotNull(this.CS$_3C_3E8__locals1).x) | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          const value2 = value.$lambda$Run$0(x2);
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + EnsureNotNull(value2)(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedLocalMask() => Check(
        """
        public static int Run(int x)
        {
            int F(int y)
            {
                int Inner() => (x << y) ^ x;
                return Inner();
            }

            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            function Inner() {
              return x << y ^ x;
            }
            return Inner();
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SharedMask() => Check(
        """
        public static int Run(int x)
        {
            int Offset() => x++;
            int F(int y) => Offset() + ((x << y) ^ x);
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            return Offset() + (x << y ^ x) | 0;
          }
          function Offset() {
            const x2 = x;
            x = x2 + 1 | 0;
            return x2;
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EscapingMask() => Check(
        """
        public static int Run(int x)
        {
            Func<int, int> Make()
            {
                return y => (x << y) ^ x;
            }

            var F = Make();
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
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
          $local$Run$Make$0() {
            return CreateDelegate(this, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          }
          $lambda$Run$1(y) {
            return this.x << y ^ this.x;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const value2 = value.$local$Run$Make$0();
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + EnsureNotNull(value2)(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecursiveMask() => Check(
        """
        public static int Run(int x)
        {
            int F(int y) => y > 0 ? F(y - 1) + ((x << y) ^ x) : x;
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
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
          x |= 0;
          function F(y, arg1) {
            return (y | 0) <= 0 ? arg1.get().x : F(y - 1 | 0, arg1) + (arg1.get().x << y ^ arg1.get().x) | 0;
          }
          const value$ref = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          let value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i], value$ref) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FinallyMask() => Check(
        """
        public static int Run(int x)
        {
            int F(int y)
            {
                try
                {
                    return (x << y) ^ x;
                }
                finally
                {
                    x += 2;
                }
            }

            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            try {
              return x << y ^ x;
            } finally {
              x = x + 2 | 0;
            }
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalPattern() => Check(
        """
        public static int Run(int x)
        {
            int F(int y) => x is >= 0 and < 3 ? y : x;
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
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
          x |= 0;
          function F(y, arg1) {
            return (arg1.get().x | 0) < 0 || (arg1.get().x | 0) >= 3 ? arg1.get().x : y;
          }
          const value$ref = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          let value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i], value$ref) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LambdaPattern() => Check(
        """
        public static int Run(int x)
        {
            Func<int, int> F = y => x is >= 0 and < 3 ? y : x;
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        class Probe$Closure0_0 {
          x = 0;
          $lambda$Run$0(y) {
            return (this.x | 0) < 0 || (this.x | 0) >= 3 ? this.x : y;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + value.$lambda$Run$0(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AnonymousPattern() => Check(
        """
        public static int Run(int x)
        {
            Func<int, int> F = delegate (int y)
            {
                return x is >= 0 and < 3 ? y : x;
            };
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        class Probe$Closure0_0 {
          x = 0;
          $lambda$Run$0(y) {
            return (this.x | 0) < 0 || (this.x | 0) >= 3 ? this.x : y;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + value.$lambda$Run$0(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MethodGroupPattern() => Check(
        """
        public static int Run(int x)
        {
            int Next(int y) => x is >= 0 and < 3 ? y : x;
            Func<int, int> F = Next;
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        class Probe$Closure0_0 {
          x = 0;
          $local$Run$Next$0(y) {
            return (this.x | 0) < 0 || (this.x | 0) >= 3 ? this.x : y;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + value.$local$Run$Next$0(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedLambdaPattern() => Check(
        """
        public static int Run(int x)
        {
            Func<int, Func<int, int>> make = k => y => k + (x is >= 0 and < 3 ? y : x);
            var F = make(x++);
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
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
          $lambda$Run$0(k) {
            const value = new Probe$Closure0_1;
            value.CS$_3C_3E8__locals1 = this;
            value.k = k | 0;
            return CreateDelegate(value, ($t, ...$a) => Probe$Closure0_1.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_1::<Run>b__1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          }
        }

        class Probe$Closure0_1 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_1", "System.Object"], Probe$Closure0_1.prototype, null);
          }
          CS$_3C_3E8__locals1 = null;
          k = 0;
          $lambda$Run$1(y) {
            return this.k + ((EnsureNotNull(this.CS$_3C_3E8__locals1).x | 0) >= 0 && (EnsureNotNull(this.CS$_3C_3E8__locals1).x | 0) < 3 ? y : EnsureNotNull(this.CS$_3C_3E8__locals1).x) | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          const value2 = value.$lambda$Run$0(x2);
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + EnsureNotNull(value2)(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedLocalPattern() => Check(
        """
        public static int Run(int x)
        {
            int F(int y)
            {
                int Inner() => x is >= 0 and < 3 ? y : x;
                return Inner();
            }

            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            function Inner() {
              return (x | 0) < 0 || (x | 0) >= 3 ? x : y;
            }
            return Inner();
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SharedPattern() => Check(
        """
        public static int Run(int x)
        {
            int Offset() => x++;
            int F(int y) => Offset() + (x is >= 0 and < 3 ? y : x);
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            return Offset() + ((x | 0) >= 0 && (x | 0) < 3 ? y : x) | 0;
          }
          function Offset() {
            const x2 = x;
            x = x2 + 1 | 0;
            return x2;
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EscapingPattern() => Check(
        """
        public static int Run(int x)
        {
            Func<int, int> Make()
            {
                return y => x is >= 0 and < 3 ? y : x;
            }

            var F = Make();
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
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
          $local$Run$Make$0() {
            return CreateDelegate(this, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          }
          $lambda$Run$1(y) {
            return (this.x | 0) < 0 || (this.x | 0) >= 3 ? this.x : y;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const value2 = value.$local$Run$Make$0();
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + EnsureNotNull(value2)(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecursivePattern() => Check(
        """
        public static int Run(int x)
        {
            int F(int y) => y > 0 ? F(y - 1) + (x is >= 0 and < 3 ? y : x) : x;
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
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
          x |= 0;
          function F(y, arg1) {
            if ((y | 0) <= 0) {
              return arg1.get().x;
            }
            return F(y - 1 | 0, arg1) + ((arg1.get().x | 0) >= 0 && (arg1.get().x | 0) < 3 ? y : arg1.get().x) | 0;
          }
          const value$ref = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          let value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i], value$ref) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FinallyPattern() => Check(
        """
        public static int Run(int x)
        {
            int F(int y)
            {
                try
                {
                    return x is >= 0 and < 3 ? y : x;
                }
                finally
                {
                    x += 2;
                }
            }

            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            try {
              return (x | 0) >= 0 && (x | 0) < 3 ? y : x;
            } finally {
              x = x + 2 | 0;
            }
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalArgumentOrder() => Check(
        """
        public static int Run(int x)
        {
            int F(int y) => (x++ * 10) + (x += y);
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            const x2 = x;
            x = x2 + 1 | 0;
            const value = x + y | 0;
            x = value;
            return x2 * 10 + value | 0;
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LambdaArgumentOrder() => Check(
        """
        public static int Run(int x)
        {
            Func<int, int> F = y => (x++ * 10) + (x += y);
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        class Probe$Closure0_0 {
          x = 0;
          $lambda$Run$0(y) {
            const x = this.x;
            this.x = x + 1 | 0;
            const value = this.x + y | 0;
            this.x = value;
            return x * 10 + value | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + value.$lambda$Run$0(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AnonymousArgumentOrder() => Check(
        """
        public static int Run(int x)
        {
            Func<int, int> F = delegate (int y)
            {
                return (x++ * 10) + (x += y);
            };
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        class Probe$Closure0_0 {
          x = 0;
          $lambda$Run$0(y) {
            const x = this.x;
            this.x = x + 1 | 0;
            const value = this.x + y | 0;
            this.x = value;
            return x * 10 + value | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + value.$lambda$Run$0(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MethodGroupArgumentOrder() => Check(
        """
        public static int Run(int x)
        {
            int Next(int y) => (x++ * 10) + (x += y);
            Func<int, int> F = Next;
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        class Probe$Closure0_0 {
          x = 0;
          $local$Run$Next$0(y) {
            const x = this.x;
            this.x = x + 1 | 0;
            const value = this.x + y | 0;
            this.x = value;
            return x * 10 + value | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + value.$local$Run$Next$0(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedLambdaArgumentOrder() => Check(
        """
        public static int Run(int x)
        {
            Func<int, Func<int, int>> make = k => y => k + ((x++ * 10) + (x += y));
            var F = make(x++);
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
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
          $lambda$Run$0(k) {
            const value = new Probe$Closure0_1;
            value.CS$_3C_3E8__locals1 = this;
            value.k = k | 0;
            return CreateDelegate(value, ($t, ...$a) => Probe$Closure0_1.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_1::<Run>b__1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          }
        }

        class Probe$Closure0_1 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_1", "System.Object"], Probe$Closure0_1.prototype, null);
          }
          CS$_3C_3E8__locals1 = null;
          k = 0;
          $lambda$Run$1(y) {
            const k = this.k;
            const x = EnsureNotNull(this.CS$_3C_3E8__locals1).x;
            EnsureNotNull(this.CS$_3C_3E8__locals1).x = x + 1 | 0;
            const value2 = this.CS$_3C_3E8__locals1;
            const value = EnsureNotNull(this.CS$_3C_3E8__locals1).x + y | 0;
            EnsureNotNull(value2).x = value;
            return k + (x * 10 + value) | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          const value2 = value.$lambda$Run$0(x2);
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + EnsureNotNull(value2)(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedLocalArgumentOrder() => Check(
        """
        public static int Run(int x)
        {
            int F(int y)
            {
                int Inner() => (x++ * 10) + (x += y);
                return Inner();
            }

            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            function Inner() {
              const x2 = x;
              x = x2 + 1 | 0;
              const value = x + y | 0;
              x = value;
              return x2 * 10 + value | 0;
            }
            return Inner();
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SharedArgumentOrder() => Check(
        """
        public static int Run(int x)
        {
            int Offset() => x++;
            int F(int y) => Offset() + ((x++ * 10) + (x += y));
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            const value2 = Offset();
            const x2 = x;
            x = x2 + 1 | 0;
            const value = x + y | 0;
            x = value;
            return value2 + (x2 * 10 + value) | 0;
          }
          function Offset() {
            const x2 = x;
            x = x2 + 1 | 0;
            return x2;
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EscapingArgumentOrder() => Check(
        """
        public static int Run(int x)
        {
            Func<int, int> Make()
            {
                return y => (x++ * 10) + (x += y);
            }

            var F = Make();
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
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
          $local$Run$Make$0() {
            return CreateDelegate(this, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          }
          $lambda$Run$1(y) {
            const x = this.x;
            this.x = x + 1 | 0;
            const value = this.x + y | 0;
            this.x = value;
            return x * 10 + value | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const value2 = value.$local$Run$Make$0();
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + EnsureNotNull(value2)(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecursiveArgumentOrder() => Check(
        """
        public static int Run(int x)
        {
            int F(int y) => y > 0 ? F(y - 1) + ((x++ * 10) + (x += y)) : x;
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            if ((y | 0) <= 0) {
              return x;
            }
            const value = F(y - 1 | 0);
            const x2 = x;
            x = x2 + 1 | 0;
            const value2 = x + y | 0;
            x = value2;
            return value + (x2 * 10 + value2) | 0;
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FinallyArgumentOrder() => Check(
        """
        public static int Run(int x)
        {
            int F(int y)
            {
                try
                {
                    return (x++ * 10) + (x += y);
                }
                finally
                {
                    x += 2;
                }
            }

            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function F(y) {
            try {
              const x2 = x;
              x = x2 + 1 | 0;
              const value = x + y | 0;
              x = value;
              return x2 * 10 + value | 0;
            } finally {
              x = x + 2 | 0;
            }
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalDivide() => Check(
        """
        public static int Run(int x)
        {
            int F(int y) => y == 0 ? x : x / y;
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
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
          x |= 0;
          function F(y, arg1) {
            return y ? DivideInt32(arg1.get().x, y) : arg1.get().x;
          }
          const value$ref = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          let value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i], value$ref) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LambdaDivide() => Check(
        """
        public static int Run(int x)
        {
            Func<int, int> F = y => y == 0 ? x : x / y;
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $lambda$Run$0(y) {
            return y ? DivideInt32(this.x, y) : this.x;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + value.$lambda$Run$0(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AnonymousDivide() => Check(
        """
        public static int Run(int x)
        {
            Func<int, int> F = delegate (int y)
            {
                return y == 0 ? x : x / y;
            };
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $lambda$Run$0(y) {
            return y ? DivideInt32(this.x, y) : this.x;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + value.$lambda$Run$0(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MethodGroupDivide() => Check(
        """
        public static int Run(int x)
        {
            int Next(int y) => y == 0 ? x : x / y;
            Func<int, int> F = Next;
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$Next$0(y) {
            return y ? DivideInt32(this.x, y) : this.x;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + value.$local$Run$Next$0(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedLambdaDivide() => Check(
        """
        public static int Run(int x)
        {
            Func<int, Func<int, int>> make = k => y => k + (y == 0 ? x : x / y);
            var F = make(x++);
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          $lambda$Run$0(k) {
            const value = new Probe$Closure0_1;
            value.CS$_3C_3E8__locals1 = this;
            value.k = k | 0;
            return CreateDelegate(value, ($t, ...$a) => Probe$Closure0_1.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_1::<Run>b__1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          }
        }

        class Probe$Closure0_1 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_1", "System.Object"], Probe$Closure0_1.prototype, null);
          }
          CS$_3C_3E8__locals1 = null;
          k = 0;
          $lambda$Run$1(y) {
            return this.k + (y ? DivideInt32(EnsureNotNull(this.CS$_3C_3E8__locals1).x, y) : EnsureNotNull(this.CS$_3C_3E8__locals1).x) | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          const value2 = value.$lambda$Run$0(x2);
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + EnsureNotNull(value2)(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedLocalDivide() => Check(
        """
        public static int Run(int x)
        {
            int F(int y)
            {
                int Inner() => y == 0 ? x : x / y;
                return Inner();
            }

            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x |= 0;
          function F(y) {
            function Inner() {
              return y ? DivideInt32(x, y) : x;
            }
            return Inner();
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SharedDivide() => Check(
        """
        public static int Run(int x)
        {
            int Offset() => x++;
            int F(int y) => Offset() + (y == 0 ? x : x / y);
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x |= 0;
          function F(y) {
            return Offset() + (y ? DivideInt32(x, y) : x) | 0;
          }
          function Offset() {
            const x2 = x;
            x = x2 + 1 | 0;
            return x2;
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EscapingDivide() => Check(
        """
        public static int Run(int x)
        {
            Func<int, int> Make()
            {
                return y => y == 0 ? x : x / y;
            }

            var F = Make();
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          $local$Run$Make$0() {
            return CreateDelegate(this, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          }
          $lambda$Run$1(y) {
            return y ? DivideInt32(this.x, y) : this.x;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const value2 = value.$local$Run$Make$0();
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (const item of array) {
            total = total * 5 + EnsureNotNull(value2)(item) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecursiveDivide() => Check(
        """
        public static int Run(int x)
        {
            int F(int y) => y > 0 ? F(y - 1) + (y == 0 ? x : x / y) : x;
            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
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
          x |= 0;
          function F(y, arg1) {
            if ((y | 0) <= 0) {
              return arg1.get().x;
            }
            return F(y - 1 | 0, arg1) + (y ? DivideInt32(arg1.get().x, y) : arg1.get().x) | 0;
          }
          const value$ref = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          let value = new Probe$Closure0_0;
          value.x = x;
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i], value$ref) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FinallyDivide() => Check(
        """
        public static int Run(int x)
        {
            int F(int y)
            {
                try
                {
                    return y == 0 ? x : x / y;
                }
                finally
                {
                    x += 2;
                }
            }

            int sum = 0;
            foreach (int i in new[]
            {
                0,
                1,
                2
            }

            )
                sum = sum * 5 + F(i);
            return sum + x;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x |= 0;
          function F(y) {
            try {
              return y ? DivideInt32(x, y) : x;
            } finally {
              x = x + 2 | 0;
            }
          }
          let total = 0;
          const array = Int32Array.of(0, 1, 2);
          for (let i = 0; i < array.length; i++) {
            total = total * 5 + F(array[i]) | 0;
          }
          return total + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
