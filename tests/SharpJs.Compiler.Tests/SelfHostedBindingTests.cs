using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class SelfHostedBindingTests
{
    [Fact]
    public void Compile_SelfHostedCoreBindings_EmitsModuleFilesWithAliasInlineAndInlinedPrimitives()
    {
        using var fixture = new MetadataFixture();
        var path = fixture.WriteAssembly("CoreBindUser", b =>
        {
            var mathRef = b.AddTypeRef(b.CoreLib, "System", "Math");
            var absRef = b.AddMemberRef(mathRef, "Abs", b.MethodSig(false, 0, r => r.Type().Int32(), p => p.Int32()));
            var sqrtRef = b.AddMemberRef(mathRef, "Sqrt", b.MethodSig(false, 0, r => r.Type().Double(), p => p.Double()));
            var scaleBRef = b.AddMemberRef(mathRef, "ScaleB", b.MethodSig(false, 0, r => r.Type().Double(), p => p.Double(), p => p.Int32()));
            var strRef = b.AddTypeRef(b.CoreLib, "System", "String");
            var emptyRef = b.AddMemberRef(strRef, "IsNullOrEmpty", b.MethodSig(false, 0, r => r.Type().Boolean(), p => p.String()));
            var neqRef = b.AddMemberRef(strRef, "op_Inequality", b.MethodSig(false, 0, r => r.Type().Boolean(), p => p.String(), p => p.String()));

            b.AddStaticClass("", "UserMod",
            [
                new("Check", b.MethodSig(false, 0, r => r.Type().Double(), p => p.Int32(), p => p.String(), p => p.String(), p => p.Double()), Body: enc =>
                {
                    enc.OpCode(ILOpCode.Ldarg_1);
                    enc.OpCode(ILOpCode.Call);
                    enc.Token(emptyRef);
                    enc.OpCode(ILOpCode.Pop);
                    enc.OpCode(ILOpCode.Ldarg_1);
                    enc.OpCode(ILOpCode.Ldarg_2);
                    enc.OpCode(ILOpCode.Call);
                    enc.Token(neqRef);
                    enc.OpCode(ILOpCode.Pop);
                    enc.OpCode(ILOpCode.Ldarg_0);
                    enc.OpCode(ILOpCode.Call);
                    enc.Token(absRef);
                    enc.OpCode(ILOpCode.Pop);
                    enc.OpCode(ILOpCode.Ldarg_3);
                    enc.OpCode(ILOpCode.Call);
                    enc.Token(sqrtRef);
                    enc.OpCode(ILOpCode.Ldarg_0);
                    enc.OpCode(ILOpCode.Call);
                    enc.Token(scaleBRef);
                    enc.OpCode(ILOpCode.Ret);
                }),
            ], modulePath: "user.js");
        });

        using var set = AssemblySet.Open(path, [Path.GetDirectoryName(path)!, AssemblySet.FrameworkDirectory]);
        var result = SharpJsCompiler.Compile(set);

        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.DoesNotContain(result.Reachability.Methods, static m => m.Assembly.Name == "System.Private.CoreLib");

        var userJs = Assert.Single(result.Files, static f => f.RelativePath == "user.js").Content;
        Assert.Contains("./bindings.mjs", userJs, StringComparison.Ordinal);
        // Op.Alias and Op.Inline expand directly at call site with zero wrapper overhead.
        Assert.Contains("Math.sqrt(", userJs, StringComparison.Ordinal);
        Assert.Contains("Math.pow(2,", userJs, StringComparison.Ordinal);

        var absExport = JsNaming.HashName("int32 System.Math::Abs(int32)");
        Assert.Matches("^_[0-9a-f]{16}$", absExport);
        var bindingsJs = Assert.Single(result.Files, static f => f.RelativePath == "bindings.mjs").Content;
        Assert.DoesNotContain("$bind_", bindingsJs, StringComparison.Ordinal);
        Assert.Contains($"export function {absExport}(", bindingsJs, StringComparison.Ordinal);
        Assert.Contains($"export function {JsNaming.HashName("bool System.String::IsNullOrEmpty(string)")}(", bindingsJs, StringComparison.Ordinal);
        Assert.Contains($"export function {JsNaming.HashName("bool System.String::op_Inequality(string, string)")}(", bindingsJs, StringComparison.Ordinal);
        Assert.Contains(" * int32 System.Math::Abs(int32)\n", bindingsJs, StringComparison.Ordinal);
        Assert.Contains($" * Source: `SharpJs.Bindings.Core::SharpJs.Bindings.Core.MathModule.{absExport}`\n", bindingsJs, StringComparison.Ordinal);
        Assert.Contains(" * @param {number} x\n", bindingsJs, StringComparison.Ordinal);
        Assert.Contains(" * @returns {number}\n", bindingsJs, StringComparison.Ordinal);
        // Private [ESInline] / SharpJs.Web primitives inline directly inside bindings.mjs without importing String_Length/String_Eq.
        Assert.DoesNotContain("String_Length", bindingsJs, StringComparison.Ordinal);
        Assert.DoesNotContain("String_Eq", bindingsJs, StringComparison.Ordinal);
        Assert.Contains(".length | 0", bindingsJs, StringComparison.Ordinal);
        Assert.Contains("from \"./runtime.mjs\"", bindingsJs, StringComparison.Ordinal);
    }

    // A self-hosted binding may answer ldsflda (GuidModule answers the address of Guid.Empty).
    // The bound call then carries no operands and yields a managed reference, which the ILAst
    // translation must accept from a bound call just as it does from a runtime operation.
    [Fact]
    public void Compile_StaticFieldAddressFromSelfHostedBinding_CompilesThroughTheStructuredPipeline()
    {
        const string address = "ldsflda System.Guid System.Guid::Empty";
        using var fixture = new MetadataFixture();
        var path = fixture.WriteAssembly("GuidAddressUser", b =>
        {
            var guidRef = b.AddTypeRef(b.CoreLib, "System", "Guid");
            // Field signature (ECMA-335 II.23.2.4): FIELD 0x06 followed by the field's type.
            var fieldBlob = new BlobBuilder();
            new BlobEncoder(fieldBlob).FieldSignature().Type(guidRef, false);
            var empty = b.AddMemberRef(guidRef, "Empty", b.Metadata.GetOrAddBlob(fieldBlob));
            var toString = b.AddMemberRef(guidRef, "ToString", b.MethodSig(true, 0, r => r.Type().String()));
            b.AddStaticClass("", "UserMod",
            [
                new("Text", b.MethodSig(false, 0, r => r.Type().String()), Body: enc =>
                {
                    enc.OpCode(ILOpCode.Ldsflda);
                    enc.Token(empty);
                    enc.OpCode(ILOpCode.Call);
                    enc.Token(toString);
                    enc.OpCode(ILOpCode.Ret);
                }),
            ], modulePath: "user.js");
        });

        using var set = AssemblySet.Open(path, [Path.GetDirectoryName(path)!, AssemblySet.FrameworkDirectory]);
        var result = SharpJsCompiler.Compile(set);

        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Contains("from \"./bindings.mjs\"", Assert.Single(result.Files, f => f.RelativePath == "user.js").Content, StringComparison.Ordinal);
        Assert.Contains(JsNaming.HashName(address), Assert.Single(result.Files, f => f.RelativePath == "bindings.mjs").Content, StringComparison.Ordinal);
    }

    [Fact]
    public void Compile_ExternalBindingAssembly_BindsUnmappedApiAndRegistersRuntimeType()
    {
        using var fixture = new MetadataFixture();
        var bindingPath = fixture.WriteAssembly("CustomBind", b =>
        {
            var jazorAttrRef = b.AddTypeRef(b.CoreLib, "SharpJs.Bindings", "JazorAttribute");
            var jazorAttrCtor = b.AddMemberRef(jazorAttrRef, ".ctor", b.VoidMethodSig(true, 0, p => p.Int32(), p => p.String()));

            var hostType = b.AddStaticClass("Custom", "ConsolePolyfill",
            [
                new("WriteLine", b.VoidMethodSig(false, 0, p => p.String()), Body: AssemblyBuilder.RetBody),
            ], addModuleAttr: false);

            var bindBlob = new BlobBuilder();
            bindBlob.WriteUInt16(0x0001);
            bindBlob.WriteInt32(3); // Op.Import
            bindBlob.WriteSerializedString("void System.Console::WriteLine(string)");
            b.Metadata.AddCustomAttribute(MetadataTokens.MethodDefinitionHandle(1), jazorAttrCtor, b.Metadata.GetOrAddBlob(bindBlob));

            var typeBlob = new BlobBuilder();
            typeBlob.WriteUInt16(0x0001);
            typeBlob.WriteInt32(1); // Op.Allowed
            typeBlob.WriteSerializedString("Custom.FakeRuntime");
            b.Metadata.AddCustomAttribute(hostType, jazorAttrCtor, b.Metadata.GetOrAddBlob(typeBlob));
        });

        var appPath = fixture.WriteAssembly("CustomBindApp", b =>
        {
            var consoleRef = b.AddTypeRef(b.CoreLib, "System", "Console");
            var writeLine = b.AddMemberRef(consoleRef, "WriteLine", b.VoidMethodSig(false, 0, p => p.String()));
            b.AddStaticClass("", "LogMod",
            [
                new("Say", b.VoidMethodSig(false, 0, p => p.String()), Body: enc =>
                {
                    enc.OpCode(ILOpCode.Ldarg_0);
                    enc.OpCode(ILOpCode.Call);
                    enc.Token(writeLine);
                    enc.OpCode(ILOpCode.Ret);
                }),
            ], modulePath: "log.js");
        });

        using var set = AssemblySet.Open(appPath, [Path.GetDirectoryName(appPath)!]);
        var scanDiagnostics = new List<Diagnostic>();
        var scannedTable = BindingScanner.LoadAndScan(set, BindingTable.Default, new TypeNameFormatter(set), scanDiagnostics, [bindingPath], includeCoreBindings: true);
        Assert.Contains("Custom.FakeRuntime", scannedTable.ExtraRuntimeTypes);

        using var compileSet = AssemblySet.Open(appPath, [Path.GetDirectoryName(appPath)!]);
        var result = SharpJsCompiler.Compile(compileSet, extraBindingAssemblyPaths: [bindingPath]);

        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var expectedWriteLineExport = JsNaming.HashName("void System.Console::WriteLine(string)");
        Assert.Contains(result.Files, f =>
            f.RelativePath == "bindings.mjs" &&
            f.Content.Contains($"export function {expectedWriteLineExport}(", StringComparison.Ordinal) &&
            f.Content.Contains("Source: `CustomBind::Custom.ConsolePolyfill.WriteLine`", StringComparison.Ordinal));
        Assert.Contains(result.Reachability.BoundReferences, static r => r.FullSignature == "void System.Console::WriteLine(string)" && r.Binding.SelfHosted is not null);
        Assert.Contains(result.Files, static f => f.RelativePath == "log.js" && f.Content.Contains("./bindings.mjs", StringComparison.Ordinal));
    }

    [Fact]
    public void Compile_DiscardBinding_ReportsSJS0009WithFidelityNote()
    {
        using var fixture = new MetadataFixture();
        var appPath = fixture.WriteAssembly("DiscardUser", b =>
        {
            var consoleRef = b.AddTypeRef(b.CoreLib, "System", "Console");
            var writeLine = b.AddMemberRef(consoleRef, "WriteLine", b.VoidMethodSig(false, 0, p => p.String()));
            b.AddStaticClass("", "LogMod",
            [
                new("Say", b.VoidMethodSig(false, 0, p => p.String()), Body: enc =>
                {
                    enc.OpCode(ILOpCode.Ldarg_0);
                    enc.OpCode(ILOpCode.Call);
                    enc.Token(writeLine);
                    enc.OpCode(ILOpCode.Ret);
                }),
            ], modulePath: "log.js");
        });

        var table = new BindingTable(
        [
            new BindingEntry(
                "void System.Console::WriteLine(string)",
                string.Empty,
                string.Empty,
                "Disabled by policy",
                Status: BindingStatus.Refused,
                Kind: BindingKind.Discard),
        ]);

        using var set = AssemblySet.Open(appPath, [Path.GetDirectoryName(appPath)!]);
        var result = SharpJsCompiler.Compile(set, bindings: table);

        Assert.False(result.Success);
        Assert.Contains(result.Diagnostics, static d => d.Id == DiagnosticIds.UnmappedApi && d.Message.Contains("Disabled by policy", StringComparison.Ordinal));
    }

    [Fact]
    public void Compile_LegacyESImportOnConsumerCannotInjectAnImport()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("EsImportMod", b =>
        {
            var importAttrRef = b.AddTypeRef(b.CoreLib, "SharpJs.Web", "ESImportAttribute");
            var importCtor = b.AddMemberRef(importAttrRef, ".ctor", b.VoidMethodSig(true, 0, p => p.String(), p => p.String()));

            var blob = new BlobBuilder();
            blob.WriteUInt16(0x0001);
            blob.WriteSerializedString("./native-math.js");
            blob.WriteSerializedString("triple");

            b.AddStaticClass("", "Host",
            [
                new("NativeTriple", b.MethodSig(false, 0, r => r.Type().Int32(), p => p.Int32()), Attributes: MethodAttributes.Private | MethodAttributes.Static, Body: null),
                new("Run", b.MethodSig(false, 0, r => r.Type().Int32(), p => p.Int32()), Body: enc =>
                {
                    enc.OpCode(ILOpCode.Ldarg_0);
                    enc.OpCode(ILOpCode.Call);
                    enc.Token(MetadataTokens.MethodDefinitionHandle(1));
                    enc.OpCode(ILOpCode.Ret);
                }),
            ], modulePath: "host.js");
            b.Metadata.AddCustomAttribute(MetadataTokens.MethodDefinitionHandle(1), importCtor, b.Metadata.GetOrAddBlob(blob));
        });

        var result = SharpJsCompiler.Compile(set);

        Assert.False(result.Success);
        Assert.Contains(result.Diagnostics, d => d.Id == DiagnosticIds.UnmappedApi && d.Message.Contains("NativeTriple", StringComparison.Ordinal));
        Assert.Empty(result.Files);
    }

    [Fact]
    public void DecimalBindingsMatchFrameworkSignaturesAndGeneratedExports()
    {
        using var set = AssemblySet.Open(Path.Combine(AssemblySet.FrameworkDirectory, "System.Private.CoreLib.dll"));
        var formatter = new TypeNameFormatter(set);
        var diagnostics = new List<Diagnostic>();
        var bindings = BindingScanner.LoadAndScan(set, BindingTable.Default, formatter, diagnostics);
        var files = BindingManifestGenerator.Generate(set, ["System.Decimal"], formatter, bindings, diagnostics);
        Assert.Empty(diagnostics);
        var scaffold = Assert.Single(files, f => f.RelativePath == "module/DecimalModule.cs").Content;
        var entries = bindings.Entries.Where(e => e.SelfHosted?.SourceName.Contains(".DecimalModule.", StringComparison.Ordinal) == true).ToArray();
        Assert.Equal(29, entries.Length);
        foreach (var entry in entries)
        {
            var name = JsNaming.HashName(entry.FullSignature);
            Assert.Equal(name, entry.RuntimeExport);
            Assert.EndsWith("." + name, entry.SelfHosted!.SourceName);
            Assert.Contains($"// [Import] {name} {entry.FullSignature}\n", scaffold);
        }
    }

    [Fact]
    public void ManifestAndBindingTableAgreeOnEmptyStringReadOnly()
    {
        const string signature = "ldsfld string System.String::Empty";
        var coreLib = Path.Combine(AssemblySet.FrameworkDirectory, "System.Private.CoreLib.dll");
        using var set = AssemblySet.Open(coreLib, [AssemblySet.FrameworkDirectory]);
        var formatter = new TypeNameFormatter(set);
        var diagnostics = new List<Diagnostic>();
        var scaffold = BindingManifestGenerator.Generate(set, ["System.String"], formatter, BindingTable.Default, diagnostics);
        var source = Assert.Single(scaffold, f => f.RelativePath == "module/StringModule.cs").Content;
        Assert.Contains($"[Jazor(Op.Discard, \"{signature}\")]\n    public static extern string {JsNaming.HashName(signature)}();", source);

        var bindings = BindingScanner.LoadAndScan(set, BindingTable.Default, formatter, diagnostics, includeCoreBindings: true);
        var manifest = BindingManifestGenerator.Generate(set, ["System.String"], formatter, bindings, diagnostics);
        Assert.Empty(diagnostics);
        Assert.Contains($"// [Inline] {JsNaming.HashName(signature)} {signature}",
            Assert.Single(manifest, f => f.RelativePath == "module/StringModule.cs").Content);
        Assert.True(bindings.TryGet(signature, out var entry));
        Assert.Equal("Strings.Empty", entry.DifferentialCase);
        Assert.False(bindings.TryGet("stsfld string System.String::Empty", out _));
        Assert.False(bindings.TryGet("ldsflda string System.String::Empty", out _));
        Assert.False(bindings.TryGet("ldfld string System.String::Empty", out _));
    }

    [Fact]
    public void BindingManifestGenerator_EmitsHashNamedManifestAndDiscardScaffold()
    {
        var coreLib = Path.Combine(AssemblySet.FrameworkDirectory, "System.Private.CoreLib.dll");
        using var set = AssemblySet.Open(coreLib, [AssemblySet.FrameworkDirectory]);
        var formatter = new TypeNameFormatter(set);
        var diagnostics = new List<Diagnostic>();
        var bindings = BindingScanner.LoadAndScan(set, BindingTable.Default, formatter, diagnostics, includeCoreBindings: true);

        var run1 = BindingManifestGenerator.Generate(set, ["System.Math", "System.Collections.Generic.List`1"], formatter, bindings, diagnostics);
        var run2 = BindingManifestGenerator.Generate(set, ["System.Collections.Generic.List`1", "System.Math"], formatter, bindings, diagnostics);

        Assert.Empty(diagnostics);
        Assert.Equal(5, run1.Length);
        Assert.Equal(run1, run2);

        var mathMd = Assert.Single(run1, static f => f.RelativePath == "doc/MathModule.md").Content;
        var mathCs = Assert.Single(run1, static f => f.RelativePath == "module/MathModule.cs").Content;
        var listMd = Assert.Single(run1, static f => f.RelativePath == "doc/ListT1Module.md").Content;
        var listCs = Assert.Single(run1, static f => f.RelativePath == "module/ListT1Module.cs").Content;

        Assert.Contains($"| `{JsNaming.HashName("int32 System.Math::Max(int32, int32)")}` | `Import` | `int32 System.Math::Max(int32, int32)` |", mathMd, StringComparison.Ordinal);
        Assert.Contains($"| `{JsNaming.HashName("float64 System.Math::Sqrt(float64)")}` | `Alias` | `float64 System.Math::Sqrt(float64)` |", mathMd, StringComparison.Ordinal);
        Assert.Contains($"| `{JsNaming.HashName("float64 System.Math::Acos(float64)")}` | `Alias` | `float64 System.Math::Acos(float64)` |", mathMd, StringComparison.Ordinal);
        Assert.Contains($"| `{JsNaming.HashName("float64 System.Math::Acosh(float64)")}` | `Discard` | `float64 System.Math::Acosh(float64)` |", mathMd, StringComparison.Ordinal);
        Assert.Contains($"// [Import] {JsNaming.HashName("int32 System.Math::Max(int32, int32)")} int32 System.Math::Max(int32, int32)", mathCs, StringComparison.Ordinal);
        Assert.Contains($"[Jazor(Op.Discard, \"float64 System.Math::Acosh(float64)\")]\n    public static extern double {JsNaming.HashName("float64 System.Math::Acosh(float64)")}(", mathCs, StringComparison.Ordinal);

        Assert.Contains("internal static class ListT1Module<T>", listCs, StringComparison.Ordinal);
        Assert.Contains("instance void System.Collections.Generic.List<T>::Add(T)", listMd, StringComparison.Ordinal);
    }

    [Fact]
    public void GenericTemplatesKeepArrayRanksAndRequireExplicitByRefAndPointerModifiers()
    {
        var table = new BindingTable([
            new BindingEntry("generic<1> T[] Api::Wrap(T)", "wrap", "", "generic"),
            new BindingEntry("instance void Box<T>::Write(T[]&)", "write", "", "byref"),
        ]);
        Assert.True(table.TryGet("generic<1> int32[,][] Api::Wrap(int32[,])", out _));
        Assert.True(table.TryGet("instance void Box<int32[]>::Write(int32[][]&)", out _));
        Assert.False(table.TryGet("instance void Box<int32[]>::Write(int32[]&)", out _));
        Assert.False(table.TryGet("instance void Box<int32[]>::Write(int32[][])", out _));
        Assert.False(table.TryGet("generic<1> int32[][] Api::Wrap(int32[,])", out _));
        Assert.False(table.TryGet("generic<1> int32&[] Api::Wrap(int32&)", out _));
        Assert.False(table.TryGet("generic<1> int32*[] Api::Wrap(int32*)", out _));
    }

    [Fact]
    public void BindingTable_GenericTemplateMatching_HandlesArbitraryTypesOverloadsSpecificityAndCtors()
    {
        var table = new BindingTable(
        [
            new BindingEntry("instance void Custom.Box<TItem>::.ctor(TItem)", "Box_New", "", "Open generic ctor", "Test.Box"),
            new BindingEntry("instance void Custom.Box<TItem>::Set(TItem)", "Box_OpenSet", "", "Open generic setter", "Test.Box"),
            new BindingEntry("instance void Custom.Box<string>::Set(string)", "Box_StringSet", "", "Closed specialization", "Test.Box"),
            new BindingEntry("instance void Custom.Pair<TFirst, TSecond>::Put(TFirst, int32)", "Pair_PutInt", "", "More concrete open template", "Test.Pair"),
            new BindingEntry("instance void Custom.Pair<TFirst, TSecond>::Put(TFirst, TSecond)", "Pair_PutAny", "", "General open template", "Test.Pair"),
            new BindingEntry("generic<2> Custom.Map<TOut> Custom.Mapper::Convert(Custom.Box<TIn>, System.Func<TIn, TOut>)", "Mapper_Convert", "", "Generic method template", "Test.Mapper"),
        ]);

        // Zero hardcoded type names: arbitrary Box<TItem> matches closed instantiations and auto-registers ctor type interception.
        Assert.True(table.TryGet("instance void Custom.Box<int32>::.ctor(int32)", out var boxCtor));
        Assert.Equal("Box_New", boxCtor.RuntimeExport);
        Assert.True(table.IsRuntimeInterceptedType("Custom.Box<int32>"));
        Assert.True(table.IsRuntimeInterceptedType("Custom.Box`1"));

        // Exact closed specialization wins over open template; mismatched argument types do NOT match.
        Assert.True(table.TryGet("instance void Custom.Box<string>::Set(string)", out var strSet));
        Assert.Equal("Box_StringSet", strSet.RuntimeExport);
        Assert.True(table.TryGet("instance void Custom.Box<int32>::Set(int32)", out var intSet));
        Assert.Equal("Box_OpenSet", intSet.RuntimeExport);
        Assert.False(table.TryGet("instance void Custom.Box<int32>::Set(string)", out _));

        // Specificity: Pair<TFirst, int32> beats Pair<TFirst, TSecond> when second arg is int32.
        Assert.True(table.TryGet("instance void Custom.Pair<string, int32>::Put(string, int32)", out var pairInt));
        Assert.Equal("Pair_PutInt", pairInt.RuntimeExport);
        Assert.True(table.TryGet("instance void Custom.Pair<string, float64>::Put(string, float64)", out var pairAny));
        Assert.Equal("Pair_PutAny", pairAny.RuntimeExport);

        // Generic method with arbitrary metadata parameter names (TIn, TOut) matches consistently across return and params.
        Assert.True(table.TryGet("generic<2> Custom.Map<string> Custom.Mapper::Convert(Custom.Box<int32>, System.Func<int32, string>)", out var conv));
        Assert.Equal("Mapper_Convert", conv.RuntimeExport);
        Assert.False(table.TryGet("generic<2> Custom.Map<string> Custom.Mapper::Convert(Custom.Box<int32>, System.Func<float64, string>)", out _));

        // Same-arity overload safety on core Dictionary<K, V> binding loaded from SharpJs.Bindings.Core.
        var corePath = BindingScanner.FindCoreBindingsPath();
        Assert.NotNull(corePath);
        using var coreSet = AssemblySet.Open(corePath);
        var (coreEntries, _) = BindingScanner.ScanAssembly(coreSet.Main, new TypeNameFormatter(coreSet));
        var coreTable = BindingTable.Default.Merge(coreEntries);
        Assert.True(coreTable.TryGet("instance void System.Collections.Generic.Dictionary<string, int32>::.ctor(System.Collections.Generic.IEqualityComparer<string>)", out var dictCmp));
        Assert.Equal(JsNaming.HashName("instance void System.Collections.Generic.Dictionary<K, V>::.ctor(System.Collections.Generic.IEqualityComparer<K>)"), dictCmp.RuntimeExport);
        Assert.False(coreTable.TryGet("instance void System.Collections.Generic.Dictionary<string, int32>::.ctor(int32)", out _));

        // Nested generics + byref parameter (V&) match cleanly.
        Assert.True(coreTable.TryGet("instance bool System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<int32>>::TryGetValue(string, System.Collections.Generic.List<int32>&)", out var tryGet));
        Assert.Equal(JsNaming.HashName("instance bool System.Collections.Generic.Dictionary<K, V>::TryGetValue(K, V&)"), tryGet.RuntimeExport);
    }

    [Fact]
    public void Compile_ExternalGenericModuleBinding_WorksWithoutHardcodedCompilerTypeList()
    {
        using var fixture = new MetadataFixture();
        var bindingPath = fixture.WriteAssembly("SortedSetBind", b =>
        {
            var jazorAttrRef = b.AddTypeRef(b.CoreLib, "SharpJs.Bindings", "JazorAttribute");
            var jazorAttrCtor = b.AddMemberRef(jazorAttrRef, ".ctor", b.VoidMethodSig(true, 0, p => p.Int32(), p => p.String(), p => p.String()));

            b.AddStaticClass("Custom", "SortedSetT1Module",
            [
                new("_new", b.VoidMethodSig(false, 0), Attributes: MethodAttributes.Public | MethodAttributes.Static, Body: null),
                new("_add", b.MethodSig(false, 0, r => r.Type().Boolean(), p => p.Object(), p => p.Object()), Attributes: MethodAttributes.Public | MethodAttributes.Static, Body: null),
            ], addModuleAttr: false);

            var ctorBlob = new BlobBuilder();
            ctorBlob.WriteUInt16(0x0001);
            ctorBlob.WriteInt32(4); // Op.Inline
            ctorBlob.WriteSerializedString("instance void System.Collections.Generic.SortedSet<TItem>::.ctor()");
            ctorBlob.WriteSerializedString("new Set()");
            b.Metadata.AddCustomAttribute(MetadataTokens.MethodDefinitionHandle(1), jazorAttrCtor, b.Metadata.GetOrAddBlob(ctorBlob));

            var addBlob = new BlobBuilder();
            addBlob.WriteUInt16(0x0001);
            addBlob.WriteInt32(4); // Op.Inline
            addBlob.WriteSerializedString("instance bool System.Collections.Generic.SortedSet<TItem>::Add(TItem)");
            addBlob.WriteSerializedString("((__arg1).add(__arg2), true)");
            b.Metadata.AddCustomAttribute(MetadataTokens.MethodDefinitionHandle(2), jazorAttrCtor, b.Metadata.GetOrAddBlob(addBlob));
        });

        var appPath = fixture.WriteAssembly("SortedSetUser", b =>
        {
            var colAsm = b.Metadata.AddAssemblyReference(b.Metadata.GetOrAddString("System.Collections"), new Version(11, 0, 0, 0), default, default, 0, default);
            var ssRef = b.AddTypeRef(colAsm, "System.Collections.Generic", "SortedSet`1");
            var ssIntSpec = b.AddTypeSpec(t => t.GenericInstantiation(ssRef, 1, isValueType: false).AddArgument().Int32());

            var ctorSig = b.VoidMethodSig(true, 0);
            var ctorRef = b.AddMemberRef(ssIntSpec, ".ctor", ctorSig);
            var addSig = b.MethodSig(true, 0, r => r.Type().Boolean(), p => p.Int32());
            var addRef = b.AddMemberRef(ssIntSpec, "Add", addSig);

            b.AddStaticClass("", "AppMod",
            [
                new("Run", b.MethodSig(false, 0, r => r.Type().Boolean()), Body: enc =>
                {
                    enc.OpCode(ILOpCode.Newobj);
                    enc.Token(ctorRef);
                    enc.OpCode(ILOpCode.Ldc_i4_5);
                    enc.OpCode(ILOpCode.Callvirt);
                    enc.Token(addRef);
                    enc.OpCode(ILOpCode.Ret);
                }),
            ], modulePath: "app.js");
        });

        using var set = AssemblySet.Open(appPath, [Path.GetDirectoryName(appPath)!, AssemblySet.FrameworkDirectory]);
        var result = SharpJsCompiler.Compile(set, extraBindingAssemblyPaths: [bindingPath]);

        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.DoesNotContain(result.Files, static f => f.RelativePath == "types.mjs");
        var appJs = Assert.Single(result.Files, static f => f.RelativePath == "app.js").Content;
        Assert.Contains("new Set", appJs, StringComparison.Ordinal);
        Assert.Contains(".add(", appJs, StringComparison.Ordinal);
    }

    [Fact]
    public void Compile_NumberConversions_UseSignedAndUnsignedBigIntNarrowing()
    {
        using var fixture = new MetadataFixture();
        var webPath = BindingScanner.FindCoreWebPath();
        Assert.NotNull(webPath);
        var appPath = fixture.WriteAssembly("NumberConversionUser", b =>
        {
            var webAssembly = b.Metadata.AddAssemblyReference(b.Metadata.GetOrAddString("SharpJs.Web"),
                new Version(1, 0, 0, 0), default, default, 0, default);
            var number = b.AddTypeRef(webAssembly, "SharpJs.Web", "Number");
            var toSigned = b.AddMemberRef(number, "op_Explicit", b.MethodSig(false, 0,
                result => result.Type().Int64(), parameter => parameter.Type(number, isValueType: true)));
            var toUnsigned = b.AddMemberRef(number, "op_Explicit", b.MethodSig(false, 0,
                result => result.Type().UInt64(), parameter => parameter.Type(number, isValueType: true)));
            b.AddStaticClass("", "NumberMod",
            [
                new("ToSigned", b.MethodSig(false, 0, result => result.Type().Int64(),
                    parameter => parameter.Type(number, isValueType: true)), Body: enc =>
                {
                    enc.OpCode(ILOpCode.Ldarg_0);
                    enc.OpCode(ILOpCode.Call);
                    enc.Token(toSigned);
                    enc.OpCode(ILOpCode.Ret);
                }),
                new("ToUnsigned", b.MethodSig(false, 0, result => result.Type().UInt64(),
                    parameter => parameter.Type(number, isValueType: true)), Body: enc =>
                {
                    enc.OpCode(ILOpCode.Ldarg_0);
                    enc.OpCode(ILOpCode.Call);
                    enc.Token(toUnsigned);
                    enc.OpCode(ILOpCode.Ret);
                }),
            ], modulePath: "number-conversions.js");
        });

        using var set = AssemblySet.Open(appPath,
            [Path.GetDirectoryName(appPath)!, Path.GetDirectoryName(webPath)!, AssemblySet.FrameworkDirectory]);
        var result = SharpJsCompiler.Compile(set);

        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var javascript = Assert.Single(result.Files, static file => file.RelativePath == "number-conversions.js").Content;
        Assert.Contains("BigInt.asIntN(64, BigInt(", javascript, StringComparison.Ordinal);
        Assert.Contains("BigInt.asUintN(64, BigInt(", javascript, StringComparison.Ordinal);
    }

    [Fact]
    public void Compile_SharpJsWebHostProjections_InlineConstructorsPropertiesAndGlobalsWithoutTypesJs()
    {
        using var fixture = new MetadataFixture();
        var webPath = BindingScanner.FindCoreWebPath();
        Assert.NotNull(webPath);

        var appPath = fixture.WriteAssembly("WebHostUser", b =>
        {
            var webAsm = b.Metadata.AddAssemblyReference(b.Metadata.GetOrAddString("SharpJs.Web"), new Version(1, 0, 0, 0), default, default, 0, default);
            var mapRef = b.AddTypeRef(webAsm, "SharpJs.Web", "Map`2");
            var mapSpec = b.AddTypeSpec(t =>
            {
                var g = t.GenericInstantiation(mapRef, 2, isValueType: false);
                g.AddArgument().String();
                g.AddArgument().Int32();
            });
            var mapCtor = b.AddMemberRef(mapSpec, ".ctor", b.VoidMethodSig(true, 0));
            var mapSet = b.AddMemberRef(mapSpec, "Set", b.MethodSig(true, 0, r =>
            {
                var g = r.Type().GenericInstantiation(mapRef, 2, isValueType: false);
                g.AddArgument().GenericTypeParameter(0);
                g.AddArgument().GenericTypeParameter(1);
            }, p => p.GenericTypeParameter(0), p => p.GenericTypeParameter(1)));
            var number = b.AddTypeRef(webAsm, "SharpJs.Web", "Number");
            var mapSize = b.AddMemberRef(mapSpec, "get_Size", b.MethodSig(true, 0, r => r.Type().Type(number, true)));
            var regexRef = b.AddTypeRef(webAsm, "SharpJs.Web", "RegExp");
            var regexCtor = b.AddMemberRef(regexRef, ".ctor", b.VoidMethodSig(true, 0, p => p.String(), p => p.String()));
            var regexTest = b.AddMemberRef(regexRef, "Test", b.MethodSig(true, 0, r => r.Type().Boolean(), p => p.String()));
            var jsonRef = b.AddTypeRef(webAsm, "SharpJs.Web", "JSON");
            var jsonStr = b.AddMemberRef(jsonRef, "Stringify", b.MethodSig(false, 0, r => r.Type().String(), p => p.Object()));
            var consoleRef = b.AddTypeRef(webAsm, "SharpJs.Web", "Console");
            var consoleLog = b.AddMemberRef(consoleRef, "Log", b.VoidMethodSig(false, 0, p => p.Object()));
            var dateRef = b.AddTypeRef(webAsm, "SharpJs.Web", "Date");
            var dateCtor = b.AddMemberRef(dateRef, ".ctor", b.VoidMethodSig(true, 0, p => p.Type(number, true)));
            var toNumber = b.AddMemberRef(number, "op_Implicit", b.MethodSig(false, 0, r => r.Type().Type(number, true), p => p.Double()));
            var dateIso = b.AddMemberRef(dateRef, "ToISOString", b.MethodSig(true, 0, r => r.Type().String()));
            var mathRef = b.AddTypeRef(webAsm, "SharpJs.Web", "Math");
            var mathPi = b.AddMemberRef(mathRef, "get_PI", b.MethodSig(false, 0, r => r.Type().Double()));

            b.AddStaticClass("", "WebMod",
            [
                new("Run", b.MethodSig(false, 0, r => r.Type().Int32()), Body: enc =>
                {
                    enc.OpCode(ILOpCode.Newobj);
                    enc.Token(mapCtor);
                    enc.LoadString(b.Metadata.GetOrAddUserString("k"));
                    enc.OpCode(ILOpCode.Ldc_i4_7);
                    enc.OpCode(ILOpCode.Callvirt);
                    enc.Token(mapSet);
                    enc.OpCode(ILOpCode.Callvirt);
                    enc.Token(mapSize);
                    enc.OpCode(ILOpCode.Pop);

                    enc.LoadString(b.Metadata.GetOrAddUserString("a+"));
                    enc.LoadString(b.Metadata.GetOrAddUserString("i"));
                    enc.OpCode(ILOpCode.Newobj);
                    enc.Token(regexCtor);
                    enc.LoadString(b.Metadata.GetOrAddUserString("AAA"));
                    enc.OpCode(ILOpCode.Callvirt);
                    enc.Token(regexTest);
                    enc.OpCode(ILOpCode.Pop);

                    enc.OpCode(ILOpCode.Ldc_r8);
                    enc.CodeBuilder.WriteDouble(0.0);
                    enc.OpCode(ILOpCode.Call);
                    enc.Token(toNumber);
                    enc.OpCode(ILOpCode.Newobj);
                    enc.Token(dateCtor);
                    enc.OpCode(ILOpCode.Callvirt);
                    enc.Token(dateIso);
                    enc.OpCode(ILOpCode.Call);
                    enc.Token(jsonStr);
                    enc.OpCode(ILOpCode.Call);
                    enc.Token(consoleLog);

                    enc.OpCode(ILOpCode.Call);
                    enc.Token(mathPi);
                    enc.OpCode(ILOpCode.Conv_i4);
                    enc.OpCode(ILOpCode.Ret);
                }),
            ], modulePath: "web.js");
        });

        using var set = AssemblySet.Open(appPath, [Path.GetDirectoryName(appPath)!, Path.GetDirectoryName(webPath)!, AssemblySet.FrameworkDirectory]);
        var result = SharpJsCompiler.Compile(set);

        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.DoesNotContain(result.Files, static f => f.RelativePath == "types.mjs");
        Assert.DoesNotContain(result.Files, static f => f.RelativePath == "bindings.mjs");
        // Only the conv.i4 opcode itself pulls FloatToInt32 from runtime.mjs; zero JS host wrappers are emitted.
        var runtimeJs = Assert.Single(result.Files, static f => f.RelativePath == "runtime.mjs").Content;
        Assert.Contains("FloatToInt32", runtimeJs, StringComparison.Ordinal);
        var webJs = Assert.Single(result.Files, static f => f.RelativePath == "web.js").Content;
        Assert.Contains("new Map", webJs, StringComparison.Ordinal);
        Assert.Contains(".set(", webJs, StringComparison.Ordinal);
        Assert.Contains(".size;", webJs, StringComparison.Ordinal);
        Assert.Contains("new RegExp(", webJs, StringComparison.Ordinal);
        Assert.Contains(".test(", webJs, StringComparison.Ordinal);
        Assert.Contains("new Date(", webJs, StringComparison.Ordinal);
        Assert.Contains(".toISOString()", webJs, StringComparison.Ordinal);
        Assert.Contains("JSON.stringify(", webJs, StringComparison.Ordinal);
        Assert.Contains("console.log(", webJs, StringComparison.Ordinal);
        Assert.Contains("Math.PI", webJs, StringComparison.Ordinal);
    }

    [Fact]
    public void Compile_WebIdlHostTypes_EmitInlineJsWithoutTypesJs()
    {
        using var fixture = new MetadataFixture();
        var webPath = BindingScanner.FindCoreWebPath();
        Assert.NotNull(webPath);

        var appPath = fixture.WriteAssembly("WebIdlUser", b =>
        {
            var webAsm = b.Metadata.AddAssemblyReference(b.Metadata.GetOrAddString("SharpJs.Web"), new Version(1, 0, 0, 0), default, default, 0, default);
            var urlRef = b.AddTypeRef(webAsm, "SharpJs.Web", "URL");
            var urlCtor = b.AddMemberRef(urlRef, ".ctor", b.VoidMethodSig(true, 0, p => p.String(), p => p.String()));
            var urlHref = b.AddMemberRef(urlRef, "get_Href", b.MethodSig(true, 0, r => r.Type().String()));
            var headersRef = b.AddTypeRef(webAsm, "SharpJs.Web", "Headers");
            var headersAppend = b.AddMemberRef(headersRef, "Append", b.VoidMethodSig(true, 0, p => p.String(), p => p.String()));
            var headersGet = b.AddMemberRef(headersRef, "Get", b.MethodSig(true, 0, r => r.Type().String(), p => p.String()));
            var windowRef = b.AddTypeRef(webAsm, "SharpJs.Web", "WindowRef");
            var requestInfoRef = b.AddTypeRef(webAsm, "SharpJs.Web", "RequestInfo");
            var requestInitRef = b.AddTypeRef(webAsm, "SharpJs.Web", "RequestInit");
            var promiseRespRef = b.AddTypeRef(webAsm, "SharpJs.Web", "PromiseResult`1");
            var responseRef = b.AddTypeRef(webAsm, "SharpJs.Web", "Response");
            var windowFetch = b.AddMemberRef(windowRef, "Fetch", b.MethodSig(true, 0, r =>
            {
                var g = r.Type().GenericInstantiation(promiseRespRef, 1, isValueType: false);
                g.AddArgument().Type(responseRef, isValueType: false);
            }, p => p.Type(requestInfoRef, isValueType: true), p => p.Type(requestInitRef, isValueType: false)));

            b.AddStaticClass("", "WebIdlMod",
            [
                new("Run", b.MethodSig(false, 0, r => r.Type().String(), p => p.Type(headersRef, isValueType: false), p => p.Type(windowRef, isValueType: false), p => p.Type(requestInfoRef, isValueType: true)), Body: enc =>
                {
                    enc.LoadString(b.Metadata.GetOrAddUserString("/api"));
                    enc.LoadString(b.Metadata.GetOrAddUserString("https://example.com"));
                    enc.OpCode(ILOpCode.Newobj);
                    enc.Token(urlCtor);
                    enc.OpCode(ILOpCode.Callvirt);
                    enc.Token(urlHref);
                    enc.OpCode(ILOpCode.Pop);

                    enc.OpCode(ILOpCode.Ldarg_0);
                    enc.LoadString(b.Metadata.GetOrAddUserString("x-test"));
                    enc.LoadString(b.Metadata.GetOrAddUserString("1"));
                    enc.OpCode(ILOpCode.Callvirt);
                    enc.Token(headersAppend);

                    enc.OpCode(ILOpCode.Ldarg_1);
                    enc.OpCode(ILOpCode.Ldarg_2);
                    enc.OpCode(ILOpCode.Ldnull);
                    enc.OpCode(ILOpCode.Callvirt);
                    enc.Token(windowFetch);
                    enc.OpCode(ILOpCode.Pop);

                    enc.OpCode(ILOpCode.Ldarg_0);
                    enc.LoadString(b.Metadata.GetOrAddUserString("x-test"));
                    enc.OpCode(ILOpCode.Callvirt);
                    enc.Token(headersGet);
                    enc.OpCode(ILOpCode.Ret);
                }),
            ], modulePath: "webidl.js");
        });

        using var set = AssemblySet.Open(appPath, [Path.GetDirectoryName(appPath)!, Path.GetDirectoryName(webPath)!, AssemblySet.FrameworkDirectory]);
        var result = SharpJsCompiler.Compile(set);

        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.DoesNotContain(result.Files, static f => f.RelativePath == "types.mjs");
        Assert.DoesNotContain(result.Files, static f => f.RelativePath == "bindings.mjs");
        Assert.DoesNotContain(result.Files, static f => f.RelativePath == "runtime.mjs");
        var js = Assert.Single(result.Files, static f => f.RelativePath == "webidl.js").Content;
        Assert.Contains("new URL(", js, StringComparison.Ordinal);
        Assert.Contains("?? undefined", js, StringComparison.Ordinal);
        Assert.Contains(".href", js, StringComparison.Ordinal);
        Assert.Contains(".append(", js, StringComparison.Ordinal);
        Assert.Contains(".fetch(", js, StringComparison.Ordinal);
        Assert.Contains(".get(", js, StringComparison.Ordinal);
    }
}
