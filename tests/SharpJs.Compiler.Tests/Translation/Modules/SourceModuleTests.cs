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
        var result = CompileDocuments(directory, embedded, maps, documents);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        return result;
    }

    private static CompilationResult CompileDocuments(DirectoryInfo directory, bool embedded, bool maps,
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
        return SharpJsCompiler.Compile(set, sourceMap: maps);
    }

    private static string[] ClassNames(Module module) => [.. module.Body
        .Select(s => s is ExportNamedDeclaration export ? export.Declaration : s)
        .OfType<ClassDeclaration>().Select(c => c.Id!.Name).Order(StringComparer.Ordinal)];

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void DifferentDocumentsAndExplicitPathsStillConflict(bool explicitPath)
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var other = explicitPath ? "(\"Sales/Orders.js\")" : "";
            var result = CompileDocuments(directory, true, false,
                ("east/Orders.cs", "namespace Sales; [SharpJs.Web.Chunk] public static class East { }"),
                ("west/Orders.cs", $"namespace Sales; [SharpJs.Web.Chunk{other}] public static class West {{ }}"));
            Assert.False(result.Success);
            Assert.Empty(result.Files);
            Assert.Equal("SJS0003", Assert.Single(result.Diagnostics).Id);
        }
        finally { directory.Delete(true); }
    }

    [Fact]
    public void PartialDocumentTiesAreIndependentOfPdbRowOrder()
    {
        const string a = """
            [SharpJs.Web.Chunk] public static partial class Entry { public static int A() => 1; }
            [SharpJs.Web.Chunk] public static class Other { public static int Read() => 3; }
            """;
        const string b = "public static partial class Entry { public static int B() => 2; }";
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            (string, string)[] files = [("left/Entry.cs", a), ("right/Entry.cs", b)];
            var forward = CompileDocuments(directory, false, false, files);
            var reverse = CompileDocuments(directory, true, false, [.. files.Reverse()]);
            Assert.Equal("SJS0003", Assert.Single(forward.Diagnostics).Id);
            Assert.Equal(forward.Diagnostics.ToArray(), reverse.Diagnostics.ToArray());
            Assert.Empty(forward.Files);
            Assert.Empty(reverse.Files);
        }
        finally { directory.Delete(true); }
    }

    [Fact]
    public async Task SameDocumentSharesNamesWithoutInventingOverloadsOrSelfImports()
    {
        const string first = """
            [SharpJs.Web.Chunk] public static class East
            {
                public static int Count = 3;
                public static int Read(int n) => n + Count;
                public static int Change() { Increment(ref West.Count); return West.Read("go"); }
                static void Increment(ref int n) => ++n;
            }
            """;
        const string second = """
            [SharpJs.Web.Chunk] public static class West
            {
                public static int Count = 9;
                public static int Read(string value) => East.Read(value.Length) + Count;
            }
            """;
        const string header = "namespace Sales; public class Helper { public static int Fee() => 4; } ";
        const string client = """
            [SharpJs.Web.Chunk] public static class Client
            {
                public static int Total() => Sales.East.Read(1) + Sales.West.Read("a") + Sales.Helper.Fee();
            }
            """;
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var result = Build(directory, false, false, ("src/Orders.cs", header + first + second), ("Client.cs", client));
            var reordered = Build(directory, true, false, ("Client.cs", client), ("other/Orders.cs", header + second + first));
            Assert.Equal(result.Files.ToArray(), reordered.Files.ToArray());
            Assert.DoesNotContain(result.Reachability.Edges, edge => edge.FromModule == edge.ToModule);
            var source = Parse(result, "Sales/Orders.js");
            Assert.Equal(["Helper"], ClassNames(source));
            Assert.DoesNotContain(source.Body.OfType<ImportDeclaration>(), i => i.Source.Value == "./Orders.js");
            Assert.Empty(Nodes(source).OfType<SwitchStatement>());
            var entries = result.Reachability.Modules.Where(m => m.OutputPath == "Sales/Orders.js").ToArray();
            Assert.Equal(2, entries.Length);
            Assert.Equal(3, entries[0].Exports.Count);
            Assert.Equal(2, entries[1].Exports.Count);
            var names = entries.SelectMany(e => e.Exports.Values).Select(e => e.Name).ToArray();
            Assert.Equal(5, names.Distinct().Count());
            Assert.Contains("Read", names);
            Assert.Contains("Count", names);
            var dts = Assert.Single(result.Files, f => f.RelativePath == "Sales/Orders.d.ts").Content;
            foreach (var name in names) Assert.Contains(" " + name, dts);
            var east = Assert.Single(entries[0].Exports.Values, e => e.Name.StartsWith("Read", StringComparison.Ordinal));
            var west = Assert.Single(entries[1].Exports.Values, e => e.Name.StartsWith("Read", StringComparison.Ordinal));
            await Execute(directory, result, $$"""
                import * as orders from "./Sales/Orders.js";
                import { Total } from "./Client.js";
                import assert from "node:assert/strict";
                assert.equal(orders.{{east.Name}}(5), 8);
                assert.equal(orders.{{west.Name}}("abc"), 15);
                assert.equal(Total(), 21);
                assert.equal(orders.Change(), 15);
                assert.equal(Total(), 22);
                """);
        }
        finally { directory.Delete(true); }
    }

    [Fact]
    public async Task SameFileInitializersFollowCallsAndFieldAddressesExactlyOnce()
    {
        const string first = """
            [SharpJs.Web.Chunk] public static class A
            {
                public static int Result;
                static A() { Result = Z.Read(2) + Increment(ref W.Offset); }
                private static int Increment(ref int value) => ++value;
            }
            """;
        const string rest = """
            [SharpJs.Web.Chunk] public static class Counter { public static int Starts; }
            [SharpJs.Web.Chunk] public static class W
            {
                public static int Offset = 5;
                static W() { ++Counter.Starts; }
            }
            [SharpJs.Web.Chunk] public static class Y
            {
                public static int Rate = 7;
                static Y() { ++Counter.Starts; }
            }
            [SharpJs.Web.Chunk] public static class Z
            {
                private static readonly int Value = Y.Rate + 2;
                static Z() { ++Counter.Starts; }
                public static int Read(int n) => n == 0 ? Value : Read(n - 1);
            }
            """;
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var result = Build(directory, true, false, ("Init.cs", first + rest));
            var reversed = Build(directory, false, false, ("Init.cs", rest + first));
            Assert.Equal(result.Files.ToArray(), reversed.Files.ToArray());
            await Execute(directory, result, """
                import * as init from "./Init.js";
                import assert from "node:assert/strict";
                assert.equal(init.Result, 15);
                assert.equal(init.Offset, 6);
                assert.equal(init.Read(4), 9);
                assert.equal(init.Starts, 3);
                """);
        }
        finally { directory.Delete(true); }
    }

    [Fact]
    public async Task ReentrantInitializationObservesEarlierWritesAndEvaluatesTheRightSideFirst()
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var result = Build(directory, false, false, ("Cycle.cs", """
                [SharpJs.Web.Chunk] public static class A
                {
                    public static int Phase;
                    public static int Seen;
                    static A()
                    {
                        Phase = 1;
                        B.Value = ++Phase;
                        Seen = B.Start;
                        Phase = 4;
                    }
                }
                [SharpJs.Web.Chunk] public static class B
                {
                    public static int Start, Value;
                    static B() { Start = A.Phase; Value = 10; }
                }
                """));
            await Execute(directory, result, """
                import * as m from "./Cycle.js";
                import assert from "node:assert/strict";
                assert.deepEqual([m.Phase, m.Seen, m.Start, m.Value], [4, 2, 2, 2]);
                m.__set_Value(12);
                assert.equal(m.Value, 12);
                """);
        }
        finally { directory.Delete(true); }
    }

    [Fact]
    public async Task SameFileOverloadGroupsAndDynamicTargetsBelongToTheirDeclaringTypes()
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var result = Build(directory, false, false, ("Lookup.cs", """
                [SharpJs.Web.Chunk] public static class First
                {
                    public static int Find(int n) => n + 1;
                    public static int Find(string text) => text.Length + 2;
                }
                [SharpJs.Web.Chunk] public static class Second
                {
                    public static int Find(int n) => n + 3;
                    public static int Find(string text) => text.Length + 4;
                }
                """), ("Caller.cs", """
                [SharpJs.Web.Chunk] public static class Caller
                {
                    public static int Both(int n)
                    {
                        dynamic key = n, text = "ab";
                        return First.Find(key) * 1000 + First.Find(text) * 100 + Second.Find(key) * 10 + Second.Find(text);
                    }
                }
                """));
            var groups = result.Reachability.Modules.Where(m => m.OutputPath == "Lookup.js")
                .Select(m => m.Exports.Values.OrderBy(e => e.CilSignature, StringComparer.Ordinal).ToArray()).ToArray();
            Assert.Equal(2, groups.Length);
            Assert.Equal(2, groups.SelectMany(g => g).Select(e => e.Name).Distinct().Count());
            Assert.Equal(4, groups.SelectMany(g => g).Select(e => e.Implementation).Distinct().Count());
            Assert.Equal(2, Nodes(Parse(result, "Lookup.js")).OfType<SwitchStatement>().Count());
            var declarations = Assert.Single(result.Files, f => f.RelativePath == "Lookup.d.ts").Content;
            foreach (var group in groups)
            {
                Assert.Equal(2, group.Length);
                Assert.Equal(group[0].Name, group[1].Name);
                foreach (var method in group)
                {
                    Assert.NotNull(method.SignatureHash);
                    Assert.Contains($"export function {method.Name}(hash: \"{method.SignatureHash}\"", declarations);
                }
            }
            await Execute(directory, result, $$"""
                import * as api from "./Lookup.js";
                import { Both } from "./Caller.js";
                import assert from "node:assert/strict";
                assert.equal(api.{{groups[0][0].Name}}("{{groups[0][0].SignatureHash}}", 3), 4);
                assert.equal(api.{{groups[1][1].Name}}("{{groups[1][1].SignatureHash}}", "a"), 5);
                assert.equal(Both(1), 2446);
                """);
        }
        finally { directory.Delete(true); }
    }

    [Fact]
    public async Task SharedDependencyWithoutSymbolsDoesNotImportTheApplicationEntry()
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var library = Path.Combine(directory.FullName, "Library.dll");
            EmitAssembly(library, """
                namespace Common;
                public static class Counter
                {
                    private static int current;
                    public static int Next() => ++current;
                }
                """);
            var application = Path.Combine(directory.FullName, "Caller.dll");
            EmitAssembly(application, true, [Microsoft.CodeAnalysis.MetadataReference.CreateFromFile(library)],
                "namespace Left; public static class Step { public static int Read() => Common.Counter.Next(); }",
                "namespace Right; public static class Step { public static int Read() => Common.Counter.Next(); }",
                """
                [SharpJs.Web.Chunk("app.js")] public static class Entry
                {
                    public static int Pair() => Left.Step.Read() * 10 + Right.Step.Read();
                }
                """);
            using var set = AssemblySet.Open(application, [directory.FullName, TestRuntime.Directory]);
            var result = SharpJsCompiler.Compile(set);
            Assert.True(result.Success, string.Join("\n", result.Diagnostics));
            Assert.Empty(ClassNames(Parse(result, "app.js")));
            Assert.Equal(["Counter"], ClassNames(Parse(result, "Common/Counter.js")));
            foreach (var path in new[] { "Left/Example0.js", "Right/Example1.js" })
            {
                var source = Parse(result, path);
                Assert.Equal("Counter", ImportedName(source, "../Common/Counter.js", "Counter"));
                Assert.DoesNotContain(source.Body.OfType<ImportDeclaration>(), i => i.Source.Value == "../app.js");
            }
            await Execute(directory, result, """
                import { Pair } from "./app.js";
                import assert from "node:assert/strict";
                assert.deepEqual([Pair(), Pair()], [12, 34]);
                """);
        }
        finally { directory.Delete(true); }
    }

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
            // 同一文档内的两个闭合实例使文件形成环。沿继承边合并到独立文件，
            // 两个导出仍须具有独立身份，不能依赖尚未完成的入口。
            Assert.Empty(ClassNames(entry));
            Assert.Equal("Taxed", ImportedName(entry, "./Price.js", "Taxed"));
            Assert.Equal("Taxed$1", ImportedName(entry, "./Price.js", "Taxed$1"));
            Assert.Equal(["Price", "Taxed", "Taxed$1"], ClassNames(Parse(result, "Shop/Price.js")));
            Assert.DoesNotContain(result.Files, f => f.RelativePath == "Shop/Taxed.js");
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
    public async Task InheritanceChainStaysOrderedAcrossAnIntermediateModule()
    {
        (string, string)[] files =
        [
            ("Root.cs", """
                namespace Shop;
                public abstract class Root
                {
                    public static int Read() => Factory.Create();
                    public abstract int Price();
                }
                """),
            ("Base.cs", "namespace Shop; public abstract class Base : Root { }"),
            ("Book.cs", "namespace Shop; public sealed class Book : Base { public override int Price() => 19; }"),
            ("Factory.cs", """
                namespace Shop;
                [SharpJs.Web.Chunk] public static class Factory
                {
                    public static int Create() => new Book().Price();
                }
                """),
            ("Checkout.cs", """
                [SharpJs.Web.Chunk] public static class Checkout
                {
                    public static int Read() => Shop.Root.Read();
                }
                """)
        ];
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var result = Build(directory, true, false, files);
            var reverse = Build(directory, false, false, [.. files.Reverse()]);
            Assert.Empty(result.Diagnostics);
            Assert.Equal(result.Files.ToArray(), reverse.Files.ToArray());
            Assert.Equal(["Base", "Book", "Root"], ClassNames(Parse(result, "Shop/Root.js")));
            Assert.Empty(ClassNames(Parse(result, "Shop/Factory.js")));
            // 两个入口都能先加载。只测工厂入口时，ESM 恰好可能按安全顺序求值。
            await Execute(directory, result, """
                import { Read } from "./Checkout.js";
                import assert from "node:assert/strict";
                assert.equal(Read(), 19);
                """);
            await Execute(directory, result, """
                import { Create } from "./Shop/Factory.js";
                import assert from "node:assert/strict";
                assert.equal(Create(), 19);
                """);
        }
        finally { directory.Delete(true); }
    }

    [Fact]
    public async Task ClosedFactoryChildrenKeepIndependentNamesAndStorageAcrossAFileCycle()
    {
        (string, string)[] files =
        [
            ("Product.cs", """
                namespace Shop;
                public abstract class Product
                {
                    public static Product Create(int Edition) =>
                        Edition == 0 ? new Edition<int>() : new Edition<string>();
                    public abstract int Price();
                }
                """),
            ("Edition.cs", """
                namespace Shop;
                public sealed class Edition<T> : Product
                {
                    static int count;
                    public override int Price() => ++count;
                }
                """),
            ("Checkout.cs", """
                [SharpJs.Web.Chunk] public static class Checkout
                {
                    public static int Read(int index) => Shop.Product.Create(index).Price();
                    public static int Other() => new Shop.Edition<string>().Price();
                }
                """)
        ];
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var result = Build(directory, true, false, files);
            var reverse = Build(directory, false, false, [.. files.Reverse()]);
            Assert.Empty(result.Diagnostics);
            Assert.Equal(result.Files.ToArray(), reverse.Files.ToArray());
            var classes = ClassNames(Parse(result, "Shop/Product.js"));
            Assert.Contains("Product", classes);
            Assert.Equal(2, classes.Where(n => n.StartsWith("Edition", StringComparison.Ordinal)).Distinct().Count());
            Assert.DoesNotContain(result.Files, f => f.RelativePath.StartsWith("Shop/Edition", StringComparison.Ordinal));
            await Execute(directory, result, """
                import { Read, Other } from "./Checkout.js";
                import assert from "node:assert/strict";
                assert.deepEqual([Read(0), Read(0), Other(), Read(1), Read(0)], [1, 2, 1, 2, 3]);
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

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, true)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public async Task OnlyStateMachineSequencePointsLocateTheEntryDocument(bool embedded, bool maps)
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var result = Build(directory, embedded, maps, ("src/Ticket.cs", """
                namespace Orders;
                using System.Threading.Tasks;
                [SharpJs.Web.Chunk] public static class Entry
                {
                    static int count;
                    sealed class Item
                    {
                        public int Value;
                        public Item(int n) { Value = n; count++; }
                    }
                    #line 1 "Aardvark.cs"
                    sealed class Unrelated { public int Read() => 42; }
                    #line default
                    public static async Task<int> Read(int n)
                    {
                        var item = new Item(n);
                        await Task.Yield();
                        return item.Value + count;
                    }
                }
                """));
            var entry = Parse(result, "Orders/Ticket.js");
            Assert.Equal(["Item"], ClassNames(entry));
            Assert.Empty(entry.Body.OfType<ImportDeclaration>());
            Assert.Equal(maps, result.Files.Any(f => f.RelativePath == "Orders/Ticket.js.map"));
            await Execute(directory, result, """
                import { Read } from "./Orders/Ticket.js";
                import assert from "node:assert/strict";
                assert.equal(await Read(8), 9);
                assert.equal(await Read(8), 10);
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
