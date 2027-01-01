using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

public sealed class LocalObjectTests : TranslationTest
{
    [Fact]
    public Task RecoveredAsyncLocalsKeepConstructorEffectsWithoutRegisteringDeadFrames() => CompareExports("""
        using System.Threading.Tasks;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            static int count;
            sealed class Item
            {
                public int Value;
                public Item(int n) { Value = n; count++; }
            }
            sealed class Other { public int Value; }
            public static async Task<int> Read(int x)
            {
                count = 0;
                var a = new Item(x);
                var b = new Other { Value = x + 2 };
                await Task.Yield();
                return a.Value + b.Value * 10 + count * 100;
            }
        }
        """, [int.MinValue, -1, 0, 2, int.MaxValue], module =>
        {
            Assert.True(Functions(module)["Read"].Async);
            Assert.Empty(module.Body.OfType<ImportDeclaration>());
            var constructor = Assert.Single(Nodes(module).OfType<MethodDefinition>(), m => m.Kind == PropertyKind.Constructor);
            Assert.Single(constructor.Value.Params);
        });

    [Fact]
    public Task CopiesBelongToTheReadOrTheCallerAndRemainOnUnknownDispatch() => CompareExports("""
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            struct Cell(int n) { public int Value = n; }
            class Box
            {
                public Cell Item;
                public Cell Read() => Item;
                public virtual Cell Select() => Item;
            }
            sealed class Other : Box
            {
                public override Cell Select() => new Cell(Item.Value + 2);
            }
            static int Change(Cell value) => ++value.Value;
            public static int Getter(int x)
            {
                var box = new Box { Item = new Cell(x) };
                return Change(box.Read()) + box.Item.Value * 10;
            }
            public static int Conditional(int x) => Change(x < 0 ? new Cell(-x) : new Cell(x + 1));
            public static int Virtual(int x)
            {
                Box box = x < 0 ? new Box() : new Other();
                box.Item = new Cell(x);
                return Change(box.Select()) + box.Item.Value * 10;
            }
        }
        """, [int.MinValue, -1, 0, 27, int.MaxValue], module =>
        {
            var functions = Functions(module);
            Assert.Empty(Calls(functions["Conditional"], "Clone"));
            Assert.DoesNotContain(Calls(functions["Getter"], "Clone"), call => call.Arguments.Count == 1);
            Assert.Contains(Calls(functions["Virtual"], "Clone"), call => call.Arguments.Count == 1);
        });

    [Fact]
    public Task StructFactoriesTransferOnlyIndependentResults() => CompareExports("""
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            struct Cell(int n) { public int Value = n; }
            static Cell saved;
            static Cell From(int x) => new Cell(x);
            static Cell Choose(int x) => x < 0 ? From(-x) : new Cell(x);
            static Cell Forward(int x) => Choose(x);
            static Cell Read() => saved;
            static Cell Recursive(int x) => x > 0 ? Recursive(x - 1) : new Cell(x);
            static int Update(Cell cell) => cell.Value += 3;

            public static int Fresh(int x) => Update(Forward(x));
            public static int Reuse(int x)
            {
                var original = From(x);
                return Update(original) * 10 + original.Value;
            }
            public static int Repeat(int x)
            {
                var original = From(x);
                int total = 0;
                for (int i = 0; i < 3; i++) total += Update(original);
                return total;
            }
            public static int Field(int x)
            {
                saved = From(x);
                return Update(Read()) * 10 + saved.Value;
            }
            public static int Address(int x)
            {
                var cell = From(x);
                ref int alias = ref cell.Value;
                cell = From(x + 1);
                alias += 42;
                return cell.Value;
            }
            public static int Cycle(int x) => Update(Recursive(x & 3));
        }
        """, [int.MinValue, -5, 0, 1, 7, int.MaxValue], module =>
        {
            var functions = Functions(module);
            foreach (var name in new[] { "Fresh", "Forward", "Choose", "From" })
                Assert.Empty(Calls(functions[name], "Clone"));
            Assert.Single(Calls(functions["Reuse"], "Clone"));
            Assert.Single(Calls(functions["Repeat"], "Clone"));
            Assert.Contains(Calls(functions["Address"], "Clone"), call => call.Arguments.Count == 2);
            Assert.NotEmpty(Calls(functions["Cycle"], "Clone"));
        });

