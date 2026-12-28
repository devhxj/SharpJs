using ICSharpCode.Decompiler.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class M15ResolutionTests
{
    [Fact]
    public void RejectWinsInEitherOrderAcrossAllIndexes()
    {
        const string signature = "instance void Custom.Box<TItem>::.ctor(TItem)";
        var original = new BindingEntry(signature, "old", "initial");
        var refused = new BindingEntry(signature, "", "removed", Kind: BindingKind.Reject);
        var closed = "instance void Custom.Box<int32>::.ctor(int32)";
        foreach (var table in new[] { new BindingTable([original, refused]), new BindingTable([original]).Merge([refused]) })
        {
            Assert.Same(refused, Assert.Single(table.Entries));
            Assert.True(table.TryGet(closed, out var match));
            Assert.Same(refused, match);
            Assert.False(table.IsRuntimeInterceptedType("Custom.Box<int32>"));
        }
        var reversed = new BindingTable([refused, original]);
        Assert.True(reversed.TryGet(closed, out var active));
        Assert.Same(refused, active);
        Assert.False(reversed.IsRuntimeInterceptedType("Custom.Box<int32>"));
    }

    [Fact]
    public void ExplicitReferenceDirectoriesParticipateWithoutLoadingCompilationRoots()
    {
        var temp = Directory.CreateTempSubdirectory();
        try
        {
            var path = typeof(M15ResolutionTests).Assembly.Location;
            var reference = AssemblyNameReference.Parse(typeof(M15ResolutionTests).Assembly.FullName!);
            using var set = AssemblySet.Open(typeof(object).Assembly.Location, [temp.FullName]);
            using var resolver = new ILSpyImageResolver(set);
            var copy = Path.Combine(temp.FullName, Path.GetFileName(path));
            using (resolver.BeginSnapshot())
            {
                Assert.Null(resolver.Resolve(reference));
                File.Copy(path, copy);
                using (resolver.BeginSnapshot()) Assert.Null(resolver.Resolve(reference));
            }
            var image = Assert.IsType<PEFile>(resolver.Resolve(reference));
            Assert.Equal(copy, image.FileName);
            Assert.Same(image, resolver.Resolve(reference));
            Assert.Single(set.Assemblies);
        }
        finally { temp.Delete(true); }
    }

    [Fact]
    public void IndependentSessionsBorrowTheCompilationReaderAndOnlyShareTheHostCoreView()
    {
        using var set = AssemblySet.Open(typeof(M15ResolutionTests).Assembly.Location);
        using var second = new ILSpyImageResolver(set);
        var path = typeof(object).Assembly.Location;
        var core = second.Open(path);
        using (var first = new ILSpyImageResolver(set))
        {
            Assert.Same(core, first.Open(path));
            Assert.NotSame(second.Open(set.Main.Path), first.Open(set.Main.Path));
            Assert.Same(set.Main.PE, first.Open(set.Main.Path).Reader);
        }
        Assert.Equal(typeof(object).Module.ModuleVersionId, core.Metadata.GetGuid(core.Metadata.GetModuleDefinition().Mvid));
        Assert.True(ILSpyImageResolver.Matches(second.Open(set.Main.Path), set.Main));
        Assert.Same(set.Main.PE, second.Open(set.Main.Path).Reader);
        Assert.True(set.Main.PE.GetMetadata().Length > 0);
    }

    [Fact]
    public void ReusedBindingDeclarationsPreserveExportIdentityAndReattachTheCurrentImage()
    {
        var file = Path.Combine(AppContext.BaseDirectory, BindingScanner.CoreBindingsAssemblyFileName);
        using var first = AssemblySet.Open(file);
        using var next = AssemblySet.Open(file);
        var original = BindingScanner.Attach(first.Main, WhiteList.CoreBindings)
            .First(e => e.SelfHosted != null);
        var reopened = BindingScanner.Attach(next.Main, WhiteList.CoreBindings)
            .Single(e => e.FullSignature == original.FullSignature);
        Assert.Same(first.Main, original.SelfHosted!.Assembly);
        Assert.Same(next.Main, reopened.SelfHosted!.Assembly);
        Assert.Equal(original.SelfHosted.ModulePath, reopened.SelfHosted.ModulePath);
        Assert.Equal(original.RuntimeExport, reopened.RuntimeExport);
        Assert.Equal(reopened.RuntimeExport, reopened.SelfHosted.ExportName);
    }

    [Fact]
    public void RuntimeTokensAlwaysResolveAgainstCurrentCompilation()
    {
        var path = typeof(Runtime.RuntimeModule).Assembly.Location;
        for (int iteration = 0; iteration < 2; iteration++)
        {
            using var set = AssemblySet.Open(path);
            var catalog = Assert.IsType<RuntimeModuleCatalog>(RuntimeModuleCatalog.TryLoad(set, new TypeNameFormatter(set), []));
            Assert.Same(set.Main, catalog.Module.Assembly);
            var name = Assert.IsType<string>(catalog.Resolve(RuntimeOp.CollectionGetEnumerator));
            Assert.True(catalog.TryGetMethod(name, out var handle));
            Assert.Equal(catalog.Module.TypeHandle, set.Main.Metadata.GetMethodDefinition(handle).GetDeclaringType());
        }
    }
}
