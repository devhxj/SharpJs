using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class SpanTests : SyntaxTest
{
    [Fact]
    public Task StackAllocInitializer() => Check(
        """
        public static int Run(int x)
        {
            Span<int> s = stackalloc int[]
            {
                x,
                2,
                3
            };
            s[0] += s[2];
            return s[0];
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(12);
            MemoryStore(value3, x, 4, "Int32");
            MemoryStore(value3 + 4, 2, 4, "Int32");
            MemoryStore(value3 + 2 * 4, 3, 4, "Int32");
            const value = SpanFromPointer(value3, 3, 4, "Int32", Int32Array);
            const reference = GetSpanItemReference(value, 0);
            const value2 = reference.get();
            reference.set(value2 + GetSpanItemReference(value, 2).get() | 0);
            return GetSpanItemReference(value, 0).get();
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task StackAllocLength() => Check(
        """
        public static int Run(int x)
        {
            Span<int> s = stackalloc int[x];
            s[^1] = x * 3;
            return s[x - 1];
        }
        """,
        """
        import { LocAllocSpan } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let value = LocAllocSpan(x, Int32Array);
          const reference2 = CreateReference(() => value, $v => {
            value = $v;
          });
          const reference = GetSpanItemReference(reference2, GetSpanLength(reference2) - 1 | 0);
          const value2 = Math.imul(x, 3);
          reference.set(value2 | 0);
          return GetSpanItemReference(value, x - 1 | 0).get();
        }

        """u8,
        [1, 2, 4, 8]);

    [Fact]
    public Task ArrayView() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, 2];
            Span<int> s = a;
            s[0]++;
            return a[0];
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value2 = array;
          const reference = GetSpanItemReference(WritableSpan(value2, null), 0);
          const value = reference.get();
          reference.set(value + 1 | 0);
          return value2[0];
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task RangeView() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [1, x, 3];
            Span<int> s = a.AsSpan()[1..^1];
            s[0] *= 3;
            return a[1];
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength, SliceSpan, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let reference;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          array[0] = 1;
          array[1] = x;
          array[2] = 3;
          const value3 = array;
          let value = WritableSpan(value3, null);
          reference = CreateReference(() => value, $v => {
            value = $v;
          });
          const reference2 = GetSpanItemReference(SliceSpan(reference, 1, (GetSpanLength(reference) - 1 | 0) - 1 | 0), 0);
          const value2 = reference2.get();
          reference2.set(Math.imul(value2, 3) | 0);
          return value3[1];
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ReadOnlyView() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, 2];
            ReadOnlySpan<int> s = a;
            a[0]++;
            return s[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, SpanFromArray } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value3 = array;
          const value = SpanFromArray(value3);
          const reference = GetArrayElementReference(value3, 0, false);
          const value2 = reference.get();
          reference.set(value2 + 1 | 0);
          return GetSpanItemReference(value, 0).get();
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task RefForEach() => Check(
        """
        public static int Run(int x)
        {
            Span<int> a = stackalloc int[]
            {
                x,
                2
            };
            foreach (ref var n in a)
                n += x;
            return a[0] + a[1];
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference, GetSpanLength } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value4 = LocAlloc(8);
            MemoryStore(value4, x, 4, "Int32");
            MemoryStore(value4 + 4, 2, 4, "Int32");
            const value = SpanFromPointer(value4, 2, 4, "Int32", Int32Array);
            let value2 = value;
            for (let i = 0; i < (GetSpanLength(value2) | 0); i++) {
              const reference = GetSpanItemReference(value2, i);
              const value3 = reference.get();
              reference.set(value3 + x | 0);
            }
            return GetSpanItemReference(value, 0).get() + GetSpanItemReference(value, 1).get() | 0;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task OverlappingCopy() => Check(
        """
        public static int Run(int x)
        {
            Span<int> s = stackalloc int[]
            {
                x,
                2,
                3
            };
            s[..2].CopyTo(s[1..]);
            return s[1] * 10 + s[2];
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CopySpanTo, GetSpanItemReference, SliceSpan, SliceSpanFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(12);
            MemoryStore(value2, x, 4, "Int32");
            MemoryStore(value2 + 4, 2, 4, "Int32");
            MemoryStore(value2 + 2 * 4, 3, 4, "Int32");
            const value = SpanFromPointer(value2, 3, 4, "Int32", Int32Array);
            CopySpanTo(SliceSpan(value, 0, 2), SliceSpanFrom(value, 1));
            return Math.imul(GetSpanItemReference(value, 1).get(), 10) + GetSpanItemReference(value, 2).get() | 0;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task SliceAndFill() => Check(
        """
        public static int Run(int x)
        {
            Span<int> s = stackalloc int[]
            {
                x + 1,
                2,
                3
            };
            s.Slice(1, 2).Fill(x);
            return s[0] + s[1] + s[2];
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { FillSpan, GetSpanItemReference, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(12);
            MemoryStore(value2, x + 1 | 0, 4, "Int32");
            MemoryStore(value2 + 4, 2, 4, "Int32");
            MemoryStore(value2 + 2 * 4, 3, 4, "Int32");
            const value = SpanFromPointer(value2, 3, 4, "Int32", Int32Array);
            FillSpan(SliceSpan(value, 1, 2), x);
            return (GetSpanItemReference(value, 0).get() + GetSpanItemReference(value, 1).get() | 0) + GetSpanItemReference(value, 2).get() | 0;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [-3, 0, 1, 4]);
}
