using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax.SourceCases;

public sealed class DiscardOrderTests : SyntaxTest
{
    [Fact]
    public Task DiscardFirst() => Check(
        """
        public static int Run(int x)
        {
            int Next() => ++x;
            var(_, a) = (Next(), Next());
            return a * 10 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function Next() {
            return x = x + 1 | 0;
          }
          Next();
          return Next() * 10 + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DiscardLast() => Check(
        """
        public static int Run(int x)
        {
            int Next() => ++x;
            var(a, _) = (Next(), Next());
            return a * 10 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function Next() {
            return x = x + 1 | 0;
          }
          const value = Next();
          Next();
          return value * 10 + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DiscardNested() => Check(
        """
        public static int Run(int x)
        {
            int Next() => ++x;
            var((_, a), _) = ((Next(), Next()), Next());
            return a * 10 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function Next() {
            return x = x + 1 | 0;
          }
          Next();
          const value = Next();
          Next();
          return value * 10 + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AssignExisting() => Check(
        """
        public static int Run(int x)
        {
            int Next() => ++x;
            int a;
            (_, a) = (Next(), Next());
            return a * 10 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function Next() {
            return x = x + 1 | 0;
          }
          Next();
          return Next() * 10 + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task Repeat() => Check(
        """
        public static int Run(int x)
        {
            int Next() => ++x;
            var(_, a, _) = (Next(), Next(), Next());
            return a * 10 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function Next() {
            return x = x + 1 | 0;
          }
          Next();
          const value = Next();
          Next();
          return value * 10 + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task Loop() => Check(
        """
        public static int Run(int x)
        {
            int Next() => ++x;
            int sum = 0;
            foreach (var(_, v)in new[]
            {
                (Next(), Next()),
                (Next(), Next())
            }

            )
                sum += v;
            return sum * 10 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x |= 0;
          function Next() {
            return x = x + 1 | 0;
          }
          let total = 0;
          const array = CreateArray(null, 2, "System.ValueTuple<System.Int32, System.Int32>", () => TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [0, 0]));
          SetArrayElement(array, 0, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [Next(), Next()]), true);
          SetArrayElement(array, 1, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [Next(), Next()]), true);
          for (let i = 0; i < array.length; i++) {
            total = total + TupleGet(GetArrayElement(array, i, false), 2) | 0;
          }
          return total * 10 + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task Out() => Check(
        """
        public static int Run(int x)
        {
            int Next() => ++x;
            void Both(out int a, out int b)
            {
                a = Next();
                b = Next();
            }

            Both(out _, out int y);
            return y * 10 + x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          function Both(a, b) {
            a.set(Next() | 0);
            b.set(Next() | 0);
          }
          function Next() {
            return x = x + 1 | 0;
          }
          let value;
          let value2 = 0;
          Both(CreateReference(() => value2, $v => {
            value2 = $v | 0;
          }), CreateReference(() => value, $v => {
            value = $v | 0;
          }));
          return value * 10 + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
