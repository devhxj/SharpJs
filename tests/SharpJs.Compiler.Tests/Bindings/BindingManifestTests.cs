using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests;

/// <summary>从实际 C# 编译出的元数据生成绑定项目，再编译并扫描骨架，核对签名与可见性。</summary>
public sealed class BindingManifestTests : TranslationTest
{
    [Fact]
    public void InternalScaffoldUsesTheSharedContractAndDiscardIsNonblocking()
    {
        const string signature = "float64 Vendor::Twice(float64)";
        const string api = """
            public static class Vendor
            {
                public static double Twice(double value) => value * 2;
            }
            """;
        const string consumer = """
            [SharpJs.Web.Chunk("app.js")]
            public static class App
            {
                public static double Read(double x) => Vendor.Twice(x);
            }
            """;
        var dir = Directory.CreateTempSubdirectory("sharpjs-manifest-");
        try
        {
            var path = Path.Combine(dir.FullName, "Vendor.dll");
            EmitAssembly(path, api);
            using var set = AssemblySet.Open(path, [TestRuntime.Directory]);
            var diagnostics = new List<Diagnostic>();
            var files = BindingManifestGenerator.Generate(set, ["Vendor"], new TypeNameFormatter(set),
                BindingTable.Default, diagnostics);
            Assert.Empty(diagnostics);
            Assert.DoesNotContain(files, f => f.RelativePath == "JazorContract.cs");
            Assert.DoesNotContain("JazorContract.cs", typeof(SharpJsCompiler).Assembly.GetManifestResourceNames());
            var scaffold = Assert.Single(files, f => f.RelativePath == "module/VendorModule.cs").Content;
            Assert.Contains("namespace SharpJs.BCL;", scaffold);
            Assert.Contains("[SharpJs.Web.Chunk(\"bcl/VendorModule.js\")]", scaffold);
            const string rejectTarget = $"[Jazor(Op.Discard, \"{signature}\", TargetAssembly = \"Vendor\")]";
            Assert.Contains(rejectTarget, scaffold);
            Assert.DoesNotContain("[Jazor(Op.Reject", scaffold, StringComparison.Ordinal);
            var bindingPath = Path.Combine(dir.FullName, "VendorBindings.dll");
            ProducerFixture.Emit(bindingPath, scaffold);
            using var producer = LoadedAssembly.Open(bindingPath);
            Assert.DoesNotContain(producer.Metadata.TypeDefinitions, handle =>
                producer.Metadata.GetTypeDefinition(handle).Attributes.HasFlag(System.Reflection.TypeAttributes.Public));

            var code = api + "\n" + consumer;
            Assert.True(Compile(code).Success);
            var discardResult = ProducerFixture.CompileWithProducer(code, bindingPath);
            Assert.True(discardResult.Success, string.Join("\n", discardResult.Diagnostics));
            Assert.DoesNotContain(discardResult.Diagnostics, d => d.Id == "SJS0009");

            var rejectScaffold = scaffold.Replace(rejectTarget,
                $"[Jazor(Op.Reject, \"{signature}\", TargetAssembly = \"Vendor\", Note = \"explicitly unsupported\")]",
                StringComparison.Ordinal);
            Assert.NotEqual(scaffold, rejectScaffold, StringComparer.Ordinal);
            var rejectPath = Path.Combine(dir.FullName, "VendorRejectBindings.dll");
            ProducerFixture.Emit(rejectPath, rejectScaffold);
            // 调用方自己定义的同名类型不属于 Vendor.dll。
            Assert.True(ProducerFixture.CompileWithProducer(code, rejectPath).Success);
            var app = Path.Combine(dir.FullName, "Client.dll");
            EmitAssembly(app, false, [Microsoft.CodeAnalysis.MetadataReference.CreateFromFile(path)], consumer);
            using var client = AssemblySet.Open(app, [dir.FullName, TestRuntime.Directory]);
            var rejectResult = ProducerFixture.CompileWithProducer(client, rejectPath);
            Assert.False(rejectResult.Success);
            Assert.Empty(rejectResult.Files);
            Assert.Contains(rejectResult.Diagnostics, d => d.Id == "SJS0009" &&
                d.Message.Contains("Vendor::Twice", StringComparison.Ordinal) &&
                d.Message.Contains("explicitly unsupported", StringComparison.Ordinal));
        }
        finally
        {
            dir.Delete(recursive: true);
        }
    }

    [Fact]
    public void ManifestGroupsAccessorsAndExplicitBodiesAndRoundTripsParameterShapes()
    {
        const string source = """
            namespace Demo;
            public interface IView<T> { T Value { get; set; } void Accept(in T item); }
            public interface IReset { void Reset(); }
            public class Widget<T> : IView<int>, IReset where T : class
            {
                public static int[] Codes;
                public T Data;
                public const int Constant = 1;
                public T Name { get; protected set; }
                public int Size { get; private set; }
                public T this[int i] { get => Data; set => Data = value; }
                public T this[string i] { get => Data; set => Data = value; }
                public static Widget<T> operator +(Widget<T> a, int value) => a;
                public void get_Spare() { }
                public void op_Unrelated() { }
                private void Secret() { }
                void IReset.Reset() { }
                int IView<int>.Value { get; set; }
                void IView<int>.Accept(in int item) { }
                public U[] Copy<U>(ref T[] instance, out U[] copy, in int @class, params byte[][] data)
                    => copy = null;
                public static ref readonly int First(ref int value) => ref value;
                public static void Keep(ref readonly long value, params System.ReadOnlySpan<int> more) { }
                public void Project(SharpJs.Web.Map<string, T> map, int[][,] matrix, Widget<string> other) { }
                public SharpJs.Web.WeakRef<T> Weak<U>(SharpJs.Web.WeakRef<U> item) where U : class => null;
                public unsafe void UnsafePointer(ref int* p) { }
            }
            """;
        var dir = Directory.CreateTempSubdirectory("sharpjs-widget-");
        try
        {
            var path = Path.Combine(dir.FullName, "Api.dll");
            EmitAssembly(path, source);
            using var set = AssemblySet.Open(path, [TestRuntime.Directory]);
            var formatter = new TypeNameFormatter(set);
            var diagnostics = new List<Diagnostic>();
            var bindings = BindingScanner.LoadBuiltIns(set, diagnostics);
            var files = BindingManifestGenerator.Generate(set, ["Demo.Widget`1", "Demo.IView`1"], formatter, bindings, diagnostics);
            Assert.Empty(diagnostics);
            var doc = files.Single(f => f.RelativePath == "doc/WidgetT1Module.md").Content;
            var cs = files.Single(f => f.RelativePath == "module/WidgetT1Module.cs").Content;
            Assert.Contains("// [Jazor(Op.Alias, \"Demo.Widget<T>\", \"<TodoJsAlias>\")]", cs);
            Assert.Contains("## 已实现接口\n\n- `Demo.IReset`\n- `Demo.IView<int32>`", doc);
            foreach (var output in new[] { doc, cs })
            {
                InOrder(output, "构造器", "静态字段", "ldsfld int32[] Demo.Widget", "实例字段", "ldfld T Demo.Widget",
                    "属性", "::get_Name()", "::set_Name(T)", "::get_Size()", "索引器",
                    "::get_Item(int32)", "::set_Item(int32, T)", "::get_Item(string)", "::set_Item(string, T)",
                    "运算符", "::op_Addition(", "普通方法", "::get_Spare()", "::op_Unrelated()", "显式接口实现",
                    ".Reset()", ".Accept(int32", ".get_Value()", ".set_Value(int32)");
                Assert.DoesNotContain("::set_Size", output);
                Assert.DoesNotContain("::Secret", output);
                Assert.DoesNotContain("::Constant", output);
                Assert.DoesNotContain("UnsafePointer", output);
            }
            const string key = "generic<1> instance U[] Demo.Widget<T>::Copy(T[]&, U[]&, int32&, uint8[][])";
            Assert.Contains($"extern U[] {JsNaming.HashName(key)}<U>(object instance, ref T[] instance2, out U[] copy, in int @class, params byte[][] data);", cs);
            Assert.Contains("extern ref readonly int ", cs);
            Assert.Contains("(ref readonly long value, params global::System.ReadOnlySpan<int> more)", cs);
            Assert.Contains("(object instance, global::SharpJs.Web.Map<string, T> map, int[][,] matrix, object other)", cs);
            Assert.Contains("WidgetT1Module<T> where T : class", cs);
            Assert.Contains("global::SharpJs.Web.WeakRef<U> item) where U : class;", cs);

            var producer = Path.Combine(dir.FullName, "Bindings.dll");
            ProducerFixture.Emit(producer, [.. files.Where(f => f.RelativePath.EndsWith(".cs", StringComparison.Ordinal)).Select(f => f.Content)]);
            var (entries, _, rules) = ProducerFixture.Read(set, set.LoadFile(producer));
            Assert.Empty(entries);
            Assert.Empty(rules.Candidates);
            Assert.Contains(rules.Exclusions, row => row.Signature == key && row.TargetAssembly == "Api");
            Assert.Contains(rules.Exclusions, row => row.Signature == "instance void Demo.Widget<T>::Demo.IReset.Reset()");
        }
        finally
        {
            dir.Delete(recursive: true);
        }
    }

