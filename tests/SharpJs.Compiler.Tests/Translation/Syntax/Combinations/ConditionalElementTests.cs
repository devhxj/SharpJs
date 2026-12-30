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
        import { CreateArray, GetArrayElement } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          if (x >= 0) {
            const array = CreateArray(Int32Array, 2, "System.Int32", null);
            array[0] = x;
            array[1] = 2;
            merged = array;
          } else {
            merged = null;
          }
          const value = 0;
          if ((merged ?? null) === null) {
            return 7;
          }
          return GetArrayElement(merged, value, false) | 0;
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
        import { CreateArray, GetArrayElement } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          if ((x | 0) >= 0) {
            const array = CreateArray(Int32Array, 2, "System.Int32", null);
            array[0] = x;
            array[1] = 2;
            merged = array;
          } else {
            merged = null;
          }
          let total = 0;
          if ((merged ?? null) === null) { }
          else {
            const value2 = total;
            total = value2 + 1 | 0;
            if ((GetArrayElement(merged, value2, false) | 0) === 0) {
              const value = x + 1 | 0;
              x = value;
              if (value > 0) {
                return x;
              }
            }
          }
          return total;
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
        import { CreateArray, GetArrayElement } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          if ((x | 0) >= 0) {
            const array = CreateArray(Int32Array, 2, "System.Int32", null);
            array[0] = x;
            array[1] = 2;
            merged = array;
          } else {
            merged = null;
          }
          const value = 0;
          if ((merged ?? null) === null) { }
          else {
            const value4 = value;
            const value2 = value4 + 1 | 0;
            if ((GetArrayElement(merged, value4, false) | 0) === 0) {
              const value3 = x + 1 | 0;
              x = value3;
              if (value3 <= 0) {
                return value2;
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
        import { CreateArray, GetArrayElement } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          let merged2;
          if ((x | 0) >= 0) {
            const array = CreateArray(Int32Array, 2, "System.Int32", null);
            array[0] = x;
            array[1] = 2;
            merged = array;
          } else {
            merged = null;
          }
          let total = 0;
          if ((merged ?? null) === null) {
            merged2 = x + 1 | 0;
            x = merged2;
          } else {
            const value = total;
            total = value + 1 | 0;
            merged2 = GetArrayElement(merged, value, false) | 0;
          }
          return Math.imul(merged2, 10) + total | 0;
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
        import { CreateArray, GetArrayElement } from "./bcl/ArrayModule.js";
        import { NullableDefault } from "./bcl/NullableModule.js";

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          let merged3;
          let merged4;
          if (x >= 0) {
            const array = CreateArray(Int32Array, 2, "System.Int32", null);
            array[0] = x;
            array[1] = 2;
            merged = array;
          } else {
            merged = null;
          }
          let total = 0;
          const value5 = merged;
          if ((value5 ?? null) === null) {
            result = null;
            merged2 = result;
          } else {
            const value4 = total;
            total = value4 + 1 | 0;
            merged2 = GetArrayElement(value5, value4, false) | 0;
          }
          let value = merged2;
          if ((merged ?? null) === null) {
            result = null;
            merged3 = result;
          } else {
            const value3 = total;
            total = value3 + 1 | 0;
            merged3 = GetArrayElement(merged, value3, false) | 0;
          }
          let value2 = merged3;
          if ((value ?? null) !== null & (value2 ?? null) !== null) {
            merged4 = (value ?? 0) + (value2 ?? 0) | 0;
          } else {
            result = null;
            merged4 = result;
          }
          result = merged4;
          return NullableDefault(result, total);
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
        import { CreateArray, GetArrayElement } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          let merged2;
          if (x >= 0) {
            const array = CreateArray(Int32Array, 2, "System.Int32", null);
            array[0] = x;
            array[1] = 2;
            merged = array;
          } else {
            merged = null;
          }
          let total = 0;
          if ((merged ?? null) === null) {
            merged2 = null;
          } else {
            const value2 = total;
            total = value2 + 1 | 0;
            merged2 = GetArrayElement(merged, value2, false) | 0;
          }
          let value = merged2;
          return (value ?? null) !== null ? (value ?? 0) + total | 0 : 7;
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
        import { CreateArray, GetArrayElement } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          let merged2;
          if (x >= 0) {
            const array = CreateArray(Int32Array, 2, "System.Int32", null);
            array[0] = x;
            array[1] = 2;
            merged = array;
          } else {
            merged = null;
          }
          let total = 0;
          if ((merged ?? null) === null) {
            merged2 = null;
          } else {
            const value2 = total;
            total = value2 + 1 | 0;
            merged2 = GetArrayElement(merged, value2, false) | 0;
          }
          let value = merged2;
          if ((value ?? null) === null) {
            return x;
          }
          return ((value ?? 0) | 0) > 0 ? total : 3;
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
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          if ((x | 0) >= 0) {
            const array = CreateArray(Int32Array, 2, "System.Int32", null);
            array[0] = x;
            array[1] = 2;
            merged = array;
          } else {
            merged = null;
          }
          let total = 0;
          const value3 = merged;
          if ((value3 ?? null) !== null) {
            const value2 = total;
            total = value2 + 1 | 0;
            const value = x + 1 | 0;
            x = value;
            SetArrayElement(value3, value2, value | 0, false);
          }
          return (Math.imul((merged ?? null) === null ? 9 : GetArrayElement(merged, 0, false) | 0, 10) + x | 0) + total | 0;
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
        import { CreateArray, GetArrayElement, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          if ((x | 0) >= 0) {
            const array = CreateArray(Int32Array, 2, "System.Int32", null);
            array[0] = x;
            array[1] = 2;
            merged = array;
          } else {
            merged = null;
          }
          let total = 0;
          const value5 = merged;
          if ((value5 ?? null) !== null) {
            const value4 = total;
            total = value4 + 1 | 0;
            const reference = GetArrayElementReference(value5, value4, false);
            const value3 = reference.get();
            const value2 = x + 1 | 0;
            x = value2;
            const value = value3 + value2 | 0;
            reference.set(value | 0);
          }
          return (Math.imul((merged ?? null) === null ? 9 : GetArrayElement(merged, 0, false) | 0, 10) + x | 0) + total | 0;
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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          a = null;
          i = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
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
          x = x | 0;
          let merged;
          const value = Probe$Closure0_0.$new();
          const value3 = value;
          if (x >= 0) {
            const array = CreateArray(Int32Array, 2, "System.Int32", null);
            array[0] = x;
            array[1] = 2;
            merged = array;
          } else {
            merged = null;
          }
          value3.a = merged;
          value.i = 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/System.Nullable`1<int32>|", "System.Func<System.Nullable<System.Int32>>", 1, 0);
          let result = callback();
          const value2 = result ?? 7;
          result = callback();
          return (value2 + (result ?? 3) | 0) + value.i | 0;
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
        import { CreateArray, GetArrayElement } from "./bcl/ArrayModule.js";
        import { CreateException } from "./bcl/ExceptionModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          if (x >= 0) {
            const array2 = CreateArray(Int32Array, 2, "System.Int32", null);
            array2[0] = x;
            array2[1] = 2;
            merged = array2;
          } else {
            merged = null;
          }
          const array = merged;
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
        import { CreateArray, GetArrayElement } from "./bcl/ArrayModule.js";
        import { NullableValue } from "./bcl/NullableModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          let merged2;
          if ((x | 0) >= 0) {
            const array = CreateArray(Int32Array, 2, "System.Int32", null);
            array[0] = x;
            array[1] = 2;
            merged = array;
          } else {
            merged = null;
          }
          let total = 0;
          if ((merged ?? null) === null) {
            merged2 = null;
          } else {
            const value2 = total;
            total = value2 + 1 | 0;
            merged2 = GetArrayElement(merged, value2, false) | 0;
          }
          let result = merged2;
          result ?? 0;
          if ((result ?? null) === null) {
            const value = x + 1 | 0;
            x = value;
            result = value;
          }
          return NullableValue(result) + total | 0;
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
          x = x | 0;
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
          x = x | 0;
          let merged;
          if ((x | 0) >= 0) {
            const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
            Add(value3, x);
            Add(value3, 2);
            merged = value3;
          } else {
            merged = null;
          }
          let total = 0;
          if ((merged ?? null) === null) { }
          else {
            const value2 = total;
            total = value2 + 1 | 0;
            if ((GetItem(merged, value2) | 0) === 0) {
              const value = x + 1 | 0;
              x = value;
              if (value > 0) {
                return x;
              }
            }
          }
          return total;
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
          x = x | 0;
          let merged;
          if ((x | 0) >= 0) {
            const value5 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
            Add(value5, x);
            Add(value5, 2);
            merged = value5;
          } else {
            merged = null;
          }
          const value = 0;
          if ((merged ?? null) === null) { }
          else {
            const value4 = value;
            const value2 = value4 + 1 | 0;
            if ((GetItem(merged, value4) | 0) === 0) {
              const value3 = x + 1 | 0;
              x = value3;
              if (value3 <= 0) {
                return value2;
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
          x = x | 0;
          let merged;
          let merged2;
          if ((x | 0) >= 0) {
            const value2 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
            Add(value2, x);
            Add(value2, 2);
            merged = value2;
          } else {
            merged = null;
          }
          let total = 0;
          if ((merged ?? null) === null) {
            merged2 = x + 1 | 0;
            x = merged2;
          } else {
            const value = total;
            total = value + 1 | 0;
            merged2 = GetItem(merged, value);
          }
          return Math.imul(merged2, 10) + total | 0;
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
        import { NullableDefault } from "./bcl/NullableModule.js";

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          let merged3;
          let merged4;
          if (x >= 0) {
            const value6 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
            Add(value6, x);
            Add(value6, 2);
            merged = value6;
          } else {
            merged = null;
          }
          let total = 0;
          const value5 = merged;
          if ((value5 ?? null) === null) {
            result = null;
            merged2 = result;
          } else {
            const value4 = total;
            total = value4 + 1 | 0;
            merged2 = GetItem(value5, value4);
          }
          let value = merged2;
          if ((merged ?? null) === null) {
            result = null;
            merged3 = result;
          } else {
            const value3 = total;
            total = value3 + 1 | 0;
            merged3 = GetItem(merged, value3);
          }
          let value2 = merged3;
          if ((value ?? null) !== null & (value2 ?? null) !== null) {
            merged4 = (value ?? 0) + (value2 ?? 0) | 0;
          } else {
            result = null;
            merged4 = result;
          }
          result = merged4;
          return NullableDefault(result, total);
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
          x = x | 0;
          let merged;
          let merged2;
          if (x >= 0) {
            const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
            Add(value3, x);
            Add(value3, 2);
            merged = value3;
          } else {
            merged = null;
          }
          let total = 0;
          if ((merged ?? null) === null) {
            merged2 = null;
          } else {
            const value2 = total;
            total = value2 + 1 | 0;
            merged2 = GetItem(merged, value2);
          }
          let value = merged2;
          return (value ?? null) !== null ? (value ?? 0) + total | 0 : 7;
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
          x = x | 0;
          let merged;
          let merged2;
          if (x >= 0) {
            const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
            Add(value3, x);
            Add(value3, 2);
            merged = value3;
          } else {
            merged = null;
          }
          let total = 0;
          if ((merged ?? null) === null) {
            merged2 = null;
          } else {
            const value2 = total;
            total = value2 + 1 | 0;
            merged2 = GetItem(merged, value2);
          }
          let value = merged2;
          if ((value ?? null) === null) {
            return x;
          }
          return ((value ?? 0) | 0) > 0 ? total : 3;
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
          x = x | 0;
          let merged;
          if ((x | 0) >= 0) {
            const value4 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
            Add(value4, x);
            Add(value4, 2);
            merged = value4;
          } else {
            merged = null;
          }
          let total = 0;
          const value3 = merged;
          if ((value3 ?? null) !== null) {
            const value2 = total;
            total = value2 + 1 | 0;
            const value = x + 1 | 0;
            x = value;
            SetItem(value3, value2, value);
          }
          return (Math.imul((merged ?? null) === null ? 9 : GetItem(merged, 0), 10) + x | 0) + total | 0;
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
          x = x | 0;
          let merged;
          if ((x | 0) >= 0) {
            const value7 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
            Add(value7, x);
            Add(value7, 2);
            merged = value7;
          } else {
            merged = null;
          }
          let total = 0;
          const value6 = merged;
          if ((value6 ?? null) !== null) {
            const value = value6;
            const value5 = total;
            total = value5 + 1 | 0;
            const value2 = value5;
            const value4 = GetItem(value, value2);
            const value3 = x + 1 | 0;
            x = value3;
            SetItem(value, value2, value4 + value3 | 0);
          }
          return (Math.imul((merged ?? null) === null ? 9 : GetItem(merged, 0), 10) + x | 0) + total | 0;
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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Add, Create, GetItem } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          a = null;
          i = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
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
          x = x | 0;
          let merged;
          const value = Probe$Closure0_0.$new();
          const value4 = value;
          if (x >= 0) {
            const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
            Add(value3, x);
            Add(value3, 2);
            merged = value3;
          } else {
            merged = null;
          }
          value4.a = merged;
          value.i = 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/System.Nullable`1<int32>|", "System.Func<System.Nullable<System.Int32>>", 1, 0);
          let result = callback();
          const value2 = result ?? 7;
          result = callback();
          return (value2 + (result ?? 3) | 0) + value.i | 0;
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
          x = x | 0;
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
        import { NullableValue } from "./bcl/NullableModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          let merged2;
          if ((x | 0) >= 0) {
            const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
            Add(value3, x);
            Add(value3, 2);
            merged = value3;
          } else {
            merged = null;
          }
          let total = 0;
          if ((merged ?? null) === null) {
            merged2 = null;
          } else {
            const value2 = total;
            total = value2 + 1 | 0;
            merged2 = GetItem(merged, value2);
          }
          let result = merged2;
          result ?? 0;
          if ((result ?? null) === null) {
            const value = x + 1 | 0;
            x = value;
            result = value;
          }
          return NullableValue(result) + total | 0;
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
          x = x | 0;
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
          x = x | 0;
          let merged;
          if ((x | 0) >= 0) {
            const value3 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
            Add(value3, 0, x, "System.Int32");
            Add(value3, 1, 2, "System.Int32");
            merged = value3;
          } else {
            merged = null;
          }
          let total = 0;
          if ((merged ?? null) === null) { }
          else {
            const value2 = total;
            total = value2 + 1 | 0;
            if ((GetItem(merged, value2, "System.Int32") | 0) === 0) {
              const value = x + 1 | 0;
              x = value;
              if (value > 0) {
                return x;
              }
            }
          }
          return total;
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
          x = x | 0;
          let merged;
          if ((x | 0) >= 0) {
            const value5 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
            Add(value5, 0, x, "System.Int32");
            Add(value5, 1, 2, "System.Int32");
            merged = value5;
          } else {
            merged = null;
          }
          const value = 0;
          if ((merged ?? null) === null) { }
          else {
            const value4 = value;
            const value2 = value4 + 1 | 0;
            if ((GetItem(merged, value4, "System.Int32") | 0) === 0) {
              const value3 = x + 1 | 0;
              x = value3;
              if (value3 <= 0) {
                return value2;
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
          x = x | 0;
          let merged;
          let merged2;
          if ((x | 0) >= 0) {
            const value2 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
            Add(value2, 0, x, "System.Int32");
            Add(value2, 1, 2, "System.Int32");
            merged = value2;
          } else {
            merged = null;
          }
          let total = 0;
          if ((merged ?? null) === null) {
            merged2 = x + 1 | 0;
            x = merged2;
          } else {
            const value = total;
            total = value + 1 | 0;
            merged2 = GetItem(merged, value, "System.Int32");
          }
          return Math.imul(merged2, 10) + total | 0;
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
        import { NullableDefault } from "./bcl/NullableModule.js";

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          let merged3;
          let merged4;
          if (x >= 0) {
            const value6 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
            Add(value6, 0, x, "System.Int32");
            Add(value6, 1, 2, "System.Int32");
            merged = value6;
          } else {
            merged = null;
          }
          let total = 0;
          const value5 = merged;
          if ((value5 ?? null) === null) {
            result = null;
            merged2 = result;
          } else {
            const value4 = total;
            total = value4 + 1 | 0;
            merged2 = GetItem(value5, value4, "System.Int32");
          }
          let value = merged2;
          if ((merged ?? null) === null) {
            result = null;
            merged3 = result;
          } else {
            const value3 = total;
            total = value3 + 1 | 0;
            merged3 = GetItem(merged, value3, "System.Int32");
          }
          let value2 = merged3;
          if ((value ?? null) !== null & (value2 ?? null) !== null) {
            merged4 = (value ?? 0) + (value2 ?? 0) | 0;
          } else {
            result = null;
            merged4 = result;
          }
          result = merged4;
          return NullableDefault(result, total);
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
          x = x | 0;
          let merged;
          let merged2;
          if (x >= 0) {
            const value3 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
            Add(value3, 0, x, "System.Int32");
            Add(value3, 1, 2, "System.Int32");
            merged = value3;
          } else {
            merged = null;
          }
          let total = 0;
          if ((merged ?? null) === null) {
            merged2 = null;
          } else {
            const value2 = total;
            total = value2 + 1 | 0;
            merged2 = GetItem(merged, value2, "System.Int32");
          }
          let value = merged2;
          return (value ?? null) !== null ? (value ?? 0) + total | 0 : 7;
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
          x = x | 0;
          let merged;
          let merged2;
          if (x >= 0) {
            const value3 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
            Add(value3, 0, x, "System.Int32");
            Add(value3, 1, 2, "System.Int32");
            merged = value3;
          } else {
            merged = null;
          }
          let total = 0;
          if ((merged ?? null) === null) {
            merged2 = null;
          } else {
            const value2 = total;
            total = value2 + 1 | 0;
            merged2 = GetItem(merged, value2, "System.Int32");
          }
          let value = merged2;
          if ((value ?? null) === null) {
            return x;
          }
          return ((value ?? 0) | 0) > 0 ? total : 3;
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
          x = x | 0;
          let merged;
          if ((x | 0) >= 0) {
            const value4 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
            Add(value4, 0, x, "System.Int32");
            Add(value4, 1, 2, "System.Int32");
            merged = value4;
          } else {
            merged = null;
          }
          let total = 0;
          const value3 = merged;
          if ((value3 ?? null) !== null) {
            const value2 = total;
            total = value2 + 1 | 0;
            const value = x + 1 | 0;
            x = value;
            SetItem(value3, value2, value, "System.Int32");
          }
          return (Math.imul((merged ?? null) === null ? 9 : GetItem(merged, 0, "System.Int32"), 10) + x | 0) + total | 0;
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
          x = x | 0;
          let merged;
          if ((x | 0) >= 0) {
            const value7 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
            Add(value7, 0, x, "System.Int32");
            Add(value7, 1, 2, "System.Int32");
            merged = value7;
          } else {
            merged = null;
          }
          let total = 0;
          const value6 = merged;
          if ((value6 ?? null) !== null) {
            const value = value6;
            const value5 = total;
            total = value5 + 1 | 0;
            const value2 = value5;
            const value4 = GetItem(value, value2, "System.Int32");
            const value3 = x + 1 | 0;
            x = value3;
            SetItem(value, value2, value4 + value3 | 0, "System.Int32");
          }
          return (Math.imul((merged ?? null) === null ? 9 : GetItem(merged, 0, "System.Int32"), 10) + x | 0) + total | 0;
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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Add, Create, GetItem } from "./bcl/DictionaryT2Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          a = null;
          i = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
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
          x = x | 0;
          let merged;
          const value = Probe$Closure0_0.$new();
          const value4 = value;
          if (x >= 0) {
            const value3 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
            Add(value3, 0, x, "System.Int32");
            Add(value3, 1, 2, "System.Int32");
            merged = value3;
          } else {
            merged = null;
          }
          value4.a = merged;
          value.i = 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/System.Nullable`1<int32>|", "System.Func<System.Nullable<System.Int32>>", 1, 0);
          let result = callback();
          const value2 = result ?? 7;
          result = callback();
          return (value2 + (result ?? 3) | 0) + value.i | 0;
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
          x = x | 0;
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
        import { NullableValue } from "./bcl/NullableModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          let merged2;
          if ((x | 0) >= 0) {
            const value3 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
            Add(value3, 0, x, "System.Int32");
            Add(value3, 1, 2, "System.Int32");
            merged = value3;
          } else {
            merged = null;
          }
          let total = 0;
          if ((merged ?? null) === null) {
            merged2 = null;
          } else {
            const value2 = total;
            total = value2 + 1 | 0;
            merged2 = GetItem(merged, value2, "System.Int32");
          }
          let result = merged2;
          result ?? 0;
          if ((result ?? null) === null) {
            const value = x + 1 | 0;
            x = value;
            result = value;
          }
          return NullableValue(result) + total | 0;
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
          x = x | 0;
          let merged;
          if (x >= 0) {
            const array2 = CreateArray(null, 1, "System.Int32[]", null);
            const array = CreateArray(Int32Array, 2, "System.Int32", null);
            array[0] = x;
            array[1] = 2;
            SetArrayElement(array2, 0, array, false);
            merged = array2;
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
          x = x | 0;
          let merged;
          if ((x | 0) >= 0) {
            const array2 = CreateArray(null, 1, "System.Int32[]", null);
            const array = CreateArray(Int32Array, 2, "System.Int32", null);
            array[0] = x;
            array[1] = 2;
            SetArrayElement(array2, 0, array, false);
            merged = array2;
          } else {
            merged = null;
          }
          const result = (merged ?? null) === null ? null : GetArrayElement(merged, 0, false);
          let total = 0;
          if ((result ?? null) === null) { }
          else {
            const value2 = total;
            total = value2 + 1 | 0;
            if ((GetArrayElement(result, value2, false) | 0) === 0) {
              const value = x + 1 | 0;
              x = value;
              if (value > 0) {
                return x;
              }
            }
          }
          return total;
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
          x = x | 0;
          let merged;
          if ((x | 0) >= 0) {
            const array2 = CreateArray(null, 1, "System.Int32[]", null);
            const array = CreateArray(Int32Array, 2, "System.Int32", null);
            array[0] = x;
            array[1] = 2;
            SetArrayElement(array2, 0, array, false);
            merged = array2;
          } else {
            merged = null;
          }
          const result = (merged ?? null) === null ? null : GetArrayElement(merged, 0, false);
          const value = 0;
          if ((result ?? null) === null) { }
          else {
            const value4 = value;
            const value2 = value4 + 1 | 0;
            if ((GetArrayElement(result, value4, false) | 0) === 0) {
              const value3 = x + 1 | 0;
              x = value3;
              if (value3 <= 0) {
                return value2;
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
          x = x | 0;
          let merged;
          let merged2;
          if ((x | 0) >= 0) {
            const array2 = CreateArray(null, 1, "System.Int32[]", null);
            const array = CreateArray(Int32Array, 2, "System.Int32", null);
            array[0] = x;
            array[1] = 2;
            SetArrayElement(array2, 0, array, false);
            merged = array2;
          } else {
            merged = null;
          }
          const result = (merged ?? null) === null ? null : GetArrayElement(merged, 0, false);
          let total = 0;
          if ((result ?? null) === null) {
            merged2 = x + 1 | 0;
            x = merged2;
          } else {
            const value = total;
            total = value + 1 | 0;
            merged2 = GetArrayElement(result, value, false) | 0;
          }
          return Math.imul(merged2, 10) + total | 0;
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
        import { NullableDefault } from "./bcl/NullableModule.js";

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          let merged3;
          let merged4;
          if (x >= 0) {
            const array2 = CreateArray(null, 1, "System.Int32[]", null);
            const array = CreateArray(Int32Array, 2, "System.Int32", null);
            array[0] = x;
            array[1] = 2;
            SetArrayElement(array2, 0, array, false);
            merged = array2;
          } else {
            merged = null;
          }
          const result2 = (merged ?? null) === null ? null : GetArrayElement(merged, 0, false);
          let total = 0;
          const value5 = result2;
          if ((value5 ?? null) === null) {
            result = null;
            merged2 = result;
          } else {
            const value4 = total;
            total = value4 + 1 | 0;
            merged2 = GetArrayElement(value5, value4, false) | 0;
          }
          let value = merged2;
          if ((result2 ?? null) === null) {
            result = null;
            merged3 = result;
          } else {
            const value3 = total;
            total = value3 + 1 | 0;
            merged3 = GetArrayElement(result2, value3, false) | 0;
          }
          let value2 = merged3;
          if ((value ?? null) !== null & (value2 ?? null) !== null) {
            merged4 = (value ?? 0) + (value2 ?? 0) | 0;
          } else {
            result = null;
            merged4 = result;
          }
          result = merged4;
          return NullableDefault(result, total);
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
          x = x | 0;
          let merged;
          let merged2;
          if (x >= 0) {
            const array2 = CreateArray(null, 1, "System.Int32[]", null);
            const array = CreateArray(Int32Array, 2, "System.Int32", null);
            array[0] = x;
            array[1] = 2;
            SetArrayElement(array2, 0, array, false);
            merged = array2;
          } else {
            merged = null;
          }
          const result = (merged ?? null) === null ? null : GetArrayElement(merged, 0, false);
          let total = 0;
          if ((result ?? null) === null) {
            merged2 = null;
          } else {
            const value2 = total;
            total = value2 + 1 | 0;
            merged2 = GetArrayElement(result, value2, false) | 0;
          }
          let value = merged2;
          return (value ?? null) !== null ? (value ?? 0) + total | 0 : 7;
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
          x = x | 0;
          let merged;
          let merged2;
          if (x >= 0) {
            const array2 = CreateArray(null, 1, "System.Int32[]", null);
            const array = CreateArray(Int32Array, 2, "System.Int32", null);
            array[0] = x;
            array[1] = 2;
            SetArrayElement(array2, 0, array, false);
            merged = array2;
          } else {
            merged = null;
          }
          const result = (merged ?? null) === null ? null : GetArrayElement(merged, 0, false);
          let total = 0;
          if ((result ?? null) === null) {
            merged2 = null;
          } else {
            const value2 = total;
            total = value2 + 1 | 0;
            merged2 = GetArrayElement(result, value2, false) | 0;
          }
          let value = merged2;
          if ((value ?? null) === null) {
            return x;
          }
          return ((value ?? 0) | 0) > 0 ? total : 3;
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
          x = x | 0;
          let merged;
          if ((x | 0) >= 0) {
            const array2 = CreateArray(null, 1, "System.Int32[]", null);
            const array = CreateArray(Int32Array, 2, "System.Int32", null);
            array[0] = x;
            array[1] = 2;
            SetArrayElement(array2, 0, array, false);
            merged = array2;
          } else {
            merged = null;
          }
          const result = (merged ?? null) === null ? null : GetArrayElement(merged, 0, false);
          let total = 0;
          const value3 = result;
          if ((value3 ?? null) !== null) {
            const value2 = total;
            total = value2 + 1 | 0;
            const value = x + 1 | 0;
            x = value;
            SetArrayElement(value3, value2, value | 0, false);
          }
          return (Math.imul((result ?? null) === null ? 9 : GetArrayElement(result, 0, false) | 0, 10) + x | 0) + total | 0;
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
          x = x | 0;
          let merged;
          if ((x | 0) >= 0) {
            const array2 = CreateArray(null, 1, "System.Int32[]", null);
            const array = CreateArray(Int32Array, 2, "System.Int32", null);
            array[0] = x;
            array[1] = 2;
            SetArrayElement(array2, 0, array, false);
            merged = array2;
          } else {
            merged = null;
          }
          const result = (merged ?? null) === null ? null : GetArrayElement(merged, 0, false);
          let total = 0;
          const value5 = result;
          if ((value5 ?? null) !== null) {
            const value4 = total;
            total = value4 + 1 | 0;
            const reference = GetArrayElementReference(value5, value4, false);
            const value3 = reference.get();
            const value2 = x + 1 | 0;
            x = value2;
            const value = value3 + value2 | 0;
            reference.set(value | 0);
          }
          return (Math.imul((result ?? null) === null ? 9 : GetArrayElement(result, 0, false) | 0, 10) + x | 0) + total | 0;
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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          a = null;
          i = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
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
          x = x | 0;
          let merged;
          const value = Probe$Closure0_0.$new();
          if (x >= 0) {
            const array3 = CreateArray(null, 1, "System.Int32[]", null);
            const array2 = CreateArray(Int32Array, 2, "System.Int32", null);
            array2[0] = x;
            array2[1] = 2;
            SetArrayElement(array3, 0, array2, false);
            merged = array3;
          } else {
            merged = null;
          }
          const array = merged;
          const value3 = value;
          const result2 = (array ?? null) === null ? null : GetArrayElement(array, 0, false);
          value3.a = result2;
          value.i = 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/System.Nullable`1<int32>|", "System.Func<System.Nullable<System.Int32>>", 1, 0);
          let result = callback();
          const value2 = result ?? 7;
          result = callback();
          return (value2 + (result ?? 3) | 0) + value.i | 0;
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
          x = x | 0;
          let merged;
          if (x >= 0) {
            const array3 = CreateArray(null, 1, "System.Int32[]", null);
            const array2 = CreateArray(Int32Array, 2, "System.Int32", null);
            array2[0] = x;
            array2[1] = 2;
            SetArrayElement(array3, 0, array2, false);
            merged = array3;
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
        import { NullableValue } from "./bcl/NullableModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          let merged2;
          if ((x | 0) >= 0) {
            const array2 = CreateArray(null, 1, "System.Int32[]", null);
            const array = CreateArray(Int32Array, 2, "System.Int32", null);
            array[0] = x;
            array[1] = 2;
            SetArrayElement(array2, 0, array, false);
            merged = array2;
          } else {
            merged = null;
          }
          const result2 = (merged ?? null) === null ? null : GetArrayElement(merged, 0, false);
          let total = 0;
          if ((result2 ?? null) === null) {
            merged2 = null;
          } else {
            const value2 = total;
            total = value2 + 1 | 0;
            merged2 = GetArrayElement(result2, value2, false) | 0;
          }
          let result = merged2;
          result ?? 0;
          if ((result ?? null) === null) {
            const value = x + 1 | 0;
            x = value;
            result = value;
          }
          return NullableValue(result) + total | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
