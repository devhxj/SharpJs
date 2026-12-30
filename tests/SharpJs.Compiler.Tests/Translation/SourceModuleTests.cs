using Acornima.Ast;
using Microsoft.CodeAnalysis.Emit;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

/// <summary>在同一 Release DLL 上核对调试文档、声明、导入及真实 ESM 求值。源文件无需存在于构建机。</summary>
public sealed class SourceModuleTests : TranslationTest
{
    private static CompilationResult Build(DirectoryInfo directory, bool embedded, bool maps,
        params (string Path, string Source)[] documents)
    {
        var compilation = CreateCompilation("Example", [], [.. documents.Select(d => d.Source)]);
        foreach (var (tree, document) in compilation.SyntaxTrees.Zip(documents))
            compilation = compilation.ReplaceSyntaxTree(tree, tree.WithFilePath(document.Path));
        var path = Path.Combine(directory.FullName, "Example.dll");
        var pdbPath = Path.ChangeExtension(path, ".pdb");
        using (var output = File.Create(path))
        using (var pdb = embedded ? null : File.Create(pdbPath))
        {
            var format = embedded ? DebugInformationFormat.Embedded : DebugInformationFormat.PortablePdb;
            var emitted = compilation.Emit(output, pdb, options: new EmitOptions(debugInformationFormat: format, pdbFilePath: pdbPath));
            Assert.True(emitted.Success, string.Join("\n", emitted.Diagnostics));
        }
        using var set = AssemblySet.Open(path, [directory.FullName, TestRuntime.Directory]);
        var result = SharpJsCompiler.Compile(set, sourceMap: maps);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        return result;
    }

    private static string[] ClassNames(Module module) => [.. module.Body
        .Select(s => s is ExportNamedDeclaration export ? export.Declaration : s)
        .OfType<ClassDeclaration>().Select(c => c.Id!.Name).Order(StringComparer.Ordinal)];

