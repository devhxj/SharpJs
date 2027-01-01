using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax.SourceCases;

public sealed class ExtensionMemberTests : SyntaxTest
{
    [Fact]
    public Task Property() => Check(
        """
        extension(int n)
        {
            public int Twice => n * 2;
        }

        public static int Run(int x)
        {
            return x.Twice;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          return get_Twice(x);
        }
        export function get_Twice(n) {
          n |= 0;
          return n * 2 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task Static() => Check(
        """
        extension(int)
        {
            public static int Next(int n) => n + 1;
        }

        public static int Run(int x)
        {
            return int.Next(x);
        }
        """,
        """
        export function Next(n) {
          n |= 0;
          return n + 1 | 0;
        }
        export function Run(x) {
          x |= 0;
          return Next(x);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task Ref() => Check(
        """
        extension(ref int n)
        {
            public void Bump() => n++;
        }

        public static int Run(int x)
        {
            x.Bump();
            return x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Bump(n) {
          n.set(n.get() + 1 | 0);
        }
        export function Run(x) {
          x |= 0;
          Bump(CreateReference(() => x, $v => {
            x = $v | 0;
          }));
          return x;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task Generic() => Check(
        """
        extension<T>(T[] values)
        {
            public T FirstItem => values[0];
        }

        public static int Run(int x)
        {
            int[] a = [x, 2];
            return a.FirstItem;
        }
        """,
        """
        import { CreateArray, GetArrayElement } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          return get_FirstItem(CreateArray(Int32Array, 2, "System.Int32", [x, 2]));
        }
        export function get_FirstItem(values) {
          return GetArrayElement(values, 0, false);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task Nullable() => Check(
        """
        extension(string s)
        {
            public int Size => s?.Length ?? -1;
        }

        public static int Run(int x)
        {
            string s = x < 0 ? null : "hi";
            return s.Size;
        }
        """,
        """
        import { NullableRead } from "./bcl/NullableModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          return get_Size(x >= 0 ? "hi" : null);
        }
        export function get_Size(s) {
          return ($nullExit => {
            try {
              return _108a0cebdc4430d6(NullableRead(s, false, false, false, $nullExit));
            } catch ($nullError) {
              if ($nullError === $nullExit) {
                return null;
              }
              throw $nullError;
            }
          })({}) ?? -1;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task Overload() => Check(
        """
        extension(int n)
        {
            public int Add(int m) => n + m;
            public int Add(long m) => n + (int)m + 1;
        }

        public static int Run(int x)
        {
            return x.Add(2) * 10 + x.Add(2L);
        }
        """,
        """
        export function Add(hash, ...args) {
          switch (hash) {
            case "26d3766c9d08ae1f":
              if (args.length === 2)
                return Add$26d3766c9d08ae1f(...args);
              break;
            case "b77319ee7ca2cdea":
              if (args.length === 2)
                return Add$b77319ee7ca2cdea(...args);
              break;
          }
          throw new globalThis.TypeError("No matching overload for Add");
        }
        export function Add$26d3766c9d08ae1f(n, m) {
          n |= 0;
          m |= 0;
          return n + m | 0;
        }
        export function Add$b77319ee7ca2cdea(n, m) {
          n |= 0;
          return n + Number(BigInt.asIntN(32, m)) + 1 | 0;
        }
        export function Run(x) {
          x |= 0;
          return Add$26d3766c9d08ae1f(x, 2) * 10 + Add$b77319ee7ca2cdea(x, 2n) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
