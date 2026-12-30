using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax.SourceCases;

public sealed class UnionValueTests : SyntaxTest
{
    [Fact]
    public Task Both() => Check(
        """
        public readonly union Choice(int, string);

        static int Read(Choice c) => c.Value switch
        {
            int n => n,
            string s => s.Length + 10,
            _ => -7
        };

        public static int Run(int x)
        {
            Choice v = x < 0 ? (Choice)"left" : (Choice)x;
            return Read(v);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, IsInstance, UnboxAny } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        class Choice {
          constructor() {
            RegisterType(this, ["Probe/Choice", "System.Runtime.CompilerServices.IUnion", "System.ValueType", "System.Object"], Choice.prototype, Choice.$copy);
          }
          $backing$Value = null;
          static $copy($source, $c) {
            $c ??= new Choice;
            $c.$backing$Value = $source.$backing$Value;
            return $c;
          }
          get_Value() {
            return this.$backing$Value;
          }
          static $new$fef4babf65c6f40b(value) {
            const $o = new Choice;
            $o.$ctor$fef4babf65c6f40b(value);
            return $o;
          }
          $ctor$fef4babf65c6f40b(value) {
            this.$backing$Value = Box("System.Int32", value, true);
          }
          static $new$c7516dbac5e79600(value) {
            const $o = new Choice;
            $o.$ctor$c7516dbac5e79600(value);
            return $o;
          }
          $ctor$c7516dbac5e79600(value) {
            this.$backing$Value = value;
          }
        }

        function Read(c) {
          let int32;
          let text;
          const value = c.get_Value();
          const int322 = IsInstance(value, "System.Int32");
          if ((int322 ?? null) !== null && (int32 = UnboxAny(int322, "System.Int32", true), 1)) {
            return int32;
          }
          const string = IsInstance(value, "System.String");
          return (string ?? null) !== null && (text = string, 1) ? _108a0cebdc4430d6(text) + 10 | 0 : -7;
        }
        export function Run(x) {
          x = x | 0;
          return Read(x >= 0 ? Choice.$new$fef4babf65c6f40b(x) : Choice.$new$c7516dbac5e79600("left"));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task Replace() => Check(
        """
        public readonly union Choice(int, string);

        static int Read(Choice c) => c.Value switch
        {
            int n => n,
            string s => s.Length + 10,
            _ => -7
        };

        public static int Run(int x)
        {
            Choice v = x < 0 ? (Choice)"left" : (Choice)x;
            int before = Read(v);
            v = x < 0 ? (Choice)x : (Choice)"next";
            return before * 10 + Read(v);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, Clone, IsInstance, UnboxAny } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        class Choice {
          constructor() {
            RegisterType(this, ["Probe/Choice", "System.Runtime.CompilerServices.IUnion", "System.ValueType", "System.Object"], Choice.prototype, Choice.$copy);
          }
          $backing$Value = null;
          static $copy($source, $c) {
            $c ??= new Choice;
            $c.$backing$Value = $source.$backing$Value;
            return $c;
          }
          get_Value() {
            return this.$backing$Value;
          }
          static $new$fef4babf65c6f40b(value) {
            const $o = new Choice;
            $o.$ctor$fef4babf65c6f40b(value);
            return $o;
          }
          $ctor$fef4babf65c6f40b(value) {
            this.$backing$Value = Box("System.Int32", value, true);
          }
          static $new$c7516dbac5e79600(value) {
            const $o = new Choice;
            $o.$ctor$c7516dbac5e79600(value);
            return $o;
          }
          $ctor$c7516dbac5e79600(value) {
            this.$backing$Value = value;
          }
        }

        function Read(c) {
          let int32;
          let text;
          const value = c.get_Value();
          const int322 = IsInstance(value, "System.Int32");
          if ((int322 ?? null) !== null && (int32 = UnboxAny(int322, "System.Int32", true), 1)) {
            return int32;
          }
          const string = IsInstance(value, "System.String");
          return (string ?? null) !== null && (text = string, 1) ? _108a0cebdc4430d6(text) + 10 | 0 : -7;
        }
        export function Run(x) {
          x = x | 0;
          const value = Read(Clone(x >= 0 ? Choice.$new$fef4babf65c6f40b(x) : Choice.$new$c7516dbac5e79600("left")));
          return Math.imul(value, 10) + Read(Clone(x >= 0 ? Choice.$new$c7516dbac5e79600("next") : Choice.$new$fef4babf65c6f40b(x))) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task Array() => Check(
        """
        public readonly union Choice(int, string);

        static int Read(Choice c) => c.Value switch
        {
            int n => n,
            string s => s.Length + 10,
            _ => -7
        };

        public static int Run(int x)
        {
            Choice v = x < 0 ? (Choice)"left" : (Choice)x;
            Choice[] values = [v, x, "hi"];
            return Read(values[0]) * 10 + Read(values[1]) + Read(values[2]);
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, Clone, IsInstance, UnboxAny } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        class Choice {
          constructor() {
            RegisterType(this, ["Probe/Choice", "System.Runtime.CompilerServices.IUnion", "System.ValueType", "System.Object"], Choice.prototype, Choice.$copy);
          }
          $backing$Value = null;
          static $copy($source, $c) {
            $c ??= new Choice;
            $c.$backing$Value = $source.$backing$Value;
            return $c;
          }
          get_Value() {
            return this.$backing$Value;
          }
          static $new$fef4babf65c6f40b(value) {
            const $o = new Choice;
            $o.$ctor$fef4babf65c6f40b(value);
            return $o;
          }
          $ctor$fef4babf65c6f40b(value) {
            this.$backing$Value = Box("System.Int32", value, true);
          }
          static $new$c7516dbac5e79600(value) {
            const $o = new Choice;
            $o.$ctor$c7516dbac5e79600(value);
            return $o;
          }
          $ctor$c7516dbac5e79600(value) {
            this.$backing$Value = value;
          }
        }

        function Read(c) {
          let int32;
          let text;
          const value = c.get_Value();
          const int322 = IsInstance(value, "System.Int32");
          if ((int322 ?? null) !== null && (int32 = UnboxAny(int322, "System.Int32", true), 1)) {
            return int32;
          }
          const string = IsInstance(value, "System.String");
          return (string ?? null) !== null && (text = string, 1) ? _108a0cebdc4430d6(text) + 10 | 0 : -7;
        }
        export function Run(x) {
          x = x | 0;
          const choice = Clone(x >= 0 ? Choice.$new$fef4babf65c6f40b(x) : Choice.$new$c7516dbac5e79600("left"));
          const array = CreateArray(null, 3, "Probe/Choice", () => new Choice);
          SetArrayElement(array, 0, choice, true);
          SetArrayElement(array, 1, Choice.$new$fef4babf65c6f40b(x), true);
          SetArrayElement(array, 2, Choice.$new$c7516dbac5e79600("hi"), true);
          return (Math.imul(Read(GetArrayElement(array, 0, true)), 10) + Read(GetArrayElement(array, 1, true)) | 0) + Read(GetArrayElement(array, 2, true)) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task Tuple() => Check(
        """
        public readonly union Choice(int, string);

        static int Read(Choice c) => c.Value switch
        {
            int n => n,
            string s => s.Length + 10,
            _ => -7
        };

        public static int Run(int x)
        {
            Choice v = x < 0 ? (Choice)"left" : (Choice)x;
            var pair = (v, x);
            return Read(pair.v) + pair.x;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, Clone, IsInstance, UnboxAny } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        class Choice {
          constructor() {
            RegisterType(this, ["Probe/Choice", "System.Runtime.CompilerServices.IUnion", "System.ValueType", "System.Object"], Choice.prototype, Choice.$copy);
          }
          $backing$Value = null;
          static $copy($source, $c) {
            $c ??= new Choice;
            $c.$backing$Value = $source.$backing$Value;
            return $c;
          }
          get_Value() {
            return this.$backing$Value;
          }
          static $new$fef4babf65c6f40b(value) {
            const $o = new Choice;
            $o.$ctor$fef4babf65c6f40b(value);
            return $o;
          }
          $ctor$fef4babf65c6f40b(value) {
            this.$backing$Value = Box("System.Int32", value, true);
          }
          static $new$c7516dbac5e79600(value) {
            const $o = new Choice;
            $o.$ctor$c7516dbac5e79600(value);
            return $o;
          }
          $ctor$c7516dbac5e79600(value) {
            this.$backing$Value = value;
          }
        }

        function Read(c) {
          let int32;
          let text;
          const value = c.get_Value();
          const int322 = IsInstance(value, "System.Int32");
          if ((int322 ?? null) !== null && (int32 = UnboxAny(int322, "System.Int32", true), 1)) {
            return int32;
          }
          const string = IsInstance(value, "System.String");
          return (string ?? null) !== null && (text = string, 1) ? _108a0cebdc4430d6(text) + 10 | 0 : -7;
        }
        export function Run(x) {
          x = x | 0;
          const value = TupleCreate("System.ValueTuple<Probe/Choice, System.Int32>", 1, [Clone(x >= 0 ? Choice.$new$fef4babf65c6f40b(x) : Choice.$new$c7516dbac5e79600("left")), x]);
          return Read(Clone(TupleGet(value, 1))) + TupleGet(value, 2) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task Box() => Check(
        """
        public readonly union Choice(int, string);

        static int Read(Choice c) => c.Value switch
        {
            int n => n,
            string s => s.Length + 10,
            _ => -7
        };

        public static int Run(int x)
        {
            Choice v = x < 0 ? (Choice)"left" : (Choice)x;
            object boxed = v;
            return Read((Choice)boxed);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, IsInstance, UnboxAny } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        class Choice {
          constructor() {
            RegisterType(this, ["Probe/Choice", "System.Runtime.CompilerServices.IUnion", "System.ValueType", "System.Object"], Choice.prototype, Choice.$copy);
          }
          $backing$Value = null;
          static $copy($source, $c) {
            $c ??= new Choice;
            $c.$backing$Value = $source.$backing$Value;
            return $c;
          }
          get_Value() {
            return this.$backing$Value;
          }
          static $new$fef4babf65c6f40b(value) {
            const $o = new Choice;
            $o.$ctor$fef4babf65c6f40b(value);
            return $o;
          }
          $ctor$fef4babf65c6f40b(value) {
            this.$backing$Value = Box("System.Int32", value, true);
          }
          static $new$c7516dbac5e79600(value) {
            const $o = new Choice;
            $o.$ctor$c7516dbac5e79600(value);
            return $o;
          }
          $ctor$c7516dbac5e79600(value) {
            this.$backing$Value = value;
          }
        }

        function Read(c) {
          let int32;
          let text;
          const value = c.get_Value();
          const int322 = IsInstance(value, "System.Int32");
          if ((int322 ?? null) !== null && (int32 = UnboxAny(int322, "System.Int32", true), 1)) {
            return int32;
          }
          const string = IsInstance(value, "System.String");
          return (string ?? null) !== null && (text = string, 1) ? _108a0cebdc4430d6(text) + 10 | 0 : -7;
        }
        export function Run(x) {
          x = x | 0;
          return Read(UnboxAny(Box("Probe/Choice", x >= 0 ? Choice.$new$fef4babf65c6f40b(x) : Choice.$new$c7516dbac5e79600("left"), true), "Probe/Choice", true));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task Lambda() => Check(
        """
        public readonly union Choice(int, string);

        static int Read(Choice c) => c.Value switch
        {
            int n => n,
            string s => s.Length + 10,
            _ => -7
        };

        public static int Run(int x)
        {
            Choice v = x < 0 ? (Choice)"left" : (Choice)x;
            Func<int> get = () => Read(v);
            int before = get();
            v = 7;
            return before * 11 + get();
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, Clone, EnsureNotNull, IsInstance, UnboxAny } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        class Probe$Closure2_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass2_0", "System.Object"], Probe$Closure2_0.prototype, null);
          }
          v = new Choice;
          static $new() {
            const $o = new Probe$Closure2_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            return Read(Clone(EnsureNotNull(this).v));
          }
        }

        class Choice {
          constructor() {
            RegisterType(this, ["Probe/Choice", "System.Runtime.CompilerServices.IUnion", "System.ValueType", "System.Object"], Choice.prototype, Choice.$copy);
          }
          $backing$Value = null;
          static $copy($source, $c) {
            $c ??= new Choice;
            $c.$backing$Value = $source.$backing$Value;
            return $c;
          }
          get_Value() {
            return this.$backing$Value;
          }
          static $new$fef4babf65c6f40b(value) {
            const $o = new Choice;
            $o.$ctor$fef4babf65c6f40b(value);
            return $o;
          }
          $ctor$fef4babf65c6f40b(value) {
            this.$backing$Value = Box("System.Int32", value, true);
          }
          static $new$c7516dbac5e79600(value) {
            const $o = new Choice;
            $o.$ctor$c7516dbac5e79600(value);
            return $o;
          }
          $ctor$c7516dbac5e79600(value) {
            this.$backing$Value = value;
          }
        }

        function Read(c) {
          let int32;
          let text;
          const value = c.get_Value();
          const int322 = IsInstance(value, "System.Int32");
          if ((int322 ?? null) !== null && (int32 = UnboxAny(int322, "System.Int32", true), 1)) {
            return int32;
          }
          const string = IsInstance(value, "System.String");
          return (string ?? null) !== null && (text = string, 1) ? _108a0cebdc4430d6(text) + 10 | 0 : -7;
        }
        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure2_0.$new();
          const value3 = value;
          const result = x >= 0 ? Choice.$new$fef4babf65c6f40b(x) : Choice.$new$c7516dbac5e79600("left");
          value3.v = Clone(result, value3.v);
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure2_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass2_0::<Run>b__0|32/0/0/int32|", "System.Func<System.Int32>", 1, 0);
          const value2 = callback();
          const choice = Choice.$new$fef4babf65c6f40b(7);
          value.v = Clone(choice, value.v);
          return Math.imul(value2, 11) + callback() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task Nullable() => Check(
        """
        public readonly union Choice(int, string);

        static int Read(Choice c) => c.Value switch
        {
            int n => n,
            string s => s.Length + 10,
            _ => -7
        };

        public static int Run(int x)
        {
            Choice v = x < 0 ? (Choice)"left" : (Choice)x;
            Choice? optional = x == 0 ? null : v;
            return optional.HasValue ? Read(optional.Value) : 9;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { NullableValue } from "./bcl/NullableModule.js";
        import { Box, Clone, CreateReference, IsInstance, UnboxAny } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        class Choice {
          constructor() {
            RegisterType(this, ["Probe/Choice", "System.Runtime.CompilerServices.IUnion", "System.ValueType", "System.Object"], Choice.prototype, Choice.$copy);
          }
          $backing$Value = null;
          static $copy($source, $c) {
            $c ??= new Choice;
            $c.$backing$Value = $source.$backing$Value;
            return $c;
          }
          get_Value() {
            return this.$backing$Value;
          }
          static $new$fef4babf65c6f40b(value) {
            const $o = new Choice;
            $o.$ctor$fef4babf65c6f40b(value);
            return $o;
          }
          $ctor$fef4babf65c6f40b(value) {
            this.$backing$Value = Box("System.Int32", value, true);
          }
          static $new$c7516dbac5e79600(value) {
            const $o = new Choice;
            $o.$ctor$c7516dbac5e79600(value);
            return $o;
          }
          $ctor$c7516dbac5e79600(value) {
            this.$backing$Value = value;
          }
        }

        function Read(c) {
          let int32;
          let text;
          const value = c.get_Value();
          const int322 = IsInstance(value, "System.Int32");
          if ((int322 ?? null) !== null && (int32 = UnboxAny(int322, "System.Int32", true), 1)) {
            return int32;
          }
          const string = IsInstance(value, "System.String");
          return (string ?? null) !== null && (text = string, 1) ? _108a0cebdc4430d6(text) + 10 | 0 : -7;
        }
        export function Run(x) {
          x = x | 0;
          let value = null;
          const choice = Clone(x >= 0 ? Choice.$new$fef4babf65c6f40b(x) : Choice.$new$c7516dbac5e79600("left"));
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const copy = Clone(x ? Clone(choice) : Choice.$new$c7516dbac5e79600(null));
          reference.set(copy);
          return (value ?? null) === null ? 9 : Read(Clone(NullableValue(value)));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task Generic() => Check(
        """
        public readonly union Choice(int, string);

        static int Read(Choice c) => c.Value switch
        {
            int n => n,
            string s => s.Length + 10,
            _ => -7
        };

        static T Pass<T>(T item) => item;

        public static int Run(int x)
        {
            Choice v = x < 0 ? (Choice)"left" : (Choice)x;
            return Read(Pass(v));
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, Clone, IsInstance, UnboxAny } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        class Choice {
          constructor() {
            RegisterType(this, ["Probe/Choice", "System.Runtime.CompilerServices.IUnion", "System.ValueType", "System.Object"], Choice.prototype, Choice.$copy);
          }
          $backing$Value = null;
          static $copy($source, $c) {
            $c ??= new Choice;
            $c.$backing$Value = $source.$backing$Value;
            return $c;
          }
          get_Value() {
            return this.$backing$Value;
          }
          static $new$fef4babf65c6f40b(value) {
            const $o = new Choice;
            $o.$ctor$fef4babf65c6f40b(value);
            return $o;
          }
          $ctor$fef4babf65c6f40b(value) {
            this.$backing$Value = Box("System.Int32", value, true);
          }
          static $new$c7516dbac5e79600(value) {
            const $o = new Choice;
            $o.$ctor$c7516dbac5e79600(value);
            return $o;
          }
          $ctor$c7516dbac5e79600(value) {
            this.$backing$Value = value;
          }
        }

        function Pass(item) {
          return Clone(item);
        }
        function Read(c) {
          let int32;
          let text;
          const value = c.get_Value();
          const int322 = IsInstance(value, "System.Int32");
          if ((int322 ?? null) !== null && (int32 = UnboxAny(int322, "System.Int32", true), 1)) {
            return int32;
          }
          const string = IsInstance(value, "System.String");
          return (string ?? null) !== null && (text = string, 1) ? _108a0cebdc4430d6(text) + 10 | 0 : -7;
        }
        export function Run(x) {
          x = x | 0;
          return Read(Clone(Pass(x >= 0 ? Choice.$new$fef4babf65c6f40b(x) : Choice.$new$c7516dbac5e79600("left"))));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task Async() => Check(
        """
        public readonly union Choice(int, string);

        static int Read(Choice c) => c.Value switch
        {
            int n => n,
            string s => s.Length + 10,
            _ => -7
        };

        public static async Task<int> Run(int x)
        {
            Choice v = x < 0 ? (Choice)"left" : (Choice)x;
            await Task.Yield();
            return Read(v);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, Clone, IsInstance, UnboxAny } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        class Choice {
          constructor() {
            RegisterType(this, ["Probe/Choice", "System.Runtime.CompilerServices.IUnion", "System.ValueType", "System.Object"], Choice.prototype, Choice.$copy);
          }
          $backing$Value = null;
          static $copy($source, $c) {
            $c ??= new Choice;
            $c.$backing$Value = $source.$backing$Value;
            return $c;
          }
          get_Value() {
            return this.$backing$Value;
          }
          static $new$fef4babf65c6f40b(value) {
            const $o = new Choice;
            $o.$ctor$fef4babf65c6f40b(value);
            return $o;
          }
          $ctor$fef4babf65c6f40b(value) {
            this.$backing$Value = Box("System.Int32", value, true);
          }
          static $new$c7516dbac5e79600(value) {
            const $o = new Choice;
            $o.$ctor$c7516dbac5e79600(value);
            return $o;
          }
          $ctor$c7516dbac5e79600(value) {
            this.$backing$Value = value;
          }
        }

        function Read(c) {
          let int32;
          let text;
          const value = c.get_Value();
          const int322 = IsInstance(value, "System.Int32");
          if ((int322 ?? null) !== null && (int32 = UnboxAny(int322, "System.Int32", true), 1)) {
            return int32;
          }
          const string = IsInstance(value, "System.String");
          return (string ?? null) !== null && (text = string, 1) ? _108a0cebdc4430d6(text) + 10 | 0 : -7;
        }
        export async function Run(x) {
          x = x | 0;
          const v = Clone(x >= 0 ? Choice.$new$fef4babf65c6f40b(x) : Choice.$new$c7516dbac5e79600("left"));
          await 0;
          return Read(Clone(v));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task Local() => Check(
        """
        public readonly union Choice(int, string);

        static int Read(Choice c) => c.Value switch
        {
            int n => n,
            string s => s.Length + 10,
            _ => -7
        };

        public static int Run(int x)
        {
            Choice v = x < 0 ? (Choice)"left" : (Choice)x;
            int Current() => Read(v);
            return Current() + x;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, Clone, CreateReference, IsInstance, StoreStructField, UnboxAny } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        class Probe$Closure2_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass2_0", "System.ValueType", "System.Object"], Probe$Closure2_0.prototype, Probe$Closure2_0.$copy);
          }
          v = new Choice;
          static $copy($source, $c) {
            $c ??= new Probe$Closure2_0;
            $c.v = Clone($source.v, $c.v);
            return $c;
          }
        }

        class Choice {
          constructor() {
            RegisterType(this, ["Probe/Choice", "System.Runtime.CompilerServices.IUnion", "System.ValueType", "System.Object"], Choice.prototype, Choice.$copy);
          }
          $backing$Value = null;
          static $copy($source, $c) {
            $c ??= new Choice;
            $c.$backing$Value = $source.$backing$Value;
            return $c;
          }
          get_Value() {
            return this.$backing$Value;
          }
          static $new$fef4babf65c6f40b(value) {
            const $o = new Choice;
            $o.$ctor$fef4babf65c6f40b(value);
            return $o;
          }
          $ctor$fef4babf65c6f40b(value) {
            this.$backing$Value = Box("System.Int32", value, true);
          }
          static $new$c7516dbac5e79600(value) {
            const $o = new Choice;
            $o.$ctor$c7516dbac5e79600(value);
            return $o;
          }
          $ctor$c7516dbac5e79600(value) {
            this.$backing$Value = value;
          }
        }

        function Read(c) {
          let int32;
          let text;
          const value = c.get_Value();
          const int322 = IsInstance(value, "System.Int32");
          if ((int322 ?? null) !== null && (int32 = UnboxAny(int322, "System.Int32", true), 1)) {
            return int32;
          }
          const string = IsInstance(value, "System.String");
          return (string ?? null) !== null && (text = string, 1) ? _108a0cebdc4430d6(text) + 10 | 0 : -7;
        }
        export function Run(x) {
          x = x | 0;
          function Current(arg0) {
            return Read(Clone(arg0.get().v));
          }
          let value = new Probe$Closure2_0;
          const reference = CreateReference(() => value, $v => {
            value = Clone($v, value);
          });
          const result = x >= 0 ? Choice.$new$fef4babf65c6f40b(x) : Choice.$new$c7516dbac5e79600("left");
          StoreStructField(reference.get(), "v", result);
          return Current(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task Field() => Check(
        """
        public readonly union Choice(int, string);

        static int Read(Choice c) => c.Value switch
        {
            int n => n,
            string s => s.Length + 10,
            _ => -7
        };

        sealed class Box
        {
            public Choice Item;
        }

        public static int Run(int x)
        {
            Choice v = x < 0 ? (Choice)"left" : (Choice)x;
            return Read(new Box { Item = v }.Item);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box as Box$1, Clone, IsInstance, UnboxAny } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.Object"], Box.prototype, null);
          }
          Item = new Choice;
          static $new() {
            const $o = new Box;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        class Choice {
          constructor() {
            RegisterType(this, ["Probe/Choice", "System.Runtime.CompilerServices.IUnion", "System.ValueType", "System.Object"], Choice.prototype, Choice.$copy);
          }
          $backing$Value = null;
          static $copy($source, $c) {
            $c ??= new Choice;
            $c.$backing$Value = $source.$backing$Value;
            return $c;
          }
          get_Value() {
            return this.$backing$Value;
          }
          static $new$fef4babf65c6f40b(value) {
            const $o = new Choice;
            $o.$ctor$fef4babf65c6f40b(value);
            return $o;
          }
          $ctor$fef4babf65c6f40b(value) {
            this.$backing$Value = Box$1("System.Int32", value, true);
          }
          static $new$c7516dbac5e79600(value) {
            const $o = new Choice;
            $o.$ctor$c7516dbac5e79600(value);
            return $o;
          }
          $ctor$c7516dbac5e79600(value) {
            this.$backing$Value = value;
          }
        }

        function Read(c) {
          let int32;
          let text;
          const value = c.get_Value();
          const int322 = IsInstance(value, "System.Int32");
          if ((int322 ?? null) !== null && (int32 = UnboxAny(int322, "System.Int32", true), 1)) {
            return int32;
          }
          const string = IsInstance(value, "System.String");
          return (string ?? null) !== null && (text = string, 1) ? _108a0cebdc4430d6(text) + 10 | 0 : -7;
        }
        export function Run(x) {
          x = x | 0;
          const choice = Clone(x >= 0 ? Choice.$new$fef4babf65c6f40b(x) : Choice.$new$c7516dbac5e79600("left"));
          const box = Box.$new();
          const value = Clone(choice);
          box.Item = Clone(value, box.Item);
          return Read(Clone(box.Item));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task Property() => Check(
        """
        public readonly union Choice(int, string);

        static int Read(Choice c) => c.Value switch
        {
            int n => n,
            string s => s.Length + 10,
            _ => -7
        };

        sealed class Box
        {
            public Choice Item { get; init; }
        }

        public static int Run(int x)
        {
            Choice v = x < 0 ? (Choice)"left" : (Choice)x;
            return Read(new Box { Item = v }.Item);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box as Box$1, Clone, IsInstance, UnboxAny } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.Object"], Box.prototype, null);
          }
          $backing$Item = new Choice;
          get_Item() {
            return Clone(this.$backing$Item);
          }
          set_Item(value) {
            const value2 = Clone(value);
            this.$backing$Item = Clone(value2, this.$backing$Item);
          }
          static $new() {
            const $o = new Box;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        class Choice {
          constructor() {
            RegisterType(this, ["Probe/Choice", "System.Runtime.CompilerServices.IUnion", "System.ValueType", "System.Object"], Choice.prototype, Choice.$copy);
          }
          $backing$Value = null;
          static $copy($source, $c) {
            $c ??= new Choice;
            $c.$backing$Value = $source.$backing$Value;
            return $c;
          }
          get_Value() {
            return this.$backing$Value;
          }
          static $new$fef4babf65c6f40b(value) {
            const $o = new Choice;
            $o.$ctor$fef4babf65c6f40b(value);
            return $o;
          }
          $ctor$fef4babf65c6f40b(value) {
            this.$backing$Value = Box$1("System.Int32", value, true);
          }
          static $new$c7516dbac5e79600(value) {
            const $o = new Choice;
            $o.$ctor$c7516dbac5e79600(value);
            return $o;
          }
          $ctor$c7516dbac5e79600(value) {
            this.$backing$Value = value;
          }
        }

        function Read(c) {
          let int32;
          let text;
          const value = c.get_Value();
          const int322 = IsInstance(value, "System.Int32");
          if ((int322 ?? null) !== null && (int32 = UnboxAny(int322, "System.Int32", true), 1)) {
            return int32;
          }
          const string = IsInstance(value, "System.String");
          return (string ?? null) !== null && (text = string, 1) ? _108a0cebdc4430d6(text) + 10 | 0 : -7;
        }
        export function Run(x) {
          x = x | 0;
          const choice = Clone(x >= 0 ? Choice.$new$fef4babf65c6f40b(x) : Choice.$new$c7516dbac5e79600("left"));
          const box = Box.$new();
          const value = Clone(choice);
          box.set_Item(value);
          return Read(Clone(box.get_Item()));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
