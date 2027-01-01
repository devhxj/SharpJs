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
    public void ManagedMathUsesCoreLibAlongsideAliasesAndSelfHostedStrings()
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
            var charRef = b.AddMemberRef(strRef, "get_Chars", b.MethodSig(true, 0, r => r.Type().Char(), p => p.Int32()));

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
                    // 下标与长度没有已知关系，必须保留完整自举调用和它的异常。
                    enc.OpCode(ILOpCode.Ldarg_1);
                    enc.OpCode(ILOpCode.Ldarg_0);
                    enc.OpCode(ILOpCode.Callvirt);
                    enc.Token(charRef);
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

        using var set = AssemblySet.Open(path, TestRuntime.SearchDirectories(path));
        var result = SharpJsCompiler.Compile(set);

        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var methods = result.MethodTranslations.Where(t => t.Assembly == "System.Private.CoreLib" && t.Provider == "ILSpy");
        Assert.Contains(methods, m => m.Method == "System.Math::float64 ScaleB(float64, int32)");
        Assert.Contains(methods, m => m.Method == "System.Math::int32 Abs(int32)");
        var userJs = Assert.Single(result.Files, static f => f.RelativePath == "user.js").Content;
        Assert.DoesNotContain("./bcl/MathModule.js", userJs, StringComparison.Ordinal);
        Assert.Contains("./bcl/StringModule.js", userJs, StringComparison.Ordinal);
        Assert.Contains("Math.sqrt(", userJs, StringComparison.Ordinal);
        Assert.DoesNotContain("Math.pow(2,", userJs, StringComparison.Ordinal);
        var strings = Assert.Single(result.Files, static f => f.RelativePath == "bcl/StringModule.js").Content;
        const string signature = "instance char System.String::get_Chars(int32)";
        var read = JsNaming.HashName(signature);
        Assert.Matches("^_[0-9a-f]{16}$", read);
        Assert.Contains($"export function {read}(", strings, StringComparison.Ordinal);
        Assert.Contains($" * {signature}\n", strings, StringComparison.Ordinal);
        Assert.Contains($" * Source: `SharpJs.BCL::SharpJs.BCL.StringModule.{read}`\n", strings, StringComparison.Ordinal);
        Assert.Contains(" * @returns {string}\n", strings, StringComparison.Ordinal);
        foreach (var inlined in new[] { "bool System.String::IsNullOrEmpty(string)", "bool System.String::op_Inequality(string, string)" })
        {
            Assert.DoesNotContain(JsNaming.HashName(inlined), strings, StringComparison.Ordinal);
            Assert.Contains(result.MethodTranslations.SelectMany(m => m.Decisions), d => d == "ILAst whitelist: " + inlined);
        }
        // 字符串原语来自内部 JsRuntime 的 Snippet 声明，调用模块无需导入原语。
        Assert.DoesNotContain("String_Length", strings, StringComparison.Ordinal);
        Assert.DoesNotContain("String_Eq", strings, StringComparison.Ordinal);
        Assert.Contains(".length | 0", strings, StringComparison.Ordinal);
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

        using var set = AssemblySet.Open(path, TestRuntime.SearchDirectories(path));
        var result = SharpJsCompiler.Compile(set);

        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Contains("from \"./bcl/GuidModule.js\"", Assert.Single(result.Files, f => f.RelativePath == "user.js").Content, StringComparison.Ordinal);
        var binding = Assert.Single(result.Reachability.BoundReferences, row => row.FullSignature == address).Binding;
        Assert.Equal("Empty", binding.SelfHosted!.ExportName);
        Assert.Contains("export function Empty()", Assert.Single(result.Files, f => f.RelativePath == binding.SelfHosted.ModulePath).Content);
    }

    [Fact]
    public void Compile_InternalModule_BindsUnmappedApiAndRegistersRuntimeType()
    {
        using var fixture = new MetadataFixture();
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

        var bindingPath = Path.Combine(Path.GetDirectoryName(appPath)!, "CustomBind.dll");
        ProducerFixture.Emit(bindingPath, """
            using SharpJs.BCL.Contracts;
            namespace Custom;
            [SharpJs.Web.Chunk("ops/console.js")]
            [Jazor(Op.Allowed, "Custom.FakeRuntime")]
            internal static class ConsolePolyfill
            {
                [Jazor(Op.Import, "void System.Console::WriteLine(string)")]
                public static void WriteLine(string value) { }
            }
            """);
        using var set = AssemblySet.Open(appPath, [Path.GetDirectoryName(appPath)!]);
        var scannedTable = ProducerFixture.Read(set, set.LoadFile(bindingPath));
        Assert.Contains("Custom.FakeRuntime", scannedTable.RuntimeTypes);

        using var compileSet = AssemblySet.Open(appPath, [Path.GetDirectoryName(appPath)!]);
        var result = ProducerFixture.CompileWithProducer(compileSet, bindingPath);

        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        const string expectedWriteLineExport = "WriteLine";
        Assert.Contains(result.Files, f =>
            f.RelativePath == "ops/console.js" &&
            f.Content.Contains($"export function {expectedWriteLineExport}(", StringComparison.Ordinal) &&
            f.Content.Contains($"Source: `{ProducerFixture.AssemblyName}::Custom.ConsolePolyfill.WriteLine`", StringComparison.Ordinal));
        Assert.Contains(result.Reachability.BoundReferences, static r => r.FullSignature == "void System.Console::WriteLine(string)" && r.Binding.SelfHosted is not null);
        Assert.Contains(result.Files, static f => f.RelativePath == "log.js" && f.Content.Contains("./ops/console.js", StringComparison.Ordinal));
    }

    [Fact]
    public void Compile_RejectBinding_ReportsSJS0009WithFidelityNote()
    {
        using var fixture = new MetadataFixture();
        var appPath = fixture.WriteAssembly("RejectUser", b =>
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
                "Disabled by policy",
                Kind: BindingKind.Reject),
        ]);

        using var set = AssemblySet.Open(appPath, [Path.GetDirectoryName(appPath)!]);
        var result = ProducerFixture.Compile(set, bindings: table);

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
        using var set = AssemblySet.Open(Path.Combine(TestRuntime.Directory, "System.Private.CoreLib.dll"));
        var formatter = new TypeNameFormatter(set);
        var diagnostics = new List<Diagnostic>();
        var bindings = BindingScanner.LoadBuiltIns(set, diagnostics);
        // 128 位整数与 decimal 互转的运算符由整数类型声明，装箱转换则由 IConvertible 声明。
        // 逐条核对声明方生成的骨架，不能假定托管实现模块就是所有运算符的所有者。
        var files = BindingManifestGenerator.Generate(set,
            [typeof(decimal).FullName!, typeof(Int128).FullName!, typeof(UInt128).FullName!, typeof(IConvertible).FullName!],
            formatter, bindings, diagnostics);
        Assert.Empty(diagnostics);
        var scaffolds = files.Where(f => f.RelativePath.EndsWith(".cs", StringComparison.Ordinal)).ToArray();
        var entries = bindings.Entries.Where(e => e.SelfHosted?.SourceName.Contains(".DecimalModule.", StringComparison.Ordinal) == true).ToArray();
        // 同一实现可承载多个 CLR 签名。逐条对照生产者声明，新增绑定时无需维护独立的总数。
        var signatures = typeof(SharpJs.BCL.DecimalModule)
            .GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
            .SelectMany(m => m.GetCustomAttributes<SharpJs.BCL.Contracts.JazorAttribute>())
            .Where(a => a.Op == SharpJs.BCL.Contracts.Op.Import && a.Member != null)
            .Select(a => a.Member!).Order(StringComparer.Ordinal);
        Assert.Equal(signatures, entries.Select(e => e.FullSignature).Order(StringComparer.Ordinal));
        Assert.Single(entries, e => e.FullSignature == "System.Decimal System.Decimal::Round(System.Decimal, int32, System.MidpointRounding)");
        var remainder = Assert.Single(entries, e => e.FullSignature == "System.Decimal System.Decimal::Remainder(System.Decimal, System.Decimal)");
        Assert.Equal(remainder.SelfHosted, Assert.Single(entries,
            e => e.FullSignature == "System.Decimal System.Decimal::op_Modulus(System.Decimal, System.Decimal)").SelfHosted);
        Assert.Single(entries, e => e.FullSignature == "instance int32 System.Decimal::GetHashCode()");
        Assert.Single(entries, e => e.FullSignature == "int32[] System.Decimal::GetBits(System.Decimal)");
        Assert.Single(entries, e => e.FullSignature == "bool System.Decimal::IsNegative(System.Decimal)");
        Assert.Single(entries, e => e.FullSignature == "instance System.Decimal System.IConvertible::ToDecimal(System.IFormatProvider)");
        foreach (var entry in entries)
        {
            var name = JsNaming.HashName(entry.FullSignature);
            // 清单按规范签名生成骨架名，实际导出名由自举方法声明。
            var method = typeof(SharpJs.BCL.DecimalModule).Module.ResolveMethod(entry.SelfHosted!.Token)!;
            Assert.Equal(method.Name, entry.RuntimeExport);
            Assert.EndsWith("." + method.Name, entry.SelfHosted.SourceName);
            var row = $"// [Import] {name} {entry.FullSignature}\n";
            Assert.Single(scaffolds, f => f.Content.Contains(row, StringComparison.Ordinal));
        }
    }

    [Fact]
    public void ManifestAndBindingTableAgreeOnEmptyStringReadOnly()
    {
        const string signature = "ldsfld string System.String::Empty";
        var coreLib = Path.Combine(TestRuntime.Directory, "System.Private.CoreLib.dll");
        using var set = AssemblySet.Open(coreLib, [TestRuntime.Directory]);
        var formatter = new TypeNameFormatter(set);
        var diagnostics = new List<Diagnostic>();
        var scaffold = BindingManifestGenerator.Generate(set, ["System.String"], formatter, BindingTable.Default, diagnostics);
        var source = Assert.Single(scaffold, f => f.RelativePath == "module/StringModule.cs").Content;
        Assert.Contains($"[Jazor(Op.Discard, \"{signature}\", TargetAssembly = \"System.Private.CoreLib\")]\n    public static extern string {JsNaming.HashName(signature)}();", source);

        var bindings = BindingScanner.LoadBuiltIns(set, diagnostics);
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
    public void BindingManifestGenerator_EmitsHashNamedManifestAndBoundScaffold()
    {
        var coreLib = Path.Combine(TestRuntime.Directory, "System.Private.CoreLib.dll");
        using var set = AssemblySet.Open(coreLib, [TestRuntime.Directory]);
        var formatter = new TypeNameFormatter(set);
        var diagnostics = new List<Diagnostic>();
        var bindings = BindingScanner.LoadBuiltIns(set, diagnostics);

        var run1 = BindingManifestGenerator.Generate(set, ["System.Math", "System.Collections.Generic.List`1"], formatter, bindings, diagnostics);
        var run2 = BindingManifestGenerator.Generate(set, ["System.Collections.Generic.List`1", "System.Math"], formatter, bindings, diagnostics);

        Assert.Empty(diagnostics);
        Assert.Equal(4, run1.Length);
        Assert.Equal(run1, run2);

        var mathMd = Assert.Single(run1, static f => f.RelativePath == "doc/MathModule.md").Content;
        var mathCs = Assert.Single(run1, static f => f.RelativePath == "module/MathModule.cs").Content;
        var listMd = Assert.Single(run1, static f => f.RelativePath == "doc/ListT1Module.md").Content;
        var listCs = Assert.Single(run1, static f => f.RelativePath == "module/ListT1Module.cs").Content;

        Assert.Contains($"| `{JsNaming.HashName("int32 System.Math::Max(int32, int32)")}` | `Optimize` | `int32 System.Math::Max(int32, int32)` | `MathOps.MinMax`", mathMd, StringComparison.Ordinal);
        Assert.Contains($"| `{JsNaming.HashName("float64 System.Math::Sqrt(float64)")}` | `Alias` | `float64 System.Math::Sqrt(float64)` |", mathMd, StringComparison.Ordinal);
        Assert.Contains($"| `{JsNaming.HashName("float64 System.Math::Acos(float64)")}` | `Alias` | `float64 System.Math::Acos(float64)` |", mathMd, StringComparison.Ordinal);
        Assert.Contains($"| `{JsNaming.HashName("float64 System.Math::Acosh(float64)")}` | `Alias` | `float64 System.Math::Acosh(float64)` | `language:bcl/Hyperbolic.cs`", mathMd, StringComparison.Ordinal);
        Assert.Contains($"// [Optimize] {JsNaming.HashName("int32 System.Math::Max(int32, int32)")} int32 System.Math::Max(int32, int32)", mathCs, StringComparison.Ordinal);
        Assert.Contains($"// [Alias] {JsNaming.HashName("float64 System.Math::Acosh(float64)")} float64 System.Math::Acosh(float64)", mathCs, StringComparison.Ordinal);

        Assert.Contains("internal static class ListT1Module<T>", listCs, StringComparison.Ordinal);
        Assert.Contains("instance void System.Collections.Generic.List<T>::Add(T)", listMd, StringComparison.Ordinal);
    }

    [Fact]
    public void GenericTemplatesKeepArrayRanksAndRequireExplicitByRefAndPointerModifiers()
    {
        var table = new BindingTable([
            new BindingEntry("generic<1> T[] Api::Wrap(T)", "wrap", "generic"),
            new BindingEntry("instance void Box<T>::Write(T[]&)", "write", "byref"),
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
            new BindingEntry("instance void Custom.Box<TItem>::.ctor(TItem)", "Box_New", "Open generic ctor", "Test.Box"),
            new BindingEntry("instance void Custom.Box<TItem>::Set(TItem)", "Box_OpenSet", "Open generic setter", "Test.Box"),
            new BindingEntry("instance void Custom.Box<string>::Set(string)", "Box_StringSet", "Closed specialization", "Test.Box"),
            new BindingEntry("instance void Custom.Pair<TFirst, TSecond>::Put(TFirst, int32)", "Pair_PutInt", "More concrete open template", "Test.Pair"),
            new BindingEntry("instance void Custom.Pair<TFirst, TSecond>::Put(TFirst, TSecond)", "Pair_PutAny", "General open template", "Test.Pair"),
            new BindingEntry("generic<2> Custom.Map<TOut> Custom.Mapper::Convert(Custom.Box<TIn>, System.Func<TIn, TOut>)", "Mapper_Convert", "Generic method template", "Test.Mapper"),
        ]);

        // Zero hardcoded type names: arbitrary Box<TItem> matches closed instantiations and auto-registers ctor type interception.
        Assert.True(table.TryGet("instance void Custom.Box<int32>::.ctor(int32)", out var boxCtor));
        Assert.Equal("Box_New", boxCtor.RuntimeExport);
        Assert.True(table.IsRuntimeInterceptedType("Custom.Box<int32>"));
        Assert.True(table.IsRuntimeInterceptedType("Custom.Box`1"));
        Assert.False(table.IsRuntimeInterceptedType("Custom.Box"));
        Assert.False(table.IsRuntimeInterceptedType("Custom.Box<int32, int32>"));
        Assert.False(table.IsRuntimeInterceptedType("Custom.Box`2"));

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

        // Same-arity overload safety on BCL Dictionary<K, V> binding loaded from SharpJs.BCL.
        var bclPath = BindingScanner.FindBclPath();
        Assert.NotNull(bclPath);
        using var bclSet = AssemblySet.Open(bclPath, [Path.GetDirectoryName(bclPath)!]);
        var (coreEntries, _, _) = ProducerFixture.Read(bclSet, bclSet.Main);
        var coreTable = BindingTable.Default.Merge(coreEntries);
        Assert.True(coreTable.TryGet("instance void System.Collections.Generic.Dictionary<string, int32>::.ctor(System.Collections.Generic.IEqualityComparer<string>)", out var dictCmp));
        Assert.Equal("WithComparer", dictCmp.RuntimeExport);
        Assert.Equal(new ImportArguments(ImportPayload.Sequence, Comparer: ComparerUse.Slots), dictCmp.ExtraArguments);
        Assert.Equal(new ComparisonArgument(0, 0), dictCmp.Comparison);
        Assert.True(coreTable.TryGet("instance void System.Collections.Generic.Dictionary<string, int32>::.ctor(int32)", out var capacity));
        Assert.Equal("WithCapacity", capacity.RuntimeExport);
        Assert.Equal(new ImportArguments(ImportPayload.Sequence), capacity.ExtraArguments);
        Assert.False(coreTable.TryGet("instance void System.Collections.Generic.Dictionary<string, int32>::.ctor(int64)", out _));
        Assert.False(coreTable.TryGet("instance void System.Collections.Generic.Dictionary<string, int32>::.ctor(System.Collections.Generic.IEqualityComparer<int32>)", out _));

        // Nested generics + byref parameter (V&) match cleanly.
        Assert.True(coreTable.TryGet("instance bool System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<int32>>::TryGetValue(string, System.Collections.Generic.List<int32>&)", out var tryGet));
        Assert.Equal("TryGetValue", tryGet.RuntimeExport);
    }

    [Fact]
    public void Compile_InternalGenericModule_WorksWithoutHardcodedCompilerTypeList()
    {
        using var fixture = new MetadataFixture();
        var appPath = fixture.WriteAssembly("SortedSetUser", b =>
        {
            var colAsm = b.Metadata.AddAssemblyReference(b.Metadata.GetOrAddString("System.Collections"), new Version(11, 0, 0, 0), default,
                b.Metadata.GetOrAddBlob(WhiteList.FrameworkAssemblies["System.Collections"]), 0, default);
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

        var bindingPath = Path.Combine(Path.GetDirectoryName(appPath)!, "SortedSetBind.dll");
        ProducerFixture.Emit(bindingPath, """
            using SharpJs.BCL.Contracts;
            internal static class SortedSetT1Module
            {
                [Jazor(Op.Inline, "instance void System.Collections.Generic.SortedSet<TItem>::.ctor()", "new Set()")]
                public static extern object Create();
                [Jazor(Op.Inline, "instance bool System.Collections.Generic.SortedSet<TItem>::Add(TItem)", "((__arg1).add(__arg2), true)")]
                public static extern bool Add(object instance, object value);
            }
            """);
        using var set = AssemblySet.Open(appPath, TestRuntime.SearchDirectories(appPath));
        var result = ProducerFixture.CompileWithProducer(set, bindingPath);

        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.DoesNotContain(result.Files, f => f.Content.Contains("class $", StringComparison.Ordinal));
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
                typeof(SharpJs.Web.ChunkAttribute).Assembly.GetName().Version ?? new Version(0, 1, 0, 0), default, default, 0, default);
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
            [Path.GetDirectoryName(appPath)!, Path.GetDirectoryName(webPath)!, TestRuntime.Directory]);
        var result = SharpJsCompiler.Compile(set);

        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var javascript = Assert.Single(result.Files, static file => file.RelativePath == "number-conversions.js").Content;
        Assert.Contains("BigInt.asIntN(64, BigInt(", javascript, StringComparison.Ordinal);
        Assert.Contains("BigInt.asUintN(64, BigInt(", javascript, StringComparison.Ordinal);
    }

    [Fact]
    public void Compile_SharpJsWebHostProjections_InlineConstructorsPropertiesAndGlobalsWithoutTypesJs()
    {
        var result = Infrastructure.TranslationTest.CompileApplication("""
            using System;
            using SharpJs.Web;
            [Chunk("web.js")]
            public static class WebMod
            {
                public static int Run()
                {
                    _ = new Map<string, int>().Set("k", 7).Size;
                    _ = new RegExp("a+", "i").Test("AAA");
                    Console.Dir(JSON.Stringify(new Date(0d).ToISOString()));
                    return (int)(double)Math.LN10;
                }
            }
            """, set => SharpJsCompiler.Compile(set));
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        // 宿主投影不生成托管类。object 解箱仍需查询布局，但所有返回路径都有布局，
        // 因此这里不应仅为判空引入异常模块与资源。
        Assert.Equal(["bcl/MetadataModule.js", "bcl/NumericModule.js", "bcl/RuntimeModule.js"],
            result.GeneratedModules.Paths.ToArray());
        var webJs = Assert.Single(result.Files, static f => f.RelativePath == "web.js").Content;
        Assert.DoesNotContain("FloatToInt32", webJs, StringComparison.Ordinal);
        Assert.Contains("Math.min(Math.max(", webJs, StringComparison.Ordinal);
        Assert.Contains("new Map", webJs, StringComparison.Ordinal);
        Assert.Contains(".set(", webJs, StringComparison.Ordinal);
        Assert.Contains(".size;", webJs, StringComparison.Ordinal);
        Assert.Contains("new RegExp(", webJs, StringComparison.Ordinal);
        Assert.Contains(".test(", webJs, StringComparison.Ordinal);
        Assert.Contains("new Date(", webJs, StringComparison.Ordinal);
        Assert.Contains(".toISOString()", webJs, StringComparison.Ordinal);
        Assert.Contains("JSON.stringify(", webJs, StringComparison.Ordinal);
        Assert.Contains("console.dir(", webJs, StringComparison.Ordinal);
        Assert.Contains("Math.LN10", webJs, StringComparison.Ordinal);
    }

    [Fact]
    public void Compile_WebIdlHostTypes_EmitInlineJsWithoutTypesJs()
    {
        using var fixture = new MetadataFixture();
        var webPath = BindingScanner.FindCoreWebPath();
        Assert.NotNull(webPath);

        var appPath = fixture.WriteAssembly("WebIdlUser", b =>
        {
            var webAsm = b.Metadata.AddAssemblyReference(b.Metadata.GetOrAddString("SharpJs.Web"),
                typeof(SharpJs.Web.ChunkAttribute).Assembly.GetName().Version ?? new Version(0, 1, 0, 0), default, default, 0, default);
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

        using var set = AssemblySet.Open(appPath, [Path.GetDirectoryName(appPath)!, Path.GetDirectoryName(webPath)!, TestRuntime.Directory]);
        var result = SharpJsCompiler.Compile(set);

        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Empty(result.GeneratedModules.Paths);
        var js = Assert.Single(result.Files, static f => f.RelativePath == "webidl.js").Content;
        Assert.Contains("new URL(", js, StringComparison.Ordinal);
        Assert.Contains("?? undefined", js, StringComparison.Ordinal);
        Assert.Contains(".href", js, StringComparison.Ordinal);
        Assert.Contains(".append(", js, StringComparison.Ordinal);
        Assert.Contains(".fetch(", js, StringComparison.Ordinal);
        Assert.Contains(".get(", js, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(3)]
    public void InvalidCarrierSignaturesFailWithoutPartialDeclarations(int count)
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("InvalidCarrier", b =>
        {
            var type = b.AddTypeRef(b.CoreLib, "System.Collections.Generic", "Dictionary`2");
            var blob = new BlobBuilder();
            var field = new BlobEncoder(blob).FieldSignature();
            if (count == 0) field.Type(type, false);
            else
            {
                var arguments = field.GenericInstantiation(type, count, false);
                for (int i = 0; i < count; i++) arguments.AddArgument().Int32();
            }
            b.AddStaticClass("", "Api", [], modulePath: "api.js",
                staticFields: [("Items", b.Metadata.GetOrAddBlob(blob))]);
        });
        var result = SharpJsCompiler.Compile(set);
        Assert.False(result.Success);
        Assert.Empty(result.Files);
        Assert.Contains(result.Diagnostics, d => d.Message.Contains("Dictionary`2") && d.Message.Contains("类型实参"));
    }
}
