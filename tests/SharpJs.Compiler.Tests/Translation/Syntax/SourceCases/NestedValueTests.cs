using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax.SourceCases;

public sealed class NestedValueTests : SyntaxTest
{
    [Fact]
    public Task ValueCopy() => Check(
        """
        struct Leaf
        {
            public int N;
            public int Next() => ++N;
        }

        struct Middle
        {
            public Leaf Child;
        }

        struct Box
        {
            public Middle Item;
        }

        static Box Make(int n) => new Box
        {
            Item = new Middle
            {
                Child = new Leaf
                {
                    N = n
                }
            }
        };

        public static int Run(int x)
        {
            Box a = Make(x);
            var copy = a;
            int r = copy.Item.Child.Next();
            return r * 31 + a.Item.Child.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          Item = new Middle;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.Item = Clone($source.Item, $c.Item);
            return $c;
          }
        }

        class Leaf {
          constructor() {
            RegisterType(this, ["Probe/Leaf", "System.ValueType", "System.Object"], Leaf.prototype, Leaf.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Leaf;
            $c.N = $source.N;
            return $c;
          }
          Next() {
            const value = this.N + 1 | 0;
            this.N = value | 0;
            return value;
          }
        }

        class Middle {
          constructor() {
            RegisterType(this, ["Probe/Middle", "System.ValueType", "System.Object"], Middle.prototype, Middle.$copy);
          }
          Child = new Leaf;
          static $copy($source, $c) {
            $c ??= new Middle;
            $c.Child = Clone($source.Child, $c.Child);
            return $c;
          }
        }

        function Make(n) {
          let box = new Box;
          let middle = new Middle;
          let leaf = new Leaf;
          leaf.N = n | 0;
          middle.Child = Clone(leaf, middle.Child);
          box.Item = Clone(middle, box.Item);
          return Clone(box);
        }
        export function Run(x) {
          x = x | 0;
          const box = Clone(Make(x));
          let box2 = Clone(box);
          return Math.imul(box2.Item.Child.Next(), 31) + box.Item.Child.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValueBox() => Check(
        """
        struct Leaf
        {
            public int N;
            public int Next() => ++N;
        }

        struct Middle
        {
            public Leaf Child;
        }

        struct Box
        {
            public Middle Item;
        }

        static Box Make(int n) => new Box
        {
            Item = new Middle
            {
                Child = new Leaf
                {
                    N = n
                }
            }
        };

        public static int Run(int x)
        {
            Box a = Make(x);
            object o = a;
            int r = ((Box)o).Item.Child.Next();
            return r * 31 + a.Item.Child.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box as Box$1, Clone, UnboxAny } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          Item = new Middle;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.Item = Clone($source.Item, $c.Item);
            return $c;
          }
        }

        class Leaf {
          constructor() {
            RegisterType(this, ["Probe/Leaf", "System.ValueType", "System.Object"], Leaf.prototype, Leaf.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Leaf;
            $c.N = $source.N;
            return $c;
          }
          Next() {
            const value = this.N + 1 | 0;
            this.N = value | 0;
            return value;
          }
        }

        class Middle {
          constructor() {
            RegisterType(this, ["Probe/Middle", "System.ValueType", "System.Object"], Middle.prototype, Middle.$copy);
          }
          Child = new Leaf;
          static $copy($source, $c) {
            $c ??= new Middle;
            $c.Child = Clone($source.Child, $c.Child);
            return $c;
          }
        }

        function Make(n) {
          let box = new Box;
          let middle = new Middle;
          let leaf = new Leaf;
          leaf.N = n | 0;
          middle.Child = Clone(leaf, middle.Child);
          box.Item = Clone(middle, box.Item);
          return Clone(box);
        }
        export function Run(x) {
          x = x | 0;
          const box = Clone(Make(x));
          let box2 = UnboxAny(Box$1("Probe/Box", box, true), "Probe/Box", true);
          return Math.imul(box2.Item.Child.Next(), 31) + box.Item.Child.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValueAlias() => Check(
        """
        struct Leaf
        {
            public int N;
            public int Next() => ++N;
        }

        struct Middle
        {
            public Leaf Child;
        }

        struct Box
        {
            public Middle Item;
        }

        static Box Make(int n) => new Box
        {
            Item = new Middle
            {
                Child = new Leaf
                {
                    N = n
                }
            }
        };

        public static int Run(int x)
        {
            Box a = Make(x);
            ref var slot = ref a.Item.Child.N;
            slot += 2;
            int r = a.Item.Child.Next();
            return r * 31 + a.Item.Child.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          Item = new Middle;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.Item = Clone($source.Item, $c.Item);
            return $c;
          }
        }

        class Leaf {
          constructor() {
            RegisterType(this, ["Probe/Leaf", "System.ValueType", "System.Object"], Leaf.prototype, Leaf.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Leaf;
            $c.N = $source.N;
            return $c;
          }
          Next() {
            const value = this.N + 1 | 0;
            this.N = value | 0;
            return value;
          }
        }

        class Middle {
          constructor() {
            RegisterType(this, ["Probe/Middle", "System.ValueType", "System.Object"], Middle.prototype, Middle.$copy);
          }
          Child = new Leaf;
          static $copy($source, $c) {
            $c ??= new Middle;
            $c.Child = Clone($source.Child, $c.Child);
            return $c;
          }
        }

        function Make(n) {
          let box = new Box;
          let middle = new Middle;
          let leaf = new Leaf;
          leaf.N = n | 0;
          middle.Child = Clone(leaf, middle.Child);
          box.Item = Clone(middle, box.Item);
          return Clone(box);
        }
        export function Run(x) {
          x = x | 0;
          let box = Clone(Make(x));
          box.Item.Child.N = box.Item.Child.N + 2 | 0;
          return Math.imul(box.Item.Child.Next(), 31) + box.Item.Child.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValueArray() => Check(
        """
        struct Leaf
        {
            public int N;
            public int Next() => ++N;
        }

        struct Middle
        {
            public Leaf Child;
        }

        struct Box
        {
            public Middle Item;
        }

        static Box Make(int n) => new Box
        {
            Item = new Middle
            {
                Child = new Leaf
                {
                    N = n
                }
            }
        };

        public static int Run(int x)
        {
            Box a = Make(x);
            var b = new[]
            {
                a
            };
            int r = b[0].Item.Child.Next();
            return r * 31 + a.Item.Child.N;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          Item = new Middle;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.Item = Clone($source.Item, $c.Item);
            return $c;
          }
        }

        class Leaf {
          constructor() {
            RegisterType(this, ["Probe/Leaf", "System.ValueType", "System.Object"], Leaf.prototype, Leaf.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Leaf;
            $c.N = $source.N;
            return $c;
          }
          Next() {
            const value = this.N + 1 | 0;
            this.N = value | 0;
            return value;
          }
        }

        class Middle {
          constructor() {
            RegisterType(this, ["Probe/Middle", "System.ValueType", "System.Object"], Middle.prototype, Middle.$copy);
          }
          Child = new Leaf;
          static $copy($source, $c) {
            $c ??= new Middle;
            $c.Child = Clone($source.Child, $c.Child);
            return $c;
          }
        }

        function Make(n) {
          let box = new Box;
          let middle = new Middle;
          let leaf = new Leaf;
          leaf.N = n | 0;
          middle.Child = Clone(leaf, middle.Child);
          box.Item = Clone(middle, box.Item);
          return Clone(box);
        }
        export function Run(x) {
          x = x | 0;
          const box = Clone(Make(x));
          const array = CreateArray(null, 1, "Probe/Box", () => new Box);
          SetArrayElement(array, 0, box, true);
          return Math.imul(GetArrayElement(array, 0, false).Item.Child.Next(), 31) + box.Item.Child.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValueReferenceArray() => Check(
        """
        struct Leaf
        {
            public int N;
            public int Next() => ++N;
        }

        struct Middle
        {
            public Leaf Child;
        }

        struct Box
        {
            public Middle Item;
        }

        static Box Make(int n) => new Box
        {
            Item = new Middle
            {
                Child = new Leaf
                {
                    N = n
                }
            }
        };

        public static int Run(int x)
        {
            Box a = Make(x);
            var b = new[]
            {
                a
            };
            ref var leaf = ref b[0].Item.Child;
            b[0] = Make(7);
            int r = leaf.Next() + b[0].Item.Child.N * 10;
            return r * 31 + a.Item.Child.N;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          Item = new Middle;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.Item = Clone($source.Item, $c.Item);
            return $c;
          }
        }

        class Leaf {
          constructor() {
            RegisterType(this, ["Probe/Leaf", "System.ValueType", "System.Object"], Leaf.prototype, Leaf.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Leaf;
            $c.N = $source.N;
            return $c;
          }
          Next() {
            const value = this.N + 1 | 0;
            this.N = value | 0;
            return value;
          }
        }

        class Middle {
          constructor() {
            RegisterType(this, ["Probe/Middle", "System.ValueType", "System.Object"], Middle.prototype, Middle.$copy);
          }
          Child = new Leaf;
          static $copy($source, $c) {
            $c ??= new Middle;
            $c.Child = Clone($source.Child, $c.Child);
            return $c;
          }
        }

        function Make(n) {
          let box = new Box;
          let middle = new Middle;
          let leaf = new Leaf;
          leaf.N = n | 0;
          middle.Child = Clone(leaf, middle.Child);
          box.Item = Clone(middle, box.Item);
          return Clone(box);
        }
        export function Run(x) {
          x = x | 0;
          const box = Clone(Make(x));
          const array = CreateArray(null, 1, "Probe/Box", () => new Box);
          SetArrayElement(array, 0, box, true);
          const child = GetArrayElement(array, 0, false).Item.Child;
          SetArrayElement(array, 0, Make(7), true);
          return Math.imul(child.Next() + Math.imul(GetArrayElement(array, 0, false).Item.Child.N, 10) | 0, 31) + box.Item.Child.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValueReadOnly() => Check(
        """
        struct Leaf
        {
            public int N;
            public int Next() => ++N;
        }

        struct Middle
        {
            public Leaf Child;
        }

        struct Box
        {
            public Middle Item;
        }

        static Box Make(int n) => new Box
        {
            Item = new Middle
            {
                Child = new Leaf
                {
                    N = n
                }
            }
        };

        static int Step(in Box item) => item.Item.Child.Next();

        public static int Run(int x)
        {
            Box a = Make(x);
            int r = Step(in a);
            return r * 31 + a.Item.Child.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          Item = new Middle;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.Item = Clone($source.Item, $c.Item);
            return $c;
          }
        }

        class Leaf {
          constructor() {
            RegisterType(this, ["Probe/Leaf", "System.ValueType", "System.Object"], Leaf.prototype, Leaf.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Leaf;
            $c.N = $source.N;
            return $c;
          }
          Next() {
            const value = this.N + 1 | 0;
            this.N = value | 0;
            return value;
          }
        }

        class Middle {
          constructor() {
            RegisterType(this, ["Probe/Middle", "System.ValueType", "System.Object"], Middle.prototype, Middle.$copy);
          }
          Child = new Leaf;
          static $copy($source, $c) {
            $c ??= new Middle;
            $c.Child = Clone($source.Child, $c.Child);
            return $c;
          }
        }

        function Make(n) {
          let box = new Box;
          let middle = new Middle;
          let leaf = new Leaf;
          leaf.N = n | 0;
          middle.Child = Clone(leaf, middle.Child);
          box.Item = Clone(middle, box.Item);
          return Clone(box);
        }
        export function Run(x) {
          x = x | 0;
          let box = Clone(Make(x));
          return Math.imul(Step(CreateReference(() => box, $v => {
            box = Clone($v, box);
          })), 31) + box.Item.Child.N | 0;
        }
        function Step(item) {
          let leaf = Clone(item.get().Item.Child);
          return leaf.Next();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValueWriteThrough() => Check(
        """
        struct Leaf
        {
            public int N;
            public int Next() => ++N;
        }

        struct Middle
        {
            public Leaf Child;
        }

        struct Box
        {
            public Middle Item;
        }

        static Box Make(int n) => new Box
        {
            Item = new Middle
            {
                Child = new Leaf
                {
                    N = n
                }
            }
        };

        static void Write(ref int n) => n += 2;

        public static int Run(int x)
        {
            Box a = Make(x);
            Write(ref a.Item.Child.N);
            int r = a.Item.Child.N;
            return r * 31 + a.Item.Child.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          Item = new Middle;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.Item = Clone($source.Item, $c.Item);
            return $c;
          }
        }

        class Leaf {
          constructor() {
            RegisterType(this, ["Probe/Leaf", "System.ValueType", "System.Object"], Leaf.prototype, Leaf.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Leaf;
            $c.N = $source.N;
            return $c;
          }
        }

        class Middle {
          constructor() {
            RegisterType(this, ["Probe/Middle", "System.ValueType", "System.Object"], Middle.prototype, Middle.$copy);
          }
          Child = new Leaf;
          static $copy($source, $c) {
            $c ??= new Middle;
            $c.Child = Clone($source.Child, $c.Child);
            return $c;
          }
        }

        function Make(n) {
          let box = new Box;
          let middle = new Middle;
          let leaf = new Leaf;
          leaf.N = n | 0;
          middle.Child = Clone(leaf, middle.Child);
          box.Item = Clone(middle, box.Item);
          return Clone(box);
        }
        export function Run(x) {
          x = x | 0;
          let box = Clone(Make(x));
          Write(CreateReference(() => box.Item.Child.N, $v => {
            box.Item.Child.N = $v | 0;
          }));
          return Math.imul(box.Item.Child.N, 31) + box.Item.Child.N | 0;
        }
        function Write(n) {
          const value = n.get();
          n.set(value + 2 | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValueReplace() => Check(
        """
        struct Leaf
        {
            public int N;
            public int Next() => ++N;
        }

        struct Middle
        {
            public Leaf Child;
        }

        struct Box
        {
            public Middle Item;
        }

        static Box Make(int n) => new Box
        {
            Item = new Middle
            {
                Child = new Leaf
                {
                    N = n
                }
            }
        };

        public static int Run(int x)
        {
            Box a = Make(x);
            ref int n = ref a.Item.Child.N;
            a = Make(7);
            int r = ++n;
            return r * 31 + a.Item.Child.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          Item = new Middle;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.Item = Clone($source.Item, $c.Item);
            return $c;
          }
        }

        class Leaf {
          constructor() {
            RegisterType(this, ["Probe/Leaf", "System.ValueType", "System.Object"], Leaf.prototype, Leaf.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Leaf;
            $c.N = $source.N;
            return $c;
          }
        }

        class Middle {
          constructor() {
            RegisterType(this, ["Probe/Middle", "System.ValueType", "System.Object"], Middle.prototype, Middle.$copy);
          }
          Child = new Leaf;
          static $copy($source, $c) {
            $c ??= new Middle;
            $c.Child = Clone($source.Child, $c.Child);
            return $c;
          }
        }

        function Make(n) {
          let box = new Box;
          let middle = new Middle;
          let leaf = new Leaf;
          leaf.N = n | 0;
          middle.Child = Clone(leaf, middle.Child);
          box.Item = Clone(middle, box.Item);
          return Clone(box);
        }
        export function Run(x) {
          x = x | 0;
          let box = Clone(Make(x));
          box = Clone(Make(7), box);
          const value = box.Item.Child.N + 1 | 0;
          box.Item.Child.N = value | 0;
          return Math.imul(value, 31) + box.Item.Child.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValueTuple() => Check(
        """
        struct Leaf
        {
            public int N;
            public int Next() => ++N;
        }

        struct Middle
        {
            public Leaf Child;
        }

        struct Box
        {
            public Middle Item;
        }

        static Box Make(int n) => new Box
        {
            Item = new Middle
            {
                Child = new Leaf
                {
                    N = n
                }
            }
        };

        public static int Run(int x)
        {
            Box a = Make(x);
            var p = (a, x);
            int r = p.a.Item.Child.Next();
            return r * 31 + a.Item.Child.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          Item = new Middle;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.Item = Clone($source.Item, $c.Item);
            return $c;
          }
        }

        class Leaf {
          constructor() {
            RegisterType(this, ["Probe/Leaf", "System.ValueType", "System.Object"], Leaf.prototype, Leaf.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Leaf;
            $c.N = $source.N;
            return $c;
          }
          Next() {
            const value = this.N + 1 | 0;
            this.N = value | 0;
            return value;
          }
        }

        class Middle {
          constructor() {
            RegisterType(this, ["Probe/Middle", "System.ValueType", "System.Object"], Middle.prototype, Middle.$copy);
          }
          Child = new Leaf;
          static $copy($source, $c) {
            $c ??= new Middle;
            $c.Child = Clone($source.Child, $c.Child);
            return $c;
          }
        }

        function Make(n) {
          let box = new Box;
          let middle = new Middle;
          let leaf = new Leaf;
          leaf.N = n | 0;
          middle.Child = Clone(leaf, middle.Child);
          box.Item = Clone(middle, box.Item);
          return Clone(box);
        }
        export function Run(x) {
          x = x | 0;
          const box = Clone(Make(x));
          let value = TupleCreate("System.ValueTuple<Probe/Box, System.Int32>", 1, [Clone(box), x]);
          return Math.imul(TupleGet(value, 1).Item.Child.Next(), 31) + box.Item.Child.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValueList() => Check(
        """
        struct Leaf
        {
            public int N;
            public int Next() => ++N;
        }

        struct Middle
        {
            public Leaf Child;
        }

        struct Box
        {
            public Middle Item;
        }

        static Box Make(int n) => new Box
        {
            Item = new Middle
            {
                Child = new Leaf
                {
                    N = n
                }
            }
        };

        public static int Run(int x)
        {
            Box a = Make(x);
            var b = new List<Box>
            {
                a
            };
            int r = b[0].Item.Child.Next();
            return r * 31 + a.Item.Child.N;
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          Item = new Middle;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.Item = Clone($source.Item, $c.Item);
            return $c;
          }
        }

        class Leaf {
          constructor() {
            RegisterType(this, ["Probe/Leaf", "System.ValueType", "System.Object"], Leaf.prototype, Leaf.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Leaf;
            $c.N = $source.N;
            return $c;
          }
          Next() {
            const value = this.N + 1 | 0;
            this.N = value | 0;
            return value;
          }
        }

        class Middle {
          constructor() {
            RegisterType(this, ["Probe/Middle", "System.ValueType", "System.Object"], Middle.prototype, Middle.$copy);
          }
          Child = new Leaf;
          static $copy($source, $c) {
            $c ??= new Middle;
            $c.Child = Clone($source.Child, $c.Child);
            return $c;
          }
        }

        function Make(n) {
          let box = new Box;
          let middle = new Middle;
          let leaf = new Leaf;
          leaf.N = n | 0;
          middle.Child = Clone(leaf, middle.Child);
          box.Item = Clone(middle, box.Item);
          return Clone(box);
        }
        export function Run(x) {
          x = x | 0;
          const box = Clone(Make(x));
          const value = Create("System.Collections.Generic.List<Probe/Box>", "Probe/Box");
          Add(value, Clone(box));
          let box2 = Clone(GetItem(value, 0));
          return Math.imul(box2.Item.Child.Next(), 31) + box.Item.Child.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValueClosure() => Check(
        """
        struct Leaf
        {
            public int N;
            public int Next() => ++N;
        }

        struct Middle
        {
            public Leaf Child;
        }

        struct Box
        {
            public Middle Item;
        }

        static Box Make(int n) => new Box
        {
            Item = new Middle
            {
                Child = new Leaf
                {
                    N = n
                }
            }
        };

        public static int Run(int x)
        {
            Box a = Make(x);
            Func<int> next = () => a.Item.Child.Next();
            int r = next() * 10 + next();
            return r * 31 + a.Item.Child.N;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure4_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass4_0", "System.Object"], Probe$Closure4_0.prototype, null);
          }
          a = new Box;
          static $new() {
            const $o = new Probe$Closure4_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            return EnsureNotNull(this).a.Item.Child.Next();
          }
        }

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          Item = new Middle;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.Item = Clone($source.Item, $c.Item);
            return $c;
          }
        }

        class Leaf {
          constructor() {
            RegisterType(this, ["Probe/Leaf", "System.ValueType", "System.Object"], Leaf.prototype, Leaf.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Leaf;
            $c.N = $source.N;
            return $c;
          }
          Next() {
            const value = this.N + 1 | 0;
            this.N = value | 0;
            return value;
          }
        }

        class Middle {
          constructor() {
            RegisterType(this, ["Probe/Middle", "System.ValueType", "System.Object"], Middle.prototype, Middle.$copy);
          }
          Child = new Leaf;
          static $copy($source, $c) {
            $c ??= new Middle;
            $c.Child = Clone($source.Child, $c.Child);
            return $c;
          }
        }

        function Make(n) {
          let box = new Box;
          let middle = new Middle;
          let leaf = new Leaf;
          leaf.N = n | 0;
          middle.Child = Clone(leaf, middle.Child);
          box.Item = Clone(middle, box.Item);
          return Clone(box);
        }
        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure4_0.$new();
          const value2 = Clone(Make(x));
          value.a = Clone(value2, value.a);
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure4_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass4_0::<Run>b__0|32/0/0/int32|", "System.Func<System.Int32>", 1, 0);
          return Math.imul(Math.imul(callback(), 10) + callback() | 0, 31) + value.a.Item.Child.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValueDelegate() => Check(
        """
        struct Leaf
        {
            public int N;
            public int Next() => ++N;
        }

        struct Middle
        {
            public Leaf Child;
        }

        struct Box
        {
            public Middle Item;
        }

        static Box Make(int n) => new Box
        {
            Item = new Middle
            {
                Child = new Leaf
                {
                    N = n
                }
            }
        };

        public static int Run(int x)
        {
            Box a = Make(x);
            Func<int> next = a.Item.Child.Next;
            int r = next() * 10 + next();
            return r * 31 + a.Item.Child.N;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box as Box$1, Clone, UnboxReference } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          Item = new Middle;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.Item = Clone($source.Item, $c.Item);
            return $c;
          }
        }

        class Leaf {
          constructor() {
            RegisterType(this, ["Probe/Leaf", "System.ValueType", "System.Object"], Leaf.prototype, Leaf.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Leaf;
            $c.N = $source.N;
            return $c;
          }
          Next() {
            const value = this.N + 1 | 0;
            this.N = value | 0;
            return value;
          }
        }

        class Middle {
          constructor() {
            RegisterType(this, ["Probe/Middle", "System.ValueType", "System.Object"], Middle.prototype, Middle.$copy);
          }
          Child = new Leaf;
          static $copy($source, $c) {
            $c ??= new Middle;
            $c.Child = Clone($source.Child, $c.Child);
            return $c;
          }
        }

        function Make(n) {
          let box = new Box;
          let middle = new Middle;
          let leaf = new Leaf;
          leaf.N = n | 0;
          middle.Child = Clone(leaf, middle.Child);
          box.Item = Clone(middle, box.Item);
          return Clone(box);
        }
        export function Run(x) {
          x = x | 0;
          const box = Clone(Make(x));
          const callback = CreateDelegate(Box$1("Probe/Leaf", box.Item.Child, true), $t => {
            const $v0 = UnboxReference($t, "Probe/Leaf");
            return $v0.get().Next();
          }, "[Example]Probe/Leaf::Next|32/0/0/int32|", "System.Func<System.Int32>", 1, 0);
          return Math.imul(Math.imul(callback(), 10) + callback() | 0, 31) + box.Item.Child.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ReferenceCopy() => Check(
        """
        struct Leaf
        {
            public int N;
            public int Next() => ++N;
        }

        struct Middle
        {
            public Leaf Child;
        }

        class Box
        {
            public Middle Item;
        }

        static Box Make(int n) => new Box
        {
            Item = new Middle
            {
                Child = new Leaf
                {
                    N = n
                }
            }
        };

        public static int Run(int x)
        {
            Box a = Make(x);
            var copy = a;
            int r = copy.Item.Child.Next();
            return r * 31 + a.Item.Child.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.Object"], Box.prototype, null);
          }
          Item = new Middle;
          static $new() {
            const $o = new Box;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        class Leaf {
          constructor() {
            RegisterType(this, ["Probe/Leaf", "System.ValueType", "System.Object"], Leaf.prototype, Leaf.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Leaf;
            $c.N = $source.N;
            return $c;
          }
          Next() {
            const value = this.N + 1 | 0;
            this.N = value | 0;
            return value;
          }
        }

        class Middle {
          constructor() {
            RegisterType(this, ["Probe/Middle", "System.ValueType", "System.Object"], Middle.prototype, Middle.$copy);
          }
          Child = new Leaf;
          static $copy($source, $c) {
            $c ??= new Middle;
            $c.Child = Clone($source.Child, $c.Child);
            return $c;
          }
        }

        function Make(n) {
          const box = Box.$new();
          let middle = new Middle;
          let leaf = new Leaf;
          leaf.N = n | 0;
          middle.Child = Clone(leaf, middle.Child);
          const value = Clone(middle);
          box.Item = Clone(value, box.Item);
          return box;
        }
        export function Run(x) {
          x = x | 0;
          const value = Make(x);
          return Math.imul(EnsureNotNull(value).Item.Child.Next(), 31) + EnsureNotNull(value).Item.Child.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ReferenceBox() => Check(
        """
        struct Leaf
        {
            public int N;
            public int Next() => ++N;
        }

        struct Middle
        {
            public Leaf Child;
        }

        class Box
        {
            public Middle Item;
        }

        static Box Make(int n) => new Box
        {
            Item = new Middle
            {
                Child = new Leaf
                {
                    N = n
                }
            }
        };

        public static int Run(int x)
        {
            Box a = Make(x);
            object o = a;
            int r = ((Box)o).Item.Child.Next();
            return r * 31 + a.Item.Child.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass, Clone, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.Object"], Box.prototype, null);
          }
          Item = new Middle;
          static $new() {
            const $o = new Box;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        class Leaf {
          constructor() {
            RegisterType(this, ["Probe/Leaf", "System.ValueType", "System.Object"], Leaf.prototype, Leaf.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Leaf;
            $c.N = $source.N;
            return $c;
          }
          Next() {
            const value = this.N + 1 | 0;
            this.N = value | 0;
            return value;
          }
        }

        class Middle {
          constructor() {
            RegisterType(this, ["Probe/Middle", "System.ValueType", "System.Object"], Middle.prototype, Middle.$copy);
          }
          Child = new Leaf;
          static $copy($source, $c) {
            $c ??= new Middle;
            $c.Child = Clone($source.Child, $c.Child);
            return $c;
          }
        }

        function Make(n) {
          const box = Box.$new();
          let middle = new Middle;
          let leaf = new Leaf;
          leaf.N = n | 0;
          middle.Child = Clone(leaf, middle.Child);
          const value = Clone(middle);
          box.Item = Clone(value, box.Item);
          return box;
        }
        export function Run(x) {
          x = x | 0;
          const value = Make(x);
          return Math.imul(EnsureNotNull(CastClass(value, "Probe/Box")).Item.Child.Next(), 31) + EnsureNotNull(value).Item.Child.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ReferenceAlias() => Check(
        """
        struct Leaf
        {
            public int N;
            public int Next() => ++N;
        }

        struct Middle
        {
            public Leaf Child;
        }

        class Box
        {
            public Middle Item;
        }

        static Box Make(int n) => new Box
        {
            Item = new Middle
            {
                Child = new Leaf
                {
                    N = n
                }
            }
        };

        public static int Run(int x)
        {
            Box a = Make(x);
            ref var slot = ref a.Item.Child.N;
            slot += 2;
            int r = a.Item.Child.Next();
            return r * 31 + a.Item.Child.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.Object"], Box.prototype, null);
          }
          Item = new Middle;
          static $new() {
            const $o = new Box;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        class Leaf {
          constructor() {
            RegisterType(this, ["Probe/Leaf", "System.ValueType", "System.Object"], Leaf.prototype, Leaf.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Leaf;
            $c.N = $source.N;
            return $c;
          }
          Next() {
            const value = this.N + 1 | 0;
            this.N = value | 0;
            return value;
          }
        }

        class Middle {
          constructor() {
            RegisterType(this, ["Probe/Middle", "System.ValueType", "System.Object"], Middle.prototype, Middle.$copy);
          }
          Child = new Leaf;
          static $copy($source, $c) {
            $c ??= new Middle;
            $c.Child = Clone($source.Child, $c.Child);
            return $c;
          }
        }

        function Make(n) {
          const box = Box.$new();
          let middle = new Middle;
          let leaf = new Leaf;
          leaf.N = n | 0;
          middle.Child = Clone(leaf, middle.Child);
          const value = Clone(middle);
          box.Item = Clone(value, box.Item);
          return box;
        }
        export function Run(x) {
          x = x | 0;
          const value = Make(x);
          const child = EnsureNotNull(value).Item.Child;
          child.N = child.N + 2 | 0;
          return Math.imul(EnsureNotNull(value).Item.Child.Next(), 31) + EnsureNotNull(value).Item.Child.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ReferenceArray() => Check(
        """
        struct Leaf
        {
            public int N;
            public int Next() => ++N;
        }

        struct Middle
        {
            public Leaf Child;
        }

        class Box
        {
            public Middle Item;
        }

        static Box Make(int n) => new Box
        {
            Item = new Middle
            {
                Child = new Leaf
                {
                    N = n
                }
            }
        };

        public static int Run(int x)
        {
            Box a = Make(x);
            var b = new[]
            {
                a
            };
            int r = b[0].Item.Child.Next();
            return r * 31 + a.Item.Child.N;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.Object"], Box.prototype, null);
          }
          Item = new Middle;
          static $new() {
            const $o = new Box;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        class Leaf {
          constructor() {
            RegisterType(this, ["Probe/Leaf", "System.ValueType", "System.Object"], Leaf.prototype, Leaf.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Leaf;
            $c.N = $source.N;
            return $c;
          }
          Next() {
            const value = this.N + 1 | 0;
            this.N = value | 0;
            return value;
          }
        }

        class Middle {
          constructor() {
            RegisterType(this, ["Probe/Middle", "System.ValueType", "System.Object"], Middle.prototype, Middle.$copy);
          }
          Child = new Leaf;
          static $copy($source, $c) {
            $c ??= new Middle;
            $c.Child = Clone($source.Child, $c.Child);
            return $c;
          }
        }

        function Make(n) {
          const box = Box.$new();
          let middle = new Middle;
          let leaf = new Leaf;
          leaf.N = n | 0;
          middle.Child = Clone(leaf, middle.Child);
          const value = Clone(middle);
          box.Item = Clone(value, box.Item);
          return box;
        }
        export function Run(x) {
          x = x | 0;
          const value = Make(x);
          const array = CreateArray(null, 1, "Probe/Box", null);
          SetArrayElement(array, 0, value, false);
          return Math.imul(EnsureNotNull(GetArrayElement(array, 0, false)).Item.Child.Next(), 31) + EnsureNotNull(value).Item.Child.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ReferenceReferenceArray() => Check(
        """
        struct Leaf
        {
            public int N;
            public int Next() => ++N;
        }

        struct Middle
        {
            public Leaf Child;
        }

        class Box
        {
            public Middle Item;
        }

        static Box Make(int n) => new Box
        {
            Item = new Middle
            {
                Child = new Leaf
                {
                    N = n
                }
            }
        };

        public static int Run(int x)
        {
            Box a = Make(x);
            var b = new[]
            {
                a
            };
            ref var leaf = ref b[0].Item.Child;
            b[0] = Make(7);
            int r = leaf.Next() + b[0].Item.Child.N * 10;
            return r * 31 + a.Item.Child.N;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.Object"], Box.prototype, null);
          }
          Item = new Middle;
          static $new() {
            const $o = new Box;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        class Leaf {
          constructor() {
            RegisterType(this, ["Probe/Leaf", "System.ValueType", "System.Object"], Leaf.prototype, Leaf.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Leaf;
            $c.N = $source.N;
            return $c;
          }
          Next() {
            const value = this.N + 1 | 0;
            this.N = value | 0;
            return value;
          }
        }

        class Middle {
          constructor() {
            RegisterType(this, ["Probe/Middle", "System.ValueType", "System.Object"], Middle.prototype, Middle.$copy);
          }
          Child = new Leaf;
          static $copy($source, $c) {
            $c ??= new Middle;
            $c.Child = Clone($source.Child, $c.Child);
            return $c;
          }
        }

        function Make(n) {
          const box = Box.$new();
          let middle = new Middle;
          let leaf = new Leaf;
          leaf.N = n | 0;
          middle.Child = Clone(leaf, middle.Child);
          const value = Clone(middle);
          box.Item = Clone(value, box.Item);
          return box;
        }
        export function Run(x) {
          x = x | 0;
          const value = Make(x);
          const array = CreateArray(null, 1, "Probe/Box", null);
          SetArrayElement(array, 0, value, false);
          const child = EnsureNotNull(GetArrayElement(array, 0, false)).Item.Child;
          SetArrayElement(array, 0, Make(7), false);
          return Math.imul(child.Next() + Math.imul(EnsureNotNull(GetArrayElement(array, 0, false)).Item.Child.N, 10) | 0, 31) + EnsureNotNull(value).Item.Child.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ReferenceReadOnly() => Check(
        """
        struct Leaf
        {
            public int N;
            public int Next() => ++N;
        }

        struct Middle
        {
            public Leaf Child;
        }

        class Box
        {
            public Middle Item;
        }

        static Box Make(int n) => new Box
        {
            Item = new Middle
            {
                Child = new Leaf
                {
                    N = n
                }
            }
        };

        static int Step(in Box item) => item.Item.Child.Next();

        public static int Run(int x)
        {
            Box a = Make(x);
            int r = Step(in a);
            return r * 31 + a.Item.Child.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.Object"], Box.prototype, null);
          }
          Item = new Middle;
          static $new() {
            const $o = new Box;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        class Leaf {
          constructor() {
            RegisterType(this, ["Probe/Leaf", "System.ValueType", "System.Object"], Leaf.prototype, Leaf.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Leaf;
            $c.N = $source.N;
            return $c;
          }
          Next() {
            const value = this.N + 1 | 0;
            this.N = value | 0;
            return value;
          }
        }

        class Middle {
          constructor() {
            RegisterType(this, ["Probe/Middle", "System.ValueType", "System.Object"], Middle.prototype, Middle.$copy);
          }
          Child = new Leaf;
          static $copy($source, $c) {
            $c ??= new Middle;
            $c.Child = Clone($source.Child, $c.Child);
            return $c;
          }
        }

        function Make(n) {
          const box = Box.$new();
          let middle = new Middle;
          let leaf = new Leaf;
          leaf.N = n | 0;
          middle.Child = Clone(leaf, middle.Child);
          const value = Clone(middle);
          box.Item = Clone(value, box.Item);
          return box;
        }
        export function Run(x) {
          x = x | 0;
          let value = Make(x);
          return Math.imul(Step(CreateReference(() => value, $v => {
            value = $v;
          })), 31) + EnsureNotNull(value).Item.Child.N | 0;
        }
        function Step(item) {
          return EnsureNotNull(item.get()).Item.Child.Next();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ReferenceWriteThrough() => Check(
        """
        struct Leaf
        {
            public int N;
            public int Next() => ++N;
        }

        struct Middle
        {
            public Leaf Child;
        }

        class Box
        {
            public Middle Item;
        }

        static Box Make(int n) => new Box
        {
            Item = new Middle
            {
                Child = new Leaf
                {
                    N = n
                }
            }
        };

        static void Write(ref int n) => n += 2;

        public static int Run(int x)
        {
            Box a = Make(x);
            Write(ref a.Item.Child.N);
            int r = a.Item.Child.N;
            return r * 31 + a.Item.Child.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.Object"], Box.prototype, null);
          }
          Item = new Middle;
          static $new() {
            const $o = new Box;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        class Leaf {
          constructor() {
            RegisterType(this, ["Probe/Leaf", "System.ValueType", "System.Object"], Leaf.prototype, Leaf.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Leaf;
            $c.N = $source.N;
            return $c;
          }
        }

        class Middle {
          constructor() {
            RegisterType(this, ["Probe/Middle", "System.ValueType", "System.Object"], Middle.prototype, Middle.$copy);
          }
          Child = new Leaf;
          static $copy($source, $c) {
            $c ??= new Middle;
            $c.Child = Clone($source.Child, $c.Child);
            return $c;
          }
        }

        function Make(n) {
          const box = Box.$new();
          let middle = new Middle;
          let leaf = new Leaf;
          leaf.N = n | 0;
          middle.Child = Clone(leaf, middle.Child);
          const value = Clone(middle);
          box.Item = Clone(value, box.Item);
          return box;
        }
        export function Run(x) {
          x = x | 0;
          const value = Make(x);
          Write(($r => CreateReference(() => $r.N, $v => {
            $r.N = $v | 0;
          }))(EnsureNotNull(value).Item.Child));
          return Math.imul(EnsureNotNull(value).Item.Child.N, 31) + EnsureNotNull(value).Item.Child.N | 0;
        }
        function Write(n) {
          const value = n.get();
          n.set(value + 2 | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ReferenceReplace() => Check(
        """
        struct Leaf
        {
            public int N;
            public int Next() => ++N;
        }

        struct Middle
        {
            public Leaf Child;
        }

        class Box
        {
            public Middle Item;
        }

        static Box Make(int n) => new Box
        {
            Item = new Middle
            {
                Child = new Leaf
                {
                    N = n
                }
            }
        };

        public static int Run(int x)
        {
            Box a = Make(x);
            ref int n = ref a.Item.Child.N;
            a = Make(7);
            int r = ++n;
            return r * 31 + a.Item.Child.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.Object"], Box.prototype, null);
          }
          Item = new Middle;
          static $new() {
            const $o = new Box;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        class Leaf {
          constructor() {
            RegisterType(this, ["Probe/Leaf", "System.ValueType", "System.Object"], Leaf.prototype, Leaf.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Leaf;
            $c.N = $source.N;
            return $c;
          }
        }

        class Middle {
          constructor() {
            RegisterType(this, ["Probe/Middle", "System.ValueType", "System.Object"], Middle.prototype, Middle.$copy);
          }
          Child = new Leaf;
          static $copy($source, $c) {
            $c ??= new Middle;
            $c.Child = Clone($source.Child, $c.Child);
            return $c;
          }
        }

        function Make(n) {
          const box = Box.$new();
          let middle = new Middle;
          let leaf = new Leaf;
          leaf.N = n | 0;
          middle.Child = Clone(leaf, middle.Child);
          const value = Clone(middle);
          box.Item = Clone(value, box.Item);
          return box;
        }
        export function Run(x) {
          x = x | 0;
          const child = EnsureNotNull(Make(x)).Item.Child;
          const value = Make(7);
          const value2 = child.N + 1 | 0;
          child.N = value2 | 0;
          return Math.imul(value2, 31) + EnsureNotNull(value).Item.Child.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ReferenceTuple() => Check(
        """
        struct Leaf
        {
            public int N;
            public int Next() => ++N;
        }

        struct Middle
        {
            public Leaf Child;
        }

        class Box
        {
            public Middle Item;
        }

        static Box Make(int n) => new Box
        {
            Item = new Middle
            {
                Child = new Leaf
                {
                    N = n
                }
            }
        };

        public static int Run(int x)
        {
            Box a = Make(x);
            var p = (a, x);
            int r = p.a.Item.Child.Next();
            return r * 31 + a.Item.Child.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.Object"], Box.prototype, null);
          }
          Item = new Middle;
          static $new() {
            const $o = new Box;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        class Leaf {
          constructor() {
            RegisterType(this, ["Probe/Leaf", "System.ValueType", "System.Object"], Leaf.prototype, Leaf.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Leaf;
            $c.N = $source.N;
            return $c;
          }
          Next() {
            const value = this.N + 1 | 0;
            this.N = value | 0;
            return value;
          }
        }

        class Middle {
          constructor() {
            RegisterType(this, ["Probe/Middle", "System.ValueType", "System.Object"], Middle.prototype, Middle.$copy);
          }
          Child = new Leaf;
          static $copy($source, $c) {
            $c ??= new Middle;
            $c.Child = Clone($source.Child, $c.Child);
            return $c;
          }
        }

        function Make(n) {
          const box = Box.$new();
          let middle = new Middle;
          let leaf = new Leaf;
          leaf.N = n | 0;
          middle.Child = Clone(leaf, middle.Child);
          const value = Clone(middle);
          box.Item = Clone(value, box.Item);
          return box;
        }
        export function Run(x) {
          x = x | 0;
          const value = Make(x);
          return Math.imul(EnsureNotNull(TupleGet(TupleCreate("System.ValueTuple<Probe/Box, System.Int32>", 0, [value, x]), 1)).Item.Child.Next(), 31) + EnsureNotNull(value).Item.Child.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ReferenceList() => Check(
        """
        struct Leaf
        {
            public int N;
            public int Next() => ++N;
        }

        struct Middle
        {
            public Leaf Child;
        }

        class Box
        {
            public Middle Item;
        }

        static Box Make(int n) => new Box
        {
            Item = new Middle
            {
                Child = new Leaf
                {
                    N = n
                }
            }
        };

        public static int Run(int x)
        {
            Box a = Make(x);
            var b = new List<Box>
            {
                a
            };
            int r = b[0].Item.Child.Next();
            return r * 31 + a.Item.Child.N;
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.Object"], Box.prototype, null);
          }
          Item = new Middle;
          static $new() {
            const $o = new Box;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        class Leaf {
          constructor() {
            RegisterType(this, ["Probe/Leaf", "System.ValueType", "System.Object"], Leaf.prototype, Leaf.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Leaf;
            $c.N = $source.N;
            return $c;
          }
          Next() {
            const value = this.N + 1 | 0;
            this.N = value | 0;
            return value;
          }
        }

        class Middle {
          constructor() {
            RegisterType(this, ["Probe/Middle", "System.ValueType", "System.Object"], Middle.prototype, Middle.$copy);
          }
          Child = new Leaf;
          static $copy($source, $c) {
            $c ??= new Middle;
            $c.Child = Clone($source.Child, $c.Child);
            return $c;
          }
        }

        function Make(n) {
          const box = Box.$new();
          let middle = new Middle;
          let leaf = new Leaf;
          leaf.N = n | 0;
          middle.Child = Clone(leaf, middle.Child);
          const value = Clone(middle);
          box.Item = Clone(value, box.Item);
          return box;
        }
        export function Run(x) {
          x = x | 0;
          const value = Make(x);
          const value2 = Create("System.Collections.Generic.List<Probe/Box>", null);
          Add(value2, value);
          return Math.imul(EnsureNotNull(GetItem(value2, 0)).Item.Child.Next(), 31) + EnsureNotNull(value).Item.Child.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ReferenceClosure() => Check(
        """
        struct Leaf
        {
            public int N;
            public int Next() => ++N;
        }

        struct Middle
        {
            public Leaf Child;
        }

        class Box
        {
            public Middle Item;
        }

        static Box Make(int n) => new Box
        {
            Item = new Middle
            {
                Child = new Leaf
                {
                    N = n
                }
            }
        };

        public static int Run(int x)
        {
            Box a = Make(x);
            Func<int> next = () => a.Item.Child.Next();
            int r = next() * 10 + next();
            return r * 31 + a.Item.Child.N;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure4_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass4_0", "System.Object"], Probe$Closure4_0.prototype, null);
          }
          a = null;
          static $new() {
            const $o = new Probe$Closure4_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            return EnsureNotNull(EnsureNotNull(this).a).Item.Child.Next();
          }
        }

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.Object"], Box.prototype, null);
          }
          Item = new Middle;
          static $new() {
            const $o = new Box;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        class Leaf {
          constructor() {
            RegisterType(this, ["Probe/Leaf", "System.ValueType", "System.Object"], Leaf.prototype, Leaf.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Leaf;
            $c.N = $source.N;
            return $c;
          }
          Next() {
            const value = this.N + 1 | 0;
            this.N = value | 0;
            return value;
          }
        }

        class Middle {
          constructor() {
            RegisterType(this, ["Probe/Middle", "System.ValueType", "System.Object"], Middle.prototype, Middle.$copy);
          }
          Child = new Leaf;
          static $copy($source, $c) {
            $c ??= new Middle;
            $c.Child = Clone($source.Child, $c.Child);
            return $c;
          }
        }

        function Make(n) {
          const box = Box.$new();
          let middle = new Middle;
          let leaf = new Leaf;
          leaf.N = n | 0;
          middle.Child = Clone(leaf, middle.Child);
          const value = Clone(middle);
          box.Item = Clone(value, box.Item);
          return box;
        }
        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure4_0.$new();
          const value2 = Make(x);
          value.a = value2;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure4_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass4_0::<Run>b__0|32/0/0/int32|", "System.Func<System.Int32>", 1, 0);
          return Math.imul(Math.imul(callback(), 10) + callback() | 0, 31) + EnsureNotNull(value.a).Item.Child.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ReferenceDelegate() => Check(
        """
        struct Leaf
        {
            public int N;
            public int Next() => ++N;
        }

        struct Middle
        {
            public Leaf Child;
        }

        class Box
        {
            public Middle Item;
        }

        static Box Make(int n) => new Box
        {
            Item = new Middle
            {
                Child = new Leaf
                {
                    N = n
                }
            }
        };

        public static int Run(int x)
        {
            Box a = Make(x);
            Func<int> next = a.Item.Child.Next;
            int r = next() * 10 + next();
            return r * 31 + a.Item.Child.N;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box as Box$1, Clone, EnsureNotNull, UnboxReference } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.Object"], Box.prototype, null);
          }
          Item = new Middle;
          static $new() {
            const $o = new Box;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        class Leaf {
          constructor() {
            RegisterType(this, ["Probe/Leaf", "System.ValueType", "System.Object"], Leaf.prototype, Leaf.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Leaf;
            $c.N = $source.N;
            return $c;
          }
          Next() {
            const value = this.N + 1 | 0;
            this.N = value | 0;
            return value;
          }
        }

        class Middle {
          constructor() {
            RegisterType(this, ["Probe/Middle", "System.ValueType", "System.Object"], Middle.prototype, Middle.$copy);
          }
          Child = new Leaf;
          static $copy($source, $c) {
            $c ??= new Middle;
            $c.Child = Clone($source.Child, $c.Child);
            return $c;
          }
        }

        function Make(n) {
          const box = Box.$new();
          let middle = new Middle;
          let leaf = new Leaf;
          leaf.N = n | 0;
          middle.Child = Clone(leaf, middle.Child);
          const value = Clone(middle);
          box.Item = Clone(value, box.Item);
          return box;
        }
        export function Run(x) {
          x = x | 0;
          const value = Make(x);
          const callback = CreateDelegate(Box$1("Probe/Leaf", EnsureNotNull(value).Item.Child, true), $t => {
            const $v0 = UnboxReference($t, "Probe/Leaf");
            return $v0.get().Next();
          }, "[Example]Probe/Leaf::Next|32/0/0/int32|", "System.Func<System.Int32>", 1, 0);
          return Math.imul(Math.imul(callback(), 10) + callback() | 0, 31) + EnsureNotNull(value).Item.Child.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordCopy() => Check(
        """
        struct Leaf
        {
            public int N;
            public int Next() => ++N;
        }

        struct Middle
        {
            public Leaf Child;
        }

        record struct Box
        {
            public Middle Item;
        }

        static Box Make(int n) => new Box
        {
            Item = new Middle
            {
                Child = new Leaf
                {
                    N = n
                }
            }
        };

        public static int Run(int x)
        {
            Box a = Make(x);
            var copy = a;
            int r = copy.Item.Child.Next();
            return r * 31 + a.Item.Child.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.IEquatable<Probe/Box>", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          Item = new Middle;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.Item = Clone($source.Item, $c.Item);
            return $c;
          }
        }

        class Leaf {
          constructor() {
            RegisterType(this, ["Probe/Leaf", "System.ValueType", "System.Object"], Leaf.prototype, Leaf.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Leaf;
            $c.N = $source.N;
            return $c;
          }
          Next() {
            const value = this.N + 1 | 0;
            this.N = value | 0;
            return value;
          }
        }

        class Middle {
          constructor() {
            RegisterType(this, ["Probe/Middle", "System.ValueType", "System.Object"], Middle.prototype, Middle.$copy);
          }
          Child = new Leaf;
          static $copy($source, $c) {
            $c ??= new Middle;
            $c.Child = Clone($source.Child, $c.Child);
            return $c;
          }
        }

        function Make(n) {
          let box = new Box;
          let middle = new Middle;
          let leaf = new Leaf;
          leaf.N = n | 0;
          middle.Child = Clone(leaf, middle.Child);
          box.Item = Clone(middle, box.Item);
          return Clone(box);
        }
        export function Run(x) {
          x = x | 0;
          const box = Clone(Make(x));
          let box2 = Clone(box);
          return Math.imul(box2.Item.Child.Next(), 31) + box.Item.Child.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordBox() => Check(
        """
        struct Leaf
        {
            public int N;
            public int Next() => ++N;
        }

        struct Middle
        {
            public Leaf Child;
        }

        record struct Box
        {
            public Middle Item;
        }

        static Box Make(int n) => new Box
        {
            Item = new Middle
            {
                Child = new Leaf
                {
                    N = n
                }
            }
        };

        public static int Run(int x)
        {
            Box a = Make(x);
            object o = a;
            int r = ((Box)o).Item.Child.Next();
            return r * 31 + a.Item.Child.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box as Box$1, Clone, UnboxAny } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.IEquatable<Probe/Box>", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          Item = new Middle;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.Item = Clone($source.Item, $c.Item);
            return $c;
          }
        }

        class Leaf {
          constructor() {
            RegisterType(this, ["Probe/Leaf", "System.ValueType", "System.Object"], Leaf.prototype, Leaf.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Leaf;
            $c.N = $source.N;
            return $c;
          }
          Next() {
            const value = this.N + 1 | 0;
            this.N = value | 0;
            return value;
          }
        }

        class Middle {
          constructor() {
            RegisterType(this, ["Probe/Middle", "System.ValueType", "System.Object"], Middle.prototype, Middle.$copy);
          }
          Child = new Leaf;
          static $copy($source, $c) {
            $c ??= new Middle;
            $c.Child = Clone($source.Child, $c.Child);
            return $c;
          }
        }

        function Make(n) {
          let box = new Box;
          let middle = new Middle;
          let leaf = new Leaf;
          leaf.N = n | 0;
          middle.Child = Clone(leaf, middle.Child);
          box.Item = Clone(middle, box.Item);
          return Clone(box);
        }
        export function Run(x) {
          x = x | 0;
          const box = Clone(Make(x));
          let box2 = UnboxAny(Box$1("Probe/Box", box, true), "Probe/Box", true);
          return Math.imul(box2.Item.Child.Next(), 31) + box.Item.Child.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordAlias() => Check(
        """
        struct Leaf
        {
            public int N;
            public int Next() => ++N;
        }

        struct Middle
        {
            public Leaf Child;
        }

        record struct Box
        {
            public Middle Item;
        }

        static Box Make(int n) => new Box
        {
            Item = new Middle
            {
                Child = new Leaf
                {
                    N = n
                }
            }
        };

        public static int Run(int x)
        {
            Box a = Make(x);
            ref var slot = ref a.Item.Child.N;
            slot += 2;
            int r = a.Item.Child.Next();
            return r * 31 + a.Item.Child.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.IEquatable<Probe/Box>", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          Item = new Middle;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.Item = Clone($source.Item, $c.Item);
            return $c;
          }
        }

        class Leaf {
          constructor() {
            RegisterType(this, ["Probe/Leaf", "System.ValueType", "System.Object"], Leaf.prototype, Leaf.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Leaf;
            $c.N = $source.N;
            return $c;
          }
          Next() {
            const value = this.N + 1 | 0;
            this.N = value | 0;
            return value;
          }
        }

        class Middle {
          constructor() {
            RegisterType(this, ["Probe/Middle", "System.ValueType", "System.Object"], Middle.prototype, Middle.$copy);
          }
          Child = new Leaf;
          static $copy($source, $c) {
            $c ??= new Middle;
            $c.Child = Clone($source.Child, $c.Child);
            return $c;
          }
        }

        function Make(n) {
          let box = new Box;
          let middle = new Middle;
          let leaf = new Leaf;
          leaf.N = n | 0;
          middle.Child = Clone(leaf, middle.Child);
          box.Item = Clone(middle, box.Item);
          return Clone(box);
        }
        export function Run(x) {
          x = x | 0;
          let box = Clone(Make(x));
          box.Item.Child.N = box.Item.Child.N + 2 | 0;
          return Math.imul(box.Item.Child.Next(), 31) + box.Item.Child.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordArray() => Check(
        """
        struct Leaf
        {
            public int N;
            public int Next() => ++N;
        }

        struct Middle
        {
            public Leaf Child;
        }

        record struct Box
        {
            public Middle Item;
        }

        static Box Make(int n) => new Box
        {
            Item = new Middle
            {
                Child = new Leaf
                {
                    N = n
                }
            }
        };

        public static int Run(int x)
        {
            Box a = Make(x);
            var b = new[]
            {
                a
            };
            int r = b[0].Item.Child.Next();
            return r * 31 + a.Item.Child.N;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.IEquatable<Probe/Box>", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          Item = new Middle;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.Item = Clone($source.Item, $c.Item);
            return $c;
          }
        }

        class Leaf {
          constructor() {
            RegisterType(this, ["Probe/Leaf", "System.ValueType", "System.Object"], Leaf.prototype, Leaf.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Leaf;
            $c.N = $source.N;
            return $c;
          }
          Next() {
            const value = this.N + 1 | 0;
            this.N = value | 0;
            return value;
          }
        }

        class Middle {
          constructor() {
            RegisterType(this, ["Probe/Middle", "System.ValueType", "System.Object"], Middle.prototype, Middle.$copy);
          }
          Child = new Leaf;
          static $copy($source, $c) {
            $c ??= new Middle;
            $c.Child = Clone($source.Child, $c.Child);
            return $c;
          }
        }

        function Make(n) {
          let box = new Box;
          let middle = new Middle;
          let leaf = new Leaf;
          leaf.N = n | 0;
          middle.Child = Clone(leaf, middle.Child);
          box.Item = Clone(middle, box.Item);
          return Clone(box);
        }
        export function Run(x) {
          x = x | 0;
          const box = Clone(Make(x));
          const array = CreateArray(null, 1, "Probe/Box", () => new Box);
          SetArrayElement(array, 0, box, true);
          return Math.imul(GetArrayElement(array, 0, false).Item.Child.Next(), 31) + box.Item.Child.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordReferenceArray() => Check(
        """
        struct Leaf
        {
            public int N;
            public int Next() => ++N;
        }

        struct Middle
        {
            public Leaf Child;
        }

        record struct Box
        {
            public Middle Item;
        }

        static Box Make(int n) => new Box
        {
            Item = new Middle
            {
                Child = new Leaf
                {
                    N = n
                }
            }
        };

        public static int Run(int x)
        {
            Box a = Make(x);
            var b = new[]
            {
                a
            };
            ref var leaf = ref b[0].Item.Child;
            b[0] = Make(7);
            int r = leaf.Next() + b[0].Item.Child.N * 10;
            return r * 31 + a.Item.Child.N;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.IEquatable<Probe/Box>", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          Item = new Middle;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.Item = Clone($source.Item, $c.Item);
            return $c;
          }
        }

        class Leaf {
          constructor() {
            RegisterType(this, ["Probe/Leaf", "System.ValueType", "System.Object"], Leaf.prototype, Leaf.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Leaf;
            $c.N = $source.N;
            return $c;
          }
          Next() {
            const value = this.N + 1 | 0;
            this.N = value | 0;
            return value;
          }
        }

        class Middle {
          constructor() {
            RegisterType(this, ["Probe/Middle", "System.ValueType", "System.Object"], Middle.prototype, Middle.$copy);
          }
          Child = new Leaf;
          static $copy($source, $c) {
            $c ??= new Middle;
            $c.Child = Clone($source.Child, $c.Child);
            return $c;
          }
        }

        function Make(n) {
          let box = new Box;
          let middle = new Middle;
          let leaf = new Leaf;
          leaf.N = n | 0;
          middle.Child = Clone(leaf, middle.Child);
          box.Item = Clone(middle, box.Item);
          return Clone(box);
        }
        export function Run(x) {
          x = x | 0;
          const box = Clone(Make(x));
          const array = CreateArray(null, 1, "Probe/Box", () => new Box);
          SetArrayElement(array, 0, box, true);
          const child = GetArrayElement(array, 0, false).Item.Child;
          SetArrayElement(array, 0, Make(7), true);
          return Math.imul(child.Next() + Math.imul(GetArrayElement(array, 0, false).Item.Child.N, 10) | 0, 31) + box.Item.Child.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordReadOnly() => Check(
        """
        struct Leaf
        {
            public int N;
            public int Next() => ++N;
        }

        struct Middle
        {
            public Leaf Child;
        }

        record struct Box
        {
            public Middle Item;
        }

        static Box Make(int n) => new Box
        {
            Item = new Middle
            {
                Child = new Leaf
                {
                    N = n
                }
            }
        };

        static int Step(in Box item) => item.Item.Child.Next();

        public static int Run(int x)
        {
            Box a = Make(x);
            int r = Step(in a);
            return r * 31 + a.Item.Child.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.IEquatable<Probe/Box>", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          Item = new Middle;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.Item = Clone($source.Item, $c.Item);
            return $c;
          }
        }

        class Leaf {
          constructor() {
            RegisterType(this, ["Probe/Leaf", "System.ValueType", "System.Object"], Leaf.prototype, Leaf.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Leaf;
            $c.N = $source.N;
            return $c;
          }
          Next() {
            const value = this.N + 1 | 0;
            this.N = value | 0;
            return value;
          }
        }

        class Middle {
          constructor() {
            RegisterType(this, ["Probe/Middle", "System.ValueType", "System.Object"], Middle.prototype, Middle.$copy);
          }
          Child = new Leaf;
          static $copy($source, $c) {
            $c ??= new Middle;
            $c.Child = Clone($source.Child, $c.Child);
            return $c;
          }
        }

        function Make(n) {
          let box = new Box;
          let middle = new Middle;
          let leaf = new Leaf;
          leaf.N = n | 0;
          middle.Child = Clone(leaf, middle.Child);
          box.Item = Clone(middle, box.Item);
          return Clone(box);
        }
        export function Run(x) {
          x = x | 0;
          let box = Clone(Make(x));
          return Math.imul(Step(CreateReference(() => box, $v => {
            box = Clone($v, box);
          })), 31) + box.Item.Child.N | 0;
        }
        function Step(item) {
          let leaf = Clone(item.get().Item.Child);
          return leaf.Next();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordWriteThrough() => Check(
        """
        struct Leaf
        {
            public int N;
            public int Next() => ++N;
        }

        struct Middle
        {
            public Leaf Child;
        }

        record struct Box
        {
            public Middle Item;
        }

        static Box Make(int n) => new Box
        {
            Item = new Middle
            {
                Child = new Leaf
                {
                    N = n
                }
            }
        };

        static void Write(ref int n) => n += 2;

        public static int Run(int x)
        {
            Box a = Make(x);
            Write(ref a.Item.Child.N);
            int r = a.Item.Child.N;
            return r * 31 + a.Item.Child.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.IEquatable<Probe/Box>", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          Item = new Middle;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.Item = Clone($source.Item, $c.Item);
            return $c;
          }
        }

        class Leaf {
          constructor() {
            RegisterType(this, ["Probe/Leaf", "System.ValueType", "System.Object"], Leaf.prototype, Leaf.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Leaf;
            $c.N = $source.N;
            return $c;
          }
        }

        class Middle {
          constructor() {
            RegisterType(this, ["Probe/Middle", "System.ValueType", "System.Object"], Middle.prototype, Middle.$copy);
          }
          Child = new Leaf;
          static $copy($source, $c) {
            $c ??= new Middle;
            $c.Child = Clone($source.Child, $c.Child);
            return $c;
          }
        }

        function Make(n) {
          let box = new Box;
          let middle = new Middle;
          let leaf = new Leaf;
          leaf.N = n | 0;
          middle.Child = Clone(leaf, middle.Child);
          box.Item = Clone(middle, box.Item);
          return Clone(box);
        }
        export function Run(x) {
          x = x | 0;
          let box = Clone(Make(x));
          Write(CreateReference(() => box.Item.Child.N, $v => {
            box.Item.Child.N = $v | 0;
          }));
          return Math.imul(box.Item.Child.N, 31) + box.Item.Child.N | 0;
        }
        function Write(n) {
          const value = n.get();
          n.set(value + 2 | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordReplace() => Check(
        """
        struct Leaf
        {
            public int N;
            public int Next() => ++N;
        }

        struct Middle
        {
            public Leaf Child;
        }

        record struct Box
        {
            public Middle Item;
        }

        static Box Make(int n) => new Box
        {
            Item = new Middle
            {
                Child = new Leaf
                {
                    N = n
                }
            }
        };

        public static int Run(int x)
        {
            Box a = Make(x);
            ref int n = ref a.Item.Child.N;
            a = Make(7);
            int r = ++n;
            return r * 31 + a.Item.Child.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.IEquatable<Probe/Box>", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          Item = new Middle;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.Item = Clone($source.Item, $c.Item);
            return $c;
          }
        }

        class Leaf {
          constructor() {
            RegisterType(this, ["Probe/Leaf", "System.ValueType", "System.Object"], Leaf.prototype, Leaf.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Leaf;
            $c.N = $source.N;
            return $c;
          }
        }

        class Middle {
          constructor() {
            RegisterType(this, ["Probe/Middle", "System.ValueType", "System.Object"], Middle.prototype, Middle.$copy);
          }
          Child = new Leaf;
          static $copy($source, $c) {
            $c ??= new Middle;
            $c.Child = Clone($source.Child, $c.Child);
            return $c;
          }
        }

        function Make(n) {
          let box = new Box;
          let middle = new Middle;
          let leaf = new Leaf;
          leaf.N = n | 0;
          middle.Child = Clone(leaf, middle.Child);
          box.Item = Clone(middle, box.Item);
          return Clone(box);
        }
        export function Run(x) {
          x = x | 0;
          let box = Clone(Make(x));
          box = Clone(Make(7), box);
          const value = box.Item.Child.N + 1 | 0;
          box.Item.Child.N = value | 0;
          return Math.imul(value, 31) + box.Item.Child.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordTuple() => Check(
        """
        struct Leaf
        {
            public int N;
            public int Next() => ++N;
        }

        struct Middle
        {
            public Leaf Child;
        }

        record struct Box
        {
            public Middle Item;
        }

        static Box Make(int n) => new Box
        {
            Item = new Middle
            {
                Child = new Leaf
                {
                    N = n
                }
            }
        };

        public static int Run(int x)
        {
            Box a = Make(x);
            var p = (a, x);
            int r = p.a.Item.Child.Next();
            return r * 31 + a.Item.Child.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.IEquatable<Probe/Box>", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          Item = new Middle;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.Item = Clone($source.Item, $c.Item);
            return $c;
          }
        }

        class Leaf {
          constructor() {
            RegisterType(this, ["Probe/Leaf", "System.ValueType", "System.Object"], Leaf.prototype, Leaf.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Leaf;
            $c.N = $source.N;
            return $c;
          }
          Next() {
            const value = this.N + 1 | 0;
            this.N = value | 0;
            return value;
          }
        }

        class Middle {
          constructor() {
            RegisterType(this, ["Probe/Middle", "System.ValueType", "System.Object"], Middle.prototype, Middle.$copy);
          }
          Child = new Leaf;
          static $copy($source, $c) {
            $c ??= new Middle;
            $c.Child = Clone($source.Child, $c.Child);
            return $c;
          }
        }

        function Make(n) {
          let box = new Box;
          let middle = new Middle;
          let leaf = new Leaf;
          leaf.N = n | 0;
          middle.Child = Clone(leaf, middle.Child);
          box.Item = Clone(middle, box.Item);
          return Clone(box);
        }
        export function Run(x) {
          x = x | 0;
          const box = Clone(Make(x));
          let value = TupleCreate("System.ValueTuple<Probe/Box, System.Int32>", 1, [Clone(box), x]);
          return Math.imul(TupleGet(value, 1).Item.Child.Next(), 31) + box.Item.Child.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordList() => Check(
        """
        struct Leaf
        {
            public int N;
            public int Next() => ++N;
        }

        struct Middle
        {
            public Leaf Child;
        }

        record struct Box
        {
            public Middle Item;
        }

        static Box Make(int n) => new Box
        {
            Item = new Middle
            {
                Child = new Leaf
                {
                    N = n
                }
            }
        };

        public static int Run(int x)
        {
            Box a = Make(x);
            var b = new List<Box>
            {
                a
            };
            int r = b[0].Item.Child.Next();
            return r * 31 + a.Item.Child.N;
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.IEquatable<Probe/Box>", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          Item = new Middle;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.Item = Clone($source.Item, $c.Item);
            return $c;
          }
        }

        class Leaf {
          constructor() {
            RegisterType(this, ["Probe/Leaf", "System.ValueType", "System.Object"], Leaf.prototype, Leaf.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Leaf;
            $c.N = $source.N;
            return $c;
          }
          Next() {
            const value = this.N + 1 | 0;
            this.N = value | 0;
            return value;
          }
        }

        class Middle {
          constructor() {
            RegisterType(this, ["Probe/Middle", "System.ValueType", "System.Object"], Middle.prototype, Middle.$copy);
          }
          Child = new Leaf;
          static $copy($source, $c) {
            $c ??= new Middle;
            $c.Child = Clone($source.Child, $c.Child);
            return $c;
          }
        }

        function Make(n) {
          let box = new Box;
          let middle = new Middle;
          let leaf = new Leaf;
          leaf.N = n | 0;
          middle.Child = Clone(leaf, middle.Child);
          box.Item = Clone(middle, box.Item);
          return Clone(box);
        }
        export function Run(x) {
          x = x | 0;
          const box = Clone(Make(x));
          const value = Create("System.Collections.Generic.List<Probe/Box>", "Probe/Box");
          Add(value, Clone(box));
          let box2 = Clone(GetItem(value, 0));
          return Math.imul(box2.Item.Child.Next(), 31) + box.Item.Child.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordClosure() => Check(
        """
        struct Leaf
        {
            public int N;
            public int Next() => ++N;
        }

        struct Middle
        {
            public Leaf Child;
        }

        record struct Box
        {
            public Middle Item;
        }

        static Box Make(int n) => new Box
        {
            Item = new Middle
            {
                Child = new Leaf
                {
                    N = n
                }
            }
        };

        public static int Run(int x)
        {
            Box a = Make(x);
            Func<int> next = () => a.Item.Child.Next();
            int r = next() * 10 + next();
            return r * 31 + a.Item.Child.N;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure4_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass4_0", "System.Object"], Probe$Closure4_0.prototype, null);
          }
          a = new Box;
          static $new() {
            const $o = new Probe$Closure4_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            return EnsureNotNull(this).a.Item.Child.Next();
          }
        }

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.IEquatable<Probe/Box>", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          Item = new Middle;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.Item = Clone($source.Item, $c.Item);
            return $c;
          }
        }

        class Leaf {
          constructor() {
            RegisterType(this, ["Probe/Leaf", "System.ValueType", "System.Object"], Leaf.prototype, Leaf.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Leaf;
            $c.N = $source.N;
            return $c;
          }
          Next() {
            const value = this.N + 1 | 0;
            this.N = value | 0;
            return value;
          }
        }

        class Middle {
          constructor() {
            RegisterType(this, ["Probe/Middle", "System.ValueType", "System.Object"], Middle.prototype, Middle.$copy);
          }
          Child = new Leaf;
          static $copy($source, $c) {
            $c ??= new Middle;
            $c.Child = Clone($source.Child, $c.Child);
            return $c;
          }
        }

        function Make(n) {
          let box = new Box;
          let middle = new Middle;
          let leaf = new Leaf;
          leaf.N = n | 0;
          middle.Child = Clone(leaf, middle.Child);
          box.Item = Clone(middle, box.Item);
          return Clone(box);
        }
        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure4_0.$new();
          const value2 = Clone(Make(x));
          value.a = Clone(value2, value.a);
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure4_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass4_0::<Run>b__0|32/0/0/int32|", "System.Func<System.Int32>", 1, 0);
          return Math.imul(Math.imul(callback(), 10) + callback() | 0, 31) + value.a.Item.Child.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordDelegate() => Check(
        """
        struct Leaf
        {
            public int N;
            public int Next() => ++N;
        }

        struct Middle
        {
            public Leaf Child;
        }

        record struct Box
        {
            public Middle Item;
        }

        static Box Make(int n) => new Box
        {
            Item = new Middle
            {
                Child = new Leaf
                {
                    N = n
                }
            }
        };

        public static int Run(int x)
        {
            Box a = Make(x);
            Func<int> next = a.Item.Child.Next;
            int r = next() * 10 + next();
            return r * 31 + a.Item.Child.N;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box as Box$1, Clone, UnboxReference } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.IEquatable<Probe/Box>", "System.ValueType", "System.Object"], Box.prototype, Box.$copy);
          }
          Item = new Middle;
          static $copy($source, $c) {
            $c ??= new Box;
            $c.Item = Clone($source.Item, $c.Item);
            return $c;
          }
        }

        class Leaf {
          constructor() {
            RegisterType(this, ["Probe/Leaf", "System.ValueType", "System.Object"], Leaf.prototype, Leaf.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Leaf;
            $c.N = $source.N;
            return $c;
          }
          Next() {
            const value = this.N + 1 | 0;
            this.N = value | 0;
            return value;
          }
        }

        class Middle {
          constructor() {
            RegisterType(this, ["Probe/Middle", "System.ValueType", "System.Object"], Middle.prototype, Middle.$copy);
          }
          Child = new Leaf;
          static $copy($source, $c) {
            $c ??= new Middle;
            $c.Child = Clone($source.Child, $c.Child);
            return $c;
          }
        }

        function Make(n) {
          let box = new Box;
          let middle = new Middle;
          let leaf = new Leaf;
          leaf.N = n | 0;
          middle.Child = Clone(leaf, middle.Child);
          box.Item = Clone(middle, box.Item);
          return Clone(box);
        }
        export function Run(x) {
          x = x | 0;
          const box = Clone(Make(x));
          const callback = CreateDelegate(Box$1("Probe/Leaf", box.Item.Child, true), $t => {
            const $v0 = UnboxReference($t, "Probe/Leaf");
            return $v0.get().Next();
          }, "[Example]Probe/Leaf::Next|32/0/0/int32|", "System.Func<System.Int32>", 1, 0);
          return Math.imul(Math.imul(callback(), 10) + callback() | 0, 31) + box.Item.Child.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
