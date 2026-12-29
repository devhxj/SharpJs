using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class SharedSemanticsTests : TranslationTest
{
    [Fact]
    public void RawStackDeclarationsMatchFrameworkMetadataBeforeSubstitution()
    {
        using var set = AssemblySet.Open(typeof(object).Assembly.Location);
        var assemblies = new[] { set.Main };
        var formatter = new TypeNameFormatter(set);
        Assert.All(WhiteList.Bcl.Members.Where(row => row.RawStack), row =>
        {
            var key = row.Signature;
            Assert.True(SignatureTemplate.TryParse(key, false, out var parsed), key);
            var owner = parsed.DeclaringType.Base;
            var assembly = Assert.Single(assemblies, a => a.TryFindType(owner, out _));
            Assert.True(assembly.TryFindType(owner, out var type), owner);
            var metadata = assembly.Metadata;
            // MemberRef 可以用派生类引用继承的成员，例如 Type.Name 声明于 MemberInfo。
            while (!type.IsNil)
            {
                var definition = metadata.GetTypeDefinition(type);
                foreach (var handle in definition.GetMethods())
                {
                    var method = metadata.GetMethodDefinition(handle);
                    if (!metadata.StringComparer.Equals(method.Name, parsed.MethodName)) continue;
                    var signature = method.DecodeSignature(formatter, Instantiation.Empty);
                    if (key == Naming.MethodSignatureText(signature, owner + "::" + parsed.MethodName)) return;
                }
                if (definition.BaseType.Kind != System.Reflection.Metadata.HandleKind.TypeDefinition ||
                    parsed.MethodName == ".ctor") break;
                type = (System.Reflection.Metadata.TypeDefinitionHandle)definition.BaseType;
            }
            Assert.Fail(key);
        });
    }

    [Theory]
    [InlineData("System.Array.Copy(a, b, 1)", "void System.Array::Copy(System.Array, System.Array, int32)")]
    [InlineData("_ = a.GetLength(0)", "instance int32 System.Array::GetLength(int32)")]
    [InlineData("_ = new System.DateTime(2024, 2, 29)", "instance void System.DateTime::.ctor(int32, int32, int32)")]
    [InlineData("_ = System.Threading.Interlocked.Exchange(ref a[0], 1)", "int32 System.Threading.Interlocked::Exchange(int32&, int32)")]
    [InlineData("_ = System.Guid.Empty", "ldsfld System.Guid System.Guid::Empty")]
    public void ExplicitRefusalWinsOverRuntimeMapping(string statement, string signature)
    {
        var directory = Directory.CreateTempSubdirectory("sharpjs-refusal-");
        try
        {
            var dll = Path.Combine(directory.FullName, "Probe.dll");
            EmitAssembly(dll, $$"""
                [SharpJs.Web.ESModule("probe.js")]
                public static class Probe
                {
                    public static void Run(int[] a, int[] b) { {{statement}}; }
                }
                """);
            using var set = AssemblySet.Open(dll, [directory.FullName, AssemblySet.FrameworkDirectory]);
            var table = new BindingTable([new BindingEntry(signature, "", "RefusalProbe", Kind: BindingKind.Reject)]);
            var result = ProducerFixture.Compile(set, table);
            Assert.False(result.Success);
            Assert.Empty(result.Files);
            Assert.Contains(result.Diagnostics, d => d.Id == DiagnosticIds.UnmappedApi &&
                d.Message.Contains(signature) && d.Message.Contains("RefusalProbe"));
        }
        finally { directory.Delete(true); }
    }

    [Fact]
    public void GeneratedCallsMatchRuntimeDeclarationsAndKeepOverloadsSeparate()
    {
        using var set = AssemblySet.Open(typeof(SharpJs.BCL.RuntimeModule).Assembly.Location);
        var (declarations, _) = BindingDeclarationReader.Read(set.Main, new TypeNameFormatter(set));
        var rows = WhiteList.Bcl.Members;
        Assert.NotEmpty(declarations.Modules);
        Assert.Equal(declarations.Modules.Count, WhiteList.Bcl.Modules.Count);
        foreach (var (source, generated) in declarations.Modules.Zip(WhiteList.Bcl.Modules))
        {
            Assert.Equal(source.TypeToken, generated.TypeToken);
            Assert.Equal(source.Path, generated.Path);
            Assert.Equal(source.Names, generated.Names);
        }
        Assert.Equal(declarations.Operations.OrderBy(o => o.Key), WhiteList.Bcl.Operations.OrderBy(o => o.Key));
        Assert.Equal(declarations.Members.OrderBy(r => r.Signature, StringComparer.Ordinal), rows);
        var calls = rows.Where(r => r.Kind == BindingKind.Import && r.Operation != null).ToDictionary(r => r.Signature, r => r.Operation);
        Assert.All(calls.Keys, signature => Assert.True(SignatureTemplate.TryParse(signature, false, out _), signature));

        Assert.Equal(RuntimeOp.MonitorEnter, calls["void System.Threading.Monitor::Enter(object, bool&)"]);
        Assert.Equal(RuntimeOp.MonitorAcquire, calls["void System.Threading.Monitor::Enter(object)"]);

        var bclMembers = rows.Select(m => m.Signature).ToHashSet(StringComparer.Ordinal);
        Assert.Contains("void System.Array::Copy(System.Array, int32, System.Array, int32, int32)", bclMembers);
        Assert.DoesNotContain("void System.Array::Copy(System.Array, System.Array, int64)", bclMembers);
    }

    [Theory]
    [InlineData("bool", "System.Boolean", 1, "u1", null, "Array<boolean>")]
    [InlineData("char", "System.Char", 2, "u2", "Uint16Array", "Uint16Array")]
    [InlineData("uint32", "System.UInt32", 4, "i4", "Uint32Array", "Uint32Array")]
    [InlineData("native int", "System.IntPtr", 8, "i64", "BigInt64Array", "BigInt64Array")]
    [InlineData("float32", "System.Single", 4, "f32", "Float32Array", "Float32Array")]
    [InlineData("string", "System.String", 0, "ref", null, "Array<string>")]
    public void ArrayLayoutAndDeclarationAgree(string keyword, string tag, int width, string coercion,
        string? constructor, string declaration)
    {
        var element = new TypeInfo(keyword, TypeSource.Other);
        Assert.Equal(tag, TypePlan.RuntimeTypeTag(element));
        Assert.Equal(width, MemoryLayout.ElementSize(tag));
        Assert.Equal(coercion, PrimitiveStorage.FromTag(tag).LoadCoercion);
        Assert.Equal(constructor, PrimitiveStorage.FromTag(tag).TypedArray);
        var array = new TypeInfo(keyword + "[]", TypeSource.Other, GenericArgs: [element]);
        Assert.Equal(declaration, MarshallingTable.For(array).DtsType);
        Assert.Equal(tag + "[]", TypePlan.RuntimeTypeTag(array));
    }

    [Fact]
    public void OnlyOuterIteratorDefinitionControlsCursorReuse()
    {
        var inner = new TypeInfo("System.Collections.Generic.IEnumerable<int32>", TypeSource.Other,
            GenericArgs: [new TypeInfo("int32", TypeSource.Other)]);
        var cursor = new TypeInfo($"System.Collections.Generic.IEnumerator<{inner.Display}>", TypeSource.Other,
            GenericArgs: [inner]);
        Assert.False(SuspensionShape.Classify(cursor).Reusable);
        Assert.Equal("IterableIterator", MarshallingTable.IteratorInterface(SuspensionShape.Classify(cursor)));
        Assert.True(SuspensionShape.Classify(inner).Reusable);
        Assert.Null(SuspensionShape.Classify(cursor with { Display = $"Custom.IEnumerator<{inner.Display}>" }).Kind);
        Assert.Null(SuspensionShape.Classify(cursor with { Display = cursor.Display + "[]" }).Kind);
        Assert.Throws<ArgumentException>(() => MarshallingTable.IteratorInterface(default));
    }

    [Fact]
    public void GeneratedLocalFunctionsKeepTheirOwnerAndDiscriminator()
    {
        Assert.Equal("$local$Outer$Read$0_1", GeneratedNames.Method("<Outer>g__Read|0_1"));
        Assert.Equal("$local$Outer$Read$0_2", GeneratedNames.Method("<Outer>g__Read|0_2"));
        Assert.Equal("<Outer>g__Read", GeneratedNames.Method("<Outer>g__Read"));
        Assert.Equal("Other>g__Read|1", GeneratedNames.Method("Other>g__Read|1"));
        Assert.True(CompilerGeneratedName.IsDisplayClass(new("N.Owner/<>c__DisplayClass1_0", TypeSource.Other)));
        Assert.False(CompilerGeneratedName.IsDisplayClass(new("N.Owner/<>c__DisplayClass1_0/Child", TypeSource.Other)));
    }

    [Fact]
    public void NativeYieldRequiresEveryElidedBinding()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("YieldProbe", b => b.AddStaticClass("", "Ops", [], modulePath: "m.js"));
        var diagnostics = new List<Diagnostic>();
        var table = BindingScanner.LoadBuiltIns(set, diagnostics);
        Assert.Empty(diagnostics);
        Assert.True(YieldProtocol.IsIntact(table));
        Assert.False(YieldProtocol.IsIntact(BindingTable.Default));

        const string awaitable = "System.Runtime.CompilerServices.YieldAwaitable";
        const string awaiter = awaitable + "/YieldAwaiter";
        string[] signatures = [
            awaitable + " System.Threading.Tasks.Task::Yield()",
            "instance " + awaiter + " " + awaitable + "::GetAwaiter()",
            "instance bool " + awaiter + "::get_IsCompleted()",
            "instance void " + awaiter + "::GetResult()"
        ];
        foreach (var signature in signatures)
        {
            var custom = new BindingEntry(signature, "", "User override", Kind: BindingKind.Inline,
                InlineTemplate: "globalThis.observe()");
            Assert.False(YieldProtocol.IsIntact(table.Merge([custom])), signature);
        }
        Assert.True(YieldProtocol.IsIntact(table));
    }

    [Fact]
    public void ExpansionPreservesOperandOrderAndReusesTheLatestResult()
    {
        // One CIL site. Two equal operations have distinct result identities.
        // The final call consumes the overwritten slot twice, then the other result.
        var method = new IrMethod
        {
            DisplayName = "Expand", JsName = "Expand", IsInstance = false, IsConstructor = false,
            GenericParameterCount = 0, ReturnType = TypeInfo.Void, ReturnMarshal = MarshallingTable.For(TypeInfo.Void),
            Parameters = [], Locals = [], MaxStackSlots = 4,
            Blocks = [new IrBlock(0, 0, [
                new IrBinary(2, StackType.Int32, IrBinaryOp.Sub, 1, 0),
                new IrBinary(1, StackType.Int32, IrBinaryOp.Sub, 1, 0),
                new IrRuntimeCall(null, null, RuntimeOp.StElem, [1, 1, 2]),
                new IrNewException(0, ["System.Exception"], "", 1, null, 0)
            ], new IrReturn(null)) { InstructionOffsets = [0, 0, 0, 1] }]
        };
        var bound = new BoundMethod(method, null);
        var site = bound.Sites[0];
        Assert.NotSame(site[0], site[1]);
        Assert.Equal([1, 0], bound.Arguments[site[0]]);
        Assert.Equal([1, 0], bound.Arguments[site[1]]);
        Assert.Equal([-2, -2, -1], bound.Arguments[site[2]]);
        Assert.Equal([1, 0], bound.Arguments[Assert.Single(bound.Sites[1])]);
    }
}