    [Fact]
    public void ManifestKeepsHostAndInlineMappingsUnlessTheExactSignatureIsRefused()
    {
        const string clear = "instance void SharpJs.Web.Map<TKey, TValue>::Clear()";
        const string get = "instance TValue SharpJs.Web.Map<TKey, TValue>::Get(TKey)";
        const string item = "instance TValue SharpJs.Web.Map<TKey, TValue>::get_Item(TKey)";
        using var set = AssemblySet.Open(typeof(object).Assembly.Location);
        var formatter = new TypeNameFormatter(set);
        var diagnostics = new List<Diagnostic>();
        var refusal = new BindingEntry(clear, "", "deliberately refused", Kind: BindingKind.Reject);
        var bindings = BindingScanner.LoadBuiltIns(set, diagnostics).Merge([refusal,
            new BindingEntry(get, "", "ignored", Kind: BindingKind.Alias, InlineTemplate: "other.get"),
            new BindingEntry(item, "", "ignored", Kind: BindingKind.Import)]);
        var files = BindingManifestGenerator.Generate(set, ["SharpJs.Web.Map`2"], formatter, bindings, diagnostics);
        Assert.Empty(diagnostics);
        var source = files.Single(f => f.RelativePath == "module/MapT2Module.cs").Content;
        Assert.Contains($"// [Host] {JsNaming.HashName(get)} {get}", source);
        Assert.Contains($"// [Inline] {JsNaming.HashName(item)} {item}", source);
        Assert.Contains($"// [Reject] {JsNaming.HashName(clear)} {clear}", source);
        Assert.DoesNotContain("[Jazor(Op.Reject", source, StringComparison.Ordinal);
        Assert.Contains("deliberately refused", files.Single(f => f.RelativePath == "doc/MapT2Module.md").Content);
    }

    [Fact]
    public void DiscardStaysAnExclusionAndRejectIsRefused()
    {
        const string bindings = """
            using SharpJs.BCL.Contracts;
            public static class NewBindings
            {
                [Jazor(Op.Discard, "void Demo.Api::Excluded()", Note = "candidate removed")]
                public static void Excluded() { }

                [Jazor(Op.Reject, "void Demo.Api::Blocked()", Note = "unsupported")]
                public static void Blocked() { }
            }
            """;
        var dir = Directory.CreateTempSubdirectory("sharpjs-new-discard-");
        try
        {
            var path = Path.Combine(dir.FullName, "Current.dll");
            ProducerFixture.Emit(path, bindings);
            using var set = AssemblySet.Open(path);
            var (entries, _, rules) = ProducerFixture.Read(set, set.Main);
            var discard = Assert.Single(rules.Exclusions);
            Assert.Equal("void Demo.Api::Excluded()", discard.Signature);
            Assert.Equal("candidate removed", discard.Note);
            Assert.Empty(rules.Candidates);
            var reject = Assert.Single(entries);
            Assert.Equal("void Demo.Api::Blocked()", reject.FullSignature);
            Assert.Equal(BindingKind.Reject, reject.Kind);
            Assert.Equal(BindingStatus.Refused, reject.Status);

            var table = new BindingTable(entries);
            Assert.False(table.TryGet(discard.Signature, out _));
            Assert.True(table.TryGet(reject.FullSignature, out var refused));
            Assert.Equal(BindingKind.Reject, refused.Kind);
            Assert.Equal(BindingStatus.Refused, refused.Status);
        }
        finally
        {
            dir.Delete(recursive: true);
        }
    }

    [Fact]
    public void RejectRequiresANonEmptyNote()
    {
        const string bindings = """
            using SharpJs.BCL.Contracts;
            public static class InvalidBindings
            {
                [Jazor(Op.Reject, "void Demo.Api::Missing()")]
                public static void Missing() { }

                [Jazor(Op.Reject, "void Demo.Api::Blanked()", Note = " ")]
                public static void Blanked() { }
            }
            """;
        var dir = Directory.CreateTempSubdirectory("sharpjs-invalid-reject-");
        try
        {
            var path = Path.Combine(dir.FullName, "Invalid.dll");
            ProducerFixture.Emit(path, bindings);
            using var set = AssemblySet.Open(path);
            var diagnostic = Assert.Throws<System.IO.InvalidDataException>(
                () => ProducerFixture.Read(set, set.Main));
            Assert.Contains(DiagnosticIds.MissingRejectNote, diagnostic.Message);
            Assert.Contains("Reject requires a member signature and a non-empty Note", diagnostic.Message);
        }
        finally
        {
            dir.Delete(recursive: true);
        }
    }

