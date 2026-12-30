using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax.SourceCases;

public sealed class GenericConstructionTests : SyntaxTest
{
    [Fact]
    public Task ClassTwice() => Check(
        """
        class Item
        {
            public int N;
            public Item()
            {
                N = ++count;
            }
        }

        static int count;

        static T Make<T>()
            where T : new() => new T();

        public static int Run(int x)
        {
            count = x;
            var a = Make<Item>();
            var b = Make<Item>();
            return a.N * 10 + b.N;
        }
        """,
        """
        import { CreateInstance } from "./bcl/ActivatorModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Item {
          constructor() {
            RegisterType(this, ["Probe/Item", "System.Object"], Item.prototype, null);
          }
          N = 0;
          static $new() {
            const $o = new Item;
            $o.$ctor();
            return $o;
          }
          $ctor() {
            const value = count + 1 | 0;
            __set_count(value);
            this.N = value | 0;
          }
        }

        let count = 0;
        function __set_count($v) {
          count = $v | 0;
        }

        function Make() {
          return CreateInstance(() => Item.$new());
        }
        export function Run(x) {
          x = x | 0;
          count = x | 0;
          const value2 = Make();
          const value = Make();
          return Math.imul(EnsureNotNull(value2).N, 10) + EnsureNotNull(value).N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassLoop() => Check(
        """
        class Item
        {
            public int N;
            public Item()
            {
                N = ++count;
            }
        }

        static int count;

        static T Make<T>()
            where T : new() => new T();

        public static int Run(int x)
        {
            count = 0;
            int sum = 0;
            for (int i = 0; i < x; i++)
                sum += Make<Item>().N;
            return sum;
        }
        """,
        """
        import { CreateInstance } from "./bcl/ActivatorModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Item {
          constructor() {
            RegisterType(this, ["Probe/Item", "System.Object"], Item.prototype, null);
          }
          N = 0;
          static $new() {
            const $o = new Item;
            $o.$ctor();
            return $o;
          }
          $ctor() {
            const value = count + 1 | 0;
            __set_count(value);
            this.N = value | 0;
          }
        }

        let count = 0;
        function __set_count($v) {
          count = $v | 0;
        }

