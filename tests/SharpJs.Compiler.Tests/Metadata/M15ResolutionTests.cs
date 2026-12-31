using ICSharpCode.Decompiler.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class M15ResolutionTests
{
    [Fact]
    public void DecompilerUsesOnlySuppliedDirectoriesAndExplicitlyLoadedImages()
    {
        using var fixture = new MetadataFixture();
        var entry = fixture.WriteAssembly("Entry", _ => { });
        var sibling = fixture.WriteAssembly("Sibling", _ => { });
        var reference = AssemblyNameReference.Parse(System.Reflection.AssemblyName.GetAssemblyName(sibling).FullName);
        var framework = AssemblyNameReference.Parse(typeof(object).Assembly.FullName!);
        using var set = AssemblySet.Open(entry);
        using var resolver = new ILSpyImageResolver(set);
        Assert.Null(resolver.Resolve(framework));
        Assert.Null(resolver.Resolve(reference));
        Assert.Equal(0, resolver.OpenCount);
        var loaded = set.LoadFile(sibling);
        Assert.Same(loaded.PE, Assert.IsType<PEFile>(resolver.Resolve(reference)).Reader);
    }

    [Fact]
    public void DecompilerAndMetadataShareTheSameReferencedImageAndTokenChecks()
    {
        using var fixture = new MetadataFixture();
        var runtime = System.Reflection.AssemblyName.GetAssemblyName(Path.Combine(TestRuntime.Directory, "System.Runtime.dll"));
        var valid = AssemblyNameReference.Parse(runtime.FullName);
        var token = runtime.GetPublicKeyToken()!;
        token[0] ^= 1;
        runtime.SetPublicKeyToken(token);
        var wrong = AssemblyNameReference.Parse(runtime.FullName);
        using var set = fixture.OpenSingle("Entry", _ => { });
        using var resolver = new ILSpyImageResolver(set);
        using var snapshot = resolver.BeginSnapshot();
        Assert.Null(resolver.Resolve(wrong));
        var image = Assert.IsType<PEFile>(resolver.Resolve(valid));
        // 依赖尚未登记时，ILSpy 恢复的声明已经可以用 PE 自己的 reader 解码签名。
        var borrowed = Assert.IsType<LoadedAssembly>(set.FindByPath(image.FileName));
        Assert.Same(borrowed, set[borrowed.Metadata]);
        Assert.Single(set.Assemblies);
        Assert.Null(resolver.Resolve(wrong));
        var registered = set.LoadFile(image.FileName);
        Assert.Same(borrowed, registered);
        Assert.Same(registered.PE, image.Reader);
        Assert.Same(image, resolver.Resolve(valid));
        Assert.Null(resolver.Resolve(wrong));
    }

    [Fact]
    public async Task ModuleReferencesAreRelativeToTheDeclaringImageAndRespectSnapshotLifetime()
    {
        using var fixture = new MetadataFixture();
        var main = fixture.WriteAssembly("Main", _ => { });
        using var set = AssemblySet.Open(main);
        using var resolver = new ILSpyImageResolver(set);
        var owner = resolver.Open(main);
        const string name = "Part.netmodule";
        var path = Path.Combine(Path.GetDirectoryName(main)!, name);
        using (resolver.BeginSnapshot())
        {
            Assert.Null(resolver.ResolveModule(owner, name));
            var compiler = TranslationTest.CreateCompilation("Part", [], "public class Item { }");
            using (var output = File.Create(path))
                Assert.True(compiler.WithOptions(compiler.Options.WithOutputKind(Microsoft.CodeAnalysis.OutputKind.NetModule))
                    .Emit(output, cancellationToken: TestContext.Current.CancellationToken).Success);
            Assert.Null(await resolver.ResolveModuleAsync(owner, name));
        }
        var part = Assert.IsType<PEFile>(await resolver.ResolveModuleAsync(owner, name));
        Assert.False(part.IsAssembly);
        Assert.Equal(path, part.FileName);
        Assert.Same(part, resolver.ResolveModule(owner, name));
        Assert.Null(resolver.ResolveModule(owner, path));
        Assert.Single(set.Assemblies);
    }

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
        var file = Path.Combine(AppContext.BaseDirectory, BindingScanner.BclAssemblyFileName);
        using var first = AssemblySet.Open(file);
        using var next = AssemblySet.Open(file);
        var original = BindingScanner.Attach(first.Main, WhiteList.Bcl, new(first)).Entries
            .First(e => e.SelfHosted != null);
        var reopened = BindingScanner.Attach(next.Main, WhiteList.Bcl, new(next)).Entries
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
        var path = typeof(SharpJs.BCL.RuntimeModule).Assembly.Location;
        for (int iteration = 0; iteration < 2; iteration++)
        {
            using var set = AssemblySet.Open(path);
            var operations = BindingScanner.LoadBuiltIns(set, []).Operations;
            var method = operations[RuntimeOp.CollectionGetEnumerator];
            Assert.Same(set.Main, method.Assembly);
            Assert.Equal(WhiteList.Bcl.Operations[RuntimeOp.CollectionGetEnumerator].Method, method.Definition);
            var definition = set.Main.Metadata.GetMethodDefinition(method.Handle);
            Assert.Equal(method.ExportName, set.Main.Metadata.GetString(definition.Name));
        }
    }
}