    [Theory]
    [InlineData("[Jazor(Op.Import, \"Demo\")] class Invalid { }", "requires a member declaration")]
    [InlineData("""[Jazor(Op.Allowed, "Demo", Carrier = ValueCarrier.Array)] class Invalid { }""", "Invalid Array carrier")]
    [InlineData("""[Jazor(Op.Allowed, "Demo<T>[]")] class Invalid { }""", "Invalid type projection")]
    [InlineData("""[Jazor(Op.Alias, "Demo<T>", "one"), Jazor(Op.Alias, "Demo<U>", "two")] class Invalid { }""", "Conflicting type bindings")]
    [InlineData("""[Jazor(Op.Allowed, "Demo<T>", Carrier = ValueCarrier.Entries)] class Invalid { }""", "Invalid Entries carrier")]
    [InlineData("""[Jazor(Op.Allowed, "Demo", Carrier = (ValueCarrier)99)] class Invalid { }""", "Invalid 99 carrier")]
    [InlineData("""[Jazor(Op.Allowed, "Demo<T>", Carrier = ValueCarrier.Array), Jazor(Op.Allowed, "Demo<U>", Carrier = ValueCarrier.Iterable)] class Invalid { }""", "Conflicting carriers")]
    [InlineData("""class Invalid { [Jazor(Op.Inline, "int32 Demo::F()", "1", Carrier = ValueCarrier.String)] static int F() => 1; }""", "Unknown binding option 'Carrier'")]
    [InlineData("[Jazor(Op.Allowed, \"Demo\", \"String\")] class Invalid { }", "Invalid runtime alias")]
    [InlineData("class Invalid { [Jazor(Op.Allowed, \"Demo\")] static void F() { } }", "requires a type declaration")]
    [InlineData("class Invalid { [Jazor(Op.Reject, \"void Demo::F()\", Note = \"denied\")] void F() { } }", "requires a static method")]
    [InlineData("class Invalid { [Jazor(Op.Inline, \"int32 Demo::F()\", \"0\", DefaultValueFor = \"Demo\")] static int F() => 0; }",
        "DefaultValueFor requires an Import")]
    [InlineData("[Jazor(Op.Allowed, \"Demo\", TargetAssembly = \"Library\")] class Invalid { }", "type projection")]
    [InlineData("[Jazor(Op.Alias, \"Demo\", \"Array\", \"demo.js\")] class Invalid { }", "type projection")]
    [InlineData("class Invalid { [Jazor(Op.Import, \"void Demo::F()\", modulePath: \"x.js\")] public static void F() { } }", "non-generic static class")]
    [InlineData("static class Invalid<T> { [Jazor(Op.Import, \"void Demo::F()\", modulePath: \"x.js\")] public static void F() { } }", "non-generic static class")]
    [InlineData("[SharpJs.Web.Chunk(\"x.js\")] static class Invalid<T> { [Jazor(Op.Import, \"void Demo::F()\")] public static void F() { } }", "non-generic static class")]
    [InlineData("static class Invalid { [Jazor(Op.Import, \"void Demo::F()\", modulePath: \"x.js\")] public static void F<T>() { } }", "non-generic implementation")]
    [InlineData("static class Invalid { [Jazor(Op.Import, \"instance void Demo::F(int32)\")] static void F(int x) { } }", "Import parameter count")]
    [InlineData("static class Invalid { [Jazor(Op.Import, \"void Demo::F(int32)\")] static void F(int x, int y) { } }", "Import parameter count")]
    [InlineData("static class Invalid { [Jazor(Op.Import, \"int32 Demo::F(int32)\")] static void F(int x) { } }", "return value")]
    [InlineData("static class Invalid { [Jazor(Op.Import, \"instance void Demo::.ctor()\")] static void F() { } }", "return value")]
    [InlineData("static class Invalid { [Jazor(Op.Import, \"int32 Demo::F(int32\")] static int F(int x) => x; }", "Import method signature")]
    [InlineData("static class Invalid { [Jazor(Op.Import, \"ldsfld Demo::Zero\")] static int F() => 0; }", "Import field signature")]
    [InlineData("static class Invalid { [Jazor(Op.Import, \"ldsfld int32 Demo::F()\")] static int F() => 0; }", "Import field signature")]
    [InlineData("static class Invalid { [Jazor(Op.Import, \"ldfld int32 Demo::Value\")] static int F() => 0; }", "Import parameter count")]
    [InlineData("static class Invalid { [Jazor(Op.Import, \"stfld int32 Demo::Value\")] static void F(int x) { } }", "Import parameter count")]
    [InlineData("static class Invalid { [Jazor(Op.Import, \"stsfld int32 Demo::Value\")] static int F(int x) => x; }", "return value")]
    [InlineData("static class Invalid { [Jazor(Op.Import, \"ldflda int32 Demo::Value\")] static void F(object x) { } }", "return value")]
    [InlineData("static class Invalid { [Jazor(Op.Import, \"ldsfld int32 Demo::Value\", Context = ImportContext.ResultDefault)] static int F(object x, int y) => y; }", "ResultDefault")]
    [InlineData("static class Invalid { [Jazor(Op.Inline, \"int32 Demo::F()\", \"1\", \"x.js\")] static int F() => 1; }", "ModulePath")]
    [InlineData("static class Invalid { [Jazor(Op.Inline, \"int32 Demo::F()\", \"1\", CompilerGenerated = true)] static int F() => 1; }", "CompilerGenerated")]
    [InlineData("static class Invalid { [Jazor(Op.Discard, \"void Demo::F()\", \"ignored\")] static void F() { } }", "cannot specify an implementation")]
    [InlineData("static class Invalid { [Jazor(Op.Inline, \"string Demo::F()\", \"null\", RawStack = true)] static string F() => null; }", "RawStack")]
    [InlineData("static class Invalid { [Jazor(Op.Compile, SharpJs.BCL.Contracts.RuntimeOp.ObjectString, \"ldsfld int32 Demo::Zero\", RawStack = true)] static string F() => null; }", "RawStack")]
    [InlineData("static class Invalid { [Jazor(Op.Compile, SharpJs.BCL.Contracts.RuntimeOp.TaskCompleted, \"Demo\", DefaultValueFor = \"Demo\", TargetAssembly = \"Library\")] static object F() => null; }", "DefaultValueFor requires an Import")]
    [InlineData("static class Invalid { [Jazor(Op.Import, RuntimeOp.DivI4, \"int32 Demo::F()\")] public static int F() => 0; }", "Invalid Import module path")]
    [InlineData("static class Invalid { [Jazor(Op.Import, RuntimeOp.DivI4)] public static int F() => 0; }", "Invalid Import module path")]
    [InlineData("""[SharpJs.Web.Chunk("a.js")] static class Invalid { [Jazor(Op.Import, "void Demo::F()", modulePath: "b.js")] static void F() {} }""", "Conflicting Import")]
    [InlineData("""[SharpJs.Web.Chunk("a.js")] static class Invalid { [SharpJs.Web.Wire("first"), Jazor(Op.Import, "void Demo::F()", "second")] static void F() {} }""", "Conflicting Import")]
    [InlineData("""[SharpJs.Web.Chunk("a.js")] static class Invalid { [Jazor(Op.Import, "void Demo::F()", "first"), Jazor(Op.Import, "void Demo::G()", "second")] static void F() {} }""", "Conflicting Import")]
    [InlineData("static class Invalid { [Jazor(Op.Compile, RuntimeOp.DivI4)] public static int F() => 0; }", "may omit its signature")]
    [InlineData("[SharpJs.Web.Chunk(\"x.js\")] static class Invalid { [Jazor(Op.Import, RuntimeOp.DivI4, Note = \"unused\")] static int F() => 0; }", "without member options")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "void Demo::F()", RejectScope = RejectScope.Module)] static void F() {} }""", "RejectScope")]
    [InlineData("""static class Invalid { [Jazor(Op.Reject, "void Demo::F()", Note = "blocked", RejectScope = (RejectScope)42)] static void F() {} }""", "RejectScope")]
    [InlineData("""static class Invalid { [Jazor(Op.Inline, "int32 Demo::Zero()", Optimize = (ScalarRewrite)500, DifferentialCase = "Case")] static int F() => 0; }""", "Optimize")]
    [InlineData("""static class Invalid { [Jazor(Op.Inline, "int32 Demo::Zero()", Optimize = ScalarRewrite.None, DifferentialCase = "Case")] static int F() => 0; }""", "Optimize")]
    [InlineData("static class Invalid { [Jazor(Op.Inline, \"int32 Demo::Zero()\", Optimize = ScalarRewrite.SelectGreater)] static int F() => 0; }", "Optimize")]
    [InlineData("static class Invalid { [Jazor(Op.Inline, \"int32 Demo::Zero()\", \"0\", Optimize = ScalarRewrite.SelectGreater, DifferentialCase = \"Case\")] static int F() => 0; }", "Optimize")]
    [InlineData("static class Invalid { [Jazor(Op.Import, \"Demo<T> Demo::F()\", Context = ImportContext.Sequence)] static object F(string a, string b) => null; }", "Sequence")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "instance string Demo::F(string)", Context = ImportContext.PrimitiveReceiver)] static string F(object x, string f, string t) => f; }""", "PrimitiveReceiver")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "instance string System.Int32::F(string)", Context = ImportContext.PrimitiveReceiver)] static string F(object x, string f) => f; }""", "PrimitiveReceiver")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "string System.Int32::F()", Context = ImportContext.PrimitiveReceiver)] static string F(string t) => t; }""", "PrimitiveReceiver")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "instance void System.Threading.Tasks.ValueTask<T>::.ctor(System.Threading.Tasks.Sources.IValueTaskSource, int16)", Context = ImportContext.ValueTaskSource)] static object F(object source, int token, string s, string c, string r, BoundaryProjection p) => source; }""", "ValueTaskSource")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "instance void System.Threading.Tasks.ValueTask::.ctor(System.Threading.Tasks.Sources.IValueTaskSource, int32)", Context = ImportContext.ValueTaskSource)] static object F(object source, int token, string s, string c, string r, BoundaryProjection p) => source; }""", "ValueTaskSource")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "instance void System.Threading.Tasks.ValueTask::.ctor(System.Threading.Tasks.Sources.IValueTaskSource, int16)", Context = ImportContext.ValueTaskSource)] static object F(object source, int token, string s, string c, string r) => source; }""", "ValueTaskSource")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "instance void System.Threading.Tasks.ValueTask::.ctor(System.Threading.Tasks.Sources.IValueTaskSource, int16)", Context = ImportContext.ValueTaskSource)] static object F(object source, int token, string s, object c, string r, BoundaryProjection p) => source; }""", "ValueTaskSource")]
    [InlineData("static class Invalid { [Jazor(Op.Import, \"Demo<T> Demo::F(int32)\", Context = ImportContext.Sequence)] static object F(string a, string b) => null; }", "Sequence")]
    [InlineData("static class Invalid { [Jazor(Op.Import, \"Demo Demo::F()\", Context = ImportContext.Sequence)] static object F(string a, string b) => null; }", "Sequence")]
    [InlineData("static class Invalid { [Jazor(Op.Import, \"void Demo::F()\", Context = ImportContext.ResultDefault)] static object F(object a, int b) => null; }", "ResultDefault")]
    [InlineData("static class Invalid { [Jazor(Op.Import, \"int32 Demo::F()\", Context = ImportContext.ResultDefault)] static int F(int a, object b) => 0; }", "ResultDefault")]
    [InlineData("static class Invalid { [Jazor(Op.Import, \"instance int32 Demo::F()\", Context = ImportContext.ResultDefault)] static int F(object a, int b) => 0; }", "ResultDefault")]
    [InlineData("static class Invalid { [Jazor(Op.Import, \"Demo Demo::F()\", DefaultValueFor = \"Demo\", Context = ImportContext.ResultDefault)] static object F(object a, int b) => null; }", "ResultDefault")]
    [InlineData("static class Invalid { [Jazor(Op.Import, \"Demo<T> Demo::F()\", Context = (ImportContext)999)] static object F(string a, string b) => null; }", "Context")]
    [InlineData("static class Invalid { [Jazor(Op.Inline, \"int32 Demo::F()\", \"0\", Context = ImportContext.ResultDefault)] static int F() => 0; }", "ResultDefault")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "bool Demo<T>::F(T)", Compare = ComparisonUse.ArrayEquality)] static bool F(object a) => true; }""", "Comparison")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "int32 Demo<T>::F(T)", ComparisonType = "T", Compare = (ComparisonUse)999)] static int F(object a, string b) => 0; }""", "Comparison")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "void Demo<T>::F(T[])", ComparisonType = "T", Compare = ComparisonUse.Ordering)] static void F(object a, string tag) {} }""", "CompareTo slot")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "void Demo<T>::F(T[], Other.IComparer<T>)", ComparisonType = "T", Compare = ComparisonUse.Ordering, Comparer = ComparerUse.Slots)] static void F(object a, object b, string tag, string self, string compare) {} }""", "IComparer")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "void Demo<T>::F(T)", Context = ImportContext.GenericEnum)] static void F(object a, object b) {} }""", "one method type argument")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "int32 Demo<T>::F(T)", ComparisonType = "T", Compare = ComparisonUse.Hash, Comparer = ComparerUse.Slots)] static int F(object a, string b) => 0; }""", "require separate")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "int32 Demo<T>::F(T)", ComparisonType = "U", Compare = ComparisonUse.Hash)] static int F(object a, string b) => 0; }""", "input type variable")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "bool Demo<T>::F(T)", Comparer = ComparerUse.WithDefault)] static bool F(object a) => true; }""", "WithDefault")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "bool Demo<T>::F(System.Collections.Generic.IEqualityComparer<T>)", Comparer = ComparerUse.WithDefault, ComparisonType = "T", Compare = ComparisonUse.Equality)] static bool F(object a, string type, string eq) => true; }""", "WithDefault")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "bool Demo<T>::F(System.Collections.Generic.IEqualityComparer<T>)", Comparer = ComparerUse.WithDefault, ComparisonType = "T", Compare = ComparisonUse.Key)] static bool F(object a, string type, string eq, string hash) => true; }""", "Comparer")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "int32 Demo<T>::F(T)", ComparisonType = "T", Compare = ComparisonUse.Hash)] static int F(object a, int b) => 0; }""", "trailing string")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "Demo<T> Demo<T>::F()", FactoryType = typeof(System.Collections.Generic.EqualityComparer<>))] static object F(string a) => null; }""", "FactoryType")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "Demo<K, V> Demo::F()", FactoryType = typeof(System.Collections.Generic.EqualityComparer<>))] static object F(string a, string b, string c) => null; }""", "FactoryType")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "int32 Demo::F()", FactoryType = typeof(System.StringComparer))] static int F(string a) => 0; }""", "FactoryType")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "Demo[] Demo::F()", FactoryType = typeof(System.StringComparer))] static object F(string a) => null; }""", "FactoryType")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "T Demo<T>::F()", FactoryType = typeof(System.StringComparer))] static object F(string a) => null; }""", "FactoryType")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "Demo Demo::F()", FactoryType = typeof(System.StringComparer))] static object F(object a) => null; }""", "FactoryType")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "Demo<T> Demo<T>::F()", FactoryType = typeof(System.Collections.Generic.EqualityComparer<>), Context = ImportContext.Sequence)] static object F(string a, string b) => null; }""", "complete declaring type arguments")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "instance Demo<K> Demo<K, V>::F()", FactoryType = typeof(System.Collections.Generic.List<>), Context = ImportContext.Sequence)] static object F(object self, string a, object b) => null; }""", "complete declaring type arguments")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "Demo<T> Demo<T>::F()", FactoryType = typeof(System.StringComparer))] static object F(string a, string b) => null; }""", "FactoryType")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "Demo<T> Demo<T>::F()", FactoryType = typeof(System.Collections.Generic.IEqualityComparer<>))] static object F(string a, string b) => null; }""", "FactoryType")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "Demo<T> Demo<T>::F()", FactoryType = typeof(System.Collections.Generic.EqualityComparer<int>))] static object F(string a, string b) => null; }""", "FactoryType")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "Demo<T> Demo<T>::F()", FactoryType = typeof(Invalid))] static object F(string a, string b) => null; }""", "FactoryType")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "int32 Demo::F()", Context = ImportContext.ResultType)] static int F(string a) => 0; }""", "ResultType")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "Demo<T> Demo<T>::F()", Context = ImportContext.ResultType)] static object F(string a) => null; }""", "ResultType")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "Demo Demo::F()", Context = ImportContext.ResultType)] static object F() => null; }""", "ResultType")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "Demo Demo::F()", Context = ImportContext.Metadata)] static object F(object a) => null; }""", "Metadata")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "Demo Demo::F()", Context = ImportContext.Metadata)] static object F() => null; }""", "Metadata")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "void Demo<T>::F(Other.IEqualityComparer<T>)", ComparisonType = "T", Comparer = ComparerUse.Slots)] static void F(object a, string b, string c) {} }""", "Comparer")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "Demo<T> Demo<T, U>::F(U, System.Collections.Generic.IEqualityComparer<T>)", ComparisonType = "U", Compare = ComparisonUse.Key, Comparer = ComparerUse.Slots)] static object F(object a, object b, string c, string d, string e) => null; }""", "Comparer")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "Demo<T> Demo<T>::F(System.Collections.Generic.IEqualityComparer<T>)", Context = ImportContext.Sequence, ComparisonType = "T", Compare = ComparisonUse.Key, Comparer = ComparerUse.Slots)] static object F(object a, string b, object c, object d, string e, string f) => null; }""", "ComparisonType")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "Demo<T> Demo<T>::F(System.Collections.Generic.IEqualityComparer<T>)", Context = ImportContext.Sequence, ComparisonType = "T", Comparer = ComparerUse.Slots)] static object F(object a, string b, object c, string d) => null; }""", "Comparer")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "void Demo<T>::F(System.Collections.Generic.IEqualityComparer<T>)", ComparisonType = "U", Comparer = ComparerUse.Slots)] static void F(object a, string b, string c) {} }""", "Comparer")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "void Demo<T>::F(System.Collections.Generic.IEqualityComparer<T>, System.Collections.Generic.IEqualityComparer<T>)", ComparisonType = "T", Comparer = ComparerUse.Slots)] static void F(object a, object b, string c, string d) {} }""", "Comparer")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "void Demo<T>::F(System.Collections.Generic.IEqualityComparer<T>&)", ComparisonType = "T", Comparer = ComparerUse.Slots)] static void F(object a, string b, string c) {} }""", "Comparer")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "void Demo<T>::F(System.Collections.Generic.IEqualityComparer<T>)", ComparisonType = "T", Comparer = ComparerUse.Slots)] static void F(object a, string b, object c) {} }""", "Comparer")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "void Demo<T>::F(System.Collections.Generic.IEqualityComparer<T>)", Comparer = ComparerUse.Slots, ComparisonType = "T", Compare = ComparisonUse.Hash)] static void F(object a, string b, string c) {} }""", "require separate")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "bool Demo<T>::Find(T, System.Collections.Generic.IEqualityComparer<T>)", ComparisonType = "T", Compare = ComparisonUse.Equality, Comparer = ComparerUse.Slots)] static bool F(object a, object b, string c, string d, string e) => true; }""", "Comparer")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "Pair<K, V> Pair<K, V>::get_Empty()", DefaultValueFor = "Pair`2")] static object Create() => null; }""", "ordered component")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "instance void Pair<K, V>::.ctor(V, K)", DefaultValueFor = "Pair`2")] static object Create(object a, object b) => null; }""", "ordered component")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "instance void Pair<K, V>::.ctor(K, K)", DefaultValueFor = "Pair`2")] static object Create(object a, object b) => null; }""", "ordered component")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "instance void Pair<K, V>::.ctor(K, V[])", DefaultValueFor = "Pair`2")] static object Create(object a, object b) => null; }""", "ordered component")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "instance void Pair<K, V>::.ctor(K, V)", DefaultValueFor = "Other`2")] static object Create(object a, object b) => null; }""", "ordered component")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "instance void Pair<K, V>::.ctor(K, V)", DefaultValueFor = "Pair`1")] static object Create(object a, object b) => null; }""", "ordered component")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "instance void Pair<K, V>::.ctor(K, V)", DefaultValueFor = "Pair`2")] static object Create(object a, int b) => null; }""", "ordered component")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "instance void Pair<int32, V>::.ctor(int32, V)", DefaultValueFor = "Pair`2")] static object Create(object a, object b) => null; }""", "ordered component")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "Pair<K, V> Pair<K, V>::From(K, V)", DefaultValueFor = "Pair`2")] static object Create(object a, object b) => null; }""", "ordered component")]
    [InlineData("""static class Invalid { [Jazor(Op.Inline, "bool Demo<T>::F(T)", "true", ComparisonType = "T", Compare = ComparisonUse.Equality)] static bool F(object a) => true; }""", "require Import methods")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "bool Demo<T>::F(T)", ComparisonType = "T", Compare = ComparisonUse.Key, Context = ImportContext.ArrayElement)] static bool F(object a, string b) => true; }""", "require separate")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "bool Demo<T>::F(T)", ComparisonType = "T", Compare = ComparisonUse.Equality, Context = ImportContext.ResultDefault)] static bool F(object a, string b) => true; }""", "ResultDefault")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "V& Demo<T, V>::F(T)", ComparisonType = "T", Compare = ComparisonUse.Key, Context = ImportContext.ResultDefault)] static object F(object a, object b, int c) => a; }""", "ComparisonType")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "bool Demo<T>::F(T)", ComparisonType = "Unknown", Compare = ComparisonUse.Key)] static bool F(object a, string b) => true; }""", "input type variable")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "T Demo<T>::F()", ComparisonType = "T", Compare = ComparisonUse.Key)] static object F(string tag) => null; }""", "input type variable")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "bool Demo<T>::F(T)", ComparisonType = "T", Compare = ComparisonUse.Equality)] static bool F(object a) => true; }""", "trailing string")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "bool Demo<T>::F(T)", ComparisonType = "T", Compare = ComparisonUse.Key)] static bool F(object a, object b) => true; }""", "trailing string")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "bool Demo<T>::F(T)", ComparisonType = "T", Compare = ComparisonUse.Key)] static void F(object a, string b) {} }""", "input type variable")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "void Demo<T>::F(T&)", OutDefault = "U")] static void F(out object a, object b) => a=b; }""", "OutDefault")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "void Demo<T>::F(T)", OutDefault = "T")] static void F(out object a, object b) => a=b; }""", "OutDefault")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "void Demo<T>::F(T&)", OutDefault = "T")] static void F(ref object a, object b) => a=b; }""", "OutDefault")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "void Demo<T>::F(T&)", OutDefault = "T")] static void F(out int a, object b) => a=0; }""", "OutDefault")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "void Demo<T>::F(T&)", OutDefault = "T")] static void F(out object a, int b) => a=b; }""", "OutDefault")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "void Demo<T>::F(T&)", OutDefault = "T")] static void F(out object a) => a=null; }""", "OutDefault")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "void Demo::F()", Context = ImportContext.ElementDefault)] static void F(object zero) { } }""", "ElementDefault")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "instance void Demo<T>::F()", Context = ImportContext.ElementDefault)] static void F(object self, int zero) { } }""", "ElementDefault")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "void Demo::F()", Context = ImportContext.GenericVector)] static void F(string type, object factory) { } }""", "GenericVector")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "int32 Demo::F()")] static object F(ResultFactory factory) => null; }""", "ResultFactory")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "void Demo::F(int32)")] static void F(IInvocationCallback callback) { } }""", "IInvocationCallback")]
    [InlineData("""static class Invalid { [Jazor(Op.Inline, RuntimeOp.DivI4)] static int F(int a, int b) => a / b; }""", "Invalid inline operation")]
    [InlineData("""static class Invalid { [Jazor(Op.Inline, RuntimeOp.DivI4)] static extern int F(int a, int b); }""", "Invalid inline operation")]
    [InlineData("""static class Invalid { [Jazor(Op.Inline, RuntimeOp.DivI4, "int32 Demo::F(int32,int32)"), SharpJs.Web.Snippet("__arg1 + __arg2")] static extern int F(int a, int b); }""", "Invalid inline operation")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "generic<1> T Demo::F()")] static void F(ResultFactory factory) { } }""", "ResultFactory")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "generic<1> void Demo::F(T)", Context = ImportContext.GenericVector)] static void F(object a, string type, int factory) { } }""", "GenericVector")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "void Demo<T>::F(T&, T&)", OutDefault = "T")] static void F(out object a, out object b, object c) => a=b=c; }""", "OutDefault")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "T Demo<T>::F(T&)", OutDefault = "T", Context = ImportContext.ResultDefault)] static object F(out object a, object b) => a=b; }""", "require separate")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "void Demo<T>::F(T&)", OutDefault = "T", Context = ImportContext.Sequence)] static void F(out object a, object b) => a=b; }""", "require separate")]
    [InlineData("""static class Invalid { [Jazor(Op.Inline, "void Demo<T>::F(T&)", "null", OutDefault = "T")] static void F(out object a) => a=null; }""", "require Import methods")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "bool Demo<K, V>::F(K, V&)", OutDefault = "V", ComparisonType = "K", Compare = ComparisonUse.Key)] static bool F(object k, out object a, string tag, object value) { a=value; return false; } }""", "OutDefault")]
    [InlineData("""static class Invalid { [Jazor(Op.Import, "instance bool Demo<T>::F(T&)", OutDefault = "T")] static bool F(out object self, object a, object b) { self=a; return false; } }""", "OutDefault")]
    public void InvalidDeclarationPlacementStopsGeneration(string source, string message)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(dir.FullName, "Invalid.dll");
            ProducerFixture.Emit(path, "using SharpJs.BCL.Contracts; " + source);
            using var set = AssemblySet.Open(path);
            var error = Assert.Throws<InvalidDataException>(() => ProducerFixture.Read(set, set.Main));
            Assert.Contains(message, error.Message);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public void DefaultFactoriesKeepTheDeclaringSignatureForClosedLookups()
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(dir.FullName, "Defaults.dll");
            ProducerFixture.Emit(path, """
                using SharpJs.BCL.Contracts;
                [SharpJs.Web.Chunk("defaults.js")]
                internal static class Defaults
                {
                    [Jazor(Op.Import, "instance void Pair<K, V>::.ctor(K, V)", DefaultValueFor = "Pair`2")]
                    static object Create(object k, object v) => k;

                    [Jazor(Op.Import, "Token Token::get_Empty()", DefaultValueFor = "Token")]
                    static object Empty() => null;
                }
                """);
            using var set = AssemblySet.Open(path);
            var entries = ProducerFixture.Read(set, set.Main).Entries;
            Assert.Equal("instance void Pair<K, V>::.ctor(K, V)", Assert.Single(entries, e => e.DefaultValueFor == "Pair`2").FullSignature);
            Assert.Equal("Token Token::get_Empty()", Assert.Single(entries, e => e.DefaultValueFor == "Token").FullSignature);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public void OutDefaultsUseClosedElementTypesAndExcludeTheReceiverFromTheIndex()
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(dir.FullName, "Output.dll");
            ProducerFixture.Emit(path, """
                using SharpJs.BCL.Contracts;
                [SharpJs.Web.Chunk("output.js")]
                internal static class Output
                {
                    [Jazor(Op.Import, "void Demo<T>::Reset(T&)", OutDefault = "T")]
                    static void Reset(out object slot, object missing) => slot = missing;

                    [Jazor(Op.Import, "instance bool Demo<K, V>::Find(K, V&)", OutDefault = "V", ComparisonType = "K", Compare = ComparisonUse.Key)]
                    static bool Find(object self, object key, out object slot, object missing, string tag)
                    {
                        slot = missing;
                        return false;
                    }
                }
                """);
            using var set = AssemblySet.Open(path);
            var entries = ProducerFixture.Read(set, set.Main).Entries;
            var reset = Assert.Single(entries, e => e.ExtraArguments == default);
            var find = Assert.Single(entries, e => e.ExtraArguments == new ImportArguments(Comparison: ComparisonUse.Key));
            var element = new TypeInfo("string", TypeSource.Other);
            var reference = new TypeNameFormatter(set).GetByReferenceType(element);
            Assert.Equal(0, reset.OutDefault);
            Assert.Equal(1, find.OutDefault);
            Assert.Equal(new ComparisonArgument(0, -1), find.Comparison);
            Assert.Same(element, reset.DefaultArgumentType(TypeInfo.Void, [reference]));
            Assert.Same(element, find.DefaultArgumentType(TypeInfo.Void, [TypeInfo.Void, reference]));
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public void ComparisonTypeComesFromTheDeclaredInputOrSelectorArgument()
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(dir.FullName, "Comparisons.dll");
            ProducerFixture.Emit(path, """
                using SharpJs.BCL.Contracts;
                [SharpJs.Web.Chunk("comparers.js")]
                internal static class Comparers
                {
                    [Jazor(Op.Import, "instance bool Demo<T>::Find(int32, T)", ComparisonType = "T", Compare = ComparisonUse.ArrayEquality)]
                    static bool Find(object self, int index, object value, string tag) => true;

                    [Jazor(Op.Import, "generic<2> bool Demo::Select(Items<T>, Selector<T, TKey>)", ComparisonType = "TKey", Compare = ComparisonUse.Key)]
                    static bool Select(object items, object selector, string tag) => true;

                    [Jazor(Op.Import, "instance int32 Demo<T>::Hash(T)", ComparisonType = "T", Compare = ComparisonUse.Hash)]
                    static int Hash(object self, object value, string tag) => 0;

                    [Jazor(Op.Import, "instance void Demo<T>::Use(int32, System.Collections.Generic.IEqualityComparer<T>)", ComparisonType = "T", Comparer = ComparerUse.Slots)]
                    static void Use(object self, int index, object comparer, string equal, string hash) { }

                    [Jazor(Op.Import, "bool Demo<T>::Contains(T, System.Collections.Generic.IEqualityComparer<T>)",
                        ComparisonType = "T", Compare = ComparisonUse.Equality, Comparer = ComparerUse.Slots)]
                    static bool Contains(object item, object comparer, string tag, string equal) => true;

                    [Jazor(Op.Import, "Demo<T> Demo<T>::From(Items<T>, System.Collections.Generic.IEqualityComparer<T>)",
                        Context = ImportContext.Sequence, ComparisonType = "T", Compare = ComparisonUse.Key, Comparer = ComparerUse.Slots)]
                    static object From(object items, object comparer, string types, object box, string tag, string equal, string hash) => null;

                    [Jazor(Op.Import, "Demo<T> Demo<T>::Default()", FactoryType = typeof(System.Collections.Generic.EqualityComparer<>))]
                    static object Default(string types, string element) => null;

                    [Jazor(Op.Import, "Demo Demo::Create()", FactoryType = typeof(System.StringComparer))]
                    static object Create(string types) => null;
                }
                """);
            using var set = AssemblySet.Open(path);
            var entries = ProducerFixture.Read(set, set.Main).Entries;
            var element = Assert.Single(entries, e => e.ExtraArguments == new ImportArguments(Comparison: ComparisonUse.ArrayEquality));
            var key = Assert.Single(entries, e => e.ExtraArguments == new ImportArguments(Comparison: ComparisonUse.Key));
            var hash = Assert.Single(entries, e => e.ExtraArguments == new ImportArguments(Comparison: ComparisonUse.Hash));
            var slots = Assert.Single(entries, e => e.ExtraArguments == new ImportArguments(Comparer: ComparerUse.Slots));
            var contains = Assert.Single(entries, e => e.ExtraArguments ==
                new ImportArguments(Comparison: ComparisonUse.Equality, Comparer: ComparerUse.Slots));
            Assert.Equal(new ComparisonArgument(1, 0), contains.Comparison);
            Assert.Equal(1, contains.ExtraArguments.ComparerSlotCount);
            Assert.Equal(2, slots.ExtraArguments.ComparerSlotCount);
            Assert.Equal(0, key.ExtraArguments.ComparerSlotCount);
            var factories = entries.Where(e => e.ExtraArguments == new ImportArguments(ImportPayload.ResultType) && e.Comparison == null);
            Assert.Equal([typeof(EqualityComparer<>).FullName, typeof(StringComparer).FullName],
                factories.Select(e => e.ResultDefinition));
            var from = Assert.Single(entries, e => e.ExtraArguments ==
                new ImportArguments(ImportPayload.Sequence, ComparisonUse.Key, ComparerUse.Slots));
            Assert.Equal(new ComparisonArgument(1, 0), from.Comparison);
            Assert.Equal(new ComparisonArgument(0, -1), hash.Comparison);
            Assert.Equal(new ComparisonArgument(1, 0), slots.Comparison);
            Assert.Equal(new ComparisonArgument(1, -1), element.Comparison);
            Assert.True(element.ExtraArguments.MayUseArrayEquality);
            Assert.False(key.ExtraArguments.MayUseArrayEquality);
            Assert.Equal(new ComparisonArgument(1, 1), key.Comparison);
            var argument = new TypeInfo("string", TypeSource.Other);
            var selector = new TypeInfo("Selector<int32,string>", TypeSource.Other, GenericArgs: [TypeInfo.Void, argument]);
            Assert.Same(argument, element.Comparison!.Value.Resolve([TypeInfo.Void, argument], null));
            Assert.Same(argument, key.Comparison!.Value.Resolve([TypeInfo.Void, selector], null));
            Assert.Same(argument, new ComparisonArgument(-1, 1).Resolve([], selector));
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public void FieldDeclarationsUseTheSameAccessShapeAsTheVerifier()
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(dir.FullName, "Fields.dll");
            ProducerFixture.Emit(path, """
                using SharpJs.BCL.Contracts;
                [SharpJs.Web.Chunk("fields.js")]
                internal static class Fields
                {
                    [Jazor(Op.Import, "ldsfld int32 Demo::Value")]
                    [Jazor(Op.Import, "ldsflda int32 Demo::Value")]
                    static int ReadStatic() => 0;
                    [Jazor(Op.Import, "stsfld int32 Demo::Value")]
                    static void WriteStatic(int value) { }
                    [Jazor(Op.Import, "ldfld int32 Demo::Value")]
                    [Jazor(Op.Import, "ldflda int32 Demo::Value")]
                    static int Read(object receiver) => 0;
                    [Jazor(Op.Import, "stfld int32 Demo::Value")]
                    static void Write(object receiver, int value) { }
                }
                """);
            using var set = AssemblySet.Open(path);
            var entries = ProducerFixture.Read(set, set.Main).Entries;
            Assert.Equal(6, entries.Count);
            foreach (var entry in entries)
            {
                var access = Assert.IsType<FieldBindings.Access>(FieldBindings.FromSignature(entry.FullSignature));
                Assert.Equal(access.Opcode, FieldBindings.Operation(access.IsStatic, access.Write, access.Address));
                Assert.Equal(access.Write ? "Write" : "Read", entry.RuntimeExport.Replace("Static", ""));
                Assert.Equal(access.IsStatic, entry.RuntimeExport.EndsWith("Static", StringComparison.Ordinal));
            }
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public void ManifestShowsExplicitRejectWithoutGeneratingIt()
    {
        const string blocked = "void Demo.Api::Blocked()";
        const string excluded = "void Demo.Api::Excluded()";
        var dir = Directory.CreateTempSubdirectory("sharpjs-manifest-reject-");
        try
        {
            var path = Path.Combine(dir.FullName, "Api.dll");
            EmitAssembly(path, """
                namespace Demo;
                public static class Api
                {
                    public static void Blocked() { }
                    public static void Excluded() { }
                    public static void Implemented() { }
                }
                """);
            using var set = AssemblySet.Open(path);
            var formatter = new TypeNameFormatter(set);
            var diagnostics = new List<Diagnostic>();
            var bindings = new BindingTable(
            [
                new(blocked, "", "unsupported", Kind: BindingKind.Reject),
                new("void Demo.Api::Implemented()", "", "keep implementation", Kind: BindingKind.Inline, InlineTemplate: "0"),
            ]);
            var rules = new OptimizationDeclarations();
            rules.Exclusions.Add(new(excluded, set.Main.Name, "candidate removed"));
            rules.Exclusions.Add(new("void Demo.Api::Implemented()", set.Main.Name, "still excluded"));
            var files = BindingManifestGenerator.Generate(set, ["Demo.Api"], formatter, bindings, diagnostics,
                optimizations: new OptimizationIndex(rules));
            Assert.Empty(diagnostics);
            var doc = files.Single(f => f.RelativePath == "doc/ApiModule.md").Content;
            var source = files.Single(f => f.RelativePath == "module/ApiModule.cs").Content;
            Assert.Contains($"| `{JsNaming.HashName(blocked)}` | `Reject` | `{blocked}` |", doc);
            Assert.Contains("unsupported", doc);
            Assert.Contains($"| `{JsNaming.HashName(excluded)}` | `Discard` | `{excluded}` |", doc);
            Assert.Contains("candidate removed", doc);
            Assert.Contains("| `Inline` | `void Demo.Api::Implemented()` | keep implementation — 排除优化 still excluded", doc);
            Assert.DoesNotContain("Op.Discard, \"void Demo.Api::Implemented()", source);
            Assert.Contains($"// [Reject] {JsNaming.HashName(blocked)} {blocked}", source);
            Assert.DoesNotContain("[Jazor(Op.Reject", source, StringComparison.Ordinal);
            Assert.Contains($"[Jazor(Op.Discard, \"{excluded}\", TargetAssembly = \"{set.Main.Name}\")]", source);
        }
        finally
        {
            dir.Delete(recursive: true);
        }
    }

    private static void InOrder(string text, params string[] fragments)
    {
        var index = 0;
        foreach (var fragment in fragments)
        {
            var next = text.IndexOf(fragment, index, StringComparison.Ordinal);
            Assert.True(next >= 0, $"Missing or misplaced: {fragment}\n{text}");
            index = next + fragment.Length;
        }
    }

    [Fact]
    public void ManifestIncludesOnlyInheritedSlotsWithClosedDeclaringTypes()
    {
        const string source = """
            namespace Demo;
            public interface ITag<T> { void Mark(T value); }
            public class Root<X> : ITag<X>
            {
                protected Root() { }
                public static X[] Values;
                protected X Field;
                internal X Hidden;
                private protected X Restricted;
                public virtual X Read(X value) => value;
                public virtual int Read(int i) => i;
                public virtual Root<X> Clone() => this;
                public virtual V Convert<V>(V value, X data) => value;
                public virtual int Size { get; set; }
                public virtual bool Check() => false;
                void ITag<X>.Mark(X value) { }
            }
            public class Middle<Y> : Root<Y[]>
            {
                public override Y[] Read(Y[] value) => value;
                public new virtual bool Check() => true;
            }
            public class End : Middle<byte>
            {
                public override End Clone() => this;
                public override R Convert<R>(R value, byte[] data) => value;
                public override int Size { get; set; }
                public override bool Check() => true;
            }
            """;
        var dir = Directory.CreateTempSubdirectory("sharpjs-parents-");
        try
        {
            var path = Path.Combine(dir.FullName, "Api.dll");
            EmitAssembly(path, source);
            using var set = AssemblySet.Open(path, [TestRuntime.Directory]);
            var formatter = new TypeNameFormatter(set);
            var diagnostics = new List<Diagnostic>();
            var bindings = BindingScanner.LoadBuiltIns(set, diagnostics);
            var own = BindingManifestGenerator.Generate(set, ["Demo.End"], formatter, bindings, diagnostics);
            var all = BindingManifestGenerator.Generate(set, ["Demo.End"], formatter, bindings, diagnostics, includeInherited: true);
            Assert.Empty(diagnostics);
            Assert.DoesNotContain("继承自", own.Single(f => f.RelativePath == "doc/EndModule.md").Content);
            var doc = all.Single(f => f.RelativePath == "doc/EndModule.md").Content;
            var cs = all.Single(f => f.RelativePath == "module/EndModule.cs").Content;
            Assert.Contains("- `Demo.ITag<uint8[]>`", doc);
            Assert.Contains("继承自 `Demo.Root<uint8[]>`", doc);
            Assert.Contains("// 继承自 Demo.Root<uint8[]>", cs);
            Assert.Contains("extern byte[][] ", cs);
            Assert.Contains("// [Compile] " + JsNaming.HashName("instance string System.Object::ToString()"), cs);
            foreach (var output in new[] { doc, cs })
            {
                Assert.Contains("instance bool Demo.Root<uint8[]>::Check()", output);
                Assert.Contains("instance bool Demo.End::Check()", output);
                Assert.Contains("instance uint8[] Demo.Middle<uint8>::Read(uint8[])", output);
                Assert.Contains("instance int32 Demo.Root<uint8[]>::Read(int32)", output);
                Assert.Contains("ldsfld uint8[][] Demo.Root<uint8[]>::Values", output);
                Assert.Contains("ldfld uint8[] Demo.Root<uint8[]>::Field", output);
                Assert.DoesNotContain("Demo.Root<uint8[]>::Read(uint8[])", output);
                Assert.DoesNotContain("Demo.Middle<uint8>::Check", output);
                Assert.DoesNotContain("Demo.Root<uint8[]>::Clone", output);
                Assert.DoesNotContain("Demo.Root<uint8[]>::Convert", output);
                Assert.DoesNotContain("Demo.Root<uint8[]>::get_Size", output);
                Assert.DoesNotContain("Demo.Root<uint8[]>::set_Size", output);
                Assert.DoesNotContain("Demo.Root<uint8[]>::.ctor", output);
                Assert.DoesNotContain("::Hidden", output);
                Assert.DoesNotContain("::Restricted", output);
                Assert.DoesNotContain(".Mark(", output);
            }
        }
        finally
        {
            dir.Delete(recursive: true);
        }
    }
}
