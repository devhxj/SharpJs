using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax.SourceCases;

public sealed class FieldKeywordTests : SyntaxTest
{
    [Fact]
    public Task ClassTransform() => Check(
        """
        partial class Box
        {
            public int N { get; set => field = value * 2; }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x
            };
            b.N++;
            return b.N;
        }
        """,
        """
        class Box {
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value * 2 | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const box = new Box;
          box.set_N(x);
          const n = box.get_N();
          box.set_N(n + 1 | 0);
          return box.get_N();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassRead() => Check(
        """
        partial class Box
        {
            public int N { get => field + 1; set; }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x
            };
            return b.N;
        }
        """,
        """
        class Box {
          $backing$N = 0;
          get_N() {
            return this.$backing$N + 1 | 0;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const box = new Box;
          box.set_N(x);
          return box.get_N();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassGuard() => Check(
        """
        partial class Box
        {
            public int N { get; set => field = value < 0 ? throw new ArgumentException() : value; }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = 7
            };
            try
            {
                b.N = x;
            }
            catch (ArgumentException)
            {
                return b.N;
            }

            return b.N + 10;
        }
        """,
        """
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        class Box {
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            if ((value | 0) < 0) {
              throw CreateException(["System.ArgumentException", "System.SystemException", "System.Exception", "System.Object"], "Value does not fall within the expected range.", null, null);
            }
            this.$backing$N = value | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const box = new Box;
          box.set_N(7);
          try {
            box.set_N(x);
          } catch ($caught) {
            if (IsInstance($caught, "System.ArgumentException") !== null) {
              return box.get_N();
            } else
              throw $caught;
          }
          return box.get_N() + 10 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassInit() => Check(
        """
        partial class Box
        {
            public required int N { get; init => field = value + 2; }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x
            };
            return b.N;
        }
        """,
        """
        class Box {
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value + 2 | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const box = new Box;
          box.set_N(x);
          return box.get_N();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassLazy() => Check(
        """
        partial class Box
        {
            public int? N { get => field ??= 3; set; }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x < 0 ? null : x
            };
            return b.N.Value;
        }
        """,
        """
        import { NullableValue } from "./bcl/NullableModule.js";

        class Box {
          $backing$N = null;
          get_N() {
            let merged;
            const value = this.$backing$N ?? 0;
            if ((this.$backing$N ?? null) === null) {
              this.$backing$N = 3;
              merged = 3;
            } else {
              merged = value;
            }
            return merged;
          }
          set_N(value) {
            this.$backing$N = value;
          }
        }

        export function Run(x) {
          x |= 0;
          const box = new Box;
          box.set_N(x >= 0 ? x : null);
          return NullableValue(box.get_N());
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassPartial() => Check(
        """
        partial class Box
        {
            public partial int N { get; set; }
            public partial int N { get => field; set => field = value + 1; }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x
            };
            return b.N;
        }
        """,
        """
        class Box {
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value + 1 | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const box = new Box;
          box.set_N(x);
          return box.get_N();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructTransform() => Check(
        """
        partial struct Box
        {
            public int N { get; set => field = value * 2; }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x
            };
            b.N++;
            return b.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value * 2 | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          let box2 = new Box;
          box2.set_N(x);
          let box = Clone(box2);
          box.set_N(box.get_N() + 1 | 0);
          return box.get_N();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructRead() => Check(
        """
        partial struct Box
        {
            public int N { get => field + 1; set; }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x
            };
            return b.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N + 1 | 0;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          let box2 = new Box;
          box2.set_N(x);
          let box = Clone(box2);
          return box.get_N();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructGuard() => Check(
        """
        partial struct Box
        {
            public int N { get; set => field = value < 0 ? throw new ArgumentException() : value; }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = 7
            };
            try
            {
                b.N = x;
            }
            catch (ArgumentException)
            {
                return b.N;
            }

            return b.N + 10;
        }
        """,
        """
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, IsInstance } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            const reference = CreateReference(() => this, $v => {
              Clone($v, this);
            });
            if ((value | 0) < 0) {
              throw CreateException(["System.ArgumentException", "System.SystemException", "System.Exception", "System.Object"], "Value does not fall within the expected range.", null, null);
            }
            reference.get().$backing$N = value | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          let box2 = new Box;
          box2.set_N(7);
          let box = Clone(box2);
          try {
            box.set_N(x);
          } catch ($caught) {
            if (IsInstance($caught, "System.ArgumentException") !== null) {
              return box.get_N();
            } else
              throw $caught;
          }
          return box.get_N() + 10 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructInit() => Check(
        """
        partial struct Box
        {
            public required int N { get; init => field = value + 2; }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x
            };
            return b.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value + 2 | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          let box2 = new Box;
          box2.set_N(x);
          let box = Clone(box2);
          return box.get_N();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructLazy() => Check(
        """
        partial struct Box
        {
            public int? N { get => field ??= 3; set; }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x < 0 ? null : x
            };
            return b.N.Value;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { NullableValue } from "./bcl/NullableModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          $backing$N = null;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            let merged;
            const value = this.$backing$N ?? 0;
            if ((this.$backing$N ?? null) === null) {
              this.$backing$N = 3;
              merged = 3;
            } else {
              merged = value;
            }
            return merged;
          }
          set_N(value) {
            this.$backing$N = value;
          }
        }

        export function Run(x) {
          x |= 0;
          let box2 = new Box;
          const reference = CreateReference(() => box2, $v => {
            box2 = Clone($v, box2);
          });
          const result = x >= 0 ? x : null;
          reference.get().set_N(result);
          let box = Clone(box2);
          return NullableValue(box.get_N());
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructPartial() => Check(
        """
        partial struct Box
        {
            public partial int N { get; set; }
            public partial int N { get => field; set => field = value + 1; }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x
            };
            return b.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value + 1 | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          let box2 = new Box;
          box2.set_N(x);
          let box = Clone(box2);
          return box.get_N();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordTransform() => Check(
        """
        partial record Box
        {
            public int N { get; set => field = value * 2; }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x
            };
            b.N++;
            return b.N;
        }
        """,
        """
        class Box {
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value * 2 | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const box = new Box;
          box.set_N(x);
          const n = box.get_N();
          box.set_N(n + 1 | 0);
          return box.get_N();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordRead() => Check(
        """
        partial record Box
        {
            public int N { get => field + 1; set; }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x
            };
            return b.N;
        }
        """,
        """
        class Box {
          $backing$N = 0;
          get_N() {
            return this.$backing$N + 1 | 0;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const box = new Box;
          box.set_N(x);
          return box.get_N();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordGuard() => Check(
        """
        partial record Box
        {
            public int N { get; set => field = value < 0 ? throw new ArgumentException() : value; }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = 7
            };
            try
            {
                b.N = x;
            }
            catch (ArgumentException)
            {
                return b.N;
            }

            return b.N + 10;
        }
        """,
        """
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        class Box {
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            if ((value | 0) < 0) {
              throw CreateException(["System.ArgumentException", "System.SystemException", "System.Exception", "System.Object"], "Value does not fall within the expected range.", null, null);
            }
            this.$backing$N = value | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const box = new Box;
          box.set_N(7);
          try {
            box.set_N(x);
          } catch ($caught) {
            if (IsInstance($caught, "System.ArgumentException") !== null) {
              return box.get_N();
            } else
              throw $caught;
          }
          return box.get_N() + 10 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordInit() => Check(
        """
        partial record Box
        {
            public required int N { get; init => field = value + 2; }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x
            };
            return b.N;
        }
        """,
        """
        class Box {
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value + 2 | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const box = new Box;
          box.set_N(x);
          return box.get_N();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordLazy() => Check(
        """
        partial record Box
        {
            public int? N { get => field ??= 3; set; }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x < 0 ? null : x
            };
            return b.N.Value;
        }
        """,
        """
        import { NullableValue } from "./bcl/NullableModule.js";

        class Box {
          $backing$N = null;
          get_N() {
            let merged;
            const value = this.$backing$N ?? 0;
            if ((this.$backing$N ?? null) === null) {
              this.$backing$N = 3;
              merged = 3;
            } else {
              merged = value;
            }
            return merged;
          }
          set_N(value) {
            this.$backing$N = value;
          }
        }

        export function Run(x) {
          x |= 0;
          const box = new Box;
          box.set_N(x >= 0 ? x : null);
          return NullableValue(box.get_N());
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordPartial() => Check(
        """
        partial record Box
        {
            public partial int N { get; set; }
            public partial int N { get => field; set => field = value + 1; }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x
            };
            return b.N;
        }
        """,
        """
        class Box {
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value + 1 | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const box = new Box;
          box.set_N(x);
          return box.get_N();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructTransform() => Check(
        """
        partial record struct Box
        {
            public int N { get; set => field = value * 2; }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x
            };
            b.N++;
            return b.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.IEquatable<Probe/Box>", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value * 2 | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          let box2 = new Box;
          box2.set_N(x);
          let box = Clone(box2);
          box.set_N(box.get_N() + 1 | 0);
          return box.get_N();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructRead() => Check(
        """
        partial record struct Box
        {
            public int N { get => field + 1; set; }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x
            };
            return b.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.IEquatable<Probe/Box>", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N + 1 | 0;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          let box2 = new Box;
          box2.set_N(x);
          let box = Clone(box2);
          return box.get_N();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructGuard() => Check(
        """
        partial record struct Box
        {
            public int N { get; set => field = value < 0 ? throw new ArgumentException() : value; }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = 7
            };
            try
            {
                b.N = x;
            }
            catch (ArgumentException)
            {
                return b.N;
            }

            return b.N + 10;
        }
        """,
        """
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, IsInstance } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.IEquatable<Probe/Box>", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            const reference = CreateReference(() => this, $v => {
              Clone($v, this);
            });
            if ((value | 0) < 0) {
              throw CreateException(["System.ArgumentException", "System.SystemException", "System.Exception", "System.Object"], "Value does not fall within the expected range.", null, null);
            }
            reference.get().$backing$N = value | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          let box2 = new Box;
          box2.set_N(7);
          let box = Clone(box2);
          try {
            box.set_N(x);
          } catch ($caught) {
            if (IsInstance($caught, "System.ArgumentException") !== null) {
              return box.get_N();
            } else
              throw $caught;
          }
          return box.get_N() + 10 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructInit() => Check(
        """
        partial record struct Box
        {
            public required int N { get; init => field = value + 2; }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x
            };
            return b.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.IEquatable<Probe/Box>", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value + 2 | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          let box2 = new Box;
          box2.set_N(x);
          let box = Clone(box2);
          return box.get_N();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructLazy() => Check(
        """
        partial record struct Box
        {
            public int? N { get => field ??= 3; set; }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x < 0 ? null : x
            };
            return b.N.Value;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { NullableValue } from "./bcl/NullableModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.IEquatable<Probe/Box>", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          $backing$N = null;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            let merged;
            const value = this.$backing$N ?? 0;
            if ((this.$backing$N ?? null) === null) {
              this.$backing$N = 3;
              merged = 3;
            } else {
              merged = value;
            }
            return merged;
          }
          set_N(value) {
            this.$backing$N = value;
          }
        }

        export function Run(x) {
          x |= 0;
          let box2 = new Box;
          const reference = CreateReference(() => box2, $v => {
            box2 = Clone($v, box2);
          });
          const result = x >= 0 ? x : null;
          reference.get().set_N(result);
          let box = Clone(box2);
          return NullableValue(box.get_N());
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructPartial() => Check(
        """
        partial record struct Box
        {
            public partial int N { get; set; }
            public partial int N { get => field; set => field = value + 1; }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x
            };
            return b.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.IEquatable<Probe/Box>", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value + 1 | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          let box2 = new Box;
          box2.set_N(x);
          let box = Clone(box2);
          return box.get_N();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
