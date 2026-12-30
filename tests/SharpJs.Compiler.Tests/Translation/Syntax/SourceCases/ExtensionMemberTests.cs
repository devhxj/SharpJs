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
          x = x | 0;
          return get_Twice(x);
        }
        export function get_Twice(n) {
          n = n | 0;
          return Math.imul(n, 2);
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
          n = n | 0;
          return n + 1 | 0;
        }
        export function Run(x) {
          x = x | 0;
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
          const value = n.get();
          n.set(value + 1 | 0);
        }
        export function Run(x) {
          x = x | 0;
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
          x = x | 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          return get_FirstItem(array);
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
          x = x | 0;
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
        export function Add(n, m) {
          n = n | 0;
          m = m | 0;
          return n + m | 0;
        }
        export function Add$b77319ee7ca2cdea(n, m) {
          n = n | 0;
          return (n + (m | 0) | 0) + 1 | 0;
        }
        export function Run(x) {
          x = x | 0;
          return Math.imul(Add(x, 2), 10) + Add$b77319ee7ca2cdea(x, 2) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
