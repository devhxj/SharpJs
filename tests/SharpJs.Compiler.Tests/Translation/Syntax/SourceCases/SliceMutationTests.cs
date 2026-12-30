using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax.SourceCases;

public sealed class SliceMutationTests : SyntaxTest
{
    [Fact]
    public Task ByteStackClear() => Check(
        """
        public static int Run(int x)
        {
            Span<byte> s = stackalloc byte[]
            {
                (byte)x,
                (byte)1,
                (byte)2,
                (byte)3
            };
            s.Slice(x & 1, 2).Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, MemoryStore, RvaPointer, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(4);
            BlockCopy(value2, RvaPointer("\u0000\u0001\u0002\u0003", 4), 4);
            MemoryStore(value2, x & 255, 1, "Int8");
            const value = SpanFromPointer(value2, 4, 1, "Uint8", Uint8Array);
            let result = SliceSpan(value, x & 1, 2);
            ClearSpan(result, 0);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ByteStackFill() => Check(
        """
        public static int Run(int x)
        {
            Span<byte> s = stackalloc byte[]
            {
                (byte)x,
                (byte)1,
                (byte)2,
                (byte)3
            };
            s[1..^1].Fill((byte)x);
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, MemoryStore, RvaPointer, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { FillSpan, GetSpanItemReference, GetSpanLength, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let reference;
            const value2 = LocAlloc(4);
            BlockCopy(value2, RvaPointer("\u0000\u0001\u0002\u0003", 4), 4);
            MemoryStore(value2, x & 255, 1, "Int8");
            let value = SpanFromPointer(value2, 4, 1, "Uint8", Uint8Array);
            reference = CreateReference(() => value, $v => {
              value = $v;
            });
            let result = SliceSpan(reference, 1, (GetSpanLength(reference) - 1 | 0) - 1 | 0);
            FillSpan(result, x & 255);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ByteStackEmpty() => Check(
        """
        public static int Run(int x)
        {
            Span<byte> s = stackalloc byte[]
            {
                (byte)x,
                (byte)1,
                (byte)2,
                (byte)3
            };
            s[(x & 3)..(x & 3)].Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, MemoryStore, RvaPointer, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(4);
            BlockCopy(value3, RvaPointer("\u0000\u0001\u0002\u0003", 4), 4);
            MemoryStore(value3, x & 255, 1, "Int8");
            let value = SpanFromPointer(value3, 4, 1, "Uint8", Uint8Array);
            const reference = CreateReference(() => value, $v => {
              value = $v;
            });
            const value2 = x & 3;
            let result = SliceSpan(reference, value2, (x & 3) - value2 | 0);
            ClearSpan(result, 0);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ByteStackAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<byte> s = stackalloc byte[]
            {
                (byte)x,
                (byte)1,
                (byte)2,
                (byte)3
            };
            ref byte v = ref s[1];
            s[..2].Clear();
            v++;
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, MemoryStore, RvaPointer, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(4);
            BlockCopy(value3, RvaPointer("\u0000\u0001\u0002\u0003", 4), 4);
            MemoryStore(value3, x & 255, 1, "Int8");
            const value = SpanFromPointer(value3, 4, 1, "Uint8", Uint8Array);
            const reference = GetSpanItemReference(value, 1);
            let result = SliceSpan(value, 0, 2);
            ClearSpan(result, 0);
            const value2 = reference.get();
            reference.set((value2 + 1 | 0) & 255);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ByteConstantClear() => Check(
        """
        public static int Run(int x)
        {
            Span<byte> s = stackalloc byte[]
            {
                (byte)1,
                (byte)2,
                (byte)3,
                (byte)4
            };
            s.Slice(x & 1, 2).Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, RvaPointer, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(4);
            BlockCopy(value2, RvaPointer("\u0001\u0002\u0003\u0004", 4), 4);
            const value = SpanFromPointer(value2, 4, 1, "Uint8", Uint8Array);
            let result = SliceSpan(value, x & 1, 2);
            ClearSpan(result, 0);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ByteConstantFill() => Check(
        """
        public static int Run(int x)
        {
            Span<byte> s = stackalloc byte[]
            {
                (byte)1,
                (byte)2,
                (byte)3,
                (byte)4
            };
            s[1..^1].Fill((byte)x);
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, RvaPointer, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { FillSpan, GetSpanItemReference, GetSpanLength, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let reference;
            const value2 = LocAlloc(4);
            BlockCopy(value2, RvaPointer("\u0001\u0002\u0003\u0004", 4), 4);
            let value = SpanFromPointer(value2, 4, 1, "Uint8", Uint8Array);
            reference = CreateReference(() => value, $v => {
              value = $v;
            });
            let result = SliceSpan(reference, 1, (GetSpanLength(reference) - 1 | 0) - 1 | 0);
            FillSpan(result, x & 255);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ByteConstantEmpty() => Check(
        """
        public static int Run(int x)
        {
            Span<byte> s = stackalloc byte[]
            {
                (byte)1,
                (byte)2,
                (byte)3,
                (byte)4
            };
            s[(x & 3)..(x & 3)].Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, RvaPointer, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(4);
            BlockCopy(value3, RvaPointer("\u0001\u0002\u0003\u0004", 4), 4);
            let value = SpanFromPointer(value3, 4, 1, "Uint8", Uint8Array);
            const reference = CreateReference(() => value, $v => {
              value = $v;
            });
            const value2 = x & 3;
            let result = SliceSpan(reference, value2, (x & 3) - value2 | 0);
            ClearSpan(result, 0);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ByteConstantAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<byte> s = stackalloc byte[]
            {
                (byte)1,
                (byte)2,
                (byte)3,
                (byte)4
            };
            ref byte v = ref s[1];
            s[..2].Clear();
            v++;
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, RvaPointer, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(4);
            BlockCopy(value3, RvaPointer("\u0001\u0002\u0003\u0004", 4), 4);
            const value = SpanFromPointer(value3, 4, 1, "Uint8", Uint8Array);
            const reference = GetSpanItemReference(value, 1);
            let result = SliceSpan(value, 0, 2);
            ClearSpan(result, 0);
            const value2 = reference.get();
            reference.set((value2 + 1 | 0) & 255);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ByteArrayClear() => Check(
        """
        public static int Run(int x)
        {
            byte[] a = [(byte)x, (byte)1, (byte)2, (byte)3];
            Span<byte> s = a;
            s.Slice(x & 1, 2).Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray, InitializeArray } from "./bcl/ArrayModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, SliceSpan, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Uint8Array, 4, "System.Byte", null);
          InitializeArray(array, "\u0000\u0000\u0001\u0002\u0003");
          array[0] = x & 255;
          const value = WritableSpan(array, null);
          let result = SliceSpan(value, x & 1, 2);
          ClearSpan(result, 0);
          let total = 0;
          result = value;
          for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
            total = Math.imul(total, 17) + GetSpanItemReference(result, i).get() | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ByteArrayFill() => Check(
        """
        public static int Run(int x)
        {
            byte[] a = [(byte)x, (byte)1, (byte)2, (byte)3];
            Span<byte> s = a;
            s[1..^1].Fill((byte)x);
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray, InitializeArray } from "./bcl/ArrayModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { FillSpan, GetSpanItemReference, GetSpanLength, SliceSpan, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let reference;
          const array = CreateArray(Uint8Array, 4, "System.Byte", null);
          InitializeArray(array, "\u0000\u0000\u0001\u0002\u0003");
          array[0] = x & 255;
          let value = WritableSpan(array, null);
          reference = CreateReference(() => value, $v => {
            value = $v;
          });
          let result = SliceSpan(reference, 1, (GetSpanLength(reference) - 1 | 0) - 1 | 0);
          FillSpan(result, x & 255);
          let total = 0;
          result = value;
          for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
            total = Math.imul(total, 17) + GetSpanItemReference(result, i).get() | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ByteArrayEmpty() => Check(
        """
        public static int Run(int x)
        {
            byte[] a = [(byte)x, (byte)1, (byte)2, (byte)3];
            Span<byte> s = a;
            s[(x & 3)..(x & 3)].Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray, InitializeArray } from "./bcl/ArrayModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, SliceSpan, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Uint8Array, 4, "System.Byte", null);
          InitializeArray(array, "\u0000\u0000\u0001\u0002\u0003");
          array[0] = x & 255;
          let value = WritableSpan(array, null);
          const reference = CreateReference(() => value, $v => {
            value = $v;
          });
          const value2 = x & 3;
          let result = SliceSpan(reference, value2, (x & 3) - value2 | 0);
          ClearSpan(result, 0);
          let total = 0;
          result = value;
          for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
            total = Math.imul(total, 17) + GetSpanItemReference(result, i).get() | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ByteArrayAlias() => Check(
        """
        public static int Run(int x)
        {
            byte[] a = [(byte)x, (byte)1, (byte)2, (byte)3];
            Span<byte> s = a;
            ref byte v = ref s[1];
            s[..2].Clear();
            v++;
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray, InitializeArray } from "./bcl/ArrayModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, SliceSpan, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Uint8Array, 4, "System.Byte", null);
          InitializeArray(array, "\u0000\u0000\u0001\u0002\u0003");
          array[0] = x & 255;
          const value = WritableSpan(array, null);
          const reference = GetSpanItemReference(value, 1);
          let result = SliceSpan(value, 0, 2);
          ClearSpan(result, 0);
          const value2 = reference.get();
          reference.set((value2 + 1 | 0) & 255);
          let total = 0;
          result = value;
          for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
            total = Math.imul(total, 17) + GetSpanItemReference(result, i).get() | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ShortStackClear() => Check(
        """
        public static int Run(int x)
        {
            Span<short> s = stackalloc short[]
            {
                (short)x,
                (short)1,
                (short)2,
                (short)3
            };
            s.Slice(x & 1, 2).Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, InitializeSpan, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(8);
            BlockCopy(value2, GetSpanItemReference(InitializeSpan("\u0000\u0000\u0000\u0001\u0000\u0002\u0000\u0003\u0000", "System.Int16[]", $array$int16), 0), 8);
            MemoryStore(value2, x << 16 >> 16, 2, "Int16");
            const value = SpanFromPointer(value2, 4, 2, "Int16", Int16Array);
            let result = SliceSpan(value, x & 1, 2);
            ClearSpan(result, 0);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$int16($length) {
          return CreateArray(Int16Array, $length, "System.Int16", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ShortStackFill() => Check(
        """
        public static int Run(int x)
        {
            Span<short> s = stackalloc short[]
            {
                (short)x,
                (short)1,
                (short)2,
                (short)3
            };
            s[1..^1].Fill((short)x);
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { FillSpan, GetSpanItemReference, GetSpanLength, InitializeSpan, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let reference;
            const value2 = LocAlloc(8);
            BlockCopy(value2, GetSpanItemReference(InitializeSpan("\u0000\u0000\u0000\u0001\u0000\u0002\u0000\u0003\u0000", "System.Int16[]", $array$int16), 0), 8);
            MemoryStore(value2, x << 16 >> 16, 2, "Int16");
            let value = SpanFromPointer(value2, 4, 2, "Int16", Int16Array);
            reference = CreateReference(() => value, $v => {
              value = $v;
            });
            let result = SliceSpan(reference, 1, (GetSpanLength(reference) - 1 | 0) - 1 | 0);
            FillSpan(result, x << 16 >> 16);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$int16($length) {
          return CreateArray(Int16Array, $length, "System.Int16", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ShortStackEmpty() => Check(
        """
        public static int Run(int x)
        {
            Span<short> s = stackalloc short[]
            {
                (short)x,
                (short)1,
                (short)2,
                (short)3
            };
            s[(x & 3)..(x & 3)].Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, InitializeSpan, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(8);
            BlockCopy(value3, GetSpanItemReference(InitializeSpan("\u0000\u0000\u0000\u0001\u0000\u0002\u0000\u0003\u0000", "System.Int16[]", $array$int16), 0), 8);
            MemoryStore(value3, x << 16 >> 16, 2, "Int16");
            let value = SpanFromPointer(value3, 4, 2, "Int16", Int16Array);
            const reference = CreateReference(() => value, $v => {
              value = $v;
            });
            const value2 = x & 3;
            let result = SliceSpan(reference, value2, (x & 3) - value2 | 0);
            ClearSpan(result, 0);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$int16($length) {
          return CreateArray(Int16Array, $length, "System.Int16", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ShortStackAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<short> s = stackalloc short[]
            {
                (short)x,
                (short)1,
                (short)2,
                (short)3
            };
            ref short v = ref s[1];
            s[..2].Clear();
            v++;
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, InitializeSpan, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(8);
            BlockCopy(value3, GetSpanItemReference(InitializeSpan("\u0000\u0000\u0000\u0001\u0000\u0002\u0000\u0003\u0000", "System.Int16[]", $array$int16), 0), 8);
            MemoryStore(value3, x << 16 >> 16, 2, "Int16");
            const value = SpanFromPointer(value3, 4, 2, "Int16", Int16Array);
            const reference = GetSpanItemReference(value, 1);
            let result = SliceSpan(value, 0, 2);
            ClearSpan(result, 0);
            const value2 = reference.get();
            reference.set((value2 + 1 | 0) << 16 >> 16);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$int16($length) {
          return CreateArray(Int16Array, $length, "System.Int16", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ShortConstantClear() => Check(
        """
        public static int Run(int x)
        {
            Span<short> s = stackalloc short[]
            {
                (short)1,
                (short)2,
                (short)3,
                (short)4
            };
            s.Slice(x & 1, 2).Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, InitializeSpan, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(8);
            BlockCopy(value2, GetSpanItemReference(InitializeSpan("\u0000\u0001\u0000\u0002\u0000\u0003\u0000\u0004\u0000", "System.Int16[]", $array$int16), 0), 8);
            const value = SpanFromPointer(value2, 4, 2, "Int16", Int16Array);
            let result = SliceSpan(value, x & 1, 2);
            ClearSpan(result, 0);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$int16($length) {
          return CreateArray(Int16Array, $length, "System.Int16", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ShortConstantFill() => Check(
        """
        public static int Run(int x)
        {
            Span<short> s = stackalloc short[]
            {
                (short)1,
                (short)2,
                (short)3,
                (short)4
            };
            s[1..^1].Fill((short)x);
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { FillSpan, GetSpanItemReference, GetSpanLength, InitializeSpan, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let reference;
            const value2 = LocAlloc(8);
            BlockCopy(value2, GetSpanItemReference(InitializeSpan("\u0000\u0001\u0000\u0002\u0000\u0003\u0000\u0004\u0000", "System.Int16[]", $array$int16), 0), 8);
            let value = SpanFromPointer(value2, 4, 2, "Int16", Int16Array);
            reference = CreateReference(() => value, $v => {
              value = $v;
            });
            let result = SliceSpan(reference, 1, (GetSpanLength(reference) - 1 | 0) - 1 | 0);
            FillSpan(result, x << 16 >> 16);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$int16($length) {
          return CreateArray(Int16Array, $length, "System.Int16", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ShortConstantEmpty() => Check(
        """
        public static int Run(int x)
        {
            Span<short> s = stackalloc short[]
            {
                (short)1,
                (short)2,
                (short)3,
                (short)4
            };
            s[(x & 3)..(x & 3)].Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, InitializeSpan, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(8);
            BlockCopy(value3, GetSpanItemReference(InitializeSpan("\u0000\u0001\u0000\u0002\u0000\u0003\u0000\u0004\u0000", "System.Int16[]", $array$int16), 0), 8);
            let value = SpanFromPointer(value3, 4, 2, "Int16", Int16Array);
            const reference = CreateReference(() => value, $v => {
              value = $v;
            });
            const value2 = x & 3;
            let result = SliceSpan(reference, value2, (x & 3) - value2 | 0);
            ClearSpan(result, 0);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$int16($length) {
          return CreateArray(Int16Array, $length, "System.Int16", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ShortConstantAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<short> s = stackalloc short[]
            {
                (short)1,
                (short)2,
                (short)3,
                (short)4
            };
            ref short v = ref s[1];
            s[..2].Clear();
            v++;
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, InitializeSpan, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(8);
            BlockCopy(value3, GetSpanItemReference(InitializeSpan("\u0000\u0001\u0000\u0002\u0000\u0003\u0000\u0004\u0000", "System.Int16[]", $array$int16), 0), 8);
            const value = SpanFromPointer(value3, 4, 2, "Int16", Int16Array);
            const reference = GetSpanItemReference(value, 1);
            let result = SliceSpan(value, 0, 2);
            ClearSpan(result, 0);
            const value2 = reference.get();
            reference.set((value2 + 1 | 0) << 16 >> 16);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$int16($length) {
          return CreateArray(Int16Array, $length, "System.Int16", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ShortArrayClear() => Check(
        """
        public static int Run(int x)
        {
            short[] a = [(short)x, (short)1, (short)2, (short)3];
            Span<short> s = a;
            s.Slice(x & 1, 2).Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray, InitializeArray } from "./bcl/ArrayModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, SliceSpan, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int16Array, 4, "System.Int16", null);
          InitializeArray(array, "\u0000\u0000\u0000\u0001\u0000\u0002\u0000\u0003\u0000");
          array[0] = x << 16 >> 16;
          const value = WritableSpan(array, null);
          let result = SliceSpan(value, x & 1, 2);
          ClearSpan(result, 0);
          let total = 0;
          result = value;
          for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
            total = Math.imul(total, 17) + GetSpanItemReference(result, i).get() | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ShortArrayFill() => Check(
        """
        public static int Run(int x)
        {
            short[] a = [(short)x, (short)1, (short)2, (short)3];
            Span<short> s = a;
            s[1..^1].Fill((short)x);
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray, InitializeArray } from "./bcl/ArrayModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { FillSpan, GetSpanItemReference, GetSpanLength, SliceSpan, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let reference;
          const array = CreateArray(Int16Array, 4, "System.Int16", null);
          InitializeArray(array, "\u0000\u0000\u0000\u0001\u0000\u0002\u0000\u0003\u0000");
          array[0] = x << 16 >> 16;
          let value = WritableSpan(array, null);
          reference = CreateReference(() => value, $v => {
            value = $v;
          });
          let result = SliceSpan(reference, 1, (GetSpanLength(reference) - 1 | 0) - 1 | 0);
          FillSpan(result, x << 16 >> 16);
          let total = 0;
          result = value;
          for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
            total = Math.imul(total, 17) + GetSpanItemReference(result, i).get() | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ShortArrayEmpty() => Check(
        """
        public static int Run(int x)
        {
            short[] a = [(short)x, (short)1, (short)2, (short)3];
            Span<short> s = a;
            s[(x & 3)..(x & 3)].Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray, InitializeArray } from "./bcl/ArrayModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, SliceSpan, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int16Array, 4, "System.Int16", null);
          InitializeArray(array, "\u0000\u0000\u0000\u0001\u0000\u0002\u0000\u0003\u0000");
          array[0] = x << 16 >> 16;
          let value = WritableSpan(array, null);
          const reference = CreateReference(() => value, $v => {
            value = $v;
          });
          const value2 = x & 3;
          let result = SliceSpan(reference, value2, (x & 3) - value2 | 0);
          ClearSpan(result, 0);
          let total = 0;
          result = value;
          for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
            total = Math.imul(total, 17) + GetSpanItemReference(result, i).get() | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ShortArrayAlias() => Check(
        """
        public static int Run(int x)
        {
            short[] a = [(short)x, (short)1, (short)2, (short)3];
            Span<short> s = a;
            ref short v = ref s[1];
            s[..2].Clear();
            v++;
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray, InitializeArray } from "./bcl/ArrayModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, SliceSpan, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int16Array, 4, "System.Int16", null);
          InitializeArray(array, "\u0000\u0000\u0000\u0001\u0000\u0002\u0000\u0003\u0000");
          array[0] = x << 16 >> 16;
          const value = WritableSpan(array, null);
          const reference = GetSpanItemReference(value, 1);
          let result = SliceSpan(value, 0, 2);
          ClearSpan(result, 0);
          const value2 = reference.get();
          reference.set((value2 + 1 | 0) << 16 >> 16);
          let total = 0;
          result = value;
          for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
            total = Math.imul(total, 17) + GetSpanItemReference(result, i).get() | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CharStackClear() => Check(
        """
        public static int Run(int x)
        {
            Span<char> s = stackalloc char[]
            {
                (char)x,
                (char)1,
                (char)2,
                (char)3
            };
            s.Slice(x & 1, 2).Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, InitializeSpan, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(8);
            BlockCopy(value2, GetSpanItemReference(InitializeSpan("\u0000\u0000\u0000\u0001\u0000\u0002\u0000\u0003\u0000", "System.Char[]", $array$char), 0), 8);
            MemoryStore(value2, x & 65535, 2, "Int16");
            const value = SpanFromPointer(value2, 4, 2, "Uint16", Uint16Array);
            let result = SliceSpan(value, x & 1, 2);
            ClearSpan(result, 0);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$char($length) {
          return CreateArray(Uint16Array, $length, "System.Char", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CharStackFill() => Check(
        """
        public static int Run(int x)
        {
            Span<char> s = stackalloc char[]
            {
                (char)x,
                (char)1,
                (char)2,
                (char)3
            };
            s[1..^1].Fill((char)x);
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { FillSpan, GetSpanItemReference, GetSpanLength, InitializeSpan, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let reference;
            const value2 = LocAlloc(8);
            BlockCopy(value2, GetSpanItemReference(InitializeSpan("\u0000\u0000\u0000\u0001\u0000\u0002\u0000\u0003\u0000", "System.Char[]", $array$char), 0), 8);
            MemoryStore(value2, x & 65535, 2, "Int16");
            let value = SpanFromPointer(value2, 4, 2, "Uint16", Uint16Array);
            reference = CreateReference(() => value, $v => {
              value = $v;
            });
            let result = SliceSpan(reference, 1, (GetSpanLength(reference) - 1 | 0) - 1 | 0);
            FillSpan(result, x & 65535);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$char($length) {
          return CreateArray(Uint16Array, $length, "System.Char", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CharStackEmpty() => Check(
        """
        public static int Run(int x)
        {
            Span<char> s = stackalloc char[]
            {
                (char)x,
                (char)1,
                (char)2,
                (char)3
            };
            s[(x & 3)..(x & 3)].Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, InitializeSpan, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(8);
            BlockCopy(value3, GetSpanItemReference(InitializeSpan("\u0000\u0000\u0000\u0001\u0000\u0002\u0000\u0003\u0000", "System.Char[]", $array$char), 0), 8);
            MemoryStore(value3, x & 65535, 2, "Int16");
            let value = SpanFromPointer(value3, 4, 2, "Uint16", Uint16Array);
            const reference = CreateReference(() => value, $v => {
              value = $v;
            });
            const value2 = x & 3;
            let result = SliceSpan(reference, value2, (x & 3) - value2 | 0);
            ClearSpan(result, 0);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$char($length) {
          return CreateArray(Uint16Array, $length, "System.Char", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CharStackAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<char> s = stackalloc char[]
            {
                (char)x,
                (char)1,
                (char)2,
                (char)3
            };
            ref char v = ref s[1];
            s[..2].Clear();
            v++;
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, InitializeSpan, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(8);
            BlockCopy(value3, GetSpanItemReference(InitializeSpan("\u0000\u0000\u0000\u0001\u0000\u0002\u0000\u0003\u0000", "System.Char[]", $array$char), 0), 8);
            MemoryStore(value3, x & 65535, 2, "Int16");
            const value = SpanFromPointer(value3, 4, 2, "Uint16", Uint16Array);
            const reference = GetSpanItemReference(value, 1);
            let result = SliceSpan(value, 0, 2);
            ClearSpan(result, 0);
            const value2 = reference.get();
            reference.set((value2 + 1 | 0) & 65535);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$char($length) {
          return CreateArray(Uint16Array, $length, "System.Char", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CharConstantClear() => Check(
        """
        public static int Run(int x)
        {
            Span<char> s = stackalloc char[]
            {
                (char)1,
                (char)2,
                (char)3,
                (char)4
            };
            s.Slice(x & 1, 2).Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, InitializeSpan, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(8);
            BlockCopy(value2, GetSpanItemReference(InitializeSpan("\u0000\u0001\u0000\u0002\u0000\u0003\u0000\u0004\u0000", "System.Char[]", $array$char), 0), 8);
            const value = SpanFromPointer(value2, 4, 2, "Uint16", Uint16Array);
            let result = SliceSpan(value, x & 1, 2);
            ClearSpan(result, 0);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$char($length) {
          return CreateArray(Uint16Array, $length, "System.Char", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CharConstantFill() => Check(
        """
        public static int Run(int x)
        {
            Span<char> s = stackalloc char[]
            {
                (char)1,
                (char)2,
                (char)3,
                (char)4
            };
            s[1..^1].Fill((char)x);
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { FillSpan, GetSpanItemReference, GetSpanLength, InitializeSpan, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let reference;
            const value2 = LocAlloc(8);
            BlockCopy(value2, GetSpanItemReference(InitializeSpan("\u0000\u0001\u0000\u0002\u0000\u0003\u0000\u0004\u0000", "System.Char[]", $array$char), 0), 8);
            let value = SpanFromPointer(value2, 4, 2, "Uint16", Uint16Array);
            reference = CreateReference(() => value, $v => {
              value = $v;
            });
            let result = SliceSpan(reference, 1, (GetSpanLength(reference) - 1 | 0) - 1 | 0);
            FillSpan(result, x & 65535);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$char($length) {
          return CreateArray(Uint16Array, $length, "System.Char", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CharConstantEmpty() => Check(
        """
        public static int Run(int x)
        {
            Span<char> s = stackalloc char[]
            {
                (char)1,
                (char)2,
                (char)3,
                (char)4
            };
            s[(x & 3)..(x & 3)].Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, InitializeSpan, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(8);
            BlockCopy(value3, GetSpanItemReference(InitializeSpan("\u0000\u0001\u0000\u0002\u0000\u0003\u0000\u0004\u0000", "System.Char[]", $array$char), 0), 8);
            let value = SpanFromPointer(value3, 4, 2, "Uint16", Uint16Array);
            const reference = CreateReference(() => value, $v => {
              value = $v;
            });
            const value2 = x & 3;
            let result = SliceSpan(reference, value2, (x & 3) - value2 | 0);
            ClearSpan(result, 0);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$char($length) {
          return CreateArray(Uint16Array, $length, "System.Char", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CharConstantAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<char> s = stackalloc char[]
            {
                (char)1,
                (char)2,
                (char)3,
                (char)4
            };
            ref char v = ref s[1];
            s[..2].Clear();
            v++;
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, InitializeSpan, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(8);
            BlockCopy(value3, GetSpanItemReference(InitializeSpan("\u0000\u0001\u0000\u0002\u0000\u0003\u0000\u0004\u0000", "System.Char[]", $array$char), 0), 8);
            const value = SpanFromPointer(value3, 4, 2, "Uint16", Uint16Array);
            const reference = GetSpanItemReference(value, 1);
            let result = SliceSpan(value, 0, 2);
            ClearSpan(result, 0);
            const value2 = reference.get();
            reference.set((value2 + 1 | 0) & 65535);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$char($length) {
          return CreateArray(Uint16Array, $length, "System.Char", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CharArrayClear() => Check(
        """
        public static int Run(int x)
        {
            char[] a = [(char)x, (char)1, (char)2, (char)3];
            Span<char> s = a;
            s.Slice(x & 1, 2).Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray, InitializeArray } from "./bcl/ArrayModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, SliceSpan, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Uint16Array, 4, "System.Char", null);
          InitializeArray(array, "\u0000\u0000\u0000\u0001\u0000\u0002\u0000\u0003\u0000");
          array[0] = x & 65535;
          const value = WritableSpan(array, null);
          let result = SliceSpan(value, x & 1, 2);
          ClearSpan(result, 0);
          let total = 0;
          result = value;
          for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
            total = Math.imul(total, 17) + GetSpanItemReference(result, i).get() | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CharArrayFill() => Check(
        """
        public static int Run(int x)
        {
            char[] a = [(char)x, (char)1, (char)2, (char)3];
            Span<char> s = a;
            s[1..^1].Fill((char)x);
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray, InitializeArray } from "./bcl/ArrayModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { FillSpan, GetSpanItemReference, GetSpanLength, SliceSpan, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let reference;
          const array = CreateArray(Uint16Array, 4, "System.Char", null);
          InitializeArray(array, "\u0000\u0000\u0000\u0001\u0000\u0002\u0000\u0003\u0000");
          array[0] = x & 65535;
          let value = WritableSpan(array, null);
          reference = CreateReference(() => value, $v => {
            value = $v;
          });
          let result = SliceSpan(reference, 1, (GetSpanLength(reference) - 1 | 0) - 1 | 0);
          FillSpan(result, x & 65535);
          let total = 0;
          result = value;
          for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
            total = Math.imul(total, 17) + GetSpanItemReference(result, i).get() | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CharArrayEmpty() => Check(
        """
        public static int Run(int x)
        {
            char[] a = [(char)x, (char)1, (char)2, (char)3];
            Span<char> s = a;
            s[(x & 3)..(x & 3)].Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray, InitializeArray } from "./bcl/ArrayModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, SliceSpan, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Uint16Array, 4, "System.Char", null);
          InitializeArray(array, "\u0000\u0000\u0000\u0001\u0000\u0002\u0000\u0003\u0000");
          array[0] = x & 65535;
          let value = WritableSpan(array, null);
          const reference = CreateReference(() => value, $v => {
            value = $v;
          });
          const value2 = x & 3;
          let result = SliceSpan(reference, value2, (x & 3) - value2 | 0);
          ClearSpan(result, 0);
          let total = 0;
          result = value;
          for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
            total = Math.imul(total, 17) + GetSpanItemReference(result, i).get() | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CharArrayAlias() => Check(
        """
        public static int Run(int x)
        {
            char[] a = [(char)x, (char)1, (char)2, (char)3];
            Span<char> s = a;
            ref char v = ref s[1];
            s[..2].Clear();
            v++;
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray, InitializeArray } from "./bcl/ArrayModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, SliceSpan, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Uint16Array, 4, "System.Char", null);
          InitializeArray(array, "\u0000\u0000\u0000\u0001\u0000\u0002\u0000\u0003\u0000");
          array[0] = x & 65535;
          const value = WritableSpan(array, null);
          const reference = GetSpanItemReference(value, 1);
          let result = SliceSpan(value, 0, 2);
          ClearSpan(result, 0);
          const value2 = reference.get();
          reference.set((value2 + 1 | 0) & 65535);
          let total = 0;
          result = value;
          for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
            total = Math.imul(total, 17) + GetSpanItemReference(result, i).get() | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task IntStackClear() => Check(
        """
        public static int Run(int x)
        {
            Span<int> s = stackalloc int[]
            {
                (int)x,
                (int)1,
                (int)2,
                (int)3
            };
            s.Slice(x & 1, 2).Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, InitializeSpan, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(16);
            BlockCopy(value2, GetSpanItemReference(InitializeSpan("\u0000\u0000\u0000\u0000\u0000\u0001\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0003\u0000\u0000\u0000", "System.Int32[]", $array$int32), 0), 16);
            MemoryStore(value2, x, 4, "Int32");
            const value = SpanFromPointer(value2, 4, 4, "Int32", Int32Array);
            let result = SliceSpan(value, x & 1, 2);
            ClearSpan(result, 0);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task IntStackFill() => Check(
        """
        public static int Run(int x)
        {
            Span<int> s = stackalloc int[]
            {
                (int)x,
                (int)1,
                (int)2,
                (int)3
            };
            s[1..^1].Fill((int)x);
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { FillSpan, GetSpanItemReference, GetSpanLength, InitializeSpan, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let reference;
            const value2 = LocAlloc(16);
            BlockCopy(value2, GetSpanItemReference(InitializeSpan("\u0000\u0000\u0000\u0000\u0000\u0001\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0003\u0000\u0000\u0000", "System.Int32[]", $array$int32), 0), 16);
            MemoryStore(value2, x, 4, "Int32");
            let value = SpanFromPointer(value2, 4, 4, "Int32", Int32Array);
            reference = CreateReference(() => value, $v => {
              value = $v;
            });
            let result = SliceSpan(reference, 1, (GetSpanLength(reference) - 1 | 0) - 1 | 0);
            FillSpan(result, x);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task IntStackEmpty() => Check(
        """
        public static int Run(int x)
        {
            Span<int> s = stackalloc int[]
            {
                (int)x,
                (int)1,
                (int)2,
                (int)3
            };
            s[(x & 3)..(x & 3)].Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, InitializeSpan, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(16);
            BlockCopy(value3, GetSpanItemReference(InitializeSpan("\u0000\u0000\u0000\u0000\u0000\u0001\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0003\u0000\u0000\u0000", "System.Int32[]", $array$int32), 0), 16);
            MemoryStore(value3, x, 4, "Int32");
            let value = SpanFromPointer(value3, 4, 4, "Int32", Int32Array);
            const reference = CreateReference(() => value, $v => {
              value = $v;
            });
            const value2 = x & 3;
            let result = SliceSpan(reference, value2, (x & 3) - value2 | 0);
            ClearSpan(result, 0);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task IntStackAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<int> s = stackalloc int[]
            {
                (int)x,
                (int)1,
                (int)2,
                (int)3
            };
            ref int v = ref s[1];
            s[..2].Clear();
            v++;
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, InitializeSpan, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(16);
            BlockCopy(value3, GetSpanItemReference(InitializeSpan("\u0000\u0000\u0000\u0000\u0000\u0001\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0003\u0000\u0000\u0000", "System.Int32[]", $array$int32), 0), 16);
            MemoryStore(value3, x, 4, "Int32");
            const value = SpanFromPointer(value3, 4, 4, "Int32", Int32Array);
            const reference = GetSpanItemReference(value, 1);
            let result = SliceSpan(value, 0, 2);
            ClearSpan(result, 0);
            const value2 = reference.get();
            reference.set(value2 + 1 | 0);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task IntConstantClear() => Check(
        """
        public static int Run(int x)
        {
            Span<int> s = stackalloc int[]
            {
                (int)1,
                (int)2,
                (int)3,
                (int)4
            };
            s.Slice(x & 1, 2).Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, InitializeSpan, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(16);
            BlockCopy(value2, GetSpanItemReference(InitializeSpan("\u0000\u0001\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0003\u0000\u0000\u0000\u0004\u0000\u0000\u0000", "System.Int32[]", $array$int32), 0), 16);
            const value = SpanFromPointer(value2, 4, 4, "Int32", Int32Array);
            let result = SliceSpan(value, x & 1, 2);
            ClearSpan(result, 0);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task IntConstantFill() => Check(
        """
        public static int Run(int x)
        {
            Span<int> s = stackalloc int[]
            {
                (int)1,
                (int)2,
                (int)3,
                (int)4
            };
            s[1..^1].Fill((int)x);
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { FillSpan, GetSpanItemReference, GetSpanLength, InitializeSpan, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let reference;
            const value2 = LocAlloc(16);
            BlockCopy(value2, GetSpanItemReference(InitializeSpan("\u0000\u0001\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0003\u0000\u0000\u0000\u0004\u0000\u0000\u0000", "System.Int32[]", $array$int32), 0), 16);
            let value = SpanFromPointer(value2, 4, 4, "Int32", Int32Array);
            reference = CreateReference(() => value, $v => {
              value = $v;
            });
            let result = SliceSpan(reference, 1, (GetSpanLength(reference) - 1 | 0) - 1 | 0);
            FillSpan(result, x);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task IntConstantEmpty() => Check(
        """
        public static int Run(int x)
        {
            Span<int> s = stackalloc int[]
            {
                (int)1,
                (int)2,
                (int)3,
                (int)4
            };
            s[(x & 3)..(x & 3)].Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, InitializeSpan, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(16);
            BlockCopy(value3, GetSpanItemReference(InitializeSpan("\u0000\u0001\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0003\u0000\u0000\u0000\u0004\u0000\u0000\u0000", "System.Int32[]", $array$int32), 0), 16);
            let value = SpanFromPointer(value3, 4, 4, "Int32", Int32Array);
            const reference = CreateReference(() => value, $v => {
              value = $v;
            });
            const value2 = x & 3;
            let result = SliceSpan(reference, value2, (x & 3) - value2 | 0);
            ClearSpan(result, 0);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task IntConstantAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<int> s = stackalloc int[]
            {
                (int)1,
                (int)2,
                (int)3,
                (int)4
            };
            ref int v = ref s[1];
            s[..2].Clear();
            v++;
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, InitializeSpan, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(16);
            BlockCopy(value3, GetSpanItemReference(InitializeSpan("\u0000\u0001\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0003\u0000\u0000\u0000\u0004\u0000\u0000\u0000", "System.Int32[]", $array$int32), 0), 16);
            const value = SpanFromPointer(value3, 4, 4, "Int32", Int32Array);
            const reference = GetSpanItemReference(value, 1);
            let result = SliceSpan(value, 0, 2);
            ClearSpan(result, 0);
            const value2 = reference.get();
            reference.set(value2 + 1 | 0);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + GetSpanItemReference(result, i).get() | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task IntArrayClear() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [(int)x, (int)1, (int)2, (int)3];
            Span<int> s = a;
            s.Slice(x & 1, 2).Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray, InitializeArray } from "./bcl/ArrayModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, SliceSpan, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 4, "System.Int32", null);
          InitializeArray(array, "\u0000\u0000\u0000\u0000\u0000\u0001\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0003\u0000\u0000\u0000");
          array[0] = x;
          const value = WritableSpan(array, null);
          let result = SliceSpan(value, x & 1, 2);
          ClearSpan(result, 0);
          let total = 0;
          result = value;
          for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
            total = Math.imul(total, 17) + GetSpanItemReference(result, i).get() | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task IntArrayFill() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [(int)x, (int)1, (int)2, (int)3];
            Span<int> s = a;
            s[1..^1].Fill((int)x);
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray, InitializeArray } from "./bcl/ArrayModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { FillSpan, GetSpanItemReference, GetSpanLength, SliceSpan, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let reference;
          const array = CreateArray(Int32Array, 4, "System.Int32", null);
          InitializeArray(array, "\u0000\u0000\u0000\u0000\u0000\u0001\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0003\u0000\u0000\u0000");
          array[0] = x;
          let value = WritableSpan(array, null);
          reference = CreateReference(() => value, $v => {
            value = $v;
          });
          let result = SliceSpan(reference, 1, (GetSpanLength(reference) - 1 | 0) - 1 | 0);
          FillSpan(result, x);
          let total = 0;
          result = value;
          for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
            total = Math.imul(total, 17) + GetSpanItemReference(result, i).get() | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task IntArrayEmpty() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [(int)x, (int)1, (int)2, (int)3];
            Span<int> s = a;
            s[(x & 3)..(x & 3)].Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray, InitializeArray } from "./bcl/ArrayModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, SliceSpan, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 4, "System.Int32", null);
          InitializeArray(array, "\u0000\u0000\u0000\u0000\u0000\u0001\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0003\u0000\u0000\u0000");
          array[0] = x;
          let value = WritableSpan(array, null);
          const reference = CreateReference(() => value, $v => {
            value = $v;
          });
          const value2 = x & 3;
          let result = SliceSpan(reference, value2, (x & 3) - value2 | 0);
          ClearSpan(result, 0);
          let total = 0;
          result = value;
          for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
            total = Math.imul(total, 17) + GetSpanItemReference(result, i).get() | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task IntArrayAlias() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [(int)x, (int)1, (int)2, (int)3];
            Span<int> s = a;
            ref int v = ref s[1];
            s[..2].Clear();
            v++;
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray, InitializeArray } from "./bcl/ArrayModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, SliceSpan, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 4, "System.Int32", null);
          InitializeArray(array, "\u0000\u0000\u0000\u0000\u0000\u0001\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0003\u0000\u0000\u0000");
          array[0] = x;
          const value = WritableSpan(array, null);
          const reference = GetSpanItemReference(value, 1);
          let result = SliceSpan(value, 0, 2);
          ClearSpan(result, 0);
          const value2 = reference.get();
          reference.set(value2 + 1 | 0);
          let total = 0;
          result = value;
          for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
            total = Math.imul(total, 17) + GetSpanItemReference(result, i).get() | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LongStackClear() => Check(
        """
        public static int Run(int x)
        {
            Span<long> s = stackalloc long[]
            {
                (long)x,
                (long)1,
                (long)2,
                (long)3
            };
            s.Slice(x & 1, 2).Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, InitializeSpan, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(32);
            BlockCopy(value2, GetSpanItemReference(InitializeSpan("\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0001\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0003\u0000\u0000\u0000\u0000\u0000\u0000\u0000", "System.Int64[]", $array$int64), 0), 32);
            MemoryStore(value2, x, 8, "BigInt64");
            const value = SpanFromPointer(value2, 4, 8, "BigInt64", Float64Array);
            let result = SliceSpan(value, x & 1, 2);
            ClearSpan(result, 0);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + (GetSpanItemReference(result, i).get() | 0) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$int64($length) {
          return CreateArray(Float64Array, $length, "System.Int64", null, "BigInt64");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LongStackFill() => Check(
        """
        public static int Run(int x)
        {
            Span<long> s = stackalloc long[]
            {
                (long)x,
                (long)1,
                (long)2,
                (long)3
            };
            s[1..^1].Fill((long)x);
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { FillSpan, GetSpanItemReference, GetSpanLength, InitializeSpan, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let reference;
            const value2 = LocAlloc(32);
            BlockCopy(value2, GetSpanItemReference(InitializeSpan("\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0001\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0003\u0000\u0000\u0000\u0000\u0000\u0000\u0000", "System.Int64[]", $array$int64), 0), 32);
            MemoryStore(value2, x, 8, "BigInt64");
            let value = SpanFromPointer(value2, 4, 8, "BigInt64", Float64Array);
            reference = CreateReference(() => value, $v => {
              value = $v;
            });
            let result = SliceSpan(reference, 1, (GetSpanLength(reference) - 1 | 0) - 1 | 0);
            FillSpan(result, x);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + (GetSpanItemReference(result, i).get() | 0) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$int64($length) {
          return CreateArray(Float64Array, $length, "System.Int64", null, "BigInt64");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LongStackEmpty() => Check(
        """
        public static int Run(int x)
        {
            Span<long> s = stackalloc long[]
            {
                (long)x,
                (long)1,
                (long)2,
                (long)3
            };
            s[(x & 3)..(x & 3)].Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, InitializeSpan, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(32);
            BlockCopy(value3, GetSpanItemReference(InitializeSpan("\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0001\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0003\u0000\u0000\u0000\u0000\u0000\u0000\u0000", "System.Int64[]", $array$int64), 0), 32);
            MemoryStore(value3, x, 8, "BigInt64");
            let value = SpanFromPointer(value3, 4, 8, "BigInt64", Float64Array);
            const reference = CreateReference(() => value, $v => {
              value = $v;
            });
            const value2 = x & 3;
            let result = SliceSpan(reference, value2, (x & 3) - value2 | 0);
            ClearSpan(result, 0);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + (GetSpanItemReference(result, i).get() | 0) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$int64($length) {
          return CreateArray(Float64Array, $length, "System.Int64", null, "BigInt64");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LongStackAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<long> s = stackalloc long[]
            {
                (long)x,
                (long)1,
                (long)2,
                (long)3
            };
            ref long v = ref s[1];
            s[..2].Clear();
            v++;
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, InitializeSpan, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(32);
            BlockCopy(value3, GetSpanItemReference(InitializeSpan("\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0001\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0003\u0000\u0000\u0000\u0000\u0000\u0000\u0000", "System.Int64[]", $array$int64), 0), 32);
            MemoryStore(value3, x, 8, "BigInt64");
            const value = SpanFromPointer(value3, 4, 8, "BigInt64", Float64Array);
            const reference = GetSpanItemReference(value, 1);
            let result = SliceSpan(value, 0, 2);
            ClearSpan(result, 0);
            const value2 = reference.get();
            reference.set(value2 + 1);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + (GetSpanItemReference(result, i).get() | 0) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$int64($length) {
          return CreateArray(Float64Array, $length, "System.Int64", null, "BigInt64");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LongConstantClear() => Check(
        """
        public static int Run(int x)
        {
            Span<long> s = stackalloc long[]
            {
                (long)1,
                (long)2,
                (long)3,
                (long)4
            };
            s.Slice(x & 1, 2).Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, InitializeSpan, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(32);
            BlockCopy(value2, GetSpanItemReference(InitializeSpan("\u0000\u0001\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0003\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0004\u0000\u0000\u0000\u0000\u0000\u0000\u0000", "System.Int64[]", $array$int64), 0), 32);
            const value = SpanFromPointer(value2, 4, 8, "BigInt64", Float64Array);
            let result = SliceSpan(value, x & 1, 2);
            ClearSpan(result, 0);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + (GetSpanItemReference(result, i).get() | 0) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$int64($length) {
          return CreateArray(Float64Array, $length, "System.Int64", null, "BigInt64");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LongConstantFill() => Check(
        """
        public static int Run(int x)
        {
            Span<long> s = stackalloc long[]
            {
                (long)1,
                (long)2,
                (long)3,
                (long)4
            };
            s[1..^1].Fill((long)x);
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { FillSpan, GetSpanItemReference, GetSpanLength, InitializeSpan, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let reference;
            const value2 = LocAlloc(32);
            BlockCopy(value2, GetSpanItemReference(InitializeSpan("\u0000\u0001\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0003\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0004\u0000\u0000\u0000\u0000\u0000\u0000\u0000", "System.Int64[]", $array$int64), 0), 32);
            let value = SpanFromPointer(value2, 4, 8, "BigInt64", Float64Array);
            reference = CreateReference(() => value, $v => {
              value = $v;
            });
            let result = SliceSpan(reference, 1, (GetSpanLength(reference) - 1 | 0) - 1 | 0);
            FillSpan(result, x);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + (GetSpanItemReference(result, i).get() | 0) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$int64($length) {
          return CreateArray(Float64Array, $length, "System.Int64", null, "BigInt64");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LongConstantEmpty() => Check(
        """
        public static int Run(int x)
        {
            Span<long> s = stackalloc long[]
            {
                (long)1,
                (long)2,
                (long)3,
                (long)4
            };
            s[(x & 3)..(x & 3)].Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, InitializeSpan, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(32);
            BlockCopy(value3, GetSpanItemReference(InitializeSpan("\u0000\u0001\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0003\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0004\u0000\u0000\u0000\u0000\u0000\u0000\u0000", "System.Int64[]", $array$int64), 0), 32);
            let value = SpanFromPointer(value3, 4, 8, "BigInt64", Float64Array);
            const reference = CreateReference(() => value, $v => {
              value = $v;
            });
            const value2 = x & 3;
            let result = SliceSpan(reference, value2, (x & 3) - value2 | 0);
            ClearSpan(result, 0);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + (GetSpanItemReference(result, i).get() | 0) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$int64($length) {
          return CreateArray(Float64Array, $length, "System.Int64", null, "BigInt64");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LongConstantAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<long> s = stackalloc long[]
            {
                (long)1,
                (long)2,
                (long)3,
                (long)4
            };
            ref long v = ref s[1];
            s[..2].Clear();
            v++;
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, InitializeSpan, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(32);
            BlockCopy(value3, GetSpanItemReference(InitializeSpan("\u0000\u0001\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0003\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0004\u0000\u0000\u0000\u0000\u0000\u0000\u0000", "System.Int64[]", $array$int64), 0), 32);
            const value = SpanFromPointer(value3, 4, 8, "BigInt64", Float64Array);
            const reference = GetSpanItemReference(value, 1);
            let result = SliceSpan(value, 0, 2);
            ClearSpan(result, 0);
            const value2 = reference.get();
            reference.set(value2 + 1);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + (GetSpanItemReference(result, i).get() | 0) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$int64($length) {
          return CreateArray(Float64Array, $length, "System.Int64", null, "BigInt64");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LongArrayClear() => Check(
        """
        public static int Run(int x)
        {
            long[] a = [(long)x, (long)1, (long)2, (long)3];
            Span<long> s = a;
            s.Slice(x & 1, 2).Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray, InitializeArray } from "./bcl/ArrayModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, SliceSpan, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Float64Array, 4, "System.Int64", null, "BigInt64");
          InitializeArray(array, "\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0001\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0003\u0000\u0000\u0000\u0000\u0000\u0000\u0000");
          array[0] = x;
          const value = WritableSpan(array, null);
          let result = SliceSpan(value, x & 1, 2);
          ClearSpan(result, 0);
          let total = 0;
          result = value;
          for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
            total = Math.imul(total, 17) + (GetSpanItemReference(result, i).get() | 0) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LongArrayFill() => Check(
        """
        public static int Run(int x)
        {
            long[] a = [(long)x, (long)1, (long)2, (long)3];
            Span<long> s = a;
            s[1..^1].Fill((long)x);
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray, InitializeArray } from "./bcl/ArrayModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { FillSpan, GetSpanItemReference, GetSpanLength, SliceSpan, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let reference;
          const array = CreateArray(Float64Array, 4, "System.Int64", null, "BigInt64");
          InitializeArray(array, "\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0001\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0003\u0000\u0000\u0000\u0000\u0000\u0000\u0000");
          array[0] = x;
          let value = WritableSpan(array, null);
          reference = CreateReference(() => value, $v => {
            value = $v;
          });
          let result = SliceSpan(reference, 1, (GetSpanLength(reference) - 1 | 0) - 1 | 0);
          FillSpan(result, x);
          let total = 0;
          result = value;
          for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
            total = Math.imul(total, 17) + (GetSpanItemReference(result, i).get() | 0) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LongArrayEmpty() => Check(
        """
        public static int Run(int x)
        {
            long[] a = [(long)x, (long)1, (long)2, (long)3];
            Span<long> s = a;
            s[(x & 3)..(x & 3)].Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray, InitializeArray } from "./bcl/ArrayModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, SliceSpan, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Float64Array, 4, "System.Int64", null, "BigInt64");
          InitializeArray(array, "\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0001\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0003\u0000\u0000\u0000\u0000\u0000\u0000\u0000");
          array[0] = x;
          let value = WritableSpan(array, null);
          const reference = CreateReference(() => value, $v => {
            value = $v;
          });
          const value2 = x & 3;
          let result = SliceSpan(reference, value2, (x & 3) - value2 | 0);
          ClearSpan(result, 0);
          let total = 0;
          result = value;
          for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
            total = Math.imul(total, 17) + (GetSpanItemReference(result, i).get() | 0) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LongArrayAlias() => Check(
        """
        public static int Run(int x)
        {
            long[] a = [(long)x, (long)1, (long)2, (long)3];
            Span<long> s = a;
            ref long v = ref s[1];
            s[..2].Clear();
            v++;
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray, InitializeArray } from "./bcl/ArrayModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, SliceSpan, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Float64Array, 4, "System.Int64", null, "BigInt64");
          InitializeArray(array, "\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0001\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0003\u0000\u0000\u0000\u0000\u0000\u0000\u0000");
          array[0] = x;
          const value = WritableSpan(array, null);
          const reference = GetSpanItemReference(value, 1);
          let result = SliceSpan(value, 0, 2);
          ClearSpan(result, 0);
          const value2 = reference.get();
          reference.set(value2 + 1);
          let total = 0;
          result = value;
          for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
            total = Math.imul(total, 17) + (GetSpanItemReference(result, i).get() | 0) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FloatStackClear() => Check(
        """
        public static int Run(int x)
        {
            Span<float> s = stackalloc float[]
            {
                (float)x,
                (float)1,
                (float)2,
                (float)3
            };
            s.Slice(x & 1, 2).Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, InitializeSpan, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(16);
            BlockCopy(value2, GetSpanItemReference(InitializeSpan("\u0000\u0000\u0000\u0000\u0000\u0000\u0000?\u0000\u0000\u0000@\u0000\u0000@@", "System.Single[]", $array$float32), 0), 16);
            MemoryStore(value2, Math.fround(x), 4, "Float32");
            const value = SpanFromPointer(value2, 4, 4, "Float32", Float32Array);
            let result = SliceSpan(value, x & 1, 2);
            ClearSpan(result, 0);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + FloatToInt32(GetSpanItemReference(result, i).get(), -2147483648, 2147483647) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$float32($length) {
          return CreateArray(Float32Array, $length, "System.Single", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FloatStackFill() => Check(
        """
        public static int Run(int x)
        {
            Span<float> s = stackalloc float[]
            {
                (float)x,
                (float)1,
                (float)2,
                (float)3
            };
            s[1..^1].Fill((float)x);
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { FillSpan, GetSpanItemReference, GetSpanLength, InitializeSpan, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let reference;
            const value2 = LocAlloc(16);
            BlockCopy(value2, GetSpanItemReference(InitializeSpan("\u0000\u0000\u0000\u0000\u0000\u0000\u0000?\u0000\u0000\u0000@\u0000\u0000@@", "System.Single[]", $array$float32), 0), 16);
            MemoryStore(value2, Math.fround(x), 4, "Float32");
            let value = SpanFromPointer(value2, 4, 4, "Float32", Float32Array);
            reference = CreateReference(() => value, $v => {
              value = $v;
            });
            let result = SliceSpan(reference, 1, (GetSpanLength(reference) - 1 | 0) - 1 | 0);
            FillSpan(result, Math.fround(x));
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + FloatToInt32(GetSpanItemReference(result, i).get(), -2147483648, 2147483647) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$float32($length) {
          return CreateArray(Float32Array, $length, "System.Single", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FloatStackEmpty() => Check(
        """
        public static int Run(int x)
        {
            Span<float> s = stackalloc float[]
            {
                (float)x,
                (float)1,
                (float)2,
                (float)3
            };
            s[(x & 3)..(x & 3)].Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, InitializeSpan, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(16);
            BlockCopy(value3, GetSpanItemReference(InitializeSpan("\u0000\u0000\u0000\u0000\u0000\u0000\u0000?\u0000\u0000\u0000@\u0000\u0000@@", "System.Single[]", $array$float32), 0), 16);
            MemoryStore(value3, Math.fround(x), 4, "Float32");
            let value = SpanFromPointer(value3, 4, 4, "Float32", Float32Array);
            const reference = CreateReference(() => value, $v => {
              value = $v;
            });
            const value2 = x & 3;
            let result = SliceSpan(reference, value2, (x & 3) - value2 | 0);
            ClearSpan(result, 0);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + FloatToInt32(GetSpanItemReference(result, i).get(), -2147483648, 2147483647) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$float32($length) {
          return CreateArray(Float32Array, $length, "System.Single", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FloatStackAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<float> s = stackalloc float[]
            {
                (float)x,
                (float)1,
                (float)2,
                (float)3
            };
            ref float v = ref s[1];
            s[..2].Clear();
            v++;
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, InitializeSpan, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(16);
            BlockCopy(value3, GetSpanItemReference(InitializeSpan("\u0000\u0000\u0000\u0000\u0000\u0000\u0000?\u0000\u0000\u0000@\u0000\u0000@@", "System.Single[]", $array$float32), 0), 16);
            MemoryStore(value3, Math.fround(x), 4, "Float32");
            const value = SpanFromPointer(value3, 4, 4, "Float32", Float32Array);
            const reference = GetSpanItemReference(value, 1);
            let result = SliceSpan(value, 0, 2);
            ClearSpan(result, 0);
            const value2 = reference.get();
            reference.set(Math.fround(Math.fround(value2 + Math.fround(1))));
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + FloatToInt32(GetSpanItemReference(result, i).get(), -2147483648, 2147483647) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$float32($length) {
          return CreateArray(Float32Array, $length, "System.Single", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FloatConstantClear() => Check(
        """
        public static int Run(int x)
        {
            Span<float> s = stackalloc float[]
            {
                (float)1,
                (float)2,
                (float)3,
                (float)4
            };
            s.Slice(x & 1, 2).Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, InitializeSpan, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(16);
            BlockCopy(value2, GetSpanItemReference(InitializeSpan("\u0000\u0000\u0000?\u0000\u0000\u0000@\u0000\u0000@@\u0000\u0000@", "System.Single[]", $array$float32), 0), 16);
            const value = SpanFromPointer(value2, 4, 4, "Float32", Float32Array);
            let result = SliceSpan(value, x & 1, 2);
            ClearSpan(result, 0);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + FloatToInt32(GetSpanItemReference(result, i).get(), -2147483648, 2147483647) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$float32($length) {
          return CreateArray(Float32Array, $length, "System.Single", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FloatConstantFill() => Check(
        """
        public static int Run(int x)
        {
            Span<float> s = stackalloc float[]
            {
                (float)1,
                (float)2,
                (float)3,
                (float)4
            };
            s[1..^1].Fill((float)x);
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { FillSpan, GetSpanItemReference, GetSpanLength, InitializeSpan, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let reference;
            const value2 = LocAlloc(16);
            BlockCopy(value2, GetSpanItemReference(InitializeSpan("\u0000\u0000\u0000?\u0000\u0000\u0000@\u0000\u0000@@\u0000\u0000@", "System.Single[]", $array$float32), 0), 16);
            let value = SpanFromPointer(value2, 4, 4, "Float32", Float32Array);
            reference = CreateReference(() => value, $v => {
              value = $v;
            });
            let result = SliceSpan(reference, 1, (GetSpanLength(reference) - 1 | 0) - 1 | 0);
            FillSpan(result, Math.fround(x));
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + FloatToInt32(GetSpanItemReference(result, i).get(), -2147483648, 2147483647) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$float32($length) {
          return CreateArray(Float32Array, $length, "System.Single", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FloatConstantEmpty() => Check(
        """
        public static int Run(int x)
        {
            Span<float> s = stackalloc float[]
            {
                (float)1,
                (float)2,
                (float)3,
                (float)4
            };
            s[(x & 3)..(x & 3)].Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, InitializeSpan, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(16);
            BlockCopy(value3, GetSpanItemReference(InitializeSpan("\u0000\u0000\u0000?\u0000\u0000\u0000@\u0000\u0000@@\u0000\u0000@", "System.Single[]", $array$float32), 0), 16);
            let value = SpanFromPointer(value3, 4, 4, "Float32", Float32Array);
            const reference = CreateReference(() => value, $v => {
              value = $v;
            });
            const value2 = x & 3;
            let result = SliceSpan(reference, value2, (x & 3) - value2 | 0);
            ClearSpan(result, 0);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + FloatToInt32(GetSpanItemReference(result, i).get(), -2147483648, 2147483647) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$float32($length) {
          return CreateArray(Float32Array, $length, "System.Single", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FloatConstantAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<float> s = stackalloc float[]
            {
                (float)1,
                (float)2,
                (float)3,
                (float)4
            };
            ref float v = ref s[1];
            s[..2].Clear();
            v++;
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, InitializeSpan, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(16);
            BlockCopy(value3, GetSpanItemReference(InitializeSpan("\u0000\u0000\u0000?\u0000\u0000\u0000@\u0000\u0000@@\u0000\u0000@", "System.Single[]", $array$float32), 0), 16);
            const value = SpanFromPointer(value3, 4, 4, "Float32", Float32Array);
            const reference = GetSpanItemReference(value, 1);
            let result = SliceSpan(value, 0, 2);
            ClearSpan(result, 0);
            const value2 = reference.get();
            reference.set(Math.fround(Math.fround(value2 + Math.fround(1))));
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + FloatToInt32(GetSpanItemReference(result, i).get(), -2147483648, 2147483647) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$float32($length) {
          return CreateArray(Float32Array, $length, "System.Single", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FloatArrayClear() => Check(
        """
        public static int Run(int x)
        {
            float[] a = [(float)x, (float)1, (float)2, (float)3];
            Span<float> s = a;
            s.Slice(x & 1, 2).Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray, InitializeArray } from "./bcl/ArrayModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, SliceSpan, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Float32Array, 4, "System.Single", null);
          InitializeArray(array, "\u0000\u0000\u0000\u0000\u0000\u0000\u0000?\u0000\u0000\u0000@\u0000\u0000@@");
          array[0] = Math.fround(x);
          const value = WritableSpan(array, null);
          let result = SliceSpan(value, x & 1, 2);
          ClearSpan(result, 0);
          let total = 0;
          result = value;
          for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
            total = Math.imul(total, 17) + FloatToInt32(GetSpanItemReference(result, i).get(), -2147483648, 2147483647) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FloatArrayFill() => Check(
        """
        public static int Run(int x)
        {
            float[] a = [(float)x, (float)1, (float)2, (float)3];
            Span<float> s = a;
            s[1..^1].Fill((float)x);
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray, InitializeArray } from "./bcl/ArrayModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { FillSpan, GetSpanItemReference, GetSpanLength, SliceSpan, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let reference;
          const array = CreateArray(Float32Array, 4, "System.Single", null);
          InitializeArray(array, "\u0000\u0000\u0000\u0000\u0000\u0000\u0000?\u0000\u0000\u0000@\u0000\u0000@@");
          array[0] = Math.fround(x);
          let value = WritableSpan(array, null);
          reference = CreateReference(() => value, $v => {
            value = $v;
          });
          let result = SliceSpan(reference, 1, (GetSpanLength(reference) - 1 | 0) - 1 | 0);
          FillSpan(result, Math.fround(x));
          let total = 0;
          result = value;
          for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
            total = Math.imul(total, 17) + FloatToInt32(GetSpanItemReference(result, i).get(), -2147483648, 2147483647) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FloatArrayEmpty() => Check(
        """
        public static int Run(int x)
        {
            float[] a = [(float)x, (float)1, (float)2, (float)3];
            Span<float> s = a;
            s[(x & 3)..(x & 3)].Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray, InitializeArray } from "./bcl/ArrayModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, SliceSpan, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Float32Array, 4, "System.Single", null);
          InitializeArray(array, "\u0000\u0000\u0000\u0000\u0000\u0000\u0000?\u0000\u0000\u0000@\u0000\u0000@@");
          array[0] = Math.fround(x);
          let value = WritableSpan(array, null);
          const reference = CreateReference(() => value, $v => {
            value = $v;
          });
          const value2 = x & 3;
          let result = SliceSpan(reference, value2, (x & 3) - value2 | 0);
          ClearSpan(result, 0);
          let total = 0;
          result = value;
          for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
            total = Math.imul(total, 17) + FloatToInt32(GetSpanItemReference(result, i).get(), -2147483648, 2147483647) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FloatArrayAlias() => Check(
        """
        public static int Run(int x)
        {
            float[] a = [(float)x, (float)1, (float)2, (float)3];
            Span<float> s = a;
            ref float v = ref s[1];
            s[..2].Clear();
            v++;
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray, InitializeArray } from "./bcl/ArrayModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, SliceSpan, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Float32Array, 4, "System.Single", null);
          InitializeArray(array, "\u0000\u0000\u0000\u0000\u0000\u0000\u0000?\u0000\u0000\u0000@\u0000\u0000@@");
          array[0] = Math.fround(x);
          const value = WritableSpan(array, null);
          const reference = GetSpanItemReference(value, 1);
          let result = SliceSpan(value, 0, 2);
          ClearSpan(result, 0);
          const value2 = reference.get();
          reference.set(Math.fround(Math.fround(value2 + Math.fround(1))));
          let total = 0;
          result = value;
          for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
            total = Math.imul(total, 17) + FloatToInt32(GetSpanItemReference(result, i).get(), -2147483648, 2147483647) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DoubleStackClear() => Check(
        """
        public static int Run(int x)
        {
            Span<double> s = stackalloc double[]
            {
                (double)x,
                (double)1,
                (double)2,
                (double)3
            };
            s.Slice(x & 1, 2).Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, InitializeSpan, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(32);
            BlockCopy(value2, GetSpanItemReference(InitializeSpan("\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000ð?\u0000\u0000\u0000\u0000\u0000\u0000\u0000@\u0000\u0000\u0000\u0000\u0000\u0000\u0008@", "System.Double[]", $array$float64), 0), 32);
            MemoryStore(value2, x, 8, "Float64");
            const value = SpanFromPointer(value2, 4, 8, "Float64", Float64Array);
            let result = SliceSpan(value, x & 1, 2);
            ClearSpan(result, 0);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + FloatToInt32(GetSpanItemReference(result, i).get(), -2147483648, 2147483647) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$float64($length) {
          return CreateArray(Float64Array, $length, "System.Double", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DoubleStackFill() => Check(
        """
        public static int Run(int x)
        {
            Span<double> s = stackalloc double[]
            {
                (double)x,
                (double)1,
                (double)2,
                (double)3
            };
            s[1..^1].Fill((double)x);
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { FillSpan, GetSpanItemReference, GetSpanLength, InitializeSpan, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let reference;
            const value2 = LocAlloc(32);
            BlockCopy(value2, GetSpanItemReference(InitializeSpan("\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000ð?\u0000\u0000\u0000\u0000\u0000\u0000\u0000@\u0000\u0000\u0000\u0000\u0000\u0000\u0008@", "System.Double[]", $array$float64), 0), 32);
            MemoryStore(value2, x, 8, "Float64");
            let value = SpanFromPointer(value2, 4, 8, "Float64", Float64Array);
            reference = CreateReference(() => value, $v => {
              value = $v;
            });
            let result = SliceSpan(reference, 1, (GetSpanLength(reference) - 1 | 0) - 1 | 0);
            FillSpan(result, x);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + FloatToInt32(GetSpanItemReference(result, i).get(), -2147483648, 2147483647) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$float64($length) {
          return CreateArray(Float64Array, $length, "System.Double", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DoubleStackEmpty() => Check(
        """
        public static int Run(int x)
        {
            Span<double> s = stackalloc double[]
            {
                (double)x,
                (double)1,
                (double)2,
                (double)3
            };
            s[(x & 3)..(x & 3)].Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, InitializeSpan, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(32);
            BlockCopy(value3, GetSpanItemReference(InitializeSpan("\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000ð?\u0000\u0000\u0000\u0000\u0000\u0000\u0000@\u0000\u0000\u0000\u0000\u0000\u0000\u0008@", "System.Double[]", $array$float64), 0), 32);
            MemoryStore(value3, x, 8, "Float64");
            let value = SpanFromPointer(value3, 4, 8, "Float64", Float64Array);
            const reference = CreateReference(() => value, $v => {
              value = $v;
            });
            const value2 = x & 3;
            let result = SliceSpan(reference, value2, (x & 3) - value2 | 0);
            ClearSpan(result, 0);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + FloatToInt32(GetSpanItemReference(result, i).get(), -2147483648, 2147483647) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$float64($length) {
          return CreateArray(Float64Array, $length, "System.Double", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DoubleStackAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<double> s = stackalloc double[]
            {
                (double)x,
                (double)1,
                (double)2,
                (double)3
            };
            ref double v = ref s[1];
            s[..2].Clear();
            v++;
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, InitializeSpan, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(32);
            BlockCopy(value3, GetSpanItemReference(InitializeSpan("\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000ð?\u0000\u0000\u0000\u0000\u0000\u0000\u0000@\u0000\u0000\u0000\u0000\u0000\u0000\u0008@", "System.Double[]", $array$float64), 0), 32);
            MemoryStore(value3, x, 8, "Float64");
            const value = SpanFromPointer(value3, 4, 8, "Float64", Float64Array);
            const reference = GetSpanItemReference(value, 1);
            let result = SliceSpan(value, 0, 2);
            ClearSpan(result, 0);
            const value2 = reference.get();
            reference.set(value2 + 1);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + FloatToInt32(GetSpanItemReference(result, i).get(), -2147483648, 2147483647) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$float64($length) {
          return CreateArray(Float64Array, $length, "System.Double", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DoubleConstantClear() => Check(
        """
        public static int Run(int x)
        {
            Span<double> s = stackalloc double[]
            {
                (double)1,
                (double)2,
                (double)3,
                (double)4
            };
            s.Slice(x & 1, 2).Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, InitializeSpan, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(32);
            BlockCopy(value2, GetSpanItemReference(InitializeSpan("\u0000\u0000\u0000\u0000\u0000\u0000\u0000ð?\u0000\u0000\u0000\u0000\u0000\u0000\u0000@\u0000\u0000\u0000\u0000\u0000\u0000\u0008@\u0000\u0000\u0000\u0000\u0000\u0000\u0010@", "System.Double[]", $array$float64), 0), 32);
            const value = SpanFromPointer(value2, 4, 8, "Float64", Float64Array);
            let result = SliceSpan(value, x & 1, 2);
            ClearSpan(result, 0);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + FloatToInt32(GetSpanItemReference(result, i).get(), -2147483648, 2147483647) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$float64($length) {
          return CreateArray(Float64Array, $length, "System.Double", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DoubleConstantFill() => Check(
        """
        public static int Run(int x)
        {
            Span<double> s = stackalloc double[]
            {
                (double)1,
                (double)2,
                (double)3,
                (double)4
            };
            s[1..^1].Fill((double)x);
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { FillSpan, GetSpanItemReference, GetSpanLength, InitializeSpan, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let reference;
            const value2 = LocAlloc(32);
            BlockCopy(value2, GetSpanItemReference(InitializeSpan("\u0000\u0000\u0000\u0000\u0000\u0000\u0000ð?\u0000\u0000\u0000\u0000\u0000\u0000\u0000@\u0000\u0000\u0000\u0000\u0000\u0000\u0008@\u0000\u0000\u0000\u0000\u0000\u0000\u0010@", "System.Double[]", $array$float64), 0), 32);
            let value = SpanFromPointer(value2, 4, 8, "Float64", Float64Array);
            reference = CreateReference(() => value, $v => {
              value = $v;
            });
            let result = SliceSpan(reference, 1, (GetSpanLength(reference) - 1 | 0) - 1 | 0);
            FillSpan(result, x);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + FloatToInt32(GetSpanItemReference(result, i).get(), -2147483648, 2147483647) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$float64($length) {
          return CreateArray(Float64Array, $length, "System.Double", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DoubleConstantEmpty() => Check(
        """
        public static int Run(int x)
        {
            Span<double> s = stackalloc double[]
            {
                (double)1,
                (double)2,
                (double)3,
                (double)4
            };
            s[(x & 3)..(x & 3)].Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, InitializeSpan, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(32);
            BlockCopy(value3, GetSpanItemReference(InitializeSpan("\u0000\u0000\u0000\u0000\u0000\u0000\u0000ð?\u0000\u0000\u0000\u0000\u0000\u0000\u0000@\u0000\u0000\u0000\u0000\u0000\u0000\u0008@\u0000\u0000\u0000\u0000\u0000\u0000\u0010@", "System.Double[]", $array$float64), 0), 32);
            let value = SpanFromPointer(value3, 4, 8, "Float64", Float64Array);
            const reference = CreateReference(() => value, $v => {
              value = $v;
            });
            const value2 = x & 3;
            let result = SliceSpan(reference, value2, (x & 3) - value2 | 0);
            ClearSpan(result, 0);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + FloatToInt32(GetSpanItemReference(result, i).get(), -2147483648, 2147483647) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$float64($length) {
          return CreateArray(Float64Array, $length, "System.Double", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DoubleConstantAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<double> s = stackalloc double[]
            {
                (double)1,
                (double)2,
                (double)3,
                (double)4
            };
            ref double v = ref s[1];
            s[..2].Clear();
            v++;
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { BlockCopy, LocAlloc, MemoryMark, MemoryRelease, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, InitializeSpan, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(32);
            BlockCopy(value3, GetSpanItemReference(InitializeSpan("\u0000\u0000\u0000\u0000\u0000\u0000\u0000ð?\u0000\u0000\u0000\u0000\u0000\u0000\u0000@\u0000\u0000\u0000\u0000\u0000\u0000\u0008@\u0000\u0000\u0000\u0000\u0000\u0000\u0010@", "System.Double[]", $array$float64), 0), 32);
            const value = SpanFromPointer(value3, 4, 8, "Float64", Float64Array);
            const reference = GetSpanItemReference(value, 1);
            let result = SliceSpan(value, 0, 2);
            ClearSpan(result, 0);
            const value2 = reference.get();
            reference.set(value2 + 1);
            let total = 0;
            result = value;
            for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
              total = Math.imul(total, 17) + FloatToInt32(GetSpanItemReference(result, i).get(), -2147483648, 2147483647) | 0;
            }
            return total;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        function $array$float64($length) {
          return CreateArray(Float64Array, $length, "System.Double", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DoubleArrayClear() => Check(
        """
        public static int Run(int x)
        {
            double[] a = [(double)x, (double)1, (double)2, (double)3];
            Span<double> s = a;
            s.Slice(x & 1, 2).Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray, InitializeArray } from "./bcl/ArrayModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, SliceSpan, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Float64Array, 4, "System.Double", null);
          InitializeArray(array, "\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000ð?\u0000\u0000\u0000\u0000\u0000\u0000\u0000@\u0000\u0000\u0000\u0000\u0000\u0000\u0008@");
          array[0] = x;
          const value = WritableSpan(array, null);
          let result = SliceSpan(value, x & 1, 2);
          ClearSpan(result, 0);
          let total = 0;
          result = value;
          for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
            total = Math.imul(total, 17) + FloatToInt32(GetSpanItemReference(result, i).get(), -2147483648, 2147483647) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DoubleArrayFill() => Check(
        """
        public static int Run(int x)
        {
            double[] a = [(double)x, (double)1, (double)2, (double)3];
            Span<double> s = a;
            s[1..^1].Fill((double)x);
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray, InitializeArray } from "./bcl/ArrayModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { FillSpan, GetSpanItemReference, GetSpanLength, SliceSpan, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let reference;
          const array = CreateArray(Float64Array, 4, "System.Double", null);
          InitializeArray(array, "\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000ð?\u0000\u0000\u0000\u0000\u0000\u0000\u0000@\u0000\u0000\u0000\u0000\u0000\u0000\u0008@");
          array[0] = x;
          let value = WritableSpan(array, null);
          reference = CreateReference(() => value, $v => {
            value = $v;
          });
          let result = SliceSpan(reference, 1, (GetSpanLength(reference) - 1 | 0) - 1 | 0);
          FillSpan(result, x);
          let total = 0;
          result = value;
          for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
            total = Math.imul(total, 17) + FloatToInt32(GetSpanItemReference(result, i).get(), -2147483648, 2147483647) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DoubleArrayEmpty() => Check(
        """
        public static int Run(int x)
        {
            double[] a = [(double)x, (double)1, (double)2, (double)3];
            Span<double> s = a;
            s[(x & 3)..(x & 3)].Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray, InitializeArray } from "./bcl/ArrayModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, SliceSpan, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Float64Array, 4, "System.Double", null);
          InitializeArray(array, "\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000ð?\u0000\u0000\u0000\u0000\u0000\u0000\u0000@\u0000\u0000\u0000\u0000\u0000\u0000\u0008@");
          array[0] = x;
          let value = WritableSpan(array, null);
          const reference = CreateReference(() => value, $v => {
            value = $v;
          });
          const value2 = x & 3;
          let result = SliceSpan(reference, value2, (x & 3) - value2 | 0);
          ClearSpan(result, 0);
          let total = 0;
          result = value;
          for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
            total = Math.imul(total, 17) + FloatToInt32(GetSpanItemReference(result, i).get(), -2147483648, 2147483647) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DoubleArrayAlias() => Check(
        """
        public static int Run(int x)
        {
            double[] a = [(double)x, (double)1, (double)2, (double)3];
            Span<double> s = a;
            ref double v = ref s[1];
            s[..2].Clear();
            v++;
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        import { CreateArray, InitializeArray } from "./bcl/ArrayModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { ClearSpan, GetSpanItemReference, GetSpanLength, SliceSpan, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Float64Array, 4, "System.Double", null);
          InitializeArray(array, "\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000ð?\u0000\u0000\u0000\u0000\u0000\u0000\u0000@\u0000\u0000\u0000\u0000\u0000\u0000\u0008@");
          array[0] = x;
          const value = WritableSpan(array, null);
          const reference = GetSpanItemReference(value, 1);
          let result = SliceSpan(value, 0, 2);
          ClearSpan(result, 0);
          const value2 = reference.get();
          reference.set(value2 + 1);
          let total = 0;
          result = value;
          for (let i = 0; i < (GetSpanLength(result) | 0); i++) {
            total = Math.imul(total, 17) + FloatToInt32(GetSpanItemReference(result, i).get(), -2147483648, 2147483647) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
