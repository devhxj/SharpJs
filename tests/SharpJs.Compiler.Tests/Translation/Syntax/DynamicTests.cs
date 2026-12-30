using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class DynamicTests : SyntaxTest
{
    [Fact]
    public Task BinaryOperation() => Check(
        """
        public static int Run(int x)
        {
            dynamic d = x;
            return (int)(d + 3);
        }
        """,
        """
        import { DynamicBinary, DynamicConvert } from "./bcl/DynamicModule.js";
        import { Box } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          return DynamicConvert(DynamicBinary(Box("System.Int32", x, true), 3, "Add", 0), "System.Int32", 16, 1, null);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task PostIncrement() => Check(
        """
        public static int Run(int x)
        {
            dynamic d = x;
            int old = d++;
            return old * 10 + (int)d;
        }
        """,
        """
        import { DynamicConvert, DynamicUnary } from "./bcl/DynamicModule.js";
        import { Box } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = Box("System.Int32", x, true);
          const value2 = DynamicUnary(value, "Increment", 0);
          return Math.imul(DynamicConvert(value, "System.Int32", 0, 1, ["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"]), 10) + DynamicConvert(value2, "System.Int32", 16, 1, null) | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task CompoundAssignment() => Check(
        """
        public static int Run(int x)
        {
            dynamic d = x;
            d *= 3;
            return (int)d;
        }
        """,
        """
        import { DynamicBinary, DynamicConvert } from "./bcl/DynamicModule.js";
        import { Box } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let result = Box("System.Int32", x, true);
          result = DynamicBinary(result, 3, "Multiply", 0);
          return DynamicConvert(result, "System.Int32", 16, 1, null);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ShortCircuit() => Check(
        """
        public static int Run(int x)
        {
            dynamic d = x > 0;
            return d && ++x > 1 ? x : -x;
        }
        """,
        """
        import { DynamicBinary, DynamicIsFalse, DynamicIsTrue } from "./bcl/DynamicModule.js";
        import { Box } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          const value = Box("System.Boolean", x > 0 ? 1 : 0, true);
          if (DynamicIsFalse(value)) {
            merged = value;
          } else {
            const value2 = x = x + 1 | 0;
            merged = DynamicBinary(value, (value2 | 0) > 1 ? 1 : 0, "And", 0);
          }
          return DynamicIsTrue(merged) ? x : -x | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ExplicitCast() => Check(
        """
        public static int Run(int x)
        {
            dynamic d = (double)x * 1.5;
            return (int)d;
        }
        """,
        """
        import { DynamicConvert } from "./bcl/DynamicModule.js";
        import { Box } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          return DynamicConvert(Box("System.Double", x * 1.5, true), "System.Int32", 16, 1, null);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task PropertyUpdate() => Check(
        """
        sealed class Box
        {
            public int N { get; set; }
        }

        public static int Run(int x)
        {
            dynamic d = new Box
            {
                N = x
            };
            d.N += 2;
            return (int)d.N;
        }
        """,
        """
        import { DynamicBinary, DynamicConvert, DynamicGetMember, DynamicInvokeMember, DynamicIsEvent, DynamicRegisterMember, DynamicSetMember } from "./bcl/DynamicModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.Object"], Box.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          static $new() {
            const $o = new Box;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        DynamicRegisterMember(Box.prototype, 1704, "N", "get_N", 1, null, null, null, "System.Int32", null, null, null, false);

        DynamicRegisterMember(Box.prototype, 1705, "N", "set_N", 1, null, ["System.Int32"], [1], null, [["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"]], null, null, false);

        export function Run(x) {
          x = x | 0;
          let value2 = null;
          const box = Box.$new();
          box.set_N(x);
          const value = box;
          const flag = DynamicIsEvent(value, "N");
          if (!flag) {
            value2 = DynamicGetMember(value, "N");
          }
          if (flag) {
            DynamicInvokeMember(value, "add_N", null, null, [2], ["System.Int32"], null);
          } else {
            DynamicSetMember(value, "N", DynamicBinary(value2, 2, "Add", 0), null);
          }
          return DynamicConvert(DynamicGetMember(box, "N"), "System.Int32", 16, 1, null);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task OverloadedCall() => Check(
        """
        sealed class Box
        {
            public int Get(int n) => n + 1;
            public int Get(string s) => 9;
        }

        public static int Run(int x)
        {
            dynamic d = new Box();
            return (int)d.Get(x);
        }
        """,
        """
        import { DynamicConvert, DynamicInvokeMember, DynamicRegisterMember } from "./bcl/DynamicModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.Object"], Box.prototype, null);
          }
          Get$ccfbf3b464e947bd(n) {
            return n + 1 | 0;
          }
          Get$554f07ec170520a4(s) {
            return 9;
          }
          static $new() {
            const $o = new Box;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        DynamicRegisterMember(Box.prototype, 1708, "Get", "Get$ccfbf3b464e947bd", 1, null, ["System.Int32"], [1], "System.Int32", [["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"]], null, null, false);

        DynamicRegisterMember(Box.prototype, 1708, "Get", "Get$554f07ec170520a4", 1, null, ["System.String"], [0], "System.Int32", null, null, null, false);

        export function Run(x) {
          x = x | 0;
          return DynamicConvert(DynamicInvokeMember(Box.$new(), "Get", null, null, [x], ["System.Int32"], null), "System.Int32", 16, 1, null);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task IndexUpdate() => Check(
        """
        sealed class Box
        {
            int n;
            public int this[int i] { get => n + i; set => n = value - i; }
        }

        public static int Run(int x)
        {
            dynamic d = new Box();
            d[x] = 7;
            return (int)d[1];
        }
        """,
        """
        import { DynamicConvert, DynamicGetIndex, DynamicRegisterMember, DynamicSetIndex } from "./bcl/DynamicModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.Object"], Box.prototype, null);
          }
          n = 0;
          get_Item(i) {
            return this.n + i | 0;
          }
          set_Item(i, value) {
            const value2 = value - i | 0;
            this.n = value2 | 0;
          }
          static $new() {
            const $o = new Box;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        DynamicRegisterMember(Box.prototype, 1707, "", "set_Item", 1, null, ["System.Int32", "System.Int32"], [1, 1], null, [["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"], ["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"]], null, null, false);

        DynamicRegisterMember(Box.prototype, 1706, "", "get_Item", 1, null, ["System.Int32"], [1], "System.Int32", [["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"]], null, null, false);

        export function Run(x) {
          x = x | 0;
          const box = Box.$new();
          DynamicSetIndex(box, [x], 7, ["System.Int32", "System.Int32"]);
          return DynamicConvert(DynamicGetIndex(box, [1], ["System.Int32"]), "System.Int32", 16, 1, null);
        }

        """u8,
        [-3, 0, 1, 4]);
}
