using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class SpanStackTests : SyntaxTest
{
    [Fact]
    public Task SbyteOverlapRight() => Check(
        """
        public static int Run(int x)
        {
            Span<sbyte> s = stackalloc sbyte[]
            {
                (sbyte)x,
                (sbyte)2,
                (sbyte)3,
                (sbyte)(x + 1)
            };
            s[..3].CopyTo(s[1..]);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CopySpanTo, GetSpanItemReference, GetSpanLength, SliceSpan, SliceSpanFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(4);
            MemoryStore(value3, x << 24 >> 24, 1, "Int8");
            MemoryStore(value3 + 1, 2, 1, "Int8");
            MemoryStore(value3 + 2, 3, 1, "Int8");
            MemoryStore(value3 + 3, (x + 1 | 0) << 24 >> 24, 1, "Int8");
            const value = SpanFromPointer(value3, 4, 1, "Int8", Int8Array);
            let result = SliceSpan(value, 0, 3);
            const value2 = SliceSpanFrom(value, 1);
            CopySpanTo(result, value2);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 31) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SbyteOverlapLeft() => Check(
        """
        public static int Run(int x)
        {
            Span<sbyte> s = stackalloc sbyte[]
            {
                (sbyte)x,
                (sbyte)2,
                (sbyte)3,
                (sbyte)(x + 1)
            };
            s[1..].CopyTo(s);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CopySpanTo, GetSpanItemReference, GetSpanLength, SliceSpanFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(4);
            MemoryStore(value2, x << 24 >> 24, 1, "Int8");
            MemoryStore(value2 + 1, 2, 1, "Int8");
            MemoryStore(value2 + 2, 3, 1, "Int8");
            MemoryStore(value2 + 3, (x + 1 | 0) << 24 >> 24, 1, "Int8");
            const value = SpanFromPointer(value2, 4, 1, "Int8", Int8Array);
            let result = SliceSpanFrom(value, 1);
            CopySpanTo(result, value);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 31) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SbyteFill() => Check(
        """
        public static int Run(int x)
        {
            Span<sbyte> s = stackalloc sbyte[]
            {
                (sbyte)x,
                (sbyte)2,
                (sbyte)3,
                (sbyte)(x + 1)
            };
            s.Slice(1, 2).Fill((sbyte)x);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { FillSpan, GetSpanItemReference, GetSpanLength, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(4);
            MemoryStore(value2, x << 24 >> 24, 1, "Int8");
            MemoryStore(value2 + 1, 2, 1, "Int8");
            MemoryStore(value2 + 2, 3, 1, "Int8");
            MemoryStore(value2 + 3, (x + 1 | 0) << 24 >> 24, 1, "Int8");
            const value = SpanFromPointer(value2, 4, 1, "Int8", Int8Array);
            let result = SliceSpan(value, 1, 2);
            FillSpan(result, x << 24 >> 24);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 31) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SbyteByRef() => Check(
        """
        public static int Run(int x)
        {
            Span<sbyte> s = stackalloc sbyte[]
            {
                (sbyte)x,
                (sbyte)2,
                (sbyte)3,
                (sbyte)(x + 1)
            };
            foreach (ref var v in s)
                v++;
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference, GetSpanLength } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value5 = LocAlloc(4);
            MemoryStore(value5, x << 24 >> 24, 1, "Int8");
            MemoryStore(value5 + 1, 2, 1, "Int8");
            MemoryStore(value5 + 2, 3, 1, "Int8");
            MemoryStore(value5 + 3, (x + 1 | 0) << 24 >> 24, 1, "Int8");
            const value = SpanFromPointer(value5, 4, 1, "Int8", Int8Array);
            let value2 = value;
            let total2 = 0;
            while (true) {
              if (total2 >= (GetSpanLength(value2) | 0)) {
                break;
              }
              const reference = GetSpanItemReference(value2, total2);
              const value4 = (reference.get() + 1 | 0) << 24 >> 24;
              reference.set(value4 | 0);
              total2 = total2 + 1 | 0;
            }
            let total = 0;
            let value3 = value;
            let total3 = 0;
            while (true) {
              if (total3 >= (GetSpanLength(value3) | 0)) {
                break;
              }
              total = Math.imul(total, 31) + GetSpanItemReference(value3, total3).get() | 0;
              total3 = total3 + 1 | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SbyteRange() => Check(
        """
        public static int Run(int x)
        {
            Span<sbyte> s = stackalloc sbyte[]
            {
                (sbyte)x,
                (sbyte)2,
                (sbyte)3,
                (sbyte)(x + 1)
            };
            Range r = 1..^1;
            s[r][0] = s[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { Create, FromStart, GetOffset } from "./bcl/IndexModule.js";
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { Create as Create$1, End, Start as Start$1 } from "./bcl/RangeModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value8 = LocAlloc(4);
            MemoryStore(value8, x << 24 >> 24, 1, "Int8");
            MemoryStore(value8 + 1, 2, 1, "Int8");
            MemoryStore(value8 + 2, 3, 1, "Int8");
            MemoryStore(value8 + 3, (x + 1 | 0) << 24 >> 24, 1, "Int8");
            let value = SpanFromPointer(value8, 4, 1, "Int8", Int8Array);
            const value2 = Create$1(FromStart(1), Create(1, 1));
            const reference2 = CreateReference(() => value, $v => {
              value = $v;
            });
            let value3 = value2;
            const value4 = GetSpanLength(reference2);
            let result = Start$1(value3);
            const value5 = GetOffset(result, value4);
            result = End(value3);
            const reference = GetSpanItemReference(SliceSpan(reference2, value5, GetOffset(result, value4) - value5 | 0), 0);
            const value7 = GetSpanItemReference(value, 0).get();
            reference.set(value7 | 0);
            let total = 0;
            let value6 = value;
            for (let i = 0; i < (GetSpanLength(value6) | 0); i++) {
              total = Math.imul(total, 31) + GetSpanItemReference(value6, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SbyteReadonly() => Check(
        """
        public static int Run(int x)
        {
            Span<sbyte> s = stackalloc sbyte[]
            {
                (sbyte)x,
                (sbyte)2,
                (sbyte)3,
                (sbyte)(x + 1)
            };
            ReadOnlySpan<sbyte> view = s;
            s[0]++;
            return (int)view[0];
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value4 = LocAlloc(4);
            MemoryStore(value4, x << 24 >> 24, 1, "Int8");
            MemoryStore(value4 + 1, 2, 1, "Int8");
            MemoryStore(value4 + 2, 3, 1, "Int8");
            MemoryStore(value4 + 3, (x + 1 | 0) << 24 >> 24, 1, "Int8");
            const value = SpanFromPointer(value4, 4, 1, "Int8", Int8Array);
            const value2 = value;
            const reference = GetSpanItemReference(value, 0);
            const value3 = reference.get();
            reference.set((value3 + 1 | 0) << 24 >> 24);
            return GetSpanItemReference(value2, 0).get();
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SbyteIndex() => Check(
        """
        public static int Run(int x)
        {
            Span<sbyte> s = stackalloc sbyte[]
            {
                (sbyte)x,
                (sbyte)2,
                (sbyte)3,
                (sbyte)(x + 1)
            };
            Index i = ^(1 + (x & 1));
            s[i] = s[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { Create, GetOffset } from "./bcl/IndexModule.js";
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let reference;
            const value5 = LocAlloc(4);
            MemoryStore(value5, x << 24 >> 24, 1, "Int8");
            MemoryStore(value5 + 1, 2, 1, "Int8");
            MemoryStore(value5 + 2, 3, 1, "Int8");
            MemoryStore(value5 + 3, (x + 1 | 0) << 24 >> 24, 1, "Int8");
            let value = SpanFromPointer(value5, 4, 1, "Int8", Int8Array);
            const value2 = Create(1 + (x & 1) | 0, 1);
            reference = CreateReference(() => value, $v => {
              value = $v;
            });
            const reference2 = GetSpanItemReference(reference, GetOffset(value2, GetSpanLength(reference)));
            const value4 = GetSpanItemReference(value, 0).get();
            reference2.set(value4 | 0);
            let total = 0;
            let value3 = value;
            for (let i = 0; i < (GetSpanLength(value3) | 0); i++) {
              total = Math.imul(total, 31) + GetSpanItemReference(value3, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SbyteSnapshot() => Check(
        """
        public static int Run(int x)
        {
            Span<sbyte> s = stackalloc sbyte[]
            {
                (sbyte)x,
                (sbyte)2,
                (sbyte)3,
                (sbyte)(x + 1)
            };
            var copy = s.ToArray();
            s[0]++;
            return (int)copy[0] * 10 + (int)s[0];
        }
        """,
        """
        import { CreateArray, GetArrayElement } from "./bcl/ArrayModule.js";
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference, SpanToArray } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value4 = LocAlloc(4);
            MemoryStore(value4, x << 24 >> 24, 1, "Int8");
            MemoryStore(value4 + 1, 2, 1, "Int8");
            MemoryStore(value4 + 2, 3, 1, "Int8");
            MemoryStore(value4 + 3, (x + 1 | 0) << 24 >> 24, 1, "Int8");
            let value = SpanFromPointer(value4, 4, 1, "Int8", Int8Array);
            const value3 = SpanToArray(value, "System.SByte[]", $array$int8);
            const reference = GetSpanItemReference(value, 0);
            const value2 = reference.get();
            reference.set((value2 + 1 | 0) << 24 >> 24);
            return Math.imul(GetArrayElement(value3, 0, false) << 24 >> 24, 10) + GetSpanItemReference(value, 0).get() | 0;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$int8($length) {
          return CreateArray(Int8Array, $length, "System.SByte", null);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SbyteAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<sbyte> s = stackalloc sbyte[]
            {
                (sbyte)x,
                (sbyte)2,
                (sbyte)3,
                (sbyte)(x + 1)
            };
            ref sbyte v = ref s[1];
            s[1] = s[0];
            v++;
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference, GetSpanLength } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value5 = LocAlloc(4);
            MemoryStore(value5, x << 24 >> 24, 1, "Int8");
            MemoryStore(value5 + 1, 2, 1, "Int8");
            MemoryStore(value5 + 2, 3, 1, "Int8");
            MemoryStore(value5 + 3, (x + 1 | 0) << 24 >> 24, 1, "Int8");
            const value = SpanFromPointer(value5, 4, 1, "Int8", Int8Array);
            const reference2 = GetSpanItemReference(value, 1);
            const reference = GetSpanItemReference(value, 1);
            const value4 = GetSpanItemReference(value, 0).get();
            reference.set(value4 | 0);
            const value3 = reference2.get();
            reference2.set((value3 + 1 | 0) << 24 >> 24);
            let total = 0;
            let value2 = value;
            for (let i = 0; i < (GetSpanLength(value2) | 0); i++) {
              total = Math.imul(total, 31) + GetSpanItemReference(value2, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SbyteReverseLoop() => Check(
        """
        public static int Run(int x)
        {
            Span<sbyte> s = stackalloc sbyte[]
            {
                (sbyte)x,
                (sbyte)2,
                (sbyte)3,
                (sbyte)(x + 1)
            };
            for (int i = s.Length - 1; i > 0; i--)
                s[i] = s[i - 1];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference, GetSpanLength } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value4 = LocAlloc(4);
            MemoryStore(value4, x << 24 >> 24, 1, "Int8");
            MemoryStore(value4 + 1, 2, 1, "Int8");
            MemoryStore(value4 + 2, 3, 1, "Int8");
            MemoryStore(value4 + 3, (x + 1 | 0) << 24 >> 24, 1, "Int8");
            let value = SpanFromPointer(value4, 4, 1, "Int8", Int8Array);
            for (let i = GetSpanLength(value) - 1 | 0; i > 0; i--) {
              const reference = GetSpanItemReference(value, i);
              const value3 = GetSpanItemReference(value, i - 1 | 0).get();
              reference.set(value3 | 0);
            }
            let total = 0;
            let value2 = value;
            for (let j = 0; j < (GetSpanLength(value2) | 0); j++) {
              total = Math.imul(total, 31) + GetSpanItemReference(value2, j).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SbyteRebind() => Check(
        """
        public static int Run(int x)
        {
            Span<sbyte> s = stackalloc sbyte[]
            {
                (sbyte)x,
                (sbyte)2,
                (sbyte)3,
                (sbyte)(x + 1)
            };
            var old = s;
            s = s[1..];
            s[0] = old[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference, GetSpanLength, SliceSpanFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value4 = LocAlloc(4);
            MemoryStore(value4, x << 24 >> 24, 1, "Int8");
            MemoryStore(value4 + 1, 2, 1, "Int8");
            MemoryStore(value4 + 2, 3, 1, "Int8");
            MemoryStore(value4 + 3, (x + 1 | 0) << 24 >> 24, 1, "Int8");
            let result = SpanFromPointer(value4, 4, 1, "Int8", Int8Array);
            const value = result;
            result = SliceSpanFrom(result, 1);
            const reference = GetSpanItemReference(result, 0);
            const value3 = GetSpanItemReference(value, 0).get();
            reference.set(value3 | 0);
            let total = 0;
            let value2 = result;
            for (let i = 0; i < (GetSpanLength(value2) | 0); i++) {
              total = Math.imul(total, 31) + GetSpanItemReference(value2, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteOverlapRight() => Check(
        """
        public static int Run(int x)
        {
            Span<byte> s = stackalloc byte[]
            {
                (byte)x,
                (byte)2,
                (byte)3,
                (byte)(x + 1)
            };
            s[..3].CopyTo(s[1..]);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CopySpanTo, GetSpanItemReference, GetSpanLength, SliceSpan, SliceSpanFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(4);
            MemoryStore(value3, x & 255, 1, "Int8");
            MemoryStore(value3 + 1, 2, 1, "Int8");
            MemoryStore(value3 + 2, 3, 1, "Int8");
            MemoryStore(value3 + 3, (x + 1 | 0) & 255, 1, "Int8");
            const value = SpanFromPointer(value3, 4, 1, "Uint8", Uint8Array);
            let result = SliceSpan(value, 0, 3);
            const value2 = SliceSpanFrom(value, 1);
            CopySpanTo(result, value2);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 31) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteOverlapLeft() => Check(
        """
        public static int Run(int x)
        {
            Span<byte> s = stackalloc byte[]
            {
                (byte)x,
                (byte)2,
                (byte)3,
                (byte)(x + 1)
            };
            s[1..].CopyTo(s);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CopySpanTo, GetSpanItemReference, GetSpanLength, SliceSpanFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(4);
            MemoryStore(value2, x & 255, 1, "Int8");
            MemoryStore(value2 + 1, 2, 1, "Int8");
            MemoryStore(value2 + 2, 3, 1, "Int8");
            MemoryStore(value2 + 3, (x + 1 | 0) & 255, 1, "Int8");
            const value = SpanFromPointer(value2, 4, 1, "Uint8", Uint8Array);
            let result = SliceSpanFrom(value, 1);
            CopySpanTo(result, value);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 31) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteFill() => Check(
        """
        public static int Run(int x)
        {
            Span<byte> s = stackalloc byte[]
            {
                (byte)x,
                (byte)2,
                (byte)3,
                (byte)(x + 1)
            };
            s.Slice(1, 2).Fill((byte)x);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { FillSpan, GetSpanItemReference, GetSpanLength, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(4);
            MemoryStore(value2, x & 255, 1, "Int8");
            MemoryStore(value2 + 1, 2, 1, "Int8");
            MemoryStore(value2 + 2, 3, 1, "Int8");
            MemoryStore(value2 + 3, (x + 1 | 0) & 255, 1, "Int8");
            const value = SpanFromPointer(value2, 4, 1, "Uint8", Uint8Array);
            let result = SliceSpan(value, 1, 2);
            FillSpan(result, x & 255);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 31) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteByRef() => Check(
        """
        public static int Run(int x)
        {
            Span<byte> s = stackalloc byte[]
            {
                (byte)x,
                (byte)2,
                (byte)3,
                (byte)(x + 1)
            };
            foreach (ref var v in s)
                v++;
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference, GetSpanLength } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value5 = LocAlloc(4);
            MemoryStore(value5, x & 255, 1, "Int8");
            MemoryStore(value5 + 1, 2, 1, "Int8");
            MemoryStore(value5 + 2, 3, 1, "Int8");
            MemoryStore(value5 + 3, (x + 1 | 0) & 255, 1, "Int8");
            const value = SpanFromPointer(value5, 4, 1, "Uint8", Uint8Array);
            let value2 = value;
            let total2 = 0;
            while (true) {
              if (total2 >= (GetSpanLength(value2) | 0)) {
                break;
              }
              const reference = GetSpanItemReference(value2, total2);
              const value4 = (reference.get() + 1 | 0) & 255;
              reference.set(value4 | 0);
              total2 = total2 + 1 | 0;
            }
            let total = 0;
            let value3 = value;
            let total3 = 0;
            while (true) {
              if (total3 >= (GetSpanLength(value3) | 0)) {
                break;
              }
              total = Math.imul(total, 31) + GetSpanItemReference(value3, total3).get() | 0;
              total3 = total3 + 1 | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteRange() => Check(
        """
        public static int Run(int x)
        {
            Span<byte> s = stackalloc byte[]
            {
                (byte)x,
                (byte)2,
                (byte)3,
                (byte)(x + 1)
            };
            Range r = 1..^1;
            s[r][0] = s[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { Create, FromStart, GetOffset } from "./bcl/IndexModule.js";
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { Create as Create$1, End, Start as Start$1 } from "./bcl/RangeModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value8 = LocAlloc(4);
            MemoryStore(value8, x & 255, 1, "Int8");
            MemoryStore(value8 + 1, 2, 1, "Int8");
            MemoryStore(value8 + 2, 3, 1, "Int8");
            MemoryStore(value8 + 3, (x + 1 | 0) & 255, 1, "Int8");
            let value = SpanFromPointer(value8, 4, 1, "Uint8", Uint8Array);
            const value2 = Create$1(FromStart(1), Create(1, 1));
            const reference2 = CreateReference(() => value, $v => {
              value = $v;
            });
            let value3 = value2;
            const value4 = GetSpanLength(reference2);
            let result = Start$1(value3);
            const value5 = GetOffset(result, value4);
            result = End(value3);
            const reference = GetSpanItemReference(SliceSpan(reference2, value5, GetOffset(result, value4) - value5 | 0), 0);
            const value7 = GetSpanItemReference(value, 0).get();
            reference.set(value7 | 0);
            let total = 0;
            let value6 = value;
            for (let i = 0; i < (GetSpanLength(value6) | 0); i++) {
              total = Math.imul(total, 31) + GetSpanItemReference(value6, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteReadonly() => Check(
        """
        public static int Run(int x)
        {
            Span<byte> s = stackalloc byte[]
            {
                (byte)x,
                (byte)2,
                (byte)3,
                (byte)(x + 1)
            };
            ReadOnlySpan<byte> view = s;
            s[0]++;
            return (int)view[0];
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value4 = LocAlloc(4);
            MemoryStore(value4, x & 255, 1, "Int8");
            MemoryStore(value4 + 1, 2, 1, "Int8");
            MemoryStore(value4 + 2, 3, 1, "Int8");
            MemoryStore(value4 + 3, (x + 1 | 0) & 255, 1, "Int8");
            const value = SpanFromPointer(value4, 4, 1, "Uint8", Uint8Array);
            const value2 = value;
            const reference = GetSpanItemReference(value, 0);
            const value3 = reference.get();
            reference.set((value3 + 1 | 0) & 255);
            return GetSpanItemReference(value2, 0).get();
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteIndex() => Check(
        """
        public static int Run(int x)
        {
            Span<byte> s = stackalloc byte[]
            {
                (byte)x,
                (byte)2,
                (byte)3,
                (byte)(x + 1)
            };
            Index i = ^(1 + (x & 1));
            s[i] = s[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { Create, GetOffset } from "./bcl/IndexModule.js";
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let reference;
            const value5 = LocAlloc(4);
            MemoryStore(value5, x & 255, 1, "Int8");
            MemoryStore(value5 + 1, 2, 1, "Int8");
            MemoryStore(value5 + 2, 3, 1, "Int8");
            MemoryStore(value5 + 3, (x + 1 | 0) & 255, 1, "Int8");
            let value = SpanFromPointer(value5, 4, 1, "Uint8", Uint8Array);
            const value2 = Create(1 + (x & 1) | 0, 1);
            reference = CreateReference(() => value, $v => {
              value = $v;
            });
            const reference2 = GetSpanItemReference(reference, GetOffset(value2, GetSpanLength(reference)));
            const value4 = GetSpanItemReference(value, 0).get();
            reference2.set(value4 | 0);
            let total = 0;
            let value3 = value;
            for (let i = 0; i < (GetSpanLength(value3) | 0); i++) {
              total = Math.imul(total, 31) + GetSpanItemReference(value3, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteSnapshot() => Check(
        """
        public static int Run(int x)
        {
            Span<byte> s = stackalloc byte[]
            {
                (byte)x,
                (byte)2,
                (byte)3,
                (byte)(x + 1)
            };
            var copy = s.ToArray();
            s[0]++;
            return (int)copy[0] * 10 + (int)s[0];
        }
        """,
        """
        import { CreateArray, GetArrayElement } from "./bcl/ArrayModule.js";
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference, SpanToArray } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value4 = LocAlloc(4);
            MemoryStore(value4, x & 255, 1, "Int8");
            MemoryStore(value4 + 1, 2, 1, "Int8");
            MemoryStore(value4 + 2, 3, 1, "Int8");
            MemoryStore(value4 + 3, (x + 1 | 0) & 255, 1, "Int8");
            let value = SpanFromPointer(value4, 4, 1, "Uint8", Uint8Array);
            const value3 = SpanToArray(value, "System.Byte[]", $array$uint8);
            const reference = GetSpanItemReference(value, 0);
            const value2 = reference.get();
            reference.set((value2 + 1 | 0) & 255);
            return Math.imul(GetArrayElement(value3, 0, false) & 255, 10) + GetSpanItemReference(value, 0).get() | 0;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$uint8($length) {
          return CreateArray(Uint8Array, $length, "System.Byte", null);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<byte> s = stackalloc byte[]
            {
                (byte)x,
                (byte)2,
                (byte)3,
                (byte)(x + 1)
            };
            ref byte v = ref s[1];
            s[1] = s[0];
            v++;
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference, GetSpanLength } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value5 = LocAlloc(4);
            MemoryStore(value5, x & 255, 1, "Int8");
            MemoryStore(value5 + 1, 2, 1, "Int8");
            MemoryStore(value5 + 2, 3, 1, "Int8");
            MemoryStore(value5 + 3, (x + 1 | 0) & 255, 1, "Int8");
            const value = SpanFromPointer(value5, 4, 1, "Uint8", Uint8Array);
            const reference2 = GetSpanItemReference(value, 1);
            const reference = GetSpanItemReference(value, 1);
            const value4 = GetSpanItemReference(value, 0).get();
            reference.set(value4 | 0);
            const value3 = reference2.get();
            reference2.set((value3 + 1 | 0) & 255);
            let total = 0;
            let value2 = value;
            for (let i = 0; i < (GetSpanLength(value2) | 0); i++) {
              total = Math.imul(total, 31) + GetSpanItemReference(value2, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteReverseLoop() => Check(
        """
        public static int Run(int x)
        {
            Span<byte> s = stackalloc byte[]
            {
                (byte)x,
                (byte)2,
                (byte)3,
                (byte)(x + 1)
            };
            for (int i = s.Length - 1; i > 0; i--)
                s[i] = s[i - 1];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference, GetSpanLength } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value4 = LocAlloc(4);
            MemoryStore(value4, x & 255, 1, "Int8");
            MemoryStore(value4 + 1, 2, 1, "Int8");
            MemoryStore(value4 + 2, 3, 1, "Int8");
            MemoryStore(value4 + 3, (x + 1 | 0) & 255, 1, "Int8");
            let value = SpanFromPointer(value4, 4, 1, "Uint8", Uint8Array);
            for (let i = GetSpanLength(value) - 1 | 0; i > 0; i--) {
              const reference = GetSpanItemReference(value, i);
              const value3 = GetSpanItemReference(value, i - 1 | 0).get();
              reference.set(value3 | 0);
            }
            let total = 0;
            let value2 = value;
            for (let j = 0; j < (GetSpanLength(value2) | 0); j++) {
              total = Math.imul(total, 31) + GetSpanItemReference(value2, j).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteRebind() => Check(
        """
        public static int Run(int x)
        {
            Span<byte> s = stackalloc byte[]
            {
                (byte)x,
                (byte)2,
                (byte)3,
                (byte)(x + 1)
            };
            var old = s;
            s = s[1..];
            s[0] = old[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference, GetSpanLength, SliceSpanFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value4 = LocAlloc(4);
            MemoryStore(value4, x & 255, 1, "Int8");
            MemoryStore(value4 + 1, 2, 1, "Int8");
            MemoryStore(value4 + 2, 3, 1, "Int8");
            MemoryStore(value4 + 3, (x + 1 | 0) & 255, 1, "Int8");
            let result = SpanFromPointer(value4, 4, 1, "Uint8", Uint8Array);
            const value = result;
            result = SliceSpanFrom(result, 1);
            const reference = GetSpanItemReference(result, 0);
            const value3 = GetSpanItemReference(value, 0).get();
            reference.set(value3 | 0);
            let total = 0;
            let value2 = result;
            for (let i = 0; i < (GetSpanLength(value2) | 0); i++) {
              total = Math.imul(total, 31) + GetSpanItemReference(value2, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortOverlapRight() => Check(
        """
        public static int Run(int x)
        {
            Span<short> s = stackalloc short[]
            {
                (short)x,
                (short)2,
                (short)3,
                (short)(x + 1)
            };
            s[..3].CopyTo(s[1..]);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CopySpanTo, GetSpanItemReference, GetSpanLength, SliceSpan, SliceSpanFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(8);
            MemoryStore(value3, x << 16 >> 16, 2, "Int16");
            MemoryStore(value3 + 2, 2, 2, "Int16");
            MemoryStore(value3 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value3 + 3 * 2, (x + 1 | 0) << 16 >> 16, 2, "Int16");
            const value = SpanFromPointer(value3, 4, 2, "Int16", Int16Array);
            let result = SliceSpan(value, 0, 3);
            const value2 = SliceSpanFrom(value, 1);
            CopySpanTo(result, value2);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 31) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortOverlapLeft() => Check(
        """
        public static int Run(int x)
        {
            Span<short> s = stackalloc short[]
            {
                (short)x,
                (short)2,
                (short)3,
                (short)(x + 1)
            };
            s[1..].CopyTo(s);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CopySpanTo, GetSpanItemReference, GetSpanLength, SliceSpanFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(8);
            MemoryStore(value2, x << 16 >> 16, 2, "Int16");
            MemoryStore(value2 + 2, 2, 2, "Int16");
            MemoryStore(value2 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value2 + 3 * 2, (x + 1 | 0) << 16 >> 16, 2, "Int16");
            const value = SpanFromPointer(value2, 4, 2, "Int16", Int16Array);
            let result = SliceSpanFrom(value, 1);
            CopySpanTo(result, value);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 31) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortFill() => Check(
        """
        public static int Run(int x)
        {
            Span<short> s = stackalloc short[]
            {
                (short)x,
                (short)2,
                (short)3,
                (short)(x + 1)
            };
            s.Slice(1, 2).Fill((short)x);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { FillSpan, GetSpanItemReference, GetSpanLength, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(8);
            MemoryStore(value2, x << 16 >> 16, 2, "Int16");
            MemoryStore(value2 + 2, 2, 2, "Int16");
            MemoryStore(value2 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value2 + 3 * 2, (x + 1 | 0) << 16 >> 16, 2, "Int16");
            const value = SpanFromPointer(value2, 4, 2, "Int16", Int16Array);
            let result = SliceSpan(value, 1, 2);
            FillSpan(result, x << 16 >> 16);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 31) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortByRef() => Check(
        """
        public static int Run(int x)
        {
            Span<short> s = stackalloc short[]
            {
                (short)x,
                (short)2,
                (short)3,
                (short)(x + 1)
            };
            foreach (ref var v in s)
                v++;
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference, GetSpanLength } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value5 = LocAlloc(8);
            MemoryStore(value5, x << 16 >> 16, 2, "Int16");
            MemoryStore(value5 + 2, 2, 2, "Int16");
            MemoryStore(value5 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value5 + 3 * 2, (x + 1 | 0) << 16 >> 16, 2, "Int16");
            const value = SpanFromPointer(value5, 4, 2, "Int16", Int16Array);
            let value2 = value;
            let total2 = 0;
            while (true) {
              if (total2 >= (GetSpanLength(value2) | 0)) {
                break;
              }
              const reference = GetSpanItemReference(value2, total2);
              const value4 = (reference.get() + 1 | 0) << 16 >> 16;
              reference.set(value4 | 0);
              total2 = total2 + 1 | 0;
            }
            let total = 0;
            let value3 = value;
            let total3 = 0;
            while (true) {
              if (total3 >= (GetSpanLength(value3) | 0)) {
                break;
              }
              total = Math.imul(total, 31) + GetSpanItemReference(value3, total3).get() | 0;
              total3 = total3 + 1 | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortRange() => Check(
        """
        public static int Run(int x)
        {
            Span<short> s = stackalloc short[]
            {
                (short)x,
                (short)2,
                (short)3,
                (short)(x + 1)
            };
            Range r = 1..^1;
            s[r][0] = s[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { Create, FromStart, GetOffset } from "./bcl/IndexModule.js";
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { Create as Create$1, End, Start as Start$1 } from "./bcl/RangeModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value8 = LocAlloc(8);
            MemoryStore(value8, x << 16 >> 16, 2, "Int16");
            MemoryStore(value8 + 2, 2, 2, "Int16");
            MemoryStore(value8 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value8 + 3 * 2, (x + 1 | 0) << 16 >> 16, 2, "Int16");
            let value = SpanFromPointer(value8, 4, 2, "Int16", Int16Array);
            const value2 = Create$1(FromStart(1), Create(1, 1));
            const reference2 = CreateReference(() => value, $v => {
              value = $v;
            });
            let value3 = value2;
            const value4 = GetSpanLength(reference2);
            let result = Start$1(value3);
            const value5 = GetOffset(result, value4);
            result = End(value3);
            const reference = GetSpanItemReference(SliceSpan(reference2, value5, GetOffset(result, value4) - value5 | 0), 0);
            const value7 = GetSpanItemReference(value, 0).get();
            reference.set(value7 | 0);
            let total = 0;
            let value6 = value;
            for (let i = 0; i < (GetSpanLength(value6) | 0); i++) {
              total = Math.imul(total, 31) + GetSpanItemReference(value6, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortReadonly() => Check(
        """
        public static int Run(int x)
        {
            Span<short> s = stackalloc short[]
            {
                (short)x,
                (short)2,
                (short)3,
                (short)(x + 1)
            };
            ReadOnlySpan<short> view = s;
            s[0]++;
            return (int)view[0];
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value4 = LocAlloc(8);
            MemoryStore(value4, x << 16 >> 16, 2, "Int16");
            MemoryStore(value4 + 2, 2, 2, "Int16");
            MemoryStore(value4 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value4 + 3 * 2, (x + 1 | 0) << 16 >> 16, 2, "Int16");
            const value = SpanFromPointer(value4, 4, 2, "Int16", Int16Array);
            const value2 = value;
            const reference = GetSpanItemReference(value, 0);
            const value3 = reference.get();
            reference.set((value3 + 1 | 0) << 16 >> 16);
            return GetSpanItemReference(value2, 0).get();
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortIndex() => Check(
        """
        public static int Run(int x)
        {
            Span<short> s = stackalloc short[]
            {
                (short)x,
                (short)2,
                (short)3,
                (short)(x + 1)
            };
            Index i = ^(1 + (x & 1));
            s[i] = s[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { Create, GetOffset } from "./bcl/IndexModule.js";
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let reference;
            const value5 = LocAlloc(8);
            MemoryStore(value5, x << 16 >> 16, 2, "Int16");
            MemoryStore(value5 + 2, 2, 2, "Int16");
            MemoryStore(value5 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value5 + 3 * 2, (x + 1 | 0) << 16 >> 16, 2, "Int16");
            let value = SpanFromPointer(value5, 4, 2, "Int16", Int16Array);
            const value2 = Create(1 + (x & 1) | 0, 1);
            reference = CreateReference(() => value, $v => {
              value = $v;
            });
            const reference2 = GetSpanItemReference(reference, GetOffset(value2, GetSpanLength(reference)));
            const value4 = GetSpanItemReference(value, 0).get();
            reference2.set(value4 | 0);
            let total = 0;
            let value3 = value;
            for (let i = 0; i < (GetSpanLength(value3) | 0); i++) {
              total = Math.imul(total, 31) + GetSpanItemReference(value3, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortSnapshot() => Check(
        """
        public static int Run(int x)
        {
            Span<short> s = stackalloc short[]
            {
                (short)x,
                (short)2,
                (short)3,
                (short)(x + 1)
            };
            var copy = s.ToArray();
            s[0]++;
            return (int)copy[0] * 10 + (int)s[0];
        }
        """,
        """
        import { CreateArray, GetArrayElement } from "./bcl/ArrayModule.js";
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference, SpanToArray } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value4 = LocAlloc(8);
            MemoryStore(value4, x << 16 >> 16, 2, "Int16");
            MemoryStore(value4 + 2, 2, 2, "Int16");
            MemoryStore(value4 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value4 + 3 * 2, (x + 1 | 0) << 16 >> 16, 2, "Int16");
            let value = SpanFromPointer(value4, 4, 2, "Int16", Int16Array);
            const value3 = SpanToArray(value, "System.Int16[]", $array$int16);
            const reference = GetSpanItemReference(value, 0);
            const value2 = reference.get();
            reference.set((value2 + 1 | 0) << 16 >> 16);
            return Math.imul(GetArrayElement(value3, 0, false) << 16 >> 16, 10) + GetSpanItemReference(value, 0).get() | 0;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$int16($length) {
          return CreateArray(Int16Array, $length, "System.Int16", null);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<short> s = stackalloc short[]
            {
                (short)x,
                (short)2,
                (short)3,
                (short)(x + 1)
            };
            ref short v = ref s[1];
            s[1] = s[0];
            v++;
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference, GetSpanLength } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value5 = LocAlloc(8);
            MemoryStore(value5, x << 16 >> 16, 2, "Int16");
            MemoryStore(value5 + 2, 2, 2, "Int16");
            MemoryStore(value5 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value5 + 3 * 2, (x + 1 | 0) << 16 >> 16, 2, "Int16");
            const value = SpanFromPointer(value5, 4, 2, "Int16", Int16Array);
            const reference2 = GetSpanItemReference(value, 1);
            const reference = GetSpanItemReference(value, 1);
            const value4 = GetSpanItemReference(value, 0).get();
            reference.set(value4 | 0);
            const value3 = reference2.get();
            reference2.set((value3 + 1 | 0) << 16 >> 16);
            let total = 0;
            let value2 = value;
            for (let i = 0; i < (GetSpanLength(value2) | 0); i++) {
              total = Math.imul(total, 31) + GetSpanItemReference(value2, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortReverseLoop() => Check(
        """
        public static int Run(int x)
        {
            Span<short> s = stackalloc short[]
            {
                (short)x,
                (short)2,
                (short)3,
                (short)(x + 1)
            };
            for (int i = s.Length - 1; i > 0; i--)
                s[i] = s[i - 1];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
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
            MemoryStore(value4, x << 16 >> 16, 2, "Int16");
            MemoryStore(value4 + 2, 2, 2, "Int16");
            MemoryStore(value4 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value4 + 3 * 2, (x + 1 | 0) << 16 >> 16, 2, "Int16");
            let value = SpanFromPointer(value4, 4, 2, "Int16", Int16Array);
            for (let i = GetSpanLength(value) - 1 | 0; i > 0; i--) {
              const reference = GetSpanItemReference(value, i);
              const value3 = GetSpanItemReference(value, i - 1 | 0).get();
              reference.set(value3 | 0);
            }
            let total = 0;
            let value2 = value;
            for (let j = 0; j < (GetSpanLength(value2) | 0); j++) {
              total = Math.imul(total, 31) + GetSpanItemReference(value2, j).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortRebind() => Check(
        """
        public static int Run(int x)
        {
            Span<short> s = stackalloc short[]
            {
                (short)x,
                (short)2,
                (short)3,
                (short)(x + 1)
            };
            var old = s;
            s = s[1..];
            s[0] = old[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference, GetSpanLength, SliceSpanFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value4 = LocAlloc(8);
            MemoryStore(value4, x << 16 >> 16, 2, "Int16");
            MemoryStore(value4 + 2, 2, 2, "Int16");
            MemoryStore(value4 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value4 + 3 * 2, (x + 1 | 0) << 16 >> 16, 2, "Int16");
            let result = SpanFromPointer(value4, 4, 2, "Int16", Int16Array);
            const value = result;
            result = SliceSpanFrom(result, 1);
            const reference = GetSpanItemReference(result, 0);
            const value3 = GetSpanItemReference(value, 0).get();
            reference.set(value3 | 0);
            let total = 0;
            let value2 = result;
            for (let i = 0; i < (GetSpanLength(value2) | 0); i++) {
              total = Math.imul(total, 31) + GetSpanItemReference(value2, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UshortOverlapRight() => Check(
        """
        public static int Run(int x)
        {
            Span<ushort> s = stackalloc ushort[]
            {
                (ushort)x,
                (ushort)2,
                (ushort)3,
                (ushort)(x + 1)
            };
            s[..3].CopyTo(s[1..]);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CopySpanTo, GetSpanItemReference, GetSpanLength, SliceSpan, SliceSpanFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(8);
            MemoryStore(value3, x & 65535, 2, "Int16");
            MemoryStore(value3 + 2, 2, 2, "Int16");
            MemoryStore(value3 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value3 + 3 * 2, (x + 1 | 0) & 65535, 2, "Int16");
            const value = SpanFromPointer(value3, 4, 2, "Uint16", Uint16Array);
            let result = SliceSpan(value, 0, 3);
            const value2 = SliceSpanFrom(value, 1);
            CopySpanTo(result, value2);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 31) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UshortOverlapLeft() => Check(
        """
        public static int Run(int x)
        {
            Span<ushort> s = stackalloc ushort[]
            {
                (ushort)x,
                (ushort)2,
                (ushort)3,
                (ushort)(x + 1)
            };
            s[1..].CopyTo(s);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CopySpanTo, GetSpanItemReference, GetSpanLength, SliceSpanFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(8);
            MemoryStore(value2, x & 65535, 2, "Int16");
            MemoryStore(value2 + 2, 2, 2, "Int16");
            MemoryStore(value2 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value2 + 3 * 2, (x + 1 | 0) & 65535, 2, "Int16");
            const value = SpanFromPointer(value2, 4, 2, "Uint16", Uint16Array);
            let result = SliceSpanFrom(value, 1);
            CopySpanTo(result, value);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 31) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UshortFill() => Check(
        """
        public static int Run(int x)
        {
            Span<ushort> s = stackalloc ushort[]
            {
                (ushort)x,
                (ushort)2,
                (ushort)3,
                (ushort)(x + 1)
            };
            s.Slice(1, 2).Fill((ushort)x);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { FillSpan, GetSpanItemReference, GetSpanLength, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(8);
            MemoryStore(value2, x & 65535, 2, "Int16");
            MemoryStore(value2 + 2, 2, 2, "Int16");
            MemoryStore(value2 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value2 + 3 * 2, (x + 1 | 0) & 65535, 2, "Int16");
            const value = SpanFromPointer(value2, 4, 2, "Uint16", Uint16Array);
            let result = SliceSpan(value, 1, 2);
            FillSpan(result, x & 65535);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 31) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UshortByRef() => Check(
        """
        public static int Run(int x)
        {
            Span<ushort> s = stackalloc ushort[]
            {
                (ushort)x,
                (ushort)2,
                (ushort)3,
                (ushort)(x + 1)
            };
            foreach (ref var v in s)
                v++;
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference, GetSpanLength } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value5 = LocAlloc(8);
            MemoryStore(value5, x & 65535, 2, "Int16");
            MemoryStore(value5 + 2, 2, 2, "Int16");
            MemoryStore(value5 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value5 + 3 * 2, (x + 1 | 0) & 65535, 2, "Int16");
            const value = SpanFromPointer(value5, 4, 2, "Uint16", Uint16Array);
            let value2 = value;
            let total2 = 0;
            while (true) {
              if (total2 >= (GetSpanLength(value2) | 0)) {
                break;
              }
              const reference = GetSpanItemReference(value2, total2);
              const value4 = (reference.get() + 1 | 0) & 65535;
              reference.set(value4 | 0);
              total2 = total2 + 1 | 0;
            }
            let total = 0;
            let value3 = value;
            let total3 = 0;
            while (true) {
              if (total3 >= (GetSpanLength(value3) | 0)) {
                break;
              }
              total = Math.imul(total, 31) + GetSpanItemReference(value3, total3).get() | 0;
              total3 = total3 + 1 | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UshortRange() => Check(
        """
        public static int Run(int x)
        {
            Span<ushort> s = stackalloc ushort[]
            {
                (ushort)x,
                (ushort)2,
                (ushort)3,
                (ushort)(x + 1)
            };
            Range r = 1..^1;
            s[r][0] = s[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { Create, FromStart, GetOffset } from "./bcl/IndexModule.js";
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { Create as Create$1, End, Start as Start$1 } from "./bcl/RangeModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value8 = LocAlloc(8);
            MemoryStore(value8, x & 65535, 2, "Int16");
            MemoryStore(value8 + 2, 2, 2, "Int16");
            MemoryStore(value8 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value8 + 3 * 2, (x + 1 | 0) & 65535, 2, "Int16");
            let value = SpanFromPointer(value8, 4, 2, "Uint16", Uint16Array);
            const value2 = Create$1(FromStart(1), Create(1, 1));
            const reference2 = CreateReference(() => value, $v => {
              value = $v;
            });
            let value3 = value2;
            const value4 = GetSpanLength(reference2);
            let result = Start$1(value3);
            const value5 = GetOffset(result, value4);
            result = End(value3);
            const reference = GetSpanItemReference(SliceSpan(reference2, value5, GetOffset(result, value4) - value5 | 0), 0);
            const value7 = GetSpanItemReference(value, 0).get();
            reference.set(value7 | 0);
            let total = 0;
            let value6 = value;
            for (let i = 0; i < (GetSpanLength(value6) | 0); i++) {
              total = Math.imul(total, 31) + GetSpanItemReference(value6, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UshortReadonly() => Check(
        """
        public static int Run(int x)
        {
            Span<ushort> s = stackalloc ushort[]
            {
                (ushort)x,
                (ushort)2,
                (ushort)3,
                (ushort)(x + 1)
            };
            ReadOnlySpan<ushort> view = s;
            s[0]++;
            return (int)view[0];
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value4 = LocAlloc(8);
            MemoryStore(value4, x & 65535, 2, "Int16");
            MemoryStore(value4 + 2, 2, 2, "Int16");
            MemoryStore(value4 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value4 + 3 * 2, (x + 1 | 0) & 65535, 2, "Int16");
            const value = SpanFromPointer(value4, 4, 2, "Uint16", Uint16Array);
            const value2 = value;
            const reference = GetSpanItemReference(value, 0);
            const value3 = reference.get();
            reference.set((value3 + 1 | 0) & 65535);
            return GetSpanItemReference(value2, 0).get();
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UshortIndex() => Check(
        """
        public static int Run(int x)
        {
            Span<ushort> s = stackalloc ushort[]
            {
                (ushort)x,
                (ushort)2,
                (ushort)3,
                (ushort)(x + 1)
            };
            Index i = ^(1 + (x & 1));
            s[i] = s[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { Create, GetOffset } from "./bcl/IndexModule.js";
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let reference;
            const value5 = LocAlloc(8);
            MemoryStore(value5, x & 65535, 2, "Int16");
            MemoryStore(value5 + 2, 2, 2, "Int16");
            MemoryStore(value5 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value5 + 3 * 2, (x + 1 | 0) & 65535, 2, "Int16");
            let value = SpanFromPointer(value5, 4, 2, "Uint16", Uint16Array);
            const value2 = Create(1 + (x & 1) | 0, 1);
            reference = CreateReference(() => value, $v => {
              value = $v;
            });
            const reference2 = GetSpanItemReference(reference, GetOffset(value2, GetSpanLength(reference)));
            const value4 = GetSpanItemReference(value, 0).get();
            reference2.set(value4 | 0);
            let total = 0;
            let value3 = value;
            for (let i = 0; i < (GetSpanLength(value3) | 0); i++) {
              total = Math.imul(total, 31) + GetSpanItemReference(value3, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UshortSnapshot() => Check(
        """
        public static int Run(int x)
        {
            Span<ushort> s = stackalloc ushort[]
            {
                (ushort)x,
                (ushort)2,
                (ushort)3,
                (ushort)(x + 1)
            };
            var copy = s.ToArray();
            s[0]++;
            return (int)copy[0] * 10 + (int)s[0];
        }
        """,
        """
        import { CreateArray, GetArrayElement } from "./bcl/ArrayModule.js";
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference, SpanToArray } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value4 = LocAlloc(8);
            MemoryStore(value4, x & 65535, 2, "Int16");
            MemoryStore(value4 + 2, 2, 2, "Int16");
            MemoryStore(value4 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value4 + 3 * 2, (x + 1 | 0) & 65535, 2, "Int16");
            let value = SpanFromPointer(value4, 4, 2, "Uint16", Uint16Array);
            const value3 = SpanToArray(value, "System.UInt16[]", $array$uint16);
            const reference = GetSpanItemReference(value, 0);
            const value2 = reference.get();
            reference.set((value2 + 1 | 0) & 65535);
            return Math.imul(GetArrayElement(value3, 0, false) & 65535, 10) + GetSpanItemReference(value, 0).get() | 0;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$uint16($length) {
          return CreateArray(Uint16Array, $length, "System.UInt16", null);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UshortAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<ushort> s = stackalloc ushort[]
            {
                (ushort)x,
                (ushort)2,
                (ushort)3,
                (ushort)(x + 1)
            };
            ref ushort v = ref s[1];
            s[1] = s[0];
            v++;
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference, GetSpanLength } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value5 = LocAlloc(8);
            MemoryStore(value5, x & 65535, 2, "Int16");
            MemoryStore(value5 + 2, 2, 2, "Int16");
            MemoryStore(value5 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value5 + 3 * 2, (x + 1 | 0) & 65535, 2, "Int16");
            const value = SpanFromPointer(value5, 4, 2, "Uint16", Uint16Array);
            const reference2 = GetSpanItemReference(value, 1);
            const reference = GetSpanItemReference(value, 1);
            const value4 = GetSpanItemReference(value, 0).get();
            reference.set(value4 | 0);
            const value3 = reference2.get();
            reference2.set((value3 + 1 | 0) & 65535);
            let total = 0;
            let value2 = value;
            for (let i = 0; i < (GetSpanLength(value2) | 0); i++) {
              total = Math.imul(total, 31) + GetSpanItemReference(value2, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UshortReverseLoop() => Check(
        """
        public static int Run(int x)
        {
            Span<ushort> s = stackalloc ushort[]
            {
                (ushort)x,
                (ushort)2,
                (ushort)3,
                (ushort)(x + 1)
            };
            for (int i = s.Length - 1; i > 0; i--)
                s[i] = s[i - 1];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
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
            MemoryStore(value4, x & 65535, 2, "Int16");
            MemoryStore(value4 + 2, 2, 2, "Int16");
            MemoryStore(value4 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value4 + 3 * 2, (x + 1 | 0) & 65535, 2, "Int16");
            let value = SpanFromPointer(value4, 4, 2, "Uint16", Uint16Array);
            for (let i = GetSpanLength(value) - 1 | 0; i > 0; i--) {
              const reference = GetSpanItemReference(value, i);
              const value3 = GetSpanItemReference(value, i - 1 | 0).get();
              reference.set(value3 | 0);
            }
            let total = 0;
            let value2 = value;
            for (let j = 0; j < (GetSpanLength(value2) | 0); j++) {
              total = Math.imul(total, 31) + GetSpanItemReference(value2, j).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UshortRebind() => Check(
        """
        public static int Run(int x)
        {
            Span<ushort> s = stackalloc ushort[]
            {
                (ushort)x,
                (ushort)2,
                (ushort)3,
                (ushort)(x + 1)
            };
            var old = s;
            s = s[1..];
            s[0] = old[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference, GetSpanLength, SliceSpanFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value4 = LocAlloc(8);
            MemoryStore(value4, x & 65535, 2, "Int16");
            MemoryStore(value4 + 2, 2, 2, "Int16");
            MemoryStore(value4 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value4 + 3 * 2, (x + 1 | 0) & 65535, 2, "Int16");
            let result = SpanFromPointer(value4, 4, 2, "Uint16", Uint16Array);
            const value = result;
            result = SliceSpanFrom(result, 1);
            const reference = GetSpanItemReference(result, 0);
            const value3 = GetSpanItemReference(value, 0).get();
            reference.set(value3 | 0);
            let total = 0;
            let value2 = result;
            for (let i = 0; i < (GetSpanLength(value2) | 0); i++) {
              total = Math.imul(total, 31) + GetSpanItemReference(value2, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharOverlapRight() => Check(
        """
        public static int Run(int x)
        {
            Span<char> s = stackalloc char[]
            {
                (char)x,
                (char)2,
                (char)3,
                (char)(x + 1)
            };
            s[..3].CopyTo(s[1..]);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CopySpanTo, GetSpanItemReference, GetSpanLength, SliceSpan, SliceSpanFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(8);
            MemoryStore(value3, x & 65535, 2, "Int16");
            MemoryStore(value3 + 2, 2, 2, "Int16");
            MemoryStore(value3 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value3 + 3 * 2, (x + 1 | 0) & 65535, 2, "Int16");
            const value = SpanFromPointer(value3, 4, 2, "Uint16", Uint16Array);
            let result = SliceSpan(value, 0, 3);
            const value2 = SliceSpanFrom(value, 1);
            CopySpanTo(result, value2);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 31) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharOverlapLeft() => Check(
        """
        public static int Run(int x)
        {
            Span<char> s = stackalloc char[]
            {
                (char)x,
                (char)2,
                (char)3,
                (char)(x + 1)
            };
            s[1..].CopyTo(s);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CopySpanTo, GetSpanItemReference, GetSpanLength, SliceSpanFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(8);
            MemoryStore(value2, x & 65535, 2, "Int16");
            MemoryStore(value2 + 2, 2, 2, "Int16");
            MemoryStore(value2 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value2 + 3 * 2, (x + 1 | 0) & 65535, 2, "Int16");
            const value = SpanFromPointer(value2, 4, 2, "Uint16", Uint16Array);
            let result = SliceSpanFrom(value, 1);
            CopySpanTo(result, value);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 31) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharFill() => Check(
        """
        public static int Run(int x)
        {
            Span<char> s = stackalloc char[]
            {
                (char)x,
                (char)2,
                (char)3,
                (char)(x + 1)
            };
            s.Slice(1, 2).Fill((char)x);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { FillSpan, GetSpanItemReference, GetSpanLength, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(8);
            MemoryStore(value2, x & 65535, 2, "Int16");
            MemoryStore(value2 + 2, 2, 2, "Int16");
            MemoryStore(value2 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value2 + 3 * 2, (x + 1 | 0) & 65535, 2, "Int16");
            const value = SpanFromPointer(value2, 4, 2, "Uint16", Uint16Array);
            let result = SliceSpan(value, 1, 2);
            FillSpan(result, x & 65535);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 31) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharByRef() => Check(
        """
        public static int Run(int x)
        {
            Span<char> s = stackalloc char[]
            {
                (char)x,
                (char)2,
                (char)3,
                (char)(x + 1)
            };
            foreach (ref var v in s)
                v++;
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference, GetSpanLength } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value5 = LocAlloc(8);
            MemoryStore(value5, x & 65535, 2, "Int16");
            MemoryStore(value5 + 2, 2, 2, "Int16");
            MemoryStore(value5 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value5 + 3 * 2, (x + 1 | 0) & 65535, 2, "Int16");
            const value = SpanFromPointer(value5, 4, 2, "Uint16", Uint16Array);
            let value2 = value;
            let total2 = 0;
            while (true) {
              if (total2 >= (GetSpanLength(value2) | 0)) {
                break;
              }
              const reference = GetSpanItemReference(value2, total2);
              const value4 = (reference.get() + 1 | 0) & 65535;
              reference.set(value4 | 0);
              total2 = total2 + 1 | 0;
            }
            let total = 0;
            let value3 = value;
            let total3 = 0;
            while (true) {
              if (total3 >= (GetSpanLength(value3) | 0)) {
                break;
              }
              total = Math.imul(total, 31) + GetSpanItemReference(value3, total3).get() | 0;
              total3 = total3 + 1 | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharRange() => Check(
        """
        public static int Run(int x)
        {
            Span<char> s = stackalloc char[]
            {
                (char)x,
                (char)2,
                (char)3,
                (char)(x + 1)
            };
            Range r = 1..^1;
            s[r][0] = s[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { Create, FromStart, GetOffset } from "./bcl/IndexModule.js";
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { Create as Create$1, End, Start as Start$1 } from "./bcl/RangeModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value8 = LocAlloc(8);
            MemoryStore(value8, x & 65535, 2, "Int16");
            MemoryStore(value8 + 2, 2, 2, "Int16");
            MemoryStore(value8 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value8 + 3 * 2, (x + 1 | 0) & 65535, 2, "Int16");
            let value = SpanFromPointer(value8, 4, 2, "Uint16", Uint16Array);
            const value2 = Create$1(FromStart(1), Create(1, 1));
            const reference2 = CreateReference(() => value, $v => {
              value = $v;
            });
            let value3 = value2;
            const value4 = GetSpanLength(reference2);
            let result = Start$1(value3);
            const value5 = GetOffset(result, value4);
            result = End(value3);
            const reference = GetSpanItemReference(SliceSpan(reference2, value5, GetOffset(result, value4) - value5 | 0), 0);
            const value7 = GetSpanItemReference(value, 0).get();
            reference.set(value7 | 0);
            let total = 0;
            let value6 = value;
            for (let i = 0; i < (GetSpanLength(value6) | 0); i++) {
              total = Math.imul(total, 31) + GetSpanItemReference(value6, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharReadonly() => Check(
        """
        public static int Run(int x)
        {
            Span<char> s = stackalloc char[]
            {
                (char)x,
                (char)2,
                (char)3,
                (char)(x + 1)
            };
            ReadOnlySpan<char> view = s;
            s[0]++;
            return (int)view[0];
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value4 = LocAlloc(8);
            MemoryStore(value4, x & 65535, 2, "Int16");
            MemoryStore(value4 + 2, 2, 2, "Int16");
            MemoryStore(value4 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value4 + 3 * 2, (x + 1 | 0) & 65535, 2, "Int16");
            const value = SpanFromPointer(value4, 4, 2, "Uint16", Uint16Array);
            const value2 = value;
            const reference = GetSpanItemReference(value, 0);
            const value3 = reference.get();
            reference.set((value3 + 1 | 0) & 65535);
            return GetSpanItemReference(value2, 0).get();
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharIndex() => Check(
        """
        public static int Run(int x)
        {
            Span<char> s = stackalloc char[]
            {
                (char)x,
                (char)2,
                (char)3,
                (char)(x + 1)
            };
            Index i = ^(1 + (x & 1));
            s[i] = s[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { Create, GetOffset } from "./bcl/IndexModule.js";
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let reference;
            const value5 = LocAlloc(8);
            MemoryStore(value5, x & 65535, 2, "Int16");
            MemoryStore(value5 + 2, 2, 2, "Int16");
            MemoryStore(value5 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value5 + 3 * 2, (x + 1 | 0) & 65535, 2, "Int16");
            let value = SpanFromPointer(value5, 4, 2, "Uint16", Uint16Array);
            const value2 = Create(1 + (x & 1) | 0, 1);
            reference = CreateReference(() => value, $v => {
              value = $v;
            });
            const reference2 = GetSpanItemReference(reference, GetOffset(value2, GetSpanLength(reference)));
            const value4 = GetSpanItemReference(value, 0).get();
            reference2.set(value4 | 0);
            let total = 0;
            let value3 = value;
            for (let i = 0; i < (GetSpanLength(value3) | 0); i++) {
              total = Math.imul(total, 31) + GetSpanItemReference(value3, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharSnapshot() => Check(
        """
        public static int Run(int x)
        {
            Span<char> s = stackalloc char[]
            {
                (char)x,
                (char)2,
                (char)3,
                (char)(x + 1)
            };
            var copy = s.ToArray();
            s[0]++;
            return (int)copy[0] * 10 + (int)s[0];
        }
        """,
        """
        import { CreateArray, GetArrayElement } from "./bcl/ArrayModule.js";
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference, SpanToArray } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value4 = LocAlloc(8);
            MemoryStore(value4, x & 65535, 2, "Int16");
            MemoryStore(value4 + 2, 2, 2, "Int16");
            MemoryStore(value4 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value4 + 3 * 2, (x + 1 | 0) & 65535, 2, "Int16");
            let value = SpanFromPointer(value4, 4, 2, "Uint16", Uint16Array);
            const value3 = SpanToArray(value, "System.Char[]", $array$char);
            const reference = GetSpanItemReference(value, 0);
            const value2 = reference.get();
            reference.set((value2 + 1 | 0) & 65535);
            return Math.imul(GetArrayElement(value3, 0, false) & 65535, 10) + GetSpanItemReference(value, 0).get() | 0;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$char($length) {
          return CreateArray(Uint16Array, $length, "System.Char", null);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<char> s = stackalloc char[]
            {
                (char)x,
                (char)2,
                (char)3,
                (char)(x + 1)
            };
            ref char v = ref s[1];
            s[1] = s[0];
            v++;
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference, GetSpanLength } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value5 = LocAlloc(8);
            MemoryStore(value5, x & 65535, 2, "Int16");
            MemoryStore(value5 + 2, 2, 2, "Int16");
            MemoryStore(value5 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value5 + 3 * 2, (x + 1 | 0) & 65535, 2, "Int16");
            const value = SpanFromPointer(value5, 4, 2, "Uint16", Uint16Array);
            const reference2 = GetSpanItemReference(value, 1);
            const reference = GetSpanItemReference(value, 1);
            const value4 = GetSpanItemReference(value, 0).get();
            reference.set(value4 | 0);
            const value3 = reference2.get();
            reference2.set((value3 + 1 | 0) & 65535);
            let total = 0;
            let value2 = value;
            for (let i = 0; i < (GetSpanLength(value2) | 0); i++) {
              total = Math.imul(total, 31) + GetSpanItemReference(value2, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharReverseLoop() => Check(
        """
        public static int Run(int x)
        {
            Span<char> s = stackalloc char[]
            {
                (char)x,
                (char)2,
                (char)3,
                (char)(x + 1)
            };
            for (int i = s.Length - 1; i > 0; i--)
                s[i] = s[i - 1];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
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
            MemoryStore(value4, x & 65535, 2, "Int16");
            MemoryStore(value4 + 2, 2, 2, "Int16");
            MemoryStore(value4 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value4 + 3 * 2, (x + 1 | 0) & 65535, 2, "Int16");
            let value = SpanFromPointer(value4, 4, 2, "Uint16", Uint16Array);
            for (let i = GetSpanLength(value) - 1 | 0; i > 0; i--) {
              const reference = GetSpanItemReference(value, i);
              const value3 = GetSpanItemReference(value, i - 1 | 0).get();
              reference.set(value3 | 0);
            }
            let total = 0;
            let value2 = value;
            for (let j = 0; j < (GetSpanLength(value2) | 0); j++) {
              total = Math.imul(total, 31) + GetSpanItemReference(value2, j).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharRebind() => Check(
        """
        public static int Run(int x)
        {
            Span<char> s = stackalloc char[]
            {
                (char)x,
                (char)2,
                (char)3,
                (char)(x + 1)
            };
            var old = s;
            s = s[1..];
            s[0] = old[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference, GetSpanLength, SliceSpanFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value4 = LocAlloc(8);
            MemoryStore(value4, x & 65535, 2, "Int16");
            MemoryStore(value4 + 2, 2, 2, "Int16");
            MemoryStore(value4 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value4 + 3 * 2, (x + 1 | 0) & 65535, 2, "Int16");
            let result = SpanFromPointer(value4, 4, 2, "Uint16", Uint16Array);
            const value = result;
            result = SliceSpanFrom(result, 1);
            const reference = GetSpanItemReference(result, 0);
            const value3 = GetSpanItemReference(value, 0).get();
            reference.set(value3 | 0);
            let total = 0;
            let value2 = result;
            for (let i = 0; i < (GetSpanLength(value2) | 0); i++) {
              total = Math.imul(total, 31) + GetSpanItemReference(value2, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntOverlapRight() => Check(
        """
        public static int Run(int x)
        {
            Span<int> s = stackalloc int[]
            {
                (int)x,
                (int)2,
                (int)3,
                (int)(x + 1)
            };
            s[..3].CopyTo(s[1..]);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CopySpanTo, GetSpanItemReference, GetSpanLength, SliceSpan, SliceSpanFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(16);
            MemoryStore(value3, x, 4, "Int32");
            MemoryStore(value3 + 4, 2, 4, "Int32");
            MemoryStore(value3 + 2 * 4, 3, 4, "Int32");
            MemoryStore(value3 + 3 * 4, x + 1 | 0, 4, "Int32");
            const value = SpanFromPointer(value3, 4, 4, "Int32", Int32Array);
            let result = SliceSpan(value, 0, 3);
            const value2 = SliceSpanFrom(value, 1);
            CopySpanTo(result, value2);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 31) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntOverlapLeft() => Check(
        """
        public static int Run(int x)
        {
            Span<int> s = stackalloc int[]
            {
                (int)x,
                (int)2,
                (int)3,
                (int)(x + 1)
            };
            s[1..].CopyTo(s);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CopySpanTo, GetSpanItemReference, GetSpanLength, SliceSpanFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(16);
            MemoryStore(value2, x, 4, "Int32");
            MemoryStore(value2 + 4, 2, 4, "Int32");
            MemoryStore(value2 + 2 * 4, 3, 4, "Int32");
            MemoryStore(value2 + 3 * 4, x + 1 | 0, 4, "Int32");
            const value = SpanFromPointer(value2, 4, 4, "Int32", Int32Array);
            let result = SliceSpanFrom(value, 1);
            CopySpanTo(result, value);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 31) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntFill() => Check(
        """
        public static int Run(int x)
        {
            Span<int> s = stackalloc int[]
            {
                (int)x,
                (int)2,
                (int)3,
                (int)(x + 1)
            };
            s.Slice(1, 2).Fill((int)x);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { FillSpan, GetSpanItemReference, GetSpanLength, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(16);
            MemoryStore(value2, x, 4, "Int32");
            MemoryStore(value2 + 4, 2, 4, "Int32");
            MemoryStore(value2 + 2 * 4, 3, 4, "Int32");
            MemoryStore(value2 + 3 * 4, x + 1 | 0, 4, "Int32");
            const value = SpanFromPointer(value2, 4, 4, "Int32", Int32Array);
            let result = SliceSpan(value, 1, 2);
            FillSpan(result, x);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 31) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntByRef() => Check(
        """
        public static int Run(int x)
        {
            Span<int> s = stackalloc int[]
            {
                (int)x,
                (int)2,
                (int)3,
                (int)(x + 1)
            };
            foreach (ref var v in s)
                v++;
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference, GetSpanLength } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value5 = LocAlloc(16);
            MemoryStore(value5, x, 4, "Int32");
            MemoryStore(value5 + 4, 2, 4, "Int32");
            MemoryStore(value5 + 2 * 4, 3, 4, "Int32");
            MemoryStore(value5 + 3 * 4, x + 1 | 0, 4, "Int32");
            const value = SpanFromPointer(value5, 4, 4, "Int32", Int32Array);
            let value2 = value;
            for (let i = 0; i < (GetSpanLength(value2) | 0); i++) {
              const reference = GetSpanItemReference(value2, i);
              const value4 = reference.get();
              reference.set(value4 + 1 | 0);
            }
            let total = 0;
            let value3 = value;
            for (let j = 0; j < (GetSpanLength(value3) | 0); j++) {
              total = Math.imul(total, 31) + GetSpanItemReference(value3, j).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntRange() => Check(
        """
        public static int Run(int x)
        {
            Span<int> s = stackalloc int[]
            {
                (int)x,
                (int)2,
                (int)3,
                (int)(x + 1)
            };
            Range r = 1..^1;
            s[r][0] = s[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { Create, FromStart, GetOffset } from "./bcl/IndexModule.js";
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { Create as Create$1, End, Start as Start$1 } from "./bcl/RangeModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value8 = LocAlloc(16);
            MemoryStore(value8, x, 4, "Int32");
            MemoryStore(value8 + 4, 2, 4, "Int32");
            MemoryStore(value8 + 2 * 4, 3, 4, "Int32");
            MemoryStore(value8 + 3 * 4, x + 1 | 0, 4, "Int32");
            let value = SpanFromPointer(value8, 4, 4, "Int32", Int32Array);
            const value2 = Create$1(FromStart(1), Create(1, 1));
            const reference2 = CreateReference(() => value, $v => {
              value = $v;
            });
            let value3 = value2;
            const value4 = GetSpanLength(reference2);
            let result = Start$1(value3);
            const value5 = GetOffset(result, value4);
            result = End(value3);
            const reference = GetSpanItemReference(SliceSpan(reference2, value5, GetOffset(result, value4) - value5 | 0), 0);
            const value7 = GetSpanItemReference(value, 0).get();
            reference.set(value7 | 0);
            let total = 0;
            let value6 = value;
            for (let i = 0; i < (GetSpanLength(value6) | 0); i++) {
              total = Math.imul(total, 31) + GetSpanItemReference(value6, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntReadonly() => Check(
        """
        public static int Run(int x)
        {
            Span<int> s = stackalloc int[]
            {
                (int)x,
                (int)2,
                (int)3,
                (int)(x + 1)
            };
            ReadOnlySpan<int> view = s;
            s[0]++;
            return (int)view[0];
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value4 = LocAlloc(16);
            MemoryStore(value4, x, 4, "Int32");
            MemoryStore(value4 + 4, 2, 4, "Int32");
            MemoryStore(value4 + 2 * 4, 3, 4, "Int32");
            MemoryStore(value4 + 3 * 4, x + 1 | 0, 4, "Int32");
            const value = SpanFromPointer(value4, 4, 4, "Int32", Int32Array);
            const value2 = value;
            const reference = GetSpanItemReference(value, 0);
            const value3 = reference.get();
            reference.set(value3 + 1 | 0);
            return GetSpanItemReference(value2, 0).get();
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntIndex() => Check(
        """
        public static int Run(int x)
        {
            Span<int> s = stackalloc int[]
            {
                (int)x,
                (int)2,
                (int)3,
                (int)(x + 1)
            };
            Index i = ^(1 + (x & 1));
            s[i] = s[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { Create, GetOffset } from "./bcl/IndexModule.js";
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let reference;
            const value5 = LocAlloc(16);
            MemoryStore(value5, x, 4, "Int32");
            MemoryStore(value5 + 4, 2, 4, "Int32");
            MemoryStore(value5 + 2 * 4, 3, 4, "Int32");
            MemoryStore(value5 + 3 * 4, x + 1 | 0, 4, "Int32");
            let value = SpanFromPointer(value5, 4, 4, "Int32", Int32Array);
            const value2 = Create(1 + (x & 1) | 0, 1);
            reference = CreateReference(() => value, $v => {
              value = $v;
            });
            const reference2 = GetSpanItemReference(reference, GetOffset(value2, GetSpanLength(reference)));
            const value4 = GetSpanItemReference(value, 0).get();
            reference2.set(value4 | 0);
            let total = 0;
            let value3 = value;
            for (let i = 0; i < (GetSpanLength(value3) | 0); i++) {
              total = Math.imul(total, 31) + GetSpanItemReference(value3, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntSnapshot() => Check(
        """
        public static int Run(int x)
        {
            Span<int> s = stackalloc int[]
            {
                (int)x,
                (int)2,
                (int)3,
                (int)(x + 1)
            };
            var copy = s.ToArray();
            s[0]++;
            return (int)copy[0] * 10 + (int)s[0];
        }
        """,
        """
        import { CreateArray, GetArrayElement } from "./bcl/ArrayModule.js";
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference, SpanToArray } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value4 = LocAlloc(16);
            MemoryStore(value4, x, 4, "Int32");
            MemoryStore(value4 + 4, 2, 4, "Int32");
            MemoryStore(value4 + 2 * 4, 3, 4, "Int32");
            MemoryStore(value4 + 3 * 4, x + 1 | 0, 4, "Int32");
            let value = SpanFromPointer(value4, 4, 4, "Int32", Int32Array);
            const value3 = SpanToArray(value, "System.Int32[]", $array$int32);
            const reference = GetSpanItemReference(value, 0);
            const value2 = reference.get();
            reference.set(value2 + 1 | 0);
            return Math.imul(GetArrayElement(value3, 0, false) | 0, 10) + GetSpanItemReference(value, 0).get() | 0;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<int> s = stackalloc int[]
            {
                (int)x,
                (int)2,
                (int)3,
                (int)(x + 1)
            };
            ref int v = ref s[1];
            s[1] = s[0];
            v++;
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference, GetSpanLength } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value5 = LocAlloc(16);
            MemoryStore(value5, x, 4, "Int32");
            MemoryStore(value5 + 4, 2, 4, "Int32");
            MemoryStore(value5 + 2 * 4, 3, 4, "Int32");
            MemoryStore(value5 + 3 * 4, x + 1 | 0, 4, "Int32");
            const value = SpanFromPointer(value5, 4, 4, "Int32", Int32Array);
            const reference2 = GetSpanItemReference(value, 1);
            const reference = GetSpanItemReference(value, 1);
            const value4 = GetSpanItemReference(value, 0).get();
            reference.set(value4 | 0);
            const value3 = reference2.get();
            reference2.set(value3 + 1 | 0);
            let total = 0;
            let value2 = value;
            for (let i = 0; i < (GetSpanLength(value2) | 0); i++) {
              total = Math.imul(total, 31) + GetSpanItemReference(value2, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntReverseLoop() => Check(
        """
        public static int Run(int x)
        {
            Span<int> s = stackalloc int[]
            {
                (int)x,
                (int)2,
                (int)3,
                (int)(x + 1)
            };
            for (int i = s.Length - 1; i > 0; i--)
                s[i] = s[i - 1];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference, GetSpanLength } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value4 = LocAlloc(16);
            MemoryStore(value4, x, 4, "Int32");
            MemoryStore(value4 + 4, 2, 4, "Int32");
            MemoryStore(value4 + 2 * 4, 3, 4, "Int32");
            MemoryStore(value4 + 3 * 4, x + 1 | 0, 4, "Int32");
            let value = SpanFromPointer(value4, 4, 4, "Int32", Int32Array);
            for (let i = GetSpanLength(value) - 1 | 0; i > 0; i--) {
              const reference = GetSpanItemReference(value, i);
              const value3 = GetSpanItemReference(value, i - 1 | 0).get();
              reference.set(value3 | 0);
            }
            let total = 0;
            let value2 = value;
            for (let j = 0; j < (GetSpanLength(value2) | 0); j++) {
              total = Math.imul(total, 31) + GetSpanItemReference(value2, j).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntRebind() => Check(
        """
        public static int Run(int x)
        {
            Span<int> s = stackalloc int[]
            {
                (int)x,
                (int)2,
                (int)3,
                (int)(x + 1)
            };
            var old = s;
            s = s[1..];
            s[0] = old[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference, GetSpanLength, SliceSpanFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value4 = LocAlloc(16);
            MemoryStore(value4, x, 4, "Int32");
            MemoryStore(value4 + 4, 2, 4, "Int32");
            MemoryStore(value4 + 2 * 4, 3, 4, "Int32");
            MemoryStore(value4 + 3 * 4, x + 1 | 0, 4, "Int32");
            let result = SpanFromPointer(value4, 4, 4, "Int32", Int32Array);
            const value = result;
            result = SliceSpanFrom(result, 1);
            const reference = GetSpanItemReference(result, 0);
            const value3 = GetSpanItemReference(value, 0).get();
            reference.set(value3 | 0);
            let total = 0;
            let value2 = result;
            for (let i = 0; i < (GetSpanLength(value2) | 0); i++) {
              total = Math.imul(total, 31) + GetSpanItemReference(value2, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UintOverlapRight() => Check(
        """
        public static int Run(int x)
        {
            Span<uint> s = stackalloc uint[]
            {
                (uint)x,
                (uint)2,
                (uint)3,
                (uint)(x + 1)
            };
            s[..3].CopyTo(s[1..]);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CopySpanTo, GetSpanItemReference, GetSpanLength, SliceSpan, SliceSpanFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(16);
            MemoryStore(value3, x, 4, "Int32");
            MemoryStore(value3 + 4, 2, 4, "Int32");
            MemoryStore(value3 + 2 * 4, 3, 4, "Int32");
            MemoryStore(value3 + 3 * 4, x + 1 | 0, 4, "Int32");
            const value = SpanFromPointer(value3, 4, 4, "Int32", Uint32Array);
            let result = SliceSpan(value, 0, 3);
            const value2 = SliceSpanFrom(value, 1);
            CopySpanTo(result, value2);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 31) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UintOverlapLeft() => Check(
        """
        public static int Run(int x)
        {
            Span<uint> s = stackalloc uint[]
            {
                (uint)x,
                (uint)2,
                (uint)3,
                (uint)(x + 1)
            };
            s[1..].CopyTo(s);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CopySpanTo, GetSpanItemReference, GetSpanLength, SliceSpanFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(16);
            MemoryStore(value2, x, 4, "Int32");
            MemoryStore(value2 + 4, 2, 4, "Int32");
            MemoryStore(value2 + 2 * 4, 3, 4, "Int32");
            MemoryStore(value2 + 3 * 4, x + 1 | 0, 4, "Int32");
            const value = SpanFromPointer(value2, 4, 4, "Int32", Uint32Array);
            let result = SliceSpanFrom(value, 1);
            CopySpanTo(result, value);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 31) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UintFill() => Check(
        """
        public static int Run(int x)
        {
            Span<uint> s = stackalloc uint[]
            {
                (uint)x,
                (uint)2,
                (uint)3,
                (uint)(x + 1)
            };
            s.Slice(1, 2).Fill((uint)x);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { FillSpan, GetSpanItemReference, GetSpanLength, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(16);
            MemoryStore(value2, x, 4, "Int32");
            MemoryStore(value2 + 4, 2, 4, "Int32");
            MemoryStore(value2 + 2 * 4, 3, 4, "Int32");
            MemoryStore(value2 + 3 * 4, x + 1 | 0, 4, "Int32");
            const value = SpanFromPointer(value2, 4, 4, "Int32", Uint32Array);
            let result = SliceSpan(value, 1, 2);
            FillSpan(result, x);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 31) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UintByRef() => Check(
        """
        public static int Run(int x)
        {
            Span<uint> s = stackalloc uint[]
            {
                (uint)x,
                (uint)2,
                (uint)3,
                (uint)(x + 1)
            };
            foreach (ref var v in s)
                v++;
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference, GetSpanLength } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value5 = LocAlloc(16);
            MemoryStore(value5, x, 4, "Int32");
            MemoryStore(value5 + 4, 2, 4, "Int32");
            MemoryStore(value5 + 2 * 4, 3, 4, "Int32");
            MemoryStore(value5 + 3 * 4, x + 1 | 0, 4, "Int32");
            const value = SpanFromPointer(value5, 4, 4, "Int32", Uint32Array);
            let value2 = value;
            for (let i = 0; i < (GetSpanLength(value2) | 0); i++) {
              const reference = GetSpanItemReference(value2, i);
              const value4 = reference.get();
              reference.set(value4 + 1 | 0);
            }
            let total = 0;
            let value3 = value;
            for (let j = 0; j < (GetSpanLength(value3) | 0); j++) {
              total = Math.imul(total, 31) + GetSpanItemReference(value3, j).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UintRange() => Check(
        """
        public static int Run(int x)
        {
            Span<uint> s = stackalloc uint[]
            {
                (uint)x,
                (uint)2,
                (uint)3,
                (uint)(x + 1)
            };
            Range r = 1..^1;
            s[r][0] = s[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { Create, FromStart, GetOffset } from "./bcl/IndexModule.js";
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { Create as Create$1, End, Start as Start$1 } from "./bcl/RangeModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value8 = LocAlloc(16);
            MemoryStore(value8, x, 4, "Int32");
            MemoryStore(value8 + 4, 2, 4, "Int32");
            MemoryStore(value8 + 2 * 4, 3, 4, "Int32");
            MemoryStore(value8 + 3 * 4, x + 1 | 0, 4, "Int32");
            let value = SpanFromPointer(value8, 4, 4, "Int32", Uint32Array);
            const value2 = Create$1(FromStart(1), Create(1, 1));
            const reference2 = CreateReference(() => value, $v => {
              value = $v;
            });
            let value3 = value2;
            const value4 = GetSpanLength(reference2);
            let result = Start$1(value3);
            const value5 = GetOffset(result, value4);
            result = End(value3);
            const reference = GetSpanItemReference(SliceSpan(reference2, value5, GetOffset(result, value4) - value5 | 0), 0);
            const value7 = GetSpanItemReference(value, 0).get();
            reference.set(value7 | 0);
            let total = 0;
            let value6 = value;
            for (let i = 0; i < (GetSpanLength(value6) | 0); i++) {
              total = Math.imul(total, 31) + GetSpanItemReference(value6, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UintReadonly() => Check(
        """
        public static int Run(int x)
        {
            Span<uint> s = stackalloc uint[]
            {
                (uint)x,
                (uint)2,
                (uint)3,
                (uint)(x + 1)
            };
            ReadOnlySpan<uint> view = s;
            s[0]++;
            return (int)view[0];
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value4 = LocAlloc(16);
            MemoryStore(value4, x, 4, "Int32");
            MemoryStore(value4 + 4, 2, 4, "Int32");
            MemoryStore(value4 + 2 * 4, 3, 4, "Int32");
            MemoryStore(value4 + 3 * 4, x + 1 | 0, 4, "Int32");
            const value = SpanFromPointer(value4, 4, 4, "Int32", Uint32Array);
            const value2 = value;
            const reference = GetSpanItemReference(value, 0);
            const value3 = reference.get();
            reference.set(value3 + 1 | 0);
            return GetSpanItemReference(value2, 0).get();
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UintIndex() => Check(
        """
        public static int Run(int x)
        {
            Span<uint> s = stackalloc uint[]
            {
                (uint)x,
                (uint)2,
                (uint)3,
                (uint)(x + 1)
            };
            Index i = ^(1 + (x & 1));
            s[i] = s[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { Create, GetOffset } from "./bcl/IndexModule.js";
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let reference;
            const value5 = LocAlloc(16);
            MemoryStore(value5, x, 4, "Int32");
            MemoryStore(value5 + 4, 2, 4, "Int32");
            MemoryStore(value5 + 2 * 4, 3, 4, "Int32");
            MemoryStore(value5 + 3 * 4, x + 1 | 0, 4, "Int32");
            let value = SpanFromPointer(value5, 4, 4, "Int32", Uint32Array);
            const value2 = Create(1 + (x & 1) | 0, 1);
            reference = CreateReference(() => value, $v => {
              value = $v;
            });
            const reference2 = GetSpanItemReference(reference, GetOffset(value2, GetSpanLength(reference)));
            const value4 = GetSpanItemReference(value, 0).get();
            reference2.set(value4 | 0);
            let total = 0;
            let value3 = value;
            for (let i = 0; i < (GetSpanLength(value3) | 0); i++) {
              total = Math.imul(total, 31) + GetSpanItemReference(value3, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UintSnapshot() => Check(
        """
        public static int Run(int x)
        {
            Span<uint> s = stackalloc uint[]
            {
                (uint)x,
                (uint)2,
                (uint)3,
                (uint)(x + 1)
            };
            var copy = s.ToArray();
            s[0]++;
            return (int)copy[0] * 10 + (int)s[0];
        }
        """,
        """
        import { CreateArray, GetArrayElement } from "./bcl/ArrayModule.js";
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference, SpanToArray } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value4 = LocAlloc(16);
            MemoryStore(value4, x, 4, "Int32");
            MemoryStore(value4 + 4, 2, 4, "Int32");
            MemoryStore(value4 + 2 * 4, 3, 4, "Int32");
            MemoryStore(value4 + 3 * 4, x + 1 | 0, 4, "Int32");
            let value = SpanFromPointer(value4, 4, 4, "Int32", Uint32Array);
            const value3 = SpanToArray(value, "System.UInt32[]", $array$uint32);
            const reference = GetSpanItemReference(value, 0);
            const value2 = reference.get();
            reference.set(value2 + 1 | 0);
            return Math.imul(GetArrayElement(value3, 0, false) | 0, 10) + GetSpanItemReference(value, 0).get() | 0;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$uint32($length) {
          return CreateArray(Uint32Array, $length, "System.UInt32", null);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UintAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<uint> s = stackalloc uint[]
            {
                (uint)x,
                (uint)2,
                (uint)3,
                (uint)(x + 1)
            };
            ref uint v = ref s[1];
            s[1] = s[0];
            v++;
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference, GetSpanLength } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value5 = LocAlloc(16);
            MemoryStore(value5, x, 4, "Int32");
            MemoryStore(value5 + 4, 2, 4, "Int32");
            MemoryStore(value5 + 2 * 4, 3, 4, "Int32");
            MemoryStore(value5 + 3 * 4, x + 1 | 0, 4, "Int32");
            const value = SpanFromPointer(value5, 4, 4, "Int32", Uint32Array);
            const reference2 = GetSpanItemReference(value, 1);
            const reference = GetSpanItemReference(value, 1);
            const value4 = GetSpanItemReference(value, 0).get();
            reference.set(value4 | 0);
            const value3 = reference2.get();
            reference2.set(value3 + 1 | 0);
            let total = 0;
            let value2 = value;
            for (let i = 0; i < (GetSpanLength(value2) | 0); i++) {
              total = Math.imul(total, 31) + GetSpanItemReference(value2, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UintReverseLoop() => Check(
        """
        public static int Run(int x)
        {
            Span<uint> s = stackalloc uint[]
            {
                (uint)x,
                (uint)2,
                (uint)3,
                (uint)(x + 1)
            };
            for (int i = s.Length - 1; i > 0; i--)
                s[i] = s[i - 1];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference, GetSpanLength } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value4 = LocAlloc(16);
            MemoryStore(value4, x, 4, "Int32");
            MemoryStore(value4 + 4, 2, 4, "Int32");
            MemoryStore(value4 + 2 * 4, 3, 4, "Int32");
            MemoryStore(value4 + 3 * 4, x + 1 | 0, 4, "Int32");
            let value = SpanFromPointer(value4, 4, 4, "Int32", Uint32Array);
            for (let i = GetSpanLength(value) - 1 | 0; i > 0; i--) {
              const reference = GetSpanItemReference(value, i);
              const value3 = GetSpanItemReference(value, i - 1 | 0).get();
              reference.set(value3 | 0);
            }
            let total = 0;
            let value2 = value;
            for (let j = 0; j < (GetSpanLength(value2) | 0); j++) {
              total = Math.imul(total, 31) + GetSpanItemReference(value2, j).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UintRebind() => Check(
        """
        public static int Run(int x)
        {
            Span<uint> s = stackalloc uint[]
            {
                (uint)x,
                (uint)2,
                (uint)3,
                (uint)(x + 1)
            };
            var old = s;
            s = s[1..];
            s[0] = old[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference, GetSpanLength, SliceSpanFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value4 = LocAlloc(16);
            MemoryStore(value4, x, 4, "Int32");
            MemoryStore(value4 + 4, 2, 4, "Int32");
            MemoryStore(value4 + 2 * 4, 3, 4, "Int32");
            MemoryStore(value4 + 3 * 4, x + 1 | 0, 4, "Int32");
            let result = SpanFromPointer(value4, 4, 4, "Int32", Uint32Array);
            const value = result;
            result = SliceSpanFrom(result, 1);
            const reference = GetSpanItemReference(result, 0);
            const value3 = GetSpanItemReference(value, 0).get();
            reference.set(value3 | 0);
            let total = 0;
            let value2 = result;
            for (let i = 0; i < (GetSpanLength(value2) | 0); i++) {
              total = Math.imul(total, 31) + GetSpanItemReference(value2, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongOverlapRight() => Check(
        """
        public static int Run(int x)
        {
            Span<long> s = stackalloc long[]
            {
                (long)x,
                (long)2,
                (long)3,
                (long)(x + 1)
            };
            s[..3].CopyTo(s[1..]);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CopySpanTo, GetSpanItemReference, GetSpanLength, SliceSpan, SliceSpanFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(32);
            MemoryStore(value3, x, 8, "BigInt64");
            MemoryStore(value3 + 8, 2, 8, "BigInt64");
            MemoryStore(value3 + 2 * 8, 3, 8, "BigInt64");
            MemoryStore(value3 + 3 * 8, x + 1 | 0, 8, "BigInt64");
            const value = SpanFromPointer(value3, 4, 8, "BigInt64", Float64Array);
            let result = SliceSpan(value, 0, 3);
            const value2 = SliceSpanFrom(value, 1);
            CopySpanTo(result, value2);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 31) + (GetSpanItemReference(result, i).get() | 0) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongOverlapLeft() => Check(
        """
        public static int Run(int x)
        {
            Span<long> s = stackalloc long[]
            {
                (long)x,
                (long)2,
                (long)3,
                (long)(x + 1)
            };
            s[1..].CopyTo(s);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CopySpanTo, GetSpanItemReference, GetSpanLength, SliceSpanFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(32);
            MemoryStore(value2, x, 8, "BigInt64");
            MemoryStore(value2 + 8, 2, 8, "BigInt64");
            MemoryStore(value2 + 2 * 8, 3, 8, "BigInt64");
            MemoryStore(value2 + 3 * 8, x + 1 | 0, 8, "BigInt64");
            const value = SpanFromPointer(value2, 4, 8, "BigInt64", Float64Array);
            let result = SliceSpanFrom(value, 1);
            CopySpanTo(result, value);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 31) + (GetSpanItemReference(result, i).get() | 0) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongFill() => Check(
        """
        public static int Run(int x)
        {
            Span<long> s = stackalloc long[]
            {
                (long)x,
                (long)2,
                (long)3,
                (long)(x + 1)
            };
            s.Slice(1, 2).Fill((long)x);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { FillSpan, GetSpanItemReference, GetSpanLength, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(32);
            MemoryStore(value2, x, 8, "BigInt64");
            MemoryStore(value2 + 8, 2, 8, "BigInt64");
            MemoryStore(value2 + 2 * 8, 3, 8, "BigInt64");
            MemoryStore(value2 + 3 * 8, x + 1 | 0, 8, "BigInt64");
            const value = SpanFromPointer(value2, 4, 8, "BigInt64", Float64Array);
            let result = SliceSpan(value, 1, 2);
            FillSpan(result, x);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 31) + (GetSpanItemReference(result, i).get() | 0) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongByRef() => Check(
        """
        public static int Run(int x)
        {
            Span<long> s = stackalloc long[]
            {
                (long)x,
                (long)2,
                (long)3,
                (long)(x + 1)
            };
            foreach (ref var v in s)
                v++;
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference, GetSpanLength } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value5 = LocAlloc(32);
            MemoryStore(value5, x, 8, "BigInt64");
            MemoryStore(value5 + 8, 2, 8, "BigInt64");
            MemoryStore(value5 + 2 * 8, 3, 8, "BigInt64");
            MemoryStore(value5 + 3 * 8, x + 1 | 0, 8, "BigInt64");
            const value = SpanFromPointer(value5, 4, 8, "BigInt64", Float64Array);
            let value2 = value;
            for (let i = 0; i < (GetSpanLength(value2) | 0); i++) {
              const reference = GetSpanItemReference(value2, i);
              const value4 = reference.get();
              reference.set(value4 + 1);
            }
            let total = 0;
            let value3 = value;
            for (let j = 0; j < (GetSpanLength(value3) | 0); j++) {
              total = Math.imul(total, 31) + (GetSpanItemReference(value3, j).get() | 0) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongRange() => Check(
        """
        public static int Run(int x)
        {
            Span<long> s = stackalloc long[]
            {
                (long)x,
                (long)2,
                (long)3,
                (long)(x + 1)
            };
            Range r = 1..^1;
            s[r][0] = s[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { Create, FromStart, GetOffset } from "./bcl/IndexModule.js";
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { Create as Create$1, End, Start as Start$1 } from "./bcl/RangeModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value8 = LocAlloc(32);
            MemoryStore(value8, x, 8, "BigInt64");
            MemoryStore(value8 + 8, 2, 8, "BigInt64");
            MemoryStore(value8 + 2 * 8, 3, 8, "BigInt64");
            MemoryStore(value8 + 3 * 8, x + 1 | 0, 8, "BigInt64");
            let value = SpanFromPointer(value8, 4, 8, "BigInt64", Float64Array);
            const value2 = Create$1(FromStart(1), Create(1, 1));
            const reference2 = CreateReference(() => value, $v => {
              value = $v;
            });
            let value3 = value2;
            const value4 = GetSpanLength(reference2);
            let result = Start$1(value3);
            const value5 = GetOffset(result, value4);
            result = End(value3);
            const reference = GetSpanItemReference(SliceSpan(reference2, value5, GetOffset(result, value4) - value5 | 0), 0);
            const value7 = GetSpanItemReference(value, 0).get();
            reference.set(value7);
            let total = 0;
            let value6 = value;
            for (let i = 0; i < (GetSpanLength(value6) | 0); i++) {
              total = Math.imul(total, 31) + (GetSpanItemReference(value6, i).get() | 0) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongReadonly() => Check(
        """
        public static int Run(int x)
        {
            Span<long> s = stackalloc long[]
            {
                (long)x,
                (long)2,
                (long)3,
                (long)(x + 1)
            };
            ReadOnlySpan<long> view = s;
            s[0]++;
            return (int)view[0];
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value4 = LocAlloc(32);
            MemoryStore(value4, x, 8, "BigInt64");
            MemoryStore(value4 + 8, 2, 8, "BigInt64");
            MemoryStore(value4 + 2 * 8, 3, 8, "BigInt64");
            MemoryStore(value4 + 3 * 8, x + 1 | 0, 8, "BigInt64");
            const value = SpanFromPointer(value4, 4, 8, "BigInt64", Float64Array);
            const value2 = value;
            const reference = GetSpanItemReference(value, 0);
            const value3 = reference.get();
            reference.set(value3 + 1);
            return GetSpanItemReference(value2, 0).get() | 0;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongIndex() => Check(
        """
        public static int Run(int x)
        {
            Span<long> s = stackalloc long[]
            {
                (long)x,
                (long)2,
                (long)3,
                (long)(x + 1)
            };
            Index i = ^(1 + (x & 1));
            s[i] = s[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { Create, GetOffset } from "./bcl/IndexModule.js";
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let reference;
            const value5 = LocAlloc(32);
            MemoryStore(value5, x, 8, "BigInt64");
            MemoryStore(value5 + 8, 2, 8, "BigInt64");
            MemoryStore(value5 + 2 * 8, 3, 8, "BigInt64");
            MemoryStore(value5 + 3 * 8, x + 1 | 0, 8, "BigInt64");
            let value = SpanFromPointer(value5, 4, 8, "BigInt64", Float64Array);
            const value2 = Create(1 + (x & 1) | 0, 1);
            reference = CreateReference(() => value, $v => {
              value = $v;
            });
            const reference2 = GetSpanItemReference(reference, GetOffset(value2, GetSpanLength(reference)));
            const value4 = GetSpanItemReference(value, 0).get();
            reference2.set(value4);
            let total = 0;
            let value3 = value;
            for (let i = 0; i < (GetSpanLength(value3) | 0); i++) {
              total = Math.imul(total, 31) + (GetSpanItemReference(value3, i).get() | 0) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongSnapshot() => Check(
        """
        public static int Run(int x)
        {
            Span<long> s = stackalloc long[]
            {
                (long)x,
                (long)2,
                (long)3,
                (long)(x + 1)
            };
            var copy = s.ToArray();
            s[0]++;
            return (int)copy[0] * 10 + (int)s[0];
        }
        """,
        """
        import { CreateArray, GetArrayElement } from "./bcl/ArrayModule.js";
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference, SpanToArray } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value4 = LocAlloc(32);
            MemoryStore(value4, x, 8, "BigInt64");
            MemoryStore(value4 + 8, 2, 8, "BigInt64");
            MemoryStore(value4 + 2 * 8, 3, 8, "BigInt64");
            MemoryStore(value4 + 3 * 8, x + 1 | 0, 8, "BigInt64");
            let value = SpanFromPointer(value4, 4, 8, "BigInt64", Float64Array);
            const value3 = SpanToArray(value, "System.Int64[]", $array$int64);
            const reference = GetSpanItemReference(value, 0);
            const value2 = reference.get();
            reference.set(value2 + 1);
            return Math.imul(GetArrayElement(value3, 0, false) | 0, 10) + (GetSpanItemReference(value, 0).get() | 0) | 0;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$int64($length) {
          return CreateArray(Float64Array, $length, "System.Int64", null, "BigInt64");
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<long> s = stackalloc long[]
            {
                (long)x,
                (long)2,
                (long)3,
                (long)(x + 1)
            };
            ref long v = ref s[1];
            s[1] = s[0];
            v++;
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference, GetSpanLength } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value5 = LocAlloc(32);
            MemoryStore(value5, x, 8, "BigInt64");
            MemoryStore(value5 + 8, 2, 8, "BigInt64");
            MemoryStore(value5 + 2 * 8, 3, 8, "BigInt64");
            MemoryStore(value5 + 3 * 8, x + 1 | 0, 8, "BigInt64");
            const value = SpanFromPointer(value5, 4, 8, "BigInt64", Float64Array);
            const reference2 = GetSpanItemReference(value, 1);
            const reference = GetSpanItemReference(value, 1);
            const value4 = GetSpanItemReference(value, 0).get();
            reference.set(value4);
            const value3 = reference2.get();
            reference2.set(value3 + 1);
            let total = 0;
            let value2 = value;
            for (let i = 0; i < (GetSpanLength(value2) | 0); i++) {
              total = Math.imul(total, 31) + (GetSpanItemReference(value2, i).get() | 0) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongReverseLoop() => Check(
        """
        public static int Run(int x)
        {
            Span<long> s = stackalloc long[]
            {
                (long)x,
                (long)2,
                (long)3,
                (long)(x + 1)
            };
            for (int i = s.Length - 1; i > 0; i--)
                s[i] = s[i - 1];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference, GetSpanLength } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value4 = LocAlloc(32);
            MemoryStore(value4, x, 8, "BigInt64");
            MemoryStore(value4 + 8, 2, 8, "BigInt64");
            MemoryStore(value4 + 2 * 8, 3, 8, "BigInt64");
            MemoryStore(value4 + 3 * 8, x + 1 | 0, 8, "BigInt64");
            let value = SpanFromPointer(value4, 4, 8, "BigInt64", Float64Array);
            for (let i = GetSpanLength(value) - 1 | 0; i > 0; i--) {
              const reference = GetSpanItemReference(value, i);
              const value3 = GetSpanItemReference(value, i - 1 | 0).get();
              reference.set(value3);
            }
            let total = 0;
            let value2 = value;
            for (let j = 0; j < (GetSpanLength(value2) | 0); j++) {
              total = Math.imul(total, 31) + (GetSpanItemReference(value2, j).get() | 0) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongRebind() => Check(
        """
        public static int Run(int x)
        {
            Span<long> s = stackalloc long[]
            {
                (long)x,
                (long)2,
                (long)3,
                (long)(x + 1)
            };
            var old = s;
            s = s[1..];
            s[0] = old[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference, GetSpanLength, SliceSpanFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value4 = LocAlloc(32);
            MemoryStore(value4, x, 8, "BigInt64");
            MemoryStore(value4 + 8, 2, 8, "BigInt64");
            MemoryStore(value4 + 2 * 8, 3, 8, "BigInt64");
            MemoryStore(value4 + 3 * 8, x + 1 | 0, 8, "BigInt64");
            let result = SpanFromPointer(value4, 4, 8, "BigInt64", Float64Array);
            const value = result;
            result = SliceSpanFrom(result, 1);
            const reference = GetSpanItemReference(result, 0);
            const value3 = GetSpanItemReference(value, 0).get();
            reference.set(value3);
            let total = 0;
            let value2 = result;
            for (let i = 0; i < (GetSpanLength(value2) | 0); i++) {
              total = Math.imul(total, 31) + (GetSpanItemReference(value2, i).get() | 0) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UlongOverlapRight() => Check(
        """
        public static int Run(int x)
        {
            Span<ulong> s = stackalloc ulong[]
            {
                (ulong)x,
                (ulong)2,
                (ulong)3,
                (ulong)(x + 1)
            };
            s[..3].CopyTo(s[1..]);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CopySpanTo, GetSpanItemReference, GetSpanLength, SliceSpan, SliceSpanFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(32);
            MemoryStore(value3, x, 8, "BigInt64");
            MemoryStore(value3 + 8, 2, 8, "BigInt64");
            MemoryStore(value3 + 2 * 8, 3, 8, "BigInt64");
            MemoryStore(value3 + 3 * 8, x + 1 | 0, 8, "BigInt64");
            const value = SpanFromPointer(value3, 4, 8, "BigInt64", Float64Array);
            let result = SliceSpan(value, 0, 3);
            const value2 = SliceSpanFrom(value, 1);
            CopySpanTo(result, value2);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 31) + (GetSpanItemReference(result, i).get() | 0) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UlongOverlapLeft() => Check(
        """
        public static int Run(int x)
        {
            Span<ulong> s = stackalloc ulong[]
            {
                (ulong)x,
                (ulong)2,
                (ulong)3,
                (ulong)(x + 1)
            };
            s[1..].CopyTo(s);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CopySpanTo, GetSpanItemReference, GetSpanLength, SliceSpanFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(32);
            MemoryStore(value2, x, 8, "BigInt64");
            MemoryStore(value2 + 8, 2, 8, "BigInt64");
            MemoryStore(value2 + 2 * 8, 3, 8, "BigInt64");
            MemoryStore(value2 + 3 * 8, x + 1 | 0, 8, "BigInt64");
            const value = SpanFromPointer(value2, 4, 8, "BigInt64", Float64Array);
            let result = SliceSpanFrom(value, 1);
            CopySpanTo(result, value);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 31) + (GetSpanItemReference(result, i).get() | 0) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UlongFill() => Check(
        """
        public static int Run(int x)
        {
            Span<ulong> s = stackalloc ulong[]
            {
                (ulong)x,
                (ulong)2,
                (ulong)3,
                (ulong)(x + 1)
            };
            s.Slice(1, 2).Fill((ulong)x);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { FillSpan, GetSpanItemReference, GetSpanLength, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(32);
            MemoryStore(value2, x, 8, "BigInt64");
            MemoryStore(value2 + 8, 2, 8, "BigInt64");
            MemoryStore(value2 + 2 * 8, 3, 8, "BigInt64");
            MemoryStore(value2 + 3 * 8, x + 1 | 0, 8, "BigInt64");
            const value = SpanFromPointer(value2, 4, 8, "BigInt64", Float64Array);
            let result = SliceSpan(value, 1, 2);
            FillSpan(result, x);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 31) + (GetSpanItemReference(result, i).get() | 0) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UlongByRef() => Check(
        """
        public static int Run(int x)
        {
            Span<ulong> s = stackalloc ulong[]
            {
                (ulong)x,
                (ulong)2,
                (ulong)3,
                (ulong)(x + 1)
            };
            foreach (ref var v in s)
                v++;
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference, GetSpanLength } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value5 = LocAlloc(32);
            MemoryStore(value5, x, 8, "BigInt64");
            MemoryStore(value5 + 8, 2, 8, "BigInt64");
            MemoryStore(value5 + 2 * 8, 3, 8, "BigInt64");
            MemoryStore(value5 + 3 * 8, x + 1 | 0, 8, "BigInt64");
            const value = SpanFromPointer(value5, 4, 8, "BigInt64", Float64Array);
            let value2 = value;
            for (let i = 0; i < (GetSpanLength(value2) | 0); i++) {
              const reference = GetSpanItemReference(value2, i);
              const value4 = reference.get();
              reference.set(value4 + 1);
            }
            let total = 0;
            let value3 = value;
            for (let j = 0; j < (GetSpanLength(value3) | 0); j++) {
              total = Math.imul(total, 31) + (GetSpanItemReference(value3, j).get() | 0) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UlongRange() => Check(
        """
        public static int Run(int x)
        {
            Span<ulong> s = stackalloc ulong[]
            {
                (ulong)x,
                (ulong)2,
                (ulong)3,
                (ulong)(x + 1)
            };
            Range r = 1..^1;
            s[r][0] = s[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { Create, FromStart, GetOffset } from "./bcl/IndexModule.js";
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { Create as Create$1, End, Start as Start$1 } from "./bcl/RangeModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value8 = LocAlloc(32);
            MemoryStore(value8, x, 8, "BigInt64");
            MemoryStore(value8 + 8, 2, 8, "BigInt64");
            MemoryStore(value8 + 2 * 8, 3, 8, "BigInt64");
            MemoryStore(value8 + 3 * 8, x + 1 | 0, 8, "BigInt64");
            let value = SpanFromPointer(value8, 4, 8, "BigInt64", Float64Array);
            const value2 = Create$1(FromStart(1), Create(1, 1));
            const reference2 = CreateReference(() => value, $v => {
              value = $v;
            });
            let value3 = value2;
            const value4 = GetSpanLength(reference2);
            let result = Start$1(value3);
            const value5 = GetOffset(result, value4);
            result = End(value3);
            const reference = GetSpanItemReference(SliceSpan(reference2, value5, GetOffset(result, value4) - value5 | 0), 0);
            const value7 = GetSpanItemReference(value, 0).get();
            reference.set(value7);
            let total = 0;
            let value6 = value;
            for (let i = 0; i < (GetSpanLength(value6) | 0); i++) {
              total = Math.imul(total, 31) + (GetSpanItemReference(value6, i).get() | 0) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UlongReadonly() => Check(
        """
        public static int Run(int x)
        {
            Span<ulong> s = stackalloc ulong[]
            {
                (ulong)x,
                (ulong)2,
                (ulong)3,
                (ulong)(x + 1)
            };
            ReadOnlySpan<ulong> view = s;
            s[0]++;
            return (int)view[0];
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value4 = LocAlloc(32);
            MemoryStore(value4, x, 8, "BigInt64");
            MemoryStore(value4 + 8, 2, 8, "BigInt64");
            MemoryStore(value4 + 2 * 8, 3, 8, "BigInt64");
            MemoryStore(value4 + 3 * 8, x + 1 | 0, 8, "BigInt64");
            const value = SpanFromPointer(value4, 4, 8, "BigInt64", Float64Array);
            const value2 = value;
            const reference = GetSpanItemReference(value, 0);
            const value3 = reference.get();
            reference.set(value3 + 1);
            return GetSpanItemReference(value2, 0).get() | 0;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UlongIndex() => Check(
        """
        public static int Run(int x)
        {
            Span<ulong> s = stackalloc ulong[]
            {
                (ulong)x,
                (ulong)2,
                (ulong)3,
                (ulong)(x + 1)
            };
            Index i = ^(1 + (x & 1));
            s[i] = s[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { Create, GetOffset } from "./bcl/IndexModule.js";
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let reference;
            const value5 = LocAlloc(32);
            MemoryStore(value5, x, 8, "BigInt64");
            MemoryStore(value5 + 8, 2, 8, "BigInt64");
            MemoryStore(value5 + 2 * 8, 3, 8, "BigInt64");
            MemoryStore(value5 + 3 * 8, x + 1 | 0, 8, "BigInt64");
            let value = SpanFromPointer(value5, 4, 8, "BigInt64", Float64Array);
            const value2 = Create(1 + (x & 1) | 0, 1);
            reference = CreateReference(() => value, $v => {
              value = $v;
            });
            const reference2 = GetSpanItemReference(reference, GetOffset(value2, GetSpanLength(reference)));
            const value4 = GetSpanItemReference(value, 0).get();
            reference2.set(value4);
            let total = 0;
            let value3 = value;
            for (let i = 0; i < (GetSpanLength(value3) | 0); i++) {
              total = Math.imul(total, 31) + (GetSpanItemReference(value3, i).get() | 0) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UlongSnapshot() => Check(
        """
        public static int Run(int x)
        {
            Span<ulong> s = stackalloc ulong[]
            {
                (ulong)x,
                (ulong)2,
                (ulong)3,
                (ulong)(x + 1)
            };
            var copy = s.ToArray();
            s[0]++;
            return (int)copy[0] * 10 + (int)s[0];
        }
        """,
        """
        import { CreateArray, GetArrayElement } from "./bcl/ArrayModule.js";
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference, SpanToArray } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value4 = LocAlloc(32);
            MemoryStore(value4, x, 8, "BigInt64");
            MemoryStore(value4 + 8, 2, 8, "BigInt64");
            MemoryStore(value4 + 2 * 8, 3, 8, "BigInt64");
            MemoryStore(value4 + 3 * 8, x + 1 | 0, 8, "BigInt64");
            let value = SpanFromPointer(value4, 4, 8, "BigInt64", Float64Array);
            const value3 = SpanToArray(value, "System.UInt64[]", $array$uint64);
            const reference = GetSpanItemReference(value, 0);
            const value2 = reference.get();
            reference.set(value2 + 1);
            return Math.imul(GetArrayElement(value3, 0, false) | 0, 10) + (GetSpanItemReference(value, 0).get() | 0) | 0;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$uint64($length) {
          return CreateArray(Float64Array, $length, "System.UInt64", null, "BigInt64");
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UlongAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<ulong> s = stackalloc ulong[]
            {
                (ulong)x,
                (ulong)2,
                (ulong)3,
                (ulong)(x + 1)
            };
            ref ulong v = ref s[1];
            s[1] = s[0];
            v++;
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference, GetSpanLength } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value5 = LocAlloc(32);
            MemoryStore(value5, x, 8, "BigInt64");
            MemoryStore(value5 + 8, 2, 8, "BigInt64");
            MemoryStore(value5 + 2 * 8, 3, 8, "BigInt64");
            MemoryStore(value5 + 3 * 8, x + 1 | 0, 8, "BigInt64");
            const value = SpanFromPointer(value5, 4, 8, "BigInt64", Float64Array);
            const reference2 = GetSpanItemReference(value, 1);
            const reference = GetSpanItemReference(value, 1);
            const value4 = GetSpanItemReference(value, 0).get();
            reference.set(value4);
            const value3 = reference2.get();
            reference2.set(value3 + 1);
            let total = 0;
            let value2 = value;
            for (let i = 0; i < (GetSpanLength(value2) | 0); i++) {
              total = Math.imul(total, 31) + (GetSpanItemReference(value2, i).get() | 0) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UlongReverseLoop() => Check(
        """
        public static int Run(int x)
        {
            Span<ulong> s = stackalloc ulong[]
            {
                (ulong)x,
                (ulong)2,
                (ulong)3,
                (ulong)(x + 1)
            };
            for (int i = s.Length - 1; i > 0; i--)
                s[i] = s[i - 1];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference, GetSpanLength } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value4 = LocAlloc(32);
            MemoryStore(value4, x, 8, "BigInt64");
            MemoryStore(value4 + 8, 2, 8, "BigInt64");
            MemoryStore(value4 + 2 * 8, 3, 8, "BigInt64");
            MemoryStore(value4 + 3 * 8, x + 1 | 0, 8, "BigInt64");
            let value = SpanFromPointer(value4, 4, 8, "BigInt64", Float64Array);
            for (let i = GetSpanLength(value) - 1 | 0; i > 0; i--) {
              const reference = GetSpanItemReference(value, i);
              const value3 = GetSpanItemReference(value, i - 1 | 0).get();
              reference.set(value3);
            }
            let total = 0;
            let value2 = value;
            for (let j = 0; j < (GetSpanLength(value2) | 0); j++) {
              total = Math.imul(total, 31) + (GetSpanItemReference(value2, j).get() | 0) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UlongRebind() => Check(
        """
        public static int Run(int x)
        {
            Span<ulong> s = stackalloc ulong[]
            {
                (ulong)x,
                (ulong)2,
                (ulong)3,
                (ulong)(x + 1)
            };
            var old = s;
            s = s[1..];
            s[0] = old[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference, GetSpanLength, SliceSpanFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value4 = LocAlloc(32);
            MemoryStore(value4, x, 8, "BigInt64");
            MemoryStore(value4 + 8, 2, 8, "BigInt64");
            MemoryStore(value4 + 2 * 8, 3, 8, "BigInt64");
            MemoryStore(value4 + 3 * 8, x + 1 | 0, 8, "BigInt64");
            let result = SpanFromPointer(value4, 4, 8, "BigInt64", Float64Array);
            const value = result;
            result = SliceSpanFrom(result, 1);
            const reference = GetSpanItemReference(result, 0);
            const value3 = GetSpanItemReference(value, 0).get();
            reference.set(value3);
            let total = 0;
            let value2 = result;
            for (let i = 0; i < (GetSpanLength(value2) | 0); i++) {
              total = Math.imul(total, 31) + (GetSpanItemReference(value2, i).get() | 0) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatOverlapRight() => Check(
        """
        public static int Run(int x)
        {
            Span<float> s = stackalloc float[]
            {
                (float)x,
                (float)2,
                (float)3,
                (float)(x + 1)
            };
            s[..3].CopyTo(s[1..]);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { CopySpanTo, GetSpanItemReference, GetSpanLength, SliceSpan, SliceSpanFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(16);
            MemoryStore(value3, Math.fround(x), 4, "Float32");
            MemoryStore(value3 + 4, Math.fround(2), 4, "Float32");
            MemoryStore(value3 + 2 * 4, Math.fround(3), 4, "Float32");
            MemoryStore(value3 + 3 * 4, Math.fround(x + 1 | 0), 4, "Float32");
            const value = SpanFromPointer(value3, 4, 4, "Float32", Float32Array);
            let result = SliceSpan(value, 0, 3);
            const value2 = SliceSpanFrom(value, 1);
            CopySpanTo(result, value2);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 31) + FloatToInt32(GetSpanItemReference(result, i).get(), -2147483648, 2147483647) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatOverlapLeft() => Check(
        """
        public static int Run(int x)
        {
            Span<float> s = stackalloc float[]
            {
                (float)x,
                (float)2,
                (float)3,
                (float)(x + 1)
            };
            s[1..].CopyTo(s);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { CopySpanTo, GetSpanItemReference, GetSpanLength, SliceSpanFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(16);
            MemoryStore(value2, Math.fround(x), 4, "Float32");
            MemoryStore(value2 + 4, Math.fround(2), 4, "Float32");
            MemoryStore(value2 + 2 * 4, Math.fround(3), 4, "Float32");
            MemoryStore(value2 + 3 * 4, Math.fround(x + 1 | 0), 4, "Float32");
            const value = SpanFromPointer(value2, 4, 4, "Float32", Float32Array);
            let result = SliceSpanFrom(value, 1);
            CopySpanTo(result, value);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 31) + FloatToInt32(GetSpanItemReference(result, i).get(), -2147483648, 2147483647) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatFill() => Check(
        """
        public static int Run(int x)
        {
            Span<float> s = stackalloc float[]
            {
                (float)x,
                (float)2,
                (float)3,
                (float)(x + 1)
            };
            s.Slice(1, 2).Fill((float)x);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { FillSpan, GetSpanItemReference, GetSpanLength, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(16);
            MemoryStore(value2, Math.fround(x), 4, "Float32");
            MemoryStore(value2 + 4, Math.fround(2), 4, "Float32");
            MemoryStore(value2 + 2 * 4, Math.fround(3), 4, "Float32");
            MemoryStore(value2 + 3 * 4, Math.fround(x + 1 | 0), 4, "Float32");
            const value = SpanFromPointer(value2, 4, 4, "Float32", Float32Array);
            let result = SliceSpan(value, 1, 2);
            FillSpan(result, Math.fround(x));
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 31) + FloatToInt32(GetSpanItemReference(result, i).get(), -2147483648, 2147483647) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatByRef() => Check(
        """
        public static int Run(int x)
        {
            Span<float> s = stackalloc float[]
            {
                (float)x,
                (float)2,
                (float)3,
                (float)(x + 1)
            };
            foreach (ref var v in s)
                v++;
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { GetSpanItemReference, GetSpanLength } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value5 = LocAlloc(16);
            MemoryStore(value5, Math.fround(x), 4, "Float32");
            MemoryStore(value5 + 4, Math.fround(2), 4, "Float32");
            MemoryStore(value5 + 2 * 4, Math.fround(3), 4, "Float32");
            MemoryStore(value5 + 3 * 4, Math.fround(x + 1 | 0), 4, "Float32");
            const value = SpanFromPointer(value5, 4, 4, "Float32", Float32Array);
            let value2 = value;
            for (let i = 0; i < (GetSpanLength(value2) | 0); i++) {
              const reference = GetSpanItemReference(value2, i);
              const value4 = reference.get();
              reference.set(Math.fround(Math.fround(value4 + Math.fround(1))));
            }
            let total = 0;
            let value3 = value;
            for (let j = 0; j < (GetSpanLength(value3) | 0); j++) {
              total = Math.imul(total, 31) + FloatToInt32(GetSpanItemReference(value3, j).get(), -2147483648, 2147483647) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatRange() => Check(
        """
        public static int Run(int x)
        {
            Span<float> s = stackalloc float[]
            {
                (float)x,
                (float)2,
                (float)3,
                (float)(x + 1)
            };
            Range r = 1..^1;
            s[r][0] = s[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { Create, FromStart, GetOffset } from "./bcl/IndexModule.js";
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { Create as Create$1, End, Start as Start$1 } from "./bcl/RangeModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value8 = LocAlloc(16);
            MemoryStore(value8, Math.fround(x), 4, "Float32");
            MemoryStore(value8 + 4, Math.fround(2), 4, "Float32");
            MemoryStore(value8 + 2 * 4, Math.fround(3), 4, "Float32");
            MemoryStore(value8 + 3 * 4, Math.fround(x + 1 | 0), 4, "Float32");
            let value = SpanFromPointer(value8, 4, 4, "Float32", Float32Array);
            const value2 = Create$1(FromStart(1), Create(1, 1));
            const reference2 = CreateReference(() => value, $v => {
              value = $v;
            });
            let value3 = value2;
            const value4 = GetSpanLength(reference2);
            let result = Start$1(value3);
            const value5 = GetOffset(result, value4);
            result = End(value3);
            const reference = GetSpanItemReference(SliceSpan(reference2, value5, GetOffset(result, value4) - value5 | 0), 0);
            const value7 = GetSpanItemReference(value, 0).get();
            reference.set(Math.fround(value7));
            let total = 0;
            let value6 = value;
            for (let i = 0; i < (GetSpanLength(value6) | 0); i++) {
              total = Math.imul(total, 31) + FloatToInt32(GetSpanItemReference(value6, i).get(), -2147483648, 2147483647) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatReadonly() => Check(
        """
        public static int Run(int x)
        {
            Span<float> s = stackalloc float[]
            {
                (float)x,
                (float)2,
                (float)3,
                (float)(x + 1)
            };
            ReadOnlySpan<float> view = s;
            s[0]++;
            return (int)view[0];
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value4 = LocAlloc(16);
            MemoryStore(value4, Math.fround(x), 4, "Float32");
            MemoryStore(value4 + 4, Math.fround(2), 4, "Float32");
            MemoryStore(value4 + 2 * 4, Math.fround(3), 4, "Float32");
            MemoryStore(value4 + 3 * 4, Math.fround(x + 1 | 0), 4, "Float32");
            const value = SpanFromPointer(value4, 4, 4, "Float32", Float32Array);
            const value2 = value;
            const reference = GetSpanItemReference(value, 0);
            const value3 = reference.get();
            reference.set(Math.fround(Math.fround(value3 + Math.fround(1))));
            return FloatToInt32(GetSpanItemReference(value2, 0).get(), -2147483648, 2147483647);
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatIndex() => Check(
        """
        public static int Run(int x)
        {
            Span<float> s = stackalloc float[]
            {
                (float)x,
                (float)2,
                (float)3,
                (float)(x + 1)
            };
            Index i = ^(1 + (x & 1));
            s[i] = s[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { Create, GetOffset } from "./bcl/IndexModule.js";
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let reference;
            const value5 = LocAlloc(16);
            MemoryStore(value5, Math.fround(x), 4, "Float32");
            MemoryStore(value5 + 4, Math.fround(2), 4, "Float32");
            MemoryStore(value5 + 2 * 4, Math.fround(3), 4, "Float32");
            MemoryStore(value5 + 3 * 4, Math.fround(x + 1 | 0), 4, "Float32");
            let value = SpanFromPointer(value5, 4, 4, "Float32", Float32Array);
            const value2 = Create(1 + (x & 1) | 0, 1);
            reference = CreateReference(() => value, $v => {
              value = $v;
            });
            const reference2 = GetSpanItemReference(reference, GetOffset(value2, GetSpanLength(reference)));
            const value4 = GetSpanItemReference(value, 0).get();
            reference2.set(Math.fround(value4));
            let total = 0;
            let value3 = value;
            for (let i = 0; i < (GetSpanLength(value3) | 0); i++) {
              total = Math.imul(total, 31) + FloatToInt32(GetSpanItemReference(value3, i).get(), -2147483648, 2147483647) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatSnapshot() => Check(
        """
        public static int Run(int x)
        {
            Span<float> s = stackalloc float[]
            {
                (float)x,
                (float)2,
                (float)3,
                (float)(x + 1)
            };
            var copy = s.ToArray();
            s[0]++;
            return (int)copy[0] * 10 + (int)s[0];
        }
        """,
        """
        import { CreateArray, GetArrayElement } from "./bcl/ArrayModule.js";
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { GetSpanItemReference, SpanToArray } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value4 = LocAlloc(16);
            MemoryStore(value4, Math.fround(x), 4, "Float32");
            MemoryStore(value4 + 4, Math.fround(2), 4, "Float32");
            MemoryStore(value4 + 2 * 4, Math.fround(3), 4, "Float32");
            MemoryStore(value4 + 3 * 4, Math.fround(x + 1 | 0), 4, "Float32");
            let value = SpanFromPointer(value4, 4, 4, "Float32", Float32Array);
            const value3 = SpanToArray(value, "System.Single[]", $array$float32);
            const reference = GetSpanItemReference(value, 0);
            const value2 = reference.get();
            reference.set(Math.fround(Math.fround(value2 + Math.fround(1))));
            return Math.imul(FloatToInt32(Math.fround(GetArrayElement(value3, 0, false)), -2147483648, 2147483647), 10) + FloatToInt32(GetSpanItemReference(value, 0).get(), -2147483648, 2147483647) | 0;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$float32($length) {
          return CreateArray(Float32Array, $length, "System.Single", null);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<float> s = stackalloc float[]
            {
                (float)x,
                (float)2,
                (float)3,
                (float)(x + 1)
            };
            ref float v = ref s[1];
            s[1] = s[0];
            v++;
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { GetSpanItemReference, GetSpanLength } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value5 = LocAlloc(16);
            MemoryStore(value5, Math.fround(x), 4, "Float32");
            MemoryStore(value5 + 4, Math.fround(2), 4, "Float32");
            MemoryStore(value5 + 2 * 4, Math.fround(3), 4, "Float32");
            MemoryStore(value5 + 3 * 4, Math.fround(x + 1 | 0), 4, "Float32");
            const value = SpanFromPointer(value5, 4, 4, "Float32", Float32Array);
            const reference2 = GetSpanItemReference(value, 1);
            const reference = GetSpanItemReference(value, 1);
            const value4 = GetSpanItemReference(value, 0).get();
            reference.set(Math.fround(value4));
            const value3 = reference2.get();
            reference2.set(Math.fround(Math.fround(value3 + Math.fround(1))));
            let total = 0;
            let value2 = value;
            for (let i = 0; i < (GetSpanLength(value2) | 0); i++) {
              total = Math.imul(total, 31) + FloatToInt32(GetSpanItemReference(value2, i).get(), -2147483648, 2147483647) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatReverseLoop() => Check(
        """
        public static int Run(int x)
        {
            Span<float> s = stackalloc float[]
            {
                (float)x,
                (float)2,
                (float)3,
                (float)(x + 1)
            };
            for (int i = s.Length - 1; i > 0; i--)
                s[i] = s[i - 1];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { GetSpanItemReference, GetSpanLength } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value4 = LocAlloc(16);
            MemoryStore(value4, Math.fround(x), 4, "Float32");
            MemoryStore(value4 + 4, Math.fround(2), 4, "Float32");
            MemoryStore(value4 + 2 * 4, Math.fround(3), 4, "Float32");
            MemoryStore(value4 + 3 * 4, Math.fround(x + 1 | 0), 4, "Float32");
            let value = SpanFromPointer(value4, 4, 4, "Float32", Float32Array);
            for (let i = GetSpanLength(value) - 1 | 0; i > 0; i--) {
              const reference = GetSpanItemReference(value, i);
              const value3 = GetSpanItemReference(value, i - 1 | 0).get();
              reference.set(Math.fround(value3));
            }
            let total = 0;
            let value2 = value;
            for (let j = 0; j < (GetSpanLength(value2) | 0); j++) {
              total = Math.imul(total, 31) + FloatToInt32(GetSpanItemReference(value2, j).get(), -2147483648, 2147483647) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatRebind() => Check(
        """
        public static int Run(int x)
        {
            Span<float> s = stackalloc float[]
            {
                (float)x,
                (float)2,
                (float)3,
                (float)(x + 1)
            };
            var old = s;
            s = s[1..];
            s[0] = old[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { GetSpanItemReference, GetSpanLength, SliceSpanFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value4 = LocAlloc(16);
            MemoryStore(value4, Math.fround(x), 4, "Float32");
            MemoryStore(value4 + 4, Math.fround(2), 4, "Float32");
            MemoryStore(value4 + 2 * 4, Math.fround(3), 4, "Float32");
            MemoryStore(value4 + 3 * 4, Math.fround(x + 1 | 0), 4, "Float32");
            let result = SpanFromPointer(value4, 4, 4, "Float32", Float32Array);
            const value = result;
            result = SliceSpanFrom(result, 1);
            const reference = GetSpanItemReference(result, 0);
            const value3 = GetSpanItemReference(value, 0).get();
            reference.set(Math.fround(value3));
            let total = 0;
            let value2 = result;
            for (let i = 0; i < (GetSpanLength(value2) | 0); i++) {
              total = Math.imul(total, 31) + FloatToInt32(GetSpanItemReference(value2, i).get(), -2147483648, 2147483647) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleOverlapRight() => Check(
        """
        public static int Run(int x)
        {
            Span<double> s = stackalloc double[]
            {
                (double)x,
                (double)2,
                (double)3,
                (double)(x + 1)
            };
            s[..3].CopyTo(s[1..]);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { CopySpanTo, GetSpanItemReference, GetSpanLength, SliceSpan, SliceSpanFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(32);
            MemoryStore(value3, x, 8, "Float64");
            MemoryStore(value3 + 8, 2, 8, "Float64");
            MemoryStore(value3 + 2 * 8, 3, 8, "Float64");
            MemoryStore(value3 + 3 * 8, x + 1 | 0, 8, "Float64");
            const value = SpanFromPointer(value3, 4, 8, "Float64", Float64Array);
            let result = SliceSpan(value, 0, 3);
            const value2 = SliceSpanFrom(value, 1);
            CopySpanTo(result, value2);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 31) + FloatToInt32(GetSpanItemReference(result, i).get(), -2147483648, 2147483647) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleOverlapLeft() => Check(
        """
        public static int Run(int x)
        {
            Span<double> s = stackalloc double[]
            {
                (double)x,
                (double)2,
                (double)3,
                (double)(x + 1)
            };
            s[1..].CopyTo(s);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { CopySpanTo, GetSpanItemReference, GetSpanLength, SliceSpanFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(32);
            MemoryStore(value2, x, 8, "Float64");
            MemoryStore(value2 + 8, 2, 8, "Float64");
            MemoryStore(value2 + 2 * 8, 3, 8, "Float64");
            MemoryStore(value2 + 3 * 8, x + 1 | 0, 8, "Float64");
            const value = SpanFromPointer(value2, 4, 8, "Float64", Float64Array);
            let result = SliceSpanFrom(value, 1);
            CopySpanTo(result, value);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 31) + FloatToInt32(GetSpanItemReference(result, i).get(), -2147483648, 2147483647) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleFill() => Check(
        """
        public static int Run(int x)
        {
            Span<double> s = stackalloc double[]
            {
                (double)x,
                (double)2,
                (double)3,
                (double)(x + 1)
            };
            s.Slice(1, 2).Fill((double)x);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { FillSpan, GetSpanItemReference, GetSpanLength, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(32);
            MemoryStore(value2, x, 8, "Float64");
            MemoryStore(value2 + 8, 2, 8, "Float64");
            MemoryStore(value2 + 2 * 8, 3, 8, "Float64");
            MemoryStore(value2 + 3 * 8, x + 1 | 0, 8, "Float64");
            const value = SpanFromPointer(value2, 4, 8, "Float64", Float64Array);
            let result = SliceSpan(value, 1, 2);
            FillSpan(result, x);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 31) + FloatToInt32(GetSpanItemReference(result, i).get(), -2147483648, 2147483647) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleByRef() => Check(
        """
        public static int Run(int x)
        {
            Span<double> s = stackalloc double[]
            {
                (double)x,
                (double)2,
                (double)3,
                (double)(x + 1)
            };
            foreach (ref var v in s)
                v++;
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { GetSpanItemReference, GetSpanLength } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value5 = LocAlloc(32);
            MemoryStore(value5, x, 8, "Float64");
            MemoryStore(value5 + 8, 2, 8, "Float64");
            MemoryStore(value5 + 2 * 8, 3, 8, "Float64");
            MemoryStore(value5 + 3 * 8, x + 1 | 0, 8, "Float64");
            const value = SpanFromPointer(value5, 4, 8, "Float64", Float64Array);
            let value2 = value;
            for (let i = 0; i < (GetSpanLength(value2) | 0); i++) {
              const reference = GetSpanItemReference(value2, i);
              const value4 = reference.get();
              reference.set(value4 + 1);
            }
            let total = 0;
            let value3 = value;
            for (let j = 0; j < (GetSpanLength(value3) | 0); j++) {
              total = Math.imul(total, 31) + FloatToInt32(GetSpanItemReference(value3, j).get(), -2147483648, 2147483647) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleRange() => Check(
        """
        public static int Run(int x)
        {
            Span<double> s = stackalloc double[]
            {
                (double)x,
                (double)2,
                (double)3,
                (double)(x + 1)
            };
            Range r = 1..^1;
            s[r][0] = s[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { Create, FromStart, GetOffset } from "./bcl/IndexModule.js";
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { Create as Create$1, End, Start as Start$1 } from "./bcl/RangeModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value8 = LocAlloc(32);
            MemoryStore(value8, x, 8, "Float64");
            MemoryStore(value8 + 8, 2, 8, "Float64");
            MemoryStore(value8 + 2 * 8, 3, 8, "Float64");
            MemoryStore(value8 + 3 * 8, x + 1 | 0, 8, "Float64");
            let value = SpanFromPointer(value8, 4, 8, "Float64", Float64Array);
            const value2 = Create$1(FromStart(1), Create(1, 1));
            const reference2 = CreateReference(() => value, $v => {
              value = $v;
            });
            let value3 = value2;
            const value4 = GetSpanLength(reference2);
            let result = Start$1(value3);
            const value5 = GetOffset(result, value4);
            result = End(value3);
            const reference = GetSpanItemReference(SliceSpan(reference2, value5, GetOffset(result, value4) - value5 | 0), 0);
            const value7 = GetSpanItemReference(value, 0).get();
            reference.set(value7);
            let total = 0;
            let value6 = value;
            for (let i = 0; i < (GetSpanLength(value6) | 0); i++) {
              total = Math.imul(total, 31) + FloatToInt32(GetSpanItemReference(value6, i).get(), -2147483648, 2147483647) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleReadonly() => Check(
        """
        public static int Run(int x)
        {
            Span<double> s = stackalloc double[]
            {
                (double)x,
                (double)2,
                (double)3,
                (double)(x + 1)
            };
            ReadOnlySpan<double> view = s;
            s[0]++;
            return (int)view[0];
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value4 = LocAlloc(32);
            MemoryStore(value4, x, 8, "Float64");
            MemoryStore(value4 + 8, 2, 8, "Float64");
            MemoryStore(value4 + 2 * 8, 3, 8, "Float64");
            MemoryStore(value4 + 3 * 8, x + 1 | 0, 8, "Float64");
            const value = SpanFromPointer(value4, 4, 8, "Float64", Float64Array);
            const value2 = value;
            const reference = GetSpanItemReference(value, 0);
            const value3 = reference.get();
            reference.set(value3 + 1);
            return FloatToInt32(GetSpanItemReference(value2, 0).get(), -2147483648, 2147483647);
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleIndex() => Check(
        """
        public static int Run(int x)
        {
            Span<double> s = stackalloc double[]
            {
                (double)x,
                (double)2,
                (double)3,
                (double)(x + 1)
            };
            Index i = ^(1 + (x & 1));
            s[i] = s[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { Create, GetOffset } from "./bcl/IndexModule.js";
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let reference;
            const value5 = LocAlloc(32);
            MemoryStore(value5, x, 8, "Float64");
            MemoryStore(value5 + 8, 2, 8, "Float64");
            MemoryStore(value5 + 2 * 8, 3, 8, "Float64");
            MemoryStore(value5 + 3 * 8, x + 1 | 0, 8, "Float64");
            let value = SpanFromPointer(value5, 4, 8, "Float64", Float64Array);
            const value2 = Create(1 + (x & 1) | 0, 1);
            reference = CreateReference(() => value, $v => {
              value = $v;
            });
            const reference2 = GetSpanItemReference(reference, GetOffset(value2, GetSpanLength(reference)));
            const value4 = GetSpanItemReference(value, 0).get();
            reference2.set(value4);
            let total = 0;
            let value3 = value;
            for (let i = 0; i < (GetSpanLength(value3) | 0); i++) {
              total = Math.imul(total, 31) + FloatToInt32(GetSpanItemReference(value3, i).get(), -2147483648, 2147483647) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleSnapshot() => Check(
        """
        public static int Run(int x)
        {
            Span<double> s = stackalloc double[]
            {
                (double)x,
                (double)2,
                (double)3,
                (double)(x + 1)
            };
            var copy = s.ToArray();
            s[0]++;
            return (int)copy[0] * 10 + (int)s[0];
        }
        """,
        """
        import { CreateArray, GetArrayElement } from "./bcl/ArrayModule.js";
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { GetSpanItemReference, SpanToArray } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value4 = LocAlloc(32);
            MemoryStore(value4, x, 8, "Float64");
            MemoryStore(value4 + 8, 2, 8, "Float64");
            MemoryStore(value4 + 2 * 8, 3, 8, "Float64");
            MemoryStore(value4 + 3 * 8, x + 1 | 0, 8, "Float64");
            let value = SpanFromPointer(value4, 4, 8, "Float64", Float64Array);
            const value3 = SpanToArray(value, "System.Double[]", $array$float64);
            const reference = GetSpanItemReference(value, 0);
            const value2 = reference.get();
            reference.set(value2 + 1);
            return Math.imul(FloatToInt32(GetArrayElement(value3, 0, false), -2147483648, 2147483647), 10) + FloatToInt32(GetSpanItemReference(value, 0).get(), -2147483648, 2147483647) | 0;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$float64($length) {
          return CreateArray(Float64Array, $length, "System.Double", null);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<double> s = stackalloc double[]
            {
                (double)x,
                (double)2,
                (double)3,
                (double)(x + 1)
            };
            ref double v = ref s[1];
            s[1] = s[0];
            v++;
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { GetSpanItemReference, GetSpanLength } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value5 = LocAlloc(32);
            MemoryStore(value5, x, 8, "Float64");
            MemoryStore(value5 + 8, 2, 8, "Float64");
            MemoryStore(value5 + 2 * 8, 3, 8, "Float64");
            MemoryStore(value5 + 3 * 8, x + 1 | 0, 8, "Float64");
            const value = SpanFromPointer(value5, 4, 8, "Float64", Float64Array);
            const reference2 = GetSpanItemReference(value, 1);
            const reference = GetSpanItemReference(value, 1);
            const value4 = GetSpanItemReference(value, 0).get();
            reference.set(value4);
            const value3 = reference2.get();
            reference2.set(value3 + 1);
            let total = 0;
            let value2 = value;
            for (let i = 0; i < (GetSpanLength(value2) | 0); i++) {
              total = Math.imul(total, 31) + FloatToInt32(GetSpanItemReference(value2, i).get(), -2147483648, 2147483647) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleReverseLoop() => Check(
        """
        public static int Run(int x)
        {
            Span<double> s = stackalloc double[]
            {
                (double)x,
                (double)2,
                (double)3,
                (double)(x + 1)
            };
            for (int i = s.Length - 1; i > 0; i--)
                s[i] = s[i - 1];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { GetSpanItemReference, GetSpanLength } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value4 = LocAlloc(32);
            MemoryStore(value4, x, 8, "Float64");
            MemoryStore(value4 + 8, 2, 8, "Float64");
            MemoryStore(value4 + 2 * 8, 3, 8, "Float64");
            MemoryStore(value4 + 3 * 8, x + 1 | 0, 8, "Float64");
            let value = SpanFromPointer(value4, 4, 8, "Float64", Float64Array);
            for (let i = GetSpanLength(value) - 1 | 0; i > 0; i--) {
              const reference = GetSpanItemReference(value, i);
              const value3 = GetSpanItemReference(value, i - 1 | 0).get();
              reference.set(value3);
            }
            let total = 0;
            let value2 = value;
            for (let j = 0; j < (GetSpanLength(value2) | 0); j++) {
              total = Math.imul(total, 31) + FloatToInt32(GetSpanItemReference(value2, j).get(), -2147483648, 2147483647) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleRebind() => Check(
        """
        public static int Run(int x)
        {
            Span<double> s = stackalloc double[]
            {
                (double)x,
                (double)2,
                (double)3,
                (double)(x + 1)
            };
            var old = s;
            s = s[1..];
            s[0] = old[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { GetSpanItemReference, GetSpanLength, SliceSpanFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value4 = LocAlloc(32);
            MemoryStore(value4, x, 8, "Float64");
            MemoryStore(value4 + 8, 2, 8, "Float64");
            MemoryStore(value4 + 2 * 8, 3, 8, "Float64");
            MemoryStore(value4 + 3 * 8, x + 1 | 0, 8, "Float64");
            let result = SpanFromPointer(value4, 4, 8, "Float64", Float64Array);
            const value = result;
            result = SliceSpanFrom(result, 1);
            const reference = GetSpanItemReference(result, 0);
            const value3 = GetSpanItemReference(value, 0).get();
            reference.set(value3);
            let total = 0;
            let value2 = result;
            for (let i = 0; i < (GetSpanLength(value2) | 0); i++) {
              total = Math.imul(total, 31) + FloatToInt32(GetSpanItemReference(value2, i).get(), -2147483648, 2147483647) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);
}
