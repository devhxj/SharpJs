using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class ConversionTests : SyntaxTest
{
    [Fact]
    public Task NarrowByte() => Check(
        """
        public static int Run(int x) => unchecked((byte)x);
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x & 255;
        }

        """u8,
        [-257, -1, 0, 255, 256, 511]);

    [Fact]
    public Task NarrowSignedByte() => Check(
        """
        public static int Run(int x) => (sbyte)x;
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x << 24 >> 24;
        }

        """u8,
        [-129, -128, 127, 128, 255]);

    [Fact]
    public Task NarrowShort() => Check(
        """
        public static int Run(int x) => (short)x;
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x << 16 >> 16;
        }

        """u8,
        [-32769, -32768, 32767, 32768, 65535]);

    [Fact]
    public Task NarrowUnsignedShort() => Check(
        """
        public static int Run(int x) => (ushort)x;
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x & 65535;
        }

        """u8,
        [-1, 0, 65535, 65536]);

    [Fact]
    public Task CharCode() => Check(
        """
        public static int Run(int x) => (char)x;
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x & 65535;
        }

        """u8,
        [-1, 0, 65, 65536]);

    [Fact]
    public Task CheckedByte() => Check(
        """
        public static int Run(int x)
        {
            try
            {
                return checked((byte)x);
            }
            catch (OverflowException)
            {
                return -1;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          try {
            return ConvertChecked(x, 0, 255, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -1;
            } else
              throw $caught;
          }
        }

        """u8,
        [-1, 0, 255, 256]);

    [Fact]
    public Task WidenUnsigned() => Check(
        """
        public static int Run(int x) => (int)(((long)(uint)x) >> 24);
        """,
        """
        export function Run(x) {
          x = x | 0;
          return Number(BigInt.asIntN(32, BigInt.asIntN(64, BigInt(x >>> 0)) >> 24n));
        }

        """u8,
        [int.MinValue, -1, 0, 1, int.MaxValue]);

    [Fact]
    public Task SignExtend() => Check(
        """
        public static int Run(int x) => (int)(((long)x) >> 33);
        """,
        """
        export function Run(x) {
          x = x | 0;
          return Number(BigInt.asIntN(32, BigInt.asIntN(64, BigInt(x)) >> 33n));
        }

        """u8,
        [int.MinValue, -1, 0, 1, int.MaxValue]);

    [Fact]
    public Task TruncateDouble() => Check(
        """
        public static int Run(int x) => (int)(x * 1.75);
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return FloatToInt32(x * 1.75, -2147483648, 2147483647);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task CheckedFloatToInt() => Check(
        """
        public static int Run(int x)
        {
            try
            {
                return checked((int)(x * 2.5));
            }
            catch (OverflowException)
            {
                return 17;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          try {
            return ConvertChecked(x * 2.5, -2147483648, 2147483647, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return 17;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -1, 0, 1, int.MaxValue]);

    [Fact]
    public Task BoxAndUnbox() => Check(
        """
        public static int Run(int x)
        {
            object o = x;
            return (int)o;
        }
        """,
        """
        import { Box, UnboxAny } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          return UnboxAny(Box("System.Int32", x, true), "System.Int32", true);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task UnboxWrongWidth() => Check(
        """
        public static int Run(int x)
        {
            object o = x < 0 ? (object)(short)x : x;
            try
            {
                return (int)o;
            }
            catch (InvalidCastException)
            {
                return -2;
            }
        }
        """,
        """
        import { Box, IsInstance, UnboxAny } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x >= 0 ? Box("System.Int32", x, true) : Box("System.Int16", x << 16 >> 16, true);
          try {
            return UnboxAny(value, "System.Int32", true);
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidCastException") !== null) {
              return -2;
            } else
              throw $caught;
          }
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task EnumConversion() => Check(
        """
        enum Flag : byte
        {
            None,
            One,
            Two
        }

        public static int Run(int x) => (byte)(Flag)x;
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x & 255;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task UserDefinedImplicit() => Check(
        """
        readonly struct Id(int n)
        {
            public readonly int Value = n;
            public static implicit operator Id(int v) => new Id(v + 2);
        }

        public static int Run(int x)
        {
            Id id = x;
            return id.Value;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Id {
          constructor() {
            RegisterType(this, ["Probe/Id", "System.ValueType", "System.Object"], Id.prototype, Id.$copy);
          }
          Value = 0;
          static $copy($source, $c) {
            $c ??= new Id;
            $c.Value = $source.Value;
            return $c;
          }
          static $new(n) {
            const $o = new Id;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this.Value = n | 0;
          }
          static op_Implicit(v) {
            return Id.$new(v + 2 | 0);
          }
        }

        export function Run(x) {
          x = x | 0;
          return Id.op_Implicit(x).Value;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task UserDefinedExplicit() => Check(
        """
        readonly struct Id(int n)
        {
            public static explicit operator int (Id v) => v.Value;
            public int Value => n + 1;
        }

        public static int Run(int x) => (int)new Id(x);
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Id {
          constructor() {
            RegisterType(this, ["Probe/Id", "System.ValueType", "System.Object"], Id.prototype, Id.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new Id;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new Id;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          static op_Explicit(v) {
            return v.get_Value();
          }
          get_Value() {
            return this._3Cn_3EP + 1 | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          return Id.op_Explicit(Id.$new(x));
        }

        """u8,
        [-3, 0, 1, 4]);
}
