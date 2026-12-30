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
          x = x | 0;
          function F(y, arg1) {
            return arg1.get().x + y | 0;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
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
          $lambda$Run$0(y) {
            return EnsureNotNull(this).x + y | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value2 = item;
            total = Math.imul(total, 5) + callback(value2) | 0;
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
          $lambda$Run$0(y) {
            return EnsureNotNull(this).x + y | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value2 = item;
            total = Math.imul(total, 5) + callback(value2) | 0;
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
          $local$Run$Next$0(y) {
            return EnsureNotNull(this).x + y | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$local$Run$Next$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>g__Next|0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value2 = item;
            total = Math.imul(total, 5) + callback(value2) | 0;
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
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(k) {
            const value = Probe$Closure0_1.$new();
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
          static $new() {
            const $o = new Probe$Closure0_1;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$1(y) {
            return EnsureNotNull(this).k + (EnsureNotNull(EnsureNotNull(this).CS$_3C_3E8__locals1).x + y | 0) | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/System.Func`2<int32,int32><int32>|", "System.Func<System.Int32, System.Func<System.Int32, System.Int32>>", 2, 1);
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          const value2 = callback(x2);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value3 = item;
            total = Math.imul(total, 5) + EnsureNotNull(value2)(value3) | 0;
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

        function $local$Run$F$0_0(y, arg1) {
          let value = new Probe$Closure0_1;
          value.y = y | 0;
          return $local$Run$Inner$0_1(arg1, CreateReference(() => value, $v => {
            value = Clone($v, value);
          }));
        }
        function $local$Run$Inner$0_1(arg0, arg1) {
          return arg0.get().x + arg1.get().y | 0;
        }
        export function Run(x) {
          x = x | 0;
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + $local$Run$F$0_0(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
          function F(y, arg1) {
            return Offset(arg1) + (arg1.get().x + y | 0) | 0;
          }
          function Offset(arg0) {
            const x = arg0.get().x;
            arg0.get().x = x + 1 | 0;
            return x;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$Make$0() {
            return CreateDelegate(this, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          }
          $lambda$Run$1(y) {
            return EnsureNotNull(this).x + y | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const value2 = value.$local$Run$Make$0();
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value3 = item;
            total = Math.imul(total, 5) + EnsureNotNull(value2)(value3) | 0;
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
          x = x | 0;
          function F(y, arg1) {
            return (y | 0) <= 0 ? arg1.get().x : F(y - 1 | 0, arg1) + (arg1.get().x + y | 0) | 0;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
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
          function F(y, arg1) {
            try {
              return arg1.get().x + y | 0;
            } finally {
              const x = arg1.get().x;
              arg1.get().x = x + 2 | 0;
            }
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
          function F(y, arg1) {
            const x = arg1.get().x;
            arg1.get().x = x + 1 | 0;
            return x + y | 0;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
          $lambda$Run$0(y) {
            const x = EnsureNotNull(this).x;
            EnsureNotNull(this).x = x + 1 | 0;
            return x + y | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value2 = item;
            total = Math.imul(total, 5) + callback(value2) | 0;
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
          $lambda$Run$0(y) {
            const x = EnsureNotNull(this).x;
            EnsureNotNull(this).x = x + 1 | 0;
            return x + y | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value2 = item;
            total = Math.imul(total, 5) + callback(value2) | 0;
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
          $local$Run$Next$0(y) {
            const x = EnsureNotNull(this).x;
            EnsureNotNull(this).x = x + 1 | 0;
            return x + y | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$local$Run$Next$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>g__Next|0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value2 = item;
            total = Math.imul(total, 5) + callback(value2) | 0;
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
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(k) {
            const value = Probe$Closure0_1.$new();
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
          static $new() {
            const $o = new Probe$Closure0_1;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$1(y) {
            const k = EnsureNotNull(this).k;
            const x = EnsureNotNull(EnsureNotNull(this).CS$_3C_3E8__locals1).x;
            const value2 = EnsureNotNull(this).CS$_3C_3E8__locals1;
            const value = x + 1 | 0;
            EnsureNotNull(value2).x = value | 0;
            return k + (x + y | 0) | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/System.Func`2<int32,int32><int32>|", "System.Func<System.Int32, System.Func<System.Int32, System.Int32>>", 2, 1);
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          const value2 = callback(x2);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value3 = item;
            total = Math.imul(total, 5) + EnsureNotNull(value2)(value3) | 0;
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

        function $local$Run$F$0_0(y, arg1) {
          let value = new Probe$Closure0_1;
          value.y = y | 0;
          return $local$Run$Inner$0_1(arg1, CreateReference(() => value, $v => {
            value = Clone($v, value);
          }));
        }
        function $local$Run$Inner$0_1(arg0, arg1) {
          const x = arg0.get().x;
          arg0.get().x = x + 1 | 0;
          return x + arg1.get().y | 0;
        }
        export function Run(x) {
          x = x | 0;
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + $local$Run$F$0_0(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
          function F(y, arg1) {
            const value = Offset(arg1);
            const x = arg1.get().x;
            arg1.get().x = x + 1 | 0;
            return value + (x + y | 0) | 0;
          }
          function Offset(arg0) {
            const x = arg0.get().x;
            arg0.get().x = x + 1 | 0;
            return x;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$Make$0() {
            return CreateDelegate(this, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          }
          $lambda$Run$1(y) {
            const x = EnsureNotNull(this).x;
            EnsureNotNull(this).x = x + 1 | 0;
            return x + y | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const value2 = value.$local$Run$Make$0();
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value3 = item;
            total = Math.imul(total, 5) + EnsureNotNull(value2)(value3) | 0;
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
          function F(y, arg1) {
            if ((y | 0) <= 0) {
              return arg1.get().x;
            }
            const value = F(y - 1 | 0, arg1);
            const x = arg1.get().x;
            arg1.get().x = x + 1 | 0;
            return value + (x + y | 0) | 0;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
          function F(y, arg1) {
            try {
              const x2 = arg1.get().x;
              arg1.get().x = x2 + 1 | 0;
              return x2 + y | 0;
            } finally {
              const x = arg1.get().x;
              arg1.get().x = x + 2 | 0;
            }
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
          x = x | 0;
          function F(y, arg1) {
            const value2 = Math.imul(arg1.get().x, y);
            const value = value2;
            arg1.get().x = value2 | 0;
            return value;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(y) {
            const value2 = Math.imul(EnsureNotNull(this).x, y);
            const value = value2;
            EnsureNotNull(this).x = value2 | 0;
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value2 = item;
            total = Math.imul(total, 5) + callback(value2) | 0;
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
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(y) {
            const value2 = Math.imul(EnsureNotNull(this).x, y);
            const value = value2;
            EnsureNotNull(this).x = value2 | 0;
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value2 = item;
            total = Math.imul(total, 5) + callback(value2) | 0;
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
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$Next$0(y) {
            const value2 = Math.imul(EnsureNotNull(this).x, y);
            const value = value2;
            EnsureNotNull(this).x = value2 | 0;
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$local$Run$Next$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>g__Next|0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value2 = item;
            total = Math.imul(total, 5) + callback(value2) | 0;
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
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(k) {
            const value = Probe$Closure0_1.$new();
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
          static $new() {
            const $o = new Probe$Closure0_1;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$1(y) {
            const k = EnsureNotNull(this).k;
            const value3 = EnsureNotNull(this).CS$_3C_3E8__locals1;
            const value2 = Math.imul(EnsureNotNull(EnsureNotNull(this).CS$_3C_3E8__locals1).x, y);
            const value = value2;
            EnsureNotNull(value3).x = value2 | 0;
            return k + value | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/System.Func`2<int32,int32><int32>|", "System.Func<System.Int32, System.Func<System.Int32, System.Int32>>", 2, 1);
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          const value2 = callback(x2);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value3 = item;
            total = Math.imul(total, 5) + EnsureNotNull(value2)(value3) | 0;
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

        function $local$Run$F$0_0(y, arg1) {
          let value = new Probe$Closure0_1;
          value.y = y | 0;
          return $local$Run$Inner$0_1(arg1, CreateReference(() => value, $v => {
            value = Clone($v, value);
          }));
        }
        function $local$Run$Inner$0_1(arg0, arg1) {
          const value2 = Math.imul(arg0.get().x, arg1.get().y);
          const value = value2;
          arg0.get().x = value2 | 0;
          return value;
        }
        export function Run(x) {
          x = x | 0;
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + $local$Run$F$0_0(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
          function F(y, arg1) {
            const value3 = Offset(arg1);
            const value2 = Math.imul(arg1.get().x, y);
            const value = value2;
            arg1.get().x = value2 | 0;
            return value3 + value | 0;
          }
          function Offset(arg0) {
            const x = arg0.get().x;
            arg0.get().x = x + 1 | 0;
            return x;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$Make$0() {
            return CreateDelegate(this, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          }
          $lambda$Run$1(y) {
            const value2 = Math.imul(EnsureNotNull(this).x, y);
            const value = value2;
            EnsureNotNull(this).x = value2 | 0;
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const value2 = value.$local$Run$Make$0();
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value3 = item;
            total = Math.imul(total, 5) + EnsureNotNull(value2)(value3) | 0;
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
          function F(y, arg1) {
            if ((y | 0) <= 0) {
              return arg1.get().x;
            }
            const value3 = F(y - 1 | 0, arg1);
            const value2 = Math.imul(arg1.get().x, y);
            const value = value2;
            arg1.get().x = value2 | 0;
            return value3 + value | 0;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
          x = x | 0;
          function F(y, arg1) {
            try {
              const value2 = Math.imul(arg1.get().x, y);
              const value = value2;
              arg1.get().x = value2 | 0;
              return value;
            } finally {
              const x = arg1.get().x;
              arg1.get().x = x + 2 | 0;
            }
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
          function F(y, arg1) {
            const value2 = arg1.get().x + (y + 1 | 0) | 0;
            const value = value2;
            arg1.get().x = value2 | 0;
            return value;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
          $lambda$Run$0(y) {
            const value2 = EnsureNotNull(this).x + (y + 1 | 0) | 0;
            const value = value2;
            EnsureNotNull(this).x = value2 | 0;
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value2 = item;
            total = Math.imul(total, 5) + callback(value2) | 0;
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
          $lambda$Run$0(y) {
            const value2 = EnsureNotNull(this).x + (y + 1 | 0) | 0;
            const value = value2;
            EnsureNotNull(this).x = value2 | 0;
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value2 = item;
            total = Math.imul(total, 5) + callback(value2) | 0;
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
          $local$Run$Next$0(y) {
            const value2 = EnsureNotNull(this).x + (y + 1 | 0) | 0;
            const value = value2;
            EnsureNotNull(this).x = value2 | 0;
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$local$Run$Next$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>g__Next|0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value2 = item;
            total = Math.imul(total, 5) + callback(value2) | 0;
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
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(k) {
            const value = Probe$Closure0_1.$new();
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
          static $new() {
            const $o = new Probe$Closure0_1;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$1(y) {
            const k = EnsureNotNull(this).k;
            const value3 = EnsureNotNull(this).CS$_3C_3E8__locals1;
            const value2 = EnsureNotNull(EnsureNotNull(this).CS$_3C_3E8__locals1).x + (y + 1 | 0) | 0;
            const value = value2;
            EnsureNotNull(value3).x = value2 | 0;
            return k + value | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/System.Func`2<int32,int32><int32>|", "System.Func<System.Int32, System.Func<System.Int32, System.Int32>>", 2, 1);
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          const value2 = callback(x2);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value3 = item;
            total = Math.imul(total, 5) + EnsureNotNull(value2)(value3) | 0;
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

        function $local$Run$F$0_0(y, arg1) {
          let value = new Probe$Closure0_1;
          value.y = y | 0;
          return $local$Run$Inner$0_1(arg1, CreateReference(() => value, $v => {
            value = Clone($v, value);
          }));
        }
        function $local$Run$Inner$0_1(arg0, arg1) {
          const value2 = arg0.get().x + (arg1.get().y + 1 | 0) | 0;
          const value = value2;
          arg0.get().x = value2 | 0;
          return value;
        }
        export function Run(x) {
          x = x | 0;
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + $local$Run$F$0_0(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
          function F(y, arg1) {
            const value3 = Offset(arg1);
            const value2 = arg1.get().x + (y + 1 | 0) | 0;
            const value = value2;
            arg1.get().x = value2 | 0;
            return value3 + value | 0;
          }
          function Offset(arg0) {
            const x = arg0.get().x;
            arg0.get().x = x + 1 | 0;
            return x;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$Make$0() {
            return CreateDelegate(this, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          }
          $lambda$Run$1(y) {
            const value2 = EnsureNotNull(this).x + (y + 1 | 0) | 0;
            const value = value2;
            EnsureNotNull(this).x = value2 | 0;
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const value2 = value.$local$Run$Make$0();
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value3 = item;
            total = Math.imul(total, 5) + EnsureNotNull(value2)(value3) | 0;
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
          function F(y, arg1) {
            if ((y | 0) <= 0) {
              return arg1.get().x;
            }
            const value3 = F(y - 1 | 0, arg1);
            const value2 = arg1.get().x + (y + 1 | 0) | 0;
            const value = value2;
            arg1.get().x = value2 | 0;
            return value3 + value | 0;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
          function F(y, arg1) {
            try {
              const value2 = arg1.get().x + (y + 1 | 0) | 0;
              const value = value2;
              arg1.get().x = value2 | 0;
              return value;
            } finally {
              const x = arg1.get().x;
              arg1.get().x = x + 2 | 0;
            }
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
          function F(y, arg1) {
            if (!((arg1.get().x | 0) <= 0)) {
              const value = arg1.get().x + 1 | 0;
              arg1.get().x = value | 0;
              if (value > 1) {
                return y;
              }
            }
            return arg1.get().x;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
          $lambda$Run$0(y) {
            if (!((EnsureNotNull(this).x | 0) <= 0)) {
              const value = EnsureNotNull(this).x + 1 | 0;
              EnsureNotNull(this).x = value | 0;
              if (value > 1) {
                return y;
              }
            }
            return EnsureNotNull(this).x;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value2 = item;
            total = Math.imul(total, 5) + callback(value2) | 0;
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
          $lambda$Run$0(y) {
            if (!((EnsureNotNull(this).x | 0) <= 0)) {
              const value = EnsureNotNull(this).x + 1 | 0;
              EnsureNotNull(this).x = value | 0;
              if (value > 1) {
                return y;
              }
            }
            return EnsureNotNull(this).x;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value2 = item;
            total = Math.imul(total, 5) + callback(value2) | 0;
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
          $local$Run$Next$0(y) {
            if (!((EnsureNotNull(this).x | 0) <= 0)) {
              const value = EnsureNotNull(this).x + 1 | 0;
              EnsureNotNull(this).x = value | 0;
              if (value > 1) {
                return y;
              }
            }
            return EnsureNotNull(this).x;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$local$Run$Next$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>g__Next|0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value2 = item;
            total = Math.imul(total, 5) + callback(value2) | 0;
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
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(k) {
            const value = Probe$Closure0_1.$new();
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
          static $new() {
            const $o = new Probe$Closure0_1;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$1(y) {
            let merged;
            let k;
            $join0: {
              k = EnsureNotNull(this).k;
              if (!((EnsureNotNull(EnsureNotNull(this).CS$_3C_3E8__locals1).x | 0) <= 0)) {
                const value = EnsureNotNull(EnsureNotNull(this).CS$_3C_3E8__locals1).x + 1 | 0;
                EnsureNotNull(EnsureNotNull(this).CS$_3C_3E8__locals1).x = value | 0;
                if (value > 1) {
                  merged = y;
                  break $join0;
                }
              }
              merged = EnsureNotNull(EnsureNotNull(this).CS$_3C_3E8__locals1).x;
            }
            return k + merged | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/System.Func`2<int32,int32><int32>|", "System.Func<System.Int32, System.Func<System.Int32, System.Int32>>", 2, 1);
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          const value2 = callback(x2);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value3 = item;
            total = Math.imul(total, 5) + EnsureNotNull(value2)(value3) | 0;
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

        function $local$Run$F$0_0(y, arg1) {
          let value = new Probe$Closure0_1;
          value.y = y | 0;
          return $local$Run$Inner$0_1(arg1, CreateReference(() => value, $v => {
            value = Clone($v, value);
          }));
        }
        function $local$Run$Inner$0_1(arg0, arg1) {
          if (!((arg0.get().x | 0) <= 0)) {
            const value = arg0.get().x + 1 | 0;
            arg0.get().x = value | 0;
            if (value > 1) {
              return arg1.get().y;
            }
          }
          return arg0.get().x;
        }
        export function Run(x) {
          x = x | 0;
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + $local$Run$F$0_0(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
          function F(y, arg1) {
            let merged;
            let value2;
            $join0: {
              value2 = Offset(arg1);
              if (!((arg1.get().x | 0) <= 0)) {
                const value = arg1.get().x + 1 | 0;
                arg1.get().x = value | 0;
                if (value > 1) {
                  merged = y;
                  break $join0;
                }
              }
              merged = arg1.get().x;
            }
            return value2 + merged | 0;
          }
          function Offset(arg0) {
            const x = arg0.get().x;
            arg0.get().x = x + 1 | 0;
            return x;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$Make$0() {
            return CreateDelegate(this, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          }
          $lambda$Run$1(y) {
            if (!((EnsureNotNull(this).x | 0) <= 0)) {
              const value = EnsureNotNull(this).x + 1 | 0;
              EnsureNotNull(this).x = value | 0;
              if (value > 1) {
                return y;
              }
            }
            return EnsureNotNull(this).x;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const value2 = value.$local$Run$Make$0();
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value3 = item;
            total = Math.imul(total, 5) + EnsureNotNull(value2)(value3) | 0;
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
          function F(y, arg1) {
            let merged;
            let value2;
            $join0: {
              if ((y | 0) <= 0) {
                return arg1.get().x;
              }
              value2 = F(y - 1 | 0, arg1);
              if (!((arg1.get().x | 0) <= 0)) {
                const value = arg1.get().x + 1 | 0;
                arg1.get().x = value | 0;
                if (value > 1) {
                  merged = y;
                  break $join0;
                }
              }
              merged = arg1.get().x;
            }
            return value2 + merged | 0;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
          function F(y, arg1) {
            let merged;
            try {
              $join0: {
                if (!((arg1.get().x | 0) <= 0)) {
                  const value = arg1.get().x + 1 | 0;
                  arg1.get().x = value | 0;
                  if (value > 1) {
                    merged = y;
                    break $join0;
                  }
                }
                merged = arg1.get().x;
              }
              return merged;
            } finally {
              const x = arg1.get().x;
              arg1.get().x = x + 2 | 0;
            }
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
          function F(y, arg1) {
            if ((y | 0) <= 0) {
              const value = arg1.get().x - 1 | 0;
              arg1.get().x = value | 0;
              return value;
            } else {
              const x = arg1.get().x;
              arg1.get().x = x + 1 | 0;
              return x;
            }
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
          $lambda$Run$0(y) {
            if ((y | 0) <= 0) {
              const value = EnsureNotNull(this).x - 1 | 0;
              EnsureNotNull(this).x = value | 0;
              return value;
            } else {
              const x = EnsureNotNull(this).x;
              EnsureNotNull(this).x = x + 1 | 0;
              return x;
            }
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value2 = item;
            total = Math.imul(total, 5) + callback(value2) | 0;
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
          $lambda$Run$0(y) {
            if ((y | 0) <= 0) {
              const value = EnsureNotNull(this).x - 1 | 0;
              EnsureNotNull(this).x = value | 0;
              return value;
            } else {
              const x = EnsureNotNull(this).x;
              EnsureNotNull(this).x = x + 1 | 0;
              return x;
            }
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value2 = item;
            total = Math.imul(total, 5) + callback(value2) | 0;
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
          $local$Run$Next$0(y) {
            if ((y | 0) <= 0) {
              const value = EnsureNotNull(this).x - 1 | 0;
              EnsureNotNull(this).x = value | 0;
              return value;
            } else {
              const x = EnsureNotNull(this).x;
              EnsureNotNull(this).x = x + 1 | 0;
              return x;
            }
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$local$Run$Next$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>g__Next|0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value2 = item;
            total = Math.imul(total, 5) + callback(value2) | 0;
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
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(k) {
            const value = Probe$Closure0_1.$new();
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
          static $new() {
            const $o = new Probe$Closure0_1;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$1(y) {
            let merged;
            const k = EnsureNotNull(this).k;
            if ((y | 0) <= 0) {
              const value = EnsureNotNull(EnsureNotNull(this).CS$_3C_3E8__locals1).x - 1 | 0;
              EnsureNotNull(EnsureNotNull(this).CS$_3C_3E8__locals1).x = value | 0;
              merged = value;
            } else {
              const x = EnsureNotNull(EnsureNotNull(this).CS$_3C_3E8__locals1).x;
              const value3 = EnsureNotNull(this).CS$_3C_3E8__locals1;
              const value2 = x + 1 | 0;
              EnsureNotNull(value3).x = value2 | 0;
              merged = x;
            }
            return k + merged | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/System.Func`2<int32,int32><int32>|", "System.Func<System.Int32, System.Func<System.Int32, System.Int32>>", 2, 1);
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          const value2 = callback(x2);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value3 = item;
            total = Math.imul(total, 5) + EnsureNotNull(value2)(value3) | 0;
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

        function $local$Run$F$0_0(y, arg1) {
          let value = new Probe$Closure0_1;
          value.y = y | 0;
          return $local$Run$Inner$0_1(arg1, CreateReference(() => value, $v => {
            value = Clone($v, value);
          }));
        }
        function $local$Run$Inner$0_1(arg0, arg1) {
          if ((arg1.get().y | 0) <= 0) {
            const value = arg0.get().x - 1 | 0;
            arg0.get().x = value | 0;
            return value;
          } else {
            const x = arg0.get().x;
            arg0.get().x = x + 1 | 0;
            return x;
          }
        }
        export function Run(x) {
          x = x | 0;
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + $local$Run$F$0_0(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
          function F(y, arg1) {
            let merged;
            const value2 = Offset(arg1);
            if ((y | 0) <= 0) {
              const value = arg1.get().x - 1 | 0;
              arg1.get().x = value | 0;
              merged = value;
            } else {
              const x = arg1.get().x;
              arg1.get().x = x + 1 | 0;
              merged = x;
            }
            return value2 + merged | 0;
          }
          function Offset(arg0) {
            const x = arg0.get().x;
            arg0.get().x = x + 1 | 0;
            return x;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$Make$0() {
            return CreateDelegate(this, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          }
          $lambda$Run$1(y) {
            if ((y | 0) <= 0) {
              const value = EnsureNotNull(this).x - 1 | 0;
              EnsureNotNull(this).x = value | 0;
              return value;
            } else {
              const x = EnsureNotNull(this).x;
              EnsureNotNull(this).x = x + 1 | 0;
              return x;
            }
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const value2 = value.$local$Run$Make$0();
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value3 = item;
            total = Math.imul(total, 5) + EnsureNotNull(value2)(value3) | 0;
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
          function F(y, arg1) {
            let merged;
            if ((y | 0) <= 0) {
              return arg1.get().x;
            }
            const value2 = F(y - 1 | 0, arg1);
            if ((y | 0) <= 0) {
              const value = arg1.get().x - 1 | 0;
              arg1.get().x = value | 0;
              merged = value;
            } else {
              const x = arg1.get().x;
              arg1.get().x = x + 1 | 0;
              merged = x;
            }
            return value2 + merged | 0;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
          function F(y, arg1) {
            let merged;
            try {
              if ((y | 0) <= 0) {
                const value = arg1.get().x - 1 | 0;
                arg1.get().x = value | 0;
                merged = value;
              } else {
                const x2 = arg1.get().x;
                arg1.get().x = x2 + 1 | 0;
                merged = x2;
              }
              return merged;
            } finally {
              const x = arg1.get().x;
              arg1.get().x = x + 2 | 0;
            }
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
          function F(y, arg1) {
            switch (y | 0) {
              case 0:
                return arg1.get().x;
              case 1: {
                const value2 = arg1.get().x + 1 | 0;
                arg1.get().x = value2 | 0;
                return value2;
              }
              default: {
                const value = arg1.get().x - 1 | 0;
                arg1.get().x = value | 0;
                return value;
              }
            }
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
          $lambda$Run$0(y) {
            switch (y | 0) {
              case 0:
                return EnsureNotNull(this).x;
              case 1: {
                const value2 = EnsureNotNull(this).x + 1 | 0;
                EnsureNotNull(this).x = value2 | 0;
                return value2;
              }
              default: {
                const value = EnsureNotNull(this).x - 1 | 0;
                EnsureNotNull(this).x = value | 0;
                return value;
              }
            }
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value2 = item;
            total = Math.imul(total, 5) + callback(value2) | 0;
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
          $lambda$Run$0(y) {
            switch (y | 0) {
              case 0:
                return EnsureNotNull(this).x;
              case 1: {
                const value2 = EnsureNotNull(this).x + 1 | 0;
                EnsureNotNull(this).x = value2 | 0;
                return value2;
              }
              default: {
                const value = EnsureNotNull(this).x - 1 | 0;
                EnsureNotNull(this).x = value | 0;
                return value;
              }
            }
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value2 = item;
            total = Math.imul(total, 5) + callback(value2) | 0;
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
          $local$Run$Next$0(y) {
            switch (y | 0) {
              case 0:
                return EnsureNotNull(this).x;
              case 1: {
                const value2 = EnsureNotNull(this).x + 1 | 0;
                EnsureNotNull(this).x = value2 | 0;
                return value2;
              }
              default: {
                const value = EnsureNotNull(this).x - 1 | 0;
                EnsureNotNull(this).x = value | 0;
                return value;
              }
            }
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$local$Run$Next$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>g__Next|0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value2 = item;
            total = Math.imul(total, 5) + callback(value2) | 0;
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
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(k) {
            const value = Probe$Closure0_1.$new();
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
          static $new() {
            const $o = new Probe$Closure0_1;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$1(y) {
            let result;
            const k = EnsureNotNull(this).k;
            switch (y | 0) {
              case 0:
                result = EnsureNotNull(EnsureNotNull(this).CS$_3C_3E8__locals1).x;
                break;
              case 1: {
                const value = EnsureNotNull(EnsureNotNull(this).CS$_3C_3E8__locals1).x + 1 | 0;
                EnsureNotNull(EnsureNotNull(this).CS$_3C_3E8__locals1).x = value | 0;
                result = value;
                break;
              }
              default: {
                const value2 = EnsureNotNull(EnsureNotNull(this).CS$_3C_3E8__locals1).x - 1 | 0;
                EnsureNotNull(EnsureNotNull(this).CS$_3C_3E8__locals1).x = value2 | 0;
                result = value2;
                break;
              }
            }
            return k + result | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/System.Func`2<int32,int32><int32>|", "System.Func<System.Int32, System.Func<System.Int32, System.Int32>>", 2, 1);
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          const value2 = callback(x2);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value3 = item;
            total = Math.imul(total, 5) + EnsureNotNull(value2)(value3) | 0;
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

        function $local$Run$F$0_0(y, arg1) {
          let value = new Probe$Closure0_1;
          value.y = y | 0;
          return $local$Run$Inner$0_1(arg1, CreateReference(() => value, $v => {
            value = Clone($v, value);
          }));
        }
        function $local$Run$Inner$0_1(arg0, arg1) {
          switch (arg1.get().y | 0) {
            case 0:
              return arg0.get().x;
            case 1: {
              const value2 = arg0.get().x + 1 | 0;
              arg0.get().x = value2 | 0;
              return value2;
            }
            default: {
              const value = arg0.get().x - 1 | 0;
              arg0.get().x = value | 0;
              return value;
            }
          }
        }
        export function Run(x) {
          x = x | 0;
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + $local$Run$F$0_0(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
          function F(y, arg1) {
            let result;
            const value = Offset(arg1);
            switch (y | 0) {
              case 0:
                result = arg1.get().x;
                break;
              case 1: {
                const value3 = arg1.get().x + 1 | 0;
                arg1.get().x = value3 | 0;
                result = value3;
                break;
              }
              default: {
                const value2 = arg1.get().x - 1 | 0;
                arg1.get().x = value2 | 0;
                result = value2;
                break;
              }
            }
            return value + result | 0;
          }
          function Offset(arg0) {
            const x = arg0.get().x;
            arg0.get().x = x + 1 | 0;
            return x;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$Make$0() {
            return CreateDelegate(this, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          }
          $lambda$Run$1(y) {
            switch (y | 0) {
              case 0:
                return EnsureNotNull(this).x;
              case 1: {
                const value2 = EnsureNotNull(this).x + 1 | 0;
                EnsureNotNull(this).x = value2 | 0;
                return value2;
              }
              default: {
                const value = EnsureNotNull(this).x - 1 | 0;
                EnsureNotNull(this).x = value | 0;
                return value;
              }
            }
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const value2 = value.$local$Run$Make$0();
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value3 = item;
            total = Math.imul(total, 5) + EnsureNotNull(value2)(value3) | 0;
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
          function F(y, arg1) {
            let result;
            if ((y | 0) <= 0) {
              return arg1.get().x;
            }
            const value = F(y - 1 | 0, arg1);
            switch (y | 0) {
              case 0:
                result = arg1.get().x;
                break;
              case 1: {
                const value3 = arg1.get().x + 1 | 0;
                arg1.get().x = value3 | 0;
                result = value3;
                break;
              }
              default: {
                const value2 = arg1.get().x - 1 | 0;
                arg1.get().x = value2 | 0;
                result = value2;
                break;
              }
            }
            return value + result | 0;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
          function F(y, arg1) {
            try {
              switch (y | 0) {
                case 0:
                  return arg1.get().x;
                case 1: {
                  const value2 = arg1.get().x + 1 | 0;
                  arg1.get().x = value2 | 0;
                  return value2;
                }
                default: {
                  const value = arg1.get().x - 1 | 0;
                  arg1.get().x = value | 0;
                  return value;
                }
              }
            } finally {
              const x = arg1.get().x;
              arg1.get().x = x + 2 | 0;
            }
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
          x = x | 0;
          function F(y, arg1) {
            return Math.imul(arg1.get().x + y | 0, arg1.get().x - y | 0);
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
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
          $lambda$Run$0(y) {
            return Math.imul(EnsureNotNull(this).x + y | 0, EnsureNotNull(this).x - y | 0);
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value2 = item;
            total = Math.imul(total, 5) + callback(value2) | 0;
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
          $lambda$Run$0(y) {
            return Math.imul(EnsureNotNull(this).x + y | 0, EnsureNotNull(this).x - y | 0);
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value2 = item;
            total = Math.imul(total, 5) + callback(value2) | 0;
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
          $local$Run$Next$0(y) {
            return Math.imul(EnsureNotNull(this).x + y | 0, EnsureNotNull(this).x - y | 0);
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$local$Run$Next$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>g__Next|0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value2 = item;
            total = Math.imul(total, 5) + callback(value2) | 0;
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
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(k) {
            const value = Probe$Closure0_1.$new();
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
          static $new() {
            const $o = new Probe$Closure0_1;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$1(y) {
            return EnsureNotNull(this).k + Math.imul(EnsureNotNull(EnsureNotNull(this).CS$_3C_3E8__locals1).x + y | 0, EnsureNotNull(EnsureNotNull(this).CS$_3C_3E8__locals1).x - y | 0) | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/System.Func`2<int32,int32><int32>|", "System.Func<System.Int32, System.Func<System.Int32, System.Int32>>", 2, 1);
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          const value2 = callback(x2);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value3 = item;
            total = Math.imul(total, 5) + EnsureNotNull(value2)(value3) | 0;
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

        function $local$Run$F$0_0(y, arg1) {
          let value = new Probe$Closure0_1;
          value.y = y | 0;
          return $local$Run$Inner$0_1(arg1, CreateReference(() => value, $v => {
            value = Clone($v, value);
          }));
        }
        function $local$Run$Inner$0_1(arg0, arg1) {
          return Math.imul(arg0.get().x + arg1.get().y | 0, arg0.get().x - arg1.get().y | 0);
        }
        export function Run(x) {
          x = x | 0;
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + $local$Run$F$0_0(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
          function F(y, arg1) {
            return Offset(arg1) + Math.imul(arg1.get().x + y | 0, arg1.get().x - y | 0) | 0;
          }
          function Offset(arg0) {
            const x = arg0.get().x;
            arg0.get().x = x + 1 | 0;
            return x;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$Make$0() {
            return CreateDelegate(this, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          }
          $lambda$Run$1(y) {
            return Math.imul(EnsureNotNull(this).x + y | 0, EnsureNotNull(this).x - y | 0);
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const value2 = value.$local$Run$Make$0();
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value3 = item;
            total = Math.imul(total, 5) + EnsureNotNull(value2)(value3) | 0;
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
          x = x | 0;
          function F(y, arg1) {
            return (y | 0) <= 0 ? arg1.get().x : F(y - 1 | 0, arg1) + Math.imul(arg1.get().x + y | 0, arg1.get().x - y | 0) | 0;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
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
          function F(y, arg1) {
            try {
              return Math.imul(arg1.get().x + y | 0, arg1.get().x - y | 0);
            } finally {
              const x = arg1.get().x;
              arg1.get().x = x + 2 | 0;
            }
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
        import { NullableDefault } from "./bcl/NullableModule.js";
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
          function F(y, arg1) {
            let result = null;
            let merged;
            if ((arg1.get().x | 0) >= 0) {
              merged = arg1.get().x;
            } else {
              result = null;
              merged = result;
            }
            result = merged;
            return NullableDefault(result, y);
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { NullableDefault } from "./bcl/NullableModule.js";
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
          $lambda$Run$0(y) {
            let result = null;
            let merged;
            if ((EnsureNotNull(this).x | 0) >= 0) {
              merged = EnsureNotNull(this).x;
            } else {
              result = null;
              merged = result;
            }
            result = merged;
            return NullableDefault(result, y);
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value2 = item;
            total = Math.imul(total, 5) + callback(value2) | 0;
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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { NullableDefault } from "./bcl/NullableModule.js";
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
          $lambda$Run$0(y) {
            let result = null;
            let merged;
            if ((EnsureNotNull(this).x | 0) >= 0) {
              merged = EnsureNotNull(this).x;
            } else {
              result = null;
              merged = result;
            }
            result = merged;
            return NullableDefault(result, y);
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value2 = item;
            total = Math.imul(total, 5) + callback(value2) | 0;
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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { NullableDefault } from "./bcl/NullableModule.js";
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
          $local$Run$Next$0(y) {
            let result = null;
            let merged;
            if ((EnsureNotNull(this).x | 0) >= 0) {
              merged = EnsureNotNull(this).x;
            } else {
              result = null;
              merged = result;
            }
            result = merged;
            return NullableDefault(result, y);
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$local$Run$Next$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>g__Next|0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value2 = item;
            total = Math.imul(total, 5) + callback(value2) | 0;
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
        import { NullableDefault } from "./bcl/NullableModule.js";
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
          $lambda$Run$0(k) {
            const value = Probe$Closure0_1.$new();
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
          static $new() {
            const $o = new Probe$Closure0_1;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$1(y) {
            let result = null;
            let merged;
            const k = EnsureNotNull(this).k;
            if ((EnsureNotNull(EnsureNotNull(this).CS$_3C_3E8__locals1).x | 0) >= 0) {
              merged = EnsureNotNull(EnsureNotNull(this).CS$_3C_3E8__locals1).x;
            } else {
              result = null;
              merged = result;
            }
            result = merged;
            return k + NullableDefault(result, y) | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/System.Func`2<int32,int32><int32>|", "System.Func<System.Int32, System.Func<System.Int32, System.Int32>>", 2, 1);
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          const value2 = callback(x2);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value3 = item;
            total = Math.imul(total, 5) + EnsureNotNull(value2)(value3) | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { NullableDefault } from "./bcl/NullableModule.js";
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

        function $local$Run$F$0_0(y, arg1) {
          let value = new Probe$Closure0_1;
          value.y = y | 0;
          return $local$Run$Inner$0_1(arg1, CreateReference(() => value, $v => {
            value = Clone($v, value);
          }));
        }
        function $local$Run$Inner$0_1(arg0, arg1) {
          let result = null;
          let merged;
          if ((arg0.get().x | 0) >= 0) {
            merged = arg0.get().x;
          } else {
            result = null;
            merged = result;
          }
          result = merged;
          return NullableDefault(result, arg1.get().y);
        }
        export function Run(x) {
          x = x | 0;
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + $local$Run$F$0_0(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { NullableDefault } from "./bcl/NullableModule.js";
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
          function F(y, arg1) {
            let result = null;
            let merged;
            const value = Offset(arg1);
            if ((arg1.get().x | 0) >= 0) {
              merged = arg1.get().x;
            } else {
              result = null;
              merged = result;
            }
            result = merged;
            return value + NullableDefault(result, y) | 0;
          }
          function Offset(arg0) {
            const x = arg0.get().x;
            arg0.get().x = x + 1 | 0;
            return x;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
        import { NullableDefault } from "./bcl/NullableModule.js";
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
          $local$Run$Make$0() {
            return CreateDelegate(this, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          }
          $lambda$Run$1(y) {
            let result = null;
            let merged;
            if ((EnsureNotNull(this).x | 0) >= 0) {
              merged = EnsureNotNull(this).x;
            } else {
              result = null;
              merged = result;
            }
            result = merged;
            return NullableDefault(result, y);
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const value2 = value.$local$Run$Make$0();
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value3 = item;
            total = Math.imul(total, 5) + EnsureNotNull(value2)(value3) | 0;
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
        import { NullableDefault } from "./bcl/NullableModule.js";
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
          function F(y, arg1) {
            let result = null;
            let merged;
            if ((y | 0) <= 0) {
              return arg1.get().x;
            }
            const value = F(y - 1 | 0, arg1);
            if ((arg1.get().x | 0) >= 0) {
              merged = arg1.get().x;
            } else {
              result = null;
              merged = result;
            }
            result = merged;
            return value + NullableDefault(result, y) | 0;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { NullableDefault } from "./bcl/NullableModule.js";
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
          function F(y, arg1) {
            let result = null;
            let merged;
            try {
              if ((arg1.get().x | 0) >= 0) {
                merged = arg1.get().x;
              } else {
                result = null;
                merged = result;
              }
              result = merged;
              return NullableDefault(result, y);
            } finally {
              const x = arg1.get().x;
              arg1.get().x = x + 2 | 0;
            }
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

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
          function F(y, arg1) {
            const x = arg1.get().x;
            arg1.get().x = x + 1 | 0;
            return TupleGet(TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, y]), 1) + y | 0;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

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
          $lambda$Run$0(y) {
            const x = EnsureNotNull(this).x;
            EnsureNotNull(this).x = x + 1 | 0;
            return TupleGet(TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, y]), 1) + y | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value2 = item;
            total = Math.imul(total, 5) + callback(value2) | 0;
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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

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
          $lambda$Run$0(y) {
            const x = EnsureNotNull(this).x;
            EnsureNotNull(this).x = x + 1 | 0;
            return TupleGet(TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, y]), 1) + y | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value2 = item;
            total = Math.imul(total, 5) + callback(value2) | 0;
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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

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
          $local$Run$Next$0(y) {
            const x = EnsureNotNull(this).x;
            EnsureNotNull(this).x = x + 1 | 0;
            return TupleGet(TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, y]), 1) + y | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$local$Run$Next$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>g__Next|0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value2 = item;
            total = Math.imul(total, 5) + callback(value2) | 0;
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
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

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
          $lambda$Run$0(k) {
            const value = Probe$Closure0_1.$new();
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
          static $new() {
            const $o = new Probe$Closure0_1;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$1(y) {
            const k = EnsureNotNull(this).k;
            const x = EnsureNotNull(EnsureNotNull(this).CS$_3C_3E8__locals1).x;
            const value2 = EnsureNotNull(this).CS$_3C_3E8__locals1;
            const value = x + 1 | 0;
            EnsureNotNull(value2).x = value | 0;
            return k + (TupleGet(TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, y]), 1) + y | 0) | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/System.Func`2<int32,int32><int32>|", "System.Func<System.Int32, System.Func<System.Int32, System.Int32>>", 2, 1);
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          const value2 = callback(x2);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value3 = item;
            total = Math.imul(total, 5) + EnsureNotNull(value2)(value3) | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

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

        function $local$Run$F$0_0(y, arg1) {
          let value = new Probe$Closure0_1;
          value.y = y | 0;
          return $local$Run$Inner$0_1(arg1, CreateReference(() => value, $v => {
            value = Clone($v, value);
          }));
        }
        function $local$Run$Inner$0_1(arg0, arg1) {
          const x = arg0.get().x;
          arg0.get().x = x + 1 | 0;
          return TupleGet(TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, arg1.get().y]), 1) + arg1.get().y | 0;
        }
        export function Run(x) {
          x = x | 0;
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + $local$Run$F$0_0(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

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
          function F(y, arg1) {
            const value = Offset(arg1);
            const x = arg1.get().x;
            arg1.get().x = x + 1 | 0;
            return value + (TupleGet(TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, y]), 1) + y | 0) | 0;
          }
          function Offset(arg0) {
            const x = arg0.get().x;
            arg0.get().x = x + 1 | 0;
            return x;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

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
          $local$Run$Make$0() {
            return CreateDelegate(this, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          }
          $lambda$Run$1(y) {
            const x = EnsureNotNull(this).x;
            EnsureNotNull(this).x = x + 1 | 0;
            return TupleGet(TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, y]), 1) + y | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const value2 = value.$local$Run$Make$0();
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value3 = item;
            total = Math.imul(total, 5) + EnsureNotNull(value2)(value3) | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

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
          function F(y, arg1) {
            if ((y | 0) <= 0) {
              return arg1.get().x;
            }
            const value = F(y - 1 | 0, arg1);
            const x = arg1.get().x;
            arg1.get().x = x + 1 | 0;
            return value + (TupleGet(TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, y]), 1) + y | 0) | 0;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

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
          function F(y, arg1) {
            try {
              const x2 = arg1.get().x;
              arg1.get().x = x2 + 1 | 0;
              return TupleGet(TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x2, y]), 1) + y | 0;
            } finally {
              const x = arg1.get().x;
              arg1.get().x = x + 2 | 0;
            }
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
          x = x | 0;
          function F(y, arg1) {
            return arg1.get().x << y ^ arg1.get().x;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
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
          $lambda$Run$0(y) {
            return EnsureNotNull(this).x << y ^ EnsureNotNull(this).x;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value2 = item;
            total = Math.imul(total, 5) + callback(value2) | 0;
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
          $lambda$Run$0(y) {
            return EnsureNotNull(this).x << y ^ EnsureNotNull(this).x;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value2 = item;
            total = Math.imul(total, 5) + callback(value2) | 0;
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
          $local$Run$Next$0(y) {
            return EnsureNotNull(this).x << y ^ EnsureNotNull(this).x;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$local$Run$Next$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>g__Next|0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value2 = item;
            total = Math.imul(total, 5) + callback(value2) | 0;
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
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(k) {
            const value = Probe$Closure0_1.$new();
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
          static $new() {
            const $o = new Probe$Closure0_1;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$1(y) {
            return EnsureNotNull(this).k + (EnsureNotNull(EnsureNotNull(this).CS$_3C_3E8__locals1).x << y ^ EnsureNotNull(EnsureNotNull(this).CS$_3C_3E8__locals1).x) | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/System.Func`2<int32,int32><int32>|", "System.Func<System.Int32, System.Func<System.Int32, System.Int32>>", 2, 1);
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          const value2 = callback(x2);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value3 = item;
            total = Math.imul(total, 5) + EnsureNotNull(value2)(value3) | 0;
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

        function $local$Run$F$0_0(y, arg1) {
          let value = new Probe$Closure0_1;
          value.y = y | 0;
          return $local$Run$Inner$0_1(arg1, CreateReference(() => value, $v => {
            value = Clone($v, value);
          }));
        }
        function $local$Run$Inner$0_1(arg0, arg1) {
          return arg0.get().x << arg1.get().y ^ arg0.get().x;
        }
        export function Run(x) {
          x = x | 0;
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + $local$Run$F$0_0(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
          function F(y, arg1) {
            return Offset(arg1) + (arg1.get().x << y ^ arg1.get().x) | 0;
          }
          function Offset(arg0) {
            const x = arg0.get().x;
            arg0.get().x = x + 1 | 0;
            return x;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$Make$0() {
            return CreateDelegate(this, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          }
          $lambda$Run$1(y) {
            return EnsureNotNull(this).x << y ^ EnsureNotNull(this).x;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const value2 = value.$local$Run$Make$0();
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value3 = item;
            total = Math.imul(total, 5) + EnsureNotNull(value2)(value3) | 0;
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
          x = x | 0;
          function F(y, arg1) {
            return (y | 0) <= 0 ? arg1.get().x : F(y - 1 | 0, arg1) + (arg1.get().x << y ^ arg1.get().x) | 0;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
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
          function F(y, arg1) {
            try {
              return arg1.get().x << y ^ arg1.get().x;
            } finally {
              const x = arg1.get().x;
              arg1.get().x = x + 2 | 0;
            }
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
          x = x | 0;
          function F(y, arg1) {
            return (arg1.get().x | 0) < 0 || (arg1.get().x | 0) >= 3 ? arg1.get().x : y;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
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
          $lambda$Run$0(y) {
            return (EnsureNotNull(this).x | 0) < 0 || (EnsureNotNull(this).x | 0) >= 3 ? EnsureNotNull(this).x : y;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value2 = item;
            total = Math.imul(total, 5) + callback(value2) | 0;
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
          $lambda$Run$0(y) {
            return (EnsureNotNull(this).x | 0) < 0 || (EnsureNotNull(this).x | 0) >= 3 ? EnsureNotNull(this).x : y;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value2 = item;
            total = Math.imul(total, 5) + callback(value2) | 0;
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
          $local$Run$Next$0(y) {
            return (EnsureNotNull(this).x | 0) < 0 || (EnsureNotNull(this).x | 0) >= 3 ? EnsureNotNull(this).x : y;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$local$Run$Next$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>g__Next|0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value2 = item;
            total = Math.imul(total, 5) + callback(value2) | 0;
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
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(k) {
            const value = Probe$Closure0_1.$new();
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
          static $new() {
            const $o = new Probe$Closure0_1;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$1(y) {
            const k = EnsureNotNull(this).k;
            return k + (!((EnsureNotNull(EnsureNotNull(this).CS$_3C_3E8__locals1).x | 0) < 0) && (EnsureNotNull(EnsureNotNull(this).CS$_3C_3E8__locals1).x | 0) < 3 ? y : EnsureNotNull(EnsureNotNull(this).CS$_3C_3E8__locals1).x) | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/System.Func`2<int32,int32><int32>|", "System.Func<System.Int32, System.Func<System.Int32, System.Int32>>", 2, 1);
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          const value2 = callback(x2);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value3 = item;
            total = Math.imul(total, 5) + EnsureNotNull(value2)(value3) | 0;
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

        function $local$Run$F$0_0(y, arg1) {
          let value = new Probe$Closure0_1;
          value.y = y | 0;
          return $local$Run$Inner$0_1(arg1, CreateReference(() => value, $v => {
            value = Clone($v, value);
          }));
        }
        function $local$Run$Inner$0_1(arg0, arg1) {
          return (arg0.get().x | 0) < 0 || (arg0.get().x | 0) >= 3 ? arg0.get().x : arg1.get().y;
        }
        export function Run(x) {
          x = x | 0;
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + $local$Run$F$0_0(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
          function F(y, arg1) {
            const value = Offset(arg1);
            return value + (!((arg1.get().x | 0) < 0) && (arg1.get().x | 0) < 3 ? y : arg1.get().x) | 0;
          }
          function Offset(arg0) {
            const x = arg0.get().x;
            arg0.get().x = x + 1 | 0;
            return x;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$Make$0() {
            return CreateDelegate(this, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          }
          $lambda$Run$1(y) {
            return (EnsureNotNull(this).x | 0) < 0 || (EnsureNotNull(this).x | 0) >= 3 ? EnsureNotNull(this).x : y;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const value2 = value.$local$Run$Make$0();
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value3 = item;
            total = Math.imul(total, 5) + EnsureNotNull(value2)(value3) | 0;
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
          x = x | 0;
          function F(y, arg1) {
            if ((y | 0) <= 0) {
              return arg1.get().x;
            }
            const value = F(y - 1 | 0, arg1);
            return value + (!((arg1.get().x | 0) < 0) && (arg1.get().x | 0) < 3 ? y : arg1.get().x) | 0;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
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
          function F(y, arg1) {
            try {
              return !((arg1.get().x | 0) < 0) && (arg1.get().x | 0) < 3 ? y : arg1.get().x;
            } finally {
              const x = arg1.get().x;
              arg1.get().x = x + 2 | 0;
            }
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
          function F(y, arg1) {
            const x = arg1.get().x;
            arg1.get().x = x + 1 | 0;
            const value2 = Math.imul(x, 10);
            const value = arg1.get().x + y | 0;
            arg1.get().x = value | 0;
            return value2 + value | 0;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
          $lambda$Run$0(y) {
            const x = EnsureNotNull(this).x;
            EnsureNotNull(this).x = x + 1 | 0;
            const value2 = Math.imul(x, 10);
            const value = EnsureNotNull(this).x + y | 0;
            EnsureNotNull(this).x = value | 0;
            return value2 + value | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value2 = item;
            total = Math.imul(total, 5) + callback(value2) | 0;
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
          $lambda$Run$0(y) {
            const x = EnsureNotNull(this).x;
            EnsureNotNull(this).x = x + 1 | 0;
            const value2 = Math.imul(x, 10);
            const value = EnsureNotNull(this).x + y | 0;
            EnsureNotNull(this).x = value | 0;
            return value2 + value | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value2 = item;
            total = Math.imul(total, 5) + callback(value2) | 0;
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
          $local$Run$Next$0(y) {
            const x = EnsureNotNull(this).x;
            EnsureNotNull(this).x = x + 1 | 0;
            const value2 = Math.imul(x, 10);
            const value = EnsureNotNull(this).x + y | 0;
            EnsureNotNull(this).x = value | 0;
            return value2 + value | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$local$Run$Next$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>g__Next|0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value2 = item;
            total = Math.imul(total, 5) + callback(value2) | 0;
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
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(k) {
            const value = Probe$Closure0_1.$new();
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
          static $new() {
            const $o = new Probe$Closure0_1;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$1(y) {
            const k = EnsureNotNull(this).k;
            const x = EnsureNotNull(EnsureNotNull(this).CS$_3C_3E8__locals1).x;
            const value5 = EnsureNotNull(this).CS$_3C_3E8__locals1;
            const value4 = x + 1 | 0;
            EnsureNotNull(value5).x = value4 | 0;
            const value3 = Math.imul(x, 10);
            const value2 = EnsureNotNull(this).CS$_3C_3E8__locals1;
            const value = EnsureNotNull(EnsureNotNull(this).CS$_3C_3E8__locals1).x + y | 0;
            EnsureNotNull(value2).x = value | 0;
            return k + (value3 + value | 0) | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/System.Func`2<int32,int32><int32>|", "System.Func<System.Int32, System.Func<System.Int32, System.Int32>>", 2, 1);
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          const value2 = callback(x2);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value3 = item;
            total = Math.imul(total, 5) + EnsureNotNull(value2)(value3) | 0;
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

        function $local$Run$F$0_0(y, arg1) {
          let value = new Probe$Closure0_1;
          value.y = y | 0;
          return $local$Run$Inner$0_1(arg1, CreateReference(() => value, $v => {
            value = Clone($v, value);
          }));
        }
        function $local$Run$Inner$0_1(arg0, arg1) {
          const x = arg0.get().x;
          arg0.get().x = x + 1 | 0;
          const value2 = Math.imul(x, 10);
          const value = arg0.get().x + arg1.get().y | 0;
          arg0.get().x = value | 0;
          return value2 + value | 0;
        }
        export function Run(x) {
          x = x | 0;
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + $local$Run$F$0_0(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
          function F(y, arg1) {
            const value3 = Offset(arg1);
            const x = arg1.get().x;
            arg1.get().x = x + 1 | 0;
            const value2 = Math.imul(x, 10);
            const value = arg1.get().x + y | 0;
            arg1.get().x = value | 0;
            return value3 + (value2 + value | 0) | 0;
          }
          function Offset(arg0) {
            const x = arg0.get().x;
            arg0.get().x = x + 1 | 0;
            return x;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$Make$0() {
            return CreateDelegate(this, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          }
          $lambda$Run$1(y) {
            const x = EnsureNotNull(this).x;
            EnsureNotNull(this).x = x + 1 | 0;
            const value2 = Math.imul(x, 10);
            const value = EnsureNotNull(this).x + y | 0;
            EnsureNotNull(this).x = value | 0;
            return value2 + value | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const value2 = value.$local$Run$Make$0();
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value3 = item;
            total = Math.imul(total, 5) + EnsureNotNull(value2)(value3) | 0;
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
          function F(y, arg1) {
            if ((y | 0) <= 0) {
              return arg1.get().x;
            }
            const value = F(y - 1 | 0, arg1);
            const x = arg1.get().x;
            arg1.get().x = x + 1 | 0;
            const value2 = Math.imul(x, 10);
            const value3 = arg1.get().x + y | 0;
            arg1.get().x = value3 | 0;
            return value + (value2 + value3 | 0) | 0;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
          function F(y, arg1) {
            try {
              const x2 = arg1.get().x;
              arg1.get().x = x2 + 1 | 0;
              const value2 = Math.imul(x2, 10);
              const value = arg1.get().x + y | 0;
              arg1.get().x = value | 0;
              return value2 + value | 0;
            } finally {
              const x = arg1.get().x;
              arg1.get().x = x + 2 | 0;
            }
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
          x = x | 0;
          function F(y, arg1) {
            return y ? DivideInt32(arg1.get().x, y) : arg1.get().x;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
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
          $lambda$Run$0(y) {
            return y ? DivideInt32(EnsureNotNull(this).x, y) : EnsureNotNull(this).x;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value2 = item;
            total = Math.imul(total, 5) + callback(value2) | 0;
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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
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
          $lambda$Run$0(y) {
            return y ? DivideInt32(EnsureNotNull(this).x, y) : EnsureNotNull(this).x;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value2 = item;
            total = Math.imul(total, 5) + callback(value2) | 0;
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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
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
          $local$Run$Next$0(y) {
            return y ? DivideInt32(EnsureNotNull(this).x, y) : EnsureNotNull(this).x;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$local$Run$Next$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>g__Next|0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value2 = item;
            total = Math.imul(total, 5) + callback(value2) | 0;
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
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(k) {
            const value = Probe$Closure0_1.$new();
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
          static $new() {
            const $o = new Probe$Closure0_1;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$1(y) {
            const k = EnsureNotNull(this).k;
            return k + (y ? DivideInt32(EnsureNotNull(EnsureNotNull(this).CS$_3C_3E8__locals1).x, y) : EnsureNotNull(EnsureNotNull(this).CS$_3C_3E8__locals1).x) | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/System.Func`2<int32,int32><int32>|", "System.Func<System.Int32, System.Func<System.Int32, System.Int32>>", 2, 1);
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          const value2 = callback(x2);
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value3 = item;
            total = Math.imul(total, 5) + EnsureNotNull(value2)(value3) | 0;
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

        function $local$Run$F$0_0(y, arg1) {
          let value = new Probe$Closure0_1;
          value.y = y | 0;
          return $local$Run$Inner$0_1(arg1, CreateReference(() => value, $v => {
            value = Clone($v, value);
          }));
        }
        function $local$Run$Inner$0_1(arg0, arg1) {
          return arg1.get().y ? DivideInt32(arg0.get().x, arg1.get().y) : arg0.get().x;
        }
        export function Run(x) {
          x = x | 0;
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + $local$Run$F$0_0(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
          x = x | 0;
          function F(y, arg1) {
            const value = Offset(arg1);
            return value + (y ? DivideInt32(arg1.get().x, y) : arg1.get().x) | 0;
          }
          function Offset(arg0) {
            const x = arg0.get().x;
            arg0.get().x = x + 1 | 0;
            return x;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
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
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$Make$0() {
            return CreateDelegate(this, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          }
          $lambda$Run$1(y) {
            return y ? DivideInt32(EnsureNotNull(this).x, y) : EnsureNotNull(this).x;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const value2 = value.$local$Run$Make$0();
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (const item of array) {
            const value3 = item;
            total = Math.imul(total, 5) + EnsureNotNull(value2)(value3) | 0;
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
          x = x | 0;
          function F(y, arg1) {
            if ((y | 0) <= 0) {
              return arg1.get().x;
            }
            const value = F(y - 1 | 0, arg1);
            return value + (y ? DivideInt32(arg1.get().x, y) : arg1.get().x) | 0;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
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
          x = x | 0;
          function F(y, arg1) {
            try {
              return y ? DivideInt32(arg1.get().x, y) : arg1.get().x;
            } finally {
              const x = arg1.get().x;
              arg1.get().x = x + 2 | 0;
            }
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[1] = 1;
          array[2] = 2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 5) + F(array[i], CreateReference(() => value, $v => {
              value = Clone($v, value);
            })) | 0;
          }
          return total + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