        function Make() {
          return CreateInstance(() => Item.$new());
        }
        export function Run(x) {
          x = x | 0;
          count = 0;
          let total = 0;
          for (let i = 0; i < x; i++) {
            total = total + EnsureNotNull(Make()).N | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassDefault() => Check(
        """
        class Item
        {
            public int N;
            public Item()
            {
                N = ++count;
            }
        }

        static int count;

        static T Make<T>()
            where T : new() => new T();

        public static int Run(int x)
        {
            count = x;
            var a = default(Item);
            var b = Make<Item>();
            return (a is object ? 1 : 0) + b.N * 10;
        }
        """,
        """
        import { CreateInstance } from "./bcl/ActivatorModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Item {
          constructor() {
            RegisterType(this, ["Probe/Item", "System.Object"], Item.prototype, null);
          }
          N = 0;
          static $new() {
            const $o = new Item;
            $o.$ctor();
            return $o;
          }
          $ctor() {
            const value = count + 1 | 0;
            __set_count(value);
            this.N = value | 0;
          }
        }

        let count = 0;
        function __set_count($v) {
          count = $v | 0;
        }

        function Make() {
          return CreateInstance(() => Item.$new());
        }
        export function Run(x) {
          x = x | 0;
          count = x | 0;
          const value = Make();
          return ((null ?? null) !== null ? 1 : 0) + Math.imul(EnsureNotNull(value).N, 10) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructTwice() => Check(
        """
        struct Item
        {
            public int N;
            public Item()
            {
                N = ++count;
            }
        }

        static int count;

        static T Make<T>()
            where T : new() => new T();

        public static int Run(int x)
        {
            count = x;
            var a = Make<Item>();
            var b = Make<Item>();
            return a.N * 10 + b.N;
        }
        """,
        """
        import { CreateInstance } from "./bcl/ActivatorModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Item {
          constructor() {
            RegisterType(this, ["Probe/Item", "System.ValueType", "System.Object"], Item.prototype, Item.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Item;
            $c.N = $source.N;
            return $c;
          }
          static $new() {
            const $o = new Item;
            $o.$ctor();
            return $o;
          }
          $ctor() {
            const value = count + 1 | 0;
            __set_count(value);
            this.N = value | 0;
          }
        }

        let count = 0;
        function __set_count($v) {
          count = $v | 0;
        }

        function Make() {
          return Clone(CreateInstance(() => Item.$new()));
        }
        export function Run(x) {
          x = x | 0;
          count = x | 0;
          const value = Clone(Make());
          const item = Clone(Make());
          return Math.imul(value.N, 10) + item.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructLoop() => Check(
        """
        struct Item
        {
            public int N;
            public Item()
            {
                N = ++count;
            }
        }

        static int count;

        static T Make<T>()
            where T : new() => new T();

        public static int Run(int x)
        {
            count = 0;
            int sum = 0;
            for (int i = 0; i < x; i++)
                sum += Make<Item>().N;
            return sum;
        }
        """,
        """
        import { CreateInstance } from "./bcl/ActivatorModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Item {
          constructor() {
            RegisterType(this, ["Probe/Item", "System.ValueType", "System.Object"], Item.prototype, Item.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Item;
            $c.N = $source.N;
            return $c;
          }
          static $new() {
            const $o = new Item;
            $o.$ctor();
            return $o;
          }
          $ctor() {
            const value = count + 1 | 0;
            __set_count(value);
            this.N = value | 0;
          }
        }

        let count = 0;
        function __set_count($v) {
          count = $v | 0;
        }

        function Make() {
          return Clone(CreateInstance(() => Item.$new()));
        }
        export function Run(x) {
          x = x | 0;
          count = 0;
          let total = 0;
          for (let i = 0; i < x; i++) {
            total = total + Make().N | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructDefault() => Check(
        """
        struct Item
        {
            public int N;
            public Item()
            {
                N = ++count;
            }
        }

        static int count;

        static T Make<T>()
            where T : new() => new T();

        public static int Run(int x)
        {
            count = x;
            var a = default(Item);
            var b = Make<Item>();
            return a.N + b.N * 10;
        }
        """,
        """
        import { CreateInstance } from "./bcl/ActivatorModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Item {
          constructor() {
            RegisterType(this, ["Probe/Item", "System.ValueType", "System.Object"], Item.prototype, Item.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Item;
            $c.N = $source.N;
            return $c;
          }
          static $new() {
            const $o = new Item;
            $o.$ctor();
            return $o;
          }
          $ctor() {
            const value = count + 1 | 0;
            __set_count(value);
            this.N = value | 0;
          }
        }

        let count = 0;
        function __set_count($v) {
          count = $v | 0;
        }

        function Make() {
          return Clone(CreateInstance(() => Item.$new()));
        }
        export function Run(x) {
          x = x | 0;
          count = x | 0;
          const value = new Item;
          const item = Clone(Make());
          return value.N + Math.imul(item.N, 10) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordTwice() => Check(
        """
        record Item
        {
            public int N;
            public Item()
            {
                N = ++count;
            }
        }

        static int count;

        static T Make<T>()
            where T : new() => new T();

        public static int Run(int x)
        {
            count = x;
            var a = Make<Item>();
            var b = Make<Item>();
            return a.N * 10 + b.N;
        }
        """,
        """
        import { CreateInstance } from "./bcl/ActivatorModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Item {
          constructor() {
            RegisterType(this, ["Probe/Item", "System.IEquatable<Probe/Item>", "System.Object"], Item.prototype, null);
          }
          N = 0;
          static $new$a9899676f1b5261e() {
            const $o = new Item;
            $o.$ctor$a9899676f1b5261e();
            return $o;
          }
          $ctor$a9899676f1b5261e() {
            const value = count + 1 | 0;
            __set_count(value);
            this.N = value | 0;
          }
        }

        let count = 0;
        function __set_count($v) {
          count = $v | 0;
        }

        function Make() {
          return CreateInstance(() => Item.$new$a9899676f1b5261e());
        }
        export function Run(x) {
          x = x | 0;
          count = x | 0;
          const value2 = Make();
          const value = Make();
          return Math.imul(EnsureNotNull(value2).N, 10) + EnsureNotNull(value).N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordLoop() => Check(
        """
        record Item
        {
            public int N;
            public Item()
            {
                N = ++count;
            }
        }

        static int count;

        static T Make<T>()
            where T : new() => new T();

        public static int Run(int x)
        {
            count = 0;
            int sum = 0;
            for (int i = 0; i < x; i++)
                sum += Make<Item>().N;
            return sum;
        }
        """,
        """
        import { CreateInstance } from "./bcl/ActivatorModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Item {
          constructor() {
            RegisterType(this, ["Probe/Item", "System.IEquatable<Probe/Item>", "System.Object"], Item.prototype, null);
          }
          N = 0;
          static $new$a9899676f1b5261e() {
            const $o = new Item;
            $o.$ctor$a9899676f1b5261e();
            return $o;
          }
          $ctor$a9899676f1b5261e() {
            const value = count + 1 | 0;
            __set_count(value);
            this.N = value | 0;
          }
        }

        let count = 0;
        function __set_count($v) {
          count = $v | 0;
        }

        function Make() {
          return CreateInstance(() => Item.$new$a9899676f1b5261e());
        }
        export function Run(x) {
          x = x | 0;
          count = 0;
          let total = 0;
          for (let i = 0; i < x; i++) {
            total = total + EnsureNotNull(Make()).N | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordDefault() => Check(
        """
        record Item
        {
            public int N;
            public Item()
            {
                N = ++count;
            }
        }

        static int count;

        static T Make<T>()
            where T : new() => new T();

        public static int Run(int x)
        {
            count = x;
            var a = default(Item);
            var b = Make<Item>();
            return (a is object ? 1 : 0) + b.N * 10;
        }
        """,
        """
        import { CreateInstance } from "./bcl/ActivatorModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Item {
          constructor() {
            RegisterType(this, ["Probe/Item", "System.IEquatable<Probe/Item>", "System.Object"], Item.prototype, null);
          }
          N = 0;
          static $new$a9899676f1b5261e() {
            const $o = new Item;
            $o.$ctor$a9899676f1b5261e();
            return $o;
          }
          $ctor$a9899676f1b5261e() {
            const value = count + 1 | 0;
            __set_count(value);
            this.N = value | 0;
          }
        }

        let count = 0;
        function __set_count($v) {
          count = $v | 0;
        }

        function Make() {
          return CreateInstance(() => Item.$new$a9899676f1b5261e());
        }
        export function Run(x) {
          x = x | 0;
          count = x | 0;
          const value = Make();
          return ((null ?? null) !== null ? 1 : 0) + Math.imul(EnsureNotNull(value).N, 10) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructTwice() => Check(
        """
        record struct Item
        {
            public int N;
            public Item()
            {
                N = ++count;
            }
        }

        static int count;

        static T Make<T>()
            where T : new() => new T();

        public static int Run(int x)
        {
            count = x;
            var a = Make<Item>();
            var b = Make<Item>();
            return a.N * 10 + b.N;
        }
        """,
        """
        import { CreateInstance } from "./bcl/ActivatorModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Item {
          constructor() {
            RegisterType(this, ["Probe/Item", "System.IEquatable<Probe/Item>", "System.ValueType", "System.Object"], Item.prototype, Item.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Item;
            $c.N = $source.N;
            return $c;
          }
          static $new() {
            const $o = new Item;
            $o.$ctor();
            return $o;
          }
          $ctor() {
            const value = count + 1 | 0;
            __set_count(value);
            this.N = value | 0;
          }
        }

        let count = 0;
        function __set_count($v) {
          count = $v | 0;
        }

        function Make() {
          return Clone(CreateInstance(() => Item.$new()));
        }
        export function Run(x) {
          x = x | 0;
          count = x | 0;
          const value = Clone(Make());
          const item = Clone(Make());
          return Math.imul(value.N, 10) + item.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructLoop() => Check(
        """
        record struct Item
        {
            public int N;
            public Item()
            {
                N = ++count;
            }
        }

        static int count;

        static T Make<T>()
            where T : new() => new T();

        public static int Run(int x)
        {
            count = 0;
            int sum = 0;
            for (int i = 0; i < x; i++)
                sum += Make<Item>().N;
            return sum;
        }
        """,
        """
        import { CreateInstance } from "./bcl/ActivatorModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Item {
          constructor() {
            RegisterType(this, ["Probe/Item", "System.IEquatable<Probe/Item>", "System.ValueType", "System.Object"], Item.prototype, Item.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Item;
            $c.N = $source.N;
            return $c;
          }
          static $new() {
            const $o = new Item;
            $o.$ctor();
            return $o;
          }
          $ctor() {
            const value = count + 1 | 0;
            __set_count(value);
            this.N = value | 0;
          }
        }

        let count = 0;
        function __set_count($v) {
          count = $v | 0;
        }

        function Make() {
          return Clone(CreateInstance(() => Item.$new()));
        }
        export function Run(x) {
          x = x | 0;
          count = 0;
          let total = 0;
          for (let i = 0; i < x; i++) {
            total = total + Make().N | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructDefault() => Check(
        """
        record struct Item
        {
            public int N;
            public Item()
            {
                N = ++count;
            }
        }

        static int count;

        static T Make<T>()
            where T : new() => new T();

        public static int Run(int x)
        {
            count = x;
            var a = default(Item);
            var b = Make<Item>();
            return a.N + b.N * 10;
        }
        """,
        """
        import { CreateInstance } from "./bcl/ActivatorModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Item {
          constructor() {
            RegisterType(this, ["Probe/Item", "System.IEquatable<Probe/Item>", "System.ValueType", "System.Object"], Item.prototype, Item.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new Item;
            $c.N = $source.N;
            return $c;
          }
          static $new() {
            const $o = new Item;
            $o.$ctor();
            return $o;
          }
          $ctor() {
            const value = count + 1 | 0;
            __set_count(value);
            this.N = value | 0;
          }
        }

        let count = 0;
        function __set_count($v) {
          count = $v | 0;
        }

        function Make() {
          return Clone(CreateInstance(() => Item.$new()));
        }
        export function Run(x) {
          x = x | 0;
          count = x | 0;
          const value = new Item;
          const item = Clone(Make());
          return value.N + Math.imul(item.N, 10) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
