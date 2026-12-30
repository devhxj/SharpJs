using Acornima.Ast;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

/// <summary>动态调用需要先闭合声明、做重载选择，再检查选中方法的约束。所有结果均与同一份 CIL 比较。</summary>
public sealed class DynamicInferenceTests : TranslationTest
{
    [Fact]
    public Task ConstraintsDistinguishPublicConstructorsBoxingAndInheritance() => CompareExports("""
        using Microsoft.CSharp.RuntimeBinder;
        public interface IMarker { }
        public abstract class Base { public Base() { } }
        public class Derived : Base, IMarker { public int Value; }
        public class Other : Base { }
        public class Private
        {
            private Private() { }
            public static Private Create() => new Private();
        }
        public class Parameterized { public Parameterized(int n) { } }
        public struct Token : IMarker { }
        public class Service
        {
            public int NeedReference<T>(T item) where T : class => 1;
            public int NeedValue<T>(T item) where T : struct => 2;
            public int NeedCtor<T>(T item) where T : new() => 3;
            public int NeedsBoth<T>(T item) where T : Base, IMarker => 4;
            public int NeedsMarker<T>(T item) where T : IMarker => 5;
            public int Related<T,U>(T a, U b) where T : U => 6;
        }
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Success(int x)
            {
                dynamic service = new Service();
                var d = new Derived();
                Base b = d;
                object o = d;
                return service.NeedReference(d) + service.NeedValue(x) + service.NeedCtor(d) +
                    service.NeedCtor(x) + service.NeedCtor(o) + service.NeedsBoth(d) +
                    service.NeedsMarker(new Token()) + service.Related(d, b);
            }
            public static int InvalidCtor(int x)
            {
                dynamic service = new Service();
                int error = 0;
                Base b = new Derived();
                try { return service.NeedCtor(b); } catch (RuntimeBinderException) { error |= 1; }
                try { return service.NeedCtor(Private.Create()); } catch (RuntimeBinderException) { error |= 2; }
                try { return service.NeedCtor(new Parameterized(x)); } catch (RuntimeBinderException) { error |= 4; }
                try { return service.NeedCtor(new int[0]); } catch (RuntimeBinderException) { return error | 8; }
            }
            public static int InvalidType(int x)
            {
                dynamic service = new Service();
                int error = 0;
                try { return service.NeedReference(x); } catch (RuntimeBinderException) { error |= 1; }
                try { return service.NeedValue((int?)x); } catch (RuntimeBinderException) { error |= 2; }
                try { return service.NeedsBoth(new Other()); } catch (RuntimeBinderException) { error |= 4; }
                try { return service.NeedsBoth(new Token()); } catch (RuntimeBinderException) { error |= 8; }
                try { return service.Related(new Other(), new Derived()); } catch (RuntimeBinderException) { return error | 16; }
            }
        }
        """, [-1, 0, 42], module =>
    {
        var ctors = Registrations(module, "NeedCtor").ToArray();
        Assert.Equal(3, ctors.Count(call => call.Arguments[3] is StringLiteral));
        Assert.Equal(4, ctors.Count(call => call.Arguments[3] is NullLiteral));
        Assert.Equal(2, Registrations(module, "NeedsBoth").Count(call => call.Arguments[3] is NullLiteral));
    });

