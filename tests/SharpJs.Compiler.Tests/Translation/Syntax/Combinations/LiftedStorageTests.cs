using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class LiftedStorageTests : SyntaxTest
{
    [Fact]
    public Task LocalSum() => Check(
        """
        public static int Run(int x)
        {
            int? m = x < 0 ? null : x;
            int? n = x == 0 ? null : 2;
            int? v = m + n;
            return (v ?? 17) * 11 + (m ?? 7);
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          const value = merged;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          result = value;
          let value2 = merged2;
          return Math.imul(((result ?? null) !== null & (value2 ?? null) !== null ? (result ?? 0) + (value2 ?? 0) | 0 : null) ?? 17, 11) + (value ?? 7) | 0;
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
            int? v = c.N + n;
            return (v ?? 17) * 11 + (c.N ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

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
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          const c = C.$new();
          const value3 = c;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          value3.set_N(merged);
          const value = c;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          result = value.get_N();
          let result2 = merged2;
          const value2 = Math.imul(((result ?? null) !== null & (result2 ?? null) !== null ? (result ?? 0) + (result2 ?? 0) | 0 : null) ?? 17, 11);
          result2 = value.get_N();
          return value2 + (result2 ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ElementSum() => Check(
        """
        public static int Run(int x)
        {
            int? [] items = [x < 0 ? null : x, x == 0 ? null : 2];
            int? v = items[0] + items[1];
            return (v ?? 17) * 11 + (items[0] ?? 7);
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement, TagArray } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          const array2 = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          const value5 = array2;
          const value4 = 0;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          SetArrayElement(value5, value4, merged, false);
          const value3 = array2;
          const value2 = 1;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          SetArrayElement(value3, value2, merged2, false);
          const array = array2;
          result = GetArrayElement(array, 0, false);
          let value = GetArrayElement(array, 1, false);
          return Math.imul(((result ?? null) !== null & (value ?? null) !== null ? (result ?? 0) + (value ?? 0) | 0 : null) ?? 17, 11) + (GetArrayElement(array, 0, false) ?? 7) | 0;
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
            int? v = m + n;
            return (v ?? 17) * 11 + (m ?? 7);
        }
        """,
        """
        let m = null;
        let n = null;

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          m = merged;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          n = merged2;
          result = m;
          let n2 = n;
          return Math.imul(((result ?? null) !== null & (n2 ?? null) !== null ? (result ?? 0) + (n2 ?? 0) | 0 : null) ?? 17, 11) + (m ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleSum() => Check(
        """
        public static int Run(int x)
        {
            (int? m, int? n) t = (x < 0 ? null : x, x == 0 ? null : 2);
            int? v = t.m + t.n;
            return (v ?? 17) * 11 + (t.m ?? 7);
        }
        """,
        """
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let value = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [null, null]);
          let result = null;
          let merged;
          let merged2;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          const value3 = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [merged, merged2]);
          reference.set(value3);
          result = TupleGet(value, 1);
          let value2 = TupleGet(value, 2);
          return Math.imul(((result ?? null) !== null & (value2 ?? null) !== null ? (result ?? 0) + (value2 ?? 0) | 0 : null) ?? 17, 11) + (TupleGet(value, 1) ?? 7) | 0;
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
            int? v = m - n;
            return (v ?? 17) * 11 + (m ?? 7);
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          const value = merged;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          result = value;
          let value2 = merged2;
          return Math.imul(((result ?? null) !== null & (value2 ?? null) !== null ? (result ?? 0) - (value2 ?? 0) | 0 : null) ?? 17, 11) + (value ?? 7) | 0;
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
            int? v = c.N - n;
            return (v ?? 17) * 11 + (c.N ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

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
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          const c = C.$new();
          const value3 = c;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          value3.set_N(merged);
          const value = c;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          result = value.get_N();
          let result2 = merged2;
          const value2 = Math.imul(((result ?? null) !== null & (result2 ?? null) !== null ? (result ?? 0) - (result2 ?? 0) | 0 : null) ?? 17, 11);
          result2 = value.get_N();
          return value2 + (result2 ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ElementSubtract() => Check(
        """
        public static int Run(int x)
        {
            int? [] items = [x < 0 ? null : x, x == 0 ? null : 2];
            int? v = items[0] - items[1];
            return (v ?? 17) * 11 + (items[0] ?? 7);
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement, TagArray } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          const array2 = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          const value5 = array2;
          const value4 = 0;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          SetArrayElement(value5, value4, merged, false);
          const value3 = array2;
          const value2 = 1;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          SetArrayElement(value3, value2, merged2, false);
          const array = array2;
          result = GetArrayElement(array, 0, false);
          let value = GetArrayElement(array, 1, false);
          return Math.imul(((result ?? null) !== null & (value ?? null) !== null ? (result ?? 0) - (value ?? 0) | 0 : null) ?? 17, 11) + (GetArrayElement(array, 0, false) ?? 7) | 0;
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
            int? v = m - n;
            return (v ?? 17) * 11 + (m ?? 7);
        }
        """,
        """
        let m = null;
        let n = null;

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          m = merged;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          n = merged2;
          result = m;
          let n2 = n;
          return Math.imul(((result ?? null) !== null & (n2 ?? null) !== null ? (result ?? 0) - (n2 ?? 0) | 0 : null) ?? 17, 11) + (m ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleSubtract() => Check(
        """
        public static int Run(int x)
        {
            (int? m, int? n) t = (x < 0 ? null : x, x == 0 ? null : 2);
            int? v = t.m - t.n;
            return (v ?? 17) * 11 + (t.m ?? 7);
        }
        """,
        """
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let value = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [null, null]);
          let result = null;
          let merged;
          let merged2;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          const value3 = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [merged, merged2]);
          reference.set(value3);
          result = TupleGet(value, 1);
          let value2 = TupleGet(value, 2);
          return Math.imul(((result ?? null) !== null & (value2 ?? null) !== null ? (result ?? 0) - (value2 ?? 0) | 0 : null) ?? 17, 11) + (TupleGet(value, 1) ?? 7) | 0;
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
            int? v = m * n;
            return (v ?? 17) * 11 + (m ?? 7);
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          const value = merged;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          result = value;
          let value2 = merged2;
          return Math.imul(((result ?? null) !== null & (value2 ?? null) !== null ? Math.imul(result ?? 0, value2 ?? 0) : null) ?? 17, 11) + (value ?? 7) | 0;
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
            int? v = c.N * n;
            return (v ?? 17) * 11 + (c.N ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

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
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          const c = C.$new();
          const value3 = c;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          value3.set_N(merged);
          const value = c;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          result = value.get_N();
          let result2 = merged2;
          const value2 = Math.imul(((result ?? null) !== null & (result2 ?? null) !== null ? Math.imul(result ?? 0, result2 ?? 0) : null) ?? 17, 11);
          result2 = value.get_N();
          return value2 + (result2 ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ElementProduct() => Check(
        """
        public static int Run(int x)
        {
            int? [] items = [x < 0 ? null : x, x == 0 ? null : 2];
            int? v = items[0] * items[1];
            return (v ?? 17) * 11 + (items[0] ?? 7);
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement, TagArray } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          const array2 = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          const value5 = array2;
          const value4 = 0;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          SetArrayElement(value5, value4, merged, false);
          const value3 = array2;
          const value2 = 1;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          SetArrayElement(value3, value2, merged2, false);
          const array = array2;
          result = GetArrayElement(array, 0, false);
          let value = GetArrayElement(array, 1, false);
          return Math.imul(((result ?? null) !== null & (value ?? null) !== null ? Math.imul(result ?? 0, value ?? 0) : null) ?? 17, 11) + (GetArrayElement(array, 0, false) ?? 7) | 0;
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
            int? v = m * n;
            return (v ?? 17) * 11 + (m ?? 7);
        }
        """,
        """
        let m = null;
        let n = null;

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          m = merged;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          n = merged2;
          result = m;
          let n2 = n;
          return Math.imul(((result ?? null) !== null & (n2 ?? null) !== null ? Math.imul(result ?? 0, n2 ?? 0) : null) ?? 17, 11) + (m ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleProduct() => Check(
        """
        public static int Run(int x)
        {
            (int? m, int? n) t = (x < 0 ? null : x, x == 0 ? null : 2);
            int? v = t.m * t.n;
            return (v ?? 17) * 11 + (t.m ?? 7);
        }
        """,
        """
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let value = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [null, null]);
          let result = null;
          let merged;
          let merged2;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          const value3 = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [merged, merged2]);
          reference.set(value3);
          result = TupleGet(value, 1);
          let value2 = TupleGet(value, 2);
          return Math.imul(((result ?? null) !== null & (value2 ?? null) !== null ? Math.imul(result ?? 0, value2 ?? 0) : null) ?? 17, 11) + (TupleGet(value, 1) ?? 7) | 0;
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
            int? v = m / n;
            return (v ?? 17) * 11 + (m ?? 7);
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          const value = merged;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          result = value;
          let value2 = merged2;
          return Math.imul(((result ?? null) !== null & (value2 ?? null) !== null ? DivideInt32(result ?? 0, value2 ?? 0) : null) ?? 17, 11) + (value ?? 7) | 0;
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
            int? v = c.N / n;
            return (v ?? 17) * 11 + (c.N ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";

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
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          const c = C.$new();
          const value3 = c;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          value3.set_N(merged);
          const value = c;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          result = value.get_N();
          let result2 = merged2;
          const value2 = Math.imul(((result ?? null) !== null & (result2 ?? null) !== null ? DivideInt32(result ?? 0, result2 ?? 0) : null) ?? 17, 11);
          result2 = value.get_N();
          return value2 + (result2 ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ElementDivide() => Check(
        """
        public static int Run(int x)
        {
            int? [] items = [x < 0 ? null : x, x == 0 ? null : 2];
            int? v = items[0] / items[1];
            return (v ?? 17) * 11 + (items[0] ?? 7);
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement, TagArray } from "./bcl/ArrayModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          const array2 = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          const value5 = array2;
          const value4 = 0;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          SetArrayElement(value5, value4, merged, false);
          const value3 = array2;
          const value2 = 1;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          SetArrayElement(value3, value2, merged2, false);
          const array = array2;
          result = GetArrayElement(array, 0, false);
          let value = GetArrayElement(array, 1, false);
          return Math.imul(((result ?? null) !== null & (value ?? null) !== null ? DivideInt32(result ?? 0, value ?? 0) : null) ?? 17, 11) + (GetArrayElement(array, 0, false) ?? 7) | 0;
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
            int? v = m / n;
            return (v ?? 17) * 11 + (m ?? 7);
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";

        let m = null;
        let n = null;

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          m = merged;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          n = merged2;
          result = m;
          let n2 = n;
          return Math.imul(((result ?? null) !== null & (n2 ?? null) !== null ? DivideInt32(result ?? 0, n2 ?? 0) : null) ?? 17, 11) + (m ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleDivide() => Check(
        """
        public static int Run(int x)
        {
            (int? m, int? n) t = (x < 0 ? null : x, x == 0 ? null : 2);
            int? v = t.m / t.n;
            return (v ?? 17) * 11 + (t.m ?? 7);
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let value = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [null, null]);
          let result = null;
          let merged;
          let merged2;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          const value3 = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [merged, merged2]);
          reference.set(value3);
          result = TupleGet(value, 1);
          let value2 = TupleGet(value, 2);
          return Math.imul(((result ?? null) !== null & (value2 ?? null) !== null ? DivideInt32(result ?? 0, value2 ?? 0) : null) ?? 17, 11) + (TupleGet(value, 1) ?? 7) | 0;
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
            int? v = m % n;
            return (v ?? 17) * 11 + (m ?? 7);
        }
        """,
        """
        import { RemainderInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          const value = merged;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          result = value;
          let value2 = merged2;
          return Math.imul(((result ?? null) !== null & (value2 ?? null) !== null ? RemainderInt32(result ?? 0, value2 ?? 0) : null) ?? 17, 11) + (value ?? 7) | 0;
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
            int? v = c.N % n;
            return (v ?? 17) * 11 + (c.N ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";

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
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          const c = C.$new();
          const value3 = c;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          value3.set_N(merged);
          const value = c;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          result = value.get_N();
          let result2 = merged2;
          const value2 = Math.imul(((result ?? null) !== null & (result2 ?? null) !== null ? RemainderInt32(result ?? 0, result2 ?? 0) : null) ?? 17, 11);
          result2 = value.get_N();
          return value2 + (result2 ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ElementRemainder() => Check(
        """
        public static int Run(int x)
        {
            int? [] items = [x < 0 ? null : x, x == 0 ? null : 2];
            int? v = items[0] % items[1];
            return (v ?? 17) * 11 + (items[0] ?? 7);
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement, TagArray } from "./bcl/ArrayModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          const array2 = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          const value5 = array2;
          const value4 = 0;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          SetArrayElement(value5, value4, merged, false);
          const value3 = array2;
          const value2 = 1;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          SetArrayElement(value3, value2, merged2, false);
          const array = array2;
          result = GetArrayElement(array, 0, false);
          let value = GetArrayElement(array, 1, false);
          return Math.imul(((result ?? null) !== null & (value ?? null) !== null ? RemainderInt32(result ?? 0, value ?? 0) : null) ?? 17, 11) + (GetArrayElement(array, 0, false) ?? 7) | 0;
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
            int? v = m % n;
            return (v ?? 17) * 11 + (m ?? 7);
        }
        """,
        """
        import { RemainderInt32 } from "./bcl/NumericModule.js";

        let m = null;
        let n = null;

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          m = merged;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          n = merged2;
          result = m;
          let n2 = n;
          return Math.imul(((result ?? null) !== null & (n2 ?? null) !== null ? RemainderInt32(result ?? 0, n2 ?? 0) : null) ?? 17, 11) + (m ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleRemainder() => Check(
        """
        public static int Run(int x)
        {
            (int? m, int? n) t = (x < 0 ? null : x, x == 0 ? null : 2);
            int? v = t.m % t.n;
            return (v ?? 17) * 11 + (t.m ?? 7);
        }
        """,
        """
        import { RemainderInt32 } from "./bcl/NumericModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let value = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [null, null]);
          let result = null;
          let merged;
          let merged2;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          const value3 = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [merged, merged2]);
          reference.set(value3);
          result = TupleGet(value, 1);
          let value2 = TupleGet(value, 2);
          return Math.imul(((result ?? null) !== null & (value2 ?? null) !== null ? RemainderInt32(result ?? 0, value2 ?? 0) : null) ?? 17, 11) + (TupleGet(value, 1) ?? 7) | 0;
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
            int? v = m & n;
            return (v ?? 17) * 11 + (m ?? 7);
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          const value = merged;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          result = value;
          let value2 = merged2;
          return Math.imul(((result ?? null) !== null & (value2 ?? null) !== null ? (result ?? 0) & (value2 ?? 0) : null) ?? 17, 11) + (value ?? 7) | 0;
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
            int? v = c.N & n;
            return (v ?? 17) * 11 + (c.N ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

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
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          const c = C.$new();
          const value3 = c;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          value3.set_N(merged);
          const value = c;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          result = value.get_N();
          let result2 = merged2;
          const value2 = Math.imul(((result ?? null) !== null & (result2 ?? null) !== null ? (result ?? 0) & (result2 ?? 0) : null) ?? 17, 11);
          result2 = value.get_N();
          return value2 + (result2 ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ElementAnd() => Check(
        """
        public static int Run(int x)
        {
            int? [] items = [x < 0 ? null : x, x == 0 ? null : 2];
            int? v = items[0] & items[1];
            return (v ?? 17) * 11 + (items[0] ?? 7);
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement, TagArray } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          const array2 = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          const value5 = array2;
          const value4 = 0;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          SetArrayElement(value5, value4, merged, false);
          const value3 = array2;
          const value2 = 1;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          SetArrayElement(value3, value2, merged2, false);
          const array = array2;
          result = GetArrayElement(array, 0, false);
          let value = GetArrayElement(array, 1, false);
          return Math.imul(((result ?? null) !== null & (value ?? null) !== null ? (result ?? 0) & (value ?? 0) : null) ?? 17, 11) + (GetArrayElement(array, 0, false) ?? 7) | 0;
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
            int? v = m & n;
            return (v ?? 17) * 11 + (m ?? 7);
        }
        """,
        """
        let m = null;
        let n = null;

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          m = merged;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          n = merged2;
          result = m;
          let n2 = n;
          return Math.imul(((result ?? null) !== null & (n2 ?? null) !== null ? (result ?? 0) & (n2 ?? 0) : null) ?? 17, 11) + (m ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleAnd() => Check(
        """
        public static int Run(int x)
        {
            (int? m, int? n) t = (x < 0 ? null : x, x == 0 ? null : 2);
            int? v = t.m & t.n;
            return (v ?? 17) * 11 + (t.m ?? 7);
        }
        """,
        """
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let value = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [null, null]);
          let result = null;
          let merged;
          let merged2;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          const value3 = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [merged, merged2]);
          reference.set(value3);
          result = TupleGet(value, 1);
          let value2 = TupleGet(value, 2);
          return Math.imul(((result ?? null) !== null & (value2 ?? null) !== null ? (result ?? 0) & (value2 ?? 0) : null) ?? 17, 11) + (TupleGet(value, 1) ?? 7) | 0;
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
            int? v = m | n;
            return (v ?? 17) * 11 + (m ?? 7);
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          const value = merged;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          result = value;
          let value2 = merged2;
          return Math.imul(((result ?? null) !== null & (value2 ?? null) !== null ? (result ?? 0) | (value2 ?? 0) : null) ?? 17, 11) + (value ?? 7) | 0;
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
            int? v = c.N | n;
            return (v ?? 17) * 11 + (c.N ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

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
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          const c = C.$new();
          const value3 = c;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          value3.set_N(merged);
          const value = c;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          result = value.get_N();
          let result2 = merged2;
          const value2 = Math.imul(((result ?? null) !== null & (result2 ?? null) !== null ? (result ?? 0) | (result2 ?? 0) : null) ?? 17, 11);
          result2 = value.get_N();
          return value2 + (result2 ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ElementOr() => Check(
        """
        public static int Run(int x)
        {
            int? [] items = [x < 0 ? null : x, x == 0 ? null : 2];
            int? v = items[0] | items[1];
            return (v ?? 17) * 11 + (items[0] ?? 7);
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement, TagArray } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          const array2 = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          const value5 = array2;
          const value4 = 0;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          SetArrayElement(value5, value4, merged, false);
          const value3 = array2;
          const value2 = 1;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          SetArrayElement(value3, value2, merged2, false);
          const array = array2;
          result = GetArrayElement(array, 0, false);
          let value = GetArrayElement(array, 1, false);
          return Math.imul(((result ?? null) !== null & (value ?? null) !== null ? (result ?? 0) | (value ?? 0) : null) ?? 17, 11) + (GetArrayElement(array, 0, false) ?? 7) | 0;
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
            int? v = m | n;
            return (v ?? 17) * 11 + (m ?? 7);
        }
        """,
        """
        let m = null;
        let n = null;

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          m = merged;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          n = merged2;
          result = m;
          let n2 = n;
          return Math.imul(((result ?? null) !== null & (n2 ?? null) !== null ? (result ?? 0) | (n2 ?? 0) : null) ?? 17, 11) + (m ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleOr() => Check(
        """
        public static int Run(int x)
        {
            (int? m, int? n) t = (x < 0 ? null : x, x == 0 ? null : 2);
            int? v = t.m | t.n;
            return (v ?? 17) * 11 + (t.m ?? 7);
        }
        """,
        """
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let value = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [null, null]);
          let result = null;
          let merged;
          let merged2;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          const value3 = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [merged, merged2]);
          reference.set(value3);
          result = TupleGet(value, 1);
          let value2 = TupleGet(value, 2);
          return Math.imul(((result ?? null) !== null & (value2 ?? null) !== null ? (result ?? 0) | (value2 ?? 0) : null) ?? 17, 11) + (TupleGet(value, 1) ?? 7) | 0;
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
            int? v = m ^ n;
            return (v ?? 17) * 11 + (m ?? 7);
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          const value = merged;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          result = value;
          let value2 = merged2;
          return Math.imul(((result ?? null) !== null & (value2 ?? null) !== null ? (result ?? 0) ^ (value2 ?? 0) : null) ?? 17, 11) + (value ?? 7) | 0;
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
            int? v = c.N ^ n;
            return (v ?? 17) * 11 + (c.N ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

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
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          const c = C.$new();
          const value3 = c;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          value3.set_N(merged);
          const value = c;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          result = value.get_N();
          let result2 = merged2;
          const value2 = Math.imul(((result ?? null) !== null & (result2 ?? null) !== null ? (result ?? 0) ^ (result2 ?? 0) : null) ?? 17, 11);
          result2 = value.get_N();
          return value2 + (result2 ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ElementXor() => Check(
        """
        public static int Run(int x)
        {
            int? [] items = [x < 0 ? null : x, x == 0 ? null : 2];
            int? v = items[0] ^ items[1];
            return (v ?? 17) * 11 + (items[0] ?? 7);
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement, TagArray } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          const array2 = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          const value5 = array2;
          const value4 = 0;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          SetArrayElement(value5, value4, merged, false);
          const value3 = array2;
          const value2 = 1;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          SetArrayElement(value3, value2, merged2, false);
          const array = array2;
          result = GetArrayElement(array, 0, false);
          let value = GetArrayElement(array, 1, false);
          return Math.imul(((result ?? null) !== null & (value ?? null) !== null ? (result ?? 0) ^ (value ?? 0) : null) ?? 17, 11) + (GetArrayElement(array, 0, false) ?? 7) | 0;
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
            int? v = m ^ n;
            return (v ?? 17) * 11 + (m ?? 7);
        }
        """,
        """
        let m = null;
        let n = null;

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          m = merged;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          n = merged2;
          result = m;
          let n2 = n;
          return Math.imul(((result ?? null) !== null & (n2 ?? null) !== null ? (result ?? 0) ^ (n2 ?? 0) : null) ?? 17, 11) + (m ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleXor() => Check(
        """
        public static int Run(int x)
        {
            (int? m, int? n) t = (x < 0 ? null : x, x == 0 ? null : 2);
            int? v = t.m ^ t.n;
            return (v ?? 17) * 11 + (t.m ?? 7);
        }
        """,
        """
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let value = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [null, null]);
          let result = null;
          let merged;
          let merged2;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          const value3 = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [merged, merged2]);
          reference.set(value3);
          result = TupleGet(value, 1);
          let value2 = TupleGet(value, 2);
          return Math.imul(((result ?? null) !== null & (value2 ?? null) !== null ? (result ?? 0) ^ (value2 ?? 0) : null) ?? 17, 11) + (TupleGet(value, 1) ?? 7) | 0;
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
            int? v = m << n;
            return (v ?? 17) * 11 + (m ?? 7);
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          const value = merged;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          result = value;
          let value2 = merged2;
          return Math.imul(((result ?? null) !== null & (value2 ?? null) !== null ? (result ?? 0) << (value2 ?? 0) : null) ?? 17, 11) + (value ?? 7) | 0;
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
            int? v = c.N << n;
            return (v ?? 17) * 11 + (c.N ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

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
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          const c = C.$new();
          const value3 = c;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          value3.set_N(merged);
          const value = c;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          result = value.get_N();
          let result2 = merged2;
          const value2 = Math.imul(((result ?? null) !== null & (result2 ?? null) !== null ? (result ?? 0) << (result2 ?? 0) : null) ?? 17, 11);
          result2 = value.get_N();
          return value2 + (result2 ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ElementShift() => Check(
        """
        public static int Run(int x)
        {
            int? [] items = [x < 0 ? null : x, x == 0 ? null : 2];
            int? v = items[0] << items[1];
            return (v ?? 17) * 11 + (items[0] ?? 7);
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement, TagArray } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          const array2 = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          const value5 = array2;
          const value4 = 0;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          SetArrayElement(value5, value4, merged, false);
          const value3 = array2;
          const value2 = 1;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          SetArrayElement(value3, value2, merged2, false);
          const array = array2;
          result = GetArrayElement(array, 0, false);
          let value = GetArrayElement(array, 1, false);
          return Math.imul(((result ?? null) !== null & (value ?? null) !== null ? (result ?? 0) << (value ?? 0) : null) ?? 17, 11) + (GetArrayElement(array, 0, false) ?? 7) | 0;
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
            int? v = m << n;
            return (v ?? 17) * 11 + (m ?? 7);
        }
        """,
        """
        let m = null;
        let n = null;

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          m = merged;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          n = merged2;
          result = m;
          let n2 = n;
          return Math.imul(((result ?? null) !== null & (n2 ?? null) !== null ? (result ?? 0) << (n2 ?? 0) : null) ?? 17, 11) + (m ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleShift() => Check(
        """
        public static int Run(int x)
        {
            (int? m, int? n) t = (x < 0 ? null : x, x == 0 ? null : 2);
            int? v = t.m << t.n;
            return (v ?? 17) * 11 + (t.m ?? 7);
        }
        """,
        """
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let value = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [null, null]);
          let result = null;
          let merged;
          let merged2;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          const value3 = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [merged, merged2]);
          reference.set(value3);
          result = TupleGet(value, 1);
          let value2 = TupleGet(value, 2);
          return Math.imul(((result ?? null) !== null & (value2 ?? null) !== null ? (result ?? 0) << (value2 ?? 0) : null) ?? 17, 11) + (TupleGet(value, 1) ?? 7) | 0;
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
            int? v = m >> n;
            return (v ?? 17) * 11 + (m ?? 7);
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          const value = merged;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          result = value;
          let value2 = merged2;
          return Math.imul(((result ?? null) !== null & (value2 ?? null) !== null ? (result ?? 0) >> (value2 ?? 0) : null) ?? 17, 11) + (value ?? 7) | 0;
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
            int? v = c.N >> n;
            return (v ?? 17) * 11 + (c.N ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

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
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          const c = C.$new();
          const value3 = c;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          value3.set_N(merged);
          const value = c;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          result = value.get_N();
          let result2 = merged2;
          const value2 = Math.imul(((result ?? null) !== null & (result2 ?? null) !== null ? (result ?? 0) >> (result2 ?? 0) : null) ?? 17, 11);
          result2 = value.get_N();
          return value2 + (result2 ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ElementRight() => Check(
        """
        public static int Run(int x)
        {
            int? [] items = [x < 0 ? null : x, x == 0 ? null : 2];
            int? v = items[0] >> items[1];
            return (v ?? 17) * 11 + (items[0] ?? 7);
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement, TagArray } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          const array2 = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          const value5 = array2;
          const value4 = 0;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          SetArrayElement(value5, value4, merged, false);
          const value3 = array2;
          const value2 = 1;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          SetArrayElement(value3, value2, merged2, false);
          const array = array2;
          result = GetArrayElement(array, 0, false);
          let value = GetArrayElement(array, 1, false);
          return Math.imul(((result ?? null) !== null & (value ?? null) !== null ? (result ?? 0) >> (value ?? 0) : null) ?? 17, 11) + (GetArrayElement(array, 0, false) ?? 7) | 0;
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
            int? v = m >> n;
            return (v ?? 17) * 11 + (m ?? 7);
        }
        """,
        """
        let m = null;
        let n = null;

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          m = merged;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          n = merged2;
          result = m;
          let n2 = n;
          return Math.imul(((result ?? null) !== null & (n2 ?? null) !== null ? (result ?? 0) >> (n2 ?? 0) : null) ?? 17, 11) + (m ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleRight() => Check(
        """
        public static int Run(int x)
        {
            (int? m, int? n) t = (x < 0 ? null : x, x == 0 ? null : 2);
            int? v = t.m >> t.n;
            return (v ?? 17) * 11 + (t.m ?? 7);
        }
        """,
        """
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let value = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [null, null]);
          let result = null;
          let merged;
          let merged2;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          const value3 = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [merged, merged2]);
          reference.set(value3);
          result = TupleGet(value, 1);
          let value2 = TupleGet(value, 2);
          return Math.imul(((result ?? null) !== null & (value2 ?? null) !== null ? (result ?? 0) >> (value2 ?? 0) : null) ?? 17, 11) + (TupleGet(value, 1) ?? 7) | 0;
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
            int? v = m >>> n;
            return (v ?? 17) * 11 + (m ?? 7);
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          const value = merged;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          result = value;
          let value2 = merged2;
          return Math.imul(((result ?? null) !== null & (value2 ?? null) !== null ? (result ?? 0) >>> (value2 ?? 0) | 0 : null) ?? 17, 11) + (value ?? 7) | 0;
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
            int? v = c.N >>> n;
            return (v ?? 17) * 11 + (c.N ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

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
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          const c = C.$new();
          const value3 = c;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          value3.set_N(merged);
          const value = c;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          result = value.get_N();
          let result2 = merged2;
          const value2 = Math.imul(((result ?? null) !== null & (result2 ?? null) !== null ? (result ?? 0) >>> (result2 ?? 0) | 0 : null) ?? 17, 11);
          result2 = value.get_N();
          return value2 + (result2 ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ElementLogical() => Check(
        """
        public static int Run(int x)
        {
            int? [] items = [x < 0 ? null : x, x == 0 ? null : 2];
            int? v = items[0] >>> items[1];
            return (v ?? 17) * 11 + (items[0] ?? 7);
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement, TagArray } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          const array2 = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          const value5 = array2;
          const value4 = 0;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          SetArrayElement(value5, value4, merged, false);
          const value3 = array2;
          const value2 = 1;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          SetArrayElement(value3, value2, merged2, false);
          const array = array2;
          result = GetArrayElement(array, 0, false);
          let value = GetArrayElement(array, 1, false);
          return Math.imul(((result ?? null) !== null & (value ?? null) !== null ? (result ?? 0) >>> (value ?? 0) | 0 : null) ?? 17, 11) + (GetArrayElement(array, 0, false) ?? 7) | 0;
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
            int? v = m >>> n;
            return (v ?? 17) * 11 + (m ?? 7);
        }
        """,
        """
        let m = null;
        let n = null;

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          m = merged;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          n = merged2;
          result = m;
          let n2 = n;
          return Math.imul(((result ?? null) !== null & (n2 ?? null) !== null ? (result ?? 0) >>> (n2 ?? 0) | 0 : null) ?? 17, 11) + (m ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleLogical() => Check(
        """
        public static int Run(int x)
        {
            (int? m, int? n) t = (x < 0 ? null : x, x == 0 ? null : 2);
            int? v = t.m >>> t.n;
            return (v ?? 17) * 11 + (t.m ?? 7);
        }
        """,
        """
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let value = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [null, null]);
          let result = null;
          let merged;
          let merged2;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          const value3 = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [merged, merged2]);
          reference.set(value3);
          result = TupleGet(value, 1);
          let value2 = TupleGet(value, 2);
          return Math.imul(((result ?? null) !== null & (value2 ?? null) !== null ? (result ?? 0) >>> (value2 ?? 0) | 0 : null) ?? 17, 11) + (TupleGet(value, 1) ?? 7) | 0;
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
            int? v = m ?? n;
            return (v ?? 17) * 11 + (m ?? 7);
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          const value = merged;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          const value2 = merged2;
          result = value;
          return Math.imul(result ?? value2 ?? 17, 11) + (value ?? 7) | 0;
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
            int? v = c.N ?? n;
            return (v ?? 17) * 11 + (c.N ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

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
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          const c = C.$new();
          const value4 = c;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          value4.set_N(merged);
          const value = c;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          const value2 = merged2;
          result = value.get_N();
          const value3 = Math.imul(result ?? value2 ?? 17, 11);
          result = value.get_N();
          return value3 + (result ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ElementCoalesce() => Check(
        """
        public static int Run(int x)
        {
            int? [] items = [x < 0 ? null : x, x == 0 ? null : 2];
            int? v = items[0] ?? items[1];
            return (v ?? 17) * 11 + (items[0] ?? 7);
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement, TagArray } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          const array2 = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          const value4 = array2;
          const value3 = 0;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          SetArrayElement(value4, value3, merged, false);
          const value2 = array2;
          const value = 1;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          SetArrayElement(value2, value, merged2, false);
          const array = array2;
          result = GetArrayElement(array, 0, false);
          return Math.imul(result ?? GetArrayElement(array, 1, false) ?? 17, 11) + (GetArrayElement(array, 0, false) ?? 7) | 0;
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
            int? v = m ?? n;
            return (v ?? 17) * 11 + (m ?? 7);
        }
        """,
        """
        let m = null;
        let n = null;

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          m = merged;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          n = merged2;
          result = m;
          return Math.imul(result ?? n ?? 17, 11) + (m ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleCoalesce() => Check(
        """
        public static int Run(int x)
        {
            (int? m, int? n) t = (x < 0 ? null : x, x == 0 ? null : 2);
            int? v = t.m ?? t.n;
            return (v ?? 17) * 11 + (t.m ?? 7);
        }
        """,
        """
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let value = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [null, null]);
          let result = null;
          let merged;
          let merged2;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          const value2 = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [merged, merged2]);
          reference.set(value2);
          result = TupleGet(value, 1);
          return Math.imul(result ?? TupleGet(value, 2) ?? 17, 11) + (TupleGet(value, 1) ?? 7) | 0;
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
            int? v = m ??= n;
            return (v ?? 17) * 11 + (m ?? 7);
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result2 = null;
          let merged;
          let merged2;
          let merged3;
          if (x >= 0) {
            merged = x;
          } else {
            result2 = null;
            merged = result2;
          }
          let result = merged;
          if (x) {
            merged2 = 2;
          } else {
            result2 = null;
            merged2 = result2;
          }
          const value = merged2;
          result2 = result;
          if ((result2 ?? null) === null) {
            merged3 = value;
            result = merged3;
          } else {
            merged3 = result2;
          }
          return Math.imul(merged3 ?? 17, 11) + (result ?? 7) | 0;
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
            int? v = c.N ??= n;
            return (v ?? 17) * 11 + (c.N ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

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
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          let merged3;
          const c = C.$new();
          const value7 = c;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          value7.set_N(merged);
          const value = c;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          const value2 = merged2;
          const value3 = value;
          result = value3.get_N();
          if ((result ?? null) === null) {
            const value6 = value2;
            const value4 = value6;
            value3.set_N(value6);
            merged3 = value4;
          } else {
            merged3 = result;
          }
          const value5 = Math.imul(merged3 ?? 17, 11);
          result = value.get_N();
          return value5 + (result ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ElementAssign() => Check(
        """
        public static int Run(int x)
        {
            int? [] items = [x < 0 ? null : x, x == 0 ? null : 2];
            int? v = items[0] ??= items[1];
            return (v ?? 17) * 11 + (items[0] ?? 7);
        }
        """,
        """
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement, TagArray } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let result = null;
          let reference;
          let merged;
          let merged2;
          let merged3;
          const array2 = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          const value6 = array2;
          const value5 = 0;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          SetArrayElement(value6, value5, merged, false);
          const value4 = array2;
          const value3 = 1;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          SetArrayElement(value4, value3, merged2, false);
          const array = array2;
          reference = GetArrayElementReference(array, 0, false);
          result = reference.get();
          if ((result ?? null) === null) {
            const value2 = GetArrayElement(array, 1, false);
            const value = value2;
            reference.set(value2);
            merged3 = value;
          } else {
            merged3 = result;
          }
          return Math.imul(merged3 ?? 17, 11) + (GetArrayElement(array, 0, false) ?? 7) | 0;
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
            int? v = m ??= n;
            return (v ?? 17) * 11 + (m ?? 7);
        }
        """,
        """
        let m = null;
        let n = null;

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          let merged3;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          m = merged;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          n = merged2;
          result = m;
          if ((result ?? null) === null) {
            merged3 = n;
            m = merged3;
          } else {
            merged3 = result;
          }
          return Math.imul(merged3 ?? 17, 11) + (m ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleAssign() => Check(
        """
        public static int Run(int x)
        {
            (int? m, int? n) t = (x < 0 ? null : x, x == 0 ? null : 2);
            int? v = t.m ??= t.n;
            return (v ?? 17) * 11 + (t.m ?? 7);
        }
        """,
        """
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { TupleAddress, TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let value = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [null, null]);
          let result = null;
          let reference;
          let merged;
          let merged2;
          let merged3;
          const reference2 = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          const value4 = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [merged, merged2]);
          reference2.set(value4);
          reference = TupleAddress(value, 1, 0);
          result = reference.get();
          if ((result ?? null) === null) {
            const value3 = TupleGet(value, 2);
            const value2 = value3;
            reference.set(value3);
            merged3 = value2;
          } else {
            merged3 = result;
          }
          return Math.imul(merged3 ?? 17, 11) + (TupleGet(value, 1) ?? 7) | 0;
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
            int? v = m++;
            return (v ?? 17) * 11 + (m ?? 7);
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result2 = null;
          let merged;
          if (x >= 0) {
            merged = x;
          } else {
            result2 = null;
            merged = result2;
          }
          let result = merged;
          const value = result;
          result2 = value;
          result = (result2 ?? null) === null ? null : (result2 ?? 0) + 1 | 0;
          return Math.imul(value ?? 17, 11) + (result ?? 7) | 0;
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
            int? v = c.N++;
            return (v ?? 17) * 11 + (c.N ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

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
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          const c = C.$new();
          const value5 = c;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          value5.set_N(merged);
          const value = c;
          const value4 = value;
          result = value4.get_N();
          let value2 = result;
          const result2 = (value2 ?? null) === null ? null : (value2 ?? 0) + 1 | 0;
          value4.set_N(result2);
          const value3 = Math.imul(result ?? 17, 11);
          result = value.get_N();
          return value3 + (result ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ElementInc() => Check(
        """
        public static int Run(int x)
        {
            int? [] items = [x < 0 ? null : x, x == 0 ? null : 2];
            int? v = items[0]++;
            return (v ?? 17) * 11 + (items[0] ?? 7);
        }
        """,
        """
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement, TagArray } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          const array2 = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          const value5 = array2;
          const value4 = 0;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          SetArrayElement(value5, value4, merged, false);
          const value3 = array2;
          const value2 = 1;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          SetArrayElement(value3, value2, merged2, false);
          const array = array2;
          const reference = GetArrayElementReference(array, 0, false);
          result = reference.get();
          let value = result;
          const result2 = (value ?? null) === null ? null : (value ?? 0) + 1 | 0;
          reference.set(result2);
          return Math.imul(result ?? 17, 11) + (GetArrayElement(array, 0, false) ?? 7) | 0;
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
            int? v = m++;
            return (v ?? 17) * 11 + (m ?? 7);
        }
        """,
        """
        let m = null;
        let n = null;

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          m = merged;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          n = merged2;
          const m2 = m;
          result = m2;
          m = (result ?? null) === null ? null : (result ?? 0) + 1 | 0;
          return Math.imul(m2 ?? 17, 11) + (m ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleInc() => Check(
        """
        public static int Run(int x)
        {
            (int? m, int? n) t = (x < 0 ? null : x, x == 0 ? null : 2);
            int? v = t.m++;
            return (v ?? 17) * 11 + (t.m ?? 7);
        }
        """,
        """
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { TupleAddress, TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let value = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [null, null]);
          let result = null;
          let merged;
          let merged2;
          const reference2 = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          const value3 = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [merged, merged2]);
          reference2.set(value3);
          const reference = TupleAddress(value, 1, 0);
          result = reference.get();
          let value2 = result;
          const result2 = (value2 ?? null) === null ? null : (value2 ?? 0) + 1 | 0;
          reference.set(result2);
          return Math.imul(result ?? 17, 11) + (TupleGet(value, 1) ?? 7) | 0;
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
            int? v = --m;
            return (v ?? 17) * 11 + (m ?? 7);
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result2 = null;
          let merged;
          if (x >= 0) {
            merged = x;
          } else {
            result2 = null;
            merged = result2;
          }
          let result = merged;
          result2 = result;
          const result3 = (result2 ?? null) === null ? null : (result2 ?? 0) - 1 | 0;
          result = result3;
          return Math.imul(result3 ?? 17, 11) + (result ?? 7) | 0;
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
            int? v = --c.N;
            return (v ?? 17) * 11 + (c.N ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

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
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          const c = C.$new();
          const value4 = c;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          value4.set_N(merged);
          const value = c;
          const value3 = value;
          let n = value3.get_N();
          result = (n ?? null) === null ? null : (n ?? 0) - 1 | 0;
          value3.set_N(result);
          const value2 = Math.imul(result ?? 17, 11);
          result = value.get_N();
          return value2 + (result ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ElementDec() => Check(
        """
        public static int Run(int x)
        {
            int? [] items = [x < 0 ? null : x, x == 0 ? null : 2];
            int? v = --items[0];
            return (v ?? 17) * 11 + (items[0] ?? 7);
        }
        """,
        """
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement, TagArray } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          const array2 = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          const value5 = array2;
          const value4 = 0;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          SetArrayElement(value5, value4, merged, false);
          const value3 = array2;
          const value2 = 1;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          SetArrayElement(value3, value2, merged2, false);
          const array = array2;
          const reference = GetArrayElementReference(array, 0, false);
          let value = reference.get();
          result = (value ?? null) === null ? null : (value ?? 0) - 1 | 0;
          reference.set(result);
          return Math.imul(result ?? 17, 11) + (GetArrayElement(array, 0, false) ?? 7) | 0;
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
            int? v = --m;
            return (v ?? 17) * 11 + (m ?? 7);
        }
        """,
        """
        let m = null;
        let n = null;

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          m = merged;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          n = merged2;
          result = m;
          const result2 = (result ?? null) === null ? null : (result ?? 0) - 1 | 0;
          m = result2;
          return Math.imul(result2 ?? 17, 11) + (m ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleDec() => Check(
        """
        public static int Run(int x)
        {
            (int? m, int? n) t = (x < 0 ? null : x, x == 0 ? null : 2);
            int? v = --t.m;
            return (v ?? 17) * 11 + (t.m ?? 7);
        }
        """,
        """
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { TupleAddress, TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let value = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [null, null]);
          let result = null;
          let merged;
          let merged2;
          const reference2 = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          const value3 = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [merged, merged2]);
          reference2.set(value3);
          const reference = TupleAddress(value, 1, 0);
          let value2 = reference.get();
          result = (value2 ?? null) === null ? null : (value2 ?? 0) - 1 | 0;
          reference.set(result);
          return Math.imul(result ?? 17, 11) + (TupleGet(value, 1) ?? 7) | 0;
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
            int? v = -m;
            return (v ?? 17) * 11 + (m ?? 7);
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          const value = merged;
          result = value;
          return Math.imul(((result ?? null) === null ? null : -(result ?? 0) | 0) ?? 17, 11) + (value ?? 7) | 0;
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
            int? v = -c.N;
            return (v ?? 17) * 11 + (c.N ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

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
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          const c = C.$new();
          const value3 = c;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          value3.set_N(merged);
          const value = c;
          result = value.get_N();
          const value2 = Math.imul(((result ?? null) === null ? null : -(result ?? 0) | 0) ?? 17, 11);
          result = value.get_N();
          return value2 + (result ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ElementNegate() => Check(
        """
        public static int Run(int x)
        {
            int? [] items = [x < 0 ? null : x, x == 0 ? null : 2];
            int? v = -items[0];
            return (v ?? 17) * 11 + (items[0] ?? 7);
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement, TagArray } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          const array2 = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          const value4 = array2;
          const value3 = 0;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          SetArrayElement(value4, value3, merged, false);
          const value2 = array2;
          const value = 1;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          SetArrayElement(value2, value, merged2, false);
          const array = array2;
          result = GetArrayElement(array, 0, false);
          return Math.imul(((result ?? null) === null ? null : -(result ?? 0) | 0) ?? 17, 11) + (GetArrayElement(array, 0, false) ?? 7) | 0;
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
            int? v = -m;
            return (v ?? 17) * 11 + (m ?? 7);
        }
        """,
        """
        let m = null;
        let n = null;

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          m = merged;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          n = merged2;
          result = m;
          return Math.imul(((result ?? null) === null ? null : -(result ?? 0) | 0) ?? 17, 11) + (m ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleNegate() => Check(
        """
        public static int Run(int x)
        {
            (int? m, int? n) t = (x < 0 ? null : x, x == 0 ? null : 2);
            int? v = -t.m;
            return (v ?? 17) * 11 + (t.m ?? 7);
        }
        """,
        """
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let value = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [null, null]);
          let result = null;
          let merged;
          let merged2;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          const value2 = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [merged, merged2]);
          reference.set(value2);
          result = TupleGet(value, 1);
          return Math.imul(((result ?? null) === null ? null : -(result ?? 0) | 0) ?? 17, 11) + (TupleGet(value, 1) ?? 7) | 0;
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
            int? v = ~m;
            return (v ?? 17) * 11 + (m ?? 7);
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          const value = merged;
          result = value;
          return Math.imul(((result ?? null) === null ? null : ~(result ?? 0)) ?? 17, 11) + (value ?? 7) | 0;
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
            int? v = ~c.N;
            return (v ?? 17) * 11 + (c.N ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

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
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          const c = C.$new();
          const value3 = c;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          value3.set_N(merged);
          const value = c;
          result = value.get_N();
          const value2 = Math.imul(((result ?? null) === null ? null : ~(result ?? 0)) ?? 17, 11);
          result = value.get_N();
          return value2 + (result ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ElementComplement() => Check(
        """
        public static int Run(int x)
        {
            int? [] items = [x < 0 ? null : x, x == 0 ? null : 2];
            int? v = ~items[0];
            return (v ?? 17) * 11 + (items[0] ?? 7);
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement, TagArray } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          const array2 = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          const value4 = array2;
          const value3 = 0;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          SetArrayElement(value4, value3, merged, false);
          const value2 = array2;
          const value = 1;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          SetArrayElement(value2, value, merged2, false);
          const array = array2;
          result = GetArrayElement(array, 0, false);
          return Math.imul(((result ?? null) === null ? null : ~(result ?? 0)) ?? 17, 11) + (GetArrayElement(array, 0, false) ?? 7) | 0;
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
            int? v = ~m;
            return (v ?? 17) * 11 + (m ?? 7);
        }
        """,
        """
        let m = null;
        let n = null;

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          m = merged;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          n = merged2;
          result = m;
          return Math.imul(((result ?? null) === null ? null : ~(result ?? 0)) ?? 17, 11) + (m ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleComplement() => Check(
        """
        public static int Run(int x)
        {
            (int? m, int? n) t = (x < 0 ? null : x, x == 0 ? null : 2);
            int? v = ~t.m;
            return (v ?? 17) * 11 + (t.m ?? 7);
        }
        """,
        """
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let value = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [null, null]);
          let result = null;
          let merged;
          let merged2;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          const value2 = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [merged, merged2]);
          reference.set(value2);
          result = TupleGet(value, 1);
          return Math.imul(((result ?? null) === null ? null : ~(result ?? 0)) ?? 17, 11) + (TupleGet(value, 1) ?? 7) | 0;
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
            int? v = x > 0 ? m : n;
            return (v ?? 17) * 11 + (m ?? 7);
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          const value = merged;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          const value2 = merged2;
          return Math.imul((x <= 0 ? value2 : value) ?? 17, 11) + (value ?? 7) | 0;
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
            int? v = x > 0 ? c.N : n;
            return (v ?? 17) * 11 + (c.N ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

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
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          const c = C.$new();
          const value4 = c;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          value4.set_N(merged);
          const value = c;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          const value2 = merged2;
          const value3 = Math.imul((x <= 0 ? value2 : value.get_N()) ?? 17, 11);
          result = value.get_N();
          return value3 + (result ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ElementChoice() => Check(
        """
        public static int Run(int x)
        {
            int? [] items = [x < 0 ? null : x, x == 0 ? null : 2];
            int? v = x > 0 ? items[0] : items[1];
            return (v ?? 17) * 11 + (items[0] ?? 7);
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement, TagArray } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          const array2 = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          const value4 = array2;
          const value3 = 0;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          SetArrayElement(value4, value3, merged, false);
          const value2 = array2;
          const value = 1;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          SetArrayElement(value2, value, merged2, false);
          const array = array2;
          return Math.imul((x <= 0 ? GetArrayElement(array, 1, false) : GetArrayElement(array, 0, false)) ?? 17, 11) + (GetArrayElement(array, 0, false) ?? 7) | 0;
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
            int? v = x > 0 ? m : n;
            return (v ?? 17) * 11 + (m ?? 7);
        }
        """,
        """
        let m = null;
        let n = null;

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          m = merged;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          n = merged2;
          return Math.imul((x <= 0 ? n : m) ?? 17, 11) + (m ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleChoice() => Check(
        """
        public static int Run(int x)
        {
            (int? m, int? n) t = (x < 0 ? null : x, x == 0 ? null : 2);
            int? v = x > 0 ? t.m : t.n;
            return (v ?? 17) * 11 + (t.m ?? 7);
        }
        """,
        """
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let value = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [null, null]);
          let result = null;
          let merged;
          let merged2;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          const value2 = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [merged, merged2]);
          reference.set(value2);
          return Math.imul((x <= 0 ? TupleGet(value, 2) : TupleGet(value, 1)) ?? 17, 11) + (TupleGet(value, 1) ?? 7) | 0;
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
            int? v = (short? )m;
            return (v ?? 17) * 11 + (m ?? 7);
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          const value = merged;
          result = value;
          return Math.imul(((result ?? null) === null ? null : (result ?? 0) << 16 >> 16) ?? 17, 11) + (value ?? 7) | 0;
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
            int? v = (short? )c.N;
            return (v ?? 17) * 11 + (c.N ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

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
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          const c = C.$new();
          const value3 = c;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          value3.set_N(merged);
          const value = c;
          result = value.get_N();
          const value2 = Math.imul(((result ?? null) === null ? null : (result ?? 0) << 16 >> 16) ?? 17, 11);
          result = value.get_N();
          return value2 + (result ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ElementCast() => Check(
        """
        public static int Run(int x)
        {
            int? [] items = [x < 0 ? null : x, x == 0 ? null : 2];
            int? v = (short? )items[0];
            return (v ?? 17) * 11 + (items[0] ?? 7);
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement, TagArray } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          const array2 = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          const value4 = array2;
          const value3 = 0;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          SetArrayElement(value4, value3, merged, false);
          const value2 = array2;
          const value = 1;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          SetArrayElement(value2, value, merged2, false);
          const array = array2;
          result = GetArrayElement(array, 0, false);
          return Math.imul(((result ?? null) === null ? null : (result ?? 0) << 16 >> 16) ?? 17, 11) + (GetArrayElement(array, 0, false) ?? 7) | 0;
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
            int? v = (short? )m;
            return (v ?? 17) * 11 + (m ?? 7);
        }
        """,
        """
        let m = null;
        let n = null;

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          m = merged;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          n = merged2;
          result = m;
          return Math.imul(((result ?? null) === null ? null : (result ?? 0) << 16 >> 16) ?? 17, 11) + (m ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleCast() => Check(
        """
        public static int Run(int x)
        {
            (int? m, int? n) t = (x < 0 ? null : x, x == 0 ? null : 2);
            int? v = (short? )t.m;
            return (v ?? 17) * 11 + (t.m ?? 7);
        }
        """,
        """
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let value = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [null, null]);
          let result = null;
          let merged;
          let merged2;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          const value2 = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [merged, merged2]);
          reference.set(value2);
          result = TupleGet(value, 1);
          return Math.imul(((result ?? null) === null ? null : (result ?? 0) << 16 >> 16) ?? 17, 11) + (TupleGet(value, 1) ?? 7) | 0;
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
            int? v = m + n * 2;
            return (v ?? 17) * 11 + (m ?? 7);
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          let merged3;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          const value = merged;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          result = value;
          let result2 = merged2;
          let value2 = (result2 ?? null) === null ? null : Math.imul(result2 ?? 0, 2);
          if ((result ?? null) !== null & (value2 ?? null) !== null) {
            merged3 = (result ?? 0) + (value2 ?? 0) | 0;
          } else {
            result2 = null;
            merged3 = result2;
          }
          return Math.imul(merged3 ?? 17, 11) + (value ?? 7) | 0;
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
            int? v = c.N + n * 2;
            return (v ?? 17) * 11 + (c.N ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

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
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          let merged3;
          const c = C.$new();
          const value3 = c;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          value3.set_N(merged);
          const value = c;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          result = value.get_N();
          let result3 = merged2;
          let result2 = (result3 ?? null) === null ? null : Math.imul(result3 ?? 0, 2);
          if ((result ?? null) !== null & (result2 ?? null) !== null) {
            merged3 = (result ?? 0) + (result2 ?? 0) | 0;
          } else {
            result3 = null;
            merged3 = result3;
          }
          const value2 = Math.imul(merged3 ?? 17, 11);
          result2 = value.get_N();
          return value2 + (result2 ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ElementChained() => Check(
        """
        public static int Run(int x)
        {
            int? [] items = [x < 0 ? null : x, x == 0 ? null : 2];
            int? v = items[0] + items[1] * 2;
            return (v ?? 17) * 11 + (items[0] ?? 7);
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement, TagArray } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          let merged3;
          const array2 = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          const value5 = array2;
          const value4 = 0;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          SetArrayElement(value5, value4, merged, false);
          const value3 = array2;
          const value2 = 1;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          SetArrayElement(value3, value2, merged2, false);
          const array = array2;
          result = GetArrayElement(array, 0, false);
          let result2 = GetArrayElement(array, 1, false);
          let value = (result2 ?? null) === null ? null : Math.imul(result2 ?? 0, 2);
          if ((result ?? null) !== null & (value ?? null) !== null) {
            merged3 = (result ?? 0) + (value ?? 0) | 0;
          } else {
            result2 = null;
            merged3 = result2;
          }
          return Math.imul(merged3 ?? 17, 11) + (GetArrayElement(array, 0, false) ?? 7) | 0;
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
            int? v = m + n * 2;
            return (v ?? 17) * 11 + (m ?? 7);
        }
        """,
        """
        let m = null;
        let n = null;

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          let merged3;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          m = merged;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          n = merged2;
          result = m;
          let result2 = n;
          let value = (result2 ?? null) === null ? null : Math.imul(result2 ?? 0, 2);
          if ((result ?? null) !== null & (value ?? null) !== null) {
            merged3 = (result ?? 0) + (value ?? 0) | 0;
          } else {
            result2 = null;
            merged3 = result2;
          }
          return Math.imul(merged3 ?? 17, 11) + (m ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleChained() => Check(
        """
        public static int Run(int x)
        {
            (int? m, int? n) t = (x < 0 ? null : x, x == 0 ? null : 2);
            int? v = t.m + t.n * 2;
            return (v ?? 17) * 11 + (t.m ?? 7);
        }
        """,
        """
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let value = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [null, null]);
          let result = null;
          let merged;
          let merged2;
          let merged3;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          const value3 = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [merged, merged2]);
          reference.set(value3);
          result = TupleGet(value, 1);
          let result2 = TupleGet(value, 2);
          let value2 = (result2 ?? null) === null ? null : Math.imul(result2 ?? 0, 2);
          if ((result ?? null) !== null & (value2 ?? null) !== null) {
            merged3 = (result ?? 0) + (value2 ?? 0) | 0;
          } else {
            result2 = null;
            merged3 = result2;
          }
          return Math.imul(merged3 ?? 17, 11) + (TupleGet(value, 1) ?? 7) | 0;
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
            int? v = m += n;
            return (v ?? 17) * 11 + (m ?? 7);
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result2 = null;
          let merged;
          let merged2;
          if (x >= 0) {
            merged = x;
          } else {
            result2 = null;
            merged = result2;
          }
          let result = merged;
          if (x) {
            merged2 = 2;
          } else {
            result2 = null;
            merged2 = result2;
          }
          result2 = result;
          let value = merged2;
          const result3 = (result2 ?? null) !== null & (value ?? null) !== null ? (result2 ?? 0) + (value ?? 0) | 0 : null;
          result = result3;
          return Math.imul(result3 ?? 17, 11) + (result ?? 7) | 0;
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
            int? v = c.N += n;
            return (v ?? 17) * 11 + (c.N ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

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
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          const c = C.$new();
          const value6 = c;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          value6.set_N(merged);
          const value = c;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          const value2 = merged2;
          const value5 = value;
          let n = value5.get_N();
          let value3 = value2;
          const result2 = (n ?? null) !== null & (value3 ?? null) !== null ? (n ?? 0) + (value3 ?? 0) | 0 : null;
          result = result2;
          value5.set_N(result2);
          const value4 = Math.imul(result ?? 17, 11);
          result = value.get_N();
          return value4 + (result ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ElementUpdate() => Check(
        """
        public static int Run(int x)
        {
            int? [] items = [x < 0 ? null : x, x == 0 ? null : 2];
            int? v = items[0] += items[1];
            return (v ?? 17) * 11 + (items[0] ?? 7);
        }
        """,
        """
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement, TagArray } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          const array2 = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          const value4 = array2;
          const value3 = 0;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          SetArrayElement(value4, value3, merged, false);
          const value2 = array2;
          const value = 1;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          SetArrayElement(value2, value, merged2, false);
          const array = array2;
          const reference = GetArrayElementReference(array, 0, false);
          result = reference.get();
          let result2 = GetArrayElement(array, 1, false);
          const result3 = (result ?? null) !== null & (result2 ?? null) !== null ? (result ?? 0) + (result2 ?? 0) | 0 : null;
          result2 = result3;
          reference.set(result3);
          return Math.imul(result2 ?? 17, 11) + (GetArrayElement(array, 0, false) ?? 7) | 0;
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
            int? v = m += n;
            return (v ?? 17) * 11 + (m ?? 7);
        }
        """,
        """
        let m = null;
        let n = null;

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          m = merged;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          n = merged2;
          result = m;
          let n2 = n;
          const result2 = (result ?? null) !== null & (n2 ?? null) !== null ? (result ?? 0) + (n2 ?? 0) | 0 : null;
          m = result2;
          return Math.imul(result2 ?? 17, 11) + (m ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleUpdate() => Check(
        """
        public static int Run(int x)
        {
            (int? m, int? n) t = (x < 0 ? null : x, x == 0 ? null : 2);
            int? v = t.m += t.n;
            return (v ?? 17) * 11 + (t.m ?? 7);
        }
        """,
        """
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { TupleAddress, TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let value = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [null, null]);
          let result = null;
          let merged;
          let merged2;
          const reference2 = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          const value2 = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [merged, merged2]);
          reference2.set(value2);
          const reference = TupleAddress(value, 1, 0);
          result = reference.get();
          let result2 = TupleGet(value, 2);
          const result3 = (result ?? null) !== null & (result2 ?? null) !== null ? (result ?? 0) + (result2 ?? 0) | 0 : null;
          result2 = result3;
          reference.set(result3);
          return Math.imul(result2 ?? 17, 11) + (TupleGet(value, 1) ?? 7) | 0;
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
            int? v = m + (m = n);
            return (v ?? 17) * 11 + (m ?? 7);
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result2 = null;
          let merged;
          let merged2;
          if (x >= 0) {
            merged = x;
          } else {
            result2 = null;
            merged = result2;
          }
          let result = merged;
          if (x) {
            merged2 = 2;
          } else {
            result2 = null;
            merged2 = result2;
          }
          result2 = result;
          result = merged2;
          let value = merged2;
          return Math.imul(((result2 ?? null) !== null & (value ?? null) !== null ? (result2 ?? 0) + (value ?? 0) | 0 : null) ?? 17, 11) + (result ?? 7) | 0;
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
            int? v = c.N + (c.N = n);
            return (v ?? 17) * 11 + (c.N ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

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
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          let merged3;
          const c = C.$new();
          const value5 = c;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          value5.set_N(merged);
          const value = c;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          const value2 = merged2;
          result = value.get_N();
          const value4 = value2;
          let result3 = value4;
          value.set_N(value4);
          let result2 = result3;
          if ((result ?? null) !== null & (result2 ?? null) !== null) {
            merged3 = (result ?? 0) + (result2 ?? 0) | 0;
          } else {
            result3 = null;
            merged3 = result3;
          }
          const value3 = Math.imul(merged3 ?? 17, 11);
          result2 = value.get_N();
          return value3 + (result2 ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ElementSnapshot() => Check(
        """
        public static int Run(int x)
        {
            int? [] items = [x < 0 ? null : x, x == 0 ? null : 2];
            int? v = items[0] + (items[0] = items[1]);
            return (v ?? 17) * 11 + (items[0] ?? 7);
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement, TagArray } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          let merged3;
          const array2 = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          const value6 = array2;
          const value5 = 0;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          SetArrayElement(value6, value5, merged, false);
          const value4 = array2;
          const value3 = 1;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          SetArrayElement(value4, value3, merged2, false);
          const array = array2;
          result = GetArrayElement(array, 0, false);
          const value2 = GetArrayElement(array, 1, false);
          let result2 = value2;
          SetArrayElement(array, 0, value2, false);
          let value = result2;
          if ((result ?? null) !== null & (value ?? null) !== null) {
            merged3 = (result ?? 0) + (value ?? 0) | 0;
          } else {
            result2 = null;
            merged3 = result2;
          }
          return Math.imul(merged3 ?? 17, 11) + (GetArrayElement(array, 0, false) ?? 7) | 0;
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
            int? v = m + (m = n);
            return (v ?? 17) * 11 + (m ?? 7);
        }
        """,
        """
        let m = null;
        let n = null;

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          m = merged;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          n = merged2;
          result = m;
          const n2 = n;
          m = n2;
          let value = n2;
          return Math.imul(((result ?? null) !== null & (value ?? null) !== null ? (result ?? 0) + (value ?? 0) | 0 : null) ?? 17, 11) + (m ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleSnapshot() => Check(
        """
        public static int Run(int x)
        {
            (int? m, int? n) t = (x < 0 ? null : x, x == 0 ? null : 2);
            int? v = t.m + (t.m = t.n);
            return (v ?? 17) * 11 + (t.m ?? 7);
        }
        """,
        """
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet, TupleSet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let value = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [null, null]);
          let result = null;
          let merged;
          let merged2;
          let merged3;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          const value4 = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [merged, merged2]);
          reference.set(value4);
          result = TupleGet(value, 1);
          const value3 = TupleGet(value, 2);
          let result2 = value3;
          TupleSet(value, 1, value3, 0);
          let value2 = result2;
          if ((result ?? null) !== null & (value2 ?? null) !== null) {
            merged3 = (result ?? 0) + (value2 ?? 0) | 0;
          } else {
            result2 = null;
            merged3 = result2;
          }
          return Math.imul(merged3 ?? 17, 11) + (TupleGet(value, 1) ?? 7) | 0;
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
            int? v = m++ + n;
            return (v ?? 17) * 11 + (m ?? 7);
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result2 = null;
          let merged;
          let merged2;
          let merged3;
          if (x >= 0) {
            merged = x;
          } else {
            result2 = null;
            merged = result2;
          }
          let result = merged;
          if (x) {
            merged2 = 2;
          } else {
            result2 = null;
            merged2 = result2;
          }
          const value2 = result;
          let result3 = value2;
          result = (result3 ?? null) === null ? null : (result3 ?? 0) + 1 | 0;
          result2 = value2;
          let value = merged2;
          if ((result2 ?? null) !== null & (value ?? null) !== null) {
            merged3 = (result2 ?? 0) + (value ?? 0) | 0;
          } else {
            result3 = null;
            merged3 = result3;
          }
          return Math.imul(merged3 ?? 17, 11) + (result ?? 7) | 0;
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
            int? v = c.N++ + n;
            return (v ?? 17) * 11 + (c.N ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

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
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          let merged3;
          const c = C.$new();
          const value5 = c;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          value5.set_N(merged);
          const value = c;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          const value4 = value;
          let result3 = value4.get_N();
          let value2 = result3;
          const result4 = (value2 ?? null) === null ? null : (value2 ?? 0) + 1 | 0;
          value4.set_N(result4);
          result = result3;
          let result2 = merged2;
          if ((result ?? null) !== null & (result2 ?? null) !== null) {
            merged3 = (result ?? 0) + (result2 ?? 0) | 0;
          } else {
            result3 = null;
            merged3 = result3;
          }
          const value3 = Math.imul(merged3 ?? 17, 11);
          result2 = value.get_N();
          return value3 + (result2 ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ElementPostfix() => Check(
        """
        public static int Run(int x)
        {
            int? [] items = [x < 0 ? null : x, x == 0 ? null : 2];
            int? v = items[0]++ + items[1];
            return (v ?? 17) * 11 + (items[0] ?? 7);
        }
        """,
        """
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement, TagArray } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          let merged3;
          const array2 = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          const value6 = array2;
          const value5 = 0;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          SetArrayElement(value6, value5, merged, false);
          const value4 = array2;
          const value3 = 1;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          SetArrayElement(value4, value3, merged2, false);
          const array = array2;
          const reference = GetArrayElementReference(array, 0, false);
          let result2 = reference.get();
          let value2 = result2;
          const result3 = (value2 ?? null) === null ? null : (value2 ?? 0) + 1 | 0;
          reference.set(result3);
          result = result2;
          let value = GetArrayElement(array, 1, false);
          if ((result ?? null) !== null & (value ?? null) !== null) {
            merged3 = (result ?? 0) + (value ?? 0) | 0;
          } else {
            result2 = null;
            merged3 = result2;
          }
          return Math.imul(merged3 ?? 17, 11) + (GetArrayElement(array, 0, false) ?? 7) | 0;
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
            int? v = m++ + n;
            return (v ?? 17) * 11 + (m ?? 7);
        }
        """,
        """
        let m = null;
        let n = null;

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          let merged3;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          m = merged;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          n = merged2;
          const m2 = m;
          let result2 = m2;
          m = (result2 ?? null) === null ? null : (result2 ?? 0) + 1 | 0;
          result = m2;
          let n2 = n;
          if ((result ?? null) !== null & (n2 ?? null) !== null) {
            merged3 = (result ?? 0) + (n2 ?? 0) | 0;
          } else {
            result2 = null;
            merged3 = result2;
          }
          return Math.imul(merged3 ?? 17, 11) + (m ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TuplePostfix() => Check(
        """
        public static int Run(int x)
        {
            (int? m, int? n) t = (x < 0 ? null : x, x == 0 ? null : 2);
            int? v = t.m++ + t.n;
            return (v ?? 17) * 11 + (t.m ?? 7);
        }
        """,
        """
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { TupleAddress, TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let value = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [null, null]);
          let result = null;
          let merged;
          let merged2;
          let merged3;
          const reference2 = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          const value4 = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [merged, merged2]);
          reference2.set(value4);
          const reference = TupleAddress(value, 1, 0);
          let result2 = reference.get();
          let value3 = result2;
          const result3 = (value3 ?? null) === null ? null : (value3 ?? 0) + 1 | 0;
          reference.set(result3);
          result = result2;
          let value2 = TupleGet(value, 2);
          if ((result ?? null) !== null & (value2 ?? null) !== null) {
            merged3 = (result ?? 0) + (value2 ?? 0) | 0;
          } else {
            result2 = null;
            merged3 = result2;
          }
          return Math.imul(merged3 ?? 17, 11) + (TupleGet(value, 1) ?? 7) | 0;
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
            int? v = m.GetValueOrDefault() + n;
            return (v ?? 17) * 11 + (m ?? 7);
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          let value = merged;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          const value2 = value ?? 0;
          result = merged2;
          return Math.imul(((result ?? null) === null ? null : value2 + (result ?? 0) | 0) ?? 17, 11) + (value ?? 7) | 0;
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
            int? v = c.N.GetValueOrDefault() + n;
            return (v ?? 17) * 11 + (c.N ?? 7);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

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
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          let merged3;
          const c = C.$new();
          const value4 = c;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          value4.set_N(merged);
          const value = c;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          let result2 = value.get_N();
          const value2 = result2 ?? 0;
          result = merged2;
          if ((result ?? null) === null) {
            result2 = null;
            merged3 = result2;
          } else {
            merged3 = value2 + (result ?? 0) | 0;
          }
          const value3 = Math.imul(merged3 ?? 17, 11);
          result = value.get_N();
          return value3 + (result ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ElementDefault() => Check(
        """
        public static int Run(int x)
        {
            int? [] items = [x < 0 ? null : x, x == 0 ? null : 2];
            int? v = items[0].GetValueOrDefault() + items[1];
            return (v ?? 17) * 11 + (items[0] ?? 7);
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement, TagArray } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          const array2 = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          const value5 = array2;
          const value4 = 0;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          SetArrayElement(value5, value4, merged, false);
          const value3 = array2;
          const value2 = 1;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          SetArrayElement(value3, value2, merged2, false);
          const array = array2;
          const value = GetArrayElement(array, 0, false) ?? 0;
          result = GetArrayElement(array, 1, false);
          return Math.imul(((result ?? null) === null ? null : value + (result ?? 0) | 0) ?? 17, 11) + (GetArrayElement(array, 0, false) ?? 7) | 0;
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
            int? v = m.GetValueOrDefault() + n;
            return (v ?? 17) * 11 + (m ?? 7);
        }
        """,
        """
        let m = null;
        let n = null;

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          m = merged;
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          n = merged2;
          const value = m ?? 0;
          result = n;
          return Math.imul(((result ?? null) === null ? null : value + (result ?? 0) | 0) ?? 17, 11) + (m ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleDefault() => Check(
        """
        public static int Run(int x)
        {
            (int? m, int? n) t = (x < 0 ? null : x, x == 0 ? null : 2);
            int? v = t.m.GetValueOrDefault() + t.n;
            return (v ?? 17) * 11 + (t.m ?? 7);
        }
        """,
        """
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let value = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [null, null]);
          let result = null;
          let merged;
          let merged2;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          if (x) {
            merged2 = 2;
          } else {
            result = null;
            merged2 = result;
          }
          const value3 = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [merged, merged2]);
          reference.set(value3);
          const value2 = TupleGet(value, 1) ?? 0;
          result = TupleGet(value, 2);
          return Math.imul(((result ?? null) === null ? null : value2 + (result ?? 0) | 0) ?? 17, 11) + (TupleGet(value, 1) ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
