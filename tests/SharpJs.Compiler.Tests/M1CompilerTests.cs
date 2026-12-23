using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using Acornima;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class M1CompilerTests
{
    [Theory]
    [InlineData("default", "$default")]
    [InlineData("class", "$class")]
    [InlineData("arguments", "$arguments")]
    [InlineData("__set_Counter", "$__set_Counter")]
    [InlineData("$pc", "$$pc")]
    [InlineData("$type", "$$type")]
    [InlineData("Foo<T>", "Foo_3CT_3E")]
    [InlineData("A/B", "A_2FB")]
    public void JsNaming_EscapesReservedWordsPrefixesAndSpecialChars(string raw, string expected)
    {
        Assert.Equal(expected, JsNaming.EscapeIdentifier(raw));
    }

    [Theory]
    [InlineData("features/greetings.js", "runtime.mjs", "../runtime.mjs")]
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
        Assert.Equal("bigint", nintSpec.DtsType);
        Assert.Equal(ValueKind.NativeInt, nintSpec.Kind);

        var nuintSpec = MarshallingTable.For(new TypeInfo("native uint", TypeSource.Other));
        Assert.Equal("bigint", nuintSpec.DtsType);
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

        using var set = AssemblySet.Open(path, [Path.GetDirectoryName(path)!, AssemblySet.FrameworkDirectory]);
        var result = SharpJsCompiler.Compile(set);

        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.DoesNotContain(result.Reachability.Methods, static m => m.Assembly.Name == "System.Private.CoreLib");
        var concatExport = JsNaming.HashName("string System.String::Concat(string, string)");
        Assert.Contains(result.Reachability.BoundReferences, r => r.Binding.RuntimeExport == concatExport);
        Assert.Contains(result.Files, f =>
            f.RelativePath == BindingTable.SelfHostedModulePath &&
            f.Content.Contains($"export function {concatExport}(", StringComparison.Ordinal) &&
            f.Content.Contains(" * string System.String::Concat(string, string)\n", StringComparison.Ordinal) &&
            f.Content.Contains("return (a ?? \"\") + (b ?? \"\");", StringComparison.Ordinal));
        Assert.DoesNotContain(result.Files, static f => f.RelativePath == BindingTable.RuntimeModulePath);
        var moduleJs = Assert.Single(result.Files, static f => f.RelativePath == "features/greetings.js").Content;
        Assert.Contains("from \"../__bindings.js\"", moduleJs, StringComparison.Ordinal);
        var alias = JsNaming.HashName("../__bindings.js\0" + concatExport);
        Assert.Contains($"{concatExport} as {alias} }}", moduleJs, StringComparison.Ordinal);
        Assert.Contains($"return {alias}(\"Hello, \", arg0);", moduleJs, StringComparison.Ordinal);
    }

    [Fact]
    public void Compile_FieldAndMethodWithSameEncodedName_DoesNotEmitInvalidModule()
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
        Assert.Empty(result.Files);
        Assert.Contains(result.Diagnostics, d => d.Id == DiagnosticIds.ExportedMethodOverload && d.Message.Contains("_3BB", StringComparison.Ordinal));
    }

    [Fact]
    public void Compile_ExportedMethodOverload_ReportsSJS0008()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("OverloadMod", b =>
            b.AddStaticClass("", "Dup",
            [
                new("Foo", b.VoidMethodSig(false, 0), Body: AssemblyBuilder.RetBody),
                new("Foo", b.VoidMethodSig(false, 0, p => p.Int32()), Body: AssemblyBuilder.RetBody),
            ], modulePath: "dup.js"));

        var result = SharpJsCompiler.Compile(set);

        Assert.False(result.Success);
        Assert.Contains(result.Diagnostics, static d => d.Id == DiagnosticIds.ExportedMethodOverload && d.Severity == DiagnosticSeverity.Error);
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
        Assert.Contains(result.Diagnostics, static d => d.Id == DiagnosticIds.UnsupportedGenericExport && d.Severity == DiagnosticSeverity.Error);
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
        Assert.Contains(result.Files, static f => f.RelativePath == "echo.d.ts" && f.Content.Contains("export function Echo<T0>(arg0: T0): T0;", StringComparison.Ordinal));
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
        Assert.Contains("if (s0)", js, StringComparison.Ordinal);
        Assert.Contains("return 1;", js, StringComparison.Ordinal);
        Assert.Contains("return 0;", js, StringComparison.Ordinal);
        Assert.DoesNotContain("$pc", js, StringComparison.Ordinal);
        Assert.Equal(first.Files.Select(static f => (f.RelativePath, f.Content)), second.Files.Select(static f => (f.RelativePath, f.Content)));
    }

    [Fact]
    public void Compile_MergePointStackDepthMismatch_ReportsSJS0004()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("BadMergeMod", b =>
            b.AddStaticClass("", "Bad",
            [
                new("Mismatch", b.VoidMethodSig(false, 0, p => p.Boolean()), Body: enc =>
                {
                    var merge = enc.DefineLabel();
                    enc.OpCode(ILOpCode.Ldarg_0);
                    enc.Branch(ILOpCode.Brtrue_s, merge);
                    enc.OpCode(ILOpCode.Ldc_i4_1);
                    enc.MarkLabel(merge);
                    enc.OpCode(ILOpCode.Ret);
                }),
            ], modulePath: "bad.js"));

        var result = SharpJsCompiler.Compile(set);

        Assert.False(result.Success);
        Assert.Contains(result.Diagnostics, static d => d.Id == DiagnosticIds.InvalidIL && d.Message.Contains("合并点栈深度不一致", StringComparison.Ordinal));
    }

    [Fact]
    public void Compile_UnsupportedOpcode_ReportsSJS0010()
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

        Assert.False(result.Success);
        Assert.Contains(result.Diagnostics, static d => d.Id == DiagnosticIds.UnsupportedIL && d.Message.Contains("refanytype", StringComparison.Ordinal));
    }
}
