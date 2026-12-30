using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax.SourceCases;

public sealed class DynamicBindingTests : SyntaxTest
{
    [Fact]
    public Task OverloadText() => Check(
        """
        sealed class C
        {
            public int Pick(int v) => v + 1;
            public int Pick(string v) => v.Length;
        }

        public static int Run(int x)
        {
            dynamic target = new C();
            dynamic arg = x < 0 ? (object)"hi" : x;
            try
            {
                return (int)target.Pick(arg);
            }
            catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException)
            {
                return -77;
            }
        }
        """,
        """
        import { DynamicConvert, DynamicInvokeMember, DynamicRegisterMember } from "./bcl/DynamicModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, IsInstance } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Pick$cbf991bc81b238bc(v) {
            return v + 1 | 0;
          }
          Pick$9f884534cc9d3c5a(v) {
            return _108a0cebdc4430d6(v);
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        DynamicRegisterMember(C.prototype, 1708, "Pick", "Pick$cbf991bc81b238bc", 1, null, ["System.Int32"], [1], "System.Int32", [["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"]], null, null, false);

        DynamicRegisterMember(C.prototype, 1708, "Pick", "Pick$9f884534cc9d3c5a", 1, null, ["System.String"], [0], "System.Int32", null, null, null, false);

        export function Run(x) {
          x = x | 0;
          let value;
          const c = C.$new();
          value = x < 0 ? "hi" : Box("System.Int32", x, true);
          try {
            return DynamicConvert(DynamicInvokeMember(c, "Pick", null, null, [value], null, null), "System.Int32", 16, 1, null);
          } catch ($caught) {
            if (IsInstance($caught, "Microsoft.CSharp.RuntimeBinder.RuntimeBinderException") !== null) {
              return -77;
            } else
              throw $caught;
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task OverloadNull() => Check(
        """
        sealed class C
        {
            public int Pick(int v) => v + 1;
            public int Pick(string v) => v.Length;
        }

        public static int Run(int x)
        {
            dynamic target = new C();
            dynamic arg = x == 0 ? null : x;
            try
            {
                return (int)target.Pick(arg);
            }
            catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException)
            {
                return -77;
            }
        }
        """,
        """
        import { DynamicConvert, DynamicInvokeMember, DynamicRegisterMember } from "./bcl/DynamicModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, IsInstance } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Pick$cbf991bc81b238bc(v) {
            return v + 1 | 0;
          }
          Pick$9f884534cc9d3c5a(v) {
            return _108a0cebdc4430d6(v);
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        DynamicRegisterMember(C.prototype, 1708, "Pick", "Pick$cbf991bc81b238bc", 1, null, ["System.Int32"], [1], "System.Int32", [["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"]], null, null, false);

        DynamicRegisterMember(C.prototype, 1708, "Pick", "Pick$9f884534cc9d3c5a", 1, null, ["System.String"], [0], "System.Int32", null, null, null, false);

        export function Run(x) {
          x = x | 0;
          let value;
          const c = C.$new();
          value = x ? Box("System.Int32", x, true) : null;
          try {
            return DynamicConvert(DynamicInvokeMember(c, "Pick", null, null, [value], null, null), "System.Int32", 16, 1, null);
          } catch ($caught) {
            if (IsInstance($caught, "Microsoft.CSharp.RuntimeBinder.RuntimeBinderException") !== null) {
              return -77;
            } else
              throw $caught;
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task OverloadNumeric() => Check(
        """
        sealed class C
        {
            public int Pick(int v) => v + 1;
            public int Pick(string v) => v.Length;
        }

        public static int Run(int x)
        {
            dynamic target = new C();
            dynamic arg = x == 0 ? (object)(short)2 : x > 0 ? (object)(long)x : x;
            try
            {
                return (int)target.Pick(arg);
            }
            catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException)
            {
                return -77;
            }
        }
        """,
        """
        import { DynamicConvert, DynamicInvokeMember, DynamicRegisterMember } from "./bcl/DynamicModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, IsInstance } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Pick$cbf991bc81b238bc(v) {
            return v + 1 | 0;
          }
          Pick$9f884534cc9d3c5a(v) {
            return _108a0cebdc4430d6(v);
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        DynamicRegisterMember(C.prototype, 1708, "Pick", "Pick$cbf991bc81b238bc", 1, null, ["System.Int32"], [1], "System.Int32", [["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"]], null, null, false);

        DynamicRegisterMember(C.prototype, 1708, "Pick", "Pick$9f884534cc9d3c5a", 1, null, ["System.String"], [0], "System.Int32", null, null, null, false);

        export function Run(x) {
          x = x | 0;
          let merged;
          const c = C.$new();
          if (x) {
            merged = x <= 0 ? Box("System.Int32", x, true) : Box("System.Int64", x, true);
          } else {
            merged = Box("System.Int16", 2, true);
          }
          const value = merged;
          try {
            return DynamicConvert(DynamicInvokeMember(c, "Pick", null, null, [value], null, null), "System.Int32", 16, 1, null);
          } catch ($caught) {
            if (IsInstance($caught, "Microsoft.CSharp.RuntimeBinder.RuntimeBinderException") !== null) {
              return -77;
            } else
              throw $caught;
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task GenericText() => Check(
        """
        sealed class C
        {
            public int Pick<T>(T v) => typeof(T) == typeof(int) ? 1 : 2;
        }

        public static int Run(int x)
        {
            dynamic target = new C();
            dynamic arg = x < 0 ? (object)"hi" : x;
            try
            {
                return (int)target.Pick(arg);
            }
            catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException)
            {
                return -77;
            }
        }
        """,
        """
        import { DynamicConvert, DynamicInvokeMember, DynamicRegisterMember } from "./bcl/DynamicModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, IsInstance, TypeHandle } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Pick(v) {
            return TypeHandle("System.Int32") !== TypeHandle("System.Int32") ? 2 : 1;
          }
          Pick$416a14e01842ed39(v) {
            return TypeHandle("System.String") !== TypeHandle("System.Int32") ? 2 : 1;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        DynamicRegisterMember(C.prototype, 1708, "Pick", "Pick$416a14e01842ed39", 2, null, ["System.String"], [4], "System.Int32", null, ["System.String"], null, false);

        DynamicRegisterMember(C.prototype, 1708, "Pick", "Pick", 2, null, ["System.Int32"], [5], "System.Int32", [["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"]], ["System.Int32"], null, false);

        export function Run(x) {
          x = x | 0;
          let value;
          const c = C.$new();
          value = x < 0 ? "hi" : Box("System.Int32", x, true);
          try {
            return DynamicConvert(DynamicInvokeMember(c, "Pick", null, null, [value], null, null), "System.Int32", 16, 1, null);
          } catch ($caught) {
            if (IsInstance($caught, "Microsoft.CSharp.RuntimeBinder.RuntimeBinderException") !== null) {
              return -77;
            } else
              throw $caught;
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task GenericNull() => Check(
        """
        sealed class C
        {
            public int Pick<T>(T v) => typeof(T) == typeof(int) ? 1 : 2;
        }

        public static int Run(int x)
        {
            dynamic target = new C();
            dynamic arg = x == 0 ? null : x;
            try
            {
                return (int)target.Pick(arg);
            }
            catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException)
            {
                return -77;
            }
        }
        """,
        """
        import { DynamicConvert, DynamicInvokeMember, DynamicRegisterMember } from "./bcl/DynamicModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, IsInstance, TypeHandle } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Pick(v) {
            return TypeHandle("System.Int32") !== TypeHandle("System.Int32") ? 2 : 1;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        DynamicRegisterMember(C.prototype, 1708, "Pick", "Pick", 2, null, ["System.Int32"], [5], "System.Int32", [["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"]], ["System.Int32"], null, false);

        export function Run(x) {
          x = x | 0;
          let value;
          const c = C.$new();
          value = x ? Box("System.Int32", x, true) : null;
          try {
            return DynamicConvert(DynamicInvokeMember(c, "Pick", null, null, [value], null, null), "System.Int32", 16, 1, null);
          } catch ($caught) {
            if (IsInstance($caught, "Microsoft.CSharp.RuntimeBinder.RuntimeBinderException") !== null) {
              return -77;
            } else
              throw $caught;
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task GenericNumeric() => Check(
        """
        sealed class C
        {
            public int Pick<T>(T v) => typeof(T) == typeof(int) ? 1 : 2;
        }

        public static int Run(int x)
        {
            dynamic target = new C();
            dynamic arg = x == 0 ? (object)(short)2 : x > 0 ? (object)(long)x : x;
            try
            {
                return (int)target.Pick(arg);
            }
            catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException)
            {
                return -77;
            }
        }
        """,
        """
        import { DynamicConvert, DynamicInvokeMember, DynamicRegisterMember } from "./bcl/DynamicModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, IsInstance, TypeHandle } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Pick(v) {
            return TypeHandle("System.Int16") !== TypeHandle("System.Int32") ? 2 : 1;
          }
          Pick$c4761a9982c271ec(v) {
            return TypeHandle("System.Int32") !== TypeHandle("System.Int32") ? 2 : 1;
          }
          Pick$af3fe63a358e8bb8(v) {
            return TypeHandle("System.Int64") !== TypeHandle("System.Int32") ? 2 : 1;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        DynamicRegisterMember(C.prototype, 1708, "Pick", "Pick$c4761a9982c271ec", 2, null, ["System.Int32"], [5], "System.Int32", [["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"]], ["System.Int32"], null, false);

        DynamicRegisterMember(C.prototype, 1708, "Pick", "Pick$af3fe63a358e8bb8", 2, null, ["System.Int64"], [5], "System.Int32", [[
          "System.Byte",
          "System.Char",
          "System.Int16",
          "System.Int32",
          "System.SByte",
          "System.UInt16",
          "System.UInt32"
        ]], ["System.Int64"], null, false);

        DynamicRegisterMember(C.prototype, 1708, "Pick", "Pick", 2, null, ["System.Int16"], [5], "System.Int32", [["System.Byte", "System.SByte"]], ["System.Int16"], null, false);

        export function Run(x) {
          x = x | 0;
          let merged;
          const c = C.$new();
          if (x) {
            merged = x <= 0 ? Box("System.Int32", x, true) : Box("System.Int64", x, true);
          } else {
            merged = Box("System.Int16", 2, true);
          }
          const value = merged;
          try {
            return DynamicConvert(DynamicInvokeMember(c, "Pick", null, null, [value], null, null), "System.Int32", 16, 1, null);
          } catch ($caught) {
            if (IsInstance($caught, "Microsoft.CSharp.RuntimeBinder.RuntimeBinderException") !== null) {
              return -77;
            } else
              throw $caught;
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task OptionalText() => Check(
        """
        sealed class C
        {
            public int Pick(int v, int scale = 3) => v * scale;
        }

        public static int Run(int x)
        {
            dynamic target = new C();
            dynamic arg = x < 0 ? (object)"hi" : x;
            try
            {
                return (int)target.Pick(arg);
            }
            catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException)
            {
                return -77;
            }
        }
        """,
        """
        import { DynamicConvert, DynamicInvokeMember, DynamicRegisterMember } from "./bcl/DynamicModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, IsInstance } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Pick(v, scale) {
            return Math.imul(v, scale);
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        DynamicRegisterMember(C.prototype, 1708, "Pick", "Pick", 1, null, ["System.Int32"], [1], "System.Int32", [["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"]], null, null, false, null, args => [args[0], 3], true, null, -1);

        export function Run(x) {
          x = x | 0;
          let value;
          const c = C.$new();
          value = x < 0 ? "hi" : Box("System.Int32", x, true);
          try {
            return DynamicConvert(DynamicInvokeMember(c, "Pick", null, null, [value], null, null), "System.Int32", 16, 1, null);
          } catch ($caught) {
            if (IsInstance($caught, "Microsoft.CSharp.RuntimeBinder.RuntimeBinderException") !== null) {
              return -77;
            } else
              throw $caught;
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task OptionalNull() => Check(
        """
        sealed class C
        {
            public int Pick(int v, int scale = 3) => v * scale;
        }

        public static int Run(int x)
        {
            dynamic target = new C();
            dynamic arg = x == 0 ? null : x;
            try
            {
                return (int)target.Pick(arg);
            }
            catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException)
            {
                return -77;
            }
        }
        """,
        """
        import { DynamicConvert, DynamicInvokeMember, DynamicRegisterMember } from "./bcl/DynamicModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, IsInstance } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Pick(v, scale) {
            return Math.imul(v, scale);
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        DynamicRegisterMember(C.prototype, 1708, "Pick", "Pick", 1, null, ["System.Int32"], [1], "System.Int32", [["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"]], null, null, false, null, args => [args[0], 3], true, null, -1);

        export function Run(x) {
          x = x | 0;
          let value;
          const c = C.$new();
          value = x ? Box("System.Int32", x, true) : null;
          try {
            return DynamicConvert(DynamicInvokeMember(c, "Pick", null, null, [value], null, null), "System.Int32", 16, 1, null);
          } catch ($caught) {
            if (IsInstance($caught, "Microsoft.CSharp.RuntimeBinder.RuntimeBinderException") !== null) {
              return -77;
            } else
              throw $caught;
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task OptionalNumeric() => Check(
        """
        sealed class C
        {
            public int Pick(int v, int scale = 3) => v * scale;
        }

        public static int Run(int x)
        {
            dynamic target = new C();
            dynamic arg = x == 0 ? (object)(short)2 : x > 0 ? (object)(long)x : x;
            try
            {
                return (int)target.Pick(arg);
            }
            catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException)
            {
                return -77;
            }
        }
        """,
        """
        import { DynamicConvert, DynamicInvokeMember, DynamicRegisterMember } from "./bcl/DynamicModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, IsInstance } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Pick(v, scale) {
            return Math.imul(v, scale);
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        DynamicRegisterMember(C.prototype, 1708, "Pick", "Pick", 1, null, ["System.Int32"], [1], "System.Int32", [["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"]], null, null, false, null, args => [args[0], 3], true, null, -1);

        export function Run(x) {
          x = x | 0;
          let merged;
          const c = C.$new();
          if (x) {
            merged = x <= 0 ? Box("System.Int32", x, true) : Box("System.Int64", x, true);
          } else {
            merged = Box("System.Int16", 2, true);
          }
          const value = merged;
          try {
            return DynamicConvert(DynamicInvokeMember(c, "Pick", null, null, [value], null, null), "System.Int32", 16, 1, null);
          } catch ($caught) {
            if (IsInstance($caught, "Microsoft.CSharp.RuntimeBinder.RuntimeBinderException") !== null) {
              return -77;
            } else
              throw $caught;
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NamedText() => Check(
        """
        sealed class C
        {
            public int Pick(int a, int b) => a * 10 + b;
        }

        public static int Run(int x)
        {
            dynamic target = new C();
            dynamic arg = x < 0 ? (object)"hi" : x;
            try
            {
                return (int)target.Pick(b: arg, a: x++);
            }
            catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException)
            {
                return -77;
            }
        }
        """,
        """
        import { DynamicConvert, DynamicInvokeMember, DynamicRegisterMember } from "./bcl/DynamicModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, IsInstance } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Pick(a, b) {
            return Math.imul(a, 10) + b | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        DynamicRegisterMember(C.prototype, 1708, "Pick", "Pick", 1, null, ["System.Int32", "System.Int32"], [1, 1], "System.Int32", [["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"], ["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"]], null, null, false, "b\u0000a", args => [args[1], args[0]], false, null, -1);

        export function Run(x) {
          x = x | 0;
          let value;
          const c = C.$new();
          value = x < 0 ? "hi" : Box("System.Int32", x, true);
          try {
            const value2 = x;
            x = value2 + 1 | 0;
            return DynamicConvert(DynamicInvokeMember(c, "Pick", null, null, [value, value2], [null, "System.Int32"], null, "b\u0000a"), "System.Int32", 16, 1, null);
          } catch ($caught) {
            if (IsInstance($caught, "Microsoft.CSharp.RuntimeBinder.RuntimeBinderException") !== null) {
              return -77;
            } else
              throw $caught;
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NamedNull() => Check(
        """
        sealed class C
        {
            public int Pick(int a, int b) => a * 10 + b;
        }

        public static int Run(int x)
        {
            dynamic target = new C();
            dynamic arg = x == 0 ? null : x;
            try
            {
                return (int)target.Pick(b: arg, a: x++);
            }
            catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException)
            {
                return -77;
            }
        }
        """,
        """
        import { DynamicConvert, DynamicInvokeMember, DynamicRegisterMember } from "./bcl/DynamicModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, IsInstance } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Pick(a, b) {
            return Math.imul(a, 10) + b | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        DynamicRegisterMember(C.prototype, 1708, "Pick", "Pick", 1, null, ["System.Int32", "System.Int32"], [1, 1], "System.Int32", [["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"], ["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"]], null, null, false, "b\u0000a", args => [args[1], args[0]], false, null, -1);

        export function Run(x) {
          x = x | 0;
          let value;
          const c = C.$new();
          value = x ? Box("System.Int32", x, true) : null;
          try {
            const value2 = x;
            x = value2 + 1 | 0;
            return DynamicConvert(DynamicInvokeMember(c, "Pick", null, null, [value, value2], [null, "System.Int32"], null, "b\u0000a"), "System.Int32", 16, 1, null);
          } catch ($caught) {
            if (IsInstance($caught, "Microsoft.CSharp.RuntimeBinder.RuntimeBinderException") !== null) {
              return -77;
            } else
              throw $caught;
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NamedNumeric() => Check(
        """
        sealed class C
        {
            public int Pick(int a, int b) => a * 10 + b;
        }

        public static int Run(int x)
        {
            dynamic target = new C();
            dynamic arg = x == 0 ? (object)(short)2 : x > 0 ? (object)(long)x : x;
            try
            {
                return (int)target.Pick(b: arg, a: x++);
            }
            catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException)
            {
                return -77;
            }
        }
        """,
        """
        import { DynamicConvert, DynamicInvokeMember, DynamicRegisterMember } from "./bcl/DynamicModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, IsInstance } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Pick(a, b) {
            return Math.imul(a, 10) + b | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        DynamicRegisterMember(C.prototype, 1708, "Pick", "Pick", 1, null, ["System.Int32", "System.Int32"], [1, 1], "System.Int32", [["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"], ["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"]], null, null, false, "b\u0000a", args => [args[1], args[0]], false, null, -1);

        export function Run(x) {
          x = x | 0;
          let merged;
          const c = C.$new();
          if (x) {
            merged = x <= 0 ? Box("System.Int32", x, true) : Box("System.Int64", x, true);
          } else {
            merged = Box("System.Int16", 2, true);
          }
          const value = merged;
          try {
            const value2 = x;
            x = value2 + 1 | 0;
            return DynamicConvert(DynamicInvokeMember(c, "Pick", null, null, [value, value2], [null, "System.Int32"], null, "b\u0000a"), "System.Int32", 16, 1, null);
          } catch ($caught) {
            if (IsInstance($caught, "Microsoft.CSharp.RuntimeBinder.RuntimeBinderException") !== null) {
              return -77;
            } else
              throw $caught;
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ExpandedText() => Check(
        """
        sealed class C
        {
            public int Pick(params int[] values) => values.Sum();
        }

        public static int Run(int x)
        {
            dynamic target = new C();
            dynamic arg = x < 0 ? (object)"hi" : x;
            try
            {
                return (int)target.Pick(1, arg, x);
            }
            catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException)
            {
                return -77;
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { DynamicConvert, DynamicInvokeMember, DynamicRegisterMember } from "./bcl/DynamicModule.js";
        import { Sum } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, IsInstance } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Pick(values) {
            return Sum(values);
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        DynamicRegisterMember(C.prototype, 1708, "Pick", "Pick", 1, null, ["System.Int32", "System.Int32", "System.Int32"], [1, 1, 1], "System.Int32", [["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"], ["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"], ["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"]], null, null, false, null, (args, rest) => [rest], false, $array$int32, 3);

        export function Run(x) {
          x = x | 0;
          let value;
          const c = C.$new();
          value = x < 0 ? "hi" : Box("System.Int32", x, true);
          try {
            return DynamicConvert(DynamicInvokeMember(c, "Pick", null, null, [1, value, x], ["System.Int32", null, "System.Int32"], null), "System.Int32", 16, 1, null);
          } catch ($caught) {
            if (IsInstance($caught, "Microsoft.CSharp.RuntimeBinder.RuntimeBinderException") !== null) {
              return -77;
            } else
              throw $caught;
          }
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ExpandedNull() => Check(
        """
        sealed class C
        {
            public int Pick(params int[] values) => values.Sum();
        }

        public static int Run(int x)
        {
            dynamic target = new C();
            dynamic arg = x == 0 ? null : x;
            try
            {
                return (int)target.Pick(1, arg, x);
            }
            catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException)
            {
                return -77;
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { DynamicConvert, DynamicInvokeMember, DynamicRegisterMember } from "./bcl/DynamicModule.js";
        import { Sum } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, IsInstance } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Pick(values) {
            return Sum(values);
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        DynamicRegisterMember(C.prototype, 1708, "Pick", "Pick", 1, null, ["System.Int32", "System.Int32", "System.Int32"], [1, 1, 1], "System.Int32", [["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"], ["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"], ["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"]], null, null, false, null, (args, rest) => [rest], false, $array$int32, 3);

        export function Run(x) {
          x = x | 0;
          let value;
          const c = C.$new();
          value = x ? Box("System.Int32", x, true) : null;
          try {
            return DynamicConvert(DynamicInvokeMember(c, "Pick", null, null, [1, value, x], ["System.Int32", null, "System.Int32"], null), "System.Int32", 16, 1, null);
          } catch ($caught) {
            if (IsInstance($caught, "Microsoft.CSharp.RuntimeBinder.RuntimeBinderException") !== null) {
              return -77;
            } else
              throw $caught;
          }
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ExpandedNumeric() => Check(
        """
        sealed class C
        {
            public int Pick(params int[] values) => values.Sum();
        }

        public static int Run(int x)
        {
            dynamic target = new C();
            dynamic arg = x == 0 ? (object)(short)2 : x > 0 ? (object)(long)x : x;
            try
            {
                return (int)target.Pick(1, arg, x);
            }
            catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException)
            {
                return -77;
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { DynamicConvert, DynamicInvokeMember, DynamicRegisterMember } from "./bcl/DynamicModule.js";
        import { Sum } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, IsInstance } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Pick(values) {
            return Sum(values);
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        DynamicRegisterMember(C.prototype, 1708, "Pick", "Pick", 1, null, ["System.Int32", "System.Int32", "System.Int32"], [1, 1, 1], "System.Int32", [["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"], ["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"], ["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"]], null, null, false, null, (args, rest) => [rest], false, $array$int32, 3);

        export function Run(x) {
          x = x | 0;
          let merged;
          const c = C.$new();
          if (x) {
            merged = x <= 0 ? Box("System.Int32", x, true) : Box("System.Int64", x, true);
          } else {
            merged = Box("System.Int16", 2, true);
          }
          const value = merged;
          try {
            return DynamicConvert(DynamicInvokeMember(c, "Pick", null, null, [1, value, x], ["System.Int32", null, "System.Int32"], null), "System.Int32", 16, 1, null);
          } catch ($caught) {
            if (IsInstance($caught, "Microsoft.CSharp.RuntimeBinder.RuntimeBinderException") !== null) {
              return -77;
            } else
              throw $caught;
          }
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AmbiguousText() => Check(
        """
        sealed class C
        {
            public int Pick(string s) => 1;
            public int Pick(int[] a) => 2;
        }

        public static int Run(int x)
        {
            dynamic target = new C();
            dynamic arg = x < 0 ? (object)"hi" : x;
            try
            {
                return (int)target.Pick(arg);
            }
            catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException)
            {
                return -77;
            }
        }
        """,
        """
        import { DynamicConvert, DynamicInvokeMember, DynamicRegisterMember } from "./bcl/DynamicModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, IsInstance } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Pick$9f884534cc9d3c5a(s) {
            return 1;
          }
          Pick$748fc653d312806b(a) {
            return 2;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        DynamicRegisterMember(C.prototype, 1708, "Pick", "Pick$9f884534cc9d3c5a", 1, null, ["System.String"], [0], "System.Int32", null, null, null, false);

        DynamicRegisterMember(C.prototype, 1708, "Pick", "Pick$748fc653d312806b", 1, null, ["System.Int32[]"], [0], "System.Int32", null, null, null, false);

        export function Run(x) {
          x = x | 0;
          let value;
          const c = C.$new();
          value = x < 0 ? "hi" : Box("System.Int32", x, true);
          try {
            return DynamicConvert(DynamicInvokeMember(c, "Pick", null, null, [value], null, null), "System.Int32", 16, 1, null);
          } catch ($caught) {
            if (IsInstance($caught, "Microsoft.CSharp.RuntimeBinder.RuntimeBinderException") !== null) {
              return -77;
            } else
              throw $caught;
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AmbiguousNull() => Check(
        """
        sealed class C
        {
            public int Pick(string s) => 1;
            public int Pick(int[] a) => 2;
        }

        public static int Run(int x)
        {
            dynamic target = new C();
            dynamic arg = x == 0 ? null : x;
            try
            {
                return (int)target.Pick(arg);
            }
            catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException)
            {
                return -77;
            }
        }
        """,
        """
        import { DynamicConvert, DynamicInvokeMember, DynamicRegisterMember } from "./bcl/DynamicModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, IsInstance } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Pick$9f884534cc9d3c5a(s) {
            return 1;
          }
          Pick$748fc653d312806b(a) {
            return 2;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        DynamicRegisterMember(C.prototype, 1708, "Pick", "Pick$9f884534cc9d3c5a", 1, null, ["System.String"], [0], "System.Int32", null, null, null, false);

        DynamicRegisterMember(C.prototype, 1708, "Pick", "Pick$748fc653d312806b", 1, null, ["System.Int32[]"], [0], "System.Int32", null, null, null, false);

        export function Run(x) {
          x = x | 0;
          let value;
          const c = C.$new();
          value = x ? Box("System.Int32", x, true) : null;
          try {
            return DynamicConvert(DynamicInvokeMember(c, "Pick", null, null, [value], null, null), "System.Int32", 16, 1, null);
          } catch ($caught) {
            if (IsInstance($caught, "Microsoft.CSharp.RuntimeBinder.RuntimeBinderException") !== null) {
              return -77;
            } else
              throw $caught;
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AmbiguousNumeric() => Check(
        """
        sealed class C
        {
            public int Pick(string s) => 1;
            public int Pick(int[] a) => 2;
        }

        public static int Run(int x)
        {
            dynamic target = new C();
            dynamic arg = x == 0 ? (object)(short)2 : x > 0 ? (object)(long)x : x;
            try
            {
                return (int)target.Pick(arg);
            }
            catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException)
            {
                return -77;
            }
        }
        """,
        """
        import { DynamicConvert, DynamicInvokeMember, DynamicRegisterMember } from "./bcl/DynamicModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, IsInstance } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Pick$9f884534cc9d3c5a(s) {
            return 1;
          }
          Pick$748fc653d312806b(a) {
            return 2;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        DynamicRegisterMember(C.prototype, 1708, "Pick", "Pick$9f884534cc9d3c5a", 1, null, ["System.String"], [0], "System.Int32", null, null, null, false);

        DynamicRegisterMember(C.prototype, 1708, "Pick", "Pick$748fc653d312806b", 1, null, ["System.Int32[]"], [0], "System.Int32", null, null, null, false);

        export function Run(x) {
          x = x | 0;
          let merged;
          const c = C.$new();
          if (x) {
            merged = x <= 0 ? Box("System.Int32", x, true) : Box("System.Int64", x, true);
          } else {
            merged = Box("System.Int16", 2, true);
          }
          const value = merged;
          try {
            return DynamicConvert(DynamicInvokeMember(c, "Pick", null, null, [value], null, null), "System.Int32", 16, 1, null);
          } catch ($caught) {
            if (IsInstance($caught, "Microsoft.CSharp.RuntimeBinder.RuntimeBinderException") !== null) {
              return -77;
            } else
              throw $caught;
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task IndexerText() => Check(
        """
        sealed class C
        {
            public int this[int index] => index * 3;
            public int this[string key] => key.Length;
        }

        public static int Run(int x)
        {
            dynamic target = new C();
            dynamic arg = x < 0 ? (object)"hi" : x;
            try
            {
                return (int)target[arg];
            }
            catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException)
            {
                return -77;
            }
        }
        """,
        """
        import { DynamicConvert, DynamicGetIndex, DynamicRegisterMember } from "./bcl/DynamicModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, IsInstance } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          get_Item$3fd8a21ed4615512(index) {
            return Math.imul(index, 3);
          }
          get_Item$498aa31d8ec8013e(key) {
            return _108a0cebdc4430d6(key);
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        DynamicRegisterMember(C.prototype, 1706, "", "get_Item$3fd8a21ed4615512", 1, null, ["System.Int32"], [1], "System.Int32", [["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"]], null, null, false);

        DynamicRegisterMember(C.prototype, 1706, "", "get_Item$498aa31d8ec8013e", 1, null, ["System.String"], [0], "System.Int32", null, null, null, false);

        export function Run(x) {
          x = x | 0;
          let value;
          const c = C.$new();
          value = x < 0 ? "hi" : Box("System.Int32", x, true);
          try {
            return DynamicConvert(DynamicGetIndex(c, [value], null), "System.Int32", 16, 1, null);
          } catch ($caught) {
            if (IsInstance($caught, "Microsoft.CSharp.RuntimeBinder.RuntimeBinderException") !== null) {
              return -77;
            } else
              throw $caught;
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task IndexerNull() => Check(
        """
        sealed class C
        {
            public int this[int index] => index * 3;
            public int this[string key] => key.Length;
        }

        public static int Run(int x)
        {
            dynamic target = new C();
            dynamic arg = x == 0 ? null : x;
            try
            {
                return (int)target[arg];
            }
            catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException)
            {
                return -77;
            }
        }
        """,
        """
        import { DynamicConvert, DynamicGetIndex, DynamicRegisterMember } from "./bcl/DynamicModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, IsInstance } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          get_Item$3fd8a21ed4615512(index) {
            return Math.imul(index, 3);
          }
          get_Item$498aa31d8ec8013e(key) {
            return _108a0cebdc4430d6(key);
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        DynamicRegisterMember(C.prototype, 1706, "", "get_Item$3fd8a21ed4615512", 1, null, ["System.Int32"], [1], "System.Int32", [["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"]], null, null, false);

        DynamicRegisterMember(C.prototype, 1706, "", "get_Item$498aa31d8ec8013e", 1, null, ["System.String"], [0], "System.Int32", null, null, null, false);

        export function Run(x) {
          x = x | 0;
          let value;
          const c = C.$new();
          value = x ? Box("System.Int32", x, true) : null;
          try {
            return DynamicConvert(DynamicGetIndex(c, [value], null), "System.Int32", 16, 1, null);
          } catch ($caught) {
            if (IsInstance($caught, "Microsoft.CSharp.RuntimeBinder.RuntimeBinderException") !== null) {
              return -77;
            } else
              throw $caught;
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task IndexerNumeric() => Check(
        """
        sealed class C
        {
            public int this[int index] => index * 3;
            public int this[string key] => key.Length;
        }

        public static int Run(int x)
        {
            dynamic target = new C();
            dynamic arg = x == 0 ? (object)(short)2 : x > 0 ? (object)(long)x : x;
            try
            {
                return (int)target[arg];
            }
            catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException)
            {
                return -77;
            }
        }
        """,
        """
        import { DynamicConvert, DynamicGetIndex, DynamicRegisterMember } from "./bcl/DynamicModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, IsInstance } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          get_Item$3fd8a21ed4615512(index) {
            return Math.imul(index, 3);
          }
          get_Item$498aa31d8ec8013e(key) {
            return _108a0cebdc4430d6(key);
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        DynamicRegisterMember(C.prototype, 1706, "", "get_Item$3fd8a21ed4615512", 1, null, ["System.Int32"], [1], "System.Int32", [["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"]], null, null, false);

        DynamicRegisterMember(C.prototype, 1706, "", "get_Item$498aa31d8ec8013e", 1, null, ["System.String"], [0], "System.Int32", null, null, null, false);

        export function Run(x) {
          x = x | 0;
          let merged;
          const c = C.$new();
          if (x) {
            merged = x <= 0 ? Box("System.Int32", x, true) : Box("System.Int64", x, true);
          } else {
            merged = Box("System.Int16", 2, true);
          }
          const value = merged;
          try {
            return DynamicConvert(DynamicGetIndex(c, [value], null), "System.Int32", 16, 1, null);
          } catch ($caught) {
            if (IsInstance($caught, "Microsoft.CSharp.RuntimeBinder.RuntimeBinderException") !== null) {
              return -77;
            } else
              throw $caught;
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task WidenText() => Check(
        """
        sealed class C
        {
            public int Pick(long v) => (int)v + 1;
            public int Pick(double v) => (int)v + 2;
        }

        public static int Run(int x)
        {
            dynamic target = new C();
            dynamic arg = x < 0 ? (object)"hi" : x;
            try
            {
                return (int)target.Pick(arg);
            }
            catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException)
            {
                return -77;
            }
        }
        """,
        """
        import { DynamicConvert, DynamicInvokeMember, DynamicRegisterMember } from "./bcl/DynamicModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { Box, IsInstance } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Pick$a5314c339b58977b(v) {
            return (v | 0) + 1 | 0;
          }
          Pick$953505a14fc0e12b(v) {
            return FloatToInt32(v, -2147483648, 2147483647) + 2 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        DynamicRegisterMember(C.prototype, 1708, "Pick", "Pick$a5314c339b58977b", 1, null, ["System.Int64"], [1], "System.Int32", [[
          "System.Byte",
          "System.Char",
          "System.Int16",
          "System.Int32",
          "System.SByte",
          "System.UInt16",
          "System.UInt32"
        ]], null, null, false);

        DynamicRegisterMember(C.prototype, 1708, "Pick", "Pick$953505a14fc0e12b", 1, null, ["System.Double"], [1], "System.Int32", [[
          "System.Byte",
          "System.Char",
          "System.Int16",
          "System.Int32",
          "System.Int64",
          "System.IntPtr",
          "System.SByte",
          "System.Single",
          "System.UInt16",
          "System.UInt32",
          "System.UInt64",
          "System.UIntPtr"
        ]], null, null, false);

        export function Run(x) {
          x = x | 0;
          let value;
          const c = C.$new();
          value = x < 0 ? "hi" : Box("System.Int32", x, true);
          try {
            return DynamicConvert(DynamicInvokeMember(c, "Pick", null, null, [value], null, null), "System.Int32", 16, 1, null);
          } catch ($caught) {
            if (IsInstance($caught, "Microsoft.CSharp.RuntimeBinder.RuntimeBinderException") !== null) {
              return -77;
            } else
              throw $caught;
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task WidenNull() => Check(
        """
        sealed class C
        {
            public int Pick(long v) => (int)v + 1;
            public int Pick(double v) => (int)v + 2;
        }

        public static int Run(int x)
        {
            dynamic target = new C();
            dynamic arg = x == 0 ? null : x;
            try
            {
                return (int)target.Pick(arg);
            }
            catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException)
            {
                return -77;
            }
        }
        """,
        """
        import { DynamicConvert, DynamicInvokeMember, DynamicRegisterMember } from "./bcl/DynamicModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { Box, IsInstance } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Pick$a5314c339b58977b(v) {
            return (v | 0) + 1 | 0;
          }
          Pick$953505a14fc0e12b(v) {
            return FloatToInt32(v, -2147483648, 2147483647) + 2 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        DynamicRegisterMember(C.prototype, 1708, "Pick", "Pick$a5314c339b58977b", 1, null, ["System.Int64"], [1], "System.Int32", [[
          "System.Byte",
          "System.Char",
          "System.Int16",
          "System.Int32",
          "System.SByte",
          "System.UInt16",
          "System.UInt32"
        ]], null, null, false);

        DynamicRegisterMember(C.prototype, 1708, "Pick", "Pick$953505a14fc0e12b", 1, null, ["System.Double"], [1], "System.Int32", [[
          "System.Byte",
          "System.Char",
          "System.Int16",
          "System.Int32",
          "System.Int64",
          "System.IntPtr",
          "System.SByte",
          "System.Single",
          "System.UInt16",
          "System.UInt32",
          "System.UInt64",
          "System.UIntPtr"
        ]], null, null, false);

        export function Run(x) {
          x = x | 0;
          let value;
          const c = C.$new();
          value = x ? Box("System.Int32", x, true) : null;
          try {
            return DynamicConvert(DynamicInvokeMember(c, "Pick", null, null, [value], null, null), "System.Int32", 16, 1, null);
          } catch ($caught) {
            if (IsInstance($caught, "Microsoft.CSharp.RuntimeBinder.RuntimeBinderException") !== null) {
              return -77;
            } else
              throw $caught;
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task WidenNumeric() => Check(
        """
        sealed class C
        {
            public int Pick(long v) => (int)v + 1;
            public int Pick(double v) => (int)v + 2;
        }

        public static int Run(int x)
        {
            dynamic target = new C();
            dynamic arg = x == 0 ? (object)(short)2 : x > 0 ? (object)(long)x : x;
            try
            {
                return (int)target.Pick(arg);
            }
            catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException)
            {
                return -77;
            }
        }
        """,
        """
        import { DynamicConvert, DynamicInvokeMember, DynamicRegisterMember } from "./bcl/DynamicModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { Box, IsInstance } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Pick$a5314c339b58977b(v) {
            return (v | 0) + 1 | 0;
          }
          Pick$953505a14fc0e12b(v) {
            return FloatToInt32(v, -2147483648, 2147483647) + 2 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        DynamicRegisterMember(C.prototype, 1708, "Pick", "Pick$a5314c339b58977b", 1, null, ["System.Int64"], [1], "System.Int32", [[
          "System.Byte",
          "System.Char",
          "System.Int16",
          "System.Int32",
          "System.SByte",
          "System.UInt16",
          "System.UInt32"
        ]], null, null, false);

        DynamicRegisterMember(C.prototype, 1708, "Pick", "Pick$953505a14fc0e12b", 1, null, ["System.Double"], [1], "System.Int32", [[
          "System.Byte",
          "System.Char",
          "System.Int16",
          "System.Int32",
          "System.Int64",
          "System.IntPtr",
          "System.SByte",
          "System.Single",
          "System.UInt16",
          "System.UInt32",
          "System.UInt64",
          "System.UIntPtr"
        ]], null, null, false);

        export function Run(x) {
          x = x | 0;
          let merged;
          const c = C.$new();
          if (x) {
            merged = x <= 0 ? Box("System.Int32", x, true) : Box("System.Int64", x, true);
          } else {
            merged = Box("System.Int16", 2, true);
          }
          const value = merged;
          try {
            return DynamicConvert(DynamicInvokeMember(c, "Pick", null, null, [value], null, null), "System.Int32", 16, 1, null);
          } catch ($caught) {
            if (IsInstance($caught, "Microsoft.CSharp.RuntimeBinder.RuntimeBinderException") !== null) {
              return -77;
            } else
              throw $caught;
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConstrainedText() => Check(
        """
        sealed class C
        {
            public int Pick<T>(T v)
                where T : struct => v.GetHashCode();
        }

        public static int Run(int x)
        {
            dynamic target = new C();
            dynamic arg = x < 0 ? (object)"hi" : x;
            try
            {
                return (int)target.Pick(arg);
            }
            catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException)
            {
                return -77;
            }
        }
        """,
        """
        import { DynamicConvert, DynamicInvokeMember, DynamicRegisterMember } from "./bcl/DynamicModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, IsInstance } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Pick(v) {
            return v | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        DynamicRegisterMember(C.prototype, 1708, "Pick", null, 2, null, ["System.String"], [4], "System.Int32", null, ["System.String"], null, false);

        DynamicRegisterMember(C.prototype, 1708, "Pick", "Pick", 2, null, ["System.Int32"], [5], "System.Int32", [["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"]], ["System.Int32"], null, false);

        export function Run(x) {
          x = x | 0;
          let value;
          const c = C.$new();
          value = x < 0 ? "hi" : Box("System.Int32", x, true);
          try {
            return DynamicConvert(DynamicInvokeMember(c, "Pick", null, null, [value], null, null), "System.Int32", 16, 1, null);
          } catch ($caught) {
            if (IsInstance($caught, "Microsoft.CSharp.RuntimeBinder.RuntimeBinderException") !== null) {
              return -77;
            } else
              throw $caught;
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConstrainedNull() => Check(
        """
        sealed class C
        {
            public int Pick<T>(T v)
                where T : struct => v.GetHashCode();
        }

        public static int Run(int x)
        {
            dynamic target = new C();
            dynamic arg = x == 0 ? null : x;
            try
            {
                return (int)target.Pick(arg);
            }
            catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException)
            {
                return -77;
            }
        }
        """,
        """
        import { DynamicConvert, DynamicInvokeMember, DynamicRegisterMember } from "./bcl/DynamicModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, IsInstance } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Pick(v) {
            return v | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        DynamicRegisterMember(C.prototype, 1708, "Pick", "Pick", 2, null, ["System.Int32"], [5], "System.Int32", [["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"]], ["System.Int32"], null, false);

        export function Run(x) {
          x = x | 0;
          let value;
          const c = C.$new();
          value = x ? Box("System.Int32", x, true) : null;
          try {
            return DynamicConvert(DynamicInvokeMember(c, "Pick", null, null, [value], null, null), "System.Int32", 16, 1, null);
          } catch ($caught) {
            if (IsInstance($caught, "Microsoft.CSharp.RuntimeBinder.RuntimeBinderException") !== null) {
              return -77;
            } else
              throw $caught;
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConstrainedNumeric() => Check(
        """
        sealed class C
        {
            public int Pick<T>(T v)
                where T : struct => v.GetHashCode();
        }

        public static int Run(int x)
        {
            dynamic target = new C();
            dynamic arg = x == 0 ? (object)(short)2 : x > 0 ? (object)(long)x : x;
            try
            {
                return (int)target.Pick(arg);
            }
            catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException)
            {
                return -77;
            }
        }
        """,
        """
        import { DynamicConvert, DynamicInvokeMember, DynamicRegisterMember } from "./bcl/DynamicModule.js";
        import { WideHash } from "./bcl/HashCodeModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, IsInstance } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Pick(v) {
            return v | 0;
          }
          Pick$c4761a9982c271ec(v) {
            return v | 0;
          }
          Pick$af3fe63a358e8bb8(v) {
            return WideHash(v);
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        DynamicRegisterMember(C.prototype, 1708, "Pick", "Pick$c4761a9982c271ec", 2, null, ["System.Int32"], [5], "System.Int32", [["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"]], ["System.Int32"], null, false);

        DynamicRegisterMember(C.prototype, 1708, "Pick", "Pick$af3fe63a358e8bb8", 2, null, ["System.Int64"], [5], "System.Int32", [[
          "System.Byte",
          "System.Char",
          "System.Int16",
          "System.Int32",
          "System.SByte",
          "System.UInt16",
          "System.UInt32"
        ]], ["System.Int64"], null, false);

        DynamicRegisterMember(C.prototype, 1708, "Pick", "Pick", 2, null, ["System.Int16"], [5], "System.Int32", [["System.Byte", "System.SByte"]], ["System.Int16"], null, false);

        export function Run(x) {
          x = x | 0;
          let merged;
          const c = C.$new();
          if (x) {
            merged = x <= 0 ? Box("System.Int32", x, true) : Box("System.Int64", x, true);
          } else {
            merged = Box("System.Int16", 2, true);
          }
          const value = merged;
          try {
            return DynamicConvert(DynamicInvokeMember(c, "Pick", null, null, [value], null, null), "System.Int32", 16, 1, null);
          } catch ($caught) {
            if (IsInstance($caught, "Microsoft.CSharp.RuntimeBinder.RuntimeBinderException") !== null) {
              return -77;
            } else
              throw $caught;
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
