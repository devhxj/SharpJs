using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class StackPointerTests : SyntaxTest
{
    [Fact]
    public Task SbyteOffset() => Check(
        """
        public static unsafe int Run(int x)
        {
            sbyte* p = stackalloc sbyte[]
            {
                (sbyte)x,
                (sbyte)2,
                (sbyte)3,
                (sbyte)(x + 1)
            };
            *(p + 1) = *p;
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(4);
            MemoryStore(value2, x << 24 >> 24, 1, "Int8");
            MemoryStore(value2 + 1, 2, 1, "Int8");
            MemoryStore(value2 + 2, 3, 1, "Int8");
            MemoryStore(value2 + 3, (x + 1 | 0) << 24 >> 24, 1, "Int8");
            const value = value2;
            MemoryStore(value + 1, MemoryLoad(value, 1, "Int8"), 1, "Int8");
            return (Math.imul(MemoryLoad(value, 1, "Int8"), 11) + Math.imul(MemoryLoad(value + 1, 1, "Int8"), 3) | 0) + MemoryLoad(value + 2, 1, "Int8") | 0;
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
            sbyte* p = stackalloc sbyte[]
            {
                (sbyte)x,
                (sbyte)2,
                (sbyte)3,
                (sbyte)(x + 1)
            };
            sbyte* q = &p[1];
            *q = p[0];
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(4);
            MemoryStore(value2, x << 24 >> 24, 1, "Int8");
            MemoryStore(value2 + 1, 2, 1, "Int8");
            MemoryStore(value2 + 2, 3, 1, "Int8");
            MemoryStore(value2 + 3, (x + 1 | 0) << 24 >> 24, 1, "Int8");
            const value = value2;
            MemoryStore(value + 1, MemoryLoad(value, 1, "Int8"), 1, "Int8");
            return (Math.imul(MemoryLoad(value, 1, "Int8"), 11) + Math.imul(MemoryLoad(value + 1, 1, "Int8"), 3) | 0) + MemoryLoad(value + 2, 1, "Int8") | 0;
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
            sbyte* p = stackalloc sbyte[]
            {
                (sbyte)x,
                (sbyte)2,
                (sbyte)3,
                (sbyte)(x + 1)
            };
            sbyte* q = p;
            *(++q) = *p;
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(4);
            MemoryStore(value2, x << 24 >> 24, 1, "Int8");
            MemoryStore(value2 + 1, 2, 1, "Int8");
            MemoryStore(value2 + 2, 3, 1, "Int8");
            MemoryStore(value2 + 3, (x + 1 | 0) << 24 >> 24, 1, "Int8");
            const value = value2;
            MemoryStore(value + 1, MemoryLoad(value, 1, "Int8"), 1, "Int8");
            return (Math.imul(MemoryLoad(value, 1, "Int8"), 11) + Math.imul(MemoryLoad(value + 1, 1, "Int8"), 3) | 0) + MemoryLoad(value + 2, 1, "Int8") | 0;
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
            sbyte* p = stackalloc sbyte[]
            {
                (sbyte)x,
                (sbyte)2,
                (sbyte)3,
                (sbyte)(x + 1)
            };
            p[1 + (x & 1)] = p[0];
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(4);
            MemoryStore(value2, x << 24 >> 24, 1, "Int8");
            MemoryStore(value2 + 1, 2, 1, "Int8");
            MemoryStore(value2 + 2, 3, 1, "Int8");
            MemoryStore(value2 + 3, (x + 1 | 0) << 24 >> 24, 1, "Int8");
            const value = value2;
            MemoryStore(value + (1 + (x & 1) | 0), MemoryLoad(value, 1, "Int8"), 1, "Int8");
            return (Math.imul(MemoryLoad(value, 1, "Int8"), 11) + Math.imul(MemoryLoad(value + 1, 1, "Int8"), 3) | 0) + MemoryLoad(value + 2, 1, "Int8") | 0;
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
            sbyte* p = stackalloc sbyte[]
            {
                (sbyte)x,
                (sbyte)2,
                (sbyte)3,
                (sbyte)(x + 1)
            };
            sbyte* end = p + 4;
            return (int)(end - p) * x + sizeof(sbyte);
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";
        import { DivideInt64 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(4);
            MemoryStore(value2, x << 24 >> 24, 1, "Int8");
            MemoryStore(value2 + 1, 2, 1, "Int8");
            MemoryStore(value2 + 2, 3, 1, "Int8");
            MemoryStore(value2 + 3, (x + 1 | 0) << 24 >> 24, 1, "Int8");
            const value = value2;
            return Math.imul(DivideInt64(value + 4 - value, 1) | 0, x) + 1 | 0;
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
            sbyte* p = stackalloc sbyte[]
            {
                (sbyte)x,
                (sbyte)2,
                (sbyte)3,
                (sbyte)(x + 1)
            };
            for (int i = 3; i > 0; --i)
                p[i] = p[i - 1];
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(4);
            MemoryStore(value2, x << 24 >> 24, 1, "Int8");
            MemoryStore(value2 + 1, 2, 1, "Int8");
            MemoryStore(value2 + 2, 3, 1, "Int8");
            MemoryStore(value2 + 3, (x + 1 | 0) << 24 >> 24, 1, "Int8");
            const value = value2;
            for (let i = 3; i > 0; i--) {
              MemoryStore(value + i, MemoryLoad(value + (i - 1 | 0), 1, "Int8"), 1, "Int8");
            }
            return (Math.imul(MemoryLoad(value, 1, "Int8"), 11) + Math.imul(MemoryLoad(value + 1, 1, "Int8"), 3) | 0) + MemoryLoad(value + 2, 1, "Int8") | 0;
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
            sbyte* p = stackalloc sbyte[]
            {
                (sbyte)x,
                (sbyte)2,
                (sbyte)3,
                (sbyte)(x + 1)
            };
            ref sbyte item = ref *p;
            item++;
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryReference, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let reference;
            const value3 = LocAlloc(4);
            MemoryStore(value3, x << 24 >> 24, 1, "Int8");
            MemoryStore(value3 + 1, 2, 1, "Int8");
            MemoryStore(value3 + 2, 3, 1, "Int8");
            MemoryStore(value3 + 3, (x + 1 | 0) << 24 >> 24, 1, "Int8");
            const value = value3;
            reference = MemoryReference(value, 1, "Int8");
            const value2 = reference.get();
            reference.set((value2 + 1 | 0) << 24 >> 24);
            return (Math.imul(MemoryLoad(value, 1, "Int8"), 11) + Math.imul(MemoryLoad(value + 1, 1, "Int8"), 3) | 0) + MemoryLoad(value + 2, 1, "Int8") | 0;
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
            sbyte* p = stackalloc sbyte[]
            {
                (sbyte)x,
                (sbyte)2,
                (sbyte)3,
                (sbyte)(x + 1)
            };
            sbyte* q = p;
            *q = *(q + 1);
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(4);
            MemoryStore(value3, x << 24 >> 24, 1, "Int8");
            MemoryStore(value3 + 1, 2, 1, "Int8");
            MemoryStore(value3 + 2, 3, 1, "Int8");
            MemoryStore(value3 + 3, (x + 1 | 0) << 24 >> 24, 1, "Int8");
            const value = value3;
            const value2 = value;
            MemoryStore(value2, MemoryLoad(value2 + 1, 1, "Int8"), 1, "Int8");
            return (Math.imul(MemoryLoad(value, 1, "Int8"), 11) + Math.imul(MemoryLoad(value + 1, 1, "Int8"), 3) | 0) + MemoryLoad(value + 2, 1, "Int8") | 0;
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
            byte* p = stackalloc byte[]
            {
                (byte)x,
                (byte)2,
                (byte)3,
                (byte)(x + 1)
            };
            *(p + 1) = *p;
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(4);
            MemoryStore(value2, x & 255, 1, "Int8");
            MemoryStore(value2 + 1, 2, 1, "Int8");
            MemoryStore(value2 + 2, 3, 1, "Int8");
            MemoryStore(value2 + 3, (x + 1 | 0) & 255, 1, "Int8");
            const value = value2;
            MemoryStore(value + 1, MemoryLoad(value, 1, "Uint8"), 1, "Int8");
            return (Math.imul(MemoryLoad(value, 1, "Uint8"), 11) + Math.imul(MemoryLoad(value + 1, 1, "Uint8"), 3) | 0) + MemoryLoad(value + 2, 1, "Uint8") | 0;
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
            byte* p = stackalloc byte[]
            {
                (byte)x,
                (byte)2,
                (byte)3,
                (byte)(x + 1)
            };
            byte* q = &p[1];
            *q = p[0];
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(4);
            MemoryStore(value2, x & 255, 1, "Int8");
            MemoryStore(value2 + 1, 2, 1, "Int8");
            MemoryStore(value2 + 2, 3, 1, "Int8");
            MemoryStore(value2 + 3, (x + 1 | 0) & 255, 1, "Int8");
            const value = value2;
            MemoryStore(value + 1, MemoryLoad(value, 1, "Uint8"), 1, "Int8");
            return (Math.imul(MemoryLoad(value, 1, "Uint8"), 11) + Math.imul(MemoryLoad(value + 1, 1, "Uint8"), 3) | 0) + MemoryLoad(value + 2, 1, "Uint8") | 0;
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
            byte* p = stackalloc byte[]
            {
                (byte)x,
                (byte)2,
                (byte)3,
                (byte)(x + 1)
            };
            byte* q = p;
            *(++q) = *p;
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(4);
            MemoryStore(value2, x & 255, 1, "Int8");
            MemoryStore(value2 + 1, 2, 1, "Int8");
            MemoryStore(value2 + 2, 3, 1, "Int8");
            MemoryStore(value2 + 3, (x + 1 | 0) & 255, 1, "Int8");
            const value = value2;
            MemoryStore(value + 1, MemoryLoad(value, 1, "Uint8"), 1, "Int8");
            return (Math.imul(MemoryLoad(value, 1, "Uint8"), 11) + Math.imul(MemoryLoad(value + 1, 1, "Uint8"), 3) | 0) + MemoryLoad(value + 2, 1, "Uint8") | 0;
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
            byte* p = stackalloc byte[]
            {
                (byte)x,
                (byte)2,
                (byte)3,
                (byte)(x + 1)
            };
            p[1 + (x & 1)] = p[0];
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(4);
            MemoryStore(value2, x & 255, 1, "Int8");
            MemoryStore(value2 + 1, 2, 1, "Int8");
            MemoryStore(value2 + 2, 3, 1, "Int8");
            MemoryStore(value2 + 3, (x + 1 | 0) & 255, 1, "Int8");
            const value = value2;
            MemoryStore(value + (1 + (x & 1) | 0), MemoryLoad(value, 1, "Uint8"), 1, "Int8");
            return (Math.imul(MemoryLoad(value, 1, "Uint8"), 11) + Math.imul(MemoryLoad(value + 1, 1, "Uint8"), 3) | 0) + MemoryLoad(value + 2, 1, "Uint8") | 0;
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
            byte* p = stackalloc byte[]
            {
                (byte)x,
                (byte)2,
                (byte)3,
                (byte)(x + 1)
            };
            byte* end = p + 4;
            return (int)(end - p) * x + sizeof(byte);
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";
        import { DivideInt64 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(4);
            MemoryStore(value2, x & 255, 1, "Int8");
            MemoryStore(value2 + 1, 2, 1, "Int8");
            MemoryStore(value2 + 2, 3, 1, "Int8");
            MemoryStore(value2 + 3, (x + 1 | 0) & 255, 1, "Int8");
            const value = value2;
            return Math.imul(DivideInt64(value + 4 - value, 1) | 0, x) + 1 | 0;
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
            byte* p = stackalloc byte[]
            {
                (byte)x,
                (byte)2,
                (byte)3,
                (byte)(x + 1)
            };
            for (int i = 3; i > 0; --i)
                p[i] = p[i - 1];
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(4);
            MemoryStore(value2, x & 255, 1, "Int8");
            MemoryStore(value2 + 1, 2, 1, "Int8");
            MemoryStore(value2 + 2, 3, 1, "Int8");
            MemoryStore(value2 + 3, (x + 1 | 0) & 255, 1, "Int8");
            const value = value2;
            for (let i = 3; i > 0; i--) {
              MemoryStore(value + i, MemoryLoad(value + (i - 1 | 0), 1, "Uint8"), 1, "Int8");
            }
            return (Math.imul(MemoryLoad(value, 1, "Uint8"), 11) + Math.imul(MemoryLoad(value + 1, 1, "Uint8"), 3) | 0) + MemoryLoad(value + 2, 1, "Uint8") | 0;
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
            byte* p = stackalloc byte[]
            {
                (byte)x,
                (byte)2,
                (byte)3,
                (byte)(x + 1)
            };
            ref byte item = ref *p;
            item++;
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryReference, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let reference;
            const value3 = LocAlloc(4);
            MemoryStore(value3, x & 255, 1, "Int8");
            MemoryStore(value3 + 1, 2, 1, "Int8");
            MemoryStore(value3 + 2, 3, 1, "Int8");
            MemoryStore(value3 + 3, (x + 1 | 0) & 255, 1, "Int8");
            const value = value3;
            reference = MemoryReference(value, 1, "Uint8");
            const value2 = reference.get();
            reference.set((value2 + 1 | 0) & 255);
            return (Math.imul(MemoryLoad(value, 1, "Uint8"), 11) + Math.imul(MemoryLoad(value + 1, 1, "Uint8"), 3) | 0) + MemoryLoad(value + 2, 1, "Uint8") | 0;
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
            byte* p = stackalloc byte[]
            {
                (byte)x,
                (byte)2,
                (byte)3,
                (byte)(x + 1)
            };
            byte* q = p;
            *q = *(q + 1);
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(4);
            MemoryStore(value3, x & 255, 1, "Int8");
            MemoryStore(value3 + 1, 2, 1, "Int8");
            MemoryStore(value3 + 2, 3, 1, "Int8");
            MemoryStore(value3 + 3, (x + 1 | 0) & 255, 1, "Int8");
            const value = value3;
            const value2 = value;
            MemoryStore(value2, MemoryLoad(value2 + 1, 1, "Uint8"), 1, "Int8");
            return (Math.imul(MemoryLoad(value, 1, "Uint8"), 11) + Math.imul(MemoryLoad(value + 1, 1, "Uint8"), 3) | 0) + MemoryLoad(value + 2, 1, "Uint8") | 0;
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
            short* p = stackalloc short[]
            {
                (short)x,
                (short)2,
                (short)3,
                (short)(x + 1)
            };
            *(p + 1) = *p;
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(8);
            MemoryStore(value2, x << 16 >> 16, 2, "Int16");
            MemoryStore(value2 + 2, 2, 2, "Int16");
            MemoryStore(value2 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value2 + 3 * 2, (x + 1 | 0) << 16 >> 16, 2, "Int16");
            const value = value2;
            MemoryStore(value + 2, MemoryLoad(value, 2, "Int16"), 2, "Int16");
            return (Math.imul(MemoryLoad(value, 2, "Int16"), 11) + Math.imul(MemoryLoad(value + 2, 2, "Int16"), 3) | 0) + MemoryLoad(value + 2 * 2, 2, "Int16") | 0;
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
            short* p = stackalloc short[]
            {
                (short)x,
                (short)2,
                (short)3,
                (short)(x + 1)
            };
            short* q = &p[1];
            *q = p[0];
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(8);
            MemoryStore(value2, x << 16 >> 16, 2, "Int16");
            MemoryStore(value2 + 2, 2, 2, "Int16");
            MemoryStore(value2 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value2 + 3 * 2, (x + 1 | 0) << 16 >> 16, 2, "Int16");
            const value = value2;
            MemoryStore(value + 2, MemoryLoad(value, 2, "Int16"), 2, "Int16");
            return (Math.imul(MemoryLoad(value, 2, "Int16"), 11) + Math.imul(MemoryLoad(value + 2, 2, "Int16"), 3) | 0) + MemoryLoad(value + 2 * 2, 2, "Int16") | 0;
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
            short* p = stackalloc short[]
            {
                (short)x,
                (short)2,
                (short)3,
                (short)(x + 1)
            };
            short* q = p;
            *(++q) = *p;
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(8);
            MemoryStore(value2, x << 16 >> 16, 2, "Int16");
            MemoryStore(value2 + 2, 2, 2, "Int16");
            MemoryStore(value2 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value2 + 3 * 2, (x + 1 | 0) << 16 >> 16, 2, "Int16");
            const value = value2;
            MemoryStore(value + 2, MemoryLoad(value, 2, "Int16"), 2, "Int16");
            return (Math.imul(MemoryLoad(value, 2, "Int16"), 11) + Math.imul(MemoryLoad(value + 2, 2, "Int16"), 3) | 0) + MemoryLoad(value + 2 * 2, 2, "Int16") | 0;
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
            short* p = stackalloc short[]
            {
                (short)x,
                (short)2,
                (short)3,
                (short)(x + 1)
            };
            p[1 + (x & 1)] = p[0];
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(8);
            MemoryStore(value2, x << 16 >> 16, 2, "Int16");
            MemoryStore(value2 + 2, 2, 2, "Int16");
            MemoryStore(value2 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value2 + 3 * 2, (x + 1 | 0) << 16 >> 16, 2, "Int16");
            const value = value2;
            MemoryStore(value + (1 + (x & 1) | 0) * 2, MemoryLoad(value, 2, "Int16"), 2, "Int16");
            return (Math.imul(MemoryLoad(value, 2, "Int16"), 11) + Math.imul(MemoryLoad(value + 2, 2, "Int16"), 3) | 0) + MemoryLoad(value + 2 * 2, 2, "Int16") | 0;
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
            short* p = stackalloc short[]
            {
                (short)x,
                (short)2,
                (short)3,
                (short)(x + 1)
            };
            short* end = p + 4;
            return (int)(end - p) * x + sizeof(short);
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";
        import { DivideInt64 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(8);
            MemoryStore(value2, x << 16 >> 16, 2, "Int16");
            MemoryStore(value2 + 2, 2, 2, "Int16");
            MemoryStore(value2 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value2 + 3 * 2, (x + 1 | 0) << 16 >> 16, 2, "Int16");
            const value = value2;
            return Math.imul(DivideInt64(value + 4 * 2 - value, 2) | 0, x) + 2 | 0;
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
            short* p = stackalloc short[]
            {
                (short)x,
                (short)2,
                (short)3,
                (short)(x + 1)
            };
            for (int i = 3; i > 0; --i)
                p[i] = p[i - 1];
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(8);
            MemoryStore(value2, x << 16 >> 16, 2, "Int16");
            MemoryStore(value2 + 2, 2, 2, "Int16");
            MemoryStore(value2 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value2 + 3 * 2, (x + 1 | 0) << 16 >> 16, 2, "Int16");
            const value = value2;
            for (let i = 3; i > 0; i--) {
              MemoryStore(value + i * 2, MemoryLoad(value + (i - 1 | 0) * 2, 2, "Int16"), 2, "Int16");
            }
            return (Math.imul(MemoryLoad(value, 2, "Int16"), 11) + Math.imul(MemoryLoad(value + 2, 2, "Int16"), 3) | 0) + MemoryLoad(value + 2 * 2, 2, "Int16") | 0;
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
            short* p = stackalloc short[]
            {
                (short)x,
                (short)2,
                (short)3,
                (short)(x + 1)
            };
            ref short item = ref *p;
            item++;
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryReference, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let reference;
            const value3 = LocAlloc(8);
            MemoryStore(value3, x << 16 >> 16, 2, "Int16");
            MemoryStore(value3 + 2, 2, 2, "Int16");
            MemoryStore(value3 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value3 + 3 * 2, (x + 1 | 0) << 16 >> 16, 2, "Int16");
            const value = value3;
            reference = MemoryReference(value, 2, "Int16");
            const value2 = reference.get();
            reference.set((value2 + 1 | 0) << 16 >> 16);
            return (Math.imul(MemoryLoad(value, 2, "Int16"), 11) + Math.imul(MemoryLoad(value + 2, 2, "Int16"), 3) | 0) + MemoryLoad(value + 2 * 2, 2, "Int16") | 0;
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
            short* p = stackalloc short[]
            {
                (short)x,
                (short)2,
                (short)3,
                (short)(x + 1)
            };
            short* q = p;
            *q = *(q + 1);
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(8);
            MemoryStore(value3, x << 16 >> 16, 2, "Int16");
            MemoryStore(value3 + 2, 2, 2, "Int16");
            MemoryStore(value3 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value3 + 3 * 2, (x + 1 | 0) << 16 >> 16, 2, "Int16");
            const value = value3;
            const value2 = value;
            MemoryStore(value2, MemoryLoad(value2 + 2, 2, "Int16"), 2, "Int16");
            return (Math.imul(MemoryLoad(value, 2, "Int16"), 11) + Math.imul(MemoryLoad(value + 2, 2, "Int16"), 3) | 0) + MemoryLoad(value + 2 * 2, 2, "Int16") | 0;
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
            ushort* p = stackalloc ushort[]
            {
                (ushort)x,
                (ushort)2,
                (ushort)3,
                (ushort)(x + 1)
            };
            *(p + 1) = *p;
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(8);
            MemoryStore(value2, x & 65535, 2, "Int16");
            MemoryStore(value2 + 2, 2, 2, "Int16");
            MemoryStore(value2 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value2 + 3 * 2, (x + 1 | 0) & 65535, 2, "Int16");
            const value = value2;
            MemoryStore(value + 2, MemoryLoad(value, 2, "Uint16"), 2, "Int16");
            return (Math.imul(MemoryLoad(value, 2, "Uint16"), 11) + Math.imul(MemoryLoad(value + 2, 2, "Uint16"), 3) | 0) + MemoryLoad(value + 2 * 2, 2, "Uint16") | 0;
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
            ushort* p = stackalloc ushort[]
            {
                (ushort)x,
                (ushort)2,
                (ushort)3,
                (ushort)(x + 1)
            };
            ushort* q = &p[1];
            *q = p[0];
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(8);
            MemoryStore(value2, x & 65535, 2, "Int16");
            MemoryStore(value2 + 2, 2, 2, "Int16");
            MemoryStore(value2 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value2 + 3 * 2, (x + 1 | 0) & 65535, 2, "Int16");
            const value = value2;
            MemoryStore(value + 2, MemoryLoad(value, 2, "Uint16"), 2, "Int16");
            return (Math.imul(MemoryLoad(value, 2, "Uint16"), 11) + Math.imul(MemoryLoad(value + 2, 2, "Uint16"), 3) | 0) + MemoryLoad(value + 2 * 2, 2, "Uint16") | 0;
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
            ushort* p = stackalloc ushort[]
            {
                (ushort)x,
                (ushort)2,
                (ushort)3,
                (ushort)(x + 1)
            };
            ushort* q = p;
            *(++q) = *p;
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(8);
            MemoryStore(value2, x & 65535, 2, "Int16");
            MemoryStore(value2 + 2, 2, 2, "Int16");
            MemoryStore(value2 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value2 + 3 * 2, (x + 1 | 0) & 65535, 2, "Int16");
            const value = value2;
            MemoryStore(value + 2, MemoryLoad(value, 2, "Uint16"), 2, "Int16");
            return (Math.imul(MemoryLoad(value, 2, "Uint16"), 11) + Math.imul(MemoryLoad(value + 2, 2, "Uint16"), 3) | 0) + MemoryLoad(value + 2 * 2, 2, "Uint16") | 0;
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
            ushort* p = stackalloc ushort[]
            {
                (ushort)x,
                (ushort)2,
                (ushort)3,
                (ushort)(x + 1)
            };
            p[1 + (x & 1)] = p[0];
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(8);
            MemoryStore(value2, x & 65535, 2, "Int16");
            MemoryStore(value2 + 2, 2, 2, "Int16");
            MemoryStore(value2 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value2 + 3 * 2, (x + 1 | 0) & 65535, 2, "Int16");
            const value = value2;
            MemoryStore(value + (1 + (x & 1) | 0) * 2, MemoryLoad(value, 2, "Uint16"), 2, "Int16");
            return (Math.imul(MemoryLoad(value, 2, "Uint16"), 11) + Math.imul(MemoryLoad(value + 2, 2, "Uint16"), 3) | 0) + MemoryLoad(value + 2 * 2, 2, "Uint16") | 0;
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
            ushort* p = stackalloc ushort[]
            {
                (ushort)x,
                (ushort)2,
                (ushort)3,
                (ushort)(x + 1)
            };
            ushort* end = p + 4;
            return (int)(end - p) * x + sizeof(ushort);
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";
        import { DivideInt64 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(8);
            MemoryStore(value2, x & 65535, 2, "Int16");
            MemoryStore(value2 + 2, 2, 2, "Int16");
            MemoryStore(value2 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value2 + 3 * 2, (x + 1 | 0) & 65535, 2, "Int16");
            const value = value2;
            return Math.imul(DivideInt64(value + 4 * 2 - value, 2) | 0, x) + 2 | 0;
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
            ushort* p = stackalloc ushort[]
            {
                (ushort)x,
                (ushort)2,
                (ushort)3,
                (ushort)(x + 1)
            };
            for (int i = 3; i > 0; --i)
                p[i] = p[i - 1];
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(8);
            MemoryStore(value2, x & 65535, 2, "Int16");
            MemoryStore(value2 + 2, 2, 2, "Int16");
            MemoryStore(value2 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value2 + 3 * 2, (x + 1 | 0) & 65535, 2, "Int16");
            const value = value2;
            for (let i = 3; i > 0; i--) {
              MemoryStore(value + i * 2, MemoryLoad(value + (i - 1 | 0) * 2, 2, "Uint16"), 2, "Int16");
            }
            return (Math.imul(MemoryLoad(value, 2, "Uint16"), 11) + Math.imul(MemoryLoad(value + 2, 2, "Uint16"), 3) | 0) + MemoryLoad(value + 2 * 2, 2, "Uint16") | 0;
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
            ushort* p = stackalloc ushort[]
            {
                (ushort)x,
                (ushort)2,
                (ushort)3,
                (ushort)(x + 1)
            };
            ref ushort item = ref *p;
            item++;
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryReference, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let reference;
            const value3 = LocAlloc(8);
            MemoryStore(value3, x & 65535, 2, "Int16");
            MemoryStore(value3 + 2, 2, 2, "Int16");
            MemoryStore(value3 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value3 + 3 * 2, (x + 1 | 0) & 65535, 2, "Int16");
            const value = value3;
            reference = MemoryReference(value, 2, "Uint16");
            const value2 = reference.get();
            reference.set((value2 + 1 | 0) & 65535);
            return (Math.imul(MemoryLoad(value, 2, "Uint16"), 11) + Math.imul(MemoryLoad(value + 2, 2, "Uint16"), 3) | 0) + MemoryLoad(value + 2 * 2, 2, "Uint16") | 0;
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
            ushort* p = stackalloc ushort[]
            {
                (ushort)x,
                (ushort)2,
                (ushort)3,
                (ushort)(x + 1)
            };
            ushort* q = p;
            *q = *(q + 1);
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(8);
            MemoryStore(value3, x & 65535, 2, "Int16");
            MemoryStore(value3 + 2, 2, 2, "Int16");
            MemoryStore(value3 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value3 + 3 * 2, (x + 1 | 0) & 65535, 2, "Int16");
            const value = value3;
            const value2 = value;
            MemoryStore(value2, MemoryLoad(value2 + 2, 2, "Uint16"), 2, "Int16");
            return (Math.imul(MemoryLoad(value, 2, "Uint16"), 11) + Math.imul(MemoryLoad(value + 2, 2, "Uint16"), 3) | 0) + MemoryLoad(value + 2 * 2, 2, "Uint16") | 0;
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
            char* p = stackalloc char[]
            {
                (char)x,
                (char)2,
                (char)3,
                (char)(x + 1)
            };
            *(p + 1) = *p;
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(8);
            MemoryStore(value2, x & 65535, 2, "Int16");
            MemoryStore(value2 + 2, 2, 2, "Int16");
            MemoryStore(value2 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value2 + 3 * 2, (x + 1 | 0) & 65535, 2, "Int16");
            const value = value2;
            MemoryStore(value + 2, MemoryLoad(value, 2, "Uint16"), 2, "Int16");
            return (Math.imul(MemoryLoad(value, 2, "Uint16"), 11) + Math.imul(MemoryLoad(value + 2, 2, "Uint16"), 3) | 0) + MemoryLoad(value + 2 * 2, 2, "Uint16") | 0;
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
            char* p = stackalloc char[]
            {
                (char)x,
                (char)2,
                (char)3,
                (char)(x + 1)
            };
            char* q = &p[1];
            *q = p[0];
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(8);
            MemoryStore(value2, x & 65535, 2, "Int16");
            MemoryStore(value2 + 2, 2, 2, "Int16");
            MemoryStore(value2 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value2 + 3 * 2, (x + 1 | 0) & 65535, 2, "Int16");
            const value = value2;
            MemoryStore(value + 2, MemoryLoad(value, 2, "Uint16"), 2, "Int16");
            return (Math.imul(MemoryLoad(value, 2, "Uint16"), 11) + Math.imul(MemoryLoad(value + 2, 2, "Uint16"), 3) | 0) + MemoryLoad(value + 2 * 2, 2, "Uint16") | 0;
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
            char* p = stackalloc char[]
            {
                (char)x,
                (char)2,
                (char)3,
                (char)(x + 1)
            };
            char* q = p;
            *(++q) = *p;
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(8);
            MemoryStore(value2, x & 65535, 2, "Int16");
            MemoryStore(value2 + 2, 2, 2, "Int16");
            MemoryStore(value2 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value2 + 3 * 2, (x + 1 | 0) & 65535, 2, "Int16");
            const value = value2;
            MemoryStore(value + 2, MemoryLoad(value, 2, "Uint16"), 2, "Int16");
            return (Math.imul(MemoryLoad(value, 2, "Uint16"), 11) + Math.imul(MemoryLoad(value + 2, 2, "Uint16"), 3) | 0) + MemoryLoad(value + 2 * 2, 2, "Uint16") | 0;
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
            char* p = stackalloc char[]
            {
                (char)x,
                (char)2,
                (char)3,
                (char)(x + 1)
            };
            p[1 + (x & 1)] = p[0];
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(8);
            MemoryStore(value2, x & 65535, 2, "Int16");
            MemoryStore(value2 + 2, 2, 2, "Int16");
            MemoryStore(value2 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value2 + 3 * 2, (x + 1 | 0) & 65535, 2, "Int16");
            const value = value2;
            MemoryStore(value + (1 + (x & 1) | 0) * 2, MemoryLoad(value, 2, "Uint16"), 2, "Int16");
            return (Math.imul(MemoryLoad(value, 2, "Uint16"), 11) + Math.imul(MemoryLoad(value + 2, 2, "Uint16"), 3) | 0) + MemoryLoad(value + 2 * 2, 2, "Uint16") | 0;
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
            char* p = stackalloc char[]
            {
                (char)x,
                (char)2,
                (char)3,
                (char)(x + 1)
            };
            char* end = p + 4;
            return (int)(end - p) * x + sizeof(char);
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";
        import { DivideInt64 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(8);
            MemoryStore(value2, x & 65535, 2, "Int16");
            MemoryStore(value2 + 2, 2, 2, "Int16");
            MemoryStore(value2 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value2 + 3 * 2, (x + 1 | 0) & 65535, 2, "Int16");
            const value = value2;
            return Math.imul(DivideInt64(value + 4 * 2 - value, 2) | 0, x) + 2 | 0;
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
            char* p = stackalloc char[]
            {
                (char)x,
                (char)2,
                (char)3,
                (char)(x + 1)
            };
            for (int i = 3; i > 0; --i)
                p[i] = p[i - 1];
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(8);
            MemoryStore(value2, x & 65535, 2, "Int16");
            MemoryStore(value2 + 2, 2, 2, "Int16");
            MemoryStore(value2 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value2 + 3 * 2, (x + 1 | 0) & 65535, 2, "Int16");
            const value = value2;
            for (let i = 3; i > 0; i--) {
              MemoryStore(value + i * 2, MemoryLoad(value + (i - 1 | 0) * 2, 2, "Uint16"), 2, "Int16");
            }
            return (Math.imul(MemoryLoad(value, 2, "Uint16"), 11) + Math.imul(MemoryLoad(value + 2, 2, "Uint16"), 3) | 0) + MemoryLoad(value + 2 * 2, 2, "Uint16") | 0;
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
            char* p = stackalloc char[]
            {
                (char)x,
                (char)2,
                (char)3,
                (char)(x + 1)
            };
            ref char item = ref *p;
            item++;
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryReference, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let reference;
            const value3 = LocAlloc(8);
            MemoryStore(value3, x & 65535, 2, "Int16");
            MemoryStore(value3 + 2, 2, 2, "Int16");
            MemoryStore(value3 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value3 + 3 * 2, (x + 1 | 0) & 65535, 2, "Int16");
            const value = value3;
            reference = MemoryReference(value, 2, "Uint16");
            const value2 = reference.get();
            reference.set((value2 + 1 | 0) & 65535);
            return (Math.imul(MemoryLoad(value, 2, "Uint16"), 11) + Math.imul(MemoryLoad(value + 2, 2, "Uint16"), 3) | 0) + MemoryLoad(value + 2 * 2, 2, "Uint16") | 0;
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
            char* p = stackalloc char[]
            {
                (char)x,
                (char)2,
                (char)3,
                (char)(x + 1)
            };
            char* q = p;
            *q = *(q + 1);
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(8);
            MemoryStore(value3, x & 65535, 2, "Int16");
            MemoryStore(value3 + 2, 2, 2, "Int16");
            MemoryStore(value3 + 2 * 2, 3, 2, "Int16");
            MemoryStore(value3 + 3 * 2, (x + 1 | 0) & 65535, 2, "Int16");
            const value = value3;
            const value2 = value;
            MemoryStore(value2, MemoryLoad(value2 + 2, 2, "Uint16"), 2, "Int16");
            return (Math.imul(MemoryLoad(value, 2, "Uint16"), 11) + Math.imul(MemoryLoad(value + 2, 2, "Uint16"), 3) | 0) + MemoryLoad(value + 2 * 2, 2, "Uint16") | 0;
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
            int* p = stackalloc int[]
            {
                (int)x,
                (int)2,
                (int)3,
                (int)(x + 1)
            };
            *(p + 1) = *p;
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(16);
            MemoryStore(value2, x, 4, "Int32");
            MemoryStore(value2 + 4, 2, 4, "Int32");
            MemoryStore(value2 + 2 * 4, 3, 4, "Int32");
            MemoryStore(value2 + 3 * 4, x + 1 | 0, 4, "Int32");
            const value = value2;
            MemoryStore(value + 4, MemoryLoad(value, 4, "Int32"), 4, "Int32");
            return (Math.imul(MemoryLoad(value, 4, "Int32"), 11) + Math.imul(MemoryLoad(value + 4, 4, "Int32"), 3) | 0) + MemoryLoad(value + 2 * 4, 4, "Int32") | 0;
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
            int* p = stackalloc int[]
            {
                (int)x,
                (int)2,
                (int)3,
                (int)(x + 1)
            };
            int* q = &p[1];
            *q = p[0];
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(16);
            MemoryStore(value2, x, 4, "Int32");
            MemoryStore(value2 + 4, 2, 4, "Int32");
            MemoryStore(value2 + 2 * 4, 3, 4, "Int32");
            MemoryStore(value2 + 3 * 4, x + 1 | 0, 4, "Int32");
            const value = value2;
            MemoryStore(value + 4, MemoryLoad(value, 4, "Int32"), 4, "Int32");
            return (Math.imul(MemoryLoad(value, 4, "Int32"), 11) + Math.imul(MemoryLoad(value + 4, 4, "Int32"), 3) | 0) + MemoryLoad(value + 2 * 4, 4, "Int32") | 0;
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
            int* p = stackalloc int[]
            {
                (int)x,
                (int)2,
                (int)3,
                (int)(x + 1)
            };
            int* q = p;
            *(++q) = *p;
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(16);
            MemoryStore(value2, x, 4, "Int32");
            MemoryStore(value2 + 4, 2, 4, "Int32");
            MemoryStore(value2 + 2 * 4, 3, 4, "Int32");
            MemoryStore(value2 + 3 * 4, x + 1 | 0, 4, "Int32");
            const value = value2;
            MemoryStore(value + 4, MemoryLoad(value, 4, "Int32"), 4, "Int32");
            return (Math.imul(MemoryLoad(value, 4, "Int32"), 11) + Math.imul(MemoryLoad(value + 4, 4, "Int32"), 3) | 0) + MemoryLoad(value + 2 * 4, 4, "Int32") | 0;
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
            int* p = stackalloc int[]
            {
                (int)x,
                (int)2,
                (int)3,
                (int)(x + 1)
            };
            p[1 + (x & 1)] = p[0];
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(16);
            MemoryStore(value2, x, 4, "Int32");
            MemoryStore(value2 + 4, 2, 4, "Int32");
            MemoryStore(value2 + 2 * 4, 3, 4, "Int32");
            MemoryStore(value2 + 3 * 4, x + 1 | 0, 4, "Int32");
            const value = value2;
            MemoryStore(value + (1 + (x & 1) | 0) * 4, MemoryLoad(value, 4, "Int32"), 4, "Int32");
            return (Math.imul(MemoryLoad(value, 4, "Int32"), 11) + Math.imul(MemoryLoad(value + 4, 4, "Int32"), 3) | 0) + MemoryLoad(value + 2 * 4, 4, "Int32") | 0;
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
            int* p = stackalloc int[]
            {
                (int)x,
                (int)2,
                (int)3,
                (int)(x + 1)
            };
            int* end = p + 4;
            return (int)(end - p) * x + sizeof(int);
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";
        import { DivideInt64 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(16);
            MemoryStore(value2, x, 4, "Int32");
            MemoryStore(value2 + 4, 2, 4, "Int32");
            MemoryStore(value2 + 2 * 4, 3, 4, "Int32");
            MemoryStore(value2 + 3 * 4, x + 1 | 0, 4, "Int32");
            const value = value2;
            return Math.imul(DivideInt64(value + 4 * 4 - value, 4) | 0, x) + 4 | 0;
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
            int* p = stackalloc int[]
            {
                (int)x,
                (int)2,
                (int)3,
                (int)(x + 1)
            };
            for (int i = 3; i > 0; --i)
                p[i] = p[i - 1];
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(16);
            MemoryStore(value2, x, 4, "Int32");
            MemoryStore(value2 + 4, 2, 4, "Int32");
            MemoryStore(value2 + 2 * 4, 3, 4, "Int32");
            MemoryStore(value2 + 3 * 4, x + 1 | 0, 4, "Int32");
            const value = value2;
            for (let i = 3; i > 0; i--) {
              MemoryStore(value + i * 4, MemoryLoad(value + (i - 1 | 0) * 4, 4, "Int32"), 4, "Int32");
            }
            return (Math.imul(MemoryLoad(value, 4, "Int32"), 11) + Math.imul(MemoryLoad(value + 4, 4, "Int32"), 3) | 0) + MemoryLoad(value + 2 * 4, 4, "Int32") | 0;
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
            int* p = stackalloc int[]
            {
                (int)x,
                (int)2,
                (int)3,
                (int)(x + 1)
            };
            ref int item = ref *p;
            item++;
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryReference, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let reference;
            const value3 = LocAlloc(16);
            MemoryStore(value3, x, 4, "Int32");
            MemoryStore(value3 + 4, 2, 4, "Int32");
            MemoryStore(value3 + 2 * 4, 3, 4, "Int32");
            MemoryStore(value3 + 3 * 4, x + 1 | 0, 4, "Int32");
            const value = value3;
            reference = MemoryReference(value, 4, "Int32");
            const value2 = reference.get();
            reference.set(value2 + 1 | 0);
            return (Math.imul(MemoryLoad(value, 4, "Int32"), 11) + Math.imul(MemoryLoad(value + 4, 4, "Int32"), 3) | 0) + MemoryLoad(value + 2 * 4, 4, "Int32") | 0;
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
            int* p = stackalloc int[]
            {
                (int)x,
                (int)2,
                (int)3,
                (int)(x + 1)
            };
            int* q = p;
            *q = *(q + 1);
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(16);
            MemoryStore(value3, x, 4, "Int32");
            MemoryStore(value3 + 4, 2, 4, "Int32");
            MemoryStore(value3 + 2 * 4, 3, 4, "Int32");
            MemoryStore(value3 + 3 * 4, x + 1 | 0, 4, "Int32");
            const value = value3;
            const value2 = value;
            MemoryStore(value2, MemoryLoad(value2 + 4, 4, "Int32"), 4, "Int32");
            return (Math.imul(MemoryLoad(value, 4, "Int32"), 11) + Math.imul(MemoryLoad(value + 4, 4, "Int32"), 3) | 0) + MemoryLoad(value + 2 * 4, 4, "Int32") | 0;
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
            uint* p = stackalloc uint[]
            {
                (uint)x,
                (uint)2,
                (uint)3,
                (uint)(x + 1)
            };
            *(p + 1) = *p;
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(16);
            MemoryStore(value2, x, 4, "Int32");
            MemoryStore(value2 + 4, 2, 4, "Int32");
            MemoryStore(value2 + 2 * 4, 3, 4, "Int32");
            MemoryStore(value2 + 3 * 4, x + 1 | 0, 4, "Int32");
            const value = value2;
            MemoryStore(value + 4, MemoryLoad(value, 4, "Int32"), 4, "Int32");
            return (Math.imul(MemoryLoad(value, 4, "Int32"), 11) + Math.imul(MemoryLoad(value + 4, 4, "Int32"), 3) | 0) + MemoryLoad(value + 2 * 4, 4, "Int32") | 0;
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
            uint* p = stackalloc uint[]
            {
                (uint)x,
                (uint)2,
                (uint)3,
                (uint)(x + 1)
            };
            uint* q = &p[1];
            *q = p[0];
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(16);
            MemoryStore(value2, x, 4, "Int32");
            MemoryStore(value2 + 4, 2, 4, "Int32");
            MemoryStore(value2 + 2 * 4, 3, 4, "Int32");
            MemoryStore(value2 + 3 * 4, x + 1 | 0, 4, "Int32");
            const value = value2;
            MemoryStore(value + 4, MemoryLoad(value, 4, "Int32"), 4, "Int32");
            return (Math.imul(MemoryLoad(value, 4, "Int32"), 11) + Math.imul(MemoryLoad(value + 4, 4, "Int32"), 3) | 0) + MemoryLoad(value + 2 * 4, 4, "Int32") | 0;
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
            uint* p = stackalloc uint[]
            {
                (uint)x,
                (uint)2,
                (uint)3,
                (uint)(x + 1)
            };
            uint* q = p;
            *(++q) = *p;
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(16);
            MemoryStore(value2, x, 4, "Int32");
            MemoryStore(value2 + 4, 2, 4, "Int32");
            MemoryStore(value2 + 2 * 4, 3, 4, "Int32");
            MemoryStore(value2 + 3 * 4, x + 1 | 0, 4, "Int32");
            const value = value2;
            MemoryStore(value + 4, MemoryLoad(value, 4, "Int32"), 4, "Int32");
            return (Math.imul(MemoryLoad(value, 4, "Int32"), 11) + Math.imul(MemoryLoad(value + 4, 4, "Int32"), 3) | 0) + MemoryLoad(value + 2 * 4, 4, "Int32") | 0;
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
            uint* p = stackalloc uint[]
            {
                (uint)x,
                (uint)2,
                (uint)3,
                (uint)(x + 1)
            };
            p[1 + (x & 1)] = p[0];
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(16);
            MemoryStore(value2, x, 4, "Int32");
            MemoryStore(value2 + 4, 2, 4, "Int32");
            MemoryStore(value2 + 2 * 4, 3, 4, "Int32");
            MemoryStore(value2 + 3 * 4, x + 1 | 0, 4, "Int32");
            const value = value2;
            MemoryStore(value + (1 + (x & 1) | 0) * 4, MemoryLoad(value, 4, "Int32"), 4, "Int32");
            return (Math.imul(MemoryLoad(value, 4, "Int32"), 11) + Math.imul(MemoryLoad(value + 4, 4, "Int32"), 3) | 0) + MemoryLoad(value + 2 * 4, 4, "Int32") | 0;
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
            uint* p = stackalloc uint[]
            {
                (uint)x,
                (uint)2,
                (uint)3,
                (uint)(x + 1)
            };
            uint* end = p + 4;
            return (int)(end - p) * x + sizeof(uint);
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";
        import { DivideInt64 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(16);
            MemoryStore(value2, x, 4, "Int32");
            MemoryStore(value2 + 4, 2, 4, "Int32");
            MemoryStore(value2 + 2 * 4, 3, 4, "Int32");
            MemoryStore(value2 + 3 * 4, x + 1 | 0, 4, "Int32");
            const value = value2;
            return Math.imul(DivideInt64(value + 4 * 4 - value, 4) | 0, x) + 4 | 0;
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
            uint* p = stackalloc uint[]
            {
                (uint)x,
                (uint)2,
                (uint)3,
                (uint)(x + 1)
            };
            for (int i = 3; i > 0; --i)
                p[i] = p[i - 1];
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(16);
            MemoryStore(value2, x, 4, "Int32");
            MemoryStore(value2 + 4, 2, 4, "Int32");
            MemoryStore(value2 + 2 * 4, 3, 4, "Int32");
            MemoryStore(value2 + 3 * 4, x + 1 | 0, 4, "Int32");
            const value = value2;
            for (let i = 3; i > 0; i--) {
              MemoryStore(value + i * 4, MemoryLoad(value + (i - 1 | 0) * 4, 4, "Int32"), 4, "Int32");
            }
            return (Math.imul(MemoryLoad(value, 4, "Int32"), 11) + Math.imul(MemoryLoad(value + 4, 4, "Int32"), 3) | 0) + MemoryLoad(value + 2 * 4, 4, "Int32") | 0;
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
            uint* p = stackalloc uint[]
            {
                (uint)x,
                (uint)2,
                (uint)3,
                (uint)(x + 1)
            };
            ref uint item = ref *p;
            item++;
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryReference, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let reference;
            const value3 = LocAlloc(16);
            MemoryStore(value3, x, 4, "Int32");
            MemoryStore(value3 + 4, 2, 4, "Int32");
            MemoryStore(value3 + 2 * 4, 3, 4, "Int32");
            MemoryStore(value3 + 3 * 4, x + 1 | 0, 4, "Int32");
            const value = value3;
            reference = MemoryReference(value, 4, "Int32");
            const value2 = reference.get();
            reference.set(value2 + 1 | 0);
            return (Math.imul(MemoryLoad(value, 4, "Int32"), 11) + Math.imul(MemoryLoad(value + 4, 4, "Int32"), 3) | 0) + MemoryLoad(value + 2 * 4, 4, "Int32") | 0;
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
            uint* p = stackalloc uint[]
            {
                (uint)x,
                (uint)2,
                (uint)3,
                (uint)(x + 1)
            };
            uint* q = p;
            *q = *(q + 1);
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(16);
            MemoryStore(value3, x, 4, "Int32");
            MemoryStore(value3 + 4, 2, 4, "Int32");
            MemoryStore(value3 + 2 * 4, 3, 4, "Int32");
            MemoryStore(value3 + 3 * 4, x + 1 | 0, 4, "Int32");
            const value = value3;
            const value2 = value;
            MemoryStore(value2, MemoryLoad(value2 + 4, 4, "Int32"), 4, "Int32");
            return (Math.imul(MemoryLoad(value, 4, "Int32"), 11) + Math.imul(MemoryLoad(value + 4, 4, "Int32"), 3) | 0) + MemoryLoad(value + 2 * 4, 4, "Int32") | 0;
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
            long* p = stackalloc long[]
            {
                (long)x,
                (long)2,
                (long)3,
                (long)(x + 1)
            };
            *(p + 1) = *p;
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(32);
            MemoryStore(value2, x, 8, "BigInt64");
            MemoryStore(value2 + 8, 2, 8, "BigInt64");
            MemoryStore(value2 + 2 * 8, 3, 8, "BigInt64");
            MemoryStore(value2 + 3 * 8, x + 1 | 0, 8, "BigInt64");
            const value = value2;
            MemoryStore(value + 8, MemoryLoad(value, 8, "BigInt64"), 8, "BigInt64");
            return (Math.imul(MemoryLoad(value, 8, "BigInt64") | 0, 11) + Math.imul(MemoryLoad(value + 8, 8, "BigInt64") | 0, 3) | 0) + (MemoryLoad(value + 2 * 8, 8, "BigInt64") | 0) | 0;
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
            long* p = stackalloc long[]
            {
                (long)x,
                (long)2,
                (long)3,
                (long)(x + 1)
            };
            long* q = &p[1];
            *q = p[0];
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(32);
            MemoryStore(value2, x, 8, "BigInt64");
            MemoryStore(value2 + 8, 2, 8, "BigInt64");
            MemoryStore(value2 + 2 * 8, 3, 8, "BigInt64");
            MemoryStore(value2 + 3 * 8, x + 1 | 0, 8, "BigInt64");
            const value = value2;
            MemoryStore(value + 8, MemoryLoad(value, 8, "BigInt64"), 8, "BigInt64");
            return (Math.imul(MemoryLoad(value, 8, "BigInt64") | 0, 11) + Math.imul(MemoryLoad(value + 8, 8, "BigInt64") | 0, 3) | 0) + (MemoryLoad(value + 2 * 8, 8, "BigInt64") | 0) | 0;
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
            long* p = stackalloc long[]
            {
                (long)x,
                (long)2,
                (long)3,
                (long)(x + 1)
            };
            long* q = p;
            *(++q) = *p;
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(32);
            MemoryStore(value2, x, 8, "BigInt64");
            MemoryStore(value2 + 8, 2, 8, "BigInt64");
            MemoryStore(value2 + 2 * 8, 3, 8, "BigInt64");
            MemoryStore(value2 + 3 * 8, x + 1 | 0, 8, "BigInt64");
            const value = value2;
            MemoryStore(value + 8, MemoryLoad(value, 8, "BigInt64"), 8, "BigInt64");
            return (Math.imul(MemoryLoad(value, 8, "BigInt64") | 0, 11) + Math.imul(MemoryLoad(value + 8, 8, "BigInt64") | 0, 3) | 0) + (MemoryLoad(value + 2 * 8, 8, "BigInt64") | 0) | 0;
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
            long* p = stackalloc long[]
            {
                (long)x,
                (long)2,
                (long)3,
                (long)(x + 1)
            };
            p[1 + (x & 1)] = p[0];
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(32);
            MemoryStore(value2, x, 8, "BigInt64");
            MemoryStore(value2 + 8, 2, 8, "BigInt64");
            MemoryStore(value2 + 2 * 8, 3, 8, "BigInt64");
            MemoryStore(value2 + 3 * 8, x + 1 | 0, 8, "BigInt64");
            const value = value2;
            MemoryStore(value + (1 + (x & 1) | 0) * 8, MemoryLoad(value, 8, "BigInt64"), 8, "BigInt64");
            return (Math.imul(MemoryLoad(value, 8, "BigInt64") | 0, 11) + Math.imul(MemoryLoad(value + 8, 8, "BigInt64") | 0, 3) | 0) + (MemoryLoad(value + 2 * 8, 8, "BigInt64") | 0) | 0;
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
            long* p = stackalloc long[]
            {
                (long)x,
                (long)2,
                (long)3,
                (long)(x + 1)
            };
            long* end = p + 4;
            return (int)(end - p) * x + sizeof(long);
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";
        import { DivideInt64 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(32);
            MemoryStore(value2, x, 8, "BigInt64");
            MemoryStore(value2 + 8, 2, 8, "BigInt64");
            MemoryStore(value2 + 2 * 8, 3, 8, "BigInt64");
            MemoryStore(value2 + 3 * 8, x + 1 | 0, 8, "BigInt64");
            const value = value2;
            return Math.imul(DivideInt64(value + 4 * 8 - value, 8) | 0, x) + 8 | 0;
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
            long* p = stackalloc long[]
            {
                (long)x,
                (long)2,
                (long)3,
                (long)(x + 1)
            };
            for (int i = 3; i > 0; --i)
                p[i] = p[i - 1];
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(32);
            MemoryStore(value2, x, 8, "BigInt64");
            MemoryStore(value2 + 8, 2, 8, "BigInt64");
            MemoryStore(value2 + 2 * 8, 3, 8, "BigInt64");
            MemoryStore(value2 + 3 * 8, x + 1 | 0, 8, "BigInt64");
            const value = value2;
            for (let i = 3; i > 0; i--) {
              MemoryStore(value + i * 8, MemoryLoad(value + (i - 1 | 0) * 8, 8, "BigInt64"), 8, "BigInt64");
            }
            return (Math.imul(MemoryLoad(value, 8, "BigInt64") | 0, 11) + Math.imul(MemoryLoad(value + 8, 8, "BigInt64") | 0, 3) | 0) + (MemoryLoad(value + 2 * 8, 8, "BigInt64") | 0) | 0;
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
            long* p = stackalloc long[]
            {
                (long)x,
                (long)2,
                (long)3,
                (long)(x + 1)
            };
            ref long item = ref *p;
            item++;
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryReference, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let reference;
            const value3 = LocAlloc(32);
            MemoryStore(value3, x, 8, "BigInt64");
            MemoryStore(value3 + 8, 2, 8, "BigInt64");
            MemoryStore(value3 + 2 * 8, 3, 8, "BigInt64");
            MemoryStore(value3 + 3 * 8, x + 1 | 0, 8, "BigInt64");
            const value = value3;
            reference = MemoryReference(value, 8, "BigInt64");
            const value2 = reference.get();
            reference.set(value2 + 1);
            return (Math.imul(MemoryLoad(value, 8, "BigInt64") | 0, 11) + Math.imul(MemoryLoad(value + 8, 8, "BigInt64") | 0, 3) | 0) + (MemoryLoad(value + 2 * 8, 8, "BigInt64") | 0) | 0;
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
            long* p = stackalloc long[]
            {
                (long)x,
                (long)2,
                (long)3,
                (long)(x + 1)
            };
            long* q = p;
            *q = *(q + 1);
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(32);
            MemoryStore(value3, x, 8, "BigInt64");
            MemoryStore(value3 + 8, 2, 8, "BigInt64");
            MemoryStore(value3 + 2 * 8, 3, 8, "BigInt64");
            MemoryStore(value3 + 3 * 8, x + 1 | 0, 8, "BigInt64");
            const value = value3;
            const value2 = value;
            MemoryStore(value2, MemoryLoad(value2 + 8, 8, "BigInt64"), 8, "BigInt64");
            return (Math.imul(MemoryLoad(value, 8, "BigInt64") | 0, 11) + Math.imul(MemoryLoad(value + 8, 8, "BigInt64") | 0, 3) | 0) + (MemoryLoad(value + 2 * 8, 8, "BigInt64") | 0) | 0;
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
            ulong* p = stackalloc ulong[]
            {
                (ulong)x,
                (ulong)2,
                (ulong)3,
                (ulong)(x + 1)
            };
            *(p + 1) = *p;
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(32);
            MemoryStore(value2, x, 8, "BigInt64");
            MemoryStore(value2 + 8, 2, 8, "BigInt64");
            MemoryStore(value2 + 2 * 8, 3, 8, "BigInt64");
            MemoryStore(value2 + 3 * 8, x + 1 | 0, 8, "BigInt64");
            const value = value2;
            MemoryStore(value + 8, MemoryLoad(value, 8, "BigInt64"), 8, "BigInt64");
            return (Math.imul(MemoryLoad(value, 8, "BigInt64") | 0, 11) + Math.imul(MemoryLoad(value + 8, 8, "BigInt64") | 0, 3) | 0) + (MemoryLoad(value + 2 * 8, 8, "BigInt64") | 0) | 0;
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
            ulong* p = stackalloc ulong[]
            {
                (ulong)x,
                (ulong)2,
                (ulong)3,
                (ulong)(x + 1)
            };
            ulong* q = &p[1];
            *q = p[0];
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(32);
            MemoryStore(value2, x, 8, "BigInt64");
            MemoryStore(value2 + 8, 2, 8, "BigInt64");
            MemoryStore(value2 + 2 * 8, 3, 8, "BigInt64");
            MemoryStore(value2 + 3 * 8, x + 1 | 0, 8, "BigInt64");
            const value = value2;
            MemoryStore(value + 8, MemoryLoad(value, 8, "BigInt64"), 8, "BigInt64");
            return (Math.imul(MemoryLoad(value, 8, "BigInt64") | 0, 11) + Math.imul(MemoryLoad(value + 8, 8, "BigInt64") | 0, 3) | 0) + (MemoryLoad(value + 2 * 8, 8, "BigInt64") | 0) | 0;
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
            ulong* p = stackalloc ulong[]
            {
                (ulong)x,
                (ulong)2,
                (ulong)3,
                (ulong)(x + 1)
            };
            ulong* q = p;
            *(++q) = *p;
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(32);
            MemoryStore(value2, x, 8, "BigInt64");
            MemoryStore(value2 + 8, 2, 8, "BigInt64");
            MemoryStore(value2 + 2 * 8, 3, 8, "BigInt64");
            MemoryStore(value2 + 3 * 8, x + 1 | 0, 8, "BigInt64");
            const value = value2;
            MemoryStore(value + 8, MemoryLoad(value, 8, "BigInt64"), 8, "BigInt64");
            return (Math.imul(MemoryLoad(value, 8, "BigInt64") | 0, 11) + Math.imul(MemoryLoad(value + 8, 8, "BigInt64") | 0, 3) | 0) + (MemoryLoad(value + 2 * 8, 8, "BigInt64") | 0) | 0;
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
            ulong* p = stackalloc ulong[]
            {
                (ulong)x,
                (ulong)2,
                (ulong)3,
                (ulong)(x + 1)
            };
            p[1 + (x & 1)] = p[0];
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(32);
            MemoryStore(value2, x, 8, "BigInt64");
            MemoryStore(value2 + 8, 2, 8, "BigInt64");
            MemoryStore(value2 + 2 * 8, 3, 8, "BigInt64");
            MemoryStore(value2 + 3 * 8, x + 1 | 0, 8, "BigInt64");
            const value = value2;
            MemoryStore(value + (1 + (x & 1) | 0) * 8, MemoryLoad(value, 8, "BigInt64"), 8, "BigInt64");
            return (Math.imul(MemoryLoad(value, 8, "BigInt64") | 0, 11) + Math.imul(MemoryLoad(value + 8, 8, "BigInt64") | 0, 3) | 0) + (MemoryLoad(value + 2 * 8, 8, "BigInt64") | 0) | 0;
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
            ulong* p = stackalloc ulong[]
            {
                (ulong)x,
                (ulong)2,
                (ulong)3,
                (ulong)(x + 1)
            };
            ulong* end = p + 4;
            return (int)(end - p) * x + sizeof(ulong);
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";
        import { DivideInt64 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(32);
            MemoryStore(value2, x, 8, "BigInt64");
            MemoryStore(value2 + 8, 2, 8, "BigInt64");
            MemoryStore(value2 + 2 * 8, 3, 8, "BigInt64");
            MemoryStore(value2 + 3 * 8, x + 1 | 0, 8, "BigInt64");
            const value = value2;
            return Math.imul(DivideInt64(value + 4 * 8 - value, 8) | 0, x) + 8 | 0;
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
            ulong* p = stackalloc ulong[]
            {
                (ulong)x,
                (ulong)2,
                (ulong)3,
                (ulong)(x + 1)
            };
            for (int i = 3; i > 0; --i)
                p[i] = p[i - 1];
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(32);
            MemoryStore(value2, x, 8, "BigInt64");
            MemoryStore(value2 + 8, 2, 8, "BigInt64");
            MemoryStore(value2 + 2 * 8, 3, 8, "BigInt64");
            MemoryStore(value2 + 3 * 8, x + 1 | 0, 8, "BigInt64");
            const value = value2;
            for (let i = 3; i > 0; i--) {
              MemoryStore(value + i * 8, MemoryLoad(value + (i - 1 | 0) * 8, 8, "BigInt64"), 8, "BigInt64");
            }
            return (Math.imul(MemoryLoad(value, 8, "BigInt64") | 0, 11) + Math.imul(MemoryLoad(value + 8, 8, "BigInt64") | 0, 3) | 0) + (MemoryLoad(value + 2 * 8, 8, "BigInt64") | 0) | 0;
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
            ulong* p = stackalloc ulong[]
            {
                (ulong)x,
                (ulong)2,
                (ulong)3,
                (ulong)(x + 1)
            };
            ref ulong item = ref *p;
            item++;
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryReference, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let reference;
            const value3 = LocAlloc(32);
            MemoryStore(value3, x, 8, "BigInt64");
            MemoryStore(value3 + 8, 2, 8, "BigInt64");
            MemoryStore(value3 + 2 * 8, 3, 8, "BigInt64");
            MemoryStore(value3 + 3 * 8, x + 1 | 0, 8, "BigInt64");
            const value = value3;
            reference = MemoryReference(value, 8, "BigInt64");
            const value2 = reference.get();
            reference.set(value2 + 1);
            return (Math.imul(MemoryLoad(value, 8, "BigInt64") | 0, 11) + Math.imul(MemoryLoad(value + 8, 8, "BigInt64") | 0, 3) | 0) + (MemoryLoad(value + 2 * 8, 8, "BigInt64") | 0) | 0;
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
            ulong* p = stackalloc ulong[]
            {
                (ulong)x,
                (ulong)2,
                (ulong)3,
                (ulong)(x + 1)
            };
            ulong* q = p;
            *q = *(q + 1);
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(32);
            MemoryStore(value3, x, 8, "BigInt64");
            MemoryStore(value3 + 8, 2, 8, "BigInt64");
            MemoryStore(value3 + 2 * 8, 3, 8, "BigInt64");
            MemoryStore(value3 + 3 * 8, x + 1 | 0, 8, "BigInt64");
            const value = value3;
            const value2 = value;
            MemoryStore(value2, MemoryLoad(value2 + 8, 8, "BigInt64"), 8, "BigInt64");
            return (Math.imul(MemoryLoad(value, 8, "BigInt64") | 0, 11) + Math.imul(MemoryLoad(value + 8, 8, "BigInt64") | 0, 3) | 0) + (MemoryLoad(value + 2 * 8, 8, "BigInt64") | 0) | 0;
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
            float* p = stackalloc float[]
            {
                (float)x,
                (float)2,
                (float)3,
                (float)(x + 1)
            };
            *(p + 1) = *p;
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(16);
            MemoryStore(value2, Math.fround(x), 4, "Float32");
            MemoryStore(value2 + 4, Math.fround(2), 4, "Float32");
            MemoryStore(value2 + 2 * 4, Math.fround(3), 4, "Float32");
            MemoryStore(value2 + 3 * 4, Math.fround(x + 1 | 0), 4, "Float32");
            const value = value2;
            MemoryStore(value + 4, MemoryLoad(value, 4, "Float32"), 4, "Float32");
            return (Math.imul(FloatToInt32(MemoryLoad(value, 4, "Float32"), -2147483648, 2147483647), 11) + Math.imul(FloatToInt32(MemoryLoad(value + 4, 4, "Float32"), -2147483648, 2147483647), 3) | 0) + FloatToInt32(MemoryLoad(value + 2 * 4, 4, "Float32"), -2147483648, 2147483647) | 0;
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
            float* p = stackalloc float[]
            {
                (float)x,
                (float)2,
                (float)3,
                (float)(x + 1)
            };
            float* q = &p[1];
            *q = p[0];
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(16);
            MemoryStore(value2, Math.fround(x), 4, "Float32");
            MemoryStore(value2 + 4, Math.fround(2), 4, "Float32");
            MemoryStore(value2 + 2 * 4, Math.fround(3), 4, "Float32");
            MemoryStore(value2 + 3 * 4, Math.fround(x + 1 | 0), 4, "Float32");
            const value = value2;
            MemoryStore(value + 4, MemoryLoad(value, 4, "Float32"), 4, "Float32");
            return (Math.imul(FloatToInt32(MemoryLoad(value, 4, "Float32"), -2147483648, 2147483647), 11) + Math.imul(FloatToInt32(MemoryLoad(value + 4, 4, "Float32"), -2147483648, 2147483647), 3) | 0) + FloatToInt32(MemoryLoad(value + 2 * 4, 4, "Float32"), -2147483648, 2147483647) | 0;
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
            float* p = stackalloc float[]
            {
                (float)x,
                (float)2,
                (float)3,
                (float)(x + 1)
            };
            float* q = p;
            *(++q) = *p;
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(16);
            MemoryStore(value2, Math.fround(x), 4, "Float32");
            MemoryStore(value2 + 4, Math.fround(2), 4, "Float32");
            MemoryStore(value2 + 2 * 4, Math.fround(3), 4, "Float32");
            MemoryStore(value2 + 3 * 4, Math.fround(x + 1 | 0), 4, "Float32");
            const value = value2;
            MemoryStore(value + 4, MemoryLoad(value, 4, "Float32"), 4, "Float32");
            return (Math.imul(FloatToInt32(MemoryLoad(value, 4, "Float32"), -2147483648, 2147483647), 11) + Math.imul(FloatToInt32(MemoryLoad(value + 4, 4, "Float32"), -2147483648, 2147483647), 3) | 0) + FloatToInt32(MemoryLoad(value + 2 * 4, 4, "Float32"), -2147483648, 2147483647) | 0;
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
            float* p = stackalloc float[]
            {
                (float)x,
                (float)2,
                (float)3,
                (float)(x + 1)
            };
            p[1 + (x & 1)] = p[0];
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(16);
            MemoryStore(value2, Math.fround(x), 4, "Float32");
            MemoryStore(value2 + 4, Math.fround(2), 4, "Float32");
            MemoryStore(value2 + 2 * 4, Math.fround(3), 4, "Float32");
            MemoryStore(value2 + 3 * 4, Math.fround(x + 1 | 0), 4, "Float32");
            const value = value2;
            MemoryStore(value + (1 + (x & 1) | 0) * 4, MemoryLoad(value, 4, "Float32"), 4, "Float32");
            return (Math.imul(FloatToInt32(MemoryLoad(value, 4, "Float32"), -2147483648, 2147483647), 11) + Math.imul(FloatToInt32(MemoryLoad(value + 4, 4, "Float32"), -2147483648, 2147483647), 3) | 0) + FloatToInt32(MemoryLoad(value + 2 * 4, 4, "Float32"), -2147483648, 2147483647) | 0;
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
            float* p = stackalloc float[]
            {
                (float)x,
                (float)2,
                (float)3,
                (float)(x + 1)
            };
            float* end = p + 4;
            return (int)(end - p) * x + sizeof(float);
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";
        import { DivideInt64 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(16);
            MemoryStore(value2, Math.fround(x), 4, "Float32");
            MemoryStore(value2 + 4, Math.fround(2), 4, "Float32");
            MemoryStore(value2 + 2 * 4, Math.fround(3), 4, "Float32");
            MemoryStore(value2 + 3 * 4, Math.fround(x + 1 | 0), 4, "Float32");
            const value = value2;
            return Math.imul(DivideInt64(value + 4 * 4 - value, 4) | 0, x) + 4 | 0;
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
            float* p = stackalloc float[]
            {
                (float)x,
                (float)2,
                (float)3,
                (float)(x + 1)
            };
            for (int i = 3; i > 0; --i)
                p[i] = p[i - 1];
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(16);
            MemoryStore(value2, Math.fround(x), 4, "Float32");
            MemoryStore(value2 + 4, Math.fround(2), 4, "Float32");
            MemoryStore(value2 + 2 * 4, Math.fround(3), 4, "Float32");
            MemoryStore(value2 + 3 * 4, Math.fround(x + 1 | 0), 4, "Float32");
            const value = value2;
            for (let i = 3; i > 0; i--) {
              MemoryStore(value + i * 4, MemoryLoad(value + (i - 1 | 0) * 4, 4, "Float32"), 4, "Float32");
            }
            return (Math.imul(FloatToInt32(MemoryLoad(value, 4, "Float32"), -2147483648, 2147483647), 11) + Math.imul(FloatToInt32(MemoryLoad(value + 4, 4, "Float32"), -2147483648, 2147483647), 3) | 0) + FloatToInt32(MemoryLoad(value + 2 * 4, 4, "Float32"), -2147483648, 2147483647) | 0;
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
            float* p = stackalloc float[]
            {
                (float)x,
                (float)2,
                (float)3,
                (float)(x + 1)
            };
            ref float item = ref *p;
            item++;
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryReference, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let reference;
            const value3 = LocAlloc(16);
            MemoryStore(value3, Math.fround(x), 4, "Float32");
            MemoryStore(value3 + 4, Math.fround(2), 4, "Float32");
            MemoryStore(value3 + 2 * 4, Math.fround(3), 4, "Float32");
            MemoryStore(value3 + 3 * 4, Math.fround(x + 1 | 0), 4, "Float32");
            const value = value3;
            reference = MemoryReference(value, 4, "Float32");
            const value2 = reference.get();
            reference.set(Math.fround(Math.fround(value2 + Math.fround(1))));
            return (Math.imul(FloatToInt32(MemoryLoad(value, 4, "Float32"), -2147483648, 2147483647), 11) + Math.imul(FloatToInt32(MemoryLoad(value + 4, 4, "Float32"), -2147483648, 2147483647), 3) | 0) + FloatToInt32(MemoryLoad(value + 2 * 4, 4, "Float32"), -2147483648, 2147483647) | 0;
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
            float* p = stackalloc float[]
            {
                (float)x,
                (float)2,
                (float)3,
                (float)(x + 1)
            };
            float* q = p;
            *q = *(q + 1);
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(16);
            MemoryStore(value3, Math.fround(x), 4, "Float32");
            MemoryStore(value3 + 4, Math.fround(2), 4, "Float32");
            MemoryStore(value3 + 2 * 4, Math.fround(3), 4, "Float32");
            MemoryStore(value3 + 3 * 4, Math.fround(x + 1 | 0), 4, "Float32");
            const value = value3;
            const value2 = value;
            MemoryStore(value2, MemoryLoad(value2 + 4, 4, "Float32"), 4, "Float32");
            return (Math.imul(FloatToInt32(MemoryLoad(value, 4, "Float32"), -2147483648, 2147483647), 11) + Math.imul(FloatToInt32(MemoryLoad(value + 4, 4, "Float32"), -2147483648, 2147483647), 3) | 0) + FloatToInt32(MemoryLoad(value + 2 * 4, 4, "Float32"), -2147483648, 2147483647) | 0;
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
            double* p = stackalloc double[]
            {
                (double)x,
                (double)2,
                (double)3,
                (double)(x + 1)
            };
            *(p + 1) = *p;
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(32);
            MemoryStore(value2, x, 8, "Float64");
            MemoryStore(value2 + 8, 2, 8, "Float64");
            MemoryStore(value2 + 2 * 8, 3, 8, "Float64");
            MemoryStore(value2 + 3 * 8, x + 1 | 0, 8, "Float64");
            const value = value2;
            MemoryStore(value + 8, MemoryLoad(value, 8, "Float64"), 8, "Float64");
            return (Math.imul(FloatToInt32(MemoryLoad(value, 8, "Float64"), -2147483648, 2147483647), 11) + Math.imul(FloatToInt32(MemoryLoad(value + 8, 8, "Float64"), -2147483648, 2147483647), 3) | 0) + FloatToInt32(MemoryLoad(value + 2 * 8, 8, "Float64"), -2147483648, 2147483647) | 0;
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
            double* p = stackalloc double[]
            {
                (double)x,
                (double)2,
                (double)3,
                (double)(x + 1)
            };
            double* q = &p[1];
            *q = p[0];
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(32);
            MemoryStore(value2, x, 8, "Float64");
            MemoryStore(value2 + 8, 2, 8, "Float64");
            MemoryStore(value2 + 2 * 8, 3, 8, "Float64");
            MemoryStore(value2 + 3 * 8, x + 1 | 0, 8, "Float64");
            const value = value2;
            MemoryStore(value + 8, MemoryLoad(value, 8, "Float64"), 8, "Float64");
            return (Math.imul(FloatToInt32(MemoryLoad(value, 8, "Float64"), -2147483648, 2147483647), 11) + Math.imul(FloatToInt32(MemoryLoad(value + 8, 8, "Float64"), -2147483648, 2147483647), 3) | 0) + FloatToInt32(MemoryLoad(value + 2 * 8, 8, "Float64"), -2147483648, 2147483647) | 0;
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
            double* p = stackalloc double[]
            {
                (double)x,
                (double)2,
                (double)3,
                (double)(x + 1)
            };
            double* q = p;
            *(++q) = *p;
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(32);
            MemoryStore(value2, x, 8, "Float64");
            MemoryStore(value2 + 8, 2, 8, "Float64");
            MemoryStore(value2 + 2 * 8, 3, 8, "Float64");
            MemoryStore(value2 + 3 * 8, x + 1 | 0, 8, "Float64");
            const value = value2;
            MemoryStore(value + 8, MemoryLoad(value, 8, "Float64"), 8, "Float64");
            return (Math.imul(FloatToInt32(MemoryLoad(value, 8, "Float64"), -2147483648, 2147483647), 11) + Math.imul(FloatToInt32(MemoryLoad(value + 8, 8, "Float64"), -2147483648, 2147483647), 3) | 0) + FloatToInt32(MemoryLoad(value + 2 * 8, 8, "Float64"), -2147483648, 2147483647) | 0;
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
            double* p = stackalloc double[]
            {
                (double)x,
                (double)2,
                (double)3,
                (double)(x + 1)
            };
            p[1 + (x & 1)] = p[0];
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(32);
            MemoryStore(value2, x, 8, "Float64");
            MemoryStore(value2 + 8, 2, 8, "Float64");
            MemoryStore(value2 + 2 * 8, 3, 8, "Float64");
            MemoryStore(value2 + 3 * 8, x + 1 | 0, 8, "Float64");
            const value = value2;
            MemoryStore(value + (1 + (x & 1) | 0) * 8, MemoryLoad(value, 8, "Float64"), 8, "Float64");
            return (Math.imul(FloatToInt32(MemoryLoad(value, 8, "Float64"), -2147483648, 2147483647), 11) + Math.imul(FloatToInt32(MemoryLoad(value + 8, 8, "Float64"), -2147483648, 2147483647), 3) | 0) + FloatToInt32(MemoryLoad(value + 2 * 8, 8, "Float64"), -2147483648, 2147483647) | 0;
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
            double* p = stackalloc double[]
            {
                (double)x,
                (double)2,
                (double)3,
                (double)(x + 1)
            };
            double* end = p + 4;
            return (int)(end - p) * x + sizeof(double);
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";
        import { DivideInt64 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(32);
            MemoryStore(value2, x, 8, "Float64");
            MemoryStore(value2 + 8, 2, 8, "Float64");
            MemoryStore(value2 + 2 * 8, 3, 8, "Float64");
            MemoryStore(value2 + 3 * 8, x + 1 | 0, 8, "Float64");
            const value = value2;
            return Math.imul(DivideInt64(value + 4 * 8 - value, 8) | 0, x) + 8 | 0;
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
            double* p = stackalloc double[]
            {
                (double)x,
                (double)2,
                (double)3,
                (double)(x + 1)
            };
            for (int i = 3; i > 0; --i)
                p[i] = p[i - 1];
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(32);
            MemoryStore(value2, x, 8, "Float64");
            MemoryStore(value2 + 8, 2, 8, "Float64");
            MemoryStore(value2 + 2 * 8, 3, 8, "Float64");
            MemoryStore(value2 + 3 * 8, x + 1 | 0, 8, "Float64");
            const value = value2;
            for (let i = 3; i > 0; i--) {
              MemoryStore(value + i * 8, MemoryLoad(value + (i - 1 | 0) * 8, 8, "Float64"), 8, "Float64");
            }
            return (Math.imul(FloatToInt32(MemoryLoad(value, 8, "Float64"), -2147483648, 2147483647), 11) + Math.imul(FloatToInt32(MemoryLoad(value + 8, 8, "Float64"), -2147483648, 2147483647), 3) | 0) + FloatToInt32(MemoryLoad(value + 2 * 8, 8, "Float64"), -2147483648, 2147483647) | 0;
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
            double* p = stackalloc double[]
            {
                (double)x,
                (double)2,
                (double)3,
                (double)(x + 1)
            };
            ref double item = ref *p;
            item++;
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryReference, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let reference;
            const value3 = LocAlloc(32);
            MemoryStore(value3, x, 8, "Float64");
            MemoryStore(value3 + 8, 2, 8, "Float64");
            MemoryStore(value3 + 2 * 8, 3, 8, "Float64");
            MemoryStore(value3 + 3 * 8, x + 1 | 0, 8, "Float64");
            const value = value3;
            reference = MemoryReference(value, 8, "Float64");
            const value2 = reference.get();
            reference.set(value2 + 1);
            return (Math.imul(FloatToInt32(MemoryLoad(value, 8, "Float64"), -2147483648, 2147483647), 11) + Math.imul(FloatToInt32(MemoryLoad(value + 8, 8, "Float64"), -2147483648, 2147483647), 3) | 0) + FloatToInt32(MemoryLoad(value + 2 * 8, 8, "Float64"), -2147483648, 2147483647) | 0;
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
            double* p = stackalloc double[]
            {
                (double)x,
                (double)2,
                (double)3,
                (double)(x + 1)
            };
            double* q = p;
            *q = *(q + 1);
            return (int)p[0] * 11 + (int)p[1] * 3 + (int)p[2];
        }
        """,
        """
        import { LocAlloc, MemoryLoad, MemoryMark, MemoryRelease, MemoryStore } from "./bcl/MemoryModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(32);
            MemoryStore(value3, x, 8, "Float64");
            MemoryStore(value3 + 8, 2, 8, "Float64");
            MemoryStore(value3 + 2 * 8, 3, 8, "Float64");
            MemoryStore(value3 + 3 * 8, x + 1 | 0, 8, "Float64");
            const value = value3;
            const value2 = value;
            MemoryStore(value2, MemoryLoad(value2 + 8, 8, "Float64"), 8, "Float64");
            return (Math.imul(FloatToInt32(MemoryLoad(value, 8, "Float64"), -2147483648, 2147483647), 11) + Math.imul(FloatToInt32(MemoryLoad(value + 8, 8, "Float64"), -2147483648, 2147483647), 3) | 0) + FloatToInt32(MemoryLoad(value + 2 * 8, 8, "Float64"), -2147483648, 2147483647) | 0;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);
}
