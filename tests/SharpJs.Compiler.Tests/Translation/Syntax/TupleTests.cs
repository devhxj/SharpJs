using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class TupleTests : SyntaxTest
{
    [Fact]
    public Task NamedFields() => Check(
        """
        public static int Run(int x)
        {
            var p = (Left: x, Right: x + 1);
            return p.Left * 10 + p.Right;
        }
        """,
        """
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          const value = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, x + 1 | 0]);
          return Math.imul(TupleGet(value, 1), 10) + TupleGet(value, 2) | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task InferredFieldName() => Check(
        """
        public static int Run(int x)
        {
            int y = x + 2;
            var p = (x, y);
            return p.y - p.x * 2;
        }
        """,
        """
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          const value = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, x + 2 | 0]);
          return TupleGet(value, 2) - Math.imul(TupleGet(value, 1), 2) | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task DeconstructWithDiscard() => Check(
        """
        public static int Run(int x)
        {
            var(a, _, b) = (x, 2, x + 1);
            return a * 10 + b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return Math.imul(x, 10) + (x + 1 | 0) | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task NestedDeconstruction() => Check(
        """
        public static int Run(int x)
        {
            var(a, (b, c)) = (x, (2, x + 3));
            return a + b * c;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x + Math.imul(2, x + 3 | 0) | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task AssignmentToExisting() => Check(
        """
        public static int Run(int x)
        {
            int a = 7;
            (a, x) = (x + 1, a + x);
            return a * 10 + x;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x + 1 | 0;
          x = 7 + x | 0;
          return Math.imul(value, 10) + x | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task TupleEquality() => Check(
        """
        public static bool Run(int x) => (x, x + 1) == (1, 2);
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x + 1 | 0;
          return x === 1 && value === 2;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task TupleInequality() => Check(
        """
        public static bool Run(int x) => (x, x + 1) != (1, 2);
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x + 1 | 0;
          return x !== 1 || value !== 2;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task TupleCopy() => Check(
        """
        public static int Run(int x)
        {
            var a = (x, 2);
            var b = a;
            b.Item1++;
            return a.Item1 * 10 + b.Item1;
        }
        """,
        """
        import { Clone } from "./bcl/RuntimeModule.js";
        import { TupleAddress, TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          const value2 = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          let copy = Clone(value2);
          const reference = TupleAddress(copy, 1, 0);
          const value = reference.get() + 1 | 0;
          reference.set(value | 0);
          return Math.imul(TupleGet(value2, 1), 10) + TupleGet(copy, 1) | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task TupleWith() => Check(
        """
        public static int Run(int x)
        {
            var a = (X: x, Y: 2);
            var b = a with
            {
                Y = x + 1
            };
            return a.Y * 10 + b.Y;
        }
        """,
        """
        import { Clone } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet, TupleSet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          const value2 = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          let copy = Clone(value2);
          TupleSet(copy, 2, x + 1 | 0, 0);
          const value = Clone(copy);
          return Math.imul(TupleGet(value2, 2), 10) + TupleGet(value, 2) | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task EighthItem() => Check(
        """
        public static int Run(int x)
        {
            var t = (1, 2, 3, 4, 5, 6, 7, x);
            return t.Item8 + t.Item1;
        }
        """,
        """
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          const value = TupleCreate("System.ValueTuple<System.Int32, System.Int32, System.Int32, System.Int32, System.Int32, System.Int32, System.Int32, System.ValueTuple<System.Int32>>", 128, [
            1,
            2,
            3,
            4,
            5,
            6,
            7,
            TupleCreate("System.ValueTuple<System.Int32>", 0, [x])
          ]);
          return TupleGet(TupleGet(value, 8), 1) + TupleGet(value, 1) | 0;
        }

        """u8,
        [-3, 0, 1, 4]);
}
