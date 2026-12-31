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
            const value = count + 1 | 0;
            count = value;
            this.N = value;
          }
          N = 0;
        }

        let count = 0;

        function Make() {
          return CreateInstance(() => new Item);
        }
        export function Run(x) {
          x |= 0;
          count = x;
          const value2 = Make();
          const value = Make();
          return EnsureNotNull(value2).N * 10 + EnsureNotNull(value).N | 0;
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
            const value = count + 1 | 0;
            count = value;
            this.N = value;
          }
          N = 0;
        }

        let count = 0;

        function Make() {
          return CreateInstance(() => new Item);
        }
        export function Run(x) {
          x |= 0;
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
            const value = count + 1 | 0;
            count = value;
            this.N = value;
          }
          N = 0;
        }

        let count = 0;

        function Make() {
          return CreateInstance(() => new Item);
        }
        export function Run(x) {
          x |= 0;
          count = x;
          return (null !== null) + EnsureNotNull(Make()).N * 10 | 0;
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
            count = value;
            this.N = value;
          }
        }

        let count = 0;

        function Make() {
          return Clone(CreateInstance(() => Item.$new()));
        }
        export function Run(x) {
          x |= 0;
          count = x;
          const value = Clone(Make());
          const item = Clone(Make());
          return value.N * 10 + item.N | 0;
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
            count = value;
            this.N = value;
          }
        }

        let count = 0;

        function Make() {
          return Clone(CreateInstance(() => Item.$new()));
        }
        export function Run(x) {
          x |= 0;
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
            count = value;
            this.N = value;
          }
        }

        let count = 0;

        function Make() {
          return Clone(CreateInstance(() => Item.$new()));
        }
        export function Run(x) {
          x |= 0;
          count = x;
          const value = new Item;
          const item = Clone(Make());
          return value.N + item.N * 10 | 0;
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
            const value = count + 1 | 0;
            count = value;
            this.N = value;
          }
          N = 0;
        }

        let count = 0;

        function Make() {
          return CreateInstance(() => new Item);
        }
        export function Run(x) {
          x |= 0;
          count = x;
          const value2 = Make();
          const value = Make();
          return EnsureNotNull(value2).N * 10 + EnsureNotNull(value).N | 0;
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
            const value = count + 1 | 0;
            count = value;
            this.N = value;
          }
          N = 0;
        }

        let count = 0;

        function Make() {
          return CreateInstance(() => new Item);
        }
        export function Run(x) {
          x |= 0;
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
            const value = count + 1 | 0;
            count = value;
            this.N = value;
          }
          N = 0;
        }

        let count = 0;

        function Make() {
          return CreateInstance(() => new Item);
        }
        export function Run(x) {
          x |= 0;
          count = x;
          return (null !== null) + EnsureNotNull(Make()).N * 10 | 0;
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
            count = value;
            this.N = value;
          }
        }

        let count = 0;

        function Make() {
          return Clone(CreateInstance(() => Item.$new()));
        }
        export function Run(x) {
          x |= 0;
          count = x;
          const value = Clone(Make());
          const item = Clone(Make());
          return value.N * 10 + item.N | 0;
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
            count = value;
            this.N = value;
          }
        }

        let count = 0;

        function Make() {
          return Clone(CreateInstance(() => Item.$new()));
        }
        export function Run(x) {
          x |= 0;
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
            count = value;
            this.N = value;
          }
        }

        let count = 0;

        function Make() {
          return Clone(CreateInstance(() => Item.$new()));
        }
        export function Run(x) {
          x |= 0;
          count = x;
          const value = new Item;
          const item = Clone(Make());
          return value.N + item.N * 10 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