    [Fact]
    public Task OnlyCompletedDereferencesProveTheSameReceiverNonNull() => CompareExports("""
        using System;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            sealed class Point
            {
                public int X, Y;
                public int Read() => Y;
            }
            static int Sum(Point p) => p.X + p.Y + p.Read();
            static int Shift(Point p)
            {
                p.X++;
                return p.Y + p.X;
            }
            static int Pair(int[] a) => a.Length + a.Length;
            static void Clear(ref Point p) => p = null;
            static int Alias(Point p)
            {
                var x = p.X;
                Clear(ref p);
                return x + p.Y;
            }
            static int Branch(Point p, bool use) => (use ? p.X : 1) + p.Y;
            static int Optional(Point p) => (p?.Read() ?? 0) + p.Y;
            static int BeforeBranch(Point p, bool use) => p.X + (use ? p.Y : 1) + p.Read();
            static int BeforeOptional(Point p, Point other) => p.X + (other?.Read() ?? 0) + p.Y;
            static int BeforeInline(Point p, int x) => p.X + Math.Max(x, 1) + p.Y;
            static int Recover(Point p)
            {
                try { return p.X; }
                catch (NullReferenceException) { return p.Y; }
            }
            public static int Run(int x)
            {
                var p = x > 0 ? new Point { X = x, Y = 7 } : null;
                int value;
                try { value = Pair(x >= 0 ? new int[2] : null); }
                catch (NullReferenceException) { value = -64; }
                try { value += Sum(p); } catch (NullReferenceException) { value += 1; }
                try { value += Shift(p); } catch (NullReferenceException) { value += 2; }
                try { value += Alias(p); } catch (NullReferenceException) { value += 4; }
                try { value += Branch(p, x != 0); } catch (NullReferenceException) { value += 8; }
                try { value += Optional(p); } catch (NullReferenceException) { value += 16; }
                try { value += BeforeBranch(p, x != 1); } catch (NullReferenceException) { value += 64; }
                try { value += BeforeOptional(p, x == 1 ? null : p); } catch (NullReferenceException) { value += 128; }
                try { value += BeforeInline(p, x); } catch (NullReferenceException) { value += 256; }
                try { value += Recover(p); } catch (NullReferenceException) { value += 32; }
                return value;
            }
        }
        """, [-1, 0, 1, 9], module =>
        {
            var functions = Functions(module);
            var names = new[] { "Sum", "Shift", "Pair", "Optional", "Branch", "Recover", "Alias" };
            Assert.Equal([1, 1, 1, 1, 2, 2, 2], names.Select(name => Calls(functions[name], "EnsureNotNull").Count()));
            foreach (var name in new[] { "BeforeBranch", "BeforeOptional", "BeforeInline" })
                Assert.Single(Calls(functions[name], "EnsureNotNull"));
        });

    [Fact]
    public Task LocalReferencesUseNativeConstructionWithoutRegistration() => CompareExports("""
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            private static int calls;
            private sealed class Item
            {
                public int Count;
                public Item(int Item) { Count = Item; calls++; }
                public int Add(int n) => Count += n;
            }
            private sealed class Empty { public int X; }
            public static int Read(int x)
            {
                calls = 0;
                var a = new Item(x);
                var b = a;
                b.Add(2);
                return a.Count + calls * 17;
            }
            public static int Written(int x) => new Empty { X = x + 1 }.X;
        }
        """, [-1, 0, 3, int.MaxValue], module =>
        {
            Assert.Empty(module.Body.OfType<ImportDeclaration>());
            Assert.Empty(Calls(module, "RegisterType"));
            var constructor = Assert.Single(Nodes(module).OfType<MethodDefinition>(), m => m.Kind == PropertyKind.Constructor);
            Assert.Single(constructor.Value.Params);
            Assert.Equal(2, Nodes(module).OfType<NewExpression>().Count());
            Assert.Single(MemberCalls(Functions(module)["Read"], "Add"));
        });

    [Fact]
    public Task StaticFactoriesAndOperatorsUseOnlyDirectLocalInstances() => CompareExports("""
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            static int created;
            sealed class Item
            {
                int n;
                Item(int n) { this.n = n; created++; }
                int Value() => n;
                public static Item Create(int n) => new Item(n);
                public static Item Keep(Item value) => value;
                public static Item operator +(Item left, Item right) => new Item(left.Value() + right.Value());
                public static int Read(Item value) => value.Value();
            }
            public static int Sum(int x)
            {
                created = 0;
                var a = Item.Create(x);
                var b = Item.Create(5);
                var c = a + b;
                return Item.Read(Item.Keep(c)) + Item.Read(a) + created * 100;
            }
        }
        """, [int.MinValue, -1, 0, 2, int.MaxValue], module =>
        {
            Assert.Empty(Calls(module, "RegisterType"));
            Assert.Empty(Calls(module, "EnsureNotNull"));
            Assert.Single(MemberCalls(module, "op_Addition"));
        });

