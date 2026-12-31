using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax.SourceCases;

public sealed class ExpressionTreeTests : SyntaxTest
{
    [Fact]
    public Task CaptureCapture() => Check(
        """
        public static int Run(int x)
        {
            System.Linq.Expressions.Expression<Func<int, int>> tree = y => y + x;
            var run = tree.Compile();
            int first = run(0);
            x++;
            return first * 11 + run(2);
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";

        class Probe$Closure0_0 {
          x = 0;
        }

        export function Run(x) {
          x |= 0;
          const value3 = new Probe$Closure0_0;
          value3.x = x;
          const value = CreateDelegate({}, y => y + value3.x | 0, "", "System.Func<System.Int32, System.Int32>", 1, 1);
          const value2 = value(0);
          const x2 = value3.x;
          value3.x = x2 + 1 | 0;
          return value2 * 11 + value(2) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CaptureInterpret() => Check(
        """
        public static int Run(int x)
        {
            System.Linq.Expressions.Expression<Func<int, int>> tree = y => y + x;
            var run = tree.Compile(preferInterpretation: true);
            int sum = 0;
            foreach (int i in new[]
            {
                -1,
                0,
                1
            }

            )
                sum = sum * 5 + run(i);
            return sum;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";

        class Probe$Closure0_0 {
          x = 0;
        }

        export function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const value = CreateDelegate({}, y => y + value2.x | 0, "", "System.Func<System.Int32, System.Int32>", 1, 1);
          let total = 0;
          const array = Int32Array.of(-1, 0, 1);
          for (const item of array) {
            total = total * 5 + value(item) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalCapture() => Check(
        """
        public static int Run(int x)
        {
            System.Linq.Expressions.Expression<Func<int, int>> tree = y => y > 0 ? x : -x;
            var run = tree.Compile();
            int first = run(0);
            x++;
            return first * 11 + run(2);
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";

        class Probe$Closure0_0 {
          x = 0;
        }

        export function Run(x) {
          x |= 0;
          const value3 = new Probe$Closure0_0;
          value3.x = x;
          const value = CreateDelegate({}, y => (y | 0) > 0 ? value3.x : 0 - value3.x | 0, "", "System.Func<System.Int32, System.Int32>", 1, 1);
          const value2 = value(0);
          const x2 = value3.x;
          value3.x = x2 + 1 | 0;
          return value2 * 11 + value(2) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalInterpret() => Check(
        """
        public static int Run(int x)
        {
            System.Linq.Expressions.Expression<Func<int, int>> tree = y => y > 0 ? x : -x;
            var run = tree.Compile(preferInterpretation: true);
            int sum = 0;
            foreach (int i in new[]
            {
                -1,
                0,
                1
            }

            )
                sum = sum * 5 + run(i);
            return sum;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";

        class Probe$Closure0_0 {
          x = 0;
        }

        export function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const value = CreateDelegate({}, y => (y | 0) > 0 ? value2.x : 0 - value2.x | 0, "", "System.Func<System.Int32, System.Int32>", 1, 1);
          let total = 0;
          const array = Int32Array.of(-1, 0, 1);
          for (const item of array) {
            total = total * 5 + value(item) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CallCapture() => Check(
        """
        public static int Run(int x)
        {
            System.Linq.Expressions.Expression<Func<int, int>> tree = y => Math.Max(x, y);
            var run = tree.Compile();
            int first = run(0);
            x++;
            return first * 11 + run(2);
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";

        class Probe$Closure0_0 {
          x = 0;
        }

        class Math {
          static Max$23282dbc94dbd584(val1, val2) {
            return (val1 | 0) < (val2 | 0) ? val2 : val1;
          }
        }

        export function Run(x) {
          x |= 0;
          const value3 = new Probe$Closure0_0;
          value3.x = x;
          const value = CreateDelegate({}, y => Math.Max$23282dbc94dbd584(value3.x, y), "", "System.Func<System.Int32, System.Int32>", 1, 1);
          const value2 = value(0);
          const x2 = value3.x;
          value3.x = x2 + 1 | 0;
          return value2 * 11 + value(2) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CallInterpret() => Check(
        """
        public static int Run(int x)
        {
            System.Linq.Expressions.Expression<Func<int, int>> tree = y => Math.Max(x, y);
            var run = tree.Compile(preferInterpretation: true);
            int sum = 0;
            foreach (int i in new[]
            {
                -1,
                0,
                1
            }

            )
                sum = sum * 5 + run(i);
            return sum;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";

        class Probe$Closure0_0 {
          x = 0;
        }

        class Math {
          static Max$23282dbc94dbd584(val1, val2) {
            return (val1 | 0) < (val2 | 0) ? val2 : val1;
          }
        }

        export function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const value = CreateDelegate({}, y => Math.Max$23282dbc94dbd584(value2.x, y), "", "System.Func<System.Int32, System.Int32>", 1, 1);
          let total = 0;
          const array = Int32Array.of(-1, 0, 1);
          for (const item of array) {
            total = total * 5 + value(item) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedCapture() => Check(
        """
        public static int Run(int x)
        {
            System.Linq.Expressions.Expression<Func<int, int>> tree = y => new[]
            {
                x,
                y
            }.Select(v => v + y).Sum();
            var run = tree.Compile();
            int first = run(0);
            x++;
            return first * 11 + run(2);
        }
        """,
        """
        import { CreateArray, SetArrayElement } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, Sum } from "./bcl/EnumerableModule.js";

        class Probe$Closure0_0 {
          x = 0;
        }

        export function Run(x) {
          x |= 0;
          const value3 = new Probe$Closure0_0;
          value3.x = x;
          const value = CreateDelegate({}, y => {
            const array = CreateArray(Int32Array, 2, "System.Int32", null);
            SetArrayElement(array, 0, value3.x | 0, false);
            SetArrayElement(array, 1, y | 0, false);
            return Sum(Select(array, CreateDelegate({}, v => v + y | 0, "", "System.Func<System.Int32, System.Int32>", 1, 1)));
          }, "", "System.Func<System.Int32, System.Int32>", 1, 1);
          const value2 = value(0);
          const x2 = value3.x;
          value3.x = x2 + 1 | 0;
          return value2 * 11 + value(2) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedInterpret() => Check(
        """
        public static int Run(int x)
        {
            System.Linq.Expressions.Expression<Func<int, int>> tree = y => new[]
            {
                x,
                y
            }.Select(v => v + y).Sum();
            var run = tree.Compile(preferInterpretation: true);
            int sum = 0;
            foreach (int i in new[]
            {
                -1,
                0,
                1
            }

            )
                sum = sum * 5 + run(i);
            return sum;
        }
        """,
        """
        import { CreateArray, SetArrayElement } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, Sum } from "./bcl/EnumerableModule.js";

        class Probe$Closure0_0 {
          x = 0;
        }

        export function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const value = CreateDelegate({}, y => {
            const array2 = CreateArray(Int32Array, 2, "System.Int32", null);
            SetArrayElement(array2, 0, value2.x | 0, false);
            SetArrayElement(array2, 1, y | 0, false);
            return Sum(Select(array2, CreateDelegate({}, v => v + y | 0, "", "System.Func<System.Int32, System.Int32>", 1, 1)));
          }, "", "System.Func<System.Int32, System.Int32>", 1, 1);
          let total = 0;
          const array = Int32Array.of(-1, 0, 1);
          for (const item of array) {
            total = total * 5 + value(item) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConvertCapture() => Check(
        """
        public static int Run(int x)
        {
            System.Linq.Expressions.Expression<Func<int, int>> tree = y => (byte)(x + y);
            var run = tree.Compile();
            int first = run(0);
            x++;
            return first * 11 + run(2);
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";

        class Probe$Closure0_0 {
          x = 0;
        }

        export function Run(x) {
          x |= 0;
          const value3 = new Probe$Closure0_0;
          value3.x = x;
          const value = CreateDelegate({}, y => value3.x + y & 255, "", "System.Func<System.Int32, System.Int32>", 1, 1);
          const value2 = value(0);
          const x2 = value3.x;
          value3.x = x2 + 1 | 0;
          return value2 * 11 + value(2) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConvertInterpret() => Check(
        """
        public static int Run(int x)
        {
            System.Linq.Expressions.Expression<Func<int, int>> tree = y => (byte)(x + y);
            var run = tree.Compile(preferInterpretation: true);
            int sum = 0;
            foreach (int i in new[]
            {
                -1,
                0,
                1
            }

            )
                sum = sum * 5 + run(i);
            return sum;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";

        class Probe$Closure0_0 {
          x = 0;
        }

        export function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const value = CreateDelegate({}, y => value2.x + y & 255, "", "System.Func<System.Int32, System.Int32>", 1, 1);
          let total = 0;
          const array = Int32Array.of(-1, 0, 1);
          for (const item of array) {
            total = total * 5 + value(item) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayIndexCapture() => Check(
        """
        public static int Run(int x)
        {
            System.Linq.Expressions.Expression<Func<int, int>> tree = y => new[]
            {
                x,
                3
            }[y & 1];
            var run = tree.Compile();
            int first = run(0);
            x++;
            return first * 11 + run(2);
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";

        class Probe$Closure0_0 {
          x = 0;
        }

        export function Run(x) {
          x |= 0;
          const value3 = new Probe$Closure0_0;
          value3.x = x;
          const value = CreateDelegate({}, y => {
            const array = CreateArray(Int32Array, 2, "System.Int32", null);
            SetArrayElement(array, 0, value3.x | 0, false);
            SetArrayElement(array, 1, 3, false);
            return GetArrayElement(array, y & 1, false) | 0;
          }, "", "System.Func<System.Int32, System.Int32>", 1, 1);
          const value2 = value(0);
          const x2 = value3.x;
          value3.x = x2 + 1 | 0;
          return value2 * 11 + value(2) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayIndexInterpret() => Check(
        """
        public static int Run(int x)
        {
            System.Linq.Expressions.Expression<Func<int, int>> tree = y => new[]
            {
                x,
                3
            }[y & 1];
            var run = tree.Compile(preferInterpretation: true);
            int sum = 0;
            foreach (int i in new[]
            {
                -1,
                0,
                1
            }

            )
                sum = sum * 5 + run(i);
            return sum;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";

        class Probe$Closure0_0 {
          x = 0;
        }

        export function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const value = CreateDelegate({}, y => {
            const array2 = CreateArray(Int32Array, 2, "System.Int32", null);
            SetArrayElement(array2, 0, value2.x | 0, false);
            SetArrayElement(array2, 1, 3, false);
            return GetArrayElement(array2, y & 1, false) | 0;
          }, "", "System.Func<System.Int32, System.Int32>", 1, 1);
          let total = 0;
          const array = Int32Array.of(-1, 0, 1);
          for (const item of array) {
            total = total * 5 + value(item) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyCapture() => Check(
        """
        sealed class Box
        {
            public int N { get; set; }
        }

        public static int Run(int x)
        {
            System.Linq.Expressions.Expression<Func<int, int>> tree = y => new Box
            {
                N = x + y
            }.N;
            var run = tree.Compile();
            int first = run(0);
            x++;
            return first * 11 + run(2);
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          x = 0;
        }

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.Object"], Box.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value4 = new Probe$Closure1_0;
          value4.x = x;
          const value = CreateDelegate({}, y => {
            const box = new Box;
            const value3 = value4.x + y | 0;
            EnsureNotNull(box).set_N(value3);
            return EnsureNotNull(box).get_N();
          }, "", "System.Func<System.Int32, System.Int32>", 1, 1);
          const value2 = value(0);
          const x2 = value4.x;
          value4.x = x2 + 1 | 0;
          return value2 * 11 + value(2) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyInterpret() => Check(
        """
        sealed class Box
        {
            public int N { get; set; }
        }

        public static int Run(int x)
        {
            System.Linq.Expressions.Expression<Func<int, int>> tree = y => new Box
            {
                N = x + y
            }.N;
            var run = tree.Compile(preferInterpretation: true);
            int sum = 0;
            foreach (int i in new[]
            {
                -1,
                0,
                1
            }

            )
                sum = sum * 5 + run(i);
            return sum;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          x = 0;
        }

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.Object"], Box.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value3 = new Probe$Closure1_0;
          value3.x = x;
          const value = CreateDelegate({}, y => {
            const box = new Box;
            const value2 = value3.x + y | 0;
            EnsureNotNull(box).set_N(value2);
            return EnsureNotNull(box).get_N();
          }, "", "System.Func<System.Int32, System.Int32>", 1, 1);
          let total = 0;
          const array = Int32Array.of(-1, 0, 1);
          for (const item of array) {
            total = total * 5 + value(item) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CoalesceCapture() => Check(
        """
        public static int Run(int x)
        {
            System.Linq.Expressions.Expression<Func<int, int>> tree = y => ((int? )(y > 0 ? null : x)) ?? y;
            var run = tree.Compile();
            int first = run(0);
            x++;
            return first * 11 + run(2);
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";

        class Probe$Closure0_0 {
          x = 0;
        }

        export function Run(x) {
          x |= 0;
          const value3 = new Probe$Closure0_0;
          value3.x = x;
          const value = CreateDelegate({}, y => (y | 0) > 0 ? y : value3.x | 0, "", "System.Func<System.Int32, System.Int32>", 1, 1);
          const value2 = value(0);
          const x2 = value3.x;
          value3.x = x2 + 1 | 0;
          return value2 * 11 + value(2) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CoalesceInterpret() => Check(
        """
        public static int Run(int x)
        {
            System.Linq.Expressions.Expression<Func<int, int>> tree = y => ((int? )(y > 0 ? null : x)) ?? y;
            var run = tree.Compile(preferInterpretation: true);
            int sum = 0;
            foreach (int i in new[]
            {
                -1,
                0,
                1
            }

            )
                sum = sum * 5 + run(i);
            return sum;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";

        class Probe$Closure0_0 {
          x = 0;
        }

        export function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const value = CreateDelegate({}, y => (y | 0) > 0 ? y : value2.x | 0, "", "System.Func<System.Int32, System.Int32>", 1, 1);
          let total = 0;
          const array = Int32Array.of(-1, 0, 1);
          for (const item of array) {
            total = total * 5 + value(item) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ShortCircuitCapture() => Check(
        """
        public static int Run(int x)
        {
            System.Linq.Expressions.Expression<Func<int, int>> tree = y => y != 0 && x / y > 0 ? 1 : 0;
            var run = tree.Compile();
            int first = run(0);
            x++;
            return first * 11 + run(2);
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";

        class Probe$Closure0_0 {
          x = 0;
        }

        export function Run(x) {
          x |= 0;
          const value3 = new Probe$Closure0_0;
          value3.x = x;
          const value = CreateDelegate({}, y => (y | 0) !== 0 && DivideInt32(value3.x, y) > 0 ? 1 : 0, "", "System.Func<System.Int32, System.Int32>", 1, 1);
          const value2 = value(0);
          const x2 = value3.x;
          value3.x = x2 + 1 | 0;
          return value2 * 11 + value(2) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ShortCircuitInterpret() => Check(
        """
        public static int Run(int x)
        {
            System.Linq.Expressions.Expression<Func<int, int>> tree = y => y != 0 && x / y > 0 ? 1 : 0;
            var run = tree.Compile(preferInterpretation: true);
            int sum = 0;
            foreach (int i in new[]
            {
                -1,
                0,
                1
            }

            )
                sum = sum * 5 + run(i);
            return sum;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";

        class Probe$Closure0_0 {
          x = 0;
        }

        export function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const value = CreateDelegate({}, y => (y | 0) !== 0 && DivideInt32(value2.x, y) > 0 ? 1 : 0, "", "System.Func<System.Int32, System.Int32>", 1, 1);
          let total = 0;
          const array = Int32Array.of(-1, 0, 1);
          for (const item of array) {
            total = total * 5 + value(item) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LiftedCapture() => Check(
        """
        public static int Run(int x)
        {
            System.Linq.Expressions.Expression<Func<int, int>> tree = y => ((int? )y + x) ?? 0;
            var run = tree.Compile();
            int first = run(0);
            x++;
            return first * 11 + run(2);
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";

        class Probe$Closure0_0 {
          x = 0;
        }

        export function Run(x) {
          x |= 0;
          const value5 = new Probe$Closure0_0;
          value5.x = x;
          const value = CreateDelegate({}, y => {
            const value4 = y | 0;
            const value3 = value5.x | 0;
            return ((value4 ?? null) === null ? null : (value3 ?? null) === null ? null : value4 + value3 | 0) ?? 0;
          }, "", "System.Func<System.Int32, System.Int32>", 1, 1);
          const value2 = value(0);
          const x2 = value5.x;
          value5.x = x2 + 1 | 0;
          return value2 * 11 + value(2) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LiftedInterpret() => Check(
        """
        public static int Run(int x)
        {
            System.Linq.Expressions.Expression<Func<int, int>> tree = y => ((int? )y + x) ?? 0;
            var run = tree.Compile(preferInterpretation: true);
            int sum = 0;
            foreach (int i in new[]
            {
                -1,
                0,
                1
            }

            )
                sum = sum * 5 + run(i);
            return sum;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";

        class Probe$Closure0_0 {
          x = 0;
        }

        export function Run(x) {
          x |= 0;
          const value4 = new Probe$Closure0_0;
          value4.x = x;
          const value = CreateDelegate({}, y => {
            const value3 = y | 0;
            const value2 = value4.x | 0;
            return ((value3 ?? null) === null ? null : (value2 ?? null) === null ? null : value3 + value2 | 0) ?? 0;
          }, "", "System.Func<System.Int32, System.Int32>", 1, 1);
          let total = 0;
          const array = Int32Array.of(-1, 0, 1);
          for (const item of array) {
            total = total * 5 + value(item) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CheckedCapture() => Check(
        """
        public static int Run(int x)
        {
            System.Linq.Expressions.Expression<Func<int, int>> tree = y => checked(x * y);
            var run = tree.Compile();
            int first = run(0);
            x++;
            return first * 11 + run(2);
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { MultiplyCheckedInt32 } from "./bcl/NumericModule.js";

        class Probe$Closure0_0 {
          x = 0;
        }

        export function Run(x) {
          x |= 0;
          const value3 = new Probe$Closure0_0;
          value3.x = x;
          const value = CreateDelegate({}, y => MultiplyCheckedInt32(value3.x, y), "", "System.Func<System.Int32, System.Int32>", 1, 1);
          const value2 = value(0);
          const x2 = value3.x;
          value3.x = x2 + 1 | 0;
          return value2 * 11 + value(2) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CheckedInterpret() => Check(
        """
        public static int Run(int x)
        {
            System.Linq.Expressions.Expression<Func<int, int>> tree = y => checked(x * y);
            var run = tree.Compile(preferInterpretation: true);
            int sum = 0;
            foreach (int i in new[]
            {
                -1,
                0,
                1
            }

            )
                sum = sum * 5 + run(i);
            return sum;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { MultiplyCheckedInt32 } from "./bcl/NumericModule.js";

        class Probe$Closure0_0 {
          x = 0;
        }

        export function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const value = CreateDelegate({}, y => MultiplyCheckedInt32(value2.x, y), "", "System.Func<System.Int32, System.Int32>", 1, 1);
          let total = 0;
          const array = Int32Array.of(-1, 0, 1);
          for (const item of array) {
            total = total * 5 + value(item) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InvokeCapture() => Check(
        """
        public static int Run(int x)
        {
            Func<int, int> f = v => v + x;
            System.Linq.Expressions.Expression<Func<int, int>> tree = y => f(y) + x;
            var run = tree.Compile();
            int first = run(0);
            x++;
            return first * 11 + run(2);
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
          f = null;
          x = 0;
          $lambda$Run$0(v) {
            return v + this.x | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value4 = new Probe$Closure0_0;
          value4.x = x;
          const callback = CreateDelegate(value4, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          value4.f = callback;
          const value = CreateDelegate({}, y => {
            const f = value4.f;
            const value3 = y;
            return EnsureNotNull(f)(value3) + value4.x | 0;
          }, "", "System.Func<System.Int32, System.Int32>", 1, 1);
          const value2 = value(0);
          const x2 = value4.x;
          value4.x = x2 + 1 | 0;
          return value2 * 11 + value(2) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InvokeInterpret() => Check(
        """
        public static int Run(int x)
        {
            Func<int, int> f = v => v + x;
            System.Linq.Expressions.Expression<Func<int, int>> tree = y => f(y) + x;
            var run = tree.Compile(preferInterpretation: true);
            int sum = 0;
            foreach (int i in new[]
            {
                -1,
                0,
                1
            }

            )
                sum = sum * 5 + run(i);
            return sum;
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
          f = null;
          x = 0;
          $lambda$Run$0(v) {
            return v + this.x | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value3 = new Probe$Closure0_0;
          value3.x = x;
          const callback = CreateDelegate(value3, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          value3.f = callback;
          const value = CreateDelegate({}, y => {
            const f = value3.f;
            const value2 = y;
            return EnsureNotNull(f)(value2) + value3.x | 0;
          }, "", "System.Func<System.Int32, System.Int32>", 1, 1);
          let total = 0;
          const array = Int32Array.of(-1, 0, 1);
          for (const item of array) {
            total = total * 5 + value(item) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ObjectCapture() => Check(
        """
        public static int Run(int x)
        {
            System.Linq.Expressions.Expression<Func<int, int>> tree = y => ((object)y is int) ? x : y;
            var run = tree.Compile();
            int first = run(0);
            x++;
            return first * 11 + run(2);
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Box, IsInstance } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          x = 0;
        }

        export function Run(x) {
          x |= 0;
          const value3 = new Probe$Closure0_0;
          value3.x = x;
          const value = CreateDelegate({}, y => IsInstance(Box("System.Int32", y, true), "System.Int32") === null ? y : value3.x, "", "System.Func<System.Int32, System.Int32>", 1, 1);
          const value2 = value(0);
          const x2 = value3.x;
          value3.x = x2 + 1 | 0;
          return value2 * 11 + value(2) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ObjectInterpret() => Check(
        """
        public static int Run(int x)
        {
            System.Linq.Expressions.Expression<Func<int, int>> tree = y => ((object)y is int) ? x : y;
            var run = tree.Compile(preferInterpretation: true);
            int sum = 0;
            foreach (int i in new[]
            {
                -1,
                0,
                1
            }

            )
                sum = sum * 5 + run(i);
            return sum;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Box, IsInstance } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          x = 0;
        }

        export function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const value = CreateDelegate({}, y => IsInstance(Box("System.Int32", y, true), "System.Int32") === null ? y : value2.x, "", "System.Func<System.Int32, System.Int32>", 1, 1);
          let total = 0;
          const array = Int32Array.of(-1, 0, 1);
          for (const item of array) {
            total = total * 5 + value(item) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task BitwiseCapture() => Check(
        """
        public static int Run(int x)
        {
            System.Linq.Expressions.Expression<Func<int, int>> tree = y => (x << y) ^ y;
            var run = tree.Compile();
            int first = run(0);
            x++;
            return first * 11 + run(2);
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";

        class Probe$Closure0_0 {
          x = 0;
        }

        export function Run(x) {
          x |= 0;
          const value3 = new Probe$Closure0_0;
          value3.x = x;
          const value = CreateDelegate({}, y => value3.x << y ^ y, "", "System.Func<System.Int32, System.Int32>", 1, 1);
          const value2 = value(0);
          const x2 = value3.x;
          value3.x = x2 + 1 | 0;
          return value2 * 11 + value(2) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task BitwiseInterpret() => Check(
        """
        public static int Run(int x)
        {
            System.Linq.Expressions.Expression<Func<int, int>> tree = y => (x << y) ^ y;
            var run = tree.Compile(preferInterpretation: true);
            int sum = 0;
            foreach (int i in new[]
            {
                -1,
                0,
                1
            }

            )
                sum = sum * 5 + run(i);
            return sum;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";

        class Probe$Closure0_0 {
          x = 0;
        }

        export function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const value = CreateDelegate({}, y => value2.x << y ^ y, "", "System.Func<System.Int32, System.Int32>", 1, 1);
          let total = 0;
          const array = Int32Array.of(-1, 0, 1);
          for (const item of array) {
            total = total * 5 + value(item) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
