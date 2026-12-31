using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax.SourceCases;

public sealed class ListSpreadTests : SyntaxTest
{
    [Fact]
    public Task ArrayRepeat() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, 1, 2, x];
            List<int> b = [..a, 3, ..a];
            int sum = x;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { AsSpan, SetCount } from "./bcl/CollectionsMarshalModule.js";
        import { WithCapacity } from "./bcl/ListT1Module.js";
        import { Clone } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanItemReference, GetSpanLength, SliceSpan, SpanFromArray } from "./bcl/SpanModule.js";

        export function Run(x) {
          x |= 0;
          const array = CreateArray(Int32Array, 4, "System.Int32", [x, 1, 2, x]);
          const value = 1 + (array.length + array.length) | 0;
          const value8 = WithCapacity(value, "System.Collections.Generic.List<System.Int32>", "System.Int32");
          SetCount(value8, value, 0);
          const value2 = AsSpan(value8);
          const value3 = SpanFromArray(array);
          CopySpanTo(value3, SliceSpan(value2, 0, GetSpanLength(value3)));
          const value6 = 0 + GetSpanLength(value3) | 0;
          GetSpanItemReference(value2, value6).set(3);
          const value7 = value6 + 1 | 0;
          const value4 = SpanFromArray(array);
          CopySpanTo(value4, SliceSpan(value2, value7, GetSpanLength(value4)));
          value7 + GetSpanLength(value4) | 0;
          let total = x;
          const value5 = Clone(GetCollectionEnumerator(value8));
          try {
            while (MoveNextCollectionEnumerator(value5)) {
              total = total * 7 + GetCollectionEnumeratorCurrent(value5) | 0;
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value5);
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayBetween() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, 1, 2, x];
            List<int> b = [x++, ..a, x++];
            int sum = x;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { AsSpan, SetCount } from "./bcl/CollectionsMarshalModule.js";
        import { WithCapacity } from "./bcl/ListT1Module.js";
        import { Clone } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanItemReference, GetSpanLength, SliceSpan, SpanFromArray } from "./bcl/SpanModule.js";

        export function Run(x) {
          x |= 0;
          const array = CreateArray(Int32Array, 4, "System.Int32", [x, 1, 2, x]);
          const value7 = x;
          x = value7 + 1 | 0;
          const value = 2 + array.length | 0;
          const value6 = WithCapacity(value, "System.Collections.Generic.List<System.Int32>", "System.Int32");
          SetCount(value6, value, 0);
          const value2 = AsSpan(value6);
          GetSpanItemReference(value2, 0).set(value7 | 0);
          const value3 = SpanFromArray(array);
          CopySpanTo(value3, SliceSpan(value2, 1, GetSpanLength(value3)));
          const reference = GetSpanItemReference(value2, 1 + GetSpanLength(value3) | 0);
          const value5 = x;
          x = value5 + 1 | 0;
          reference.set(value5 | 0);
          let total = x;
          const value4 = Clone(GetCollectionEnumerator(value6));
          try {
            while (MoveNextCollectionEnumerator(value4)) {
              total = total * 7 + GetCollectionEnumeratorCurrent(value4) | 0;
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value4);
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayTrailing() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, 1, 2, x];
            List<int> b = [x, ..a];
            int sum = x;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { AsSpan, SetCount } from "./bcl/CollectionsMarshalModule.js";
        import { WithCapacity } from "./bcl/ListT1Module.js";
        import { Clone } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanItemReference, GetSpanLength, SliceSpan, SpanFromArray } from "./bcl/SpanModule.js";

        export function Run(x) {
          x |= 0;
          const array = CreateArray(Int32Array, 4, "System.Int32", [x, 1, 2, x]);
          const value = 1 + array.length | 0;
          const value5 = WithCapacity(value, "System.Collections.Generic.List<System.Int32>", "System.Int32");
          SetCount(value5, value, 0);
          const value2 = AsSpan(value5);
          GetSpanItemReference(value2, 0).set(x);
          const value3 = SpanFromArray(array);
          CopySpanTo(value3, SliceSpan(value2, 1, GetSpanLength(value3)));
          1 + GetSpanLength(value3) | 0;
          let total = x;
          const value4 = Clone(GetCollectionEnumerator(value5));
          try {
            while (MoveNextCollectionEnumerator(value4)) {
              total = total * 7 + GetCollectionEnumeratorCurrent(value4) | 0;
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value4);
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayLeading() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, 1, 2, x];
            List<int> b = [..a, x];
            int sum = x;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { AsSpan, SetCount } from "./bcl/CollectionsMarshalModule.js";
        import { WithCapacity } from "./bcl/ListT1Module.js";
        import { Clone } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanItemReference, GetSpanLength, SliceSpan, SpanFromArray } from "./bcl/SpanModule.js";

        export function Run(x) {
          x |= 0;
          const array = CreateArray(Int32Array, 4, "System.Int32", [x, 1, 2, x]);
          const value = 1 + array.length | 0;
          const value5 = WithCapacity(value, "System.Collections.Generic.List<System.Int32>", "System.Int32");
          SetCount(value5, value, 0);
          const value2 = AsSpan(value5);
          const value3 = SpanFromArray(array);
          CopySpanTo(value3, SliceSpan(value2, 0, GetSpanLength(value3)));
          GetSpanItemReference(value2, 0 + GetSpanLength(value3) | 0).set(x);
          let total = x;
          const value4 = Clone(GetCollectionEnumerator(value5));
          try {
            while (MoveNextCollectionEnumerator(value4)) {
              total = total * 7 + GetCollectionEnumeratorCurrent(value4) | 0;
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value4);
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListRepeat() => Check(
        """
        public static int Run(int x)
        {
            var a = new List<int>
            {
                x,
                1,
                2,
                x
            };
            List<int> b = [..a, 3, ..a];
            int sum = x;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { AsSpan, SetCount } from "./bcl/CollectionsMarshalModule.js";
        import { Add, Count, Create, WithCapacity } from "./bcl/ListT1Module.js";
        import { Clone } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanItemReference, GetSpanLength, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x |= 0;
          const value9 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value9, x);
          Add(value9, 1);
          Add(value9, 2);
          Add(value9, x);
          const value = 1 + (Count(value9) + Count(value9)) | 0;
          const value8 = WithCapacity(value, "System.Collections.Generic.List<System.Int32>", "System.Int32");
          SetCount(value8, value, 0);
          const value2 = AsSpan(value8);
          let value3 = AsSpan(value9);
          CopySpanTo(value3, SliceSpan(value2, 0, GetSpanLength(value3)));
          const value6 = 0 + GetSpanLength(value3) | 0;
          GetSpanItemReference(value2, value6).set(3);
          const value7 = value6 + 1 | 0;
          let value4 = AsSpan(value9);
          CopySpanTo(value4, SliceSpan(value2, value7, GetSpanLength(value4)));
          value7 + GetSpanLength(value4) | 0;
          let total = x;
          let value5 = Clone(GetCollectionEnumerator(value8));
          try {
            while (MoveNextCollectionEnumerator(value5)) {
              total = total * 7 + GetCollectionEnumeratorCurrent(value5) | 0;
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value5);
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListBetween() => Check(
        """
        public static int Run(int x)
        {
            var a = new List<int>
            {
                x,
                1,
                2,
                x
            };
            List<int> b = [x++, ..a, x++];
            int sum = x;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { AsSpan, SetCount } from "./bcl/CollectionsMarshalModule.js";
        import { Add, Count, Create, WithCapacity } from "./bcl/ListT1Module.js";
        import { Clone } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanItemReference, GetSpanLength, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x |= 0;
          const value8 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value8, x);
          Add(value8, 1);
          Add(value8, 2);
          Add(value8, x);
          const value7 = x;
          x = value7 + 1 | 0;
          const value = 2 + Count(value8) | 0;
          const value6 = WithCapacity(value, "System.Collections.Generic.List<System.Int32>", "System.Int32");
          SetCount(value6, value, 0);
          const value2 = AsSpan(value6);
          GetSpanItemReference(value2, 0).set(value7 | 0);
          let value3 = AsSpan(value8);
          CopySpanTo(value3, SliceSpan(value2, 1, GetSpanLength(value3)));
          const reference = GetSpanItemReference(value2, 1 + GetSpanLength(value3) | 0);
          const value5 = x;
          x = value5 + 1 | 0;
          reference.set(value5 | 0);
          let total = x;
          let value4 = Clone(GetCollectionEnumerator(value6));
          try {
            while (MoveNextCollectionEnumerator(value4)) {
              total = total * 7 + GetCollectionEnumeratorCurrent(value4) | 0;
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value4);
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListTrailing() => Check(
        """
        public static int Run(int x)
        {
            var a = new List<int>
            {
                x,
                1,
                2,
                x
            };
            List<int> b = [x, ..a];
            int sum = x;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { AsSpan, SetCount } from "./bcl/CollectionsMarshalModule.js";
        import { Add, Count, Create, WithCapacity } from "./bcl/ListT1Module.js";
        import { Clone } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanItemReference, GetSpanLength, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x |= 0;
          const value6 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value6, x);
          Add(value6, 1);
          Add(value6, 2);
          Add(value6, x);
          const value = 1 + Count(value6) | 0;
          const value5 = WithCapacity(value, "System.Collections.Generic.List<System.Int32>", "System.Int32");
          SetCount(value5, value, 0);
          const value2 = AsSpan(value5);
          GetSpanItemReference(value2, 0).set(x);
          let value3 = AsSpan(value6);
          CopySpanTo(value3, SliceSpan(value2, 1, GetSpanLength(value3)));
          1 + GetSpanLength(value3) | 0;
          let total = x;
          let value4 = Clone(GetCollectionEnumerator(value5));
          try {
            while (MoveNextCollectionEnumerator(value4)) {
              total = total * 7 + GetCollectionEnumeratorCurrent(value4) | 0;
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value4);
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListLeading() => Check(
        """
        public static int Run(int x)
        {
            var a = new List<int>
            {
                x,
                1,
                2,
                x
            };
            List<int> b = [..a, x];
            int sum = x;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { AsSpan, SetCount } from "./bcl/CollectionsMarshalModule.js";
        import { Add, Count, Create, WithCapacity } from "./bcl/ListT1Module.js";
        import { Clone } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanItemReference, GetSpanLength, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x |= 0;
          const value6 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value6, x);
          Add(value6, 1);
          Add(value6, 2);
          Add(value6, x);
          const value = 1 + Count(value6) | 0;
          const value5 = WithCapacity(value, "System.Collections.Generic.List<System.Int32>", "System.Int32");
          SetCount(value5, value, 0);
          const value2 = AsSpan(value5);
          let value3 = AsSpan(value6);
          CopySpanTo(value3, SliceSpan(value2, 0, GetSpanLength(value3)));
          GetSpanItemReference(value2, 0 + GetSpanLength(value3) | 0).set(x);
          let total = x;
          let value4 = Clone(GetCollectionEnumerator(value5));
          try {
            while (MoveNextCollectionEnumerator(value4)) {
              total = total * 7 + GetCollectionEnumeratorCurrent(value4) | 0;
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value4);
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StreamRepeat() => Check(
        """
        static IEnumerable<int> Items(int n)
        {
            yield return n;
            yield return 1;
            yield return n + 1;
        }

        public static int Run(int x)
        {
            var a = Items(x);
            List<int> b = [..a, 3, ..a];
            int sum = x;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Add, AddRange, Create } from "./bcl/ListT1Module.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        function Items(n) {
          return { *[Symbol.iterator]() {
            yield n;
            yield 1;
            yield n + 1 | 0;
          } };
        }
        export function Run(x) {
          x |= 0;
          const value = Items(x);
          const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          AddRange(value3, value);
          Add(value3, 3);
          AddRange(value3, value);
          let total = x;
          let value2 = Clone(GetCollectionEnumerator(value3));
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = total * 7 + GetCollectionEnumeratorCurrent(value2) | 0;
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value2);
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StreamBetween() => Check(
        """
        static IEnumerable<int> Items(int n)
        {
            yield return n;
            yield return 1;
            yield return n + 1;
        }

        public static int Run(int x)
        {
            var a = Items(x);
            List<int> b = [x++, ..a, x++];
            int sum = x;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Add, AddRange, Create } from "./bcl/ListT1Module.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        function Items(n) {
          return { *[Symbol.iterator]() {
            yield n;
            yield 1;
            yield n + 1 | 0;
          } };
        }
        export function Run(x) {
          x |= 0;
          const value = Items(x);
          const value5 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          const value4 = x;
          x = value4 + 1 | 0;
          Add(value5, value4);
          AddRange(value5, value);
          const value3 = x;
          x = value3 + 1 | 0;
          Add(value5, value3);
          let total = x;
          let value2 = Clone(GetCollectionEnumerator(value5));
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = total * 7 + GetCollectionEnumeratorCurrent(value2) | 0;
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value2);
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StreamTrailing() => Check(
        """
        static IEnumerable<int> Items(int n)
        {
            yield return n;
            yield return 1;
            yield return n + 1;
        }

        public static int Run(int x)
        {
            var a = Items(x);
            List<int> b = [x, ..a];
            int sum = x;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Add, AddRange, Create } from "./bcl/ListT1Module.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        function Items(n) {
          return { *[Symbol.iterator]() {
            yield n;
            yield 1;
            yield n + 1 | 0;
          } };
        }
        export function Run(x) {
          x |= 0;
          const value = Items(x);
          const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value3, x);
          AddRange(value3, value);
          let total = x;
          let value2 = Clone(GetCollectionEnumerator(value3));
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = total * 7 + GetCollectionEnumeratorCurrent(value2) | 0;
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value2);
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StreamLeading() => Check(
        """
        static IEnumerable<int> Items(int n)
        {
            yield return n;
            yield return 1;
            yield return n + 1;
        }

        public static int Run(int x)
        {
            var a = Items(x);
            List<int> b = [..a, x];
            int sum = x;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Add, AddRange, Create } from "./bcl/ListT1Module.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        function Items(n) {
          return { *[Symbol.iterator]() {
            yield n;
            yield 1;
            yield n + 1 | 0;
          } };
        }
        export function Run(x) {
          x |= 0;
          const value = Items(x);
          const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          AddRange(value3, value);
          Add(value3, x);
          let total = x;
          let value2 = Clone(GetCollectionEnumerator(value3));
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = total * 7 + GetCollectionEnumeratorCurrent(value2) | 0;
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value2);
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EmptyOrValuesRepeat() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? [] : [x, 1, 2];
            List<int> b = [..a, 3, ..a];
            int sum = x;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        import { CreateArray, Empty, SetArrayElement } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { AsSpan, SetCount } from "./bcl/CollectionsMarshalModule.js";
        import { WithCapacity } from "./bcl/ListT1Module.js";
        import { Clone, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanItemReference, GetSpanLength, SliceSpan, SpanFromArray } from "./bcl/SpanModule.js";

        export function Run(x) {
          x |= 0;
          let array;
          let array2;
          const value9 = array = x < 0 ? Empty("System.Int32[]", $array$int32) : (array2 = CreateArray(Int32Array, 3, "System.Int32", null), SetArrayElement(array2, 0, x, false), SetArrayElement(array2, 1, 1, false), SetArrayElement(array2, 2, 2, false), array2);
          const value = 1 + (EnsureNotNull(array).length + EnsureNotNull(value9).length) | 0;
          const value8 = WithCapacity(value, "System.Collections.Generic.List<System.Int32>", "System.Int32");
          SetCount(value8, value, 0);
          const value2 = AsSpan(value8);
          const value3 = SpanFromArray(array);
          CopySpanTo(value3, SliceSpan(value2, 0, GetSpanLength(value3)));
          const value6 = 0 + GetSpanLength(value3) | 0;
          GetSpanItemReference(value2, value6).set(3);
          const value7 = value6 + 1 | 0;
          const value4 = SpanFromArray(value9);
          CopySpanTo(value4, SliceSpan(value2, value7, GetSpanLength(value4)));
          value7 + GetSpanLength(value4) | 0;
          let total = x;
          const value5 = Clone(GetCollectionEnumerator(value8));
          try {
            while (MoveNextCollectionEnumerator(value5)) {
              total = total * 7 + GetCollectionEnumeratorCurrent(value5) | 0;
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value5);
          }
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EmptyOrValuesBetween() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? [] : [x, 1, 2];
            List<int> b = [x++, ..a, x++];
            int sum = x;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        import { CreateArray, Empty, SetArrayElement } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { AsSpan, SetCount } from "./bcl/CollectionsMarshalModule.js";
        import { WithCapacity } from "./bcl/ListT1Module.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, CreateEmptySpan, GetSpanItemReference, GetSpanLength, SliceSpan, SpanFromArray } from "./bcl/SpanModule.js";

        export function Run(x) {
          x |= 0;
          let value3 = CreateEmptySpan();
          let merged;
          if (x >= 0) {
            merged = CreateArray(Int32Array, 3, "System.Int32", null);
            SetArrayElement(merged, 0, x, false);
            SetArrayElement(merged, 1, 1, false);
            SetArrayElement(merged, 2, 2, false);
          } else {
            merged = Empty("System.Int32[]", $array$int32);
          }
          const value7 = x;
          x = value7 + 1 | 0;
          const array = merged;
          const value = 2 + EnsureNotNull(array).length | 0;
          const value6 = WithCapacity(value, "System.Collections.Generic.List<System.Int32>", "System.Int32");
          SetCount(value6, value, 0);
          const value2 = AsSpan(value6);
          GetSpanItemReference(value2, 0).set(value7 | 0);
          value3 = SpanFromArray(array);
          CopySpanTo(CreateReference(() => value3, $v => {
            value3 = $v;
          }), SliceSpan(value2, 1, GetSpanLength(value3)));
          const reference = GetSpanItemReference(value2, 1 + GetSpanLength(value3) | 0);
          const value5 = x;
          x = value5 + 1 | 0;
          reference.set(value5 | 0);
          let total = x;
          const value4 = Clone(GetCollectionEnumerator(value6));
          try {
            while (MoveNextCollectionEnumerator(value4)) {
              total = total * 7 + GetCollectionEnumeratorCurrent(value4) | 0;
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value4);
          }
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EmptyOrValuesTrailing() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? [] : [x, 1, 2];
            List<int> b = [x, ..a];
            int sum = x;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        import { CreateArray, Empty, SetArrayElement } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { AsSpan, SetCount } from "./bcl/CollectionsMarshalModule.js";
        import { WithCapacity } from "./bcl/ListT1Module.js";
        import { Clone, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanItemReference, GetSpanLength, SliceSpan, SpanFromArray } from "./bcl/SpanModule.js";

        export function Run(x) {
          x |= 0;
          let array2;
          const array = x < 0 ? Empty("System.Int32[]", $array$int32) : (array2 = CreateArray(Int32Array, 3, "System.Int32", null), SetArrayElement(array2, 0, x, false), SetArrayElement(array2, 1, 1, false), SetArrayElement(array2, 2, 2, false), array2);
          const value = 1 + EnsureNotNull(array).length | 0;
          const value5 = WithCapacity(value, "System.Collections.Generic.List<System.Int32>", "System.Int32");
          SetCount(value5, value, 0);
          const value2 = AsSpan(value5);
          GetSpanItemReference(value2, 0).set(x);
          const value3 = SpanFromArray(array);
          CopySpanTo(value3, SliceSpan(value2, 1, GetSpanLength(value3)));
          1 + GetSpanLength(value3) | 0;
          let total = x;
          const value4 = Clone(GetCollectionEnumerator(value5));
          try {
            while (MoveNextCollectionEnumerator(value4)) {
              total = total * 7 + GetCollectionEnumeratorCurrent(value4) | 0;
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value4);
          }
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EmptyOrValuesLeading() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? [] : [x, 1, 2];
            List<int> b = [..a, x];
            int sum = x;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        import { CreateArray, Empty, SetArrayElement } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { AsSpan, SetCount } from "./bcl/CollectionsMarshalModule.js";
        import { WithCapacity } from "./bcl/ListT1Module.js";
        import { Clone, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanItemReference, GetSpanLength, SliceSpan, SpanFromArray } from "./bcl/SpanModule.js";

        export function Run(x) {
          x |= 0;
          let array2;
          const array = x < 0 ? Empty("System.Int32[]", $array$int32) : (array2 = CreateArray(Int32Array, 3, "System.Int32", null), SetArrayElement(array2, 0, x, false), SetArrayElement(array2, 1, 1, false), SetArrayElement(array2, 2, 2, false), array2);
          const value = 1 + EnsureNotNull(array).length | 0;
          const value5 = WithCapacity(value, "System.Collections.Generic.List<System.Int32>", "System.Int32");
          SetCount(value5, value, 0);
          const value2 = AsSpan(value5);
          const value3 = SpanFromArray(array);
          CopySpanTo(value3, SliceSpan(value2, 0, GetSpanLength(value3)));
          GetSpanItemReference(value2, 0 + GetSpanLength(value3) | 0).set(x);
          let total = x;
          const value4 = Clone(GetCollectionEnumerator(value5));
          try {
            while (MoveNextCollectionEnumerator(value4)) {
              total = total * 7 + GetCollectionEnumeratorCurrent(value4) | 0;
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value4);
          }
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SetRepeat() => Check(
        """
        public static int Run(int x)
        {
            var a = new HashSet<int>
            {
                x,
                1,
                2,
                x
            };
            List<int> b = [..a, 3, ..a];
            int sum = x;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { AsSpan, SetCount } from "./bcl/CollectionsMarshalModule.js";
        import { Add, Count, Create } from "./bcl/HashSetT1Module.js";
        import { WithCapacity } from "./bcl/ListT1Module.js";
        import { Clone } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        export function Run(x) {
          x |= 0;
          const value8 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value8, x, "System.Int32");
          Add(value8, 1, "System.Int32");
          Add(value8, 2, "System.Int32");
          Add(value8, x, "System.Int32");
          const value = 3;
          const value2 = 1 + (Count(value8) + Count(value8)) | 0;
          const value3 = WithCapacity(value2, "System.Collections.Generic.List<System.Int32>", "System.Int32");
          SetCount(value3, value2, 0);
          const value4 = AsSpan(value3);
          let total2 = 0;
          let result = Clone(GetCollectionEnumerator(value8));
          try {
            while (MoveNextCollectionEnumerator(result)) {
              const value5 = GetCollectionEnumeratorCurrent(result);
              GetSpanItemReference(value4, total2).set(value5 | 0);
              total2 = total2 + 1 | 0;
            }
          } finally {
            DisposeCollectionEnumerator(result);
          }
          GetSpanItemReference(value4, total2).set(value);
          let total3 = total2 + 1 | 0;
          result = Clone(GetCollectionEnumerator(value8), result);
          try {
            while (MoveNextCollectionEnumerator(result)) {
              const value7 = GetCollectionEnumeratorCurrent(result);
              GetSpanItemReference(value4, total3).set(value7 | 0);
              total3 = total3 + 1 | 0;
            }
          } finally {
            DisposeCollectionEnumerator(result);
          }
          let total = x;
          let value6 = Clone(GetCollectionEnumerator(value3));
          try {
            while (MoveNextCollectionEnumerator(value6)) {
              total = total * 7 + GetCollectionEnumeratorCurrent(value6) | 0;
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value6);
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SetBetween() => Check(
        """
        public static int Run(int x)
        {
            var a = new HashSet<int>
            {
                x,
                1,
                2,
                x
            };
            List<int> b = [x++, ..a, x++];
            int sum = x;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { AsSpan, SetCount } from "./bcl/CollectionsMarshalModule.js";
        import { Add, Count, Create } from "./bcl/HashSetT1Module.js";
        import { WithCapacity } from "./bcl/ListT1Module.js";
        import { Clone } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        export function Run(x) {
          x |= 0;
          const value9 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value9, x, "System.Int32");
          Add(value9, 1, "System.Int32");
          Add(value9, 2, "System.Int32");
          Add(value9, x, "System.Int32");
          const value8 = x;
          x = value8 + 1 | 0;
          const value = 2 + Count(value9) | 0;
          const value2 = WithCapacity(value, "System.Collections.Generic.List<System.Int32>", "System.Int32");
          SetCount(value2, value, 0);
          const value3 = AsSpan(value2);
          GetSpanItemReference(value3, 0).set(value8 | 0);
          let total2 = 1;
          let value4 = Clone(GetCollectionEnumerator(value9));
          try {
            while (MoveNextCollectionEnumerator(value4)) {
              const value5 = GetCollectionEnumeratorCurrent(value4);
              GetSpanItemReference(value3, total2).set(value5 | 0);
              total2 = total2 + 1 | 0;
            }
          } finally {
            DisposeCollectionEnumerator(value4);
          }
          const reference = GetSpanItemReference(value3, total2);
          const value7 = x;
          x = value7 + 1 | 0;
          reference.set(value7 | 0);
          let total = x;
          let value6 = Clone(GetCollectionEnumerator(value2));
          try {
            while (MoveNextCollectionEnumerator(value6)) {
              total = total * 7 + GetCollectionEnumeratorCurrent(value6) | 0;
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value6);
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SetTrailing() => Check(
        """
        public static int Run(int x)
        {
            var a = new HashSet<int>
            {
                x,
                1,
                2,
                x
            };
            List<int> b = [x, ..a];
            int sum = x;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { AsSpan, SetCount } from "./bcl/CollectionsMarshalModule.js";
        import { Add, Count, Create } from "./bcl/HashSetT1Module.js";
        import { WithCapacity } from "./bcl/ListT1Module.js";
        import { Clone } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        export function Run(x) {
          x |= 0;
          const value7 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value7, x, "System.Int32");
          Add(value7, 1, "System.Int32");
          Add(value7, 2, "System.Int32");
          Add(value7, x, "System.Int32");
          const value = 1 + Count(value7) | 0;
          const value2 = WithCapacity(value, "System.Collections.Generic.List<System.Int32>", "System.Int32");
          SetCount(value2, value, 0);
          const value3 = AsSpan(value2);
          GetSpanItemReference(value3, 0).set(x);
          let total2 = 1;
          let value4 = Clone(GetCollectionEnumerator(value7));
          try {
            while (MoveNextCollectionEnumerator(value4)) {
              const value5 = GetCollectionEnumeratorCurrent(value4);
              GetSpanItemReference(value3, total2).set(value5 | 0);
              total2 = total2 + 1 | 0;
            }
          } finally {
            DisposeCollectionEnumerator(value4);
          }
          let total = x;
          let value6 = Clone(GetCollectionEnumerator(value2));
          try {
            while (MoveNextCollectionEnumerator(value6)) {
              total = total * 7 + GetCollectionEnumeratorCurrent(value6) | 0;
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value6);
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SetLeading() => Check(
        """
        public static int Run(int x)
        {
            var a = new HashSet<int>
            {
                x,
                1,
                2,
                x
            };
            List<int> b = [..a, x];
            int sum = x;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { AsSpan, SetCount } from "./bcl/CollectionsMarshalModule.js";
        import { Add, Count, Create } from "./bcl/HashSetT1Module.js";
        import { WithCapacity } from "./bcl/ListT1Module.js";
        import { Clone } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        export function Run(x) {
          x |= 0;
          const value7 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value7, x, "System.Int32");
          Add(value7, 1, "System.Int32");
          Add(value7, 2, "System.Int32");
          Add(value7, x, "System.Int32");
          const value = 1 + Count(value7) | 0;
          const value2 = WithCapacity(value, "System.Collections.Generic.List<System.Int32>", "System.Int32");
          SetCount(value2, value, 0);
          const value3 = AsSpan(value2);
          let total2 = 0;
          let value4 = Clone(GetCollectionEnumerator(value7));
          try {
            while (MoveNextCollectionEnumerator(value4)) {
              const value5 = GetCollectionEnumeratorCurrent(value4);
              GetSpanItemReference(value3, total2).set(value5 | 0);
              total2 = total2 + 1 | 0;
            }
          } finally {
            DisposeCollectionEnumerator(value4);
          }
          GetSpanItemReference(value3, total2).set(x);
          let total = x;
          let value6 = Clone(GetCollectionEnumerator(value2));
          try {
            while (MoveNextCollectionEnumerator(value6)) {
              total = total * 7 + GetCollectionEnumeratorCurrent(value6) | 0;
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value6);
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterfaceRepeat() => Check(
        """
        public static int Run(int x)
        {
            IEnumerable<int> a = new[]
            {
                x,
                2,
                1
            };
            List<int> b = [..a, 3, ..a];
            int sum = x;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Add, AddRange, Create } from "./bcl/ListT1Module.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", [x, 2, 1]);
          const value2 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          AddRange(value2, array);
          Add(value2, 3);
          AddRange(value2, array);
          let total = x;
          let value = Clone(GetCollectionEnumerator(value2));
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = total * 7 + GetCollectionEnumeratorCurrent(value) | 0;
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value);
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterfaceBetween() => Check(
        """
        public static int Run(int x)
        {
            IEnumerable<int> a = new[]
            {
                x,
                2,
                1
            };
            List<int> b = [x++, ..a, x++];
            int sum = x;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Add, AddRange, Create } from "./bcl/ListT1Module.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", [x, 2, 1]);
          const value4 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          const value3 = x;
          x = value3 + 1 | 0;
          Add(value4, value3);
          AddRange(value4, array);
          const value2 = x;
          x = value2 + 1 | 0;
          Add(value4, value2);
          let total = x;
          let value = Clone(GetCollectionEnumerator(value4));
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = total * 7 + GetCollectionEnumeratorCurrent(value) | 0;
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value);
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterfaceTrailing() => Check(
        """
        public static int Run(int x)
        {
            IEnumerable<int> a = new[]
            {
                x,
                2,
                1
            };
            List<int> b = [x, ..a];
            int sum = x;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Add, AddRange, Create } from "./bcl/ListT1Module.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", [x, 2, 1]);
          const value2 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value2, x);
          AddRange(value2, array);
          let total = x;
          let value = Clone(GetCollectionEnumerator(value2));
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = total * 7 + GetCollectionEnumeratorCurrent(value) | 0;
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value);
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterfaceLeading() => Check(
        """
        public static int Run(int x)
        {
            IEnumerable<int> a = new[]
            {
                x,
                2,
                1
            };
            List<int> b = [..a, x];
            int sum = x;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Add, AddRange, Create } from "./bcl/ListT1Module.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", [x, 2, 1]);
          const value2 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          AddRange(value2, array);
          Add(value2, x);
          let total = x;
          let value = Clone(GetCollectionEnumerator(value2));
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = total * 7 + GetCollectionEnumeratorCurrent(value) | 0;
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value);
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