    [Fact]
    public Task NestedTypeArgumentsAndArrayRanksPreserveTheirDeclaredShape() => CompareExports("""
        using Microsoft.CSharp.RuntimeBinder;
        public class Cell<T> { }
        public class Other<T> { }
        public class Pair<A, B> { }
        public class Service
        {
            public int Read<T>(Cell<Pair<int, T[]>> item) => typeof(T) == typeof(string) ? 1 : 2;
            public int Same<T>(Pair<T, T> pair) => 3;
            public int Shape<T>(T[,] values) => 4;
            public int Shape<T>(T[] values) => 5;
            public int Unknown<T,U>(T value) => 6;
        }
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Success(int x)
            {
                dynamic service = new Service();
                return service.Read(new Cell<Pair<int, string[]>>()) * 1000 +
                    service.Same(new Pair<int, int>()) * 100 +
                    service.Shape(new int[1, 1]) * 10 + service.Shape(new bool[1]);
            }
            public static int Failure(int x)
            {
                dynamic service = new Service();
                int failures = 0;
                try { return service.Read(new Other<int>()); } catch (RuntimeBinderException) { failures |= 1; }
                try { return service.Read(x); } catch (RuntimeBinderException) { failures |= 2; }
                try { return service.Read(new Cell<Pair<int, string>>()); } catch (RuntimeBinderException) { failures |= 4; }
                try { return service.Same(new Pair<int, string>()); } catch (RuntimeBinderException) { failures |= 8; }
                try { return service.Shape(x); } catch (RuntimeBinderException) { failures |= 16; }
                try { return service.Unknown(x); } catch (RuntimeBinderException) { return failures | 32; }
            }
        }
        """, [0, 1], module =>
    {
        Assert.Single(Registrations(module, "Read"));
        Assert.Single(Registrations(module, "Same"));
        Assert.Equal(2, Registrations(module, "Shape").Count());
        Assert.Empty(Registrations(module, "Unknown"));
    });

    [Fact]
    public Task RepeatedBoundsUseTheActualArgumentsAtEachInvocation() => CompareExports("""
        using Microsoft.CSharp.RuntimeBinder;
        public class Base { }
        public class Derived : Base { }
        public class Service
        {
            public int Pair<T>(T a, T b)
            {
                if (typeof(T) == typeof(long)) return 1;
                if (typeof(T) == typeof(int)) return 2;
                if (typeof(T) == typeof(string)) return 3;
                if (typeof(T) == typeof(Base)) return 4;
                if (typeof(T) == typeof(object)) return 5;
                return 6;
            }
            public int Pair(object a, object b) => 7;
            public int Only<T>(T a, T b) => 8;
        }
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            private static int Read(dynamic a, dynamic b)
            {
                dynamic service = new Service();
                return service.Pair(a, b);
            }
            public static int Numbers(int x)
            {
                dynamic service = new Service();
                return service.Pair(x, (long)x) * 100 + service.Pair((long)x, x) * 10 + service.Pair(x, x);
            }
            public static int Text(int x)
            {
                dynamic service = new Service();
                return service.Pair("hi", null) * 100 + service.Pair(null, "hi") * 10 + service.Pair(null, null);
            }
            public static int Reference(int x)
            {
                dynamic service = new Service();
                return service.Pair(new Base(), new Derived()) * 10 + service.Pair(new Derived(), new Base());
            }
            public static int SeveralSources(int x)
            {
                return Read(x, x) * 100 + Read((long)x, x) * 10 + Read("hi", null);
            }
            public static int NoType(int x)
            {
                dynamic service = new Service();
                try { return service.Only(x, "s"); } catch (RuntimeBinderException) { }
                try { return service.Only(null, null); } catch (RuntimeBinderException) { return service.Only(null, "s"); }
            }
        }
        """, [int.MinValue, -1, 0, 1, int.MaxValue], module =>
    {
        Assert.NotEmpty(Registrations(module, "Pair"));
        Assert.Single(Registrations(module, "Only"));
    });