    [Fact]
    public async Task SecondClosedChildCannotReadItsBaseFromAnUninitializedEntry()
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var result = Build(directory, false, true, ("Prices.cs", """
                namespace Shop;
                public class Price { public virtual int Amount() => 8; }
                public sealed class Taxed<T> : Price { public static int Count; public override int Amount() => base.Amount() + ++Count; }
                [SharpJs.Web.Chunk] public static class Prices
                {
                    public static int Read() => new Taxed<int>().Amount() * 100 + new Taxed<bool>().Amount();
                }
                """));
            Assert.Empty(result.Diagnostics);
            var entry = Parse(result, "Shop/Prices.js");
            Assert.Equal(["Taxed"], ClassNames(entry));
            Assert.Equal("Price", ImportedName(entry, "./Price.js", "Price"));
            var child = Parse(result, "Shop/Taxed.js");
            Assert.Equal("Price", ImportedName(child, "./Price.js", "Price"));
            Assert.Equal(["Price"], ClassNames(Parse(result, "Shop/Price.js")));
            await Execute(directory, result, """
                import { Read } from "./Shop/Prices.js";
                import assert from "node:assert/strict";
                assert.equal(Read(), 909);
                assert.equal(Read(), 1010);
                """);
        }
        finally { directory.Delete(true); }
    }

    [Fact]
    public async Task BaseFactoryAndItsDerivedClassShareAnOrderedDeclarationWhenTheirFilesFormACycle()
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var result = Build(directory, true, false,
                ("Product.cs", """
                    namespace Shop;
                    public abstract class Product
                    {
                        public static Product Create() => new Book();
                        public abstract int Price();
                    }
                    """),
                ("Book.cs", "namespace Shop; public sealed class Book : Product { public override int Price() => 19; }"),
                ("Checkout.cs", """
                    [SharpJs.Web.Chunk] public static class Checkout
                    {
                        public static int Read() => Shop.Product.Create().Price();
                    }
                    """));
            var source = Parse(result, "Shop/Product.js");
            Assert.Equal(["Book", "Product"], ClassNames(source));
            Assert.DoesNotContain(result.Files, f => f.RelativePath == "Shop/Book.js");
            await Execute(directory, result, """
                import { Read } from "./Checkout.js";
                import assert from "node:assert/strict";
                assert.equal(Read(), 19);
                """);
        }
        finally { directory.Delete(true); }
    }

    [Fact]
    public void GeneratedFilesRespectExistingDirectoriesMapsAndPreferredNames()
    {
        var paths = new SharpJs.Compiler.Emit.GeneratedModulePaths(maps: true);
        paths.Reserve("Sales/A.js/doc.json");
        paths.Reserve("Sales/A$2.js.map");
        paths.Reserve("Sales/A$3.js");
        paths.Prefer("Sales/A$1.js");
        Assert.Equal("Sales/A$4.js", paths.Claim("Sales/A.js"));
        Assert.Equal("Sales/A$1.js", paths.Claim("Sales/A$1.js"));
        paths.Reserve("Library");
        paths.Prefer("Library$1/Code.js");
        Assert.Equal("Library$2/Data/Item.js", paths.Claim("Library/Data/Item.js"));
        Assert.Equal("Library$2/Data/Value.js", paths.Claim("Library/Data/Value.js"));
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, true)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public async Task ThreeTypesInOneDocumentShareItsNameAndNamespace(bool embedded, bool maps)
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var result = Build(directory, embedded, maps,
                (@"D:\build\not-a-namespace\A.cs", """
                    namespace Sales.Orders;
                    public class A { public int Read() => new B { Amount = 6 }.Amount; }
                    public class B { public int Amount; }
                    public class C { }
                    """),
                ("/tmp/other/Checkout.cs", """
                    namespace Client;
                    using Sales.Orders;
                    [SharpJs.Web.Chunk] public static class Entry
                    {
                        public static int Quote(int value) => new A().Read() + (new C() == null ? -1 : value);
                    }
                    """));
            var source = Parse(result, "Sales/Orders/A.js");
            Assert.Equal(["A", "B", "C"], ClassNames(source));
            Assert.Equal("B", Assert.Single(source.Body.OfType<ClassDeclaration>()).Id!.Name);
            var entry = Parse(result, "Client/Checkout.js");
            Assert.Empty(ClassNames(entry));
            Assert.Equal("A", ImportedName(entry, "../Sales/Orders/A.js", "A"));
            Assert.Equal("C", ImportedName(entry, "../Sales/Orders/A.js", "C"));
            Assert.Contains("export function Quote(value: number): number;",
                Assert.Single(result.Files, f => f.RelativePath == "Client/Checkout.d.ts").Content);
            Assert.Equal(maps, result.Files.Any(f => f.RelativePath == "Sales/Orders/A.js.map"));
            Assert.DoesNotContain(result.Files, f => f.RelativePath.Contains("build") || f.RelativePath.Contains("other"));
            await Execute(directory, result, """
                import { Quote } from "./Client/Checkout.js";
                import assert from "node:assert/strict";
                assert.equal(Quote(5), 11);
                """);
        }
        finally { directory.Delete(true); }
    }

    [Fact]
    public async Task EqualSimpleNamesKeepTheirDeclarationAndOnlyTheImporterUsesAnAlias()
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            (string, string)[] files =
            [
                ("/build/east/A.cs", "namespace East; public class A { public static int Next() => ++count; static int count = 2; }"),
                ("/build/west/A.cs", "namespace West; public class A { public static int Next() => ++count; static int count = 6; }"),
                ("/build/Main.cs", """
                    [SharpJs.Web.Chunk("app/order.js")] public static class Entry
                    {
                        public static int Pair() => East.A.Next() * 10 + West.A.Next();
                    }
                    """),
                ("/build/Other.cs", """
                    [SharpJs.Web.Chunk] public static class Other
                    {
                        public static int EastOnly() => East.A.Next();
                    }
                    """)
            ];
            var result = Build(directory, false, false, files);
            var reordered = Build(directory, false, false, [.. files.Reverse().Select(f =>
                (f.Item1.Replace("/build/", "Z:/unrelated/"), f.Item2))]);
            Assert.Equal(result.Files.ToArray(), reordered.Files.ToArray());
            foreach (var path in new[] { "East/A.js", "West/A.js" })
            {
                var declaration = Assert.Single(Parse(result, path).Body.OfType<ExportNamedDeclaration>());
                Assert.Equal("A", Assert.IsType<ClassDeclaration>(declaration.Declaration).Id!.Name);
            }
            var entry = Parse(result, "app/order.js");
            Assert.Equal("A", ImportedName(entry, "../East/A.js", "A"));
            Assert.Equal("A$1", ImportedName(entry, "../West/A.js", "A"));
            Assert.Equal("A", ImportedName(Parse(result, "Other.js"), "./East/A.js", "A"));
            await Execute(directory, result, """
                import { Pair } from "./app/order.js";
                import { EastOnly } from "./Other.js";
                import assert from "node:assert/strict";
                assert.deepEqual([Pair(), EastOnly(), Pair()], [37, 4, 58]);
                """);
        }
        finally { directory.Delete(true); }
    }

    [Fact]
    public async Task PartialTypeUsesMatchingDocumentEvenWhenOnlyItsOtherPartHasCode()
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var result = Build(directory, true, false,
                ("generated/Account.cs", "namespace Sales; public partial class Account { public int Amount; }"),
                ("AAA.cs", "namespace Sales; public partial class Account { public int Total() => Amount + 3; }"),
                ("Read.cs", """
                    [SharpJs.Web.Chunk] public static class Reader
                    {
                        public static int Read() => new Sales.Account { Amount = 8 }.Total();
                    }
                    """));
            Assert.Equal(["Account"], ClassNames(Parse(result, "Sales/Account.js")));
            Assert.DoesNotContain(result.Files, f => f.RelativePath == "Sales/AAA.js");
            await Execute(directory, result, """
                import { Read } from "./Read.js";
                import assert from "node:assert/strict";
                assert.equal(Read(), 11);
                """);
        }
        finally { directory.Delete(true); }
    }
}
