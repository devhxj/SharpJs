using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using Disguiser.Cil.Bindings;
using Disguiser.Cil.Diagnostics;
using Disguiser.Cil.Emit;
using Disguiser.Cil.Metadata;
using Xunit;

namespace Disguiser.Cil.Tests;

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
        Assert.Equal("(c).charCodeAt(0)", MarshallingTable.WrapInbound("c", charSpec));
        Assert.Equal("String.fromCharCode(c)", MarshallingTable.WrapOutbound("c", charSpec));

        var nintSpec = MarshallingTable.For(new TypeInfo("native int", TypeSource.Other));
        Assert.Equal("bigint", nintSpec.DtsType);
        Assert.Equal("0n", nintSpec.DefaultJsLiteral);
        Assert.Equal("BigInt.asIntN(64, x)", MarshallingTable.WrapInbound("x", nintSpec));

        var nuintSpec = MarshallingTable.For(new TypeInfo("native uint", TypeSource.Other));
        Assert.Equal("bigint", nuintSpec.DtsType);
        Assert.Equal("BigInt.asIntN(64, x)", MarshallingTable.WrapInbound("x", nuintSpec));
        Assert.Equal("BigInt.asUintN(64, x)", MarshallingTable.WrapOutbound("x", nuintSpec));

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
        var result = DisguiserCompiler.Compile(set, BindingTable.Default);

        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.DoesNotContain(result.Reachability.Methods, static m => m.Assembly.Name == "System.Private.CoreLib");
        Assert.Contains(result.Reachability.BoundReferences, static r => r.Binding.RuntimeExport == "String_Concat2");
        Assert.Contains(result.Files, static f => f.RelativePath == "runtime.mjs" && f.Content.Contains("(a ?? \"\") + (b ?? \"\")", StringComparison.Ordinal));
        Assert.Contains(result.Files, static f => f.RelativePath == "features/greetings.js" && f.Content.Contains("from \"../runtime.mjs\"", StringComparison.Ordinal));
    }

    [Fact]
    public void Compile_ExportedMethodOverload_ReportsDSG0008()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("OverloadMod", b =>
            b.AddStaticClass("", "Dup",
            [
                new("Foo", b.VoidMethodSig(false, 0), Body: AssemblyBuilder.RetBody),
                new("Foo", b.VoidMethodSig(false, 0, p => p.Int32()), Body: AssemblyBuilder.RetBody),
            ], modulePath: "dup.js"));

        var result = DisguiserCompiler.Compile(set);

        Assert.False(result.Success);
        Assert.Contains(result.Diagnostics, static d => d.Id == DiagnosticIds.ExportedMethodOverload && d.Severity == DiagnosticSeverity.Error);
    }

    [Fact]
    public void Compile_TypeDependentGenericExport_ReportsDSG0011()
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

        var result = DisguiserCompiler.Compile(set);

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

        var result = DisguiserCompiler.Compile(set);

        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Contains(result.Diagnostics, static d => d.Id == DiagnosticIds.ExportedGenericMethod && d.Severity == DiagnosticSeverity.Warning);
        Assert.Contains(result.Files, static f => f.RelativePath == "echo.js" && f.Content.Contains("export function Echo(arg0)", StringComparison.Ordinal));
        Assert.Contains(result.Files, static f => f.RelativePath == "echo.d.ts" && f.Content.Contains("export function Echo<T0>(arg0: T0): T0;", StringComparison.Ordinal));
    }

    [Fact]
    public void Compile_MultiBlockBranch_EmitsDispatcherLoopDeterministically()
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
        using (var set1 = AssemblySet.Open(path)) first = DisguiserCompiler.Compile(set1);
        using (var set2 = AssemblySet.Open(path)) second = DisguiserCompiler.Compile(set2);

        Assert.True(first.Success, string.Join("\n", first.Diagnostics));
        var js = Assert.Single(first.Files, static f => f.RelativePath == "choose.js").Content;
        Assert.Contains("while (true)", js, StringComparison.Ordinal);
        Assert.Contains("switch ($pc)", js, StringComparison.Ordinal);
        Assert.Equal(first.Files.Select(static f => (f.RelativePath, f.Content)), second.Files.Select(static f => (f.RelativePath, f.Content)));
    }

    [Fact]
    public void Compile_MergePointStackDepthMismatch_ReportsDSG0004()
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

        var result = DisguiserCompiler.Compile(set);

        Assert.False(result.Success);
        Assert.Contains(result.Diagnostics, static d => d.Id == DiagnosticIds.InvalidIL && d.Message.Contains("合并点栈深度不一致", StringComparison.Ordinal));
    }

    [Fact]
    public void Compile_UnsupportedOpcode_ReportsDSG0010()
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

        var result = DisguiserCompiler.Compile(set);

        Assert.False(result.Success);
        Assert.Contains(result.Diagnostics, static d => d.Id == DiagnosticIds.UnsupportedIL && d.Message.Contains("refanytype", StringComparison.Ordinal));
    }
}
