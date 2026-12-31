using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class ConditionalElementTests : SyntaxTest
{
    [Fact]
    public Task ArrayRead() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? null : [x, 2];
            int i = 0;
            return a?[i++] ?? 7;
        }
        """,
        """
        import { GetArrayElement } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          const result = x >= 0 ? Int32Array.of(x, 2) : null;
          const value = 0;
          if (result === null) {
            return 7;
          }
          return GetArrayElement(result, value, false) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayAnd() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? null : [x, 2];
            int i = 0;
            return a?[i++] == 0 && ++x > 0 ? x : i;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const result2 = x >= 0 ? Int32Array.of(x, 2) : null;
          let result = 0;
          if (result2 !== null) {
            result = 1;
            if (result2[0] === 0) {
              x = x + 1 | 0;
              if (x > 0) {
                return x;
              }
            }
          }
          return result;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayOr() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? null : [x, 2];
            int i = 0;
            return a?[i++] != 0 || ++x > 0 ? x : i;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const result = x >= 0 ? Int32Array.of(x, 2) : null;
          if (result !== null) {
            if (result[0] === 0) {
              x = x + 1 | 0;
              if (x <= 0) {
                return 1;
              }
            }
          }
          return x;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayCoalesce() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? null : [x, 2];
            int i = 0;
            return (a?[i++] ?? ++x) * 10 + i;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          let merged;
          const result2 = (x | 0) >= 0 ? Int32Array.of(x, 2) : null;
          let result = 0;
          if (result2 === null) {
            merged = x + 1 | 0;
            x = merged;
          } else {
            result = 1;
            merged = result2[0];
          }
          return merged * 10 + result | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayLift() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? null : [x, 2];
            int i = 0;
            return (a?[i++] + a?[i++]) ?? i;
        }
        """,
        """
        import { ThrowIndexOutOfRange } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          let merged;
          let merged2;
          const result = x >= 0 ? Int32Array.of(x, 2) : null;
          let total = 0;
          if (result === null) {
            merged = null;
          } else {
            total = 1;
            merged = result[0];
          }
          const value = merged;
          if (result === null) {
            merged2 = null;
          } else {
            const value3 = total;
            total = value3 + 1 | 0;
            merged2 = result[value3] ?? ThrowIndexOutOfRange();
          }
          const value2 = merged2;
          return (value ?? null) === null || (value2 ?? null) === null ? total : value + value2 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayPattern() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? null : [x, 2];
            int i = 0;
            return a?[i++] is int n ? n + i : 7;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          let merged;
          const result2 = x >= 0 ? Int32Array.of(x, 2) : null;
          let result = 0;
          if (result2 === null) {
            merged = null;
          } else {
            result = 1;
            merged = result2[0];
          }
          const value = merged;
          return (value ?? null) !== null ? value + result | 0 : 7;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArraySwitch() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? null : [x, 2];
            int i = 0;
            return a?[i++] switch
            {
                null => x,
                > 0 => i,
                _ => 3
            };
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          let merged;
          const result2 = x >= 0 ? Int32Array.of(x, 2) : null;
          let result = 0;
          if (result2 === null) {
            merged = null;
          } else {
            result = 1;
            merged = result2[0];
          }
          const value = merged;
          if ((value ?? null) === null) {
            return x;
          }
          return ((value ?? 0) | 0) > 0 ? result : 3;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayAssign() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? null : [x, 2];
            int i = 0;
            a?[i++] = ++x;
            return (a?[0] ?? 9) * 10 + x + i;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const result2 = x >= 0 ? Int32Array.of(x, 2) : null;
          let result = 0;
          if (result2 !== null) {
            result = 1;
            x = x + 1 | 0;
            result2[0] = x;
          }
          return (result2 === null ? 9 : result2[0]) * 10 + x + result | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayIncrement() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? null : [x, 2];
            int i = 0;
            a?[i++] += ++x;
            return (a?[0] ?? 9) * 10 + x + i;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const result2 = x >= 0 ? Int32Array.of(x, 2) : null;
          let result = 0;
          if (result2 !== null) {
            result = 1;
            const value = result2[0];
            x = x + 1 | 0;
            result2[0] = value + x;
          }
          return (result2 === null ? 9 : result2[0]) * 10 + x + result | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayLambda() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? null : [x, 2];
            int i = 0;
            Func<int?> read = () => a?[i++];
            return (read() ?? 7) + (read() ?? 3) + i;
        }
        """,
        """
        import { CreateArray, GetArrayElement } from "./bcl/ArrayModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          a = null;
          i = 0;
          $lambda$Run$0() {
            const a = EnsureNotNull(this).a;
            if ((a ?? null) === null) {
              return null;
            }
            const i = EnsureNotNull(this).i;
            EnsureNotNull(this).i = i + 1 | 0;
            return GetArrayElement(a, i, false) | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          const result = x >= 0 ? CreateArray(Int32Array, 2, "System.Int32", [x, 2]) : null;
          value.a = result;
          value.i = 0;
          return (value.$lambda$Run$0() ?? 7) + (value.$lambda$Run$0() ?? 3) + value.i | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayThrow() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? null : [x, 2];
            int i = 0;
            try
            {
                return a?[i++] ?? throw new Exception();
            }
            catch
            {
                return i;
            }
        }
        """,
        """
        import { GetArrayElement } from "./bcl/ArrayModule.js";
        import { CreateException } from "./bcl/ExceptionModule.js";

        export function Run(x) {
          x |= 0;
          const array = x >= 0 ? Int32Array.of(x, 2) : null;
          let total = 0;
          try {
            if (array === null) {
              throw CreateException(["System.Exception", "System.Object"], "Exception of type 'System.Exception' was thrown.", null, null);
            }
            const value = total;
            total = value + 1 | 0;
            return GetArrayElement(array, value, false) | 0;
          } catch ($caught) {
            return total;
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayNullable() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? null : [x, 2];
            int i = 0;
            int? n = a?[i++];
            n ??= ++x;
            return n.Value + i;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          let merged;
          const result3 = x >= 0 ? Int32Array.of(x, 2) : null;
          let result = 0;
          if (result3 === null) {
            merged = null;
          } else {
            result = 1;
            merged = result3[0];
          }
          let result2 = merged;
          result2 ??= x = x + 1 | 0;
          return result2 + result | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListRead() => Check(
        """
        public static int Run(int x)
        {
            List<int> a = x < 0 ? null : new()
            {
                x,
                2
            };
            int i = 0;
            return a?[i++] ?? 7;
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x |= 0;
          let merged;
          if (x >= 0) {
            const value2 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
            Add(value2, x);
            Add(value2, 2);
            merged = value2;
          } else {
            merged = null;
          }
          const value = 0;
          if ((merged ?? null) === null) {
            return 7;
          }
          return GetItem(merged, value);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListAnd() => Check(
        """
        public static int Run(int x)
        {
            List<int> a = x < 0 ? null : new()
            {
                x,
                2
            };
            int i = 0;
            return a?[i++] == 0 && ++x > 0 ? x : i;
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x |= 0;
          let merged;
          if (x >= 0) {
            const value = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
            Add(value, x);
            Add(value, 2);
            merged = value;
          } else {
            merged = null;
          }
          let result = 0;
          if ((merged ?? null) !== null) {
            result = 1;
            if ((GetItem(merged, 0) | 0) === 0) {
              x = x + 1 | 0;
              if (x > 0) {
                return x;
              }
            }
          }
          return result;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListOr() => Check(
        """
        public static int Run(int x)
        {
            List<int> a = x < 0 ? null : new()
            {
                x,
                2
            };
            int i = 0;
            return a?[i++] != 0 || ++x > 0 ? x : i;
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x |= 0;
          let merged;
          if (x >= 0) {
            const value = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
            Add(value, x);
            Add(value, 2);
            merged = value;
          } else {
            merged = null;
          }
          if ((merged ?? null) !== null) {
            if ((GetItem(merged, 0) | 0) === 0) {
              x = x + 1 | 0;
              if (x <= 0) {
                return 1;
              }
            }
          }
          return x;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListCoalesce() => Check(
        """
        public static int Run(int x)
        {
            List<int> a = x < 0 ? null : new()
            {
                x,
                2
            };
            int i = 0;
            return (a?[i++] ?? ++x) * 10 + i;
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x |= 0;
          let merged;
          let merged2;
          if ((x | 0) >= 0) {
            const value = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
            Add(value, x);
            Add(value, 2);
            merged = value;
          } else {
            merged = null;
          }
          let result = 0;
          if ((merged ?? null) === null) {
            merged2 = x + 1 | 0;
            x = merged2;
          } else {
            result = 1;
            merged2 = GetItem(merged, 0);
          }
          return merged2 * 10 + result | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListLift() => Check(
        """
        public static int Run(int x)
        {
            List<int> a = x < 0 ? null : new()
            {
                x,
                2
            };
            int i = 0;
            return (a?[i++] + a?[i++]) ?? i;
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x |= 0;
          let merged;
          let merged2;
          let merged3;
          if (x >= 0) {
            const value5 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
            Add(value5, x);
            Add(value5, 2);
            merged = value5;
          } else {
            merged = null;
          }
          let total = 0;
          const value4 = merged;
          if ((value4 ?? null) === null) {
            merged2 = null;
          } else {
            total = 1;
            merged2 = GetItem(value4, 0);
          }
          const value = merged2;
          if ((merged ?? null) === null) {
            merged3 = null;
          } else {
            const value3 = total;
            total = value3 + 1 | 0;
            merged3 = GetItem(merged, value3);
          }
          const value2 = merged3;
          return (value ?? null) === null || (value2 ?? null) === null ? total : value + value2 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListPattern() => Check(
        """
        public static int Run(int x)
        {
            List<int> a = x < 0 ? null : new()
            {
                x,
                2
            };
            int i = 0;
            return a?[i++] is int n ? n + i : 7;
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x |= 0;
          let merged;
          let merged2;
          if (x >= 0) {
            const value2 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
            Add(value2, x);
            Add(value2, 2);
            merged = value2;
          } else {
            merged = null;
          }
          let result = 0;
          if ((merged ?? null) === null) {
            merged2 = null;
          } else {
            result = 1;
            merged2 = GetItem(merged, 0);
          }
          const value = merged2;
          return (value ?? null) !== null ? value + result | 0 : 7;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListSwitch() => Check(
        """
        public static int Run(int x)
        {
            List<int> a = x < 0 ? null : new()
            {
                x,
                2
            };
            int i = 0;
            return a?[i++] switch
            {
                null => x,
                > 0 => i,
                _ => 3
            };
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x |= 0;
          let merged;
          let merged2;
          if (x >= 0) {
            const value2 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
            Add(value2, x);
            Add(value2, 2);
            merged = value2;
          } else {
            merged = null;
          }
          let result = 0;
          if ((merged ?? null) === null) {
            merged2 = null;
          } else {
            result = 1;
            merged2 = GetItem(merged, 0);
          }
          const value = merged2;
          if ((value ?? null) === null) {
            return x;
          }
          return ((value ?? 0) | 0) > 0 ? result : 3;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListAssign() => Check(
        """
        public static int Run(int x)
        {
            List<int> a = x < 0 ? null : new()
            {
                x,
                2
            };
            int i = 0;
            a?[i++] = ++x;
            return (a?[0] ?? 9) * 10 + x + i;
        }
        """,
        """
        import { Add, Create, GetItem, SetItem } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x |= 0;
          let merged;
          if (x >= 0) {
            const value2 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
            Add(value2, x);
            Add(value2, 2);
            merged = value2;
          } else {
            merged = null;
          }
          let result = 0;
          const value = merged;
          if ((value ?? null) !== null) {
            result = 1;
            x = x + 1 | 0;
            SetItem(value, 0, x);
          }
          return ((merged ?? null) === null ? 9 : GetItem(merged, 0)) * 10 + x + result | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListIncrement() => Check(
        """
        public static int Run(int x)
        {
            List<int> a = x < 0 ? null : new()
            {
                x,
                2
            };
            int i = 0;
            a?[i++] += ++x;
            return (a?[0] ?? 9) * 10 + x + i;
        }
        """,
        """
        import { Add, Create, GetItem, SetItem } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x |= 0;
          let merged;
          if (x >= 0) {
            const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
            Add(value3, x);
            Add(value3, 2);
            merged = value3;
          } else {
            merged = null;
          }
          let result = 0;
          const value2 = merged;
          if ((value2 ?? null) !== null) {
            result = 1;
            const value = GetItem(value2, 0);
            x = x + 1 | 0;
            SetItem(value2, 0, value + x | 0);
          }
          return ((merged ?? null) === null ? 9 : GetItem(merged, 0)) * 10 + x + result | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListLambda() => Check(
        """
        public static int Run(int x)
        {
            List<int> a = x < 0 ? null : new()
            {
                x,
                2
            };
            int i = 0;
            Func<int?> read = () => a?[i++];
            return (read() ?? 7) + (read() ?? 3) + i;
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/ListT1Module.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          a = null;
          i = 0;
          $lambda$Run$0() {
            const a = EnsureNotNull(this).a;
            if ((a ?? null) === null) {
              return null;
            }
            const i = EnsureNotNull(this).i;
            EnsureNotNull(this).i = i + 1 | 0;
            return GetItem(a, i);
          }
        }

        export function Run(x) {
          x |= 0;
          let merged;
          const value = new Probe$Closure0_0;
          if (x >= 0) {
            const value2 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
            Add(value2, x);
            Add(value2, 2);
            merged = value2;
          } else {
            merged = null;
          }
          value.a = merged;
          value.i = 0;
          return (value.$lambda$Run$0() ?? 7) + (value.$lambda$Run$0() ?? 3) + value.i | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListThrow() => Check(
        """
        public static int Run(int x)
        {
            List<int> a = x < 0 ? null : new()
            {
                x,
                2
            };
            int i = 0;
            try
            {
                return a?[i++] ?? throw new Exception();
            }
            catch
            {
                return i;
            }
        }
        """,
        """
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { Add, Create, GetItem } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x |= 0;
          let merged;
          if (x >= 0) {
            const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
            Add(value3, x);
            Add(value3, 2);
            merged = value3;
          } else {
            merged = null;
          }
          const value = merged;
          let total = 0;
          try {
            if ((value ?? null) === null) {
              throw CreateException(["System.Exception", "System.Object"], "Exception of type 'System.Exception' was thrown.", null, null);
            }
            const value2 = total;
            total = value2 + 1 | 0;
            return GetItem(value, value2);
          } catch ($caught) {
            return total;
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListNullable() => Check(
        """
        public static int Run(int x)
        {
            List<int> a = x < 0 ? null : new()
            {
                x,
                2
            };
            int i = 0;
            int? n = a?[i++];
            n ??= ++x;
            return n.Value + i;
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x |= 0;
          let merged;
          let merged2;
          if (x >= 0) {
            const value = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
            Add(value, x);
            Add(value, 2);
            merged = value;
          } else {
            merged = null;
          }
          let result = 0;
          if ((merged ?? null) === null) {
            merged2 = null;
          } else {
            result = 1;
            merged2 = GetItem(merged, 0);
          }
          let result2 = merged2;
          result2 ??= x = x + 1 | 0;
          return result2 + result | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DictionaryRead() => Check(
        """
        public static int Run(int x)
        {
            Dictionary<int, int> a = x < 0 ? null : new()
            {
                {
                    0,
                    x
                },
                {
                    1,
                    2
                }
            };
            int i = 0;
            return a?[i++] ?? 7;
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/DictionaryT2Module.js";

        export function Run(x) {
          x |= 0;
          let merged;
          if (x >= 0) {
            const value2 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
            Add(value2, 0, x, "System.Int32");
            Add(value2, 1, 2, "System.Int32");
            merged = value2;
          } else {
            merged = null;
          }
          const value = 0;
          if ((merged ?? null) === null) {
            return 7;
          }
          return GetItem(merged, value, "System.Int32");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DictionaryAnd() => Check(
        """
        public static int Run(int x)
        {
            Dictionary<int, int> a = x < 0 ? null : new()
            {
                {
                    0,
                    x
                },
                {
                    1,
                    2
                }
            };
            int i = 0;
            return a?[i++] == 0 && ++x > 0 ? x : i;
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/DictionaryT2Module.js";

        export function Run(x) {
          x |= 0;
          let merged;
          if (x >= 0) {
            const value = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
            Add(value, 0, x, "System.Int32");
            Add(value, 1, 2, "System.Int32");
            merged = value;
          } else {
            merged = null;
          }
          let result = 0;
          if ((merged ?? null) !== null) {
            result = 1;
            if ((GetItem(merged, 0, "System.Int32") | 0) === 0) {
              x = x + 1 | 0;
              if (x > 0) {
                return x;
              }
            }
          }
          return result;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DictionaryOr() => Check(
        """
        public static int Run(int x)
        {
            Dictionary<int, int> a = x < 0 ? null : new()
            {
                {
                    0,
                    x
                },
                {
                    1,
                    2
                }
            };
            int i = 0;
            return a?[i++] != 0 || ++x > 0 ? x : i;
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/DictionaryT2Module.js";

        export function Run(x) {
          x |= 0;
          let merged;
          if (x >= 0) {
            const value = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
            Add(value, 0, x, "System.Int32");
            Add(value, 1, 2, "System.Int32");
            merged = value;
          } else {
            merged = null;
          }
          if ((merged ?? null) !== null) {
            if ((GetItem(merged, 0, "System.Int32") | 0) === 0) {
              x = x + 1 | 0;
              if (x <= 0) {
                return 1;
              }
            }
          }
          return x;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DictionaryCoalesce() => Check(
        """
        public static int Run(int x)
        {
            Dictionary<int, int> a = x < 0 ? null : new()
            {
                {
                    0,
                    x
                },
                {
                    1,
                    2
                }
            };
            int i = 0;
            return (a?[i++] ?? ++x) * 10 + i;
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/DictionaryT2Module.js";

        export function Run(x) {
          x |= 0;
          let merged;
          let merged2;
          if ((x | 0) >= 0) {
            const value = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
            Add(value, 0, x, "System.Int32");
            Add(value, 1, 2, "System.Int32");
            merged = value;
          } else {
            merged = null;
          }
          let result = 0;
          if ((merged ?? null) === null) {
            merged2 = x + 1 | 0;
            x = merged2;
          } else {
            result = 1;
            merged2 = GetItem(merged, 0, "System.Int32");
          }
          return merged2 * 10 + result | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DictionaryLift() => Check(
        """
        public static int Run(int x)
        {
            Dictionary<int, int> a = x < 0 ? null : new()
            {
                {
                    0,
                    x
                },
                {
                    1,
                    2
                }
            };
            int i = 0;
            return (a?[i++] + a?[i++]) ?? i;
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/DictionaryT2Module.js";

        export function Run(x) {
          x |= 0;
          let merged;
          let merged2;
          let merged3;
          if (x >= 0) {
            const value5 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
            Add(value5, 0, x, "System.Int32");
            Add(value5, 1, 2, "System.Int32");
            merged = value5;
          } else {
            merged = null;
          }
          let total = 0;
          const value4 = merged;
          if ((value4 ?? null) === null) {
            merged2 = null;
          } else {
            total = 1;
            merged2 = GetItem(value4, 0, "System.Int32");
          }
          const value = merged2;
          if ((merged ?? null) === null) {
            merged3 = null;
          } else {
            const value3 = total;
            total = value3 + 1 | 0;
            merged3 = GetItem(merged, value3, "System.Int32");
          }
          const value2 = merged3;
          return (value ?? null) === null || (value2 ?? null) === null ? total : value + value2 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DictionaryPattern() => Check(
        """
        public static int Run(int x)
        {
            Dictionary<int, int> a = x < 0 ? null : new()
            {
                {
                    0,
                    x
                },
                {
                    1,
                    2
                }
            };
            int i = 0;
            return a?[i++] is int n ? n + i : 7;
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/DictionaryT2Module.js";

        export function Run(x) {
          x |= 0;
          let merged;
          let merged2;
          if (x >= 0) {
            const value2 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
            Add(value2, 0, x, "System.Int32");
            Add(value2, 1, 2, "System.Int32");
            merged = value2;
          } else {
            merged = null;
          }
          let result = 0;
          if ((merged ?? null) === null) {
            merged2 = null;
          } else {
            result = 1;
            merged2 = GetItem(merged, 0, "System.Int32");
          }
          const value = merged2;
          return (value ?? null) !== null ? value + result | 0 : 7;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DictionarySwitch() => Check(
        """
        public static int Run(int x)
        {
            Dictionary<int, int> a = x < 0 ? null : new()
            {
                {
                    0,
                    x
                },
                {
                    1,
                    2
                }
            };
            int i = 0;
            return a?[i++] switch
            {
                null => x,
                > 0 => i,
                _ => 3
            };
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/DictionaryT2Module.js";

        export function Run(x) {
          x |= 0;
          let merged;
          let merged2;
          if (x >= 0) {
            const value2 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
            Add(value2, 0, x, "System.Int32");
            Add(value2, 1, 2, "System.Int32");
            merged = value2;
          } else {
            merged = null;
          }
          let result = 0;
          if ((merged ?? null) === null) {
            merged2 = null;
          } else {
            result = 1;
            merged2 = GetItem(merged, 0, "System.Int32");
          }
          const value = merged2;
          if ((value ?? null) === null) {
            return x;
          }
          return ((value ?? 0) | 0) > 0 ? result : 3;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DictionaryAssign() => Check(
        """
        public static int Run(int x)
        {
            Dictionary<int, int> a = x < 0 ? null : new()
            {
                {
                    0,
                    x
                },
                {
                    1,
                    2
                }
            };
            int i = 0;
            a?[i++] = ++x;
            return (a?[0] ?? 9) * 10 + x + i;
        }
        """,
        """
        import { Add, Create, GetItem, SetItem } from "./bcl/DictionaryT2Module.js";

        export function Run(x) {
          x |= 0;
          let merged;
          if (x >= 0) {
            const value2 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
            Add(value2, 0, x, "System.Int32");
            Add(value2, 1, 2, "System.Int32");
            merged = value2;
          } else {
            merged = null;
          }
          let result = 0;
          const value = merged;
          if ((value ?? null) !== null) {
            result = 1;
            x = x + 1 | 0;
            SetItem(value, 0, x, "System.Int32");
          }
          return ((merged ?? null) === null ? 9 : GetItem(merged, 0, "System.Int32")) * 10 + x + result | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DictionaryIncrement() => Check(
        """
        public static int Run(int x)
        {
            Dictionary<int, int> a = x < 0 ? null : new()
            {
                {
                    0,
                    x
                },
                {
                    1,
                    2
                }
            };
            int i = 0;
            a?[i++] += ++x;
            return (a?[0] ?? 9) * 10 + x + i;
        }
        """,
        """
        import { Add, Create, GetItem, SetItem } from "./bcl/DictionaryT2Module.js";

        export function Run(x) {
          x |= 0;
          let merged;
          if (x >= 0) {
            const value3 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
            Add(value3, 0, x, "System.Int32");
            Add(value3, 1, 2, "System.Int32");
            merged = value3;
          } else {
            merged = null;
          }
          let result = 0;
          const value2 = merged;
          if ((value2 ?? null) !== null) {
            result = 1;
            const value = GetItem(value2, 0, "System.Int32");
            x = x + 1 | 0;
            SetItem(value2, 0, value + x | 0, "System.Int32");
          }
          return ((merged ?? null) === null ? 9 : GetItem(merged, 0, "System.Int32")) * 10 + x + result | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DictionaryLambda() => Check(
        """
        public static int Run(int x)
        {
            Dictionary<int, int> a = x < 0 ? null : new()
            {
                {
                    0,
                    x
                },
                {
                    1,
                    2
                }
            };
            int i = 0;
            Func<int?> read = () => a?[i++];
            return (read() ?? 7) + (read() ?? 3) + i;
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/DictionaryT2Module.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          a = null;
          i = 0;
          $lambda$Run$0() {
            const a = EnsureNotNull(this).a;
            if ((a ?? null) === null) {
              return null;
            }
            const i = EnsureNotNull(this).i;
            EnsureNotNull(this).i = i + 1 | 0;
            return GetItem(a, i, "System.Int32");
          }
        }

        export function Run(x) {
          x |= 0;
          let merged;
          const value = new Probe$Closure0_0;
          if (x >= 0) {
            const value2 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
            Add(value2, 0, x, "System.Int32");
            Add(value2, 1, 2, "System.Int32");
            merged = value2;
          } else {
            merged = null;
          }
          value.a = merged;
          value.i = 0;
          return (value.$lambda$Run$0() ?? 7) + (value.$lambda$Run$0() ?? 3) + value.i | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DictionaryThrow() => Check(
        """
        public static int Run(int x)
        {
            Dictionary<int, int> a = x < 0 ? null : new()
            {
                {
                    0,
                    x
                },
                {
                    1,
                    2
                }
            };
            int i = 0;
            try
            {
                return a?[i++] ?? throw new Exception();
            }
            catch
            {
                return i;
            }
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/DictionaryT2Module.js";
        import { CreateException } from "./bcl/ExceptionModule.js";

        export function Run(x) {
          x |= 0;
          let merged;
          if (x >= 0) {
            const value3 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
            Add(value3, 0, x, "System.Int32");
            Add(value3, 1, 2, "System.Int32");
            merged = value3;
          } else {
            merged = null;
          }
          const value = merged;
          let total = 0;
          try {
            if ((value ?? null) === null) {
              throw CreateException(["System.Exception", "System.Object"], "Exception of type 'System.Exception' was thrown.", null, null);
            }
            const value2 = total;
            total = value2 + 1 | 0;
            return GetItem(value, value2, "System.Int32");
          } catch ($caught) {
            return total;
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DictionaryNullable() => Check(
        """
        public static int Run(int x)
        {
            Dictionary<int, int> a = x < 0 ? null : new()
            {
                {
                    0,
                    x
                },
                {
                    1,
                    2
                }
            };
            int i = 0;
            int? n = a?[i++];
            n ??= ++x;
            return n.Value + i;
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/DictionaryT2Module.js";

        export function Run(x) {
          x |= 0;
          let merged;
          let merged2;
          if (x >= 0) {
            const value = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
            Add(value, 0, x, "System.Int32");
            Add(value, 1, 2, "System.Int32");
            merged = value;
          } else {
            merged = null;
          }
          let result = 0;
          if ((merged ?? null) === null) {
            merged2 = null;
          } else {
            result = 1;
            merged2 = GetItem(merged, 0, "System.Int32");
          }
          let result2 = merged2;
          result2 ??= x = x + 1 | 0;
          return result2 + result | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task JaggedRead() => Check(
        """
        public static int Run(int x)
        {
            int[][] data = x < 0 ? null : [[x, 2]];
            var a = data?[0];
            int i = 0;
            return a?[i++] ?? 7;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          let merged;
          if (x >= 0) {
            const array = CreateArray(null, 1, "System.Int32[]", null);
            SetArrayElement(array, 0, CreateArray(Int32Array, 2, "System.Int32", [x, 2]), false);
            merged = array;
          } else {
            merged = null;
          }
          const result = (merged ?? null) === null ? null : GetArrayElement(merged, 0, false);
          const value = 0;
          if ((result ?? null) === null) {
            return 7;
          }
          return GetArrayElement(result, value, false) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task JaggedAnd() => Check(
        """
        public static int Run(int x)
        {
            int[][] data = x < 0 ? null : [[x, 2]];
            var a = data?[0];
            int i = 0;
            return a?[i++] == 0 && ++x > 0 ? x : i;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          let merged;
          if (x >= 0) {
            const array = CreateArray(null, 1, "System.Int32[]", null);
            SetArrayElement(array, 0, CreateArray(Int32Array, 2, "System.Int32", [x, 2]), false);
            merged = array;
          } else {
            merged = null;
          }
          const result2 = (merged ?? null) === null ? null : GetArrayElement(merged, 0, false);
          let result = 0;
          if ((result2 ?? null) !== null) {
            result = 1;
            if ((GetArrayElement(result2, 0, false) | 0) === 0) {
              x = x + 1 | 0;
              if (x > 0) {
                return x;
              }
            }
          }
          return result;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task JaggedOr() => Check(
        """
        public static int Run(int x)
        {
            int[][] data = x < 0 ? null : [[x, 2]];
            var a = data?[0];
            int i = 0;
            return a?[i++] != 0 || ++x > 0 ? x : i;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          let merged;
          if (x >= 0) {
            const array = CreateArray(null, 1, "System.Int32[]", null);
            SetArrayElement(array, 0, CreateArray(Int32Array, 2, "System.Int32", [x, 2]), false);
            merged = array;
          } else {
            merged = null;
          }
          const result = (merged ?? null) === null ? null : GetArrayElement(merged, 0, false);
          if ((result ?? null) !== null) {
            if ((GetArrayElement(result, 0, false) | 0) === 0) {
              x = x + 1 | 0;
              if (x <= 0) {
                return 1;
              }
            }
          }
          return x;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task JaggedCoalesce() => Check(
        """
        public static int Run(int x)
        {
            int[][] data = x < 0 ? null : [[x, 2]];
            var a = data?[0];
            int i = 0;
            return (a?[i++] ?? ++x) * 10 + i;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          let merged;
          let merged2;
          if ((x | 0) >= 0) {
            const array = CreateArray(null, 1, "System.Int32[]", null);
            SetArrayElement(array, 0, CreateArray(Int32Array, 2, "System.Int32", [x, 2]), false);
            merged = array;
          } else {
            merged = null;
          }
          const result2 = (merged ?? null) === null ? null : GetArrayElement(merged, 0, false);
          let result = 0;
          if ((result2 ?? null) === null) {
            merged2 = x + 1 | 0;
            x = merged2;
          } else {
            result = 1;
            merged2 = GetArrayElement(result2, 0, false) | 0;
          }
          return merged2 * 10 + result | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task JaggedLift() => Check(
        """
        public static int Run(int x)
        {
            int[][] data = x < 0 ? null : [[x, 2]];
            var a = data?[0];
            int i = 0;
            return (a?[i++] + a?[i++]) ?? i;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          let merged;
          let merged2;
          let merged3;
          if (x >= 0) {
            const array = CreateArray(null, 1, "System.Int32[]", null);
            SetArrayElement(array, 0, CreateArray(Int32Array, 2, "System.Int32", [x, 2]), false);
            merged = array;
          } else {
            merged = null;
          }
          const result = (merged ?? null) === null ? null : GetArrayElement(merged, 0, false);
          let total = 0;
          if ((result ?? null) === null) {
            merged2 = null;
          } else {
            total = 1;
            merged2 = GetArrayElement(result, 0, false) | 0;
          }
          const value = merged2;
          if ((result ?? null) === null) {
            merged3 = null;
          } else {
            const value3 = total;
            total = value3 + 1 | 0;
            merged3 = GetArrayElement(result, value3, false) | 0;
          }
          const value2 = merged3;
          return (value ?? null) === null || (value2 ?? null) === null ? total : value + value2 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task JaggedPattern() => Check(
        """
        public static int Run(int x)
        {
            int[][] data = x < 0 ? null : [[x, 2]];
            var a = data?[0];
            int i = 0;
            return a?[i++] is int n ? n + i : 7;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          let merged;
          let merged2;
          if (x >= 0) {
            const array = CreateArray(null, 1, "System.Int32[]", null);
            SetArrayElement(array, 0, CreateArray(Int32Array, 2, "System.Int32", [x, 2]), false);
            merged = array;
          } else {
            merged = null;
          }
          const result2 = (merged ?? null) === null ? null : GetArrayElement(merged, 0, false);
          let result = 0;
          if ((result2 ?? null) === null) {
            merged2 = null;
          } else {
            result = 1;
            merged2 = GetArrayElement(result2, 0, false) | 0;
          }
          const value = merged2;
          return (value ?? null) !== null ? value + result | 0 : 7;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task JaggedSwitch() => Check(
        """
        public static int Run(int x)
        {
            int[][] data = x < 0 ? null : [[x, 2]];
            var a = data?[0];
            int i = 0;
            return a?[i++] switch
            {
                null => x,
                > 0 => i,
                _ => 3
            };
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          let merged;
          let merged2;
          if (x >= 0) {
            const array = CreateArray(null, 1, "System.Int32[]", null);
            SetArrayElement(array, 0, CreateArray(Int32Array, 2, "System.Int32", [x, 2]), false);
            merged = array;
          } else {
            merged = null;
          }
          const result2 = (merged ?? null) === null ? null : GetArrayElement(merged, 0, false);
          let result = 0;
          if ((result2 ?? null) === null) {
            merged2 = null;
          } else {
            result = 1;
            merged2 = GetArrayElement(result2, 0, false) | 0;
          }
          const value = merged2;
          if ((value ?? null) === null) {
            return x;
          }
          return ((value ?? 0) | 0) > 0 ? result : 3;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task JaggedAssign() => Check(
        """
        public static int Run(int x)
        {
            int[][] data = x < 0 ? null : [[x, 2]];
            var a = data?[0];
            int i = 0;
            a?[i++] = ++x;
            return (a?[0] ?? 9) * 10 + x + i;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          let merged;
          if (x >= 0) {
            const array = CreateArray(null, 1, "System.Int32[]", null);
            SetArrayElement(array, 0, CreateArray(Int32Array, 2, "System.Int32", [x, 2]), false);
            merged = array;
          } else {
            merged = null;
          }
          const result2 = (merged ?? null) === null ? null : GetArrayElement(merged, 0, false);
          let result = 0;
          if ((result2 ?? null) !== null) {
            result = 1;
            x = x + 1 | 0;
            SetArrayElement(result2, 0, x, false);
          }
          return ((result2 ?? null) === null ? 9 : GetArrayElement(result2, 0, false) | 0) * 10 + x + result | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task JaggedIncrement() => Check(
        """
        public static int Run(int x)
        {
            int[][] data = x < 0 ? null : [[x, 2]];
            var a = data?[0];
            int i = 0;
            a?[i++] += ++x;
            return (a?[0] ?? 9) * 10 + x + i;
        }
        """,
        """
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          let merged;
          if (x >= 0) {
            const array = CreateArray(null, 1, "System.Int32[]", null);
            SetArrayElement(array, 0, CreateArray(Int32Array, 2, "System.Int32", [x, 2]), false);
            merged = array;
          } else {
            merged = null;
          }
          const result2 = (merged ?? null) === null ? null : GetArrayElement(merged, 0, false);
          let result = 0;
          if ((result2 ?? null) !== null) {
            result = 1;
            const reference = GetArrayElementReference(result2, 0, false);
            const value2 = reference.get();
            x = x + 1 | 0;
            const value = value2 + x | 0;
            reference.set(value);
          }
          return ((result2 ?? null) === null ? 9 : GetArrayElement(result2, 0, false) | 0) * 10 + x + result | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task JaggedLambda() => Check(
        """
        public static int Run(int x)
        {
            int[][] data = x < 0 ? null : [[x, 2]];
            var a = data?[0];
            int i = 0;
            Func<int?> read = () => a?[i++];
            return (read() ?? 7) + (read() ?? 3) + i;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          a = null;
          i = 0;
          $lambda$Run$0() {
            const a = EnsureNotNull(this).a;
            if ((a ?? null) === null) {
              return null;
            }
            const i = EnsureNotNull(this).i;
            EnsureNotNull(this).i = i + 1 | 0;
            return GetArrayElement(a, i, false) | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          let merged;
          const value = new Probe$Closure0_0;
          if (x >= 0) {
            const array2 = CreateArray(null, 1, "System.Int32[]", null);
            SetArrayElement(array2, 0, CreateArray(Int32Array, 2, "System.Int32", [x, 2]), false);
            merged = array2;
          } else {
            merged = null;
          }
          const array = merged;
          const result = (array ?? null) === null ? null : GetArrayElement(array, 0, false);
          value.a = result;
          value.i = 0;
          return (value.$lambda$Run$0() ?? 7) + (value.$lambda$Run$0() ?? 3) + value.i | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task JaggedThrow() => Check(
        """
        public static int Run(int x)
        {
            int[][] data = x < 0 ? null : [[x, 2]];
            var a = data?[0];
            int i = 0;
            try
            {
                return a?[i++] ?? throw new Exception();
            }
            catch
            {
                return i;
            }
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { CreateException } from "./bcl/ExceptionModule.js";

        export function Run(x) {
          x |= 0;
          let merged;
          if (x >= 0) {
            const array2 = CreateArray(null, 1, "System.Int32[]", null);
            SetArrayElement(array2, 0, CreateArray(Int32Array, 2, "System.Int32", [x, 2]), false);
            merged = array2;
          } else {
            merged = null;
          }
          const array = (merged ?? null) === null ? null : GetArrayElement(merged, 0, false);
          let total = 0;
          try {
            if ((array ?? null) === null) {
              throw CreateException(["System.Exception", "System.Object"], "Exception of type 'System.Exception' was thrown.", null, null);
            }
            const value = total;
            total = value + 1 | 0;
            return GetArrayElement(array, value, false) | 0;
          } catch ($caught) {
            return total;
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task JaggedNullable() => Check(
        """
        public static int Run(int x)
        {
            int[][] data = x < 0 ? null : [[x, 2]];
            var a = data?[0];
            int i = 0;
            int? n = a?[i++];
            n ??= ++x;
            return n.Value + i;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          let merged;
          let merged2;
          if (x >= 0) {
            const array = CreateArray(null, 1, "System.Int32[]", null);
            SetArrayElement(array, 0, CreateArray(Int32Array, 2, "System.Int32", [x, 2]), false);
            merged = array;
          } else {
            merged = null;
          }
          const result3 = (merged ?? null) === null ? null : GetArrayElement(merged, 0, false);
          let result = 0;
          if ((result3 ?? null) === null) {
            merged2 = null;
          } else {
            result = 1;
            merged2 = GetArrayElement(result3, 0, false) | 0;
          }
          let result2 = merged2;
          result2 ??= x = x + 1 | 0;
          return result2 + result | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
