using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class MetadataIdentityTests
{
    [Fact]
    public void PrimaryConstructorStorageKeepsTheParameterName()
    {
        Assert.True(CompilerGeneratedName.TryDecodeField("<amount>P", out var field));
        Assert.Equal(CompilerGeneratedFieldKind.PrimaryParameter, field.Kind);
        Assert.Equal("amount", GeneratedNames.Field("<amount>P"));
        Assert.Equal("<amount>Property", GeneratedNames.Field("<amount>Property"));
        Assert.Equal("<>P", GeneratedNames.Field("<>P"));
        Assert.Equal("_3Camount_3EP", GeneratedNames.Field("_3Camount_3EP"));
    }

    [Fact]
    public void QueryNamesLeaveUserParametersAndCachedLocalMethodsIntact()
    {
        const string transparent = "<>h__TransparentIdentifier12";
        Assert.True(CompilerGeneratedName.IsTransparentIdentifier(transparent));
        Assert.False(CompilerGeneratedName.IsTransparentIdentifier("TransparentIdentifier12"));
        Assert.False(CompilerGeneratedName.IsTransparentIdentifier("<>h__TransparentIdentifier"));
        Assert.False(CompilerGeneratedName.IsTransparentIdentifier("<>h__TransparentIdentifierX"));
        Assert.Equal("get_row", GeneratedNames.Method("get_" + transparent));
        Assert.Equal("row", GeneratedNames.Field("<" + transparent + ">i__Field"));
        Assert.Equal("get_TransparentIdentifier12", GeneratedNames.Method("get_TransparentIdentifier12"));
        Assert.Equal(["row$2", "row", "row$1"], JsNaming.AllocateParameters([transparent, "row", "row$1"], new JsNameScope()));
        Assert.True(CompilerGeneratedName.TryDecodeField("<0>__<Run>g__Read|0_0", out var cached));
        Assert.Equal(CompilerGeneratedFieldKind.CachedDelegate, cached.Kind);
        Assert.Equal("<Run>g__Read|0_0", cached.Name);
        Assert.True(CompilerGeneratedName.TryDecodeType("<>f__AnonymousType2`3", out var anonymous));
        Assert.Equal("AnonymousType2", JsNaming.GeneratedTypeName(anonymous));
        Assert.False(CompilerGeneratedName.TryDecodeType("<>f__AnonymousType2x`3", out _));
    }

    [Theory]
    [InlineData("System.Private.CoreLib", true)]
    [InlineData("System.Private.Uri", false)]
    [InlineData("System.Private.Xml", false)]
    [InlineData("System.Private.Xml.Linq", false)]
    [InlineData("System.Private.DataContractSerialization", false)]
    [InlineData("System.Runtime", true)]
    [InlineData("mscorlib", true)]
    [InlineData("netstandard", true)]
    [InlineData("System.Linq", false)]
    [InlineData("System.Linq.Expressions", false)]
    [InlineData("System.Text.Json", false)]
    [InlineData("Microsoft.CSharp", false)]
    [InlineData("System.Collections", false)]
    [InlineData("System.Runtime.Extensions", false)]
    [InlineData("System.Threading", false)]
    [InlineData("System.Core", false)]
    public void OnlySignedFrameworkManifestEntriesHaveFrameworkSemantics(string name, bool core)
    {
        using var fixture = new MetadataFixture();
        TypeReferenceHandle reference = default;
        TypeReferenceHandle unsigned = default;
        using var set = fixture.OpenSingle("Application", builder =>
        {
            var metadata = builder.Metadata;
            var scope = metadata.AddAssemblyReference(metadata.GetOrAddString(name), new Version(1, 0, 0, 0),
                default, default, 0, default);
            unsigned = builder.AddTypeRef(scope, "System", "Object");
            var signed = metadata.AddAssemblyReference(metadata.GetOrAddString(name), new Version(1, 0, 0, 0),
                default, metadata.GetOrAddBlob(Bindings.WhiteList.FrameworkAssemblies[name]), 0, default);
            reference = builder.AddTypeRef(signed, "System", "Object");
        });
        var type = set.Main.ReferenceType(reference);
        Assert.True(TypePlan.IsFrameworkAssembly(name));
        var user = set.Main.ReferenceType(unsigned);
        Assert.False(FrameworkAssembly.IsFrameworkScope(user));
        Assert.True(FrameworkAssembly.IsFrameworkScope(type));
        Assert.Equal(core, FrameworkAssembly.IsCoreScope(type));
        Assert.False(FrameworkAssembly.IsFramework(set, type with { Owner = null }));
        Assert.True(FrameworkAssembly.IsFramework(set, type));
        // 先解析合法框架引用，再检查同名未签名引用不会命中前者缓存或占用同一个泛型入口。
        Assert.False(FrameworkAssembly.IsFramework(set, user));
        var formatter = new TypeNameFormatter(set);
        static string Entry(TypeInfo arg) => Instantiation.ArgumentsKey([arg]);
        Assert.NotEqual(Entry(type), Entry(user));
        Assert.NotEqual(Entry(formatter.GetSZArrayType(type)), Entry(formatter.GetSZArrayType(user)));
    }

    [Theory]
    [InlineData("System.LinQX")]
    [InlineData("System.Maths")]
    [InlineData("System.Core.X")]
    [InlineData("MyApp.Threading")]
    [InlineData("System.CollectionsX")]
    [InlineData("System.Linq.Expressions.Extra")]
    [InlineData("System.Runtime.ExtensionsX")]
    [InlineData("Microsoft.CSharp.Extras")]
    public void UnknownUnsignedAssemblyNamesAreNotFrameworkScopes(string name) =>
        Assert.False(TypePlan.IsFrameworkAssembly(name));

    [Fact]
    public void ALocalTypeReferenceHasNoAssemblyFacade()
    {
        using var fixture = new MetadataFixture();
        TypeReferenceHandle reference = default;
        using var set = fixture.OpenSingle("Local", builder =>
            reference = builder.AddTypeRef(default, "System", "Object"));
        Assert.False(FrameworkAssembly.IsFrameworkScope(set.Main.ReferenceType(reference)));
    }

    [Fact]
    public void AByRefCaptureMatchesOnlyItsOwnFrameAndGenericArguments()
    {
        using var fixture = new MetadataFixture();
        TypeDefinitionHandle frame = default;
        void AddFrame(AssemblyBuilder builder)
        {
            var owner = builder.AddStaticClass("N", "Owner", []);
            frame = builder.AddStaticClass("", "<>c__DisplayClass0_0`1", [], ["T"], owner, addModuleAttr: false);
        }
        using var first = fixture.OpenSingle("One", AddFrame);
        using var second = fixture.OpenSingle("Two", AddFrame);
        var type = first.Main.DefinitionType(frame);
        var byRef = new TypeInfo(type.Display + "&", TypeSource.Other, GenericArgs: [type]);
        Assert.True(CompilerGeneratedName.IsSameDisplayClass(byRef, type));
        Assert.False(CompilerGeneratedName.IsSameDisplayClass(type, second.Main.DefinitionType(frame)));
        Assert.False(CompilerGeneratedName.IsSameDisplayClass(type, TypeInfo.Void));
        Assert.False(CompilerGeneratedName.IsSameDisplayClass(TypeInfo.Void, type));
        TypeInfo Closed(string argument) => type with
        {
            Display = $"N.Owner/<>c__DisplayClass0_0<{argument}>",
            GenericArgs = [new TypeInfo(argument, TypeSource.Other)]
        };
        Assert.True(CompilerGeneratedName.IsSameDisplayClass(Closed("int32"), Closed("int32")));
        Assert.False(CompilerGeneratedName.IsSameDisplayClass(Closed("int32"), Closed("string")));
    }

    [Fact]
    public void IteratorThreadIdIsDistinctFromAnOrdinaryHoistedLocal()
    {
        Assert.True(CompilerGeneratedName.TryDecodeField("<>l__initialThreadId", out var field));
        Assert.Equal(CompilerGeneratedFieldKind.InitialThreadId, field.Kind);
        Assert.True(CompilerGeneratedName.TryDecodeField("<initialThreadId>5__2", out field));
        Assert.Equal(CompilerGeneratedFieldKind.HoistedLocal, field.Kind);
    }

    [Fact]
    public void ExternalFieldRequiresTheSameElementDefinitionEvenWithATypedCacheHit()
    {
        using var fixture = new MetadataFixture();
        TypeDefinitionHandle east = default, west = default, owner = default;
        fixture.WriteAssembly("East", b => east = b.AddStaticClass("Parts", "Widget", [], addModuleAttr: false));
        fixture.WriteAssembly("West", b => west = b.AddStaticClass("Parts", "Widget", [], addModuleAttr: false));
        using var set = fixture.OpenSingle("Provider", b =>
        {
            var scope = b.Metadata.AddAssemblyReference(b.Metadata.GetOrAddString("East"),
                new Version(1, 0, 0, 0), default, default, 0, default);
            var field = new BlobBuilder();
            new BlobEncoder(field).FieldSignature().SZArray().Type(b.AddTypeRef(scope, "Parts", "Widget"), false);
            owner = b.AddStaticClass("Parts", "Registry", [], addModuleAttr: false,
                staticFields: [("Items", b.Metadata.GetOrAddBlob(field))]);
        });
        var dir = Path.GetDirectoryName(set.Main.Path)!;
        var formatter = new TypeNameFormatter(set);
        var a = set.LoadFile(Path.Combine(dir, "East.dll")).DefinitionType(east);
        var b = set.LoadFile(Path.Combine(dir, "West.dll")).DefinitionType(west);
        FieldDefinitionHandle? Find(TypeInfo element) =>
            set.Main.FindField(owner, "Items", formatter.GetSZArrayType(element), formatter, Instantiation.Empty);
        var expected = Assert.Single(set.Main.Metadata.GetTypeDefinition(owner).GetFields());
        Assert.Equal(expected, Find(a));
        Assert.Null(Find(b));
        Assert.Equal(expected, Find(a));
    }

    [Fact]
    public void RuntimeTagsKeepElementScopeAcrossPointersReferencesAndArrayRanks()
    {
        using var fixture = new MetadataFixture();
        TypeDefinitionHandle east = default, west = default;
        var left = fixture.WriteAssembly("East", b => east = b.AddStaticClass("Parts", "State", [], addModuleAttr: false));
        var right = fixture.WriteAssembly("West", b => west = b.AddStaticClass("Parts", "State", [], addModuleAttr: false));
        using var set = fixture.OpenSingle("Application", _ => { });
        var formatter = new TypeNameFormatter(set);
        var first = set.LoadFile(left).DefinitionType(east);
        var second = set.LoadFile(right).DefinitionType(west);
        string Tag(TypeInfo type) => TypeFacts.RuntimeTypeTag(formatter.GetByReferenceType(
            formatter.GetArrayType(formatter.GetPointerType(type), new ArrayShape(2, [], []))));
        Assert.Equal("[East]Parts.State*[,]&", Tag(first));
        Assert.Equal("[West]Parts.State*[,]&", Tag(second));
        Assert.Equal("System.Int32*[,]&", Tag(formatter.GetPrimitiveType(PrimitiveTypeCode.Int32)));
        Assert.Equal("System.UInt32[]&", TypeFacts.RuntimeTypeTag(formatter.GetByReferenceType(
            formatter.GetSZArrayType(formatter.GetPrimitiveType(PrimitiveTypeCode.UInt32)))));
    }

    [Fact]
    public void MultipleSequenceInterfacesRetainBothIdentitiesWithoutAssumingAnElementType()
    {
        using var fixture = new MetadataFixture();
        var file = fixture.WriteAssembly("Sequences", _ => { });
        TranslationTest.EmitAssembly(file, """
            using System.Collections.Generic;
            public interface ILeft : IEnumerable<int> { }
            public interface IRight : IEnumerable<string> { }
            public interface ICombined : ILeft, IRight { }
            """);
        using var set = AssemblySet.Open(file, TestRuntime.SearchDirectories(file));
        var formatter = new TypeNameFormatter(set);
        Assert.True(set.Main.TryFindType("ICombined", out var combined));
        var declarations = TypeFacts.AssignableTypes(set, set.Main, combined, formatter, []).ToArray();
        var sequences = declarations.Where(t => t.DefinitionName == typeof(IEnumerable<>).FullName).ToArray();
        Assert.Equal(2, sequences.Length);
        foreach (var items in new[] { declarations, declarations.Reverse().ToArray() })
        {
            var tags = TypeFacts.ProjectTypeTags(set, formatter, items, null, true, out var ambiguous);
            Assert.Null(ambiguous);
            Assert.All(sequences, sequence => Assert.Contains(TypeFacts.RuntimeTypeTag(sequence), tags));
        }
        var sequenceType = sequences[0];
        var owner = sequenceType.Owner!;
        var handle = (TypeDefinitionHandle)sequenceType.Handle!.Value;
        Assert.False(TypeVariance.Accepts(set, formatter, owner, handle, sequenceType.Args, []));
        Assert.False(TypeVariance.Accepts(set, formatter, owner, handle, [], []));
        var one = TypeFacts.ProjectTypeTags(set, formatter, [sequenceType, sequenceType], null, false, out var element);
        Assert.Equal(TypeFacts.RuntimeTypeTag(sequenceType), Assert.Single(one));
        Assert.Equal(Assert.Single(sequenceType.Args), element);
    }

    [Fact]
    public void IndirectionsPreserveTypeScopeAndMethodCallingConvention()
    {
        using var fixture = new MetadataFixture();
        TypeReferenceHandle int32 = default;
        TypeDefinitionHandle local = default;
        using var set = fixture.OpenSingle("Indirect", b =>
        {
            int32 = b.AddTypeRef(b.CoreLib, "System", "Int32");
            local = b.AddStaticClass("System", "Int32", [], addModuleAttr: false);
        });
        var formatter = new TypeNameFormatter(set);
        var keyword = formatter.GetPrimitiveType(PrimitiveTypeCode.Int32);
        var reference = set.Main.ReferenceType(int32);
        var user = set.Main.DefinitionType(local);
        bool Same(TypeInfo x, TypeInfo y) => FrameworkTypeInfo.SameType(set, set.Main, x, y);
        TypeInfo Function(TypeInfo parameter, SignatureCallingConvention convention = SignatureCallingConvention.Default,
            int required = 1) => formatter.GetFunctionPointerType(new(
                new SignatureHeader(SignatureKind.Method, convention, SignatureAttributes.None),
                TypeInfo.Void, required, 0, [parameter]));

        foreach (var surround in new Func<TypeInfo, TypeInfo>[]
            { formatter.GetPointerType, formatter.GetByReferenceType, formatter.GetSZArrayType, t => Function(t) })
        {
            Assert.True(Same(surround(keyword), surround(reference)));
            Assert.True(Same(surround(reference), surround(keyword)));
            Assert.False(Same(surround(reference), surround(user)));
            Assert.False(Same(surround(user), surround(reference)));
            Assert.False(Same(surround(reference), keyword));
            Assert.Equal(surround(reference), surround(reference));
            Assert.Equal(surround(reference).GetHashCode(), surround(reference).GetHashCode());
            Assert.NotEqual(surround(reference).SignatureIdentity, surround(user).SignatureIdentity);
        }
        Assert.False(Same(formatter.GetPointerType(reference), formatter.GetByReferenceType(keyword)));
        var unmanaged = Function(keyword, SignatureCallingConvention.CDecl);
        Assert.False(Same(Function(keyword), unmanaged));
        Assert.NotEqual(Function(keyword).SignatureIdentity, unmanaged.SignatureIdentity);
        Assert.False(Same(Function(keyword, SignatureCallingConvention.VarArgs),
            Function(keyword, SignatureCallingConvention.VarArgs, required: 0)));
    }
}