    [Fact]
    public Task BoundsFollowImplementedInterfacesAndBoxedOrConstructedSources() => CompareExports("""
        using Microsoft.CSharp.RuntimeBinder;
        public interface IKey<T> { }
        public class Entry<T> : IKey<T> { public Entry(int value) { } }
        public class Special : Entry<string> { public Special() : base(0) { } }
        public class Both : IKey<int>, IKey<string> { }
        public class Service
        {
            public int Key<T>(IKey<T> item) => typeof(T) == typeof(string) ? 1 : 2;
            public int Value<T>(Entry<T> item) => 3;
            public int Elements<T>(System.Collections.Generic.IEnumerable<T> items) => 4;
            public int Type<T>(T value) => typeof(T) == typeof(int) ? 5 : 6;
        }
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Derived(int x)
            {
                dynamic service = new Service();
                return service.Key(new Special()) * 100 + service.Value(new Special()) * 10 + service.Elements(new int[0]);
            }
            public static int Ambiguous(int x)
            {
                dynamic service = new Service();
                try { return service.Key(new Both()); } catch (RuntimeBinderException) { return 7; }
            }
            public static int Constructor(int x)
            {
                dynamic n = x;
                dynamic service = new Service();
                return service.Key(new Entry<int>(n));
            }
            public static int Nullable(int x)
            {
                int? n = x > 0 ? x : null;
                dynamic arg = n;
                dynamic service = new Service();
                try { return service.Type(arg); } catch (RuntimeBinderException) { return 8; }
            }
            public static int Branch(int x)
            {
                dynamic service = new Service();
                dynamic value = x > 0 ? (object)x : "hi";
                return service.Type(value);
            }
        }
        """, [-7, 0, 42], module =>
    {
        Assert.Equal(2, Registrations(module, "Key").Count());
        Assert.Single(Registrations(module, "Value"));
        Assert.Single(Registrations(module, "Elements"));
    });

    [Fact]
    public Task VarianceAndNullableConversionsUseTheWholeClosedSignature() => CompareExports("""
        using Microsoft.CSharp.RuntimeBinder;
        public class Base { }
        public class Child : Base { }
        public interface IOut<out T> { }
        public interface IIn<in T> { }
        public class Pipe<T> : IOut<T>, IIn<T> { }
        public class Target
        {
            public int Send<T>(IOut<T> source, IIn<T> target) => typeof(T) == typeof(Base) ? 1 : 2;
            public int Pull<T>(IOut<T> source, T item) => typeof(T) == typeof(Base) ? 3 : 4;
            public int Read<T>(T? source, T fallback) where T : struct => source.HasValue ? 5 : 6;
            public int Convert<T>(T value, T other) => typeof(T) == typeof(int?) ? 7 : 8;
            public int Pick<T>(T first, T second, int mode) => typeof(T) == typeof(object) ? mode : -1;
        }
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Related(int x)
            {
                dynamic target = new Target();
                return target.Send(new Pipe<Child>(), new Pipe<Base>()) * 10 +
                    target.Pull(new Pipe<Child>(), new Base());
            }
            public static int Unrelated(int x)
            {
                dynamic target = new Target();
                try { return target.Send(new Pipe<Base>(), new Pipe<Child>()); }
                catch (RuntimeBinderException) { return -3; }
            }
            public static int Lifted(int x)
            {
                dynamic target = new Target();
                int? item = x > 0 ? x : null;
                return target.Read(item, x) * 100 + target.Convert(item, x) * 10 + target.Convert(x, item);
            }
            public static int Boxing(int x)
            {
                dynamic target = new Target();
                object obj = "x";
                return target.Pick(x, obj, x);
            }
        }
        """, [-3, 0, 1, 17], module =>
    {
        Assert.Single(Registrations(module, "Send"));
        Assert.Single(Registrations(module, "Pull"));
        Assert.Single(Registrations(module, "Read"));
        Assert.Single(Registrations(module, "Pick"));
    });

    [Fact]
    public Task NumericOverloadsShareConversionsWithInference() => CompareExports("""
        using Microsoft.CSharp.RuntimeBinder;
        public class Target
        {
            public int Widen(ushort x) => x;
            public int Widen(double x) => 2;
            public int Unsigned(uint x) => (int)(x >> 16);
            public int Unsigned(long x) => (int)(x >> 32);
            public int Sum<T>(T first, T second) => typeof(T) == typeof(long) ? 3 : 4;
            public int Float(double x) => (int)x;
            public int NotChar(char value) => value;
            public int IsNumber(int n) => n;
        }
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Character(int x)
            {
                dynamic target = new Target();
                return target.Widen((char)x);
            }
            public static int Floating(int x)
            {
                dynamic target = new Target();
                return target.Float((float)(x % 7)) * 10 + target.Sum((uint)x, (long)x);
            }
            public static int Signed(int x)
            {
                dynamic target = new Target();
                return target.Unsigned((uint)x) + target.Unsigned(x);
            }
            public static int Bad(int x)
            {
                dynamic target = new Target();
                try { return target.NotChar((ushort)x); } catch (RuntimeBinderException) { }
                try { return target.IsNumber(false); } catch (RuntimeBinderException) { return -1; }
            }
        }
        """, [int.MinValue, -1, 0, 65, int.MaxValue], module =>
    {
        Assert.Equal(2, Registrations(module, "Unsigned").Count());
        Assert.Single(Registrations(module, "Sum"));
    });

