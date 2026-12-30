using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class FixedPointerTests : SyntaxTest
{
    [Fact]
    public Task SbyteOffset() => Check(
        """
        public static unsafe int Run(int x)
        {
            sbyte[] a = [(sbyte)x, (sbyte)2, (sbyte)3, (sbyte)(x + 1)];
            fixed (sbyte* p = a)
            {
                *(p + 1) = *p;
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Int8Array, 4, "System.SByte", null);
            array[0] = x << 24 >> 24;
            array[1] = 2;
            array[2] = 3;
            array[3] = (x + 1 | 0) << 24 >> 24;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              MemoryStore(value2 + 1, MemoryLoad(value2, 1, "Int8"), 1, "Int8");
              return (Math.imul(MemoryLoad(value2, 1, "Int8"), 11) + Math.imul(MemoryLoad(value2 + 1, 1, "Int8"), 3) | 0) + MemoryLoad(value2 + 2, 1, "Int8") | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SbyteAddress() => Check(
        """
        public static unsafe int Run(int x)
        {
            sbyte[] a = [(sbyte)x, (sbyte)2, (sbyte)3, (sbyte)(x + 1)];
            fixed (sbyte* p = a)
            {
                sbyte* q = &p[1];
                *q = p[0];
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Int8Array, 4, "System.SByte", null);
            array[0] = x << 24 >> 24;
            array[1] = 2;
            array[2] = 3;
            array[3] = (x + 1 | 0) << 24 >> 24;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              MemoryStore(value2 + 1, MemoryLoad(value2, 1, "Int8"), 1, "Int8");
              return (Math.imul(MemoryLoad(value2, 1, "Int8"), 11) + Math.imul(MemoryLoad(value2 + 1, 1, "Int8"), 3) | 0) + MemoryLoad(value2 + 2, 1, "Int8") | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SbyteIncrement() => Check(
        """
        public static unsafe int Run(int x)
        {
            sbyte[] a = [(sbyte)x, (sbyte)2, (sbyte)3, (sbyte)(x + 1)];
            fixed (sbyte* p = a)
            {
                sbyte* q = p;
                *(++q) = *p;
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Int8Array, 4, "System.SByte", null);
            array[0] = x << 24 >> 24;
            array[1] = 2;
            array[2] = 3;
            array[3] = (x + 1 | 0) << 24 >> 24;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              MemoryStore(value2 + 1, MemoryLoad(value2, 1, "Int8"), 1, "Int8");
              return (Math.imul(MemoryLoad(value2, 1, "Int8"), 11) + Math.imul(MemoryLoad(value2 + 1, 1, "Int8"), 3) | 0) + MemoryLoad(value2 + 2, 1, "Int8") | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SbyteIndex() => Check(
        """
        public static unsafe int Run(int x)
        {
            sbyte[] a = [(sbyte)x, (sbyte)2, (sbyte)3, (sbyte)(x + 1)];
            fixed (sbyte* p = a)
            {
                p[1 + (x & 1)] = p[0];
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Int8Array, 4, "System.SByte", null);
            array[0] = x << 24 >> 24;
            array[1] = 2;
            array[2] = 3;
            array[3] = (x + 1 | 0) << 24 >> 24;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              MemoryStore(value2 + (1 + (x & 1) | 0), MemoryLoad(value2, 1, "Int8"), 1, "Int8");
              return (Math.imul(MemoryLoad(value2, 1, "Int8"), 11) + Math.imul(MemoryLoad(value2 + 1, 1, "Int8"), 3) | 0) + MemoryLoad(value2 + 2, 1, "Int8") | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SbyteDifference() => Check(
        """
        public static unsafe int Run(int x)
        {
            sbyte[] a = [(sbyte)x, (sbyte)2, (sbyte)3, (sbyte)(x + 1)];
            fixed (sbyte* p = a)
            {
                sbyte* end = p + 4;
                return (int)(end - p) * x + sizeof(sbyte);
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryMark, MemoryRelease, PinnedReference } from "./bcl/MemoryModule.js";
        import { DivideInt64 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Int8Array, 4, "System.SByte", null);
            array[0] = x << 24 >> 24;
            array[1] = 2;
            array[2] = 3;
            array[3] = (x + 1 | 0) << 24 >> 24;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              return Math.imul(DivideInt64(value2 + 4 - value2, 1) | 0, x) + 1 | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SbyteCopy() => Check(
        """
        public static unsafe int Run(int x)
        {
            sbyte[] a = [(sbyte)x, (sbyte)2, (sbyte)3, (sbyte)(x + 1)];
            fixed (sbyte* p = a)
            {
                for (int i = 3; i > 0; --i)
                    p[i] = p[i - 1];
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Int8Array, 4, "System.SByte", null);
            array[0] = x << 24 >> 24;
            array[1] = 2;
            array[2] = 3;
            array[3] = (x + 1 | 0) << 24 >> 24;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              for (let i = 3; i > 0; i--) {
                MemoryStore(value2 + i, MemoryLoad(value2 + (i - 1 | 0), 1, "Int8"), 1, "Int8");
              }
              return (Math.imul(MemoryLoad(value2, 1, "Int8"), 11) + Math.imul(MemoryLoad(value2 + 1, 1, "Int8"), 3) | 0) + MemoryLoad(value2 + 2, 1, "Int8") | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SbyteReference() => Check(
        """
        public static unsafe int Run(int x)
        {
            sbyte[] a = [(sbyte)x, (sbyte)2, (sbyte)3, (sbyte)(x + 1)];
            fixed (sbyte* p = a)
            {
                ref sbyte item = ref *p;
                item++;
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryReference, MemoryRelease, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let reference;
            const array = CreateArray(Int8Array, 4, "System.SByte", null);
            array[0] = x << 24 >> 24;
            array[1] = 2;
            array[2] = 3;
            array[3] = (x + 1 | 0) << 24 >> 24;
            const value2 = MemoryMark();
            const value3 = PinnedReference(GetPinnableReference(array));
            try {
              reference = MemoryReference(value3, 1, "Int8");
              const value = reference.get();
              reference.set((value + 1 | 0) << 24 >> 24);
              return (Math.imul(MemoryLoad(value3, 1, "Int8"), 11) + Math.imul(MemoryLoad(value3 + 1, 1, "Int8"), 3) | 0) + MemoryLoad(value3 + 2, 1, "Int8") | 0;
            } finally {
              MemoryRelease(value2, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SbytePointerToMember() => Check(
        """
        public static unsafe int Run(int x)
        {
            sbyte[] a = [(sbyte)x, (sbyte)2, (sbyte)3, (sbyte)(x + 1)];
            fixed (sbyte* p = a)
            {
                sbyte* q = p;
                *q = *(q + 1);
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Int8Array, 4, "System.SByte", null);
            array[0] = x << 24 >> 24;
            array[1] = 2;
            array[2] = 3;
            array[3] = (x + 1 | 0) << 24 >> 24;
            const value2 = MemoryMark();
            const value3 = PinnedReference(GetPinnableReference(array));
            try {
              const value = value3;
              MemoryStore(value, MemoryLoad(value + 1, 1, "Int8"), 1, "Int8");
              return (Math.imul(MemoryLoad(value3, 1, "Int8"), 11) + Math.imul(MemoryLoad(value3 + 1, 1, "Int8"), 3) | 0) + MemoryLoad(value3 + 2, 1, "Int8") | 0;
            } finally {
              MemoryRelease(value2, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteOffset() => Check(
        """
        public static unsafe int Run(int x)
        {
            byte[] a = [(byte)x, (byte)2, (byte)3, (byte)(x + 1)];
            fixed (byte* p = a)
            {
                *(p + 1) = *p;
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Uint8Array, 4, "System.Byte", null);
            array[0] = x & 255;
            array[1] = 2;
            array[2] = 3;
            array[3] = (x + 1 | 0) & 255;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              MemoryStore(value2 + 1, MemoryLoad(value2, 1, "Uint8"), 1, "Int8");
              return (Math.imul(MemoryLoad(value2, 1, "Uint8"), 11) + Math.imul(MemoryLoad(value2 + 1, 1, "Uint8"), 3) | 0) + MemoryLoad(value2 + 2, 1, "Uint8") | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteAddress() => Check(
        """
        public static unsafe int Run(int x)
        {
            byte[] a = [(byte)x, (byte)2, (byte)3, (byte)(x + 1)];
            fixed (byte* p = a)
            {
                byte* q = &p[1];
                *q = p[0];
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Uint8Array, 4, "System.Byte", null);
            array[0] = x & 255;
            array[1] = 2;
            array[2] = 3;
            array[3] = (x + 1 | 0) & 255;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              MemoryStore(value2 + 1, MemoryLoad(value2, 1, "Uint8"), 1, "Int8");
              return (Math.imul(MemoryLoad(value2, 1, "Uint8"), 11) + Math.imul(MemoryLoad(value2 + 1, 1, "Uint8"), 3) | 0) + MemoryLoad(value2 + 2, 1, "Uint8") | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteIncrement() => Check(
        """
        public static unsafe int Run(int x)
        {
            byte[] a = [(byte)x, (byte)2, (byte)3, (byte)(x + 1)];
            fixed (byte* p = a)
            {
                byte* q = p;
                *(++q) = *p;
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Uint8Array, 4, "System.Byte", null);
            array[0] = x & 255;
            array[1] = 2;
            array[2] = 3;
            array[3] = (x + 1 | 0) & 255;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              MemoryStore(value2 + 1, MemoryLoad(value2, 1, "Uint8"), 1, "Int8");
              return (Math.imul(MemoryLoad(value2, 1, "Uint8"), 11) + Math.imul(MemoryLoad(value2 + 1, 1, "Uint8"), 3) | 0) + MemoryLoad(value2 + 2, 1, "Uint8") | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteIndex() => Check(
        """
        public static unsafe int Run(int x)
        {
            byte[] a = [(byte)x, (byte)2, (byte)3, (byte)(x + 1)];
            fixed (byte* p = a)
            {
                p[1 + (x & 1)] = p[0];
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Uint8Array, 4, "System.Byte", null);
            array[0] = x & 255;
            array[1] = 2;
            array[2] = 3;
            array[3] = (x + 1 | 0) & 255;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              MemoryStore(value2 + (1 + (x & 1) | 0), MemoryLoad(value2, 1, "Uint8"), 1, "Int8");
              return (Math.imul(MemoryLoad(value2, 1, "Uint8"), 11) + Math.imul(MemoryLoad(value2 + 1, 1, "Uint8"), 3) | 0) + MemoryLoad(value2 + 2, 1, "Uint8") | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteDifference() => Check(
        """
        public static unsafe int Run(int x)
        {
            byte[] a = [(byte)x, (byte)2, (byte)3, (byte)(x + 1)];
            fixed (byte* p = a)
            {
                byte* end = p + 4;
                return (int)(end - p) * x + sizeof(byte);
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryMark, MemoryRelease, PinnedReference } from "./bcl/MemoryModule.js";
        import { DivideInt64 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Uint8Array, 4, "System.Byte", null);
            array[0] = x & 255;
            array[1] = 2;
            array[2] = 3;
            array[3] = (x + 1 | 0) & 255;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              return Math.imul(DivideInt64(value2 + 4 - value2, 1) | 0, x) + 1 | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteCopy() => Check(
        """
        public static unsafe int Run(int x)
        {
            byte[] a = [(byte)x, (byte)2, (byte)3, (byte)(x + 1)];
            fixed (byte* p = a)
            {
                for (int i = 3; i > 0; --i)
                    p[i] = p[i - 1];
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Uint8Array, 4, "System.Byte", null);
            array[0] = x & 255;
            array[1] = 2;
            array[2] = 3;
            array[3] = (x + 1 | 0) & 255;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              for (let i = 3; i > 0; i--) {
                MemoryStore(value2 + i, MemoryLoad(value2 + (i - 1 | 0), 1, "Uint8"), 1, "Int8");
              }
              return (Math.imul(MemoryLoad(value2, 1, "Uint8"), 11) + Math.imul(MemoryLoad(value2 + 1, 1, "Uint8"), 3) | 0) + MemoryLoad(value2 + 2, 1, "Uint8") | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteReference() => Check(
        """
        public static unsafe int Run(int x)
        {
            byte[] a = [(byte)x, (byte)2, (byte)3, (byte)(x + 1)];
            fixed (byte* p = a)
            {
                ref byte item = ref *p;
                item++;
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryReference, MemoryRelease, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let reference;
            const array = CreateArray(Uint8Array, 4, "System.Byte", null);
            array[0] = x & 255;
            array[1] = 2;
            array[2] = 3;
            array[3] = (x + 1 | 0) & 255;
            const value2 = MemoryMark();
            const value3 = PinnedReference(GetPinnableReference(array));
            try {
              reference = MemoryReference(value3, 1, "Uint8");
              const value = reference.get();
              reference.set((value + 1 | 0) & 255);
              return (Math.imul(MemoryLoad(value3, 1, "Uint8"), 11) + Math.imul(MemoryLoad(value3 + 1, 1, "Uint8"), 3) | 0) + MemoryLoad(value3 + 2, 1, "Uint8") | 0;
            } finally {
              MemoryRelease(value2, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task BytePointerToMember() => Check(
        """
        public static unsafe int Run(int x)
        {
            byte[] a = [(byte)x, (byte)2, (byte)3, (byte)(x + 1)];
            fixed (byte* p = a)
            {
                byte* q = p;
                *q = *(q + 1);
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Uint8Array, 4, "System.Byte", null);
            array[0] = x & 255;
            array[1] = 2;
            array[2] = 3;
            array[3] = (x + 1 | 0) & 255;
            const value2 = MemoryMark();
            const value3 = PinnedReference(GetPinnableReference(array));
            try {
              const value = value3;
              MemoryStore(value, MemoryLoad(value + 1, 1, "Uint8"), 1, "Int8");
              return (Math.imul(MemoryLoad(value3, 1, "Uint8"), 11) + Math.imul(MemoryLoad(value3 + 1, 1, "Uint8"), 3) | 0) + MemoryLoad(value3 + 2, 1, "Uint8") | 0;
            } finally {
              MemoryRelease(value2, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortOffset() => Check(
        """
        public static unsafe int Run(int x)
        {
            short[] a = [(short)x, (short)2, (short)3, (short)(x + 1)];
            fixed (short* p = a)
            {
                *(p + 1) = *p;
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Int16Array, 4, "System.Int16", null);
            array[0] = x << 16 >> 16;
            array[1] = 2;
            array[2] = 3;
            array[3] = (x + 1 | 0) << 16 >> 16;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              MemoryStore(value2 + 2, MemoryLoad(value2, 2, "Int16"), 2, "Int16");
              return (Math.imul(MemoryLoad(value2, 2, "Int16"), 11) + Math.imul(MemoryLoad(value2 + 2, 2, "Int16"), 3) | 0) + MemoryLoad(value2 + 2 * 2, 2, "Int16") | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortAddress() => Check(
        """
        public static unsafe int Run(int x)
        {
            short[] a = [(short)x, (short)2, (short)3, (short)(x + 1)];
            fixed (short* p = a)
            {
                short* q = &p[1];
                *q = p[0];
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Int16Array, 4, "System.Int16", null);
            array[0] = x << 16 >> 16;
            array[1] = 2;
            array[2] = 3;
            array[3] = (x + 1 | 0) << 16 >> 16;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              MemoryStore(value2 + 2, MemoryLoad(value2, 2, "Int16"), 2, "Int16");
              return (Math.imul(MemoryLoad(value2, 2, "Int16"), 11) + Math.imul(MemoryLoad(value2 + 2, 2, "Int16"), 3) | 0) + MemoryLoad(value2 + 2 * 2, 2, "Int16") | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortIncrement() => Check(
        """
        public static unsafe int Run(int x)
        {
            short[] a = [(short)x, (short)2, (short)3, (short)(x + 1)];
            fixed (short* p = a)
            {
                short* q = p;
                *(++q) = *p;
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Int16Array, 4, "System.Int16", null);
            array[0] = x << 16 >> 16;
            array[1] = 2;
            array[2] = 3;
            array[3] = (x + 1 | 0) << 16 >> 16;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              MemoryStore(value2 + 2, MemoryLoad(value2, 2, "Int16"), 2, "Int16");
              return (Math.imul(MemoryLoad(value2, 2, "Int16"), 11) + Math.imul(MemoryLoad(value2 + 2, 2, "Int16"), 3) | 0) + MemoryLoad(value2 + 2 * 2, 2, "Int16") | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortIndex() => Check(
        """
        public static unsafe int Run(int x)
        {
            short[] a = [(short)x, (short)2, (short)3, (short)(x + 1)];
            fixed (short* p = a)
            {
                p[1 + (x & 1)] = p[0];
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Int16Array, 4, "System.Int16", null);
            array[0] = x << 16 >> 16;
            array[1] = 2;
            array[2] = 3;
            array[3] = (x + 1 | 0) << 16 >> 16;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              MemoryStore(value2 + (1 + (x & 1) | 0) * 2, MemoryLoad(value2, 2, "Int16"), 2, "Int16");
              return (Math.imul(MemoryLoad(value2, 2, "Int16"), 11) + Math.imul(MemoryLoad(value2 + 2, 2, "Int16"), 3) | 0) + MemoryLoad(value2 + 2 * 2, 2, "Int16") | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortDifference() => Check(
        """
        public static unsafe int Run(int x)
        {
            short[] a = [(short)x, (short)2, (short)3, (short)(x + 1)];
            fixed (short* p = a)
            {
                short* end = p + 4;
                return (int)(end - p) * x + sizeof(short);
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryMark, MemoryRelease, PinnedReference } from "./bcl/MemoryModule.js";
        import { DivideInt64 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Int16Array, 4, "System.Int16", null);
            array[0] = x << 16 >> 16;
            array[1] = 2;
            array[2] = 3;
            array[3] = (x + 1 | 0) << 16 >> 16;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              return Math.imul(DivideInt64(value2 + 4 * 2 - value2, 2) | 0, x) + 2 | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortCopy() => Check(
        """
        public static unsafe int Run(int x)
        {
            short[] a = [(short)x, (short)2, (short)3, (short)(x + 1)];
            fixed (short* p = a)
            {
                for (int i = 3; i > 0; --i)
                    p[i] = p[i - 1];
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Int16Array, 4, "System.Int16", null);
            array[0] = x << 16 >> 16;
            array[1] = 2;
            array[2] = 3;
            array[3] = (x + 1 | 0) << 16 >> 16;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              for (let i = 3; i > 0; i--) {
                MemoryStore(value2 + i * 2, MemoryLoad(value2 + (i - 1 | 0) * 2, 2, "Int16"), 2, "Int16");
              }
              return (Math.imul(MemoryLoad(value2, 2, "Int16"), 11) + Math.imul(MemoryLoad(value2 + 2, 2, "Int16"), 3) | 0) + MemoryLoad(value2 + 2 * 2, 2, "Int16") | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortReference() => Check(
        """
        public static unsafe int Run(int x)
        {
            short[] a = [(short)x, (short)2, (short)3, (short)(x + 1)];
            fixed (short* p = a)
            {
                ref short item = ref *p;
                item++;
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryReference, MemoryRelease, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let reference;
            const array = CreateArray(Int16Array, 4, "System.Int16", null);
            array[0] = x << 16 >> 16;
            array[1] = 2;
            array[2] = 3;
            array[3] = (x + 1 | 0) << 16 >> 16;
            const value2 = MemoryMark();
            const value3 = PinnedReference(GetPinnableReference(array));
            try {
              reference = MemoryReference(value3, 2, "Int16");
              const value = reference.get();
              reference.set((value + 1 | 0) << 16 >> 16);
              return (Math.imul(MemoryLoad(value3, 2, "Int16"), 11) + Math.imul(MemoryLoad(value3 + 2, 2, "Int16"), 3) | 0) + MemoryLoad(value3 + 2 * 2, 2, "Int16") | 0;
            } finally {
              MemoryRelease(value2, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortPointerToMember() => Check(
        """
        public static unsafe int Run(int x)
        {
            short[] a = [(short)x, (short)2, (short)3, (short)(x + 1)];
            fixed (short* p = a)
            {
                short* q = p;
                *q = *(q + 1);
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Int16Array, 4, "System.Int16", null);
            array[0] = x << 16 >> 16;
            array[1] = 2;
            array[2] = 3;
            array[3] = (x + 1 | 0) << 16 >> 16;
            const value2 = MemoryMark();
            const value3 = PinnedReference(GetPinnableReference(array));
            try {
              const value = value3;
              MemoryStore(value, MemoryLoad(value + 2, 2, "Int16"), 2, "Int16");
              return (Math.imul(MemoryLoad(value3, 2, "Int16"), 11) + Math.imul(MemoryLoad(value3 + 2, 2, "Int16"), 3) | 0) + MemoryLoad(value3 + 2 * 2, 2, "Int16") | 0;
            } finally {
              MemoryRelease(value2, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UshortOffset() => Check(
        """
        public static unsafe int Run(int x)
        {
            ushort[] a = [(ushort)x, (ushort)2, (ushort)3, (ushort)(x + 1)];
            fixed (ushort* p = a)
            {
                *(p + 1) = *p;
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Uint16Array, 4, "System.UInt16", null);
            array[0] = x & 65535;
            array[1] = 2;
            array[2] = 3;
            array[3] = (x + 1 | 0) & 65535;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              MemoryStore(value2 + 2, MemoryLoad(value2, 2, "Uint16"), 2, "Int16");
              return (Math.imul(MemoryLoad(value2, 2, "Uint16"), 11) + Math.imul(MemoryLoad(value2 + 2, 2, "Uint16"), 3) | 0) + MemoryLoad(value2 + 2 * 2, 2, "Uint16") | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UshortAddress() => Check(
        """
        public static unsafe int Run(int x)
        {
            ushort[] a = [(ushort)x, (ushort)2, (ushort)3, (ushort)(x + 1)];
            fixed (ushort* p = a)
            {
                ushort* q = &p[1];
                *q = p[0];
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Uint16Array, 4, "System.UInt16", null);
            array[0] = x & 65535;
            array[1] = 2;
            array[2] = 3;
            array[3] = (x + 1 | 0) & 65535;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              MemoryStore(value2 + 2, MemoryLoad(value2, 2, "Uint16"), 2, "Int16");
              return (Math.imul(MemoryLoad(value2, 2, "Uint16"), 11) + Math.imul(MemoryLoad(value2 + 2, 2, "Uint16"), 3) | 0) + MemoryLoad(value2 + 2 * 2, 2, "Uint16") | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UshortIncrement() => Check(
        """
        public static unsafe int Run(int x)
        {
            ushort[] a = [(ushort)x, (ushort)2, (ushort)3, (ushort)(x + 1)];
            fixed (ushort* p = a)
            {
                ushort* q = p;
                *(++q) = *p;
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Uint16Array, 4, "System.UInt16", null);
            array[0] = x & 65535;
            array[1] = 2;
            array[2] = 3;
            array[3] = (x + 1 | 0) & 65535;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              MemoryStore(value2 + 2, MemoryLoad(value2, 2, "Uint16"), 2, "Int16");
              return (Math.imul(MemoryLoad(value2, 2, "Uint16"), 11) + Math.imul(MemoryLoad(value2 + 2, 2, "Uint16"), 3) | 0) + MemoryLoad(value2 + 2 * 2, 2, "Uint16") | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UshortIndex() => Check(
        """
        public static unsafe int Run(int x)
        {
            ushort[] a = [(ushort)x, (ushort)2, (ushort)3, (ushort)(x + 1)];
            fixed (ushort* p = a)
            {
                p[1 + (x & 1)] = p[0];
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Uint16Array, 4, "System.UInt16", null);
            array[0] = x & 65535;
            array[1] = 2;
            array[2] = 3;
            array[3] = (x + 1 | 0) & 65535;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              MemoryStore(value2 + (1 + (x & 1) | 0) * 2, MemoryLoad(value2, 2, "Uint16"), 2, "Int16");
              return (Math.imul(MemoryLoad(value2, 2, "Uint16"), 11) + Math.imul(MemoryLoad(value2 + 2, 2, "Uint16"), 3) | 0) + MemoryLoad(value2 + 2 * 2, 2, "Uint16") | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UshortDifference() => Check(
        """
        public static unsafe int Run(int x)
        {
            ushort[] a = [(ushort)x, (ushort)2, (ushort)3, (ushort)(x + 1)];
            fixed (ushort* p = a)
            {
                ushort* end = p + 4;
                return (int)(end - p) * x + sizeof(ushort);
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryMark, MemoryRelease, PinnedReference } from "./bcl/MemoryModule.js";
        import { DivideInt64 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Uint16Array, 4, "System.UInt16", null);
            array[0] = x & 65535;
            array[1] = 2;
            array[2] = 3;
            array[3] = (x + 1 | 0) & 65535;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              return Math.imul(DivideInt64(value2 + 4 * 2 - value2, 2) | 0, x) + 2 | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UshortCopy() => Check(
        """
        public static unsafe int Run(int x)
        {
            ushort[] a = [(ushort)x, (ushort)2, (ushort)3, (ushort)(x + 1)];
            fixed (ushort* p = a)
            {
                for (int i = 3; i > 0; --i)
                    p[i] = p[i - 1];
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Uint16Array, 4, "System.UInt16", null);
            array[0] = x & 65535;
            array[1] = 2;
            array[2] = 3;
            array[3] = (x + 1 | 0) & 65535;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              for (let i = 3; i > 0; i--) {
                MemoryStore(value2 + i * 2, MemoryLoad(value2 + (i - 1 | 0) * 2, 2, "Uint16"), 2, "Int16");
              }
              return (Math.imul(MemoryLoad(value2, 2, "Uint16"), 11) + Math.imul(MemoryLoad(value2 + 2, 2, "Uint16"), 3) | 0) + MemoryLoad(value2 + 2 * 2, 2, "Uint16") | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UshortReference() => Check(
        """
        public static unsafe int Run(int x)
        {
            ushort[] a = [(ushort)x, (ushort)2, (ushort)3, (ushort)(x + 1)];
            fixed (ushort* p = a)
            {
                ref ushort item = ref *p;
                item++;
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryReference, MemoryRelease, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let reference;
            const array = CreateArray(Uint16Array, 4, "System.UInt16", null);
            array[0] = x & 65535;
            array[1] = 2;
            array[2] = 3;
            array[3] = (x + 1 | 0) & 65535;
            const value2 = MemoryMark();
            const value3 = PinnedReference(GetPinnableReference(array));
            try {
              reference = MemoryReference(value3, 2, "Uint16");
              const value = reference.get();
              reference.set((value + 1 | 0) & 65535);
              return (Math.imul(MemoryLoad(value3, 2, "Uint16"), 11) + Math.imul(MemoryLoad(value3 + 2, 2, "Uint16"), 3) | 0) + MemoryLoad(value3 + 2 * 2, 2, "Uint16") | 0;
            } finally {
              MemoryRelease(value2, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UshortPointerToMember() => Check(
        """
        public static unsafe int Run(int x)
        {
            ushort[] a = [(ushort)x, (ushort)2, (ushort)3, (ushort)(x + 1)];
            fixed (ushort* p = a)
            {
                ushort* q = p;
                *q = *(q + 1);
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Uint16Array, 4, "System.UInt16", null);
            array[0] = x & 65535;
            array[1] = 2;
            array[2] = 3;
            array[3] = (x + 1 | 0) & 65535;
            const value2 = MemoryMark();
            const value3 = PinnedReference(GetPinnableReference(array));
            try {
              const value = value3;
              MemoryStore(value, MemoryLoad(value + 2, 2, "Uint16"), 2, "Int16");
              return (Math.imul(MemoryLoad(value3, 2, "Uint16"), 11) + Math.imul(MemoryLoad(value3 + 2, 2, "Uint16"), 3) | 0) + MemoryLoad(value3 + 2 * 2, 2, "Uint16") | 0;
            } finally {
              MemoryRelease(value2, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharOffset() => Check(
        """
        public static unsafe int Run(int x)
        {
            char[] a = [(char)x, (char)2, (char)3, (char)(x + 1)];
            fixed (char* p = a)
            {
                *(p + 1) = *p;
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Uint16Array, 4, "System.Char", null);
            array[0] = x & 65535;
            array[1] = 2;
            array[2] = 3;
            array[3] = (x + 1 | 0) & 65535;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              MemoryStore(value2 + 2, MemoryLoad(value2, 2, "Uint16"), 2, "Int16");
              return (Math.imul(MemoryLoad(value2, 2, "Uint16"), 11) + Math.imul(MemoryLoad(value2 + 2, 2, "Uint16"), 3) | 0) + MemoryLoad(value2 + 2 * 2, 2, "Uint16") | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharAddress() => Check(
        """
        public static unsafe int Run(int x)
        {
            char[] a = [(char)x, (char)2, (char)3, (char)(x + 1)];
            fixed (char* p = a)
            {
                char* q = &p[1];
                *q = p[0];
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Uint16Array, 4, "System.Char", null);
            array[0] = x & 65535;
            array[1] = 2;
            array[2] = 3;
            array[3] = (x + 1 | 0) & 65535;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              MemoryStore(value2 + 2, MemoryLoad(value2, 2, "Uint16"), 2, "Int16");
              return (Math.imul(MemoryLoad(value2, 2, "Uint16"), 11) + Math.imul(MemoryLoad(value2 + 2, 2, "Uint16"), 3) | 0) + MemoryLoad(value2 + 2 * 2, 2, "Uint16") | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharIncrement() => Check(
        """
        public static unsafe int Run(int x)
        {
            char[] a = [(char)x, (char)2, (char)3, (char)(x + 1)];
            fixed (char* p = a)
            {
                char* q = p;
                *(++q) = *p;
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Uint16Array, 4, "System.Char", null);
            array[0] = x & 65535;
            array[1] = 2;
            array[2] = 3;
            array[3] = (x + 1 | 0) & 65535;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              MemoryStore(value2 + 2, MemoryLoad(value2, 2, "Uint16"), 2, "Int16");
              return (Math.imul(MemoryLoad(value2, 2, "Uint16"), 11) + Math.imul(MemoryLoad(value2 + 2, 2, "Uint16"), 3) | 0) + MemoryLoad(value2 + 2 * 2, 2, "Uint16") | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharIndex() => Check(
        """
        public static unsafe int Run(int x)
        {
            char[] a = [(char)x, (char)2, (char)3, (char)(x + 1)];
            fixed (char* p = a)
            {
                p[1 + (x & 1)] = p[0];
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Uint16Array, 4, "System.Char", null);
            array[0] = x & 65535;
            array[1] = 2;
            array[2] = 3;
            array[3] = (x + 1 | 0) & 65535;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              MemoryStore(value2 + (1 + (x & 1) | 0) * 2, MemoryLoad(value2, 2, "Uint16"), 2, "Int16");
              return (Math.imul(MemoryLoad(value2, 2, "Uint16"), 11) + Math.imul(MemoryLoad(value2 + 2, 2, "Uint16"), 3) | 0) + MemoryLoad(value2 + 2 * 2, 2, "Uint16") | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharDifference() => Check(
        """
        public static unsafe int Run(int x)
        {
            char[] a = [(char)x, (char)2, (char)3, (char)(x + 1)];
            fixed (char* p = a)
            {
                char* end = p + 4;
                return (int)(end - p) * x + sizeof(char);
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryMark, MemoryRelease, PinnedReference } from "./bcl/MemoryModule.js";
        import { DivideInt64 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Uint16Array, 4, "System.Char", null);
            array[0] = x & 65535;
            array[1] = 2;
            array[2] = 3;
            array[3] = (x + 1 | 0) & 65535;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              return Math.imul(DivideInt64(value2 + 4 * 2 - value2, 2) | 0, x) + 2 | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharCopy() => Check(
        """
        public static unsafe int Run(int x)
        {
            char[] a = [(char)x, (char)2, (char)3, (char)(x + 1)];
            fixed (char* p = a)
            {
                for (int i = 3; i > 0; --i)
                    p[i] = p[i - 1];
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Uint16Array, 4, "System.Char", null);
            array[0] = x & 65535;
            array[1] = 2;
            array[2] = 3;
            array[3] = (x + 1 | 0) & 65535;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              for (let i = 3; i > 0; i--) {
                MemoryStore(value2 + i * 2, MemoryLoad(value2 + (i - 1 | 0) * 2, 2, "Uint16"), 2, "Int16");
              }
              return (Math.imul(MemoryLoad(value2, 2, "Uint16"), 11) + Math.imul(MemoryLoad(value2 + 2, 2, "Uint16"), 3) | 0) + MemoryLoad(value2 + 2 * 2, 2, "Uint16") | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharReference() => Check(
        """
        public static unsafe int Run(int x)
        {
            char[] a = [(char)x, (char)2, (char)3, (char)(x + 1)];
            fixed (char* p = a)
            {
                ref char item = ref *p;
                item++;
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryReference, MemoryRelease, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let reference;
            const array = CreateArray(Uint16Array, 4, "System.Char", null);
            array[0] = x & 65535;
            array[1] = 2;
            array[2] = 3;
            array[3] = (x + 1 | 0) & 65535;
            const value2 = MemoryMark();
            const value3 = PinnedReference(GetPinnableReference(array));
            try {
              reference = MemoryReference(value3, 2, "Uint16");
              const value = reference.get();
              reference.set((value + 1 | 0) & 65535);
              return (Math.imul(MemoryLoad(value3, 2, "Uint16"), 11) + Math.imul(MemoryLoad(value3 + 2, 2, "Uint16"), 3) | 0) + MemoryLoad(value3 + 2 * 2, 2, "Uint16") | 0;
            } finally {
              MemoryRelease(value2, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharPointerToMember() => Check(
        """
        public static unsafe int Run(int x)
        {
            char[] a = [(char)x, (char)2, (char)3, (char)(x + 1)];
            fixed (char* p = a)
            {
                char* q = p;
                *q = *(q + 1);
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Uint16Array, 4, "System.Char", null);
            array[0] = x & 65535;
            array[1] = 2;
            array[2] = 3;
            array[3] = (x + 1 | 0) & 65535;
            const value2 = MemoryMark();
            const value3 = PinnedReference(GetPinnableReference(array));
            try {
              const value = value3;
              MemoryStore(value, MemoryLoad(value + 2, 2, "Uint16"), 2, "Int16");
              return (Math.imul(MemoryLoad(value3, 2, "Uint16"), 11) + Math.imul(MemoryLoad(value3 + 2, 2, "Uint16"), 3) | 0) + MemoryLoad(value3 + 2 * 2, 2, "Uint16") | 0;
            } finally {
              MemoryRelease(value2, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntOffset() => Check(
        """
        public static unsafe int Run(int x)
        {
            int[] a = [(int)x, (int)2, (int)3, (int)(x + 1)];
            fixed (int* p = a)
            {
                *(p + 1) = *p;
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Int32Array, 4, "System.Int32", null);
            array[0] = x;
            array[1] = 2;
            array[2] = 3;
            array[3] = x + 1 | 0;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              MemoryStore(value2 + 4, MemoryLoad(value2, 4, "Int32"), 4, "Int32");
              return (Math.imul(MemoryLoad(value2, 4, "Int32"), 11) + Math.imul(MemoryLoad(value2 + 4, 4, "Int32"), 3) | 0) + MemoryLoad(value2 + 2 * 4, 4, "Int32") | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntAddress() => Check(
        """
        public static unsafe int Run(int x)
        {
            int[] a = [(int)x, (int)2, (int)3, (int)(x + 1)];
            fixed (int* p = a)
            {
                int* q = &p[1];
                *q = p[0];
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Int32Array, 4, "System.Int32", null);
            array[0] = x;
            array[1] = 2;
            array[2] = 3;
            array[3] = x + 1 | 0;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              MemoryStore(value2 + 4, MemoryLoad(value2, 4, "Int32"), 4, "Int32");
              return (Math.imul(MemoryLoad(value2, 4, "Int32"), 11) + Math.imul(MemoryLoad(value2 + 4, 4, "Int32"), 3) | 0) + MemoryLoad(value2 + 2 * 4, 4, "Int32") | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntIncrement() => Check(
        """
        public static unsafe int Run(int x)
        {
            int[] a = [(int)x, (int)2, (int)3, (int)(x + 1)];
            fixed (int* p = a)
            {
                int* q = p;
                *(++q) = *p;
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Int32Array, 4, "System.Int32", null);
            array[0] = x;
            array[1] = 2;
            array[2] = 3;
            array[3] = x + 1 | 0;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              MemoryStore(value2 + 4, MemoryLoad(value2, 4, "Int32"), 4, "Int32");
              return (Math.imul(MemoryLoad(value2, 4, "Int32"), 11) + Math.imul(MemoryLoad(value2 + 4, 4, "Int32"), 3) | 0) + MemoryLoad(value2 + 2 * 4, 4, "Int32") | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntIndex() => Check(
        """
        public static unsafe int Run(int x)
        {
            int[] a = [(int)x, (int)2, (int)3, (int)(x + 1)];
            fixed (int* p = a)
            {
                p[1 + (x & 1)] = p[0];
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Int32Array, 4, "System.Int32", null);
            array[0] = x;
            array[1] = 2;
            array[2] = 3;
            array[3] = x + 1 | 0;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              MemoryStore(value2 + (1 + (x & 1) | 0) * 4, MemoryLoad(value2, 4, "Int32"), 4, "Int32");
              return (Math.imul(MemoryLoad(value2, 4, "Int32"), 11) + Math.imul(MemoryLoad(value2 + 4, 4, "Int32"), 3) | 0) + MemoryLoad(value2 + 2 * 4, 4, "Int32") | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntDifference() => Check(
        """
        public static unsafe int Run(int x)
        {
            int[] a = [(int)x, (int)2, (int)3, (int)(x + 1)];
            fixed (int* p = a)
            {
                int* end = p + 4;
                return (int)(end - p) * x + sizeof(int);
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryMark, MemoryRelease, PinnedReference } from "./bcl/MemoryModule.js";
        import { DivideInt64 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Int32Array, 4, "System.Int32", null);
            array[0] = x;
            array[1] = 2;
            array[2] = 3;
            array[3] = x + 1 | 0;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              return Math.imul(DivideInt64(value2 + 4 * 4 - value2, 4) | 0, x) + 4 | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntCopy() => Check(
        """
        public static unsafe int Run(int x)
        {
            int[] a = [(int)x, (int)2, (int)3, (int)(x + 1)];
            fixed (int* p = a)
            {
                for (int i = 3; i > 0; --i)
                    p[i] = p[i - 1];
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Int32Array, 4, "System.Int32", null);
            array[0] = x;
            array[1] = 2;
            array[2] = 3;
            array[3] = x + 1 | 0;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              for (let i = 3; i > 0; i--) {
                MemoryStore(value2 + i * 4, MemoryLoad(value2 + (i - 1 | 0) * 4, 4, "Int32"), 4, "Int32");
              }
              return (Math.imul(MemoryLoad(value2, 4, "Int32"), 11) + Math.imul(MemoryLoad(value2 + 4, 4, "Int32"), 3) | 0) + MemoryLoad(value2 + 2 * 4, 4, "Int32") | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntReference() => Check(
        """
        public static unsafe int Run(int x)
        {
            int[] a = [(int)x, (int)2, (int)3, (int)(x + 1)];
            fixed (int* p = a)
            {
                ref int item = ref *p;
                item++;
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryReference, MemoryRelease, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let reference;
            const array = CreateArray(Int32Array, 4, "System.Int32", null);
            array[0] = x;
            array[1] = 2;
            array[2] = 3;
            array[3] = x + 1 | 0;
            const value2 = MemoryMark();
            const value3 = PinnedReference(GetPinnableReference(array));
            try {
              reference = MemoryReference(value3, 4, "Int32");
              const value = reference.get();
              reference.set(value + 1 | 0);
              return (Math.imul(MemoryLoad(value3, 4, "Int32"), 11) + Math.imul(MemoryLoad(value3 + 4, 4, "Int32"), 3) | 0) + MemoryLoad(value3 + 2 * 4, 4, "Int32") | 0;
            } finally {
              MemoryRelease(value2, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntPointerToMember() => Check(
        """
        public static unsafe int Run(int x)
        {
            int[] a = [(int)x, (int)2, (int)3, (int)(x + 1)];
            fixed (int* p = a)
            {
                int* q = p;
                *q = *(q + 1);
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Int32Array, 4, "System.Int32", null);
            array[0] = x;
            array[1] = 2;
            array[2] = 3;
            array[3] = x + 1 | 0;
            const value2 = MemoryMark();
            const value3 = PinnedReference(GetPinnableReference(array));
            try {
              const value = value3;
              MemoryStore(value, MemoryLoad(value + 4, 4, "Int32"), 4, "Int32");
              return (Math.imul(MemoryLoad(value3, 4, "Int32"), 11) + Math.imul(MemoryLoad(value3 + 4, 4, "Int32"), 3) | 0) + MemoryLoad(value3 + 2 * 4, 4, "Int32") | 0;
            } finally {
              MemoryRelease(value2, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UintOffset() => Check(
        """
        public static unsafe int Run(int x)
        {
            uint[] a = [(uint)x, (uint)2, (uint)3, (uint)(x + 1)];
            fixed (uint* p = a)
            {
                *(p + 1) = *p;
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Uint32Array, 4, "System.UInt32", null);
            array[0] = x;
            array[1] = 2;
            array[2] = 3;
            array[3] = x + 1 | 0;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              MemoryStore(value2 + 4, MemoryLoad(value2, 4, "Int32"), 4, "Int32");
              return (Math.imul(MemoryLoad(value2, 4, "Int32"), 11) + Math.imul(MemoryLoad(value2 + 4, 4, "Int32"), 3) | 0) + MemoryLoad(value2 + 2 * 4, 4, "Int32") | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UintAddress() => Check(
        """
        public static unsafe int Run(int x)
        {
            uint[] a = [(uint)x, (uint)2, (uint)3, (uint)(x + 1)];
            fixed (uint* p = a)
            {
                uint* q = &p[1];
                *q = p[0];
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Uint32Array, 4, "System.UInt32", null);
            array[0] = x;
            array[1] = 2;
            array[2] = 3;
            array[3] = x + 1 | 0;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              MemoryStore(value2 + 4, MemoryLoad(value2, 4, "Int32"), 4, "Int32");
              return (Math.imul(MemoryLoad(value2, 4, "Int32"), 11) + Math.imul(MemoryLoad(value2 + 4, 4, "Int32"), 3) | 0) + MemoryLoad(value2 + 2 * 4, 4, "Int32") | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UintIncrement() => Check(
        """
        public static unsafe int Run(int x)
        {
            uint[] a = [(uint)x, (uint)2, (uint)3, (uint)(x + 1)];
            fixed (uint* p = a)
            {
                uint* q = p;
                *(++q) = *p;
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Uint32Array, 4, "System.UInt32", null);
            array[0] = x;
            array[1] = 2;
            array[2] = 3;
            array[3] = x + 1 | 0;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              MemoryStore(value2 + 4, MemoryLoad(value2, 4, "Int32"), 4, "Int32");
              return (Math.imul(MemoryLoad(value2, 4, "Int32"), 11) + Math.imul(MemoryLoad(value2 + 4, 4, "Int32"), 3) | 0) + MemoryLoad(value2 + 2 * 4, 4, "Int32") | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UintIndex() => Check(
        """
        public static unsafe int Run(int x)
        {
            uint[] a = [(uint)x, (uint)2, (uint)3, (uint)(x + 1)];
            fixed (uint* p = a)
            {
                p[1 + (x & 1)] = p[0];
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Uint32Array, 4, "System.UInt32", null);
            array[0] = x;
            array[1] = 2;
            array[2] = 3;
            array[3] = x + 1 | 0;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              MemoryStore(value2 + (1 + (x & 1) | 0) * 4, MemoryLoad(value2, 4, "Int32"), 4, "Int32");
              return (Math.imul(MemoryLoad(value2, 4, "Int32"), 11) + Math.imul(MemoryLoad(value2 + 4, 4, "Int32"), 3) | 0) + MemoryLoad(value2 + 2 * 4, 4, "Int32") | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UintDifference() => Check(
        """
        public static unsafe int Run(int x)
        {
            uint[] a = [(uint)x, (uint)2, (uint)3, (uint)(x + 1)];
            fixed (uint* p = a)
            {
                uint* end = p + 4;
                return (int)(end - p) * x + sizeof(uint);
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryMark, MemoryRelease, PinnedReference } from "./bcl/MemoryModule.js";
        import { DivideInt64 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Uint32Array, 4, "System.UInt32", null);
            array[0] = x;
            array[1] = 2;
            array[2] = 3;
            array[3] = x + 1 | 0;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              return Math.imul(DivideInt64(value2 + 4 * 4 - value2, 4) | 0, x) + 4 | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UintCopy() => Check(
        """
        public static unsafe int Run(int x)
        {
            uint[] a = [(uint)x, (uint)2, (uint)3, (uint)(x + 1)];
            fixed (uint* p = a)
            {
                for (int i = 3; i > 0; --i)
                    p[i] = p[i - 1];
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Uint32Array, 4, "System.UInt32", null);
            array[0] = x;
            array[1] = 2;
            array[2] = 3;
            array[3] = x + 1 | 0;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              for (let i = 3; i > 0; i--) {
                MemoryStore(value2 + i * 4, MemoryLoad(value2 + (i - 1 | 0) * 4, 4, "Int32"), 4, "Int32");
              }
              return (Math.imul(MemoryLoad(value2, 4, "Int32"), 11) + Math.imul(MemoryLoad(value2 + 4, 4, "Int32"), 3) | 0) + MemoryLoad(value2 + 2 * 4, 4, "Int32") | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UintReference() => Check(
        """
        public static unsafe int Run(int x)
        {
            uint[] a = [(uint)x, (uint)2, (uint)3, (uint)(x + 1)];
            fixed (uint* p = a)
            {
                ref uint item = ref *p;
                item++;
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryReference, MemoryRelease, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let reference;
            const array = CreateArray(Uint32Array, 4, "System.UInt32", null);
            array[0] = x;
            array[1] = 2;
            array[2] = 3;
            array[3] = x + 1 | 0;
            const value2 = MemoryMark();
            const value3 = PinnedReference(GetPinnableReference(array));
            try {
              reference = MemoryReference(value3, 4, "Int32");
              const value = reference.get();
              reference.set(value + 1 | 0);
              return (Math.imul(MemoryLoad(value3, 4, "Int32"), 11) + Math.imul(MemoryLoad(value3 + 4, 4, "Int32"), 3) | 0) + MemoryLoad(value3 + 2 * 4, 4, "Int32") | 0;
            } finally {
              MemoryRelease(value2, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UintPointerToMember() => Check(
        """
        public static unsafe int Run(int x)
        {
            uint[] a = [(uint)x, (uint)2, (uint)3, (uint)(x + 1)];
            fixed (uint* p = a)
            {
                uint* q = p;
                *q = *(q + 1);
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Uint32Array, 4, "System.UInt32", null);
            array[0] = x;
            array[1] = 2;
            array[2] = 3;
            array[3] = x + 1 | 0;
            const value2 = MemoryMark();
            const value3 = PinnedReference(GetPinnableReference(array));
            try {
              const value = value3;
              MemoryStore(value, MemoryLoad(value + 4, 4, "Int32"), 4, "Int32");
              return (Math.imul(MemoryLoad(value3, 4, "Int32"), 11) + Math.imul(MemoryLoad(value3 + 4, 4, "Int32"), 3) | 0) + MemoryLoad(value3 + 2 * 4, 4, "Int32") | 0;
            } finally {
              MemoryRelease(value2, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongOffset() => Check(
        """
        public static unsafe int Run(int x)
        {
            long[] a = [(long)x, (long)2, (long)3, (long)(x + 1)];
            fixed (long* p = a)
            {
                *(p + 1) = *p;
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Float64Array, 4, "System.Int64", null, "BigInt64");
            array[0] = x;
            array[1] = 2;
            array[2] = 3;
            array[3] = x + 1 | 0;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              MemoryStore(value2 + 8, MemoryLoad(value2, 8, "BigInt64"), 8, "BigInt64");
              return (Math.imul(MemoryLoad(value2, 8, "BigInt64") | 0, 11) + Math.imul(MemoryLoad(value2 + 8, 8, "BigInt64") | 0, 3) | 0) + (MemoryLoad(value2 + 2 * 8, 8, "BigInt64") | 0) | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongAddress() => Check(
        """
        public static unsafe int Run(int x)
        {
            long[] a = [(long)x, (long)2, (long)3, (long)(x + 1)];
            fixed (long* p = a)
            {
                long* q = &p[1];
                *q = p[0];
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Float64Array, 4, "System.Int64", null, "BigInt64");
            array[0] = x;
            array[1] = 2;
            array[2] = 3;
            array[3] = x + 1 | 0;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              MemoryStore(value2 + 8, MemoryLoad(value2, 8, "BigInt64"), 8, "BigInt64");
              return (Math.imul(MemoryLoad(value2, 8, "BigInt64") | 0, 11) + Math.imul(MemoryLoad(value2 + 8, 8, "BigInt64") | 0, 3) | 0) + (MemoryLoad(value2 + 2 * 8, 8, "BigInt64") | 0) | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongIncrement() => Check(
        """
        public static unsafe int Run(int x)
        {
            long[] a = [(long)x, (long)2, (long)3, (long)(x + 1)];
            fixed (long* p = a)
            {
                long* q = p;
                *(++q) = *p;
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Float64Array, 4, "System.Int64", null, "BigInt64");
            array[0] = x;
            array[1] = 2;
            array[2] = 3;
            array[3] = x + 1 | 0;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              MemoryStore(value2 + 8, MemoryLoad(value2, 8, "BigInt64"), 8, "BigInt64");
              return (Math.imul(MemoryLoad(value2, 8, "BigInt64") | 0, 11) + Math.imul(MemoryLoad(value2 + 8, 8, "BigInt64") | 0, 3) | 0) + (MemoryLoad(value2 + 2 * 8, 8, "BigInt64") | 0) | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongIndex() => Check(
        """
        public static unsafe int Run(int x)
        {
            long[] a = [(long)x, (long)2, (long)3, (long)(x + 1)];
            fixed (long* p = a)
            {
                p[1 + (x & 1)] = p[0];
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Float64Array, 4, "System.Int64", null, "BigInt64");
            array[0] = x;
            array[1] = 2;
            array[2] = 3;
            array[3] = x + 1 | 0;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              MemoryStore(value2 + (1 + (x & 1) | 0) * 8, MemoryLoad(value2, 8, "BigInt64"), 8, "BigInt64");
              return (Math.imul(MemoryLoad(value2, 8, "BigInt64") | 0, 11) + Math.imul(MemoryLoad(value2 + 8, 8, "BigInt64") | 0, 3) | 0) + (MemoryLoad(value2 + 2 * 8, 8, "BigInt64") | 0) | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongDifference() => Check(
        """
        public static unsafe int Run(int x)
        {
            long[] a = [(long)x, (long)2, (long)3, (long)(x + 1)];
            fixed (long* p = a)
            {
                long* end = p + 4;
                return (int)(end - p) * x + sizeof(long);
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryMark, MemoryRelease, PinnedReference } from "./bcl/MemoryModule.js";
        import { DivideInt64 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Float64Array, 4, "System.Int64", null, "BigInt64");
            array[0] = x;
            array[1] = 2;
            array[2] = 3;
            array[3] = x + 1 | 0;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              return Math.imul(DivideInt64(value2 + 4 * 8 - value2, 8) | 0, x) + 8 | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongCopy() => Check(
        """
        public static unsafe int Run(int x)
        {
            long[] a = [(long)x, (long)2, (long)3, (long)(x + 1)];
            fixed (long* p = a)
            {
                for (int i = 3; i > 0; --i)
                    p[i] = p[i - 1];
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Float64Array, 4, "System.Int64", null, "BigInt64");
            array[0] = x;
            array[1] = 2;
            array[2] = 3;
            array[3] = x + 1 | 0;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              for (let i = 3; i > 0; i--) {
                MemoryStore(value2 + i * 8, MemoryLoad(value2 + (i - 1 | 0) * 8, 8, "BigInt64"), 8, "BigInt64");
              }
              return (Math.imul(MemoryLoad(value2, 8, "BigInt64") | 0, 11) + Math.imul(MemoryLoad(value2 + 8, 8, "BigInt64") | 0, 3) | 0) + (MemoryLoad(value2 + 2 * 8, 8, "BigInt64") | 0) | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongReference() => Check(
        """
        public static unsafe int Run(int x)
        {
            long[] a = [(long)x, (long)2, (long)3, (long)(x + 1)];
            fixed (long* p = a)
            {
                ref long item = ref *p;
                item++;
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryReference, MemoryRelease, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let reference;
            const array = CreateArray(Float64Array, 4, "System.Int64", null, "BigInt64");
            array[0] = x;
            array[1] = 2;
            array[2] = 3;
            array[3] = x + 1 | 0;
            const value2 = MemoryMark();
            const value3 = PinnedReference(GetPinnableReference(array));
            try {
              reference = MemoryReference(value3, 8, "BigInt64");
              const value = reference.get();
              reference.set(value + 1);
              return (Math.imul(MemoryLoad(value3, 8, "BigInt64") | 0, 11) + Math.imul(MemoryLoad(value3 + 8, 8, "BigInt64") | 0, 3) | 0) + (MemoryLoad(value3 + 2 * 8, 8, "BigInt64") | 0) | 0;
            } finally {
              MemoryRelease(value2, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongPointerToMember() => Check(
        """
        public static unsafe int Run(int x)
        {
            long[] a = [(long)x, (long)2, (long)3, (long)(x + 1)];
            fixed (long* p = a)
            {
                long* q = p;
                *q = *(q + 1);
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Float64Array, 4, "System.Int64", null, "BigInt64");
            array[0] = x;
            array[1] = 2;
            array[2] = 3;
            array[3] = x + 1 | 0;
            const value2 = MemoryMark();
            const value3 = PinnedReference(GetPinnableReference(array));
            try {
              const value = value3;
              MemoryStore(value, MemoryLoad(value + 8, 8, "BigInt64"), 8, "BigInt64");
              return (Math.imul(MemoryLoad(value3, 8, "BigInt64") | 0, 11) + Math.imul(MemoryLoad(value3 + 8, 8, "BigInt64") | 0, 3) | 0) + (MemoryLoad(value3 + 2 * 8, 8, "BigInt64") | 0) | 0;
            } finally {
              MemoryRelease(value2, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UlongOffset() => Check(
        """
        public static unsafe int Run(int x)
        {
            ulong[] a = [(ulong)x, (ulong)2, (ulong)3, (ulong)(x + 1)];
            fixed (ulong* p = a)
            {
                *(p + 1) = *p;
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Float64Array, 4, "System.UInt64", null, "BigInt64");
            array[0] = x;
            array[1] = 2;
            array[2] = 3;
            array[3] = x + 1 | 0;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              MemoryStore(value2 + 8, MemoryLoad(value2, 8, "BigInt64"), 8, "BigInt64");
              return (Math.imul(MemoryLoad(value2, 8, "BigInt64") | 0, 11) + Math.imul(MemoryLoad(value2 + 8, 8, "BigInt64") | 0, 3) | 0) + (MemoryLoad(value2 + 2 * 8, 8, "BigInt64") | 0) | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UlongAddress() => Check(
        """
        public static unsafe int Run(int x)
        {
            ulong[] a = [(ulong)x, (ulong)2, (ulong)3, (ulong)(x + 1)];
            fixed (ulong* p = a)
            {
                ulong* q = &p[1];
                *q = p[0];
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Float64Array, 4, "System.UInt64", null, "BigInt64");
            array[0] = x;
            array[1] = 2;
            array[2] = 3;
            array[3] = x + 1 | 0;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              MemoryStore(value2 + 8, MemoryLoad(value2, 8, "BigInt64"), 8, "BigInt64");
              return (Math.imul(MemoryLoad(value2, 8, "BigInt64") | 0, 11) + Math.imul(MemoryLoad(value2 + 8, 8, "BigInt64") | 0, 3) | 0) + (MemoryLoad(value2 + 2 * 8, 8, "BigInt64") | 0) | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UlongIncrement() => Check(
        """
        public static unsafe int Run(int x)
        {
            ulong[] a = [(ulong)x, (ulong)2, (ulong)3, (ulong)(x + 1)];
            fixed (ulong* p = a)
            {
                ulong* q = p;
                *(++q) = *p;
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Float64Array, 4, "System.UInt64", null, "BigInt64");
            array[0] = x;
            array[1] = 2;
            array[2] = 3;
            array[3] = x + 1 | 0;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              MemoryStore(value2 + 8, MemoryLoad(value2, 8, "BigInt64"), 8, "BigInt64");
              return (Math.imul(MemoryLoad(value2, 8, "BigInt64") | 0, 11) + Math.imul(MemoryLoad(value2 + 8, 8, "BigInt64") | 0, 3) | 0) + (MemoryLoad(value2 + 2 * 8, 8, "BigInt64") | 0) | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UlongIndex() => Check(
        """
        public static unsafe int Run(int x)
        {
            ulong[] a = [(ulong)x, (ulong)2, (ulong)3, (ulong)(x + 1)];
            fixed (ulong* p = a)
            {
                p[1 + (x & 1)] = p[0];
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Float64Array, 4, "System.UInt64", null, "BigInt64");
            array[0] = x;
            array[1] = 2;
            array[2] = 3;
            array[3] = x + 1 | 0;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              MemoryStore(value2 + (1 + (x & 1) | 0) * 8, MemoryLoad(value2, 8, "BigInt64"), 8, "BigInt64");
              return (Math.imul(MemoryLoad(value2, 8, "BigInt64") | 0, 11) + Math.imul(MemoryLoad(value2 + 8, 8, "BigInt64") | 0, 3) | 0) + (MemoryLoad(value2 + 2 * 8, 8, "BigInt64") | 0) | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UlongDifference() => Check(
        """
        public static unsafe int Run(int x)
        {
            ulong[] a = [(ulong)x, (ulong)2, (ulong)3, (ulong)(x + 1)];
            fixed (ulong* p = a)
            {
                ulong* end = p + 4;
                return (int)(end - p) * x + sizeof(ulong);
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryMark, MemoryRelease, PinnedReference } from "./bcl/MemoryModule.js";
        import { DivideInt64 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Float64Array, 4, "System.UInt64", null, "BigInt64");
            array[0] = x;
            array[1] = 2;
            array[2] = 3;
            array[3] = x + 1 | 0;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              return Math.imul(DivideInt64(value2 + 4 * 8 - value2, 8) | 0, x) + 8 | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UlongCopy() => Check(
        """
        public static unsafe int Run(int x)
        {
            ulong[] a = [(ulong)x, (ulong)2, (ulong)3, (ulong)(x + 1)];
            fixed (ulong* p = a)
            {
                for (int i = 3; i > 0; --i)
                    p[i] = p[i - 1];
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Float64Array, 4, "System.UInt64", null, "BigInt64");
            array[0] = x;
            array[1] = 2;
            array[2] = 3;
            array[3] = x + 1 | 0;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              for (let i = 3; i > 0; i--) {
                MemoryStore(value2 + i * 8, MemoryLoad(value2 + (i - 1 | 0) * 8, 8, "BigInt64"), 8, "BigInt64");
              }
              return (Math.imul(MemoryLoad(value2, 8, "BigInt64") | 0, 11) + Math.imul(MemoryLoad(value2 + 8, 8, "BigInt64") | 0, 3) | 0) + (MemoryLoad(value2 + 2 * 8, 8, "BigInt64") | 0) | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UlongReference() => Check(
        """
        public static unsafe int Run(int x)
        {
            ulong[] a = [(ulong)x, (ulong)2, (ulong)3, (ulong)(x + 1)];
            fixed (ulong* p = a)
            {
                ref ulong item = ref *p;
                item++;
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryReference, MemoryRelease, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let reference;
            const array = CreateArray(Float64Array, 4, "System.UInt64", null, "BigInt64");
            array[0] = x;
            array[1] = 2;
            array[2] = 3;
            array[3] = x + 1 | 0;
            const value2 = MemoryMark();
            const value3 = PinnedReference(GetPinnableReference(array));
            try {
              reference = MemoryReference(value3, 8, "BigInt64");
              const value = reference.get();
              reference.set(value + 1);
              return (Math.imul(MemoryLoad(value3, 8, "BigInt64") | 0, 11) + Math.imul(MemoryLoad(value3 + 8, 8, "BigInt64") | 0, 3) | 0) + (MemoryLoad(value3 + 2 * 8, 8, "BigInt64") | 0) | 0;
            } finally {
              MemoryRelease(value2, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UlongPointerToMember() => Check(
        """
        public static unsafe int Run(int x)
        {
            ulong[] a = [(ulong)x, (ulong)2, (ulong)3, (ulong)(x + 1)];
            fixed (ulong* p = a)
            {
                ulong* q = p;
                *q = *(q + 1);
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Float64Array, 4, "System.UInt64", null, "BigInt64");
            array[0] = x;
            array[1] = 2;
            array[2] = 3;
            array[3] = x + 1 | 0;
            const value2 = MemoryMark();
            const value3 = PinnedReference(GetPinnableReference(array));
            try {
              const value = value3;
              MemoryStore(value, MemoryLoad(value + 8, 8, "BigInt64"), 8, "BigInt64");
              return (Math.imul(MemoryLoad(value3, 8, "BigInt64") | 0, 11) + Math.imul(MemoryLoad(value3 + 8, 8, "BigInt64") | 0, 3) | 0) + (MemoryLoad(value3 + 2 * 8, 8, "BigInt64") | 0) | 0;
            } finally {
              MemoryRelease(value2, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatOffset() => Check(
        """
        public static unsafe int Run(int x)
        {
            float[] a = [(float)x, (float)2, (float)3, (float)(x + 1)];
            fixed (float* p = a)
            {
                *(p + 1) = *p;
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Float32Array, 4, "System.Single", null);
            array[0] = Math.fround(x);
            array[1] = Math.fround(2);
            array[2] = Math.fround(3);
            array[3] = Math.fround(x + 1 | 0);
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              MemoryStore(value2 + 4, MemoryLoad(value2, 4, "Float32"), 4, "Float32");
              return (Math.imul(FloatToInt32(MemoryLoad(value2, 4, "Float32"), -2147483648, 2147483647), 11) + Math.imul(FloatToInt32(MemoryLoad(value2 + 4, 4, "Float32"), -2147483648, 2147483647), 3) | 0) + FloatToInt32(MemoryLoad(value2 + 2 * 4, 4, "Float32"), -2147483648, 2147483647) | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatAddress() => Check(
        """
        public static unsafe int Run(int x)
        {
            float[] a = [(float)x, (float)2, (float)3, (float)(x + 1)];
            fixed (float* p = a)
            {
                float* q = &p[1];
                *q = p[0];
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Float32Array, 4, "System.Single", null);
            array[0] = Math.fround(x);
            array[1] = Math.fround(2);
            array[2] = Math.fround(3);
            array[3] = Math.fround(x + 1 | 0);
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              MemoryStore(value2 + 4, MemoryLoad(value2, 4, "Float32"), 4, "Float32");
              return (Math.imul(FloatToInt32(MemoryLoad(value2, 4, "Float32"), -2147483648, 2147483647), 11) + Math.imul(FloatToInt32(MemoryLoad(value2 + 4, 4, "Float32"), -2147483648, 2147483647), 3) | 0) + FloatToInt32(MemoryLoad(value2 + 2 * 4, 4, "Float32"), -2147483648, 2147483647) | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatIncrement() => Check(
        """
        public static unsafe int Run(int x)
        {
            float[] a = [(float)x, (float)2, (float)3, (float)(x + 1)];
            fixed (float* p = a)
            {
                float* q = p;
                *(++q) = *p;
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Float32Array, 4, "System.Single", null);
            array[0] = Math.fround(x);
            array[1] = Math.fround(2);
            array[2] = Math.fround(3);
            array[3] = Math.fround(x + 1 | 0);
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              MemoryStore(value2 + 4, MemoryLoad(value2, 4, "Float32"), 4, "Float32");
              return (Math.imul(FloatToInt32(MemoryLoad(value2, 4, "Float32"), -2147483648, 2147483647), 11) + Math.imul(FloatToInt32(MemoryLoad(value2 + 4, 4, "Float32"), -2147483648, 2147483647), 3) | 0) + FloatToInt32(MemoryLoad(value2 + 2 * 4, 4, "Float32"), -2147483648, 2147483647) | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatIndex() => Check(
        """
        public static unsafe int Run(int x)
        {
            float[] a = [(float)x, (float)2, (float)3, (float)(x + 1)];
            fixed (float* p = a)
            {
                p[1 + (x & 1)] = p[0];
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Float32Array, 4, "System.Single", null);
            array[0] = Math.fround(x);
            array[1] = Math.fround(2);
            array[2] = Math.fround(3);
            array[3] = Math.fround(x + 1 | 0);
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              MemoryStore(value2 + (1 + (x & 1) | 0) * 4, MemoryLoad(value2, 4, "Float32"), 4, "Float32");
              return (Math.imul(FloatToInt32(MemoryLoad(value2, 4, "Float32"), -2147483648, 2147483647), 11) + Math.imul(FloatToInt32(MemoryLoad(value2 + 4, 4, "Float32"), -2147483648, 2147483647), 3) | 0) + FloatToInt32(MemoryLoad(value2 + 2 * 4, 4, "Float32"), -2147483648, 2147483647) | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatDifference() => Check(
        """
        public static unsafe int Run(int x)
        {
            float[] a = [(float)x, (float)2, (float)3, (float)(x + 1)];
            fixed (float* p = a)
            {
                float* end = p + 4;
                return (int)(end - p) * x + sizeof(float);
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryMark, MemoryRelease, PinnedReference } from "./bcl/MemoryModule.js";
        import { DivideInt64 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Float32Array, 4, "System.Single", null);
            array[0] = Math.fround(x);
            array[1] = Math.fround(2);
            array[2] = Math.fround(3);
            array[3] = Math.fround(x + 1 | 0);
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              return Math.imul(DivideInt64(value2 + 4 * 4 - value2, 4) | 0, x) + 4 | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatCopy() => Check(
        """
        public static unsafe int Run(int x)
        {
            float[] a = [(float)x, (float)2, (float)3, (float)(x + 1)];
            fixed (float* p = a)
            {
                for (int i = 3; i > 0; --i)
                    p[i] = p[i - 1];
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Float32Array, 4, "System.Single", null);
            array[0] = Math.fround(x);
            array[1] = Math.fround(2);
            array[2] = Math.fround(3);
            array[3] = Math.fround(x + 1 | 0);
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              for (let i = 3; i > 0; i--) {
                MemoryStore(value2 + i * 4, MemoryLoad(value2 + (i - 1 | 0) * 4, 4, "Float32"), 4, "Float32");
              }
              return (Math.imul(FloatToInt32(MemoryLoad(value2, 4, "Float32"), -2147483648, 2147483647), 11) + Math.imul(FloatToInt32(MemoryLoad(value2 + 4, 4, "Float32"), -2147483648, 2147483647), 3) | 0) + FloatToInt32(MemoryLoad(value2 + 2 * 4, 4, "Float32"), -2147483648, 2147483647) | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatReference() => Check(
        """
        public static unsafe int Run(int x)
        {
            float[] a = [(float)x, (float)2, (float)3, (float)(x + 1)];
            fixed (float* p = a)
            {
                ref float item = ref *p;
                item++;
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryReference, MemoryRelease, PinnedReference } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let reference;
            const array = CreateArray(Float32Array, 4, "System.Single", null);
            array[0] = Math.fround(x);
            array[1] = Math.fround(2);
            array[2] = Math.fround(3);
            array[3] = Math.fround(x + 1 | 0);
            const value2 = MemoryMark();
            const value3 = PinnedReference(GetPinnableReference(array));
            try {
              reference = MemoryReference(value3, 4, "Float32");
              const value = reference.get();
              reference.set(Math.fround(Math.fround(value + Math.fround(1))));
              return (Math.imul(FloatToInt32(MemoryLoad(value3, 4, "Float32"), -2147483648, 2147483647), 11) + Math.imul(FloatToInt32(MemoryLoad(value3 + 4, 4, "Float32"), -2147483648, 2147483647), 3) | 0) + FloatToInt32(MemoryLoad(value3 + 2 * 4, 4, "Float32"), -2147483648, 2147483647) | 0;
            } finally {
              MemoryRelease(value2, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatPointerToMember() => Check(
        """
        public static unsafe int Run(int x)
        {
            float[] a = [(float)x, (float)2, (float)3, (float)(x + 1)];
            fixed (float* p = a)
            {
                float* q = p;
                *q = *(q + 1);
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Float32Array, 4, "System.Single", null);
            array[0] = Math.fround(x);
            array[1] = Math.fround(2);
            array[2] = Math.fround(3);
            array[3] = Math.fround(x + 1 | 0);
            const value2 = MemoryMark();
            const value3 = PinnedReference(GetPinnableReference(array));
            try {
              const value = value3;
              MemoryStore(value, MemoryLoad(value + 4, 4, "Float32"), 4, "Float32");
              return (Math.imul(FloatToInt32(MemoryLoad(value3, 4, "Float32"), -2147483648, 2147483647), 11) + Math.imul(FloatToInt32(MemoryLoad(value3 + 4, 4, "Float32"), -2147483648, 2147483647), 3) | 0) + FloatToInt32(MemoryLoad(value3 + 2 * 4, 4, "Float32"), -2147483648, 2147483647) | 0;
            } finally {
              MemoryRelease(value2, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleOffset() => Check(
        """
        public static unsafe int Run(int x)
        {
            double[] a = [(double)x, (double)2, (double)3, (double)(x + 1)];
            fixed (double* p = a)
            {
                *(p + 1) = *p;
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Float64Array, 4, "System.Double", null);
            array[0] = x;
            array[1] = 2;
            array[2] = 3;
            array[3] = x + 1 | 0;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              MemoryStore(value2 + 8, MemoryLoad(value2, 8, "Float64"), 8, "Float64");
              return (Math.imul(FloatToInt32(MemoryLoad(value2, 8, "Float64"), -2147483648, 2147483647), 11) + Math.imul(FloatToInt32(MemoryLoad(value2 + 8, 8, "Float64"), -2147483648, 2147483647), 3) | 0) + FloatToInt32(MemoryLoad(value2 + 2 * 8, 8, "Float64"), -2147483648, 2147483647) | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleAddress() => Check(
        """
        public static unsafe int Run(int x)
        {
            double[] a = [(double)x, (double)2, (double)3, (double)(x + 1)];
            fixed (double* p = a)
            {
                double* q = &p[1];
                *q = p[0];
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Float64Array, 4, "System.Double", null);
            array[0] = x;
            array[1] = 2;
            array[2] = 3;
            array[3] = x + 1 | 0;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              MemoryStore(value2 + 8, MemoryLoad(value2, 8, "Float64"), 8, "Float64");
              return (Math.imul(FloatToInt32(MemoryLoad(value2, 8, "Float64"), -2147483648, 2147483647), 11) + Math.imul(FloatToInt32(MemoryLoad(value2 + 8, 8, "Float64"), -2147483648, 2147483647), 3) | 0) + FloatToInt32(MemoryLoad(value2 + 2 * 8, 8, "Float64"), -2147483648, 2147483647) | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleIncrement() => Check(
        """
        public static unsafe int Run(int x)
        {
            double[] a = [(double)x, (double)2, (double)3, (double)(x + 1)];
            fixed (double* p = a)
            {
                double* q = p;
                *(++q) = *p;
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Float64Array, 4, "System.Double", null);
            array[0] = x;
            array[1] = 2;
            array[2] = 3;
            array[3] = x + 1 | 0;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              MemoryStore(value2 + 8, MemoryLoad(value2, 8, "Float64"), 8, "Float64");
              return (Math.imul(FloatToInt32(MemoryLoad(value2, 8, "Float64"), -2147483648, 2147483647), 11) + Math.imul(FloatToInt32(MemoryLoad(value2 + 8, 8, "Float64"), -2147483648, 2147483647), 3) | 0) + FloatToInt32(MemoryLoad(value2 + 2 * 8, 8, "Float64"), -2147483648, 2147483647) | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleIndex() => Check(
        """
        public static unsafe int Run(int x)
        {
            double[] a = [(double)x, (double)2, (double)3, (double)(x + 1)];
            fixed (double* p = a)
            {
                p[1 + (x & 1)] = p[0];
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Float64Array, 4, "System.Double", null);
            array[0] = x;
            array[1] = 2;
            array[2] = 3;
            array[3] = x + 1 | 0;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              MemoryStore(value2 + (1 + (x & 1) | 0) * 8, MemoryLoad(value2, 8, "Float64"), 8, "Float64");
              return (Math.imul(FloatToInt32(MemoryLoad(value2, 8, "Float64"), -2147483648, 2147483647), 11) + Math.imul(FloatToInt32(MemoryLoad(value2 + 8, 8, "Float64"), -2147483648, 2147483647), 3) | 0) + FloatToInt32(MemoryLoad(value2 + 2 * 8, 8, "Float64"), -2147483648, 2147483647) | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleDifference() => Check(
        """
        public static unsafe int Run(int x)
        {
            double[] a = [(double)x, (double)2, (double)3, (double)(x + 1)];
            fixed (double* p = a)
            {
                double* end = p + 4;
                return (int)(end - p) * x + sizeof(double);
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryMark, MemoryRelease, PinnedReference } from "./bcl/MemoryModule.js";
        import { DivideInt64 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Float64Array, 4, "System.Double", null);
            array[0] = x;
            array[1] = 2;
            array[2] = 3;
            array[3] = x + 1 | 0;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              return Math.imul(DivideInt64(value2 + 4 * 8 - value2, 8) | 0, x) + 8 | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleCopy() => Check(
        """
        public static unsafe int Run(int x)
        {
            double[] a = [(double)x, (double)2, (double)3, (double)(x + 1)];
            fixed (double* p = a)
            {
                for (int i = 3; i > 0; --i)
                    p[i] = p[i - 1];
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Float64Array, 4, "System.Double", null);
            array[0] = x;
            array[1] = 2;
            array[2] = 3;
            array[3] = x + 1 | 0;
            const value = MemoryMark();
            const value2 = PinnedReference(GetPinnableReference(array));
            try {
              for (let i = 3; i > 0; i--) {
                MemoryStore(value2 + i * 8, MemoryLoad(value2 + (i - 1 | 0) * 8, 8, "Float64"), 8, "Float64");
              }
              return (Math.imul(FloatToInt32(MemoryLoad(value2, 8, "Float64"), -2147483648, 2147483647), 11) + Math.imul(FloatToInt32(MemoryLoad(value2 + 8, 8, "Float64"), -2147483648, 2147483647), 3) | 0) + FloatToInt32(MemoryLoad(value2 + 2 * 8, 8, "Float64"), -2147483648, 2147483647) | 0;
            } finally {
              MemoryRelease(value, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleReference() => Check(
        """
        public static unsafe int Run(int x)
        {
            double[] a = [(double)x, (double)2, (double)3, (double)(x + 1)];
            fixed (double* p = a)
            {
                ref double item = ref *p;
                item++;
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryReference, MemoryRelease, PinnedReference } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let reference;
            const array = CreateArray(Float64Array, 4, "System.Double", null);
            array[0] = x;
            array[1] = 2;
            array[2] = 3;
            array[3] = x + 1 | 0;
            const value2 = MemoryMark();
            const value3 = PinnedReference(GetPinnableReference(array));
            try {
              reference = MemoryReference(value3, 8, "Float64");
              const value = reference.get();
              reference.set(value + 1);
              return (Math.imul(FloatToInt32(MemoryLoad(value3, 8, "Float64"), -2147483648, 2147483647), 11) + Math.imul(FloatToInt32(MemoryLoad(value3 + 8, 8, "Float64"), -2147483648, 2147483647), 3) | 0) + FloatToInt32(MemoryLoad(value3 + 2 * 8, 8, "Float64"), -2147483648, 2147483647) | 0;
            } finally {
              MemoryRelease(value2, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoublePointerToMember() => Check(
        """
        public static unsafe int Run(int x)
        {
            double[] a = [(double)x, (double)2, (double)3, (double)(x + 1)];
            fixed (double* p = a)
            {
                double* q = p;
                *q = *(q + 1);
                return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetPinnableReference, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore, PinnedReference } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const array = CreateArray(Float64Array, 4, "System.Double", null);
            array[0] = x;
            array[1] = 2;
            array[2] = 3;
            array[3] = x + 1 | 0;
            const value2 = MemoryMark();
            const value3 = PinnedReference(GetPinnableReference(array));
            try {
              const value = value3;
              MemoryStore(value, MemoryLoad(value + 8, 8, "Float64"), 8, "Float64");
              return (Math.imul(FloatToInt32(MemoryLoad(value3, 8, "Float64"), -2147483648, 2147483647), 11) + Math.imul(FloatToInt32(MemoryLoad(value3 + 8, 8, "Float64"), -2147483648, 2147483647), 3) | 0) + FloatToInt32(MemoryLoad(value3 + 2 * 8, 8, "Float64"), -2147483648, 2147483647) | 0;
            } finally {
              MemoryRelease(value2, true);
            }
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);
}
