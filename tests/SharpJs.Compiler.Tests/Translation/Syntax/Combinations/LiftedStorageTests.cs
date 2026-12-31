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
          x |= 0;
          const value = x >= 0 ? x : null;
          const result = x ? 2 : null;
          return (value === null || result === null ? 17 : value + result | 0) * 11 + (value ?? 7) | 0;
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
        class C {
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
          const c = new C;
          c.set_N(x >= 0 ? x : null);
          const result = x ? 2 : null;
          const n = c.get_N();
          return ((n ?? null) === null || result === null ? 17 : n + result | 0) * 11 + (c.get_N() ?? 7) | 0;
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
        export function Run(x) {
          x |= 0;
          const array = [x >= 0 ? x : null, x ? 2 : null];
          const value = array[0];
          const value2 = array[1];
          return ((value ?? null) === null || (value2 ?? null) === null ? 17 : value + value2 | 0) * 11 + (array[0] ?? 7) | 0;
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
          x |= 0;
          m = x >= 0 ? x : null;
          n = x ? 2 : null;
          const m2 = m;
          const n2 = n;
          return ((m2 ?? null) === null || (n2 ?? null) === null ? 17 : m2 + n2 | 0) * 11 + (m ?? 7) | 0;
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
        export function Run(x) {
          x |= 0;
          const value2 = x >= 0 ? x : null;
          const value = x ? 2 : null;
          return (value2 === null || value === null ? 17 : value2 + value | 0) * 11 + (value2 ?? 7) | 0;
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
          x |= 0;
          const value = x >= 0 ? x : null;
          const result = x ? 2 : null;
          return (value === null || result === null ? 17 : value - result | 0) * 11 + (value ?? 7) | 0;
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
        class C {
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
          const c = new C;
          c.set_N(x >= 0 ? x : null);
          const result = x ? 2 : null;
          const n = c.get_N();
          return ((n ?? null) === null || result === null ? 17 : n - result | 0) * 11 + (c.get_N() ?? 7) | 0;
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
        export function Run(x) {
          x |= 0;
          const array = [x >= 0 ? x : null, x ? 2 : null];
          const value = array[0];
          const value2 = array[1];
          return ((value ?? null) === null || (value2 ?? null) === null ? 17 : value - value2 | 0) * 11 + (array[0] ?? 7) | 0;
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
          x |= 0;
          m = x >= 0 ? x : null;
          n = x ? 2 : null;
          const m2 = m;
          const n2 = n;
          return ((m2 ?? null) === null || (n2 ?? null) === null ? 17 : m2 - n2 | 0) * 11 + (m ?? 7) | 0;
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
        export function Run(x) {
          x |= 0;
          const value2 = x >= 0 ? x : null;
          const value = x ? 2 : null;
          return (value2 === null || value === null ? 17 : value2 - value | 0) * 11 + (value2 ?? 7) | 0;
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
          x |= 0;
          const value = x >= 0 ? x : null;
          const result = x ? 2 : null;
          return (value === null || result === null ? 17 : Math.imul(value, result)) * 11 + (value ?? 7) | 0;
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
        class C {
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
          const c = new C;
          c.set_N(x >= 0 ? x : null);
          const result = x ? 2 : null;
          const n = c.get_N();
          return ((n ?? null) === null || result === null ? 17 : Math.imul(n, result)) * 11 + (c.get_N() ?? 7) | 0;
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
        export function Run(x) {
          x |= 0;
          const array = [x >= 0 ? x : null, x ? 2 : null];
          const value = array[0];
          const value2 = array[1];
          return ((value ?? null) === null || (value2 ?? null) === null ? 17 : Math.imul(value, value2)) * 11 + (array[0] ?? 7) | 0;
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
          x |= 0;
          m = x >= 0 ? x : null;
          n = x ? 2 : null;
          const m2 = m;
          const n2 = n;
          return ((m2 ?? null) === null || (n2 ?? null) === null ? 17 : Math.imul(m2, n2)) * 11 + (m ?? 7) | 0;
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
        export function Run(x) {
          x |= 0;
          const value2 = x >= 0 ? x : null;
          const value = x ? 2 : null;
          return (value2 === null || value === null ? 17 : Math.imul(value2, value)) * 11 + (value2 ?? 7) | 0;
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
          x |= 0;
          const value = x >= 0 ? x : null;
          const result = x ? 2 : null;
          return (value === null || result === null ? 17 : DivideInt32(value, result)) * 11 + (value ?? 7) | 0;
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
        import { DivideInt32 } from "./bcl/NumericModule.js";

        class C {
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
          const c = new C;
          c.set_N(x >= 0 ? x : null);
          const result = x ? 2 : null;
          const n = c.get_N();
          return ((n ?? null) === null || result === null ? 17 : DivideInt32(n, result)) * 11 + (c.get_N() ?? 7) | 0;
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
        import { DivideInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x |= 0;
          const array = [x >= 0 ? x : null, x ? 2 : null];
          const value = array[0];
          const value2 = array[1];
          return ((value ?? null) === null || (value2 ?? null) === null ? 17 : DivideInt32(value, value2)) * 11 + (array[0] ?? 7) | 0;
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
          x |= 0;
          m = x >= 0 ? x : null;
          n = x ? 2 : null;
          const m2 = m;
          const n2 = n;
          return ((m2 ?? null) === null || (n2 ?? null) === null ? 17 : DivideInt32(m2, n2)) * 11 + (m ?? 7) | 0;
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

        export function Run(x) {
          x |= 0;
          const value2 = x >= 0 ? x : null;
          const value = x ? 2 : null;
          return (value2 === null || value === null ? 17 : DivideInt32(value2, value)) * 11 + (value2 ?? 7) | 0;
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
          x |= 0;
          const value = x >= 0 ? x : null;
          const result = x ? 2 : null;
          return (value === null || result === null ? 17 : RemainderInt32(value, result)) * 11 + (value ?? 7) | 0;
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
        import { RemainderInt32 } from "./bcl/NumericModule.js";

        class C {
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
          const c = new C;
          c.set_N(x >= 0 ? x : null);
          const result = x ? 2 : null;
          const n = c.get_N();
          return ((n ?? null) === null || result === null ? 17 : RemainderInt32(n, result)) * 11 + (c.get_N() ?? 7) | 0;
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
        import { RemainderInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x |= 0;
          const array = [x >= 0 ? x : null, x ? 2 : null];
          const value = array[0];
          const value2 = array[1];
          return ((value ?? null) === null || (value2 ?? null) === null ? 17 : RemainderInt32(value, value2)) * 11 + (array[0] ?? 7) | 0;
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
          x |= 0;
          m = x >= 0 ? x : null;
          n = x ? 2 : null;
          const m2 = m;
          const n2 = n;
          return ((m2 ?? null) === null || (n2 ?? null) === null ? 17 : RemainderInt32(m2, n2)) * 11 + (m ?? 7) | 0;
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

        export function Run(x) {
          x |= 0;
          const value2 = x >= 0 ? x : null;
          const value = x ? 2 : null;
          return (value2 === null || value === null ? 17 : RemainderInt32(value2, value)) * 11 + (value2 ?? 7) | 0;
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
          x |= 0;
          const value = x >= 0 ? x : null;
          const result = x ? 2 : null;
          return (value === null || result === null ? 17 : value & result) * 11 + (value ?? 7) | 0;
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
        class C {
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
          const c = new C;
          c.set_N(x >= 0 ? x : null);
          const result = x ? 2 : null;
          const n = c.get_N();
          return ((n ?? null) === null || result === null ? 17 : n & result) * 11 + (c.get_N() ?? 7) | 0;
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
        export function Run(x) {
          x |= 0;
          const array = [x >= 0 ? x : null, x ? 2 : null];
          const value = array[0];
          const value2 = array[1];
          return ((value ?? null) === null || (value2 ?? null) === null ? 17 : value & value2) * 11 + (array[0] ?? 7) | 0;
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
          x |= 0;
          m = x >= 0 ? x : null;
          n = x ? 2 : null;
          const m2 = m;
          const n2 = n;
          return ((m2 ?? null) === null || (n2 ?? null) === null ? 17 : m2 & n2) * 11 + (m ?? 7) | 0;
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
        export function Run(x) {
          x |= 0;
          const value2 = x >= 0 ? x : null;
          const value = x ? 2 : null;
          return (value2 === null || value === null ? 17 : value2 & value) * 11 + (value2 ?? 7) | 0;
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
          x |= 0;
          const value = x >= 0 ? x : null;
          const result = x ? 2 : null;
          return (value === null || result === null ? 17 : value | result) * 11 + (value ?? 7) | 0;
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
        class C {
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
          const c = new C;
          c.set_N(x >= 0 ? x : null);
          const result = x ? 2 : null;
          const n = c.get_N();
          return ((n ?? null) === null || result === null ? 17 : n | result) * 11 + (c.get_N() ?? 7) | 0;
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
        export function Run(x) {
          x |= 0;
          const array = [x >= 0 ? x : null, x ? 2 : null];
          const value = array[0];
          const value2 = array[1];
          return ((value ?? null) === null || (value2 ?? null) === null ? 17 : value | value2) * 11 + (array[0] ?? 7) | 0;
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
          x |= 0;
          m = x >= 0 ? x : null;
          n = x ? 2 : null;
          const m2 = m;
          const n2 = n;
          return ((m2 ?? null) === null || (n2 ?? null) === null ? 17 : m2 | n2) * 11 + (m ?? 7) | 0;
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
        export function Run(x) {
          x |= 0;
          const value2 = x >= 0 ? x : null;
          const value = x ? 2 : null;
          return (value2 === null || value === null ? 17 : value2 | value) * 11 + (value2 ?? 7) | 0;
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
          x |= 0;
          const value = x >= 0 ? x : null;
          const result = x ? 2 : null;
          return (value === null || result === null ? 17 : value ^ result) * 11 + (value ?? 7) | 0;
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
        class C {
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
          const c = new C;
          c.set_N(x >= 0 ? x : null);
          const result = x ? 2 : null;
          const n = c.get_N();
          return ((n ?? null) === null || result === null ? 17 : n ^ result) * 11 + (c.get_N() ?? 7) | 0;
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
        export function Run(x) {
          x |= 0;
          const array = [x >= 0 ? x : null, x ? 2 : null];
          const value = array[0];
          const value2 = array[1];
          return ((value ?? null) === null || (value2 ?? null) === null ? 17 : value ^ value2) * 11 + (array[0] ?? 7) | 0;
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
          x |= 0;
          m = x >= 0 ? x : null;
          n = x ? 2 : null;
          const m2 = m;
          const n2 = n;
          return ((m2 ?? null) === null || (n2 ?? null) === null ? 17 : m2 ^ n2) * 11 + (m ?? 7) | 0;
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
        export function Run(x) {
          x |= 0;
          const value2 = x >= 0 ? x : null;
          const value = x ? 2 : null;
          return (value2 === null || value === null ? 17 : value2 ^ value) * 11 + (value2 ?? 7) | 0;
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
          x |= 0;
          const value = x >= 0 ? x : null;
          const result = x ? 2 : null;
          return (value === null || result === null ? 17 : value << result) * 11 + (value ?? 7) | 0;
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
        class C {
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
          const c = new C;
          c.set_N(x >= 0 ? x : null);
          const result = x ? 2 : null;
          const n = c.get_N();
          return ((n ?? null) === null || result === null ? 17 : n << result) * 11 + (c.get_N() ?? 7) | 0;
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
        export function Run(x) {
          x |= 0;
          const array = [x >= 0 ? x : null, x ? 2 : null];
          const value = array[0];
          const value2 = array[1];
          return ((value ?? null) === null || (value2 ?? null) === null ? 17 : value << value2) * 11 + (array[0] ?? 7) | 0;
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
          x |= 0;
          m = x >= 0 ? x : null;
          n = x ? 2 : null;
          const m2 = m;
          const n2 = n;
          return ((m2 ?? null) === null || (n2 ?? null) === null ? 17 : m2 << n2) * 11 + (m ?? 7) | 0;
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
        export function Run(x) {
          x |= 0;
          const value2 = x >= 0 ? x : null;
          const value = x ? 2 : null;
          return (value2 === null || value === null ? 17 : value2 << value) * 11 + (value2 ?? 7) | 0;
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
          x |= 0;
          const value = x >= 0 ? x : null;
          const result = x ? 2 : null;
          return (value === null || result === null ? 17 : value >> result) * 11 + (value ?? 7) | 0;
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
        class C {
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
          const c = new C;
          c.set_N(x >= 0 ? x : null);
          const result = x ? 2 : null;
          const n = c.get_N();
          return ((n ?? null) === null || result === null ? 17 : n >> result) * 11 + (c.get_N() ?? 7) | 0;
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
        export function Run(x) {
          x |= 0;
          const array = [x >= 0 ? x : null, x ? 2 : null];
          const value = array[0];
          const value2 = array[1];
          return ((value ?? null) === null || (value2 ?? null) === null ? 17 : value >> value2) * 11 + (array[0] ?? 7) | 0;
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
          x |= 0;
          m = x >= 0 ? x : null;
          n = x ? 2 : null;
          const m2 = m;
          const n2 = n;
          return ((m2 ?? null) === null || (n2 ?? null) === null ? 17 : m2 >> n2) * 11 + (m ?? 7) | 0;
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
        export function Run(x) {
          x |= 0;
          const value2 = x >= 0 ? x : null;
          const value = x ? 2 : null;
          return (value2 === null || value === null ? 17 : value2 >> value) * 11 + (value2 ?? 7) | 0;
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
          x |= 0;
          const value = x >= 0 ? x : null;
          const result = x ? 2 : null;
          return (value === null || result === null ? 17 : value >>> result | 0) * 11 + (value ?? 7) | 0;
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
        class C {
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
          const c = new C;
          c.set_N(x >= 0 ? x : null);
          const result = x ? 2 : null;
          const n = c.get_N();
          return ((n ?? null) === null || result === null ? 17 : n >>> result | 0) * 11 + (c.get_N() ?? 7) | 0;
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
        export function Run(x) {
          x |= 0;
          const array = [x >= 0 ? x : null, x ? 2 : null];
          const value = array[0];
          const value2 = array[1];
          return ((value ?? null) === null || (value2 ?? null) === null ? 17 : value >>> value2 | 0) * 11 + (array[0] ?? 7) | 0;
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
          x |= 0;
          m = x >= 0 ? x : null;
          n = x ? 2 : null;
          const m2 = m;
          const n2 = n;
          return ((m2 ?? null) === null || (n2 ?? null) === null ? 17 : m2 >>> n2 | 0) * 11 + (m ?? 7) | 0;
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
        export function Run(x) {
          x |= 0;
          const value2 = x >= 0 ? x : null;
          const value = x ? 2 : null;
          return (value2 === null || value === null ? 17 : value2 >>> value | 0) * 11 + (value2 ?? 7) | 0;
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
          x |= 0;
          const value = x >= 0 ? x : null;
          const value2 = x ? 2 : null;
          return (value ?? value2 ?? 17) * 11 + (value ?? 7) | 0;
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
        class C {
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
          const c = new C;
          c.set_N(x >= 0 ? x : null);
          const value = x ? 2 : null;
          return (c.get_N() ?? value ?? 17) * 11 + (c.get_N() ?? 7) | 0;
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
        export function Run(x) {
          x |= 0;
          const array = [x >= 0 ? x : null, x ? 2 : null];
          return (array[0] ?? array[1] ?? 17) * 11 + (array[0] ?? 7) | 0;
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
          x |= 0;
          m = x >= 0 ? x : null;
          n = x ? 2 : null;
          return (m ?? n ?? 17) * 11 + (m ?? 7) | 0;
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
        export function Run(x) {
          x |= 0;
          const value2 = x >= 0 ? x : null;
          const value = x ? 2 : null;
          return (value2 ?? value ?? 17) * 11 + (value2 ?? 7) | 0;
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
          x |= 0;
          let result = x >= 0 ? x : null;
          const value = x ? 2 : null;
          return ((result ??= value) ?? 17) * 11 + (result ?? 7) | 0;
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
        class C {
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
          let merged;
          const c = new C;
          c.set_N(x >= 0 ? x : null);
          const value = x ? 2 : null;
          const n = c.get_N();
          if ((n ?? null) === null) {
            c.set_N(value);
            merged = value;
          } else {
            merged = n;
          }
          return (merged ?? 17) * 11 + (c.get_N() ?? 7) | 0;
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
        import { CreateArray, GetArrayElementReference, TagArray } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          let reference;
          let merged;
          const array = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          array[0] = x >= 0 ? x : null;
          array[1] = x ? 2 : null;
          reference = GetArrayElementReference(array, 0, false);
          const value = reference.get();
          if ((value ?? null) === null) {
            const value2 = array[1];
            reference.set(value2);
            merged = value2;
          } else {
            merged = value;
          }
          return (merged ?? 17) * 11 + (array[0] ?? 7) | 0;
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
          x |= 0;
          let merged;
          m = x >= 0 ? x : null;
          n = x ? 2 : null;
          const m2 = m;
          if ((m2 ?? null) === null) {
            merged = n;
            m = merged;
          } else {
            merged = m2;
          }
          return (merged ?? 17) * 11 + (m ?? 7) | 0;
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
        import { TupleAddress, TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x |= 0;
          let reference;
          let merged;
          const value = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [x >= 0 ? x : null, x ? 2 : null]);
          reference = TupleAddress(value, 1, 0);
          const value2 = reference.get();
          if ((value2 ?? null) === null) {
            const value3 = TupleGet(value, 2);
            reference.set(value3);
            merged = value3;
          } else {
            merged = value2;
          }
          return (merged ?? 17) * 11 + (TupleGet(value, 1) ?? 7) | 0;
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
          x |= 0;
          const value = x >= 0 ? x : null;
          return (value ?? 17) * 11 + (value === null ? 7 : value + 1 | 0) | 0;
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
        class C {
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
          const c = new C;
          c.set_N(x >= 0 ? x : null);
          const n = c.get_N();
          c.set_N((n ?? null) === null ? null : n + 1 | 0);
          return (n ?? 17) * 11 + (c.get_N() ?? 7) | 0;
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
        import { CreateArray, GetArrayElementReference, TagArray } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          const array = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          array[0] = x >= 0 ? x : null;
          array[1] = x ? 2 : null;
          const reference = GetArrayElementReference(array, 0, false);
          const value = reference.get();
          const result = (value ?? null) === null ? null : value + 1 | 0;
          reference.set(result);
          return (value ?? 17) * 11 + (array[0] ?? 7) | 0;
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
          x |= 0;
          m = x >= 0 ? x : null;
          n = x ? 2 : null;
          const m2 = m;
          m = (m2 ?? null) === null ? null : m2 + 1 | 0;
          return (m2 ?? 17) * 11 + (m ?? 7) | 0;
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
        import { TupleAddress, TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x |= 0;
          const value = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [x >= 0 ? x : null, x ? 2 : null]);
          const reference = TupleAddress(value, 1, 0);
          const value2 = reference.get();
          const result = (value2 ?? null) === null ? null : value2 + 1 | 0;
          reference.set(result);
          return (value2 ?? 17) * 11 + (TupleGet(value, 1) ?? 7) | 0;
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
          x |= 0;
          const value = x >= 0 ? x : null;
          const result = value === null ? null : value - 1 | 0;
          return (result ?? 17) * 11 + (result ?? 7) | 0;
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
        class C {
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
          const c = new C;
          c.set_N(x >= 0 ? x : null);
          const n = c.get_N();
          const value = (n ?? null) === null ? null : n - 1 | 0;
          c.set_N(value);
          return (value ?? 17) * 11 + (c.get_N() ?? 7) | 0;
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
        import { CreateArray, GetArrayElementReference, TagArray } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          const array = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          array[0] = x >= 0 ? x : null;
          array[1] = x ? 2 : null;
          const reference = GetArrayElementReference(array, 0, false);
          const value = reference.get();
          const value2 = (value ?? null) === null ? null : value - 1 | 0;
          reference.set(value2);
          return (value2 ?? 17) * 11 + (array[0] ?? 7) | 0;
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
          x |= 0;
          m = x >= 0 ? x : null;
          n = x ? 2 : null;
          const m2 = m;
          const result = (m2 ?? null) === null ? null : m2 - 1 | 0;
          m = result;
          return (result ?? 17) * 11 + (m ?? 7) | 0;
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
        import { TupleAddress, TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x |= 0;
          const value = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [x >= 0 ? x : null, x ? 2 : null]);
          const reference = TupleAddress(value, 1, 0);
          const value2 = reference.get();
          const value3 = (value2 ?? null) === null ? null : value2 - 1 | 0;
          reference.set(value3);
          return (value3 ?? 17) * 11 + (TupleGet(value, 1) ?? 7) | 0;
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
          x |= 0;
          const value = x >= 0 ? x : null;
          return (value === null ? 17 : -value | 0) * 11 + (value ?? 7) | 0;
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
        class C {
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
          const c = new C;
          c.set_N(x >= 0 ? x : null);
          const n = c.get_N();
          return ((n ?? null) === null ? 17 : -n | 0) * 11 + (c.get_N() ?? 7) | 0;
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
        export function Run(x) {
          x |= 0;
          const array = [x >= 0 ? x : null, x ? 2 : null];
          const value = array[0];
          return ((value ?? null) === null ? 17 : -value | 0) * 11 + (array[0] ?? 7) | 0;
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
          x |= 0;
          m = x >= 0 ? x : null;
          n = x ? 2 : null;
          const m2 = m;
          return ((m2 ?? null) === null ? 17 : -m2 | 0) * 11 + (m ?? 7) | 0;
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
        export function Run(x) {
          x |= 0;
          const value = x >= 0 ? x : null;
          return (value === null ? 17 : -value | 0) * 11 + (value ?? 7) | 0;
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
          x |= 0;
          const value = x >= 0 ? x : null;
          return (value === null ? 17 : ~value) * 11 + (value ?? 7) | 0;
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
        class C {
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
          const c = new C;
          c.set_N(x >= 0 ? x : null);
          const n = c.get_N();
          return ((n ?? null) === null ? 17 : ~n) * 11 + (c.get_N() ?? 7) | 0;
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
        export function Run(x) {
          x |= 0;
          const array = [x >= 0 ? x : null, x ? 2 : null];
          const value = array[0];
          return ((value ?? null) === null ? 17 : ~value) * 11 + (array[0] ?? 7) | 0;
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
          x |= 0;
          m = x >= 0 ? x : null;
          n = x ? 2 : null;
          const m2 = m;
          return ((m2 ?? null) === null ? 17 : ~m2) * 11 + (m ?? 7) | 0;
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
        export function Run(x) {
          x |= 0;
          const value = x >= 0 ? x : null;
          return (value === null ? 17 : ~value) * 11 + (value ?? 7) | 0;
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
          x |= 0;
          const value = x >= 0 ? x : null;
          const value2 = x ? 2 : null;
          return ((x <= 0 ? value2 : value) ?? 17) * 11 + (value ?? 7) | 0;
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
        class C {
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
          const c = new C;
          c.set_N(x >= 0 ? x : null);
          const value = x ? 2 : null;
          return ((x <= 0 ? value : c.get_N()) ?? 17) * 11 + (c.get_N() ?? 7) | 0;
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
        export function Run(x) {
          x |= 0;
          const array = [x >= 0 ? x : null, x ? 2 : null];
          return ((x <= 0 ? array[1] : array[0]) ?? 17) * 11 + (array[0] ?? 7) | 0;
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
          x |= 0;
          m = x >= 0 ? x : null;
          n = x ? 2 : null;
          return ((x <= 0 ? n : m) ?? 17) * 11 + (m ?? 7) | 0;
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
        export function Run(x) {
          x |= 0;
          const value2 = x >= 0 ? x : null;
          const value = x ? 2 : null;
          return ((x <= 0 ? value : value2) ?? 17) * 11 + (value2 ?? 7) | 0;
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
          x |= 0;
          const value = x >= 0 ? x : null;
          return (value === null ? 17 : value << 16 >> 16) * 11 + (value ?? 7) | 0;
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
        class C {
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
          const c = new C;
          c.set_N(x >= 0 ? x : null);
          const n = c.get_N();
          return ((n ?? null) === null ? 17 : n << 16 >> 16) * 11 + (c.get_N() ?? 7) | 0;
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
        export function Run(x) {
          x |= 0;
          const array = [x >= 0 ? x : null, x ? 2 : null];
          const value = array[0];
          return ((value ?? null) === null ? 17 : value << 16 >> 16) * 11 + (array[0] ?? 7) | 0;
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
          x |= 0;
          m = x >= 0 ? x : null;
          n = x ? 2 : null;
          const m2 = m;
          return ((m2 ?? null) === null ? 17 : m2 << 16 >> 16) * 11 + (m ?? 7) | 0;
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
        export function Run(x) {
          x |= 0;
          const value = x >= 0 ? x : null;
          return (value === null ? 17 : value << 16 >> 16) * 11 + (value ?? 7) | 0;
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
          x |= 0;
          let merged;
          const value = x >= 0 ? x : null;
          const result2 = x ? 2 : null;
          let result = result2;
          const value2 = (result ?? null) === null ? null : (result ?? 0) * 2 | 0;
          if (value === null || value2 === null) {
            result = null;
            merged = null;
          } else {
            merged = value + value2 | 0;
          }
          return (merged ?? 17) * 11 + (value ?? 7) | 0;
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
        class C {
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
          let merged;
          const c = new C;
          c.set_N(x >= 0 ? x : null);
          const result2 = x ? 2 : null;
          const n = c.get_N();
          let result = result2;
          const value = (result ?? null) === null ? null : (result ?? 0) * 2 | 0;
          if ((n ?? null) === null || value === null) {
            result = null;
            merged = null;
          } else {
            merged = n + value | 0;
          }
          return (merged ?? 17) * 11 + (c.get_N() ?? 7) | 0;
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
        export function Run(x) {
          x |= 0;
          let merged;
          const array = [x >= 0 ? x : null, x ? 2 : null];
          const value = array[0];
          let result = array[1];
          const value2 = (result ?? null) === null ? null : (result ?? 0) * 2 | 0;
          if ((value ?? null) === null || value2 === null) {
            result = null;
            merged = null;
          } else {
            merged = value + value2 | 0;
          }
          return (merged ?? 17) * 11 + (array[0] ?? 7) | 0;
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
          x |= 0;
          let merged;
          m = x >= 0 ? x : null;
          n = x ? 2 : null;
          const m2 = m;
          let result = n;
          const value = (result ?? null) === null ? null : (result ?? 0) * 2 | 0;
          if ((m2 ?? null) === null || value === null) {
            result = null;
            merged = null;
          } else {
            merged = m2 + value | 0;
          }
          return (merged ?? 17) * 11 + (m ?? 7) | 0;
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
        export function Run(x) {
          x |= 0;
          let merged;
          const value2 = x >= 0 ? x : null;
          let result = x ? 2 : null;
          const value = (result ?? null) === null ? null : (result ?? 0) * 2 | 0;
          if (value2 === null || value === null) {
            result = null;
            merged = null;
          } else {
            merged = value2 + value | 0;
          }
          return (merged ?? 17) * 11 + (value2 ?? 7) | 0;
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
          x |= 0;
          const value = x >= 0 ? x : null;
          const result = x ? 2 : null;
          const result2 = value === null || result === null ? null : value + result | 0;
          return (result2 ?? 17) * 11 + (result2 ?? 7) | 0;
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
        class C {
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
          const c = new C;
          c.set_N(x >= 0 ? x : null);
          const value = x ? 2 : null;
          const n = c.get_N();
          const result = (n ?? null) === null || value === null ? null : n + value | 0;
          c.set_N(result);
          return (result ?? 17) * 11 + (c.get_N() ?? 7) | 0;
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
        import { CreateArray, GetArrayElementReference, TagArray } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          const array = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          array[0] = x >= 0 ? x : null;
          array[1] = x ? 2 : null;
          const reference = GetArrayElementReference(array, 0, false);
          const value = reference.get();
          const value2 = array[1];
          const result = (value ?? null) === null || (value2 ?? null) === null ? null : value + value2 | 0;
          reference.set(result);
          return (result ?? 17) * 11 + (array[0] ?? 7) | 0;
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
          x |= 0;
          m = x >= 0 ? x : null;
          n = x ? 2 : null;
          const m2 = m;
          const n2 = n;
          const result = (m2 ?? null) === null || (n2 ?? null) === null ? null : m2 + n2 | 0;
          m = result;
          return (result ?? 17) * 11 + (m ?? 7) | 0;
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
        import { TupleAddress, TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x |= 0;
          const value = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [x >= 0 ? x : null, x ? 2 : null]);
          const reference = TupleAddress(value, 1, 0);
          const value2 = reference.get();
          const value3 = TupleGet(value, 2);
          const result = (value2 ?? null) === null || (value3 ?? null) === null ? null : value2 + value3 | 0;
          reference.set(result);
          return (result ?? 17) * 11 + (TupleGet(value, 1) ?? 7) | 0;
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
          x |= 0;
          let result = x >= 0 ? x : null;
          const result2 = x ? 2 : null;
          const value = result;
          result = result2;
          return ((value ?? null) === null || result2 === null ? 17 : value + result2 | 0) * 11 + (result ?? 7) | 0;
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
        class C {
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
          let merged;
          const c = new C;
          c.set_N(x >= 0 ? x : null);
          const value = x ? 2 : null;
          const n = c.get_N();
          let result = value;
          c.set_N(value);
          const value2 = result;
          if ((n ?? null) === null || (value2 ?? null) === null) {
            result = null;
            merged = null;
          } else {
            merged = n + value2 | 0;
          }
          return (merged ?? 17) * 11 + (c.get_N() ?? 7) | 0;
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
        export function Run(x) {
          x |= 0;
          let merged;
          const array = [x >= 0 ? x : null, x ? 2 : null];
          const value = array[0];
          const value3 = array[1];
          let result = value3;
          array[0] = value3;
          const value2 = result;
          if ((value ?? null) === null || (value2 ?? null) === null) {
            result = null;
            merged = null;
          } else {
            merged = value + value2 | 0;
          }
          return (merged ?? 17) * 11 + (array[0] ?? 7) | 0;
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
          x |= 0;
          m = x >= 0 ? x : null;
          n = x ? 2 : null;
          const m2 = m;
          const n2 = n;
          m = n2;
          return ((m2 ?? null) === null || (n2 ?? null) === null ? 17 : m2 + n2 | 0) * 11 + (m ?? 7) | 0;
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
        import { TupleCreate, TupleGet, TupleSet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x |= 0;
          let merged;
          const value = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [x >= 0 ? x : null, x ? 2 : null]);
          const value2 = TupleGet(value, 1);
          const value4 = TupleGet(value, 2);
          let result = value4;
          TupleSet(value, 1, value4, 0);
          const value3 = result;
          if ((value2 ?? null) === null || (value3 ?? null) === null) {
            result = null;
            merged = null;
          } else {
            merged = value2 + value3 | 0;
          }
          return (merged ?? 17) * 11 + (TupleGet(value, 1) ?? 7) | 0;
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
          x |= 0;
          let merged;
          let result = x >= 0 ? x : null;
          const result3 = x ? 2 : null;
          const value = result;
          let result2 = value;
          result = (result2 ?? null) === null ? null : (result2 ?? 0) + 1 | 0;
          if ((value ?? null) === null || result3 === null) {
            result2 = null;
            merged = null;
          } else {
            merged = value + result3 | 0;
          }
          return (merged ?? 17) * 11 + (result ?? 7) | 0;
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
        class C {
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
          let merged;
          const c = new C;
          c.set_N(x >= 0 ? x : null);
          const result2 = x ? 2 : null;
          let result = c.get_N();
          const value2 = result;
          c.set_N((value2 ?? null) === null ? null : value2 + 1 | 0);
          const value = result;
          if ((value ?? null) === null || result2 === null) {
            result = null;
            merged = null;
          } else {
            merged = value + result2 | 0;
          }
          return (merged ?? 17) * 11 + (c.get_N() ?? 7) | 0;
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
        import { CreateArray, GetArrayElementReference, TagArray } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          let merged;
          const array = TagArray(CreateArray(null, 2, "System.Nullable<System.Int32>", () => null), null, "System.Int32");
          array[0] = x >= 0 ? x : null;
          array[1] = x ? 2 : null;
          const reference = GetArrayElementReference(array, 0, false);
          let result = reference.get();
          const value3 = result;
          const result2 = (value3 ?? null) === null ? null : value3 + 1 | 0;
          reference.set(result2);
          const value = result;
          const value2 = array[1];
          if ((value ?? null) === null || (value2 ?? null) === null) {
            result = null;
            merged = null;
          } else {
            merged = value + value2 | 0;
          }
          return (merged ?? 17) * 11 + (array[0] ?? 7) | 0;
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
          x |= 0;
          let merged;
          m = x >= 0 ? x : null;
          n = x ? 2 : null;
          const m2 = m;
          let result = m2;
          m = (result ?? null) === null ? null : (result ?? 0) + 1 | 0;
          const n2 = n;
          if ((m2 ?? null) === null || (n2 ?? null) === null) {
            result = null;
            merged = null;
          } else {
            merged = m2 + n2 | 0;
          }
          return (merged ?? 17) * 11 + (m ?? 7) | 0;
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
        import { TupleAddress, TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x |= 0;
          let merged;
          const value = TupleCreate("System.ValueTuple<System.Nullable<System.Int32>, System.Nullable<System.Int32>>", 768, [x >= 0 ? x : null, x ? 2 : null]);
          const reference = TupleAddress(value, 1, 0);
          let result = reference.get();
          const value4 = result;
          const result2 = (value4 ?? null) === null ? null : value4 + 1 | 0;
          reference.set(result2);
          const value2 = result;
          const value3 = TupleGet(value, 2);
          if ((value2 ?? null) === null || (value3 ?? null) === null) {
            result = null;
            merged = null;
          } else {
            merged = value2 + value3 | 0;
          }
          return (merged ?? 17) * 11 + (TupleGet(value, 1) ?? 7) | 0;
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
          x |= 0;
          const value = x >= 0 ? x : null;
          const result = x ? 2 : null;
          const value2 = value ?? 0;
          return (result === null ? 17 : value2 + result | 0) * 11 + (value ?? 7) | 0;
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
        class C {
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
          let merged;
          const c = new C;
          c.set_N(x >= 0 ? x : null);
          const result2 = x ? 2 : null;
          let result = c.get_N();
          const value = result ?? 0;
          if (result2 === null) {
            result = null;
            merged = null;
          } else {
            merged = value + result2 | 0;
          }
          return (merged ?? 17) * 11 + (c.get_N() ?? 7) | 0;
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
        export function Run(x) {
          x |= 0;
          const array = [x >= 0 ? x : null, x ? 2 : null];
          const value2 = array[0] ?? 0;
          const value = array[1];
          return ((value ?? null) === null ? 17 : value2 + value | 0) * 11 + (array[0] ?? 7) | 0;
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
          x |= 0;
          m = x >= 0 ? x : null;
          n = x ? 2 : null;
          const value = m ?? 0;
          const n2 = n;
          return ((n2 ?? null) === null ? 17 : value + n2 | 0) * 11 + (m ?? 7) | 0;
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
        export function Run(x) {
          x |= 0;
          const value3 = x >= 0 ? x : null;
          const value2 = x ? 2 : null;
          const value = value3 ?? 0;
          return (value2 === null ? 17 : value + value2 | 0) * 11 + (value3 ?? 7) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