    [Fact]
    public Task RecoveredArgumentsFollowConstructorsReceiversAndClosedForwarders() => CompareExports("""
        using Microsoft.CSharp.RuntimeBinder;
        public class Entry<T> { public Entry(int n) { } }
        public class Service
        {
            public int Id<T>(T arg) => typeof(T) == typeof(int) ? 1 :
                typeof(T) == typeof(string) ? 2 : typeof(T) == typeof(Entry<long>) ? 3 : 4;
            public int Key<T>(Entry<T> arg) => typeof(T) == typeof(long) ? 5 : 6;
        }
        public sealed class Consumer
        {
            public int Result;
            public Consumer(int ignore, dynamic arg) { Result = Read(ignore, (object)arg); }
            public int Read(int ignore, dynamic arg)
            {
                dynamic service = new Service();
                return service.Id(arg);
            }
        }
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            static int Forward<T>(T item) => new Consumer(0, item).Result;
            public static int Call(int x)
            {
                var obj = new Consumer(x, "s");
                return obj.Result * 100 + obj.Read(1, new Entry<long>(x)) * 10 + Forward(x);
            }
            public static int Construct(int x)
            {
                dynamic n = x;
                dynamic service = new Service();
                dynamic item = new Entry<long>(n);
                return service.Key(item);
            }
            public static int Unknown(int x)
            {
                dynamic service = new Service();
                dynamic missing = null;
                try { return service.Id(missing); } catch (RuntimeBinderException) { return 7; }
            }
        }
        """, [-20, 0, 31], module =>
    {
        Assert.Equal(3, Registrations(module, "Id").Count());
        Assert.Single(Registrations(module, "Key"));
    });

    [Fact]
    public Task LowerAndUpperBoundsFollowNestedVarianceAndExactValueArguments() => CompareExports("""
        using Microsoft.CSharp.RuntimeBinder;
        public interface IIn<in T> { }
        public interface IOut<out T> { }
        public class Base { }
        public class Child : Base { }
        public class Target
        {
            public int Item<T>(IIn<IIn<T>> source, T other) => typeof(T) == typeof(Base) ? 1 : 2;
            public int Exact<T>(IOut<T> source, T other) => 3;
            public int Upper<T>(IIn<IOut<T>> source, T other) => typeof(T) == typeof(Base) ? 4 : 5;
            public int Comparable<T>(System.IComparable<T> value) => typeof(T) == typeof(int) ? 6 : 7;
        }
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Nested(int x)
            {
                dynamic service = new Target();
                IIn<IIn<Child>> child = null;
                IIn<IOut<Base>> parent = null;
                return service.Item(child, new Base()) * 10 + service.Upper(parent, new Child());
            }
            public static int Value(int x)
            {
                dynamic service = new Target();
                IOut<int> exact = null;
                try { return service.Exact(exact, (long)x); }
                catch (RuntimeBinderException) { return service.Exact(exact, x); }
            }
            public static int Primitive(int x)
            {
                dynamic service = new Target();
                return service.Comparable(x) * 10 + service.Comparable("s");
            }
        }
        """, [-3, 0, 9], module =>
    {
        Assert.Single(Registrations(module, "Item"));
        Assert.Single(Registrations(module, "Upper"));
        Assert.Single(Registrations(module, "Exact"));
        Assert.Equal(2, Registrations(module, "Comparable").Count());
    });

    private static IEnumerable<CallExpression> Registrations(Module module, string name) =>
        Calls(module, "DynamicRegisterMember").Where(c => c.Arguments[2] is StringLiteral text && text.Value == name);
}