    [Fact]
    public Task EscapingFactoryResultsAndUnknownArgumentsRetainTheirChecks() => CompareExports("""
        using System;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            static object saved = null!;
            sealed class Item(int n)
            {
                public static Item Create(int n) => new Item(n);
                public static Item Save(Item x) { saved = x; return x; }
                public static int Read(Item x) => x.Value();
                int Value() => n;
            }
            sealed class Wrapped(int n)
            {
                public static Wrapped Create(int n) => new Wrapped(n);
                public int Value() => n;
            }
            static bool IsItem(object x) => x is Item;
            static bool IsWrapped(object x) => x is Wrapped;
            public static int Save(int x)
            {
                var a = Item.Save(Item.Create(x));
                return IsItem(saved) ? Item.Read(a) : -1;
            }
            public static int Nullable(int x)
            {
                try { return Item.Read(x == 0 ? null! : Item.Create(x)); }
                catch (NullReferenceException) { return 71; }
            }
            public static int Delegate(int x)
            {
                Func<int, Wrapped> factory = Wrapped.Create;
                var a = factory(x);
                return IsWrapped(a) ? a.Value() + Wrapped.Create(5).Value() : 43;
            }
        }
        """, [-1, 0, 2, int.MaxValue], module =>
        {
            Assert.Equal(2, Calls(module, ImportedName(module, "./bcl/MetadataModule.js", "RegisterType")).Count());
            Assert.NotEmpty(Calls(module, "EnsureNotNull"));
        });

    [Fact]
    public Task OneEscapingAllocationOrReceiverKeepsTheEntireTypeRegistered() => CompareExports("""
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            private sealed class Stored(int RegisterType)
            {
                public int Value = RegisterType;
            }
            private sealed class Published
            {
                public Published() { last = this; }
            }
            private sealed class Returned { public object Get() => this; }
            private static object last = null!;
            private static bool Check(object value) => value is Stored;
            public static int Local(int x) => new Stored(x).Value;
            public static int ViaCall(int x) => Check(new Stored(x)) ? x : x + 1;
            public static int ViaConstructor(int x)
            {
                new Published();
                return last is Published ? x : x + 1;
            }
            public static int ViaMethod(int x) => new Returned().Get() is Returned ? x : x + 1;
        }
        """, [-2, 0, 3], module =>
        {
            var register = ImportedName(module, "./bcl/MetadataModule.js", "RegisterType");
            Assert.Equal(3, Calls(module, register).Count());
            Assert.Equal(4, Nodes(module).OfType<NewExpression>().Count());
        });

    [Fact]
    public Task ConstructorChainsAndHiddenMembersKeepTheDeclaringType() => CompareExports("""
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            private class Base
            {
                protected int n;
                public Base(int n) => this.n = n;
                public int Read() => n;
            }
            private sealed class Child : Base
            {
                public Child(int n) : base(n + 1) { n++; this.n += n; }
                public new int Read() => n + 19;
            }
            private sealed class Many
            {
                public int Count;
                public Many() : this(17) { Count++; }
                public Many(int n) => Count = n;
            }
            public static int Run(int x)
            {
                var item = new Child(x);
                Base parent = item;
                return parent.Read() * 31 + item.Read() + new Many(x).Count - new Many().Count;
            }
        }
        """, [-2, 0, 3, int.MaxValue], module =>
        {
            Assert.NotEmpty(Nodes(module).OfType<Super>());
            var owner = Assert.Single(module.Body.OfType<ClassDeclaration>(),
                type => type.Body.Body.OfType<MethodDefinition>().Count(m => m.Static) == 2);
            var factories = owner.Body.Body.OfType<MethodDefinition>().Where(m => m.Static)
                .Select(m => Assert.IsType<Identifier>(m.Key).Name).ToHashSet();
            Assert.Equal(2, factories.Count);
            var calls = Nodes(Functions(module)["Run"]).OfType<CallExpression>()
                .Select(call => call.Callee).OfType<MemberExpression>()
                .Where(member => member.Object is Identifier id && id.Name == owner.Id!.Name)
                .Select(member => Assert.IsType<Identifier>(member.Property).Name);
            Assert.True(factories.SetEquals(calls));
        });
}
