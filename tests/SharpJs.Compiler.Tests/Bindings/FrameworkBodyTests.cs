using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.Emit;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Reachability;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests;

/// <summary>用固定元数据测试框架实现的准入条件，不依赖特定 SDK 的内部类名或方法体。</summary>
public sealed class FrameworkBodyTests : TranslationTest, IDisposable
{
    private sealed class Shape { public int Value; }
    private sealed class Holder<T>
    {
        public static T? Item = default;
        public static T Echo(T input) => input;
    }

    private sealed class Bodies
    {
        [ThreadStatic] public static int ThreadValue;
        public static void Reset() => ThreadValue = 0;
        [Obsolete] public static int Shared = 0;
        public static Shape Current = new();
        public static Stream? Reference = null;
        public static int[] Data = [1, 2, 3, 4, 5, 6, 7, 8, 9];
        public static int Identity(int x) => x;
        public static int IdentityOf<T>(int x) => x;
        public static int Recursive(int x) => Recursive(x);
        public static void Reversed(int x, int y) => Reversed(y, x);
        public static void Changed(int x) => Changed(x + 1);
        public int Instance(int x) => Instance(x);
        public static int Unsupported() => throw new PlatformNotSupportedException();
        public static int InvalidState() => throw new InvalidOperationException();
        public static int NeedsLayout(int x)
        {
            var value = new Shape { Value = x };
            Replace(ref value);
            return value.Value;
        }
        private static void Replace(ref Shape current) => current = new Shape { Value = 1 };
        public static int NeedsTypedReference(int value)
        {
            TypedReference reference = __makeref(value);
            return Read(reference) + Read(reference);
        }
        private static int Read(TypedReference reference) => __refvalue(reference, int);
        [MethodImpl(MethodImplOptions.Synchronized)]
        public static int Locked(int value) => value;
    }

    private readonly AssemblySet _set = AssemblySet.Open(typeof(Bodies).Assembly.Location,
        [AppContext.BaseDirectory, TestRuntime.Directory]);
    private readonly FrameworkBodies _bodies = new();
    private LoadedAssembly Image => _set.Main;
    private MetadataReader Reader => Image.Metadata;

    public void Dispose() => _set.Dispose();

    private TypeDefinitionHandle Owner(Type type)
    {
        Assert.True(Image.TryFindType(type.FullName!.Replace('+', '/'), out var handle));
        return handle;
    }

    private MethodDefinitionHandle Method(Type type, string name) =>
        Assert.Single(Reader.GetTypeDefinition(Owner(type)).GetMethods(), h => Reader.StringComparer.Equals(Reader.GetMethodDefinition(h).Name, name));

    [Fact]
    public void OrdinaryRecursionAndThrowBodiesAreNotVmPlaceholders()
    {
        using var session = new ILAstSession(_set, execution: true);
        foreach (var name in new[] { "Identity", "Recursive", "Reversed", "Changed", "Instance", "Unsupported", "InvalidState" })
        {
            var method = Method(typeof(Bodies), name);
            Assert.True(_bodies.Register(_set, BindingTable.Default, Image, method, Instantiation.Empty,
                new TypeNameFormatter(_set), session), _bodies.Limitation(Image, method, Instantiation.Empty));
            Assert.True(_bodies.Contains(Image, method, Instantiation.Empty));
        }
    }

    [Fact]
    public void BareCoreLibIntrinsicThrowsRequireVmSubstitution()
    {
        using var session = new ILAstSession(_set, execution: true);
        var formatter = new TypeNameFormatter(_set);
        var core = _set.LoadFile(typeof(object).Assembly.Location);
        foreach (var (type, name, code) in new[]
        {
            (typeof(Unsafe), nameof(Unsafe.As), PrimitiveTypeCode.Object),
            (typeof(RuntimeHelpers), "IsBitwiseEquatable", PrimitiveTypeCode.Char)
        })
        {
            Assert.True(core.TryFindType(type.FullName!, out var owner));
            var method = Assert.Single(core.Metadata.GetTypeDefinition(owner).GetMethods(), h =>
                core.Metadata.StringComparer.Equals(core.Metadata.GetMethodDefinition(h).Name, name) &&
                core.Metadata.GetMethodDefinition(h).GetGenericParameters().Count == 1);
            var inst = new Instantiation([], [formatter.GetPrimitiveType(code)]);
            Assert.False(_bodies.Register(_set, BindingTable.Default, core, method, inst, formatter, session));
            Assert.Contains("异常占位体", _bodies.Limitation(core, method, inst));
        }
    }

