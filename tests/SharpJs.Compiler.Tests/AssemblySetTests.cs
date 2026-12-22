using System.Reflection.Metadata;
using SharpJs.Compiler.Metadata;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class AssemblySetTests
{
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
