using System.Reflection.Metadata;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class MemoryProtocolTests : IDisposable
{
    private readonly AssemblySet _core = AssemblySet.Open(typeof(object).Assembly.Location);
    private TypeNameFormatter Formatter => new(_core);
    private TypeInfo Int32 => Formatter.GetPrimitiveType(PrimitiveTypeCode.Int32);

    private TypeInfo Definition(Type type)
    {
        Assert.True(_core.Main.TryFindType(type.FullName!, out var handle), type.FullName);
        return _core.Main.DefinitionType(handle);
    }

    private static MethodSignature<TypeInfo> Instance(TypeInfo result, params TypeInfo[] args) =>
        new(new SignatureHeader(SignatureKind.Method, SignatureCallingConvention.Default, SignatureAttributes.Instance),
            result, args.Length, 0, [.. args]);

    public void Dispose() => _core.Dispose();

    [Theory]
    [InlineData(typeof(Span<>))]
    [InlineData(typeof(ReadOnlySpan<>))]
    public void PinningAndPointerConstructionRequireTheClosedElementSignature(Type owner)
    {
        var formatter = Formatter;
        var element = Int32;
        var span = formatter.GetGenericInstantiation(Definition(owner), [element]);
        var address = formatter.GetByReferenceType(element);
        var pointer = formatter.GetPointerType(TypeInfo.Void);
        const string pin = nameof(Span<int>.GetPinnableReference);
        MemoryCallMatch Match(string name, MethodSignature<TypeInfo> signature) =>
            MemoryCallMatcher.Match(_core, span, name, signature);
        Assert.Equal(new MemoryCallMatch(MemoryProtocol.GetPinnableReference, element), Match(pin, Instance(address)));
        Assert.Equal(new MemoryCallMatch(MemoryProtocol.SpanFromPointer, element),
            Match(".ctor", Instance(TypeInfo.Void, pointer, element)));
        Assert.Equal(MemoryCallMatch.None, Match(pin, Instance(element)));
        Assert.Equal(MemoryCallMatch.None, Match(pin, Instance(address, element)));
        Assert.Equal(MemoryCallMatch.None, Match(pin, Instance(formatter.GetByReferenceType(Definition(typeof(string))))));
        Assert.Equal(MemoryCallMatch.None, Match(pin, new(default, address, 0, 0, [])));
        Assert.Equal(MemoryCallMatch.None, Match(pin, new(new SignatureHeader(0x30), address, 0, 1, [])));
        Assert.Equal(MemoryCallMatch.None, Match(".ctor", Instance(element, pointer, element)));
        Assert.Equal(MemoryCallMatch.None, Match(".ctor", Instance(TypeInfo.Void, formatter.GetPointerType(element), element)));
        Assert.Equal(MemoryCallMatch.None, Match(".ctor", Instance(TypeInfo.Void, pointer, pointer)));
        Assert.Equal(MemoryCallMatch.None, Match("GetReference", Instance(address)));
    }

    [Fact]
    public void SystemMemoryFacadeMustHaveAFrameworkIdentity()
    {
        using var fixture = new MetadataFixture();
        using var shadow = fixture.OpenSingle("System.Memory", b =>
        {
            b.AddStaticClass("System", "Span`1", [], ["T"], addModuleAttr: false);
            b.AddStaticClass("System", "ArgIterator", [], addModuleAttr: false);
        });
        Assert.True(shadow.Main.TryFindType(typeof(Span<>).FullName!, out var span));
        Assert.True(shadow.Main.TryFindType(typeof(ArgIterator).FullName!, out var iterator));
        var fake = Formatter.GetGenericInstantiation(shadow.Main.DefinitionType(span), [Int32]);
        var signature = Instance(Formatter.GetByReferenceType(Int32));
        Assert.Equal(MemoryCallMatch.None, MemoryCallMatcher.Match(shadow, fake, "GetPinnableReference", signature));
        Assert.Equal(MemoryCallMatch.None, MemoryCallMatcher.Match(shadow, shadow.Main.DefinitionType(iterator),
            "GetRemainingCount", Instance(Int32)));

        TypeReferenceHandle forwarder = default;
        using var client = fixture.OpenSingle("Client", builder =>
        {
            var identity = System.Reflection.AssemblyName.GetAssemblyName(Path.Combine(TestRuntime.Directory, "System.Memory.dll"));
            var metadata = builder.Metadata;
            var reference = metadata.AddAssemblyReference(metadata.GetOrAddString(identity.Name!), identity.Version!,
                default, metadata.GetOrAddBlob(identity.GetPublicKeyToken()!), 0, default);
            forwarder = builder.AddTypeRef(reference, "System", typeof(Span<>).Name);
        });
        var declared = Formatter.GetGenericInstantiation(client.Main.ReferenceType(forwarder), [Int32]);
        Assert.Equal(MemoryProtocol.GetPinnableReference,
            MemoryCallMatcher.Match(client, declared, "GetPinnableReference", signature).Protocol);
    }

    [Fact]
    public void ArgIteratorAcceptsBothCoreTypedReferenceEncodingsButNotTheHandleOverload()
    {
        var iterator = Definition(typeof(ArgIterator));
        MemoryProtocol Match(string name, TypeInfo result, params TypeInfo[] args) =>
            MemoryCallMatcher.Match(_core, iterator, name, Instance(result, args)).Protocol;
        var typed = Formatter.GetPrimitiveType(PrimitiveTypeCode.TypedReference);
        const string next = nameof(ArgIterator.GetNextArg);
        const string count = nameof(ArgIterator.GetRemainingCount);
        Assert.Equal(MemoryProtocol.ArgIteratorNext, Match(next, typed));
        Assert.Equal(MemoryProtocol.ArgIteratorNext, Match(next, Definition(typeof(TypedReference))));
        Assert.Equal(MemoryProtocol.None, Match(next, typed, Definition(typeof(RuntimeTypeHandle))));
        Assert.Equal(MemoryProtocol.None, Match(next, new TypeInfo("System.TypedReference", TypeSource.Other)));
        Assert.Equal(MemoryProtocol.None, Match(next, Int32));
        Assert.Equal(MemoryProtocol.ArgIteratorRemainingCount, Match(count, Int32));
        Assert.Equal(MemoryProtocol.None, Match(count, typed));
        Assert.Equal(MemoryProtocol.None, Match(count, Int32, Int32));
        Assert.Equal(MemoryProtocol.ArgIteratorCreate, Match(".ctor", TypeInfo.Void, Definition(typeof(RuntimeArgumentHandle))));
        Assert.Equal(MemoryProtocol.None, Match(".ctor", TypeInfo.Void, Definition(typeof(RuntimeTypeHandle))));
        Assert.Equal(MemoryProtocol.None, Match(".ctor", Int32, Definition(typeof(RuntimeArgumentHandle))));
    }

    [Fact]
    public void ReferenceShapesAreMachineWordsEvenWhenTheirElementIsASingleByte()
    {
        var formatter = Formatter;
        var element = formatter.GetPrimitiveType(PrimitiveTypeCode.Byte);
        var word = new MemoryLayout(8, 8);
        MemoryLayout? Resolve(TypeInfo type) => MemoryLayout.Resolve(_core, _core.Main, type, formatter);
        Assert.Equal(new MemoryLayout(1, 1), Resolve(element));
        Assert.Equal(word, Resolve(formatter.GetByReferenceType(element)));
        Assert.Equal(word, Resolve(formatter.GetPointerType(element)));
        Assert.Equal(word, Resolve(formatter.GetFunctionPointerType(Instance(element))));
        Assert.Equal(word, Resolve(formatter.GetSZArrayType(element)));
        Assert.Equal(word, Resolve(Definition(typeof(Exception))));
        Assert.Null(Resolve(new TypeInfo("T", TypeSource.GenericParameter)));
    }
}