    [Fact]
    public void ClosedAndOpenMethodDecisionsDoNotShareTheSameCacheEntry()
    {
        using var session = new ILAstSession(_set, execution: true);
        var formatter = new TypeNameFormatter(_set);
        var openType = new TypeInfo("T", TypeSource.GenericParameter, GenericParameterIndex: 0);
        var openMethod = new TypeInfo("T", TypeSource.GenericMethodParameter, GenericParameterIndex: 0);
        var number = formatter.GetPrimitiveType(PrimitiveTypeCode.Int32);
        var generic = Method(typeof(Bodies), "IdentityOf");
        var echo = Method(typeof(Holder<>), "Echo");
        void Check(MethodDefinitionHandle method, Instantiation instance, string? reason)
        {
            for (int repeat = 0; repeat < 2; repeat++)
            {
                bool accepted = _bodies.Register(_set, BindingTable.Default, Image, method, instance, formatter, session);
                Assert.Equal(reason == null, accepted);
                Assert.Equal(accepted, _bodies.Contains(Image, method, instance));
                if (reason != null) Assert.Contains(reason, _bodies.Limitation(Image, method, instance));
            }
        }
        Check(generic, Instantiation.Empty, "缺少闭合");
        Check(generic, new([], [openMethod]), "缺少闭合");
        Check(generic, new([], [number]), null);
        Check(echo, Instantiation.Empty, "缺少闭合");
        Check(echo, new([openType], []), "缺少闭合");
        Check(echo, new([number], []), null);
        // 传递引用和持有引用局部量不依赖被指对象的内部布局。TypedReference
        // 仍要求 CLR 的动态类型与地址配对，验证不应因为前一次闭合实例被接受。
        Check(echo, new([Image.DefinitionType(Owner(typeof(Shape)))], []), null);
        Check(echo, new([formatter.GetPrimitiveType(PrimitiveTypeCode.TypedReference)], []), "闭合签名");
        // 可空元素的签名只传递其载荷或 null，不能因此允许读取 Nullable 的 CLR 字段，
        // 也不能通过多层数组隐藏原本没有表示的载荷。
        var core = _set.LoadFile(typeof(Nullable<>).Assembly.Location);
        Assert.True(core.TryFindType(typeof(Nullable<>).FullName!, out var nullable));
        TypeInfo Vector(PrimitiveTypeCode code) => formatter.GetSZArrayType(formatter.GetGenericInstantiation(
            core.DefinitionType(nullable), [formatter.GetPrimitiveType(code)]));
        Check(echo, new([Vector(PrimitiveTypeCode.Int64)], []), null);
        Check(echo, new([Vector(PrimitiveTypeCode.TypedReference)], []), "闭合签名");
        Assert.False(_bodies.RegisterLayout(_set, BindingTable.Default, core, nullable, new([number], []), formatter));
        Check(Method(typeof(Bodies), "Locked"), Instantiation.Empty, "监视器");
        Check(Method(typeof(Bodies), "NeedsLayout"), Instantiation.Empty, null);
        Check(Method(typeof(Bodies), "NeedsTypedReference"), Instantiation.Empty, "局部量");
    }

    [Fact]
    public void FieldRegistrationDistinguishesThreadStorageRvaAndClosedOrdinaryFields()
    {
        var formatter = new TypeNameFormatter(_set);
        void Check(FieldDefinitionHandle field, Instantiation inst, bool expected)
        {
            Assert.Equal(expected, _bodies.RegisterField(_set, BindingTable.Default, Image, field, inst, formatter));
            Assert.Equal(expected, _bodies.HasField(Image, field, inst.Key));
        }
        FieldDefinitionHandle Field(Type type, string name) =>
            Assert.Single(Reader.GetTypeDefinition(Owner(type)).GetFields(), h => Reader.StringComparer.Equals(Reader.GetFieldDefinition(h).Name, name));
        Check(Field(typeof(Bodies), "ThreadValue"), Instantiation.Empty, false);
        Check(Field(typeof(Bodies), "Shared"), Instantiation.Empty, true);
        Check(Field(typeof(Bodies), "Current"), Instantiation.Empty, false);
        // Stream 的框架布局可验证，业务 Shape 不在此框架字段准入范围内。
        Check(Field(typeof(Bodies), "Reference"), Instantiation.Empty, true);
        Check(Field(typeof(Bodies), "Data"), Instantiation.Empty, true);
        Check(Reader.FieldDefinitions.First(h => Reader.GetFieldDefinition(h).GetRelativeVirtualAddress() != 0),
            Instantiation.Empty, false);
        var item = Field(typeof(Holder<>), "Item");
        Check(item, Instantiation.Empty, false);
        var closed = new Instantiation([formatter.GetPrimitiveType(PrimitiveTypeCode.Int32)], []);
        Check(item, closed, true);
        Assert.True(_bodies.HasOwner(Image, Owner(typeof(Holder<>)), closed.Key));
        Assert.False(_bodies.HasOwner(Image, Owner(typeof(Holder<>)), Instantiation.Empty.Key));
    }

    [Fact]
    public void ReferenceImageBodiesAndStorageAreNeverUsedAsImplementations()
    {
        using var files = new MetadataFixture();
        var path = files.WriteAssembly("Facade", _ => { });
        var compilation = CreateCompilation("Facade", [], "public class Counter { public static int Value; public static int Get() => Value; }");
        using (var stream = File.Create(path))
        {
            var result = compilation.Emit(stream, options: new EmitOptions(metadataOnly: true, includePrivateMembers: false),
                cancellationToken: TestContext.Current.CancellationToken);
            Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        }
        using var set = AssemblySet.Open(path);
        using var session = new ILAstSession(set, execution: true);
        var formatter = new TypeNameFormatter(set);
        Assert.True(set.Main.IsReferenceImage);
        Assert.True(set.Main.TryFindType("Counter", out var handle));
        var definition = set.Main.Metadata.GetTypeDefinition(handle);
        var get = Assert.Single(definition.GetMethods(), h =>
            set.Main.Metadata.StringComparer.Equals(set.Main.Metadata.GetMethodDefinition(h).Name, "Get"));
        Assert.False(_bodies.Register(set, BindingTable.Default, set.Main, get, Instantiation.Empty, formatter, session));
        Assert.Contains("引用程序集", _bodies.Limitation(set.Main, get, Instantiation.Empty));
        Assert.False(_bodies.RegisterLayout(set, BindingTable.Default, set.Main, handle, Instantiation.Empty, formatter));
        Assert.False(_bodies.RegisterField(set, BindingTable.Default, set.Main, Assert.Single(definition.GetFields()), Instantiation.Empty, formatter));
    }
}
