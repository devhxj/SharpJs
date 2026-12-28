using System.Reflection.Metadata;
using SharpJs.Compiler.Metadata;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class AssemblySetTests
{
    [Fact]
    public void ReferenceTokenIsCheckedBeforeAndAfterLoadingTheSameName()
    {
        using var fixture = new MetadataFixture();
        AssemblyReferenceHandle valid = default, wrong = default;
        using var set = fixture.OpenSingle("References", b =>
        {
            var metadata = b.Metadata;
            var runtime = System.Reflection.AssemblyName.GetAssemblyName(
                Path.Combine(AssemblySet.FrameworkDirectory, "System.Runtime.dll"));
            var token = runtime.GetPublicKeyToken()!;
            AssemblyReferenceHandle Reference() => metadata.AddAssemblyReference(
                metadata.GetOrAddString(runtime.Name!), runtime.Version!, default, metadata.GetOrAddBlob(token), 0, default);
            valid = Reference();
            token[0] ^= 1;
            wrong = Reference();
        });
        var reader = set.Main.Metadata;
        Assert.Null(set.ResolveAssembly(reader, wrong));
        Assert.Single(set.Assemblies);
        var runtime = Assert.IsType<LoadedAssembly>(set.ResolveAssembly(reader, valid));
        Assert.Equal("System.Runtime", runtime.Name);
        Assert.Null(set.ResolveAssembly(reader, wrong));
        Assert.Same(runtime, set.ResolveAssembly(reader, valid));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void TryResolveType_FollowsLongChainsAndStopsAtCycles(bool cycle)
    {
        using var fixture = new MetadataFixture();
        static AssemblyReferenceHandle Reference(AssemblyBuilder b, int n) =>
            b.Metadata.AddAssemblyReference(b.Metadata.GetOrAddString("Forward" + n), new Version(1, 0, 0, 0),
                default, default, 0, default);
        for (int i = 0; i < 10; i++)
            fixture.WriteAssembly("Forward" + i, b => b.Metadata.AddExportedType(
                (System.Reflection.TypeAttributes)0x00200000, default, b.Metadata.GetOrAddString("Target"),
                Reference(b, cycle && i == 9 ? 2 : i + 1), 0));
        TypeReferenceHandle target = default;
        using var set = fixture.OpenSingle("Lookup", b => target = b.AddTypeRef(Reference(b, 0), "", "Target"));
        Assert.False(set.TryResolveType(set.Main.Metadata, target, out _, out _));
        fixture.WriteAssembly("Forward10", b => b.AddStaticClass("", "Target", [], addModuleAttr: false));
        Assert.Equal(!cycle, set.TryResolveType(set.Main.Metadata, target, out var assembly, out var definition));
        if (!cycle)
        {
            Assert.Equal("Forward10", assembly.Name);
            Assert.Equal("Target", assembly.TypeName(definition));
        }
    }

    [Fact]
    public void LoadFile_DistinguishesCaseSensitivePathsFromAssemblyNames()
    {
        using var fixture = new MetadataFixture();
        var main = fixture.WriteAssembly("First", _ => { });
        var other = fixture.WriteAssembly("Second", _ => { });
        var alias = Path.Combine(Path.GetDirectoryName(main)!, "first.dll");
        if (File.Exists(alias)) return; // Case-insensitive volume.
        File.Copy(other, alias);
        using var set = AssemblySet.Open(main);
        Assert.Equal("Second", set.LoadFile(alias).Name);
        Assert.Same(set.Main, set.LoadFile(main));
        Assert.Same(set.LoadFile(other), set.LoadFile(alias));
    }

    [Fact]
    public void FailedOpen_ReleasesTheImageImmediately()
    {
        using var fixture = new MetadataFixture();
        var path = fixture.WriteAssembly("Broken", _ => { });
        File.WriteAllBytes(path, [0]);
        Assert.Throws<BadImageFormatException>(() => LoadedAssembly.Open(path));
        using var writer = File.Open(path, FileMode.Create, FileAccess.Write, FileShare.None);
        Assert.Equal(0, writer.Length);
    }

    [Fact]
    public void TryResolveType_MissingNestedType_ReturnsFalseAndClearsOutputs()
    {
        using var fixture = new MetadataFixture();
        TypeReferenceHandle missingNested = default;
        using var set = fixture.OpenSingle("NestedLookup", b =>
        {
            b.AddStaticClass("", "Outer", [], addModuleAttr: false);
            var outerRef = b.AddTypeRef(EntityHandle.ModuleDefinition, "", "Outer");
            missingNested = b.AddTypeRef(outerRef, "", "DoesNotExist");
        });

        var resolved = set.TryResolveType(set.Main.Metadata, missingNested, out var assembly, out var definition);

        Assert.False(resolved);
        Assert.Null(assembly);
        Assert.True(definition.IsNil);
    }
}
