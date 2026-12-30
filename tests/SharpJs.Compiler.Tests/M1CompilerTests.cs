using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using Acornima;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;
using SharpJs.NodeHost;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class M1CompilerTests
{
    [Theory]
    [InlineData("default", "$default")]
    [InlineData("class", "$class")]
    [InlineData("arguments", "$arguments")]
    [InlineData("__set_Counter", "__set_Counter")]
    [InlineData("$pc", "$pc")]
    [InlineData("$type", "$type")]
    [InlineData("Foo<T>", "Foo_3CT_3E")]
    [InlineData("A/B", "A_2FB")]
    public void JsNaming_EscapesReservedWordsAndSpecialChars(string raw, string expected)
    {
        Assert.Equal(expected, JsNaming.EscapeIdentifier(raw));
    }

    [Theory]
    [InlineData("features/greetings.js", "bcl/StringModule.js", "../bcl/StringModule.js")]
    [InlineData("a.js", "b.js", "./b.js")]
    [InlineData("a/b/c.js", "a/d.js", "../d.js")]
    [InlineData("a/b.js", "a/c.js", "./c.js")]
    public void JsNaming_ComputesPosixRelativeSpecifiers(string from, string to, string expected)
    {
        Assert.Equal(expected, JsNaming.RelativeSpecifier(from, to));
    }

    [Fact]
    public void MarshallingTable_EncodesCoreContracts()
    {
        var charSpec = MarshallingTable.For(new TypeInfo("char", TypeSource.Other));
        Assert.Equal("string", charSpec.DtsType);
        Assert.True(charSpec.NeedsBoundaryWrapper);

        var nintSpec = MarshallingTable.For(new TypeInfo("native int", TypeSource.Other));
        Assert.Equal("number", nintSpec.DtsType);
        Assert.Equal(ValueKind.NativeInt, nintSpec.Kind);

        var nuintSpec = MarshallingTable.For(new TypeInfo("native uint", TypeSource.Other));
        Assert.Equal("number", nuintSpec.DtsType);
        Assert.Equal(ValueKind.NativeUInt, nuintSpec.Kind);

        var intArray = MarshallingTable.For(new TypeInfo("int32[]", TypeSource.Other, GenericArgs: [new TypeInfo("int32", TypeSource.Other)]));
        Assert.Equal("Int32Array", intArray.DtsType);

        var strArray = MarshallingTable.For(new TypeInfo("string[]", TypeSource.Other, GenericArgs: [new TypeInfo("string", TypeSource.Other)]));
        Assert.Equal("Array<string>", strArray.DtsType);

        var genericParam = MarshallingTable.For(new TypeInfo("!!0", TypeSource.GenericMethodParameter, GenericParameterIndex: 0));
        Assert.Equal("T0", genericParam.DtsType);
    }

    [Fact]
    public void Compile_CoreLibTruncation_StopsAtStringConcatBinding()
    {
        using var fixture = new MetadataFixture();
        var path = fixture.WriteAssembly("HelloMod", b =>
        {
            var stringRef = b.AddTypeRef(b.CoreLib, "System", "String");
            var concatRef = b.AddMemberRef(stringRef, "Concat", b.MethodSig(false, 0, r => r.Type().String(), p => p.String(), p => p.String()));
            var hello = b.Metadata.GetOrAddUserString("Hello, ");
            b.AddStaticClass("", "Greetings",
            [
                new("Create", b.MethodSig(false, 0, r => r.Type().String(), p => p.String()), Body: enc =>
                {
                    enc.LoadString(hello);
                    enc.OpCode(ILOpCode.Ldarg_0);
                    enc.OpCode(ILOpCode.Call);
                    enc.Token(concatRef);
                    enc.OpCode(ILOpCode.Ret);
                }),
            ], modulePath: "features/greetings.js");
        });

        using var set = AssemblySet.Open(path, TestRuntime.SearchDirectories(path));
        var result = SharpJsCompiler.Compile(set);

        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.DoesNotContain(result.Reachability.Methods, static m => m.Assembly.Name == "System.Private.CoreLib");
        var concatExport = JsNaming.HashName("string System.String::Concat(string, string)");
        Assert.Contains(result.Reachability.BoundReferences, r => r.Binding.RuntimeExport == concatExport);
        Assert.Contains(result.Files, f =>
            f.RelativePath == "bcl/StringModule.js" &&
            f.Content.Contains($"export function {concatExport}(", StringComparison.Ordinal) &&
            f.Content.Contains(" * string System.String::Concat(string, string)\n", StringComparison.Ordinal) &&
            f.Content.Contains("return (a ?? \"\") + (b ?? \"\");", StringComparison.Ordinal));
        Assert.Equal("bcl/StringModule.js", Assert.Single(result.GeneratedModules.Paths));
        var moduleJs = Assert.Single(result.Files, static f => f.RelativePath == "features/greetings.js").Content;
        Assert.Contains("from \"../bcl/StringModule.js\"", moduleJs, StringComparison.Ordinal);
        Assert.Contains($"import {{ {concatExport} }}", moduleJs, StringComparison.Ordinal);
        Assert.Contains($"return {concatExport}(\"Hello, \", arg0);", moduleJs, StringComparison.Ordinal);
    }

    [Fact]
    public void Compile_UnicodeFieldAndAsciiMethod_PreserveBothSpellings()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("ConflictingMembers", b =>
        {
            var blob = new BlobBuilder();
            new BlobEncoder(blob).FieldSignature().Int32();
            b.AddStaticClass("", "Conflict", [new("_3BB", b.VoidMethodSig(false, 0), Body: AssemblyBuilder.RetBody)],
                modulePath: "conflict.js", staticFields: [("λ", b.Metadata.GetOrAddBlob(blob))]);
        });
        var result = SharpJsCompiler.Compile(set);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "conflict.js").Content;
        Assert.Contains("export function _3BB()", js);
        Assert.Contains("export let λ = 0;", js);
        new Parser().ParseModule(js);
    }

    [Fact]
    public void Compile_ExportedMethodOverload_AllocatesDistinctBindings()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("OverloadMod", b =>
            b.AddStaticClass("", "Dup",
            [
                new("Foo", b.VoidMethodSig(false, 0), Body: AssemblyBuilder.RetBody),
                new("Foo", b.VoidMethodSig(false, 0, p => p.Int32()), Body: AssemblyBuilder.RetBody),
            ], modulePath: "dup.js"));

        var result = SharpJsCompiler.Compile(set);

        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "dup.js").Content;
        Assert.Contains("export function Foo(hash, ...args)", js);
        var module = new Parser().ParseModule(js);
        var names = module.Body.OfType<Acornima.Ast.ExportNamedDeclaration>()
            .Select(e => Assert.IsType<Acornima.Ast.FunctionDeclaration>(e.Declaration).Id!.Name)
            .Where(n => n.StartsWith("Foo$", StringComparison.Ordinal)).ToArray();
        Assert.Equal(2, names.Length);
        var dts = Assert.Single(result.Files, f => f.RelativePath == "dup.d.ts").Content;
        foreach (var name in names)
        {
            Assert.Matches(@"^Foo\$[0-9a-f]{16}$", name);
            Assert.Contains($"export function Foo(hash: \"{name[4..]}\"", dts);
            Assert.Contains($"export function {name}(", dts);
        }
    }

    [Fact]
    public void Compile_TypeDependentGenericExport_ReportsSJS0011()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("DepGenericMod", b =>
        {
            var typeRef = b.AddTypeRef(b.CoreLib, "System", "Int32");
            b.AddStaticClass("", "Dep",
            [
                new("BoxIt", b.MethodSig(false, 1, r => r.Type().Object(), p => p.GenericMethodTypeParameter(0)), Body: enc =>
                {
                    enc.OpCode(ILOpCode.Ldarg_0);
                    enc.OpCode(ILOpCode.Box);
                    enc.Token(typeRef);
                    enc.OpCode(ILOpCode.Ret);
                }, GenericParams: ["T"]),
            ], modulePath: "dep.js");
        });

        var result = SharpJsCompiler.Compile(set);

        Assert.False(result.Success);
        Assert.Contains(result.Diagnostics, static d => d.Id == DiagnosticIds.ExportedGenericMethod && d.Severity == DiagnosticSeverity.Warning);
        var error = Assert.Single(result.Diagnostics, static d => d.Id == DiagnosticIds.UnsupportedGenericExport);
        Assert.Equal(DiagnosticSeverity.Error, error.Severity);
        Assert.Contains("IL_0001 box", error.Message);
    }

    [Fact]
    public void Compile_ErasedExportIgnoresTypeOperationsOutsideILSpyBlocks()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("ErasedDeadCode", b =>
        {
            var parameter = b.AddTypeSpec(t => t.GenericMethodTypeParameter(0));
            b.AddStaticClass("", "Api",
            [
                new("Echo", b.MethodSig(false, 1, r => r.Type().GenericMethodTypeParameter(0),
                    p => p.GenericMethodTypeParameter(0)), GenericParams: ["T"], Body: enc =>
                {
                    enc.OpCode(ILOpCode.Ldarg_0);
                    enc.OpCode(ILOpCode.Ret);
                    enc.OpCode(ILOpCode.Ldarg_0);
                    enc.OpCode(ILOpCode.Box);
                    enc.Token(parameter);
                    enc.OpCode(ILOpCode.Pop);
                    enc.OpCode(ILOpCode.Ldarg_0);
                    enc.OpCode(ILOpCode.Ret);
                })
            ], modulePath: "echo.js");
        });

        var result = SharpJsCompiler.Compile(set);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Equal(2, result.Reachability.Instructions);
        Assert.Contains(result.Diagnostics, d => d.Id == DiagnosticIds.ExportedGenericMethod);
        Assert.Contains(result.Files, file => file.RelativePath == "echo.js");
    }

    [Fact]
    public void Compile_TypeIndependentGenericExport_EmitsErasedJsAndGenericDts()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("ErasedGenericMod", b =>
            b.AddStaticClass("", "EchoMod",
            [
                new("Echo", b.MethodSig(false, 1, r => r.Type().GenericMethodTypeParameter(0), p => p.GenericMethodTypeParameter(0)), Body: enc =>
                {
                    enc.OpCode(ILOpCode.Ldarg_0);
                    enc.OpCode(ILOpCode.Ret);
                }, GenericParams: ["T"]),
            ], modulePath: "echo.js"));

        var result = SharpJsCompiler.Compile(set);

        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Contains(result.Diagnostics, static d => d.Id == DiagnosticIds.ExportedGenericMethod && d.Severity == DiagnosticSeverity.Warning);
        Assert.Contains(result.Files, static f => f.RelativePath == "echo.js" && f.Content.Contains("export function Echo(arg0)", StringComparison.Ordinal));
        Assert.Contains(result.Files, static f => f.RelativePath == "echo.d.ts" && f.Content.Contains("export function Echo<T>(arg0: T): T;", StringComparison.Ordinal));
    }

    [Fact]
    public void Compile_EmittedJavaScript_IsValidEs2022ModuleSyntax()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("SyntaxEmit", b =>
        {
            b.AddStaticClass("", "Syntax",
            [
                new("Run", b.MethodSig(false, 0, r => r.Type().Int32(), p => p.Int32()), Body: enc =>
                {
                    enc.OpCode(ILOpCode.Ldarg_0);
                    enc.OpCode(ILOpCode.Ldc_i4_1);
                    enc.OpCode(ILOpCode.Add);
                    enc.OpCode(ILOpCode.Ret);
                }),
            ], modulePath: "syntax/output.js");
        });

        var result = SharpJsCompiler.Compile(set);

        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var parser = new Parser(new ParserOptions { EcmaVersion = EcmaVersion.ES2022 });
        foreach (var file in result.Files.Where(static file => file.RelativePath.EndsWith(".js", StringComparison.Ordinal) || file.RelativePath.EndsWith(".mjs", StringComparison.Ordinal)))
            _ = parser.ParseModule(file.Content, file.RelativePath);
    }

    [Fact]
    public void Compile_TwoReturnBranch_EmitsStructuredIfDeterministically()
    {
        using var fixture = new MetadataFixture();
        var path = fixture.WriteAssembly("BranchMod", b =>
            b.AddStaticClass("", "Choose",
            [
                new("Pick", b.MethodSig(false, 0, r => r.Type().Int32(), p => p.Boolean()), Body: enc =>
                {
                    var thenLabel = enc.DefineLabel();
                    enc.OpCode(ILOpCode.Ldarg_0);
                    enc.Branch(ILOpCode.Brtrue_s, thenLabel);
                    enc.OpCode(ILOpCode.Ldc_i4_0);
                    enc.OpCode(ILOpCode.Ret);
                    enc.MarkLabel(thenLabel);
                    enc.OpCode(ILOpCode.Ldc_i4_1);
                    enc.OpCode(ILOpCode.Ret);
                }),
            ], modulePath: "choose.js"));

        CompilationResult first;
        CompilationResult second;
        using (var set1 = AssemblySet.Open(path)) first = SharpJsCompiler.Compile(set1);
        using (var set2 = AssemblySet.Open(path)) second = SharpJsCompiler.Compile(set2);

        Assert.True(first.Success, string.Join("\n", first.Diagnostics));
        var js = Assert.Single(first.Files, static f => f.RelativePath == "choose.js").Content;
        Assert.Contains("return arg0 ? 1 : 0;", js, StringComparison.Ordinal);
        Assert.DoesNotContain("return 1;", js, StringComparison.Ordinal);
        Assert.DoesNotContain("return 0;", js, StringComparison.Ordinal);
        Assert.DoesNotContain("$pc", js, StringComparison.Ordinal);
        Assert.Equal(first.Files.Select(static f => (f.RelativePath, f.Content)), second.Files.Select(static f => (f.RelativePath, f.Content)));
    }

    [Fact]
    public async Task Compile_UsesRecoveredBranchesAndRetainsStackWarnings()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("MergeMod", b =>
        {
            var field = new BlobBuilder();
            new BlobEncoder(field).FieldSignature().Int32();
            var count = MetadataTokens.FieldDefinitionHandle(1);
            var signature = b.VoidMethodSig(false, 0, p => p.Boolean());
            b.AddStaticClass("", "Branches",
            [
                new("Mismatch", signature, Body: enc => Branch(enc, false, false)),
                new("Balanced", signature, Body: enc => Branch(enc, false, true)),
                new("Effect", signature, Body: enc => Branch(enc, true, false)),
                new("Increment", b.MethodSig(false, 0, r => r.Type().Int32()), Body: enc =>
                {
                    enc.OpCode(ILOpCode.Ldsfld);
                    enc.Token(count);
                    enc.LoadConstantI4(1);
                    enc.OpCode(ILOpCode.Add);
                    enc.OpCode(ILOpCode.Dup);
                    enc.OpCode(ILOpCode.Stsfld);
                    enc.Token(count);
                    enc.OpCode(ILOpCode.Ret);
                }),
            ], modulePath: "branches.mjs", staticFields: [("Count", b.Metadata.GetOrAddBlob(field))]);
        });

        var result = SharpJsCompiler.Compile(set);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Contains(result.Files, f => f.RelativePath == "branches.d.mts" && f.Content.Contains("Mismatch("));
        var methods = result.MethodTranslations.Where(m => m.Assembly == "MergeMod").ToDictionary(m => m.Token);
        Assert.Contains(methods[0x06000001].Warnings, w => w.Contains("Incompatible stack heights"));
        Assert.Empty(methods[0x06000002].Warnings);
        Assert.Contains(methods[0x06000003].Warnings, w => w.Contains("Incompatible stack heights"));
        Assert.All(methods.Values, m => Assert.Equal("ILSpy", m.Provider));
        await Execute(result, set, """
            import * as m from "./branches.mjs";
            for (const run of [m.Mismatch, m.Balanced, m.Effect]) {
                for (const flag of [true, false]) {
                    if (run(flag) !== undefined) throw new Error("void result");
                    if (m.Count !== +(run === m.Effect && !flag)) throw new Error("branch effect");
                }
            }
            """);

        static void Branch(InstructionEncoder enc, bool effect, bool balanced)
        {
            var merge = enc.DefineLabel();
            enc.LoadArgument(0);
            enc.Branch(ILOpCode.Brtrue_s, merge);
            if (effect) enc.Call(MetadataTokens.MethodDefinitionHandle(4));
            else enc.LoadConstantI4(1);
            if (balanced) enc.OpCode(ILOpCode.Pop);
            enc.MarkLabel(merge);
            enc.OpCode(ILOpCode.Ret);
        }
    }

    [Fact]
    public async Task Compile_CrossBlockOperandsPreserveOrderAndEvaluateOnce()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("Operands", b =>
        {
            var field = new BlobBuilder();
            new BlobEncoder(field).FieldSignature().Int32();
            var count = MetadataTokens.FieldDefinitionHandle(1);
            var tick = MetadataTokens.MethodDefinitionHandle(2);
            b.AddStaticClass("", "Operands", [
                new("Run", b.MethodSig(false, 0, r => r.Type().Int32(), p => p.Boolean()), Body: enc =>
                {
                    var merge = enc.DefineLabel();
                    enc.LoadConstantI4(2);
                    enc.Call(tick);
                    enc.LoadConstantI4(3);
                    enc.Call(tick);
                    enc.LoadArgument(0);
                    enc.Branch(ILOpCode.Brtrue_s, merge);
                    enc.OpCode(ILOpCode.Nop);
                    enc.MarkLabel(merge);
                    enc.OpCode(ILOpCode.Sub);
                    enc.OpCode(ILOpCode.Ret);
                }),
                new("Tick", b.MethodSig(false, 0, r => r.Type().Int32(), p => p.Int32()), Body: enc =>
                {
                    enc.OpCode(ILOpCode.Ldsfld);
                    enc.Token(count);
                    enc.LoadConstantI4(10);
                    enc.OpCode(ILOpCode.Mul);
                    enc.LoadArgument(0);
                    enc.OpCode(ILOpCode.Add);
                    enc.OpCode(ILOpCode.Dup);
                    enc.OpCode(ILOpCode.Stsfld);
                    enc.Token(count);
                    enc.OpCode(ILOpCode.Ret);
                })
            ], modulePath: "operands.mjs", staticFields: [("Count", b.Metadata.GetOrAddBlob(field))]);
        });

        var result = SharpJsCompiler.Compile(set);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        await Execute(result, set, """
            import { Run, Count } from "./operands.mjs";
            if (Run(true) !== 2 - 23 || Count !== 23) throw new Error("taken");
            if (Run(false) !== 232 - 2323 || Count !== 2323) throw new Error("fallthrough");
            """);
    }

    [Fact]
    public async Task Compile_FollowsILSpyWidthAdjustmentsInEitherPredecessorOrder()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("MixedWidths", b =>
        {
            var signature = b.MethodSig(false, 0, r => r.Type().Int64(), p => p.Boolean());
            b.AddStaticClass("", "Numbers", [
                new("NarrowFirst", signature, Body: enc => Sum(enc, true)),
                new("WideFirst", signature, Body: enc => Sum(enc, false))
            ], modulePath: "widths.mjs");
        });
        var result = SharpJsCompiler.Compile(set);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var methods = result.MethodTranslations.Where(m => m.Assembly == "MixedWidths").ToArray();
        Assert.Equal(2, methods.Length);
        Assert.All(methods, m => Assert.Contains(m.Warnings, w => w.Contains("Incompatible stack types")));
        await Execute(result, set, """
            import { NarrowFirst, WideFirst } from "./widths.mjs";
            for (const sum of [NarrowFirst, WideFirst]) {
                if (sum(true) !== 4294967297 || sum(false) !== 1) throw new Error("numeric merge");
            }
            """);

        static void Sum(InstructionEncoder enc, bool narrowFirst)
        {
            var alternate = enc.DefineLabel();
            var merge = enc.DefineLabel();
            enc.LoadArgument(0);
            enc.Branch(narrowFirst ? ILOpCode.Brtrue_s : ILOpCode.Brfalse_s, alternate);
            if (narrowFirst) enc.LoadConstantI4(-1);
            else enc.LoadConstantI8(4294967295);
            enc.Branch(ILOpCode.Br_s, merge);
            enc.MarkLabel(alternate);
            if (narrowFirst) enc.LoadConstantI8(4294967295);
            else enc.LoadConstantI4(-1);
            enc.MarkLabel(merge);
            enc.LoadConstantI4(2);
            enc.OpCode(ILOpCode.Add);
            enc.OpCode(ILOpCode.Ret);
        }
    }

    [Theory]
    [InlineData("FE")]                 // 截断的双字节操作码
    [InlineData("FEFF")]
    [InlineData("F8")]                 // 保留前缀
    [InlineData("24")]
    [InlineData("FE09FF")]             // ldarg 缺索引高字节
    [InlineData("2B")]                 // br.s
    [InlineData("38000000")]           // br
    [InlineData("45FF")]               // switch 缺计数
    [InlineData("45FFFFFFFF")]         // 目标数不能用有符号乘法核对
    [InlineData("450200000000000000")] // 声明两个目标，只有一个完整项
    [InlineData("20000000")]           // ldc.i4
    [InlineData("72000000")]           // ldstr
    [InlineData("7201000001")]         // ldstr 引用类型表
    [InlineData("2801000070")]         // call 引用 #US 堆
    [InlineData("28FFFFFF06")]         // 方法行号越界
    [InlineData("2802000002")]         // call 引用有效 TypeDef
    [InlineData("7E0100000A")]         // ldsfld 引用方法 MemberRef
    [InlineData("2901000006")]         // calli 需要 StandAloneSig
    [InlineData("72FFFFFF70")]         // 字符串偏移越界
    [InlineData("D000000000")]         // ldtoken 空句柄
    [InlineData("D0010000FF")]         // 非法表号
    public void Compile_InvalidInstruction_RejectsEntireBody(string hex)
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("Malformed", b => b.AddStaticClass("", "Api",
            [new("Broken", b.VoidMethodSig(false, 0), Body: enc =>
            {
                enc.OpCode(ILOpCode.Nop);
                enc.CodeBuilder.WriteBytes(Convert.FromHexString(hex));
            })], modulePath: "broken.js"));
        var result = SharpJsCompiler.Compile(set);
        Assert.False(result.Success);
        Assert.Empty(result.Files);
        Assert.Contains(result.Diagnostics, d => d.Id == DiagnosticIds.InvalidIL && d.Message.Contains("IL_0001"));
    }

    [Theory]
    [InlineData("2DFD")]             // brtrue.s IL_0000
    [InlineData("39FAFFFFFF")]       // brfalse IL_0000
    [InlineData("4500000000")]       // switch 无显式目标也需要默认后继
    public void Compile_ConditionalTransferRequiresFallthrough(string transfer)
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("Fallthrough", b => b.AddStaticClass("", "Api",
            [new("Broken", b.VoidMethodSig(false, 0), Body: enc =>
            {
                enc.LoadConstantI4(0);
                enc.CodeBuilder.WriteBytes(Convert.FromHexString(transfer));
            })], modulePath: "broken.js"));
        var result = SharpJsCompiler.Compile(set);
        Assert.False(result.Success);
        Assert.Empty(result.Files);
        Assert.Contains(result.Diagnostics, d => d.Id == DiagnosticIds.InvalidIL && d.Message.Contains("IL_0001"));
    }

    [Fact]
    public void RawSites_PreserveSignalingNaNsAndNegativeZero()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("Floats", b => b.AddStaticClass("", "Api",
            [new("Read", b.VoidMethodSig(false, 0), Body: enc =>
            {
                enc.OpCode(ILOpCode.Ldc_r4);
                enc.CodeBuilder.WriteInt32(0x7F800001);
                enc.OpCode(ILOpCode.Pop);
                enc.OpCode(ILOpCode.Ldc_r8);
                enc.CodeBuilder.WriteInt64(long.MinValue);
                enc.OpCode(ILOpCode.Pop);
                enc.OpCode(ILOpCode.Ret);
            })], modulePath: "floats.js"));
        var sites = new IlMethodBody(set.Main, MetadataTokens.MethodDefinitionHandle(1)).Instructions;
        Assert.Equal(0x7F800001, BitConverter.SingleToInt32Bits(sites[0].Single));
        Assert.Equal(long.MinValue, BitConverter.DoubleToInt64Bits(sites[2].Double));
    }

    [Fact]
    public void ReferenceSitesShareInstructionsAndConsumeConstraintsBeforeFiltering()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("References", b =>
        {
            var type = b.AddTypeRef(b.CoreLib, "System", "Int32");
            var target = b.AddMemberRef(type, "ToString", b.MethodSig(true, 0, r => r.Type().String()));
            b.AddStaticClass("", "Calls", [new("Read", b.VoidMethodSig(false, 0), Body: enc =>
            {
                // 只检查原始指令。第二处故意插入无令牌的指令，约束不能越过它。
                foreach (var adjacent in new[] { true, false })
                {
                    enc.OpCode(ILOpCode.Constrained);
                    enc.Token(type);
                    if (!adjacent) enc.OpCode(ILOpCode.Nop);
                    enc.OpCode(ILOpCode.Callvirt);
                    enc.Token(target);
                }
                enc.OpCode(ILOpCode.Ret);
            })], modulePath: "calls.js");
        });
        var body = new IlMethodBody(set.Main, MetadataTokens.MethodDefinitionHandle(1));
        Assert.Equal(4, body.ReferenceSites.Length);
        Assert.Same(body.Instructions[1], body.ReferenceSites[1]);
        Assert.Same(body.Instructions[4], body.ReferenceSites[3]);
        Assert.Equal(body.ReferenceSites[0].Entity, body.ReferenceSites[1].Constraint);
        Assert.True(body.ReferenceSites[3].Constraint.IsNil);
    }

    [Fact]
    public void RawSites_PreserveSignedConstantsUnsignedIndexesAndAbsoluteTargets()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("Operands", b => b.AddStaticClass("", "Api",
            [new("Read", b.VoidMethodSig(false, 0), Body: enc =>
            {
                enc.LoadConstantI4(-128);
                enc.OpCode(ILOpCode.Ldarg);
                enc.CodeBuilder.WriteUInt16(ushort.MaxValue);
                enc.OpCode(ILOpCode.Switch);
                enc.CodeBuilder.WriteUInt32(0);
                enc.OpCode(ILOpCode.Br_s);
                enc.CodeBuilder.WriteSByte(-13);
            })], modulePath: "operands.js"));
        var sites = new IlMethodBody(set.Main, MetadataTokens.MethodDefinitionHandle(1)).Instructions;
        Assert.Equal(-128, sites[0].Integer);
        Assert.Equal(65535, sites[1].Integer);
        Assert.Empty(sites[2].Targets);
        Assert.Equal(11, sites[2].NextOffset);
        Assert.Equal(0, sites[3].Integer);
    }

    [Fact]
    public async Task Compile_RefAnyTypeWithNullOperand_ThrowsAtTheUseSite()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("UnsupportedOpMod", b =>
            b.AddStaticClass("", "Boom",
            [
                new("UnsupportedOp", b.VoidMethodSig(false, 0), Body: enc =>
                {
                    enc.OpCode(ILOpCode.Ldnull);
                    enc.OpCode(ILOpCode.Refanytype);
                    enc.OpCode(ILOpCode.Ret);
                }),
            ], modulePath: "boom.js"));

        var result = SharpJsCompiler.Compile(set);

        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        await Execute(result, set, """
            import { UnsupportedOp } from "./boom.js";
            let error;
            try { UnsupportedOp(); } catch (e) { error = e; }
            if (error?.name !== "System.NullReferenceException") throw new Error("missing null check");
            """);
    }

    private static async Task Execute(CompilationResult result, AssemblySet set, string script)
    {
        var directory = Path.GetDirectoryName(set.Main.Path)!;
        result.WriteTo(directory);
        var path = Path.Combine(directory, "check.mjs");
        var token = TestContext.Current.CancellationToken;
        await File.WriteAllTextAsync(path, script, token);
        var node = await NodeHostClient.RunFileAsync(path, cancellationToken: token);
        Assert.True(node.ExitCode == 0, node.Stderr + "\n" + string.Join("\n", result.Files
            .Where(f => !result.GeneratedModules.Contains(f.RelativePath)).Select(f => f.Content)));
    }
}
