using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

public sealed class LocalObjectTests : TranslationTest
{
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
