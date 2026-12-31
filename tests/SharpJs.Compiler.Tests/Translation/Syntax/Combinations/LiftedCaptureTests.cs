using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class LiftedCaptureTests : SyntaxTest
{
    [Fact]
    public Task LocalSum() => Check(
        """
        public static int Run(int x)
        {
            int? m = x < 0 ? null : x;
            int? n = x == 0 ? null : 2;
            int? Next() => m + n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          m = null;
          n = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.m = $source.m;
            $c.n = $source.n;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const m = arg0.get().m;
            const n = arg0.get().n;
            return (m ?? null) === null || (n ?? null) === null ? null : m + n | 0;
          }
          let value = new Probe$Closure0_0;
          const reference2 = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result = x >= 0 ? x : null;
          reference2.get().m = result;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result2 = x ? 2 : null;
          reference.get().n = result2;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertySum() => Check(
        """
        class C
        {
            public int? N { get; set; }
        }

        public static int Run(int x)
        {
            var c = new C
            {
                N = x < 0 ? null : x
            };
            int? n = x == 0 ? null : 2;
            int? Next() => c.N + n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.ValueType", "System.Object"], Probe$Closure1_0.prototype, Probe$Closure1_0.$copy);
          }
          c = null;
          n = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure1_0;
            $c.c = $source.c;
            $c.n = $source.n;
            return $c;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          $backing$N = null;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const n = EnsureNotNull(arg0.get().c).get_N();
            const n2 = arg0.get().n;
            return (n ?? null) === null || (n2 ?? null) === null ? null : n + n2 | 0;
          }
          let value = new Probe$Closure1_0;
          const reference2 = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const c = new C;
          c.set_N(x >= 0 ? x : null);
          reference2.get().c = c;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result = x ? 2 : null;
          reference.get().n = result;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ElementSum() => Check(
        """
        public static int Run(int x)
        {
            int? [] items = [x < 0 ? null : x, x == 0 ? null : 2];
            int? Next() => items[0] + items[1];
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { CreateArray, GetArrayElement, TagArray } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          items = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.items = $source.items;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const value = GetArrayElement(arg0.get().items, 0, false);
            const value2 = GetArrayElement(arg0.get().items, 1, false);
            return (value ?? null) === null || (value2 ?? null) === null ? null : value + value2 | 0;
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const array = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          array[0] = x >= 0 ? x : null;
          array[1] = x ? 2 : null;
          reference.get().items = array;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FieldSum() => Check(
        """
        static int? m;

        static int? n;

        public static int Run(int x)
        {
            m = x < 0 ? null : x;
            n = x == 0 ? null : 2;
            int? Next() => m + n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        let m = null;
        let n = null;

        export function Run(x) {
          x |= 0;
          function Next() {
            const m2 = m;
            const n2 = n;
            return (m2 ?? null) === null || (n2 ?? null) === null ? null : m2 + n2 | 0;
          }
          m = x >= 0 ? x : null;
          n = x ? 2 : null;
          return (Next() ?? 17) * 11 + (Next() ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleSum() => Check(
        """
        public static int Run(int x)
        {
            (int? m, int? n) t = (x < 0 ? null : x, x == 0 ? null : 2);
            int? Next() => t.m + t.n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, StoreStructField } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          t = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [null, null]);
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.t = Clone($source.t, $c.t);
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const value = TupleGet(arg0.get().t, 1);
            const value2 = TupleGet(arg0.get().t, 2);
            return (value ?? null) === null || (value2 ?? null) === null ? null : value + value2 | 0;
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const value2 = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [x >= 0 ? x : null, x ? 2 : null]);
          StoreStructField(reference.get(), "t", value2);
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalSubtract() => Check(
        """
        public static int Run(int x)
        {
            int? m = x < 0 ? null : x;
            int? n = x == 0 ? null : 2;
            int? Next() => m - n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          m = null;
          n = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.m = $source.m;
            $c.n = $source.n;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const m = arg0.get().m;
            const n = arg0.get().n;
            return (m ?? null) === null || (n ?? null) === null ? null : m - n | 0;
          }
          let value = new Probe$Closure0_0;
          const reference2 = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result = x >= 0 ? x : null;
          reference2.get().m = result;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result2 = x ? 2 : null;
          reference.get().n = result2;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertySubtract() => Check(
        """
        class C
        {
            public int? N { get; set; }
        }

        public static int Run(int x)
        {
            var c = new C
            {
                N = x < 0 ? null : x
            };
            int? n = x == 0 ? null : 2;
            int? Next() => c.N - n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.ValueType", "System.Object"], Probe$Closure1_0.prototype, Probe$Closure1_0.$copy);
          }
          c = null;
          n = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure1_0;
            $c.c = $source.c;
            $c.n = $source.n;
            return $c;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          $backing$N = null;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const n = EnsureNotNull(arg0.get().c).get_N();
            const n2 = arg0.get().n;
            return (n ?? null) === null || (n2 ?? null) === null ? null : n - n2 | 0;
          }
          let value = new Probe$Closure1_0;
          const reference2 = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const c = new C;
          c.set_N(x >= 0 ? x : null);
          reference2.get().c = c;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result = x ? 2 : null;
          reference.get().n = result;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ElementSubtract() => Check(
        """
        public static int Run(int x)
        {
            int? [] items = [x < 0 ? null : x, x == 0 ? null : 2];
            int? Next() => items[0] - items[1];
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { CreateArray, GetArrayElement, TagArray } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          items = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.items = $source.items;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const value = GetArrayElement(arg0.get().items, 0, false);
            const value2 = GetArrayElement(arg0.get().items, 1, false);
            return (value ?? null) === null || (value2 ?? null) === null ? null : value - value2 | 0;
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const array = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          array[0] = x >= 0 ? x : null;
          array[1] = x ? 2 : null;
          reference.get().items = array;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FieldSubtract() => Check(
        """
        static int? m;

        static int? n;

        public static int Run(int x)
        {
            m = x < 0 ? null : x;
            n = x == 0 ? null : 2;
            int? Next() => m - n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        let m = null;
        let n = null;

        export function Run(x) {
          x |= 0;
          function Next() {
            const m2 = m;
            const n2 = n;
            return (m2 ?? null) === null || (n2 ?? null) === null ? null : m2 - n2 | 0;
          }
          m = x >= 0 ? x : null;
          n = x ? 2 : null;
          return (Next() ?? 17) * 11 + (Next() ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleSubtract() => Check(
        """
        public static int Run(int x)
        {
            (int? m, int? n) t = (x < 0 ? null : x, x == 0 ? null : 2);
            int? Next() => t.m - t.n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, StoreStructField } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          t = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [null, null]);
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.t = Clone($source.t, $c.t);
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const value = TupleGet(arg0.get().t, 1);
            const value2 = TupleGet(arg0.get().t, 2);
            return (value ?? null) === null || (value2 ?? null) === null ? null : value - value2 | 0;
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const value2 = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [x >= 0 ? x : null, x ? 2 : null]);
          StoreStructField(reference.get(), "t", value2);
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalProduct() => Check(
        """
        public static int Run(int x)
        {
            int? m = x < 0 ? null : x;
            int? n = x == 0 ? null : 2;
            int? Next() => m * n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          m = null;
          n = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.m = $source.m;
            $c.n = $source.n;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const m = arg0.get().m;
            const n = arg0.get().n;
            return (m ?? null) === null || (n ?? null) === null ? null : Math.imul(m, n);
          }
          let value = new Probe$Closure0_0;
          const reference2 = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result = x >= 0 ? x : null;
          reference2.get().m = result;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result2 = x ? 2 : null;
          reference.get().n = result2;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyProduct() => Check(
        """
        class C
        {
            public int? N { get; set; }
        }

        public static int Run(int x)
        {
            var c = new C
            {
                N = x < 0 ? null : x
            };
            int? n = x == 0 ? null : 2;
            int? Next() => c.N * n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.ValueType", "System.Object"], Probe$Closure1_0.prototype, Probe$Closure1_0.$copy);
          }
          c = null;
          n = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure1_0;
            $c.c = $source.c;
            $c.n = $source.n;
            return $c;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          $backing$N = null;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const n = EnsureNotNull(arg0.get().c).get_N();
            const n2 = arg0.get().n;
            return (n ?? null) === null || (n2 ?? null) === null ? null : Math.imul(n, n2);
          }
          let value = new Probe$Closure1_0;
          const reference2 = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const c = new C;
          c.set_N(x >= 0 ? x : null);
          reference2.get().c = c;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result = x ? 2 : null;
          reference.get().n = result;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ElementProduct() => Check(
        """
        public static int Run(int x)
        {
            int? [] items = [x < 0 ? null : x, x == 0 ? null : 2];
            int? Next() => items[0] * items[1];
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { CreateArray, GetArrayElement, TagArray } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          items = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.items = $source.items;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const value = GetArrayElement(arg0.get().items, 0, false);
            const value2 = GetArrayElement(arg0.get().items, 1, false);
            return (value ?? null) === null || (value2 ?? null) === null ? null : Math.imul(value, value2);
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const array = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          array[0] = x >= 0 ? x : null;
          array[1] = x ? 2 : null;
          reference.get().items = array;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FieldProduct() => Check(
        """
        static int? m;

        static int? n;

        public static int Run(int x)
        {
            m = x < 0 ? null : x;
            n = x == 0 ? null : 2;
            int? Next() => m * n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        let m = null;
        let n = null;

        export function Run(x) {
          x |= 0;
          function Next() {
            const m2 = m;
            const n2 = n;
            return (m2 ?? null) === null || (n2 ?? null) === null ? null : Math.imul(m2, n2);
          }
          m = x >= 0 ? x : null;
          n = x ? 2 : null;
          return (Next() ?? 17) * 11 + (Next() ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleProduct() => Check(
        """
        public static int Run(int x)
        {
            (int? m, int? n) t = (x < 0 ? null : x, x == 0 ? null : 2);
            int? Next() => t.m * t.n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, StoreStructField } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          t = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [null, null]);
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.t = Clone($source.t, $c.t);
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const value = TupleGet(arg0.get().t, 1);
            const value2 = TupleGet(arg0.get().t, 2);
            return (value ?? null) === null || (value2 ?? null) === null ? null : Math.imul(value, value2);
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const value2 = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [x >= 0 ? x : null, x ? 2 : null]);
          StoreStructField(reference.get(), "t", value2);
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalDivide() => Check(
        """
        public static int Run(int x)
        {
            int? m = x < 0 ? null : x;
            int? n = x == 0 ? null : 2;
            int? Next() => m / n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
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
          m = null;
          n = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.m = $source.m;
            $c.n = $source.n;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const m = arg0.get().m;
            const n = arg0.get().n;
            return (m ?? null) === null || (n ?? null) === null ? null : DivideInt32(m, n);
          }
          let value = new Probe$Closure0_0;
          const reference2 = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result = x >= 0 ? x : null;
          reference2.get().m = result;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result2 = x ? 2 : null;
          reference.get().n = result2;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyDivide() => Check(
        """
        class C
        {
            public int? N { get; set; }
        }

        public static int Run(int x)
        {
            var c = new C
            {
                N = x < 0 ? null : x
            };
            int? n = x == 0 ? null : 2;
            int? Next() => c.N / n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.ValueType", "System.Object"], Probe$Closure1_0.prototype, Probe$Closure1_0.$copy);
          }
          c = null;
          n = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure1_0;
            $c.c = $source.c;
            $c.n = $source.n;
            return $c;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          $backing$N = null;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const n = EnsureNotNull(arg0.get().c).get_N();
            const n2 = arg0.get().n;
            return (n ?? null) === null || (n2 ?? null) === null ? null : DivideInt32(n, n2);
          }
          let value = new Probe$Closure1_0;
          const reference2 = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const c = new C;
          c.set_N(x >= 0 ? x : null);
          reference2.get().c = c;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result = x ? 2 : null;
          reference.get().n = result;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ElementDivide() => Check(
        """
        public static int Run(int x)
        {
            int? [] items = [x < 0 ? null : x, x == 0 ? null : 2];
            int? Next() => items[0] / items[1];
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { CreateArray, GetArrayElement, TagArray } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          items = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.items = $source.items;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const value = GetArrayElement(arg0.get().items, 0, false);
            const value2 = GetArrayElement(arg0.get().items, 1, false);
            return (value ?? null) === null || (value2 ?? null) === null ? null : DivideInt32(value, value2);
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const array = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          array[0] = x >= 0 ? x : null;
          array[1] = x ? 2 : null;
          reference.get().items = array;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FieldDivide() => Check(
        """
        static int? m;

        static int? n;

        public static int Run(int x)
        {
            m = x < 0 ? null : x;
            n = x == 0 ? null : 2;
            int? Next() => m / n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";

        let m = null;
        let n = null;

        export function Run(x) {
          x |= 0;
          function Next() {
            const m2 = m;
            const n2 = n;
            return (m2 ?? null) === null || (n2 ?? null) === null ? null : DivideInt32(m2, n2);
          }
          m = x >= 0 ? x : null;
          n = x ? 2 : null;
          return (Next() ?? 17) * 11 + (Next() ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleDivide() => Check(
        """
        public static int Run(int x)
        {
            (int? m, int? n) t = (x < 0 ? null : x, x == 0 ? null : 2);
            int? Next() => t.m / t.n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { Clone, CreateReference, StoreStructField } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          t = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [null, null]);
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.t = Clone($source.t, $c.t);
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const value = TupleGet(arg0.get().t, 1);
            const value2 = TupleGet(arg0.get().t, 2);
            return (value ?? null) === null || (value2 ?? null) === null ? null : DivideInt32(value, value2);
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const value2 = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [x >= 0 ? x : null, x ? 2 : null]);
          StoreStructField(reference.get(), "t", value2);
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalRemainder() => Check(
        """
        public static int Run(int x)
        {
            int? m = x < 0 ? null : x;
            int? n = x == 0 ? null : 2;
            int? Next() => m % n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          m = null;
          n = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.m = $source.m;
            $c.n = $source.n;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const m = arg0.get().m;
            const n = arg0.get().n;
            return (m ?? null) === null || (n ?? null) === null ? null : RemainderInt32(m, n);
          }
          let value = new Probe$Closure0_0;
          const reference2 = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result = x >= 0 ? x : null;
          reference2.get().m = result;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result2 = x ? 2 : null;
          reference.get().n = result2;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyRemainder() => Check(
        """
        class C
        {
            public int? N { get; set; }
        }

        public static int Run(int x)
        {
            var c = new C
            {
                N = x < 0 ? null : x
            };
            int? n = x == 0 ? null : 2;
            int? Next() => c.N % n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.ValueType", "System.Object"], Probe$Closure1_0.prototype, Probe$Closure1_0.$copy);
          }
          c = null;
          n = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure1_0;
            $c.c = $source.c;
            $c.n = $source.n;
            return $c;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          $backing$N = null;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const n = EnsureNotNull(arg0.get().c).get_N();
            const n2 = arg0.get().n;
            return (n ?? null) === null || (n2 ?? null) === null ? null : RemainderInt32(n, n2);
          }
          let value = new Probe$Closure1_0;
          const reference2 = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const c = new C;
          c.set_N(x >= 0 ? x : null);
          reference2.get().c = c;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result = x ? 2 : null;
          reference.get().n = result;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ElementRemainder() => Check(
        """
        public static int Run(int x)
        {
            int? [] items = [x < 0 ? null : x, x == 0 ? null : 2];
            int? Next() => items[0] % items[1];
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { CreateArray, GetArrayElement, TagArray } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          items = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.items = $source.items;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const value = GetArrayElement(arg0.get().items, 0, false);
            const value2 = GetArrayElement(arg0.get().items, 1, false);
            return (value ?? null) === null || (value2 ?? null) === null ? null : RemainderInt32(value, value2);
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const array = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          array[0] = x >= 0 ? x : null;
          array[1] = x ? 2 : null;
          reference.get().items = array;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FieldRemainder() => Check(
        """
        static int? m;

        static int? n;

        public static int Run(int x)
        {
            m = x < 0 ? null : x;
            n = x == 0 ? null : 2;
            int? Next() => m % n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RemainderInt32 } from "./bcl/NumericModule.js";

        let m = null;
        let n = null;

        export function Run(x) {
          x |= 0;
          function Next() {
            const m2 = m;
            const n2 = n;
            return (m2 ?? null) === null || (n2 ?? null) === null ? null : RemainderInt32(m2, n2);
          }
          m = x >= 0 ? x : null;
          n = x ? 2 : null;
          return (Next() ?? 17) * 11 + (Next() ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleRemainder() => Check(
        """
        public static int Run(int x)
        {
            (int? m, int? n) t = (x < 0 ? null : x, x == 0 ? null : 2);
            int? Next() => t.m % t.n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";
        import { Clone, CreateReference, StoreStructField } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          t = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [null, null]);
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.t = Clone($source.t, $c.t);
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const value = TupleGet(arg0.get().t, 1);
            const value2 = TupleGet(arg0.get().t, 2);
            return (value ?? null) === null || (value2 ?? null) === null ? null : RemainderInt32(value, value2);
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const value2 = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [x >= 0 ? x : null, x ? 2 : null]);
          StoreStructField(reference.get(), "t", value2);
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalAnd() => Check(
        """
        public static int Run(int x)
        {
            int? m = x < 0 ? null : x;
            int? n = x == 0 ? null : 2;
            int? Next() => m & n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          m = null;
          n = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.m = $source.m;
            $c.n = $source.n;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const m = arg0.get().m;
            const n = arg0.get().n;
            return (m ?? null) === null || (n ?? null) === null ? null : m & n;
          }
          let value = new Probe$Closure0_0;
          const reference2 = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result = x >= 0 ? x : null;
          reference2.get().m = result;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result2 = x ? 2 : null;
          reference.get().n = result2;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyAnd() => Check(
        """
        class C
        {
            public int? N { get; set; }
        }

        public static int Run(int x)
        {
            var c = new C
            {
                N = x < 0 ? null : x
            };
            int? n = x == 0 ? null : 2;
            int? Next() => c.N & n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.ValueType", "System.Object"], Probe$Closure1_0.prototype, Probe$Closure1_0.$copy);
          }
          c = null;
          n = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure1_0;
            $c.c = $source.c;
            $c.n = $source.n;
            return $c;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          $backing$N = null;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const n = EnsureNotNull(arg0.get().c).get_N();
            const n2 = arg0.get().n;
            return (n ?? null) === null || (n2 ?? null) === null ? null : n & n2;
          }
          let value = new Probe$Closure1_0;
          const reference2 = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const c = new C;
          c.set_N(x >= 0 ? x : null);
          reference2.get().c = c;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result = x ? 2 : null;
          reference.get().n = result;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ElementAnd() => Check(
        """
        public static int Run(int x)
        {
            int? [] items = [x < 0 ? null : x, x == 0 ? null : 2];
            int? Next() => items[0] & items[1];
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { CreateArray, GetArrayElement, TagArray } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          items = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.items = $source.items;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const value = GetArrayElement(arg0.get().items, 0, false);
            const value2 = GetArrayElement(arg0.get().items, 1, false);
            return (value ?? null) === null || (value2 ?? null) === null ? null : value & value2;
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const array = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          array[0] = x >= 0 ? x : null;
          array[1] = x ? 2 : null;
          reference.get().items = array;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FieldAnd() => Check(
        """
        static int? m;

        static int? n;

        public static int Run(int x)
        {
            m = x < 0 ? null : x;
            n = x == 0 ? null : 2;
            int? Next() => m & n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        let m = null;
        let n = null;

        export function Run(x) {
          x |= 0;
          function Next() {
            const m2 = m;
            const n2 = n;
            return (m2 ?? null) === null || (n2 ?? null) === null ? null : m2 & n2;
          }
          m = x >= 0 ? x : null;
          n = x ? 2 : null;
          return (Next() ?? 17) * 11 + (Next() ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleAnd() => Check(
        """
        public static int Run(int x)
        {
            (int? m, int? n) t = (x < 0 ? null : x, x == 0 ? null : 2);
            int? Next() => t.m & t.n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, StoreStructField } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          t = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [null, null]);
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.t = Clone($source.t, $c.t);
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const value = TupleGet(arg0.get().t, 1);
            const value2 = TupleGet(arg0.get().t, 2);
            return (value ?? null) === null || (value2 ?? null) === null ? null : value & value2;
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const value2 = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [x >= 0 ? x : null, x ? 2 : null]);
          StoreStructField(reference.get(), "t", value2);
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalOr() => Check(
        """
        public static int Run(int x)
        {
            int? m = x < 0 ? null : x;
            int? n = x == 0 ? null : 2;
            int? Next() => m | n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          m = null;
          n = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.m = $source.m;
            $c.n = $source.n;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const m = arg0.get().m;
            const n = arg0.get().n;
            return (m ?? null) === null || (n ?? null) === null ? null : m | n;
          }
          let value = new Probe$Closure0_0;
          const reference2 = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result = x >= 0 ? x : null;
          reference2.get().m = result;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result2 = x ? 2 : null;
          reference.get().n = result2;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyOr() => Check(
        """
        class C
        {
            public int? N { get; set; }
        }

        public static int Run(int x)
        {
            var c = new C
            {
                N = x < 0 ? null : x
            };
            int? n = x == 0 ? null : 2;
            int? Next() => c.N | n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.ValueType", "System.Object"], Probe$Closure1_0.prototype, Probe$Closure1_0.$copy);
          }
          c = null;
          n = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure1_0;
            $c.c = $source.c;
            $c.n = $source.n;
            return $c;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          $backing$N = null;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const n = EnsureNotNull(arg0.get().c).get_N();
            const n2 = arg0.get().n;
            return (n ?? null) === null || (n2 ?? null) === null ? null : n | n2;
          }
          let value = new Probe$Closure1_0;
          const reference2 = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const c = new C;
          c.set_N(x >= 0 ? x : null);
          reference2.get().c = c;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result = x ? 2 : null;
          reference.get().n = result;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ElementOr() => Check(
        """
        public static int Run(int x)
        {
            int? [] items = [x < 0 ? null : x, x == 0 ? null : 2];
            int? Next() => items[0] | items[1];
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { CreateArray, GetArrayElement, TagArray } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          items = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.items = $source.items;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const value = GetArrayElement(arg0.get().items, 0, false);
            const value2 = GetArrayElement(arg0.get().items, 1, false);
            return (value ?? null) === null || (value2 ?? null) === null ? null : value | value2;
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const array = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          array[0] = x >= 0 ? x : null;
          array[1] = x ? 2 : null;
          reference.get().items = array;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FieldOr() => Check(
        """
        static int? m;

        static int? n;

        public static int Run(int x)
        {
            m = x < 0 ? null : x;
            n = x == 0 ? null : 2;
            int? Next() => m | n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        let m = null;
        let n = null;

        export function Run(x) {
          x |= 0;
          function Next() {
            const m2 = m;
            const n2 = n;
            return (m2 ?? null) === null || (n2 ?? null) === null ? null : m2 | n2;
          }
          m = x >= 0 ? x : null;
          n = x ? 2 : null;
          return (Next() ?? 17) * 11 + (Next() ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleOr() => Check(
        """
        public static int Run(int x)
        {
            (int? m, int? n) t = (x < 0 ? null : x, x == 0 ? null : 2);
            int? Next() => t.m | t.n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, StoreStructField } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          t = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [null, null]);
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.t = Clone($source.t, $c.t);
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const value = TupleGet(arg0.get().t, 1);
            const value2 = TupleGet(arg0.get().t, 2);
            return (value ?? null) === null || (value2 ?? null) === null ? null : value | value2;
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const value2 = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [x >= 0 ? x : null, x ? 2 : null]);
          StoreStructField(reference.get(), "t", value2);
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalXor() => Check(
        """
        public static int Run(int x)
        {
            int? m = x < 0 ? null : x;
            int? n = x == 0 ? null : 2;
            int? Next() => m ^ n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          m = null;
          n = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.m = $source.m;
            $c.n = $source.n;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const m = arg0.get().m;
            const n = arg0.get().n;
            return (m ?? null) === null || (n ?? null) === null ? null : m ^ n;
          }
          let value = new Probe$Closure0_0;
          const reference2 = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result = x >= 0 ? x : null;
          reference2.get().m = result;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result2 = x ? 2 : null;
          reference.get().n = result2;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyXor() => Check(
        """
        class C
        {
            public int? N { get; set; }
        }

        public static int Run(int x)
        {
            var c = new C
            {
                N = x < 0 ? null : x
            };
            int? n = x == 0 ? null : 2;
            int? Next() => c.N ^ n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.ValueType", "System.Object"], Probe$Closure1_0.prototype, Probe$Closure1_0.$copy);
          }
          c = null;
          n = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure1_0;
            $c.c = $source.c;
            $c.n = $source.n;
            return $c;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          $backing$N = null;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const n = EnsureNotNull(arg0.get().c).get_N();
            const n2 = arg0.get().n;
            return (n ?? null) === null || (n2 ?? null) === null ? null : n ^ n2;
          }
          let value = new Probe$Closure1_0;
          const reference2 = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const c = new C;
          c.set_N(x >= 0 ? x : null);
          reference2.get().c = c;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result = x ? 2 : null;
          reference.get().n = result;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ElementXor() => Check(
        """
        public static int Run(int x)
        {
            int? [] items = [x < 0 ? null : x, x == 0 ? null : 2];
            int? Next() => items[0] ^ items[1];
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { CreateArray, GetArrayElement, TagArray } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          items = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.items = $source.items;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const value = GetArrayElement(arg0.get().items, 0, false);
            const value2 = GetArrayElement(arg0.get().items, 1, false);
            return (value ?? null) === null || (value2 ?? null) === null ? null : value ^ value2;
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const array = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          array[0] = x >= 0 ? x : null;
          array[1] = x ? 2 : null;
          reference.get().items = array;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FieldXor() => Check(
        """
        static int? m;

        static int? n;

        public static int Run(int x)
        {
            m = x < 0 ? null : x;
            n = x == 0 ? null : 2;
            int? Next() => m ^ n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        let m = null;
        let n = null;

        export function Run(x) {
          x |= 0;
          function Next() {
            const m2 = m;
            const n2 = n;
            return (m2 ?? null) === null || (n2 ?? null) === null ? null : m2 ^ n2;
          }
          m = x >= 0 ? x : null;
          n = x ? 2 : null;
          return (Next() ?? 17) * 11 + (Next() ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleXor() => Check(
        """
        public static int Run(int x)
        {
            (int? m, int? n) t = (x < 0 ? null : x, x == 0 ? null : 2);
            int? Next() => t.m ^ t.n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, StoreStructField } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          t = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [null, null]);
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.t = Clone($source.t, $c.t);
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const value = TupleGet(arg0.get().t, 1);
            const value2 = TupleGet(arg0.get().t, 2);
            return (value ?? null) === null || (value2 ?? null) === null ? null : value ^ value2;
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const value2 = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [x >= 0 ? x : null, x ? 2 : null]);
          StoreStructField(reference.get(), "t", value2);
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalShift() => Check(
        """
        public static int Run(int x)
        {
            int? m = x < 0 ? null : x;
            int? n = x == 0 ? null : 2;
            int? Next() => m << n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          m = null;
          n = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.m = $source.m;
            $c.n = $source.n;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const m = arg0.get().m;
            const n = arg0.get().n;
            return (m ?? null) === null || (n ?? null) === null ? null : m << n;
          }
          let value = new Probe$Closure0_0;
          const reference2 = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result = x >= 0 ? x : null;
          reference2.get().m = result;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result2 = x ? 2 : null;
          reference.get().n = result2;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyShift() => Check(
        """
        class C
        {
            public int? N { get; set; }
        }

        public static int Run(int x)
        {
            var c = new C
            {
                N = x < 0 ? null : x
            };
            int? n = x == 0 ? null : 2;
            int? Next() => c.N << n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.ValueType", "System.Object"], Probe$Closure1_0.prototype, Probe$Closure1_0.$copy);
          }
          c = null;
          n = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure1_0;
            $c.c = $source.c;
            $c.n = $source.n;
            return $c;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          $backing$N = null;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const n = EnsureNotNull(arg0.get().c).get_N();
            const n2 = arg0.get().n;
            return (n ?? null) === null || (n2 ?? null) === null ? null : n << n2;
          }
          let value = new Probe$Closure1_0;
          const reference2 = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const c = new C;
          c.set_N(x >= 0 ? x : null);
          reference2.get().c = c;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result = x ? 2 : null;
          reference.get().n = result;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ElementShift() => Check(
        """
        public static int Run(int x)
        {
            int? [] items = [x < 0 ? null : x, x == 0 ? null : 2];
            int? Next() => items[0] << items[1];
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { CreateArray, GetArrayElement, TagArray } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          items = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.items = $source.items;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const value = GetArrayElement(arg0.get().items, 0, false);
            const value2 = GetArrayElement(arg0.get().items, 1, false);
            return (value ?? null) === null || (value2 ?? null) === null ? null : value << value2;
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const array = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          array[0] = x >= 0 ? x : null;
          array[1] = x ? 2 : null;
          reference.get().items = array;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FieldShift() => Check(
        """
        static int? m;

        static int? n;

        public static int Run(int x)
        {
            m = x < 0 ? null : x;
            n = x == 0 ? null : 2;
            int? Next() => m << n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        let m = null;
        let n = null;

        export function Run(x) {
          x |= 0;
          function Next() {
            const m2 = m;
            const n2 = n;
            return (m2 ?? null) === null || (n2 ?? null) === null ? null : m2 << n2;
          }
          m = x >= 0 ? x : null;
          n = x ? 2 : null;
          return (Next() ?? 17) * 11 + (Next() ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleShift() => Check(
        """
        public static int Run(int x)
        {
            (int? m, int? n) t = (x < 0 ? null : x, x == 0 ? null : 2);
            int? Next() => t.m << t.n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, StoreStructField } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          t = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [null, null]);
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.t = Clone($source.t, $c.t);
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const value = TupleGet(arg0.get().t, 1);
            const value2 = TupleGet(arg0.get().t, 2);
            return (value ?? null) === null || (value2 ?? null) === null ? null : value << value2;
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const value2 = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [x >= 0 ? x : null, x ? 2 : null]);
          StoreStructField(reference.get(), "t", value2);
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalRight() => Check(
        """
        public static int Run(int x)
        {
            int? m = x < 0 ? null : x;
            int? n = x == 0 ? null : 2;
            int? Next() => m >> n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          m = null;
          n = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.m = $source.m;
            $c.n = $source.n;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const m = arg0.get().m;
            const n = arg0.get().n;
            return (m ?? null) === null || (n ?? null) === null ? null : m >> n;
          }
          let value = new Probe$Closure0_0;
          const reference2 = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result = x >= 0 ? x : null;
          reference2.get().m = result;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result2 = x ? 2 : null;
          reference.get().n = result2;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyRight() => Check(
        """
        class C
        {
            public int? N { get; set; }
        }

        public static int Run(int x)
        {
            var c = new C
            {
                N = x < 0 ? null : x
            };
            int? n = x == 0 ? null : 2;
            int? Next() => c.N >> n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.ValueType", "System.Object"], Probe$Closure1_0.prototype, Probe$Closure1_0.$copy);
          }
          c = null;
          n = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure1_0;
            $c.c = $source.c;
            $c.n = $source.n;
            return $c;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          $backing$N = null;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const n = EnsureNotNull(arg0.get().c).get_N();
            const n2 = arg0.get().n;
            return (n ?? null) === null || (n2 ?? null) === null ? null : n >> n2;
          }
          let value = new Probe$Closure1_0;
          const reference2 = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const c = new C;
          c.set_N(x >= 0 ? x : null);
          reference2.get().c = c;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result = x ? 2 : null;
          reference.get().n = result;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ElementRight() => Check(
        """
        public static int Run(int x)
        {
            int? [] items = [x < 0 ? null : x, x == 0 ? null : 2];
            int? Next() => items[0] >> items[1];
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { CreateArray, GetArrayElement, TagArray } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          items = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.items = $source.items;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const value = GetArrayElement(arg0.get().items, 0, false);
            const value2 = GetArrayElement(arg0.get().items, 1, false);
            return (value ?? null) === null || (value2 ?? null) === null ? null : value >> value2;
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const array = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          array[0] = x >= 0 ? x : null;
          array[1] = x ? 2 : null;
          reference.get().items = array;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FieldRight() => Check(
        """
        static int? m;

        static int? n;

        public static int Run(int x)
        {
            m = x < 0 ? null : x;
            n = x == 0 ? null : 2;
            int? Next() => m >> n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        let m = null;
        let n = null;

        export function Run(x) {
          x |= 0;
          function Next() {
            const m2 = m;
            const n2 = n;
            return (m2 ?? null) === null || (n2 ?? null) === null ? null : m2 >> n2;
          }
          m = x >= 0 ? x : null;
          n = x ? 2 : null;
          return (Next() ?? 17) * 11 + (Next() ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleRight() => Check(
        """
        public static int Run(int x)
        {
            (int? m, int? n) t = (x < 0 ? null : x, x == 0 ? null : 2);
            int? Next() => t.m >> t.n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, StoreStructField } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          t = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [null, null]);
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.t = Clone($source.t, $c.t);
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const value = TupleGet(arg0.get().t, 1);
            const value2 = TupleGet(arg0.get().t, 2);
            return (value ?? null) === null || (value2 ?? null) === null ? null : value >> value2;
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const value2 = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [x >= 0 ? x : null, x ? 2 : null]);
          StoreStructField(reference.get(), "t", value2);
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalLogical() => Check(
        """
        public static int Run(int x)
        {
            int? m = x < 0 ? null : x;
            int? n = x == 0 ? null : 2;
            int? Next() => m >>> n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          m = null;
          n = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.m = $source.m;
            $c.n = $source.n;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const m = arg0.get().m;
            const n = arg0.get().n;
            return (m ?? null) === null || (n ?? null) === null ? null : m >>> n | 0;
          }
          let value = new Probe$Closure0_0;
          const reference2 = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result = x >= 0 ? x : null;
          reference2.get().m = result;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result2 = x ? 2 : null;
          reference.get().n = result2;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyLogical() => Check(
        """
        class C
        {
            public int? N { get; set; }
        }

        public static int Run(int x)
        {
            var c = new C
            {
                N = x < 0 ? null : x
            };
            int? n = x == 0 ? null : 2;
            int? Next() => c.N >>> n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.ValueType", "System.Object"], Probe$Closure1_0.prototype, Probe$Closure1_0.$copy);
          }
          c = null;
          n = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure1_0;
            $c.c = $source.c;
            $c.n = $source.n;
            return $c;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          $backing$N = null;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const n = EnsureNotNull(arg0.get().c).get_N();
            const n2 = arg0.get().n;
            return (n ?? null) === null || (n2 ?? null) === null ? null : n >>> n2 | 0;
          }
          let value = new Probe$Closure1_0;
          const reference2 = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const c = new C;
          c.set_N(x >= 0 ? x : null);
          reference2.get().c = c;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result = x ? 2 : null;
          reference.get().n = result;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ElementLogical() => Check(
        """
        public static int Run(int x)
        {
            int? [] items = [x < 0 ? null : x, x == 0 ? null : 2];
            int? Next() => items[0] >>> items[1];
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { CreateArray, GetArrayElement, TagArray } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          items = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.items = $source.items;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const value = GetArrayElement(arg0.get().items, 0, false);
            const value2 = GetArrayElement(arg0.get().items, 1, false);
            return (value ?? null) === null || (value2 ?? null) === null ? null : value >>> value2 | 0;
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const array = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          array[0] = x >= 0 ? x : null;
          array[1] = x ? 2 : null;
          reference.get().items = array;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FieldLogical() => Check(
        """
        static int? m;

        static int? n;

        public static int Run(int x)
        {
            m = x < 0 ? null : x;
            n = x == 0 ? null : 2;
            int? Next() => m >>> n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        let m = null;
        let n = null;

        export function Run(x) {
          x |= 0;
          function Next() {
            const m2 = m;
            const n2 = n;
            return (m2 ?? null) === null || (n2 ?? null) === null ? null : m2 >>> n2 | 0;
          }
          m = x >= 0 ? x : null;
          n = x ? 2 : null;
          return (Next() ?? 17) * 11 + (Next() ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleLogical() => Check(
        """
        public static int Run(int x)
        {
            (int? m, int? n) t = (x < 0 ? null : x, x == 0 ? null : 2);
            int? Next() => t.m >>> t.n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, StoreStructField } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          t = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [null, null]);
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.t = Clone($source.t, $c.t);
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const value = TupleGet(arg0.get().t, 1);
            const value2 = TupleGet(arg0.get().t, 2);
            return (value ?? null) === null || (value2 ?? null) === null ? null : value >>> value2 | 0;
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const value2 = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [x >= 0 ? x : null, x ? 2 : null]);
          StoreStructField(reference.get(), "t", value2);
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalCoalesce() => Check(
        """
        public static int Run(int x)
        {
            int? m = x < 0 ? null : x;
            int? n = x == 0 ? null : 2;
            int? Next() => m ?? n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          m = null;
          n = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.m = $source.m;
            $c.n = $source.n;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            return arg0.get().m ?? arg0.get().n;
          }
          let value = new Probe$Closure0_0;
          const reference2 = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result = x >= 0 ? x : null;
          reference2.get().m = result;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result2 = x ? 2 : null;
          reference.get().n = result2;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyCoalesce() => Check(
        """
        class C
        {
            public int? N { get; set; }
        }

        public static int Run(int x)
        {
            var c = new C
            {
                N = x < 0 ? null : x
            };
            int? n = x == 0 ? null : 2;
            int? Next() => c.N ?? n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.ValueType", "System.Object"], Probe$Closure1_0.prototype, Probe$Closure1_0.$copy);
          }
          c = null;
          n = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure1_0;
            $c.c = $source.c;
            $c.n = $source.n;
            return $c;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          $backing$N = null;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            return EnsureNotNull(arg0.get().c).get_N() ?? arg0.get().n;
          }
          let value = new Probe$Closure1_0;
          const reference2 = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const c = new C;
          c.set_N(x >= 0 ? x : null);
          reference2.get().c = c;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result = x ? 2 : null;
          reference.get().n = result;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ElementCoalesce() => Check(
        """
        public static int Run(int x)
        {
            int? [] items = [x < 0 ? null : x, x == 0 ? null : 2];
            int? Next() => items[0] ?? items[1];
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { CreateArray, GetArrayElement, TagArray } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          items = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.items = $source.items;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            return GetArrayElement(arg0.get().items, 0, false) ?? GetArrayElement(arg0.get().items, 1, false);
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const array = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          array[0] = x >= 0 ? x : null;
          array[1] = x ? 2 : null;
          reference.get().items = array;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FieldCoalesce() => Check(
        """
        static int? m;

        static int? n;

        public static int Run(int x)
        {
            m = x < 0 ? null : x;
            n = x == 0 ? null : 2;
            int? Next() => m ?? n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        let m = null;
        let n = null;

        export function Run(x) {
          x |= 0;
          function Next() {
            return m ?? n;
          }
          m = x >= 0 ? x : null;
          n = x ? 2 : null;
          return (Next() ?? 17) * 11 + (Next() ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleCoalesce() => Check(
        """
        public static int Run(int x)
        {
            (int? m, int? n) t = (x < 0 ? null : x, x == 0 ? null : 2);
            int? Next() => t.m ?? t.n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, StoreStructField } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          t = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [null, null]);
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.t = Clone($source.t, $c.t);
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            return TupleGet(arg0.get().t, 1) ?? TupleGet(arg0.get().t, 2);
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const value2 = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [x >= 0 ? x : null, x ? 2 : null]);
          StoreStructField(reference.get(), "t", value2);
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalAssign() => Check(
        """
        public static int Run(int x)
        {
            int? m = x < 0 ? null : x;
            int? n = x == 0 ? null : 2;
            int? Next() => m ??= n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          m = null;
          n = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.m = $source.m;
            $c.n = $source.n;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const m = arg0.get().m;
            if ((m ?? null) !== null) {
              return m;
            }
            const n = arg0.get().n;
            arg0.get().m = n;
            return n;
          }
          let value = new Probe$Closure0_0;
          const reference2 = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result = x >= 0 ? x : null;
          reference2.get().m = result;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result2 = x ? 2 : null;
          reference.get().n = result2;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyAssign() => Check(
        """
        class C
        {
            public int? N { get; set; }
        }

        public static int Run(int x)
        {
            var c = new C
            {
                N = x < 0 ? null : x
            };
            int? n = x == 0 ? null : 2;
            int? Next() => c.N ??= n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.ValueType", "System.Object"], Probe$Closure1_0.prototype, Probe$Closure1_0.$copy);
          }
          c = null;
          n = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure1_0;
            $c.c = $source.c;
            $c.n = $source.n;
            return $c;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          $backing$N = null;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const c = arg0.get().c;
            const n = EnsureNotNull(c).get_N();
            if ((n ?? null) !== null) {
              return n;
            }
            const n2 = arg0.get().n;
            EnsureNotNull(c).set_N(n2);
            return n2;
          }
          let value = new Probe$Closure1_0;
          const reference2 = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const c = new C;
          c.set_N(x >= 0 ? x : null);
          reference2.get().c = c;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result = x ? 2 : null;
          reference.get().n = result;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ElementAssign() => Check(
        """
        public static int Run(int x)
        {
            int? [] items = [x < 0 ? null : x, x == 0 ? null : 2];
            int? Next() => items[0] ??= items[1];
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { CreateArray, GetArrayElement, GetArrayElementReference, TagArray } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          items = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.items = $source.items;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            let reference;
            reference = GetArrayElementReference(arg0.get().items, 0, false);
            const value = reference.get();
            if ((value ?? null) !== null) {
              return value;
            }
            const value2 = GetArrayElement(arg0.get().items, 1, false);
            reference.set(value2);
            return value2;
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const array = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          array[0] = x >= 0 ? x : null;
          array[1] = x ? 2 : null;
          reference.get().items = array;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FieldAssign() => Check(
        """
        static int? m;

        static int? n;

        public static int Run(int x)
        {
            m = x < 0 ? null : x;
            n = x == 0 ? null : 2;
            int? Next() => m ??= n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        let m = null;
        let n = null;

        export function Run(x) {
          x |= 0;
          function Next() {
            const m2 = m;
            if ((m2 ?? null) !== null) {
              return m2;
            }
            const n2 = n;
            m = n2;
            return n2;
          }
          m = x >= 0 ? x : null;
          n = x ? 2 : null;
          return (Next() ?? 17) * 11 + (Next() ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleAssign() => Check(
        """
        public static int Run(int x)
        {
            (int? m, int? n) t = (x < 0 ? null : x, x == 0 ? null : 2);
            int? Next() => t.m ??= t.n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, StoreStructField } from "./bcl/RuntimeModule.js";
        import { TupleAddress, TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          t = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [null, null]);
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.t = Clone($source.t, $c.t);
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            let reference;
            reference = TupleAddress(arg0.get().t, 1, 0);
            const value = reference.get();
            if ((value ?? null) !== null) {
              return value;
            }
            const value2 = TupleGet(arg0.get().t, 2);
            reference.set(value2);
            return value2;
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const value2 = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [x >= 0 ? x : null, x ? 2 : null]);
          StoreStructField(reference.get(), "t", value2);
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalInc() => Check(
        """
        public static int Run(int x)
        {
            int? m = x < 0 ? null : x;
            int? n = x == 0 ? null : 2;
            int? Next() => m++;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          m = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.m = $source.m;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const m = arg0.get().m;
            const reference = arg0;
            const result = (m ?? null) === null ? null : m + 1 | 0;
            reference.get().m = result;
            return m;
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result = x >= 0 ? x : null;
          reference.get().m = result;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyInc() => Check(
        """
        class C
        {
            public int? N { get; set; }
        }

        public static int Run(int x)
        {
            var c = new C
            {
                N = x < 0 ? null : x
            };
            int? n = x == 0 ? null : 2;
            int? Next() => c.N++;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.ValueType", "System.Object"], Probe$Closure1_0.prototype, Probe$Closure1_0.$copy);
          }
          c = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure1_0;
            $c.c = $source.c;
            return $c;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          $backing$N = null;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const c = arg0.get().c;
            const n = EnsureNotNull(c).get_N();
            EnsureNotNull(c).set_N((n ?? null) === null ? null : n + 1 | 0);
            return n;
          }
          let value = new Probe$Closure1_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const c = new C;
          c.set_N(x >= 0 ? x : null);
          reference.get().c = c;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ElementInc() => Check(
        """
        public static int Run(int x)
        {
            int? [] items = [x < 0 ? null : x, x == 0 ? null : 2];
            int? Next() => items[0]++;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { CreateArray, GetArrayElementReference, TagArray } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          items = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.items = $source.items;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const reference = GetArrayElementReference(arg0.get().items, 0, false);
            const value = reference.get();
            const result = (value ?? null) === null ? null : value + 1 | 0;
            reference.set(result);
            return value;
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const array = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          array[0] = x >= 0 ? x : null;
          array[1] = x ? 2 : null;
          reference.get().items = array;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FieldInc() => Check(
        """
        static int? m;

        static int? n;

        public static int Run(int x)
        {
            m = x < 0 ? null : x;
            n = x == 0 ? null : 2;
            int? Next() => m++;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        let m = null;
        let n = null;

        export function Run(x) {
          x |= 0;
          function Next() {
            const m2 = m;
            m = (m2 ?? null) === null ? null : m2 + 1 | 0;
            return m2;
          }
          m = x >= 0 ? x : null;
          n = x ? 2 : null;
          return (Next() ?? 17) * 11 + (Next() ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleInc() => Check(
        """
        public static int Run(int x)
        {
            (int? m, int? n) t = (x < 0 ? null : x, x == 0 ? null : 2);
            int? Next() => t.m++;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, StoreStructField } from "./bcl/RuntimeModule.js";
        import { TupleAddress, TupleCreate } from "./bcl/ValueTupleModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          t = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [null, null]);
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.t = Clone($source.t, $c.t);
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const reference = TupleAddress(arg0.get().t, 1, 0);
            const value = reference.get();
            const result = (value ?? null) === null ? null : value + 1 | 0;
            reference.set(result);
            return value;
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const value2 = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [x >= 0 ? x : null, x ? 2 : null]);
          StoreStructField(reference.get(), "t", value2);
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalDec() => Check(
        """
        public static int Run(int x)
        {
            int? m = x < 0 ? null : x;
            int? n = x == 0 ? null : 2;
            int? Next() => --m;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          m = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.m = $source.m;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const m = arg0.get().m;
            const value = (m ?? null) === null ? null : m - 1 | 0;
            arg0.get().m = value;
            return value;
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result = x >= 0 ? x : null;
          reference.get().m = result;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyDec() => Check(
        """
        class C
        {
            public int? N { get; set; }
        }

        public static int Run(int x)
        {
            var c = new C
            {
                N = x < 0 ? null : x
            };
            int? n = x == 0 ? null : 2;
            int? Next() => --c.N;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.ValueType", "System.Object"], Probe$Closure1_0.prototype, Probe$Closure1_0.$copy);
          }
          c = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure1_0;
            $c.c = $source.c;
            return $c;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          $backing$N = null;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const c = arg0.get().c;
            const n = EnsureNotNull(c).get_N();
            const value = (n ?? null) === null ? null : n - 1 | 0;
            EnsureNotNull(c).set_N(value);
            return value;
          }
          let value = new Probe$Closure1_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const c = new C;
          c.set_N(x >= 0 ? x : null);
          reference.get().c = c;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ElementDec() => Check(
        """
        public static int Run(int x)
        {
            int? [] items = [x < 0 ? null : x, x == 0 ? null : 2];
            int? Next() => --items[0];
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { CreateArray, GetArrayElementReference, TagArray } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          items = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.items = $source.items;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const reference = GetArrayElementReference(arg0.get().items, 0, false);
            const value2 = reference.get();
            const value = (value2 ?? null) === null ? null : value2 - 1 | 0;
            reference.set(value);
            return value;
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const array = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          array[0] = x >= 0 ? x : null;
          array[1] = x ? 2 : null;
          reference.get().items = array;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FieldDec() => Check(
        """
        static int? m;

        static int? n;

        public static int Run(int x)
        {
            m = x < 0 ? null : x;
            n = x == 0 ? null : 2;
            int? Next() => --m;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        let m = null;
        let n = null;

        export function Run(x) {
          x |= 0;
          function Next() {
            const m2 = m;
            const result = (m2 ?? null) === null ? null : m2 - 1 | 0;
            m = result;
            return result;
          }
          m = x >= 0 ? x : null;
          n = x ? 2 : null;
          return (Next() ?? 17) * 11 + (Next() ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleDec() => Check(
        """
        public static int Run(int x)
        {
            (int? m, int? n) t = (x < 0 ? null : x, x == 0 ? null : 2);
            int? Next() => --t.m;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, StoreStructField } from "./bcl/RuntimeModule.js";
        import { TupleAddress, TupleCreate } from "./bcl/ValueTupleModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          t = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [null, null]);
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.t = Clone($source.t, $c.t);
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const reference = TupleAddress(arg0.get().t, 1, 0);
            const value2 = reference.get();
            const value = (value2 ?? null) === null ? null : value2 - 1 | 0;
            reference.set(value);
            return value;
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const value2 = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [x >= 0 ? x : null, x ? 2 : null]);
          StoreStructField(reference.get(), "t", value2);
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalNegate() => Check(
        """
        public static int Run(int x)
        {
            int? m = x < 0 ? null : x;
            int? n = x == 0 ? null : 2;
            int? Next() => -m;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          m = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.m = $source.m;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const m = arg0.get().m;
            return (m ?? null) === null ? null : -m | 0;
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result = x >= 0 ? x : null;
          reference.get().m = result;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyNegate() => Check(
        """
        class C
        {
            public int? N { get; set; }
        }

        public static int Run(int x)
        {
            var c = new C
            {
                N = x < 0 ? null : x
            };
            int? n = x == 0 ? null : 2;
            int? Next() => -c.N;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.ValueType", "System.Object"], Probe$Closure1_0.prototype, Probe$Closure1_0.$copy);
          }
          c = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure1_0;
            $c.c = $source.c;
            return $c;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          $backing$N = null;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const n = EnsureNotNull(arg0.get().c).get_N();
            return (n ?? null) === null ? null : -n | 0;
          }
          let value = new Probe$Closure1_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const c = new C;
          c.set_N(x >= 0 ? x : null);
          reference.get().c = c;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ElementNegate() => Check(
        """
        public static int Run(int x)
        {
            int? [] items = [x < 0 ? null : x, x == 0 ? null : 2];
            int? Next() => -items[0];
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { CreateArray, GetArrayElement, TagArray } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          items = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.items = $source.items;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const value = GetArrayElement(arg0.get().items, 0, false);
            return (value ?? null) === null ? null : -value | 0;
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const array = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          array[0] = x >= 0 ? x : null;
          array[1] = x ? 2 : null;
          reference.get().items = array;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FieldNegate() => Check(
        """
        static int? m;

        static int? n;

        public static int Run(int x)
        {
            m = x < 0 ? null : x;
            n = x == 0 ? null : 2;
            int? Next() => -m;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        let m = null;
        let n = null;

        export function Run(x) {
          x |= 0;
          function Next() {
            const m2 = m;
            return (m2 ?? null) === null ? null : -m2 | 0;
          }
          m = x >= 0 ? x : null;
          n = x ? 2 : null;
          return (Next() ?? 17) * 11 + (Next() ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleNegate() => Check(
        """
        public static int Run(int x)
        {
            (int? m, int? n) t = (x < 0 ? null : x, x == 0 ? null : 2);
            int? Next() => -t.m;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, StoreStructField } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          t = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [null, null]);
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.t = Clone($source.t, $c.t);
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const value = TupleGet(arg0.get().t, 1);
            return (value ?? null) === null ? null : -value | 0;
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const value2 = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [x >= 0 ? x : null, x ? 2 : null]);
          StoreStructField(reference.get(), "t", value2);
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalComplement() => Check(
        """
        public static int Run(int x)
        {
            int? m = x < 0 ? null : x;
            int? n = x == 0 ? null : 2;
            int? Next() => ~m;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          m = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.m = $source.m;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const m = arg0.get().m;
            return (m ?? null) === null ? null : ~m;
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result = x >= 0 ? x : null;
          reference.get().m = result;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyComplement() => Check(
        """
        class C
        {
            public int? N { get; set; }
        }

        public static int Run(int x)
        {
            var c = new C
            {
                N = x < 0 ? null : x
            };
            int? n = x == 0 ? null : 2;
            int? Next() => ~c.N;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.ValueType", "System.Object"], Probe$Closure1_0.prototype, Probe$Closure1_0.$copy);
          }
          c = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure1_0;
            $c.c = $source.c;
            return $c;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          $backing$N = null;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const n = EnsureNotNull(arg0.get().c).get_N();
            return (n ?? null) === null ? null : ~n;
          }
          let value = new Probe$Closure1_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const c = new C;
          c.set_N(x >= 0 ? x : null);
          reference.get().c = c;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ElementComplement() => Check(
        """
        public static int Run(int x)
        {
            int? [] items = [x < 0 ? null : x, x == 0 ? null : 2];
            int? Next() => ~items[0];
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { CreateArray, GetArrayElement, TagArray } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          items = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.items = $source.items;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const value = GetArrayElement(arg0.get().items, 0, false);
            return (value ?? null) === null ? null : ~value;
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const array = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          array[0] = x >= 0 ? x : null;
          array[1] = x ? 2 : null;
          reference.get().items = array;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FieldComplement() => Check(
        """
        static int? m;

        static int? n;

        public static int Run(int x)
        {
            m = x < 0 ? null : x;
            n = x == 0 ? null : 2;
            int? Next() => ~m;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        let m = null;
        let n = null;

        export function Run(x) {
          x |= 0;
          function Next() {
            const m2 = m;
            return (m2 ?? null) === null ? null : ~m2;
          }
          m = x >= 0 ? x : null;
          n = x ? 2 : null;
          return (Next() ?? 17) * 11 + (Next() ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleComplement() => Check(
        """
        public static int Run(int x)
        {
            (int? m, int? n) t = (x < 0 ? null : x, x == 0 ? null : 2);
            int? Next() => ~t.m;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, StoreStructField } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          t = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [null, null]);
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.t = Clone($source.t, $c.t);
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const value = TupleGet(arg0.get().t, 1);
            return (value ?? null) === null ? null : ~value;
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const value2 = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [x >= 0 ? x : null, x ? 2 : null]);
          StoreStructField(reference.get(), "t", value2);
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalChoice() => Check(
        """
        public static int Run(int x)
        {
            int? m = x < 0 ? null : x;
            int? n = x == 0 ? null : 2;
            int? Next() => x > 0 ? m : n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          m = null;
          n = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.m = $source.m;
            $c.n = $source.n;
            $c.x = $source.x;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            return (arg0.get().x | 0) <= 0 ? arg0.get().n : arg0.get().m;
          }
          let value = new Probe$Closure0_0;
          value.x = x;
          const reference2 = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result = (value.x | 0) >= 0 ? value.x : null;
          reference2.get().m = result;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result2 = value.x ? 2 : null;
          reference.get().n = result2;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyChoice() => Check(
        """
        class C
        {
            public int? N { get; set; }
        }

        public static int Run(int x)
        {
            var c = new C
            {
                N = x < 0 ? null : x
            };
            int? n = x == 0 ? null : 2;
            int? Next() => x > 0 ? c.N : n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.ValueType", "System.Object"], Probe$Closure1_0.prototype, Probe$Closure1_0.$copy);
          }
          c = null;
          n = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure1_0;
            $c.c = $source.c;
            $c.n = $source.n;
            $c.x = $source.x;
            return $c;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          $backing$N = null;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            return (arg0.get().x | 0) <= 0 ? arg0.get().n : EnsureNotNull(arg0.get().c).get_N();
          }
          let value = new Probe$Closure1_0;
          value.x = x;
          const reference2 = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const c = new C;
          const result = (value.x | 0) >= 0 ? value.x : null;
          c.set_N(result);
          reference2.get().c = c;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result2 = value.x ? 2 : null;
          reference.get().n = result2;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ElementChoice() => Check(
        """
        public static int Run(int x)
        {
            int? [] items = [x < 0 ? null : x, x == 0 ? null : 2];
            int? Next() => x > 0 ? items[0] : items[1];
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { CreateArray, GetArrayElement, TagArray } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          items = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.items = $source.items;
            $c.x = $source.x;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            return (arg0.get().x | 0) <= 0 ? GetArrayElement(arg0.get().items, 1, false) : GetArrayElement(arg0.get().items, 0, false);
          }
          let value = new Probe$Closure0_0;
          value.x = x;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const array = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          array[0] = (value.x | 0) >= 0 ? value.x : null;
          array[1] = value.x ? 2 : null;
          reference.get().items = array;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FieldChoice() => Check(
        """
        static int? m;

        static int? n;

        public static int Run(int x)
        {
            m = x < 0 ? null : x;
            n = x == 0 ? null : 2;
            int? Next() => x > 0 ? m : n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure2_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass2_0", "System.ValueType", "System.Object"], Probe$Closure2_0.prototype, Probe$Closure2_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure2_0;
            $c.x = $source.x;
            return $c;
          }
        }

        let m = null;
        let n = null;

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            return (arg0.get().x | 0) <= 0 ? n : m;
          }
          let value = new Probe$Closure2_0;
          value.x = x;
          m = (value.x | 0) >= 0 ? value.x : null;
          n = value.x ? 2 : null;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleChoice() => Check(
        """
        public static int Run(int x)
        {
            (int? m, int? n) t = (x < 0 ? null : x, x == 0 ? null : 2);
            int? Next() => x > 0 ? t.m : t.n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, StoreStructField } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          t = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [null, null]);
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.t = Clone($source.t, $c.t);
            $c.x = $source.x;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            return (arg0.get().x | 0) <= 0 ? TupleGet(arg0.get().t, 2) : TupleGet(arg0.get().t, 1);
          }
          let value = new Probe$Closure0_0;
          value.x = x;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const value2 = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [(value.x | 0) >= 0 ? value.x : null, value.x ? 2 : null]);
          StoreStructField(reference.get(), "t", value2);
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalCast() => Check(
        """
        public static int Run(int x)
        {
            int? m = x < 0 ? null : x;
            int? n = x == 0 ? null : 2;
            int? Next() => (short? )m;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          m = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.m = $source.m;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const m = arg0.get().m;
            return (m ?? null) === null ? null : m << 16 >> 16;
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result = x >= 0 ? x : null;
          reference.get().m = result;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyCast() => Check(
        """
        class C
        {
            public int? N { get; set; }
        }

        public static int Run(int x)
        {
            var c = new C
            {
                N = x < 0 ? null : x
            };
            int? n = x == 0 ? null : 2;
            int? Next() => (short? )c.N;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.ValueType", "System.Object"], Probe$Closure1_0.prototype, Probe$Closure1_0.$copy);
          }
          c = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure1_0;
            $c.c = $source.c;
            return $c;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          $backing$N = null;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const n = EnsureNotNull(arg0.get().c).get_N();
            return (n ?? null) === null ? null : n << 16 >> 16;
          }
          let value = new Probe$Closure1_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const c = new C;
          c.set_N(x >= 0 ? x : null);
          reference.get().c = c;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ElementCast() => Check(
        """
        public static int Run(int x)
        {
            int? [] items = [x < 0 ? null : x, x == 0 ? null : 2];
            int? Next() => (short? )items[0];
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { CreateArray, GetArrayElement, TagArray } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          items = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.items = $source.items;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const value = GetArrayElement(arg0.get().items, 0, false);
            return (value ?? null) === null ? null : value << 16 >> 16;
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const array = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          array[0] = x >= 0 ? x : null;
          array[1] = x ? 2 : null;
          reference.get().items = array;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FieldCast() => Check(
        """
        static int? m;

        static int? n;

        public static int Run(int x)
        {
            m = x < 0 ? null : x;
            n = x == 0 ? null : 2;
            int? Next() => (short? )m;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        let m = null;
        let n = null;

        export function Run(x) {
          x |= 0;
          function Next() {
            const m2 = m;
            return (m2 ?? null) === null ? null : m2 << 16 >> 16;
          }
          m = x >= 0 ? x : null;
          n = x ? 2 : null;
          return (Next() ?? 17) * 11 + (Next() ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleCast() => Check(
        """
        public static int Run(int x)
        {
            (int? m, int? n) t = (x < 0 ? null : x, x == 0 ? null : 2);
            int? Next() => (short? )t.m;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, StoreStructField } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          t = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [null, null]);
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.t = Clone($source.t, $c.t);
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const value = TupleGet(arg0.get().t, 1);
            return (value ?? null) === null ? null : value << 16 >> 16;
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const value2 = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [x >= 0 ? x : null, x ? 2 : null]);
          StoreStructField(reference.get(), "t", value2);
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalChained() => Check(
        """
        public static int Run(int x)
        {
            int? m = x < 0 ? null : x;
            int? n = x == 0 ? null : 2;
            int? Next() => m + n * 2;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          m = null;
          n = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.m = $source.m;
            $c.n = $source.n;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const m = arg0.get().m;
            const n = arg0.get().n;
            const value = (n ?? null) === null ? null : n * 2 | 0;
            return (m ?? null) === null || value === null ? null : m + value | 0;
          }
          let value = new Probe$Closure0_0;
          const reference2 = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result = x >= 0 ? x : null;
          reference2.get().m = result;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result2 = x ? 2 : null;
          reference.get().n = result2;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyChained() => Check(
        """
        class C
        {
            public int? N { get; set; }
        }

        public static int Run(int x)
        {
            var c = new C
            {
                N = x < 0 ? null : x
            };
            int? n = x == 0 ? null : 2;
            int? Next() => c.N + n * 2;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.ValueType", "System.Object"], Probe$Closure1_0.prototype, Probe$Closure1_0.$copy);
          }
          c = null;
          n = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure1_0;
            $c.c = $source.c;
            $c.n = $source.n;
            return $c;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          $backing$N = null;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const n = EnsureNotNull(arg0.get().c).get_N();
            const n2 = arg0.get().n;
            const value = (n2 ?? null) === null ? null : n2 * 2 | 0;
            return (n ?? null) === null || value === null ? null : n + value | 0;
          }
          let value = new Probe$Closure1_0;
          const reference2 = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const c = new C;
          c.set_N(x >= 0 ? x : null);
          reference2.get().c = c;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result = x ? 2 : null;
          reference.get().n = result;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ElementChained() => Check(
        """
        public static int Run(int x)
        {
            int? [] items = [x < 0 ? null : x, x == 0 ? null : 2];
            int? Next() => items[0] + items[1] * 2;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { CreateArray, GetArrayElement, TagArray } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          items = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.items = $source.items;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const value = GetArrayElement(arg0.get().items, 0, false);
            const value3 = GetArrayElement(arg0.get().items, 1, false);
            const value2 = (value3 ?? null) === null ? null : value3 * 2 | 0;
            return (value ?? null) === null || value2 === null ? null : value + value2 | 0;
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const array = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          array[0] = x >= 0 ? x : null;
          array[1] = x ? 2 : null;
          reference.get().items = array;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FieldChained() => Check(
        """
        static int? m;

        static int? n;

        public static int Run(int x)
        {
            m = x < 0 ? null : x;
            n = x == 0 ? null : 2;
            int? Next() => m + n * 2;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        let m = null;
        let n = null;

        export function Run(x) {
          x |= 0;
          function Next() {
            const m2 = m;
            const n2 = n;
            const value = (n2 ?? null) === null ? null : n2 * 2 | 0;
            return (m2 ?? null) === null || value === null ? null : m2 + value | 0;
          }
          m = x >= 0 ? x : null;
          n = x ? 2 : null;
          return (Next() ?? 17) * 11 + (Next() ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleChained() => Check(
        """
        public static int Run(int x)
        {
            (int? m, int? n) t = (x < 0 ? null : x, x == 0 ? null : 2);
            int? Next() => t.m + t.n * 2;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, StoreStructField } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          t = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [null, null]);
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.t = Clone($source.t, $c.t);
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const value = TupleGet(arg0.get().t, 1);
            const value3 = TupleGet(arg0.get().t, 2);
            const value2 = (value3 ?? null) === null ? null : value3 * 2 | 0;
            return (value ?? null) === null || value2 === null ? null : value + value2 | 0;
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const value2 = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [x >= 0 ? x : null, x ? 2 : null]);
          StoreStructField(reference.get(), "t", value2);
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalUpdate() => Check(
        """
        public static int Run(int x)
        {
            int? m = x < 0 ? null : x;
            int? n = x == 0 ? null : 2;
            int? Next() => m += n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          m = null;
          n = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.m = $source.m;
            $c.n = $source.n;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const reference = arg0;
            const m = arg0.get().m;
            const n = arg0.get().n;
            const result = (m ?? null) === null || (n ?? null) === null ? null : m + n | 0;
            reference.get().m = result;
            return result;
          }
          let value = new Probe$Closure0_0;
          const reference2 = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result = x >= 0 ? x : null;
          reference2.get().m = result;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result2 = x ? 2 : null;
          reference.get().n = result2;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyUpdate() => Check(
        """
        class C
        {
            public int? N { get; set; }
        }

        public static int Run(int x)
        {
            var c = new C
            {
                N = x < 0 ? null : x
            };
            int? n = x == 0 ? null : 2;
            int? Next() => c.N += n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.ValueType", "System.Object"], Probe$Closure1_0.prototype, Probe$Closure1_0.$copy);
          }
          c = null;
          n = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure1_0;
            $c.c = $source.c;
            $c.n = $source.n;
            return $c;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          $backing$N = null;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const c = arg0.get().c;
            const n = EnsureNotNull(c).get_N();
            const n2 = arg0.get().n;
            const result = (n ?? null) === null || (n2 ?? null) === null ? null : n + n2 | 0;
            EnsureNotNull(c).set_N(result);
            return result;
          }
          let value = new Probe$Closure1_0;
          const reference2 = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const c = new C;
          c.set_N(x >= 0 ? x : null);
          reference2.get().c = c;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result = x ? 2 : null;
          reference.get().n = result;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ElementUpdate() => Check(
        """
        public static int Run(int x)
        {
            int? [] items = [x < 0 ? null : x, x == 0 ? null : 2];
            int? Next() => items[0] += items[1];
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { CreateArray, GetArrayElement, GetArrayElementReference, TagArray } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          items = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.items = $source.items;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const reference = GetArrayElementReference(arg0.get().items, 0, false);
            const value = reference.get();
            const value2 = GetArrayElement(arg0.get().items, 1, false);
            const result = (value ?? null) === null || (value2 ?? null) === null ? null : value + value2 | 0;
            reference.set(result);
            return result;
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const array = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          array[0] = x >= 0 ? x : null;
          array[1] = x ? 2 : null;
          reference.get().items = array;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FieldUpdate() => Check(
        """
        static int? m;

        static int? n;

        public static int Run(int x)
        {
            m = x < 0 ? null : x;
            n = x == 0 ? null : 2;
            int? Next() => m += n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        let m = null;
        let n = null;

        export function Run(x) {
          x |= 0;
          function Next() {
            const m2 = m;
            const n2 = n;
            const result = (m2 ?? null) === null || (n2 ?? null) === null ? null : m2 + n2 | 0;
            m = result;
            return result;
          }
          m = x >= 0 ? x : null;
          n = x ? 2 : null;
          return (Next() ?? 17) * 11 + (Next() ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleUpdate() => Check(
        """
        public static int Run(int x)
        {
            (int? m, int? n) t = (x < 0 ? null : x, x == 0 ? null : 2);
            int? Next() => t.m += t.n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, StoreStructField } from "./bcl/RuntimeModule.js";
        import { TupleAddress, TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          t = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [null, null]);
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.t = Clone($source.t, $c.t);
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const reference = TupleAddress(arg0.get().t, 1, 0);
            const value = reference.get();
            const value2 = TupleGet(arg0.get().t, 2);
            const result = (value ?? null) === null || (value2 ?? null) === null ? null : value + value2 | 0;
            reference.set(result);
            return result;
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const value2 = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [x >= 0 ? x : null, x ? 2 : null]);
          StoreStructField(reference.get(), "t", value2);
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalSnapshot() => Check(
        """
        public static int Run(int x)
        {
            int? m = x < 0 ? null : x;
            int? n = x == 0 ? null : 2;
            int? Next() => m + (m = n);
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          m = null;
          n = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.m = $source.m;
            $c.n = $source.n;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const m = arg0.get().m;
            const n = arg0.get().n;
            arg0.get().m = n;
            return (m ?? null) === null || (n ?? null) === null ? null : m + n | 0;
          }
          let value = new Probe$Closure0_0;
          const reference2 = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result = x >= 0 ? x : null;
          reference2.get().m = result;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result2 = x ? 2 : null;
          reference.get().n = result2;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertySnapshot() => Check(
        """
        class C
        {
            public int? N { get; set; }
        }

        public static int Run(int x)
        {
            var c = new C
            {
                N = x < 0 ? null : x
            };
            int? n = x == 0 ? null : 2;
            int? Next() => c.N + (c.N = n);
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.ValueType", "System.Object"], Probe$Closure1_0.prototype, Probe$Closure1_0.$copy);
          }
          c = null;
          n = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure1_0;
            $c.c = $source.c;
            $c.n = $source.n;
            return $c;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          $backing$N = null;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const n = EnsureNotNull(arg0.get().c).get_N();
            const c = arg0.get().c;
            const n2 = arg0.get().n;
            EnsureNotNull(c).set_N(n2);
            return (n ?? null) === null || (n2 ?? null) === null ? null : n + n2 | 0;
          }
          let value = new Probe$Closure1_0;
          const reference2 = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const c = new C;
          c.set_N(x >= 0 ? x : null);
          reference2.get().c = c;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result = x ? 2 : null;
          reference.get().n = result;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ElementSnapshot() => Check(
        """
        public static int Run(int x)
        {
            int? [] items = [x < 0 ? null : x, x == 0 ? null : 2];
            int? Next() => items[0] + (items[0] = items[1]);
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement, TagArray } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          items = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.items = $source.items;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const value = GetArrayElement(arg0.get().items, 0, false);
            const items = arg0.get().items;
            const value2 = GetArrayElement(arg0.get().items, 1, false);
            SetArrayElement(items, 0, value2, false);
            return (value ?? null) === null || (value2 ?? null) === null ? null : value + value2 | 0;
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const array = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          array[0] = x >= 0 ? x : null;
          array[1] = x ? 2 : null;
          reference.get().items = array;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FieldSnapshot() => Check(
        """
        static int? m;

        static int? n;

        public static int Run(int x)
        {
            m = x < 0 ? null : x;
            n = x == 0 ? null : 2;
            int? Next() => m + (m = n);
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        let m = null;
        let n = null;

        export function Run(x) {
          x |= 0;
          function Next() {
            const m2 = m;
            const n2 = n;
            m = n2;
            return (m2 ?? null) === null || (n2 ?? null) === null ? null : m2 + n2 | 0;
          }
          m = x >= 0 ? x : null;
          n = x ? 2 : null;
          return (Next() ?? 17) * 11 + (Next() ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleSnapshot() => Check(
        """
        public static int Run(int x)
        {
            (int? m, int? n) t = (x < 0 ? null : x, x == 0 ? null : 2);
            int? Next() => t.m + (t.m = t.n);
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, StoreStructField } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet, TupleSet } from "./bcl/ValueTupleModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          t = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [null, null]);
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.t = Clone($source.t, $c.t);
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const value = TupleGet(arg0.get().t, 1);
            const t = arg0.get().t;
            const value2 = TupleGet(arg0.get().t, 2);
            TupleSet(t, 1, value2, 0);
            return (value ?? null) === null || (value2 ?? null) === null ? null : value + value2 | 0;
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const value2 = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [x >= 0 ? x : null, x ? 2 : null]);
          StoreStructField(reference.get(), "t", value2);
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalPostfix() => Check(
        """
        public static int Run(int x)
        {
            int? m = x < 0 ? null : x;
            int? n = x == 0 ? null : 2;
            int? Next() => m++ + n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          m = null;
          n = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.m = $source.m;
            $c.n = $source.n;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const m = arg0.get().m;
            const reference = arg0;
            const result = (m ?? null) === null ? null : m + 1 | 0;
            reference.get().m = result;
            const n = arg0.get().n;
            return (m ?? null) === null || (n ?? null) === null ? null : m + n | 0;
          }
          let value = new Probe$Closure0_0;
          const reference2 = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result = x >= 0 ? x : null;
          reference2.get().m = result;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result2 = x ? 2 : null;
          reference.get().n = result2;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyPostfix() => Check(
        """
        class C
        {
            public int? N { get; set; }
        }

        public static int Run(int x)
        {
            var c = new C
            {
                N = x < 0 ? null : x
            };
            int? n = x == 0 ? null : 2;
            int? Next() => c.N++ + n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.ValueType", "System.Object"], Probe$Closure1_0.prototype, Probe$Closure1_0.$copy);
          }
          c = null;
          n = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure1_0;
            $c.c = $source.c;
            $c.n = $source.n;
            return $c;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          $backing$N = null;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const c = arg0.get().c;
            const n2 = EnsureNotNull(c).get_N();
            EnsureNotNull(c).set_N((n2 ?? null) === null ? null : n2 + 1 | 0);
            const n = arg0.get().n;
            return (n2 ?? null) === null || (n ?? null) === null ? null : n2 + n | 0;
          }
          let value = new Probe$Closure1_0;
          const reference2 = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const c = new C;
          c.set_N(x >= 0 ? x : null);
          reference2.get().c = c;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result = x ? 2 : null;
          reference.get().n = result;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ElementPostfix() => Check(
        """
        public static int Run(int x)
        {
            int? [] items = [x < 0 ? null : x, x == 0 ? null : 2];
            int? Next() => items[0]++ + items[1];
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { CreateArray, GetArrayElement, GetArrayElementReference, TagArray } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          items = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.items = $source.items;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const reference = GetArrayElementReference(arg0.get().items, 0, false);
            const value2 = reference.get();
            const result = (value2 ?? null) === null ? null : value2 + 1 | 0;
            reference.set(result);
            const value = GetArrayElement(arg0.get().items, 1, false);
            return (value2 ?? null) === null || (value ?? null) === null ? null : value2 + value | 0;
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const array = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          array[0] = x >= 0 ? x : null;
          array[1] = x ? 2 : null;
          reference.get().items = array;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FieldPostfix() => Check(
        """
        static int? m;

        static int? n;

        public static int Run(int x)
        {
            m = x < 0 ? null : x;
            n = x == 0 ? null : 2;
            int? Next() => m++ + n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        let m = null;
        let n = null;

        export function Run(x) {
          x |= 0;
          function Next() {
            const m2 = m;
            m = (m2 ?? null) === null ? null : m2 + 1 | 0;
            const n2 = n;
            return (m2 ?? null) === null || (n2 ?? null) === null ? null : m2 + n2 | 0;
          }
          m = x >= 0 ? x : null;
          n = x ? 2 : null;
          return (Next() ?? 17) * 11 + (Next() ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TuplePostfix() => Check(
        """
        public static int Run(int x)
        {
            (int? m, int? n) t = (x < 0 ? null : x, x == 0 ? null : 2);
            int? Next() => t.m++ + t.n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, StoreStructField } from "./bcl/RuntimeModule.js";
        import { TupleAddress, TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          t = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [null, null]);
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.t = Clone($source.t, $c.t);
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const reference = TupleAddress(arg0.get().t, 1, 0);
            const value2 = reference.get();
            const result = (value2 ?? null) === null ? null : value2 + 1 | 0;
            reference.set(result);
            const value = TupleGet(arg0.get().t, 2);
            return (value2 ?? null) === null || (value ?? null) === null ? null : value2 + value | 0;
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const value2 = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [x >= 0 ? x : null, x ? 2 : null]);
          StoreStructField(reference.get(), "t", value2);
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalDefault() => Check(
        """
        public static int Run(int x)
        {
            int? m = x < 0 ? null : x;
            int? n = x == 0 ? null : 2;
            int? Next() => m.GetValueOrDefault() + n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          m = null;
          n = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.m = $source.m;
            $c.n = $source.n;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const value = arg0.get().m ?? 0;
            const n = arg0.get().n;
            return (n ?? null) === null ? null : value + n | 0;
          }
          let value = new Probe$Closure0_0;
          const reference2 = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result = x >= 0 ? x : null;
          reference2.get().m = result;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result2 = x ? 2 : null;
          reference.get().n = result2;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyDefault() => Check(
        """
        class C
        {
            public int? N { get; set; }
        }

        public static int Run(int x)
        {
            var c = new C
            {
                N = x < 0 ? null : x
            };
            int? n = x == 0 ? null : 2;
            int? Next() => c.N.GetValueOrDefault() + n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.ValueType", "System.Object"], Probe$Closure1_0.prototype, Probe$Closure1_0.$copy);
          }
          c = null;
          n = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure1_0;
            $c.c = $source.c;
            $c.n = $source.n;
            return $c;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          $backing$N = null;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const value = EnsureNotNull(arg0.get().c).get_N() ?? 0;
            const n = arg0.get().n;
            return (n ?? null) === null ? null : value + n | 0;
          }
          let value = new Probe$Closure1_0;
          const reference2 = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const c = new C;
          c.set_N(x >= 0 ? x : null);
          reference2.get().c = c;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result = x ? 2 : null;
          reference.get().n = result;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ElementDefault() => Check(
        """
        public static int Run(int x)
        {
            int? [] items = [x < 0 ? null : x, x == 0 ? null : 2];
            int? Next() => items[0].GetValueOrDefault() + items[1];
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { CreateArray, GetArrayElement, TagArray } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          items = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.items = $source.items;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const value = GetArrayElement(arg0.get().items, 0, false) ?? 0;
            const value2 = GetArrayElement(arg0.get().items, 1, false);
            return (value2 ?? null) === null ? null : value + value2 | 0;
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const array = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          array[0] = x >= 0 ? x : null;
          array[1] = x ? 2 : null;
          reference.get().items = array;
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FieldDefault() => Check(
        """
        static int? m;

        static int? n;

        public static int Run(int x)
        {
            m = x < 0 ? null : x;
            n = x == 0 ? null : 2;
            int? Next() => m.GetValueOrDefault() + n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        let m = null;
        let n = null;

        export function Run(x) {
          x |= 0;
          function Next() {
            const value = m ?? 0;
            const n2 = n;
            return (n2 ?? null) === null ? null : value + n2 | 0;
          }
          m = x >= 0 ? x : null;
          n = x ? 2 : null;
          return (Next() ?? 17) * 11 + (Next() ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleDefault() => Check(
        """
        public static int Run(int x)
        {
            (int? m, int? n) t = (x < 0 ? null : x, x == 0 ? null : 2);
            int? Next() => t.m.GetValueOrDefault() + t.n;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, StoreStructField } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          t = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [null, null]);
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.t = Clone($source.t, $c.t);
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          function Next(arg0) {
            const value = TupleGet(arg0.get().t, 1) ?? 0;
            const value2 = TupleGet(arg0.get().t, 2);
            return (value2 ?? null) === null ? null : value + value2 | 0;
          }
          let value = new Probe$Closure0_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const value2 = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [x >= 0 ? x : null, x ? 2 : null]);
          StoreStructField(reference.get(), "t", value2);
          return (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 17) * 11 + (Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
