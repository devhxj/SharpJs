using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax.SourceCases;

public sealed class InstanceOperatorTests : SyntaxTest
{
    [Fact]
    public Task ClassAdd() => Check(
        """
        class Box
        {
            public int N;
            public void operator +=(int v)
            {
                N += v;
            }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x
            };
            var before = b;
            b += 2;
            return before.N * 11 + b.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.Object"], Box.prototype, null);
          }
          N = 0;
          op_AdditionAssignment(v) {
            const n = this.N;
            this.N = n + v | 0;
          }
          static $new() {
            const $o = new Box;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const box = Box.$new();
          box.N = x | 0;
          box.op_AdditionAssignment(2);
          return Math.imul(box.N, 11) + box.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassSubtract() => Check(
        """
        class Box
        {
            public int N;
            public void operator -=(int v)
            {
                N -= v;
            }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x
            };
            var before = b;
            b -= 2;
            return before.N * 11 + b.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.Object"], Box.prototype, null);
          }
          N = 0;
          op_SubtractionAssignment(v) {
            const n = this.N;
            this.N = n - v | 0;
          }
          static $new() {
            const $o = new Box;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const box = Box.$new();
          box.N = x | 0;
          box.op_SubtractionAssignment(2);
          return Math.imul(box.N, 11) + box.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassMultiply() => Check(
        """
        class Box
        {
            public int N;
            public void operator *=(int v)
            {
                N *= v;
            }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x
            };
            var before = b;
            b *= 2;
            return before.N * 11 + b.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.Object"], Box.prototype, null);
          }
          N = 0;
          op_MultiplicationAssignment(v) {
            const n = this.N;
            this.N = Math.imul(n, v) | 0;
          }
          static $new() {
            const $o = new Box;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const box = Box.$new();
          box.N = x | 0;
          box.op_MultiplicationAssignment(2);
          return Math.imul(box.N, 11) + box.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassDivide() => Check(
        """
        class Box
        {
            public int N;
            public void operator /=(int v)
            {
                N /= v;
            }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x
            };
            var before = b;
            b /= 2;
            return before.N * 11 + b.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.Object"], Box.prototype, null);
          }
          N = 0;
          op_DivisionAssignment(v) {
            const n = this.N;
            this.N = DivideInt32(n, v) | 0;
          }
          static $new() {
            const $o = new Box;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const box = Box.$new();
          box.N = x | 0;
          box.op_DivisionAssignment(2);
          return Math.imul(box.N, 11) + box.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassRemainder() => Check(
        """
        class Box
        {
            public int N;
            public void operator %=(int v)
            {
                N %= v;
            }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x
            };
            var before = b;
            b %= 2;
            return before.N * 11 + b.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.Object"], Box.prototype, null);
          }
          N = 0;
          op_ModulusAssignment(v) {
            const n = this.N;
            this.N = RemainderInt32(n, v) | 0;
          }
          static $new() {
            const $o = new Box;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const box = Box.$new();
          box.N = x | 0;
          box.op_ModulusAssignment(2);
          return Math.imul(box.N, 11) + box.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassShift() => Check(
        """
        class Box
        {
            public int N;
            public void operator <<=(int v)
            {
                N <<= v;
            }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x
            };
            var before = b;
            b <<= 2;
            return before.N * 11 + b.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.Object"], Box.prototype, null);
          }
          N = 0;
          op_LeftShiftAssignment(v) {
            const n = this.N;
            this.N = n << v;
          }
          static $new() {
            const $o = new Box;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const box = Box.$new();
          box.N = x | 0;
          box.op_LeftShiftAssignment(2);
          return Math.imul(box.N, 11) + box.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassXor() => Check(
        """
        class Box
        {
            public int N;
            public void operator ^=(int v)
            {
                N ^= v;
            }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x
            };
            var before = b;
            b ^= 2;
            return before.N * 11 + b.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.Object"], Box.prototype, null);
          }
          N = 0;
          op_ExclusiveOrAssignment(v) {
            const n = this.N;
            this.N = n ^ v;
          }
          static $new() {
            const $o = new Box;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const box = Box.$new();
          box.N = x | 0;
          box.op_ExclusiveOrAssignment(2);
          return Math.imul(box.N, 11) + box.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructAdd() => Check(
        """
        struct Box
        {
            public int N;
            public void operator +=(int v)
            {
                N += v;
            }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x
            };
            var before = b;
            b += 2;
            return before.N * 11 + b.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.N = $source.N;
            return $c;
          }
          op_AdditionAssignment(v) {
            this.N = this.N + v | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          let box2 = new Box;
          box2.N = x | 0;
          let box = Clone(box2);
          const value = Clone(box);
          box.op_AdditionAssignment(2);
          return Math.imul(value.N, 11) + box.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructSubtract() => Check(
        """
        struct Box
        {
            public int N;
            public void operator -=(int v)
            {
                N -= v;
            }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x
            };
            var before = b;
            b -= 2;
            return before.N * 11 + b.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.N = $source.N;
            return $c;
          }
          op_SubtractionAssignment(v) {
            this.N = this.N - v | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          let box2 = new Box;
          box2.N = x | 0;
          let box = Clone(box2);
          const value = Clone(box);
          box.op_SubtractionAssignment(2);
          return Math.imul(value.N, 11) + box.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructMultiply() => Check(
        """
        struct Box
        {
            public int N;
            public void operator *=(int v)
            {
                N *= v;
            }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x
            };
            var before = b;
            b *= 2;
            return before.N * 11 + b.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.N = $source.N;
            return $c;
          }
          op_MultiplicationAssignment(v) {
            this.N = Math.imul(this.N, v) | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          let box2 = new Box;
          box2.N = x | 0;
          let box = Clone(box2);
          const value = Clone(box);
          box.op_MultiplicationAssignment(2);
          return Math.imul(value.N, 11) + box.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructDivide() => Check(
        """
        struct Box
        {
            public int N;
            public void operator /=(int v)
            {
                N /= v;
            }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x
            };
            var before = b;
            b /= 2;
            return before.N * 11 + b.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.N = $source.N;
            return $c;
          }
          op_DivisionAssignment(v) {
            this.N = DivideInt32(this.N, v) | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          let box2 = new Box;
          box2.N = x | 0;
          let box = Clone(box2);
          const value = Clone(box);
          box.op_DivisionAssignment(2);
          return Math.imul(value.N, 11) + box.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructRemainder() => Check(
        """
        struct Box
        {
            public int N;
            public void operator %=(int v)
            {
                N %= v;
            }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x
            };
            var before = b;
            b %= 2;
            return before.N * 11 + b.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.N = $source.N;
            return $c;
          }
          op_ModulusAssignment(v) {
            this.N = RemainderInt32(this.N, v) | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          let box2 = new Box;
          box2.N = x | 0;
          let box = Clone(box2);
          const value = Clone(box);
          box.op_ModulusAssignment(2);
          return Math.imul(value.N, 11) + box.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructShift() => Check(
        """
        struct Box
        {
            public int N;
            public void operator <<=(int v)
            {
                N <<= v;
            }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x
            };
            var before = b;
            b <<= 2;
            return before.N * 11 + b.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.N = $source.N;
            return $c;
          }
          op_LeftShiftAssignment(v) {
            this.N = this.N << v;
          }
        }

        export function Run(x) {
          x = x | 0;
          let box2 = new Box;
          box2.N = x | 0;
          let box = Clone(box2);
          const value = Clone(box);
          box.op_LeftShiftAssignment(2);
          return Math.imul(value.N, 11) + box.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructXor() => Check(
        """
        struct Box
        {
            public int N;
            public void operator ^=(int v)
            {
                N ^= v;
            }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x
            };
            var before = b;
            b ^= 2;
            return before.N * 11 + b.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.N = $source.N;
            return $c;
          }
          op_ExclusiveOrAssignment(v) {
            this.N = this.N ^ v;
          }
        }

        export function Run(x) {
          x = x | 0;
          let box2 = new Box;
          box2.N = x | 0;
          let box = Clone(box2);
          const value = Clone(box);
          box.op_ExclusiveOrAssignment(2);
          return Math.imul(value.N, 11) + box.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordAdd() => Check(
        """
        record Box
        {
            public int N;
            public void operator +=(int v)
            {
                N += v;
            }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x
            };
            var before = b;
            b += 2;
            return before.N * 11 + b.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.IEquatable<Probe/Box>", "System.Object"], Box.prototype, null);
          }
          N = 0;
          op_AdditionAssignment(v) {
            const n = this.N;
            this.N = n + v | 0;
          }
          static $new$d852f4746238e4fd() {
            const $o = new Box;
            $o.$ctor$d852f4746238e4fd();
            return $o;
          }
          $ctor$d852f4746238e4fd() { }
        }

        export function Run(x) {
          x = x | 0;
          const box = Box.$new$d852f4746238e4fd();
          box.N = x | 0;
          box.op_AdditionAssignment(2);
          return Math.imul(box.N, 11) + box.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordSubtract() => Check(
        """
        record Box
        {
            public int N;
            public void operator -=(int v)
            {
                N -= v;
            }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x
            };
            var before = b;
            b -= 2;
            return before.N * 11 + b.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.IEquatable<Probe/Box>", "System.Object"], Box.prototype, null);
          }
          N = 0;
          op_SubtractionAssignment(v) {
            const n = this.N;
            this.N = n - v | 0;
          }
          static $new$d852f4746238e4fd() {
            const $o = new Box;
            $o.$ctor$d852f4746238e4fd();
            return $o;
          }
          $ctor$d852f4746238e4fd() { }
        }

        export function Run(x) {
          x = x | 0;
          const box = Box.$new$d852f4746238e4fd();
          box.N = x | 0;
          box.op_SubtractionAssignment(2);
          return Math.imul(box.N, 11) + box.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordMultiply() => Check(
        """
        record Box
        {
            public int N;
            public void operator *=(int v)
            {
                N *= v;
            }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x
            };
            var before = b;
            b *= 2;
            return before.N * 11 + b.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.IEquatable<Probe/Box>", "System.Object"], Box.prototype, null);
          }
          N = 0;
          op_MultiplicationAssignment(v) {
            const n = this.N;
            this.N = Math.imul(n, v) | 0;
          }
          static $new$d852f4746238e4fd() {
            const $o = new Box;
            $o.$ctor$d852f4746238e4fd();
            return $o;
          }
          $ctor$d852f4746238e4fd() { }
        }

        export function Run(x) {
          x = x | 0;
          const box = Box.$new$d852f4746238e4fd();
          box.N = x | 0;
          box.op_MultiplicationAssignment(2);
          return Math.imul(box.N, 11) + box.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordDivide() => Check(
        """
        record Box
        {
            public int N;
            public void operator /=(int v)
            {
                N /= v;
            }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x
            };
            var before = b;
            b /= 2;
            return before.N * 11 + b.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.IEquatable<Probe/Box>", "System.Object"], Box.prototype, null);
          }
          N = 0;
          op_DivisionAssignment(v) {
            const n = this.N;
            this.N = DivideInt32(n, v) | 0;
          }
          static $new$d852f4746238e4fd() {
            const $o = new Box;
            $o.$ctor$d852f4746238e4fd();
            return $o;
          }
          $ctor$d852f4746238e4fd() { }
        }

        export function Run(x) {
          x = x | 0;
          const box = Box.$new$d852f4746238e4fd();
          box.N = x | 0;
          box.op_DivisionAssignment(2);
          return Math.imul(box.N, 11) + box.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordRemainder() => Check(
        """
        record Box
        {
            public int N;
            public void operator %=(int v)
            {
                N %= v;
            }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x
            };
            var before = b;
            b %= 2;
            return before.N * 11 + b.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.IEquatable<Probe/Box>", "System.Object"], Box.prototype, null);
          }
          N = 0;
          op_ModulusAssignment(v) {
            const n = this.N;
            this.N = RemainderInt32(n, v) | 0;
          }
          static $new$d852f4746238e4fd() {
            const $o = new Box;
            $o.$ctor$d852f4746238e4fd();
            return $o;
          }
          $ctor$d852f4746238e4fd() { }
        }

        export function Run(x) {
          x = x | 0;
          const box = Box.$new$d852f4746238e4fd();
          box.N = x | 0;
          box.op_ModulusAssignment(2);
          return Math.imul(box.N, 11) + box.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordShift() => Check(
        """
        record Box
        {
            public int N;
            public void operator <<=(int v)
            {
                N <<= v;
            }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x
            };
            var before = b;
            b <<= 2;
            return before.N * 11 + b.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.IEquatable<Probe/Box>", "System.Object"], Box.prototype, null);
          }
          N = 0;
          op_LeftShiftAssignment(v) {
            const n = this.N;
            this.N = n << v;
          }
          static $new$d852f4746238e4fd() {
            const $o = new Box;
            $o.$ctor$d852f4746238e4fd();
            return $o;
          }
          $ctor$d852f4746238e4fd() { }
        }

        export function Run(x) {
          x = x | 0;
          const box = Box.$new$d852f4746238e4fd();
          box.N = x | 0;
          box.op_LeftShiftAssignment(2);
          return Math.imul(box.N, 11) + box.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordXor() => Check(
        """
        record Box
        {
            public int N;
            public void operator ^=(int v)
            {
                N ^= v;
            }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x
            };
            var before = b;
            b ^= 2;
            return before.N * 11 + b.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.IEquatable<Probe/Box>", "System.Object"], Box.prototype, null);
          }
          N = 0;
          op_ExclusiveOrAssignment(v) {
            const n = this.N;
            this.N = n ^ v;
          }
          static $new$d852f4746238e4fd() {
            const $o = new Box;
            $o.$ctor$d852f4746238e4fd();
            return $o;
          }
          $ctor$d852f4746238e4fd() { }
        }

        export function Run(x) {
          x = x | 0;
          const box = Box.$new$d852f4746238e4fd();
          box.N = x | 0;
          box.op_ExclusiveOrAssignment(2);
          return Math.imul(box.N, 11) + box.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructAdd() => Check(
        """
        record struct Box
        {
            public int N;
            public void operator +=(int v)
            {
                N += v;
            }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x
            };
            var before = b;
            b += 2;
            return before.N * 11 + b.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.IEquatable<Probe/Box>", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.N = $source.N;
            return $c;
          }
          op_AdditionAssignment(v) {
            this.N = this.N + v | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          let box2 = new Box;
          box2.N = x | 0;
          let box = Clone(box2);
          const value = Clone(box);
          box.op_AdditionAssignment(2);
          return Math.imul(value.N, 11) + box.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructSubtract() => Check(
        """
        record struct Box
        {
            public int N;
            public void operator -=(int v)
            {
                N -= v;
            }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x
            };
            var before = b;
            b -= 2;
            return before.N * 11 + b.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.IEquatable<Probe/Box>", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.N = $source.N;
            return $c;
          }
          op_SubtractionAssignment(v) {
            this.N = this.N - v | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          let box2 = new Box;
          box2.N = x | 0;
          let box = Clone(box2);
          const value = Clone(box);
          box.op_SubtractionAssignment(2);
          return Math.imul(value.N, 11) + box.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructMultiply() => Check(
        """
        record struct Box
        {
            public int N;
            public void operator *=(int v)
            {
                N *= v;
            }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x
            };
            var before = b;
            b *= 2;
            return before.N * 11 + b.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.IEquatable<Probe/Box>", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.N = $source.N;
            return $c;
          }
          op_MultiplicationAssignment(v) {
            this.N = Math.imul(this.N, v) | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          let box2 = new Box;
          box2.N = x | 0;
          let box = Clone(box2);
          const value = Clone(box);
          box.op_MultiplicationAssignment(2);
          return Math.imul(value.N, 11) + box.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructDivide() => Check(
        """
        record struct Box
        {
            public int N;
            public void operator /=(int v)
            {
                N /= v;
            }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x
            };
            var before = b;
            b /= 2;
            return before.N * 11 + b.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.IEquatable<Probe/Box>", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.N = $source.N;
            return $c;
          }
          op_DivisionAssignment(v) {
            this.N = DivideInt32(this.N, v) | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          let box2 = new Box;
          box2.N = x | 0;
          let box = Clone(box2);
          const value = Clone(box);
          box.op_DivisionAssignment(2);
          return Math.imul(value.N, 11) + box.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructRemainder() => Check(
        """
        record struct Box
        {
            public int N;
            public void operator %=(int v)
            {
                N %= v;
            }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x
            };
            var before = b;
            b %= 2;
            return before.N * 11 + b.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.IEquatable<Probe/Box>", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.N = $source.N;
            return $c;
          }
          op_ModulusAssignment(v) {
            this.N = RemainderInt32(this.N, v) | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          let box2 = new Box;
          box2.N = x | 0;
          let box = Clone(box2);
          const value = Clone(box);
          box.op_ModulusAssignment(2);
          return Math.imul(value.N, 11) + box.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructShift() => Check(
        """
        record struct Box
        {
            public int N;
            public void operator <<=(int v)
            {
                N <<= v;
            }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x
            };
            var before = b;
            b <<= 2;
            return before.N * 11 + b.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.IEquatable<Probe/Box>", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.N = $source.N;
            return $c;
          }
          op_LeftShiftAssignment(v) {
            this.N = this.N << v;
          }
        }

        export function Run(x) {
          x = x | 0;
          let box2 = new Box;
          box2.N = x | 0;
          let box = Clone(box2);
          const value = Clone(box);
          box.op_LeftShiftAssignment(2);
          return Math.imul(value.N, 11) + box.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructXor() => Check(
        """
        record struct Box
        {
            public int N;
            public void operator ^=(int v)
            {
                N ^= v;
            }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x
            };
            var before = b;
            b ^= 2;
            return before.N * 11 + b.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.IEquatable<Probe/Box>", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.N = $source.N;
            return $c;
          }
          op_ExclusiveOrAssignment(v) {
            this.N = this.N ^ v;
          }
        }

        export function Run(x) {
          x = x | 0;
          let box2 = new Box;
          box2.N = x | 0;
          let box = Clone(box2);
          const value = Clone(box);
          box.op_ExclusiveOrAssignment(2);
          return Math.imul(value.N, 11) + box.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
