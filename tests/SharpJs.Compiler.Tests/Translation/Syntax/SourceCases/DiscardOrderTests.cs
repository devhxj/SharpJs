using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax.SourceCases;

public sealed class DiscardOrderTests : SyntaxTest
{
    [Fact]
    public Task DiscardFirst() => Check(
        """
        public static int Run(int x)
        {
            int Next() => ++x;
            var(_, a) = (Next(), Next());
            return a * 10 + x;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.x = $source.x;
            return $c;
          }
        }

        export function Run(x) {
          x = x | 0;
          function Next(arg0) {
            const value = arg0.get().x + 1 | 0;
            arg0.get().x = value | 0;
            return value;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          }));
          return Math.imul(Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })), 10) + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DiscardLast() => Check(
        """
        public static int Run(int x)
        {
            int Next() => ++x;
            var(a, _) = (Next(), Next());
            return a * 10 + x;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.x = $source.x;
            return $c;
          }
        }

        export function Run(x) {
          x = x | 0;
          function Next(arg0) {
            const value = arg0.get().x + 1 | 0;
            arg0.get().x = value | 0;
            return value;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          const value2 = Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          }));
          Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          }));
          return Math.imul(value2, 10) + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DiscardNested() => Check(
        """
        public static int Run(int x)
        {
            int Next() => ++x;
            var((_, a), _) = ((Next(), Next()), Next());
            return a * 10 + x;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.x = $source.x;
            return $c;
          }
        }

        export function Run(x) {
          x = x | 0;
          function Next(arg0) {
            const value = arg0.get().x + 1 | 0;
            arg0.get().x = value | 0;
            return value;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          }));
          const value2 = Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          }));
          Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          }));
          return Math.imul(value2, 10) + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AssignExisting() => Check(
        """
        public static int Run(int x)
        {
            int Next() => ++x;
            int a;
            (_, a) = (Next(), Next());
            return a * 10 + x;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.x = $source.x;
            return $c;
          }
        }

        export function Run(x) {
          x = x | 0;
          function Next(arg0) {
            const value = arg0.get().x + 1 | 0;
            arg0.get().x = value | 0;
            return value;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          }));
          return Math.imul(Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })), 10) + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task Repeat() => Check(
        """
        public static int Run(int x)
        {
            int Next() => ++x;
            var(_, a, _) = (Next(), Next(), Next());
            return a * 10 + x;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.x = $source.x;
            return $c;
          }
        }

        export function Run(x) {
          x = x | 0;
          function Next(arg0) {
            const value = arg0.get().x + 1 | 0;
            arg0.get().x = value | 0;
            return value;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          }));
          const value2 = Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          }));
          Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          }));
          return Math.imul(value2, 10) + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task Loop() => Check(
        """
        public static int Run(int x)
        {
            int Next() => ++x;
            int sum = 0;
            foreach (var(_, v)in new[]
            {
                (Next(), Next()),
                (Next(), Next())
            }

            )
                sum += v;
            return sum * 10 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.x = $source.x;
            return $c;
          }
        }

        export function Run(x) {
          x = x | 0;
          function Next(arg0) {
            const value = arg0.get().x + 1 | 0;
            arg0.get().x = value | 0;
            return value;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array = CreateArray(null, 2, "System.ValueTuple<System.Int32, System.Int32>", () => TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [0, 0]));
          SetArrayElement(array, 0, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })), Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          }))]), true);
          SetArrayElement(array, 1, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })), Next(CreateReference(() => value, $v => {
            value = Clone($v, value);
          }))]), true);
          for (let i = 0; i < (array.length | 0); i++) {
            total = total + TupleGet(GetArrayElement(array, i, false), 2) | 0;
          }
          return Math.imul(total, 10) + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task Out() => Check(
        """
        public static int Run(int x)
        {
            int Next() => ++x;
            void Both(out int a, out int b)
            {
                a = Next();
                b = Next();
            }

            Both(out _, out int y);
            return y * 10 + x;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.x = $source.x;
            return $c;
          }
        }

        export function Run(x) {
          x = x | 0;
          function Both(a, b, arg2) {
            const value2 = Next(arg2);
            a.set(value2 | 0);
            const value = Next(arg2);
            b.set(value | 0);
          }
          function Next(arg0) {
            const value = arg0.get().x + 1 | 0;
            arg0.get().x = value | 0;
            return value;
          }
          let value = new Probe$Closure0_0;
          let value2;
          let value3 = 0;
          value.x = x | 0;
          Both(CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }), CreateReference(() => value2, $v => {
            value2 = $v | 0;
          }), CreateReference(() => value, $v => {
            value = Clone($v, value);
          }));
          return Math.imul(value2, 10) + value.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
