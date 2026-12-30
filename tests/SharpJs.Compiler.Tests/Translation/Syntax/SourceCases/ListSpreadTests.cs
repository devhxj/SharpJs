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
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanItemReference, GetSpanLength, SliceSpan, SpanFromArray } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let array;
          const array3 = CreateArray(Int32Array, 4, "System.Int32", null);
          array3[0] = x;
          array3[1] = 1;
          array3[2] = 2;
          array3[3] = x;
          const value11 = array = array3;
          const value = 3;
          const array2 = value11;
          const value2 = 1 + (EnsureNotNull(array).length + EnsureNotNull(array2).length | 0) | 0;
          const value10 = WithCapacity(value2, "System.Collections.Generic.List<System.Int32>", "System.Int32");
          SetCount(value10, value2, 0);
          const value3 = AsSpan(value10);
          const value4 = 0;
          let value5 = SpanFromArray(array);
          CopySpanTo(CreateReference(() => value5, $v => {
            value5 = $v;
          }), SliceSpan(value3, value4, GetSpanLength(value5)));
          const value8 = value4 + GetSpanLength(value5) | 0;
          GetSpanItemReference(value3, value8).set(value | 0);
          const value9 = value8 + 1 | 0;
          let value6 = SpanFromArray(array2);
          CopySpanTo(CreateReference(() => value6, $v => {
            value6 = $v;
          }), SliceSpan(value3, value9, GetSpanLength(value6)));
          value9 + GetSpanLength(value6) | 0;
          let total = x;
          let value7 = Clone(GetCollectionEnumerator(value10));
          try {
            while (MoveNextCollectionEnumerator(value7)) {
              total = Math.imul(total, 7) + GetCollectionEnumeratorCurrent(value7) | 0;
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value7);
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
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanItemReference, GetSpanLength, SliceSpan, SpanFromArray } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let value;
          const array2 = CreateArray(Int32Array, 4, "System.Int32", null);
          array2[0] = x;
          array2[1] = 1;
          array2[2] = 2;
          array2[3] = x;
          const value10 = x;
          x = value10 + 1 | 0;
          value = value10;
          const array = array2;
          const value2 = 2 + array.length | 0;
          const value9 = WithCapacity(value2, "System.Collections.Generic.List<System.Int32>", "System.Int32");
          SetCount(value9, value2, 0);
          const value3 = AsSpan(value9);
          const value4 = 0;
          GetSpanItemReference(value3, value4).set(value | 0);
          const value7 = value4 + 1 | 0;
          let value5 = SpanFromArray(array);
          CopySpanTo(CreateReference(() => value5, $v => {
            value5 = $v;
          }), SliceSpan(value3, value7, GetSpanLength(value5)));
          const reference = GetSpanItemReference(value3, value7 + GetSpanLength(value5) | 0);
          const value8 = x;
          x = value8 + 1 | 0;
          reference.set(value8 | 0);
          let total = x;
          let value6 = Clone(GetCollectionEnumerator(value9));
          try {
            while (MoveNextCollectionEnumerator(value6)) {
              total = Math.imul(total, 7) + GetCollectionEnumeratorCurrent(value6) | 0;
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value6);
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
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanItemReference, GetSpanLength, SliceSpan, SpanFromArray } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Int32Array, 4, "System.Int32", null);
          array2[0] = x;
          array2[1] = 1;
          array2[2] = 2;
          array2[3] = x;
          const array = array2;
          const value = 1 + array.length | 0;
          const value7 = WithCapacity(value, "System.Collections.Generic.List<System.Int32>", "System.Int32");
          SetCount(value7, value, 0);
          const value2 = AsSpan(value7);
          const value3 = 0;
          GetSpanItemReference(value2, value3).set(x | 0);
          const value6 = value3 + 1 | 0;
          let value4 = SpanFromArray(array);
          CopySpanTo(CreateReference(() => value4, $v => {
            value4 = $v;
          }), SliceSpan(value2, value6, GetSpanLength(value4)));
          value6 + GetSpanLength(value4) | 0;
          let total = x;
          let value5 = Clone(GetCollectionEnumerator(value7));
          try {
            while (MoveNextCollectionEnumerator(value5)) {
              total = Math.imul(total, 7) + GetCollectionEnumeratorCurrent(value5) | 0;
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value5);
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
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanItemReference, GetSpanLength, SliceSpan, SpanFromArray } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Int32Array, 4, "System.Int32", null);
          array2[0] = x;
          array2[1] = 1;
          array2[2] = 2;
          array2[3] = x;
          const array = array2;
          const value = 1 + array.length | 0;
          const value6 = WithCapacity(value, "System.Collections.Generic.List<System.Int32>", "System.Int32");
          SetCount(value6, value, 0);
          const value2 = AsSpan(value6);
          const value3 = 0;
          let value4 = SpanFromArray(array);
          CopySpanTo(CreateReference(() => value4, $v => {
            value4 = $v;
          }), SliceSpan(value2, value3, GetSpanLength(value4)));
          GetSpanItemReference(value2, value3 + GetSpanLength(value4) | 0).set(x | 0);
          let total = x;
          let value5 = Clone(GetCollectionEnumerator(value6));
          try {
            while (MoveNextCollectionEnumerator(value5)) {
              total = Math.imul(total, 7) + GetCollectionEnumeratorCurrent(value5) | 0;
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value5);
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
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanItemReference, GetSpanLength, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const value13 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value13, x);
          Add(value13, 1);
          Add(value13, 2);
          Add(value13, x);
          const value14 = value13;
          const value = value14;
          const value2 = 3;
          const value3 = value14;
          const value4 = 1 + (Count(value) + Count(value3) | 0) | 0;
          const value12 = WithCapacity(value4, "System.Collections.Generic.List<System.Int32>", "System.Int32");
          SetCount(value12, value4, 0);
          const value5 = AsSpan(value12);
          const value6 = 0;
          let value7 = AsSpan(value);
          CopySpanTo(CreateReference(() => value7, $v => {
            value7 = $v;
          }), SliceSpan(value5, value6, GetSpanLength(value7)));
          const value10 = value6 + GetSpanLength(value7) | 0;
          GetSpanItemReference(value5, value10).set(value2 | 0);
          const value11 = value10 + 1 | 0;
          let value8 = AsSpan(value3);
          CopySpanTo(CreateReference(() => value8, $v => {
            value8 = $v;
          }), SliceSpan(value5, value11, GetSpanLength(value8)));
          value11 + GetSpanLength(value8) | 0;
          let total = x;
          let value9 = Clone(GetCollectionEnumerator(value12));
          try {
            while (MoveNextCollectionEnumerator(value9)) {
              total = Math.imul(total, 7) + GetCollectionEnumeratorCurrent(value9) | 0;
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value9);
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
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanItemReference, GetSpanLength, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const value12 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value12, x);
          Add(value12, 1);
          Add(value12, 2);
          Add(value12, x);
          const value11 = x;
          x = value11 + 1 | 0;
          const value = value11;
          const value2 = value12;
          const value3 = 2 + Count(value2) | 0;
          const value10 = WithCapacity(value3, "System.Collections.Generic.List<System.Int32>", "System.Int32");
          SetCount(value10, value3, 0);
          const value4 = AsSpan(value10);
          const value5 = 0;
          GetSpanItemReference(value4, value5).set(value | 0);
          const value8 = value5 + 1 | 0;
          let value6 = AsSpan(value2);
          CopySpanTo(CreateReference(() => value6, $v => {
            value6 = $v;
          }), SliceSpan(value4, value8, GetSpanLength(value6)));
          const reference = GetSpanItemReference(value4, value8 + GetSpanLength(value6) | 0);
          const value9 = x;
          x = value9 + 1 | 0;
          reference.set(value9 | 0);
          let total = x;
          let value7 = Clone(GetCollectionEnumerator(value10));
          try {
            while (MoveNextCollectionEnumerator(value7)) {
              total = Math.imul(total, 7) + GetCollectionEnumeratorCurrent(value7) | 0;
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value7);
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
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanItemReference, GetSpanLength, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const value9 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value9, x);
          Add(value9, 1);
          Add(value9, 2);
          Add(value9, x);
          const value = value9;
          const value2 = 1 + Count(value) | 0;
          const value8 = WithCapacity(value2, "System.Collections.Generic.List<System.Int32>", "System.Int32");
          SetCount(value8, value2, 0);
          const value3 = AsSpan(value8);
          const value4 = 0;
          GetSpanItemReference(value3, value4).set(x | 0);
          const value7 = value4 + 1 | 0;
          let value5 = AsSpan(value);
          CopySpanTo(CreateReference(() => value5, $v => {
            value5 = $v;
          }), SliceSpan(value3, value7, GetSpanLength(value5)));
          value7 + GetSpanLength(value5) | 0;
          let total = x;
          let value6 = Clone(GetCollectionEnumerator(value8));
          try {
            while (MoveNextCollectionEnumerator(value6)) {
              total = Math.imul(total, 7) + GetCollectionEnumeratorCurrent(value6) | 0;
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value6);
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
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanItemReference, GetSpanLength, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const value8 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value8, x);
          Add(value8, 1);
          Add(value8, 2);
          Add(value8, x);
          const value = value8;
          const value2 = 1 + Count(value) | 0;
          const value7 = WithCapacity(value2, "System.Collections.Generic.List<System.Int32>", "System.Int32");
          SetCount(value7, value2, 0);
          const value3 = AsSpan(value7);
          const value4 = 0;
          let value5 = AsSpan(value);
          CopySpanTo(CreateReference(() => value5, $v => {
            value5 = $v;
          }), SliceSpan(value3, value4, GetSpanLength(value5)));
          GetSpanItemReference(value3, value4 + GetSpanLength(value5) | 0).set(x | 0);
          let total = x;
          let value6 = Clone(GetCollectionEnumerator(value7));
          try {
            while (MoveNextCollectionEnumerator(value6)) {
              total = Math.imul(total, 7) + GetCollectionEnumeratorCurrent(value6) | 0;
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value6);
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
          x = x | 0;
          const value = Items(x);
          const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          AddRange(value3, value);
          Add(value3, 3);
          AddRange(value3, value);
          let total = x;
          let value2 = Clone(GetCollectionEnumerator(value3));
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = Math.imul(total, 7) + GetCollectionEnumeratorCurrent(value2) | 0;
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
          x = x | 0;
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
              total = Math.imul(total, 7) + GetCollectionEnumeratorCurrent(value2) | 0;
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
          x = x | 0;
          const value = Items(x);
          const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value3, x);
          AddRange(value3, value);
          let total = x;
          let value2 = Clone(GetCollectionEnumerator(value3));
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = Math.imul(total, 7) + GetCollectionEnumeratorCurrent(value2) | 0;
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
          x = x | 0;
          const value = Items(x);
          const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          AddRange(value3, value);
          Add(value3, x);
          let total = x;
          let value2 = Clone(GetCollectionEnumerator(value3));
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = Math.imul(total, 7) + GetCollectionEnumeratorCurrent(value2) | 0;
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
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanItemReference, GetSpanLength, SliceSpan, SpanFromArray } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let array;
          let array3;
          const value11 = array = x < 0 ? Empty("System.Int32[]", $array$int32) : (array3 = CreateArray(Int32Array, 3, "System.Int32", null), SetArrayElement(array3, 0, x | 0, false), SetArrayElement(array3, 1, 1, false), SetArrayElement(array3, 2, 2, false), array3);
          const value = 3;
          const array2 = value11;
          const value2 = 1 + (EnsureNotNull(array).length + EnsureNotNull(array2).length | 0) | 0;
          const value10 = WithCapacity(value2, "System.Collections.Generic.List<System.Int32>", "System.Int32");
          SetCount(value10, value2, 0);
          const value3 = AsSpan(value10);
          const value4 = 0;
          let value5 = SpanFromArray(array);
          CopySpanTo(CreateReference(() => value5, $v => {
            value5 = $v;
          }), SliceSpan(value3, value4, GetSpanLength(value5)));
          const value8 = value4 + GetSpanLength(value5) | 0;
          GetSpanItemReference(value3, value8).set(value | 0);
          const value9 = value8 + 1 | 0;
          let value6 = SpanFromArray(array2);
          CopySpanTo(CreateReference(() => value6, $v => {
            value6 = $v;
          }), SliceSpan(value3, value9, GetSpanLength(value6)));
          value9 + GetSpanLength(value6) | 0;
          let total = x;
          let value7 = Clone(GetCollectionEnumerator(value10));
          try {
            while (MoveNextCollectionEnumerator(value7)) {
              total = Math.imul(total, 7) + GetCollectionEnumeratorCurrent(value7) | 0;
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value7);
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
          x = x | 0;
          let value5 = CreateEmptySpan();
          let merged;
          if (x >= 0) {
            merged = CreateArray(Int32Array, 3, "System.Int32", null);
            SetArrayElement(merged, 0, x | 0, false);
            SetArrayElement(merged, 1, 1, false);
            SetArrayElement(merged, 2, 2, false);
          } else {
            merged = Empty("System.Int32[]", $array$int32);
          }
          const value10 = x;
          x = value10 + 1 | 0;
          const value = value10;
          const array = merged;
          const value2 = 2 + EnsureNotNull(array).length | 0;
          const value9 = WithCapacity(value2, "System.Collections.Generic.List<System.Int32>", "System.Int32");
          SetCount(value9, value2, 0);
          const value3 = AsSpan(value9);
          const value4 = 0;
          GetSpanItemReference(value3, value4).set(value | 0);
          const value7 = value4 + 1 | 0;
          value5 = SpanFromArray(array);
          CopySpanTo(CreateReference(() => value5, $v => {
            value5 = $v;
          }), SliceSpan(value3, value7, GetSpanLength(value5)));
          const reference = GetSpanItemReference(value3, value7 + GetSpanLength(value5) | 0);
          const value8 = x;
          x = value8 + 1 | 0;
          reference.set(value8 | 0);
          let total = x;
          let value6 = Clone(GetCollectionEnumerator(value9));
          try {
            while (true) {
              if (!MoveNextCollectionEnumerator(value6)) {
                break;
              }
              total = Math.imul(total, 7) + GetCollectionEnumeratorCurrent(value6) | 0;
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value6);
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
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanItemReference, GetSpanLength, SliceSpan, SpanFromArray } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let array2;
          const array = x < 0 ? Empty("System.Int32[]", $array$int32) : (array2 = CreateArray(Int32Array, 3, "System.Int32", null), SetArrayElement(array2, 0, x | 0, false), SetArrayElement(array2, 1, 1, false), SetArrayElement(array2, 2, 2, false), array2);
          const value = 1 + EnsureNotNull(array).length | 0;
          const value7 = WithCapacity(value, "System.Collections.Generic.List<System.Int32>", "System.Int32");
          SetCount(value7, value, 0);
          const value2 = AsSpan(value7);
          const value3 = 0;
          GetSpanItemReference(value2, value3).set(x | 0);
          const value6 = value3 + 1 | 0;
          let value4 = SpanFromArray(array);
          CopySpanTo(CreateReference(() => value4, $v => {
            value4 = $v;
          }), SliceSpan(value2, value6, GetSpanLength(value4)));
          value6 + GetSpanLength(value4) | 0;
          let total = x;
          let value5 = Clone(GetCollectionEnumerator(value7));
          try {
            while (MoveNextCollectionEnumerator(value5)) {
              total = Math.imul(total, 7) + GetCollectionEnumeratorCurrent(value5) | 0;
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
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanItemReference, GetSpanLength, SliceSpan, SpanFromArray } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let array;
          let array2;
          array = x < 0 ? Empty("System.Int32[]", $array$int32) : (array2 = CreateArray(Int32Array, 3, "System.Int32", null), SetArrayElement(array2, 0, x | 0, false), SetArrayElement(array2, 1, 1, false), SetArrayElement(array2, 2, 2, false), array2);
          const value = 1 + EnsureNotNull(array).length | 0;
          const value6 = WithCapacity(value, "System.Collections.Generic.List<System.Int32>", "System.Int32");
          SetCount(value6, value, 0);
          const value2 = AsSpan(value6);
          const value3 = 0;
          let value4 = SpanFromArray(array);
          CopySpanTo(CreateReference(() => value4, $v => {
            value4 = $v;
          }), SliceSpan(value2, value3, GetSpanLength(value4)));
          GetSpanItemReference(value2, value3 + GetSpanLength(value4) | 0).set(x | 0);
          let total = x;
          let value5 = Clone(GetCollectionEnumerator(value6));
          try {
            while (MoveNextCollectionEnumerator(value5)) {
              total = Math.imul(total, 7) + GetCollectionEnumeratorCurrent(value5) | 0;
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
          x = x | 0;
          const value11 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value11, x, "System.Int32");
          Add(value11, 1, "System.Int32");
          Add(value11, 2, "System.Int32");
          Add(value11, x, "System.Int32");
          const value12 = value11;
          const value = value12;
          const value2 = 3;
          const value3 = value12;
          const value4 = 1 + (Count(value) + Count(value3) | 0) | 0;
          const value5 = WithCapacity(value4, "System.Collections.Generic.List<System.Int32>", "System.Int32");
          SetCount(value5, value4, 0);
          const value6 = AsSpan(value5);
          let total2 = 0;
          let result = Clone(GetCollectionEnumerator(value));
          try {
            while (MoveNextCollectionEnumerator(result)) {
              const value7 = GetCollectionEnumeratorCurrent(result);
              GetSpanItemReference(value6, total2).set(value7 | 0);
              total2 = total2 + 1 | 0;
            }
          } finally {
            DisposeCollectionEnumerator(result);
          }
          GetSpanItemReference(value6, total2).set(value2 | 0);
          let total3 = total2 + 1 | 0;
          result = Clone(GetCollectionEnumerator(value3), result);
          try {
            while (MoveNextCollectionEnumerator(result)) {
              const value9 = GetCollectionEnumeratorCurrent(result);
              GetSpanItemReference(value6, total3).set(value9 | 0);
              total3 = total3 + 1 | 0;
            }
          } finally {
            DisposeCollectionEnumerator(result);
          }
          const value10 = value5;
          let total = x;
          let value8 = Clone(GetCollectionEnumerator(value10));
          try {
            while (MoveNextCollectionEnumerator(value8)) {
              total = Math.imul(total, 7) + GetCollectionEnumeratorCurrent(value8) | 0;
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value8);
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
          x = x | 0;
          const value13 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value13, x, "System.Int32");
          Add(value13, 1, "System.Int32");
          Add(value13, 2, "System.Int32");
          Add(value13, x, "System.Int32");
          const value12 = x;
          x = value12 + 1 | 0;
          const value = value12;
          const value2 = value13;
          const value3 = 2 + Count(value2) | 0;
          const value4 = WithCapacity(value3, "System.Collections.Generic.List<System.Int32>", "System.Int32");
          SetCount(value4, value3, 0);
          const value5 = AsSpan(value4);
          const value6 = 0;
          GetSpanItemReference(value5, value6).set(value | 0);
          let total2 = value6 + 1 | 0;
          let value7 = Clone(GetCollectionEnumerator(value2));
          try {
            while (MoveNextCollectionEnumerator(value7)) {
              const value8 = GetCollectionEnumeratorCurrent(value7);
              GetSpanItemReference(value5, total2).set(value8 | 0);
              total2 = total2 + 1 | 0;
            }
          } finally {
            DisposeCollectionEnumerator(value7);
          }
          const reference = GetSpanItemReference(value5, total2);
          const value11 = x;
          x = value11 + 1 | 0;
          reference.set(value11 | 0);
          const value10 = value4;
          let total = x;
          let value9 = Clone(GetCollectionEnumerator(value10));
          try {
            while (MoveNextCollectionEnumerator(value9)) {
              total = Math.imul(total, 7) + GetCollectionEnumeratorCurrent(value9) | 0;
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value9);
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
          x = x | 0;
          const value10 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value10, x, "System.Int32");
          Add(value10, 1, "System.Int32");
          Add(value10, 2, "System.Int32");
          Add(value10, x, "System.Int32");
          const value = value10;
          const value2 = 1 + Count(value) | 0;
          const value3 = WithCapacity(value2, "System.Collections.Generic.List<System.Int32>", "System.Int32");
          SetCount(value3, value2, 0);
          const value4 = AsSpan(value3);
          const value5 = 0;
          GetSpanItemReference(value4, value5).set(x | 0);
          let total2 = value5 + 1 | 0;
          let value6 = Clone(GetCollectionEnumerator(value));
          try {
            while (MoveNextCollectionEnumerator(value6)) {
              const value7 = GetCollectionEnumeratorCurrent(value6);
              GetSpanItemReference(value4, total2).set(value7 | 0);
              total2 = total2 + 1 | 0;
            }
          } finally {
            DisposeCollectionEnumerator(value6);
          }
          const value9 = value3;
          let total = x;
          let value8 = Clone(GetCollectionEnumerator(value9));
          try {
            while (MoveNextCollectionEnumerator(value8)) {
              total = Math.imul(total, 7) + GetCollectionEnumeratorCurrent(value8) | 0;
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value8);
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
          x = x | 0;
          const value9 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value9, x, "System.Int32");
          Add(value9, 1, "System.Int32");
          Add(value9, 2, "System.Int32");
          Add(value9, x, "System.Int32");
          const value = value9;
          const value2 = 1 + Count(value) | 0;
          const value3 = WithCapacity(value2, "System.Collections.Generic.List<System.Int32>", "System.Int32");
          SetCount(value3, value2, 0);
          const value4 = AsSpan(value3);
          let total2 = 0;
          let value5 = Clone(GetCollectionEnumerator(value));
          try {
            while (MoveNextCollectionEnumerator(value5)) {
              const value6 = GetCollectionEnumeratorCurrent(value5);
              GetSpanItemReference(value4, total2).set(value6 | 0);
              total2 = total2 + 1 | 0;
            }
          } finally {
            DisposeCollectionEnumerator(value5);
          }
          GetSpanItemReference(value4, total2).set(x | 0);
          const value8 = value3;
          let total = x;
          let value7 = Clone(GetCollectionEnumerator(value8));
          try {
            while (MoveNextCollectionEnumerator(value7)) {
              total = Math.imul(total, 7) + GetCollectionEnumeratorCurrent(value7) | 0;
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value7);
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
          x = x | 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          array[2] = 1;
          const value = array;
          const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          AddRange(value3, value);
          Add(value3, 3);
          AddRange(value3, value);
          let total = x;
          let value2 = Clone(GetCollectionEnumerator(value3));
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = Math.imul(total, 7) + GetCollectionEnumeratorCurrent(value2) | 0;
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value2);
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
          x = x | 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          array[2] = 1;
          const value = array;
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
              total = Math.imul(total, 7) + GetCollectionEnumeratorCurrent(value2) | 0;
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value2);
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
          x = x | 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          array[2] = 1;
          const value = array;
          const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value3, x);
          AddRange(value3, value);
          let total = x;
          let value2 = Clone(GetCollectionEnumerator(value3));
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = Math.imul(total, 7) + GetCollectionEnumeratorCurrent(value2) | 0;
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value2);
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
          x = x | 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          array[2] = 1;
          const value = array;
          const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          AddRange(value3, value);
          Add(value3, x);
          let total = x;
          let value2 = Clone(GetCollectionEnumerator(value3));
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = Math.imul(total, 7) + GetCollectionEnumeratorCurrent(value2) | 0;
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value2);
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
