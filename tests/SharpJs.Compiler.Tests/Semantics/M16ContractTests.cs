using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using ICSharpCode.Decompiler.Metadata;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;
using Xunit;

namespace SharpJs.Compiler.Tests;

/// <summary>以 CLR 指令、运行时元数据和近似重载交叉核对编译器的规则来源。</summary>
public sealed class M16ContractTests
{
    [Fact]
    public void ConversionRulesCoverExactlyTheCilInstructionsAndIrKinds()
    {
        var instructions = Enum.GetValues<ILOpCode>().Where(op => op.GetDisplayName().StartsWith("conv.", StringComparison.Ordinal)).ToArray();
        var conversions = instructions.Select(op => NumericConversion.Decode(op) ??
            throw new InvalidOperationException(op.GetDisplayName())).ToArray();
        Assert.Equal(Enum.GetValues<IrConvKind>().Order(), conversions.Select(c => c.Kind).Order());
        foreach (var (op, conversion) in instructions.Zip(conversions))
        {
            Assert.Same(conversion, NumericConversion.For(conversion.Kind));
            Assert.Equal(op.GetDisplayName().Contains(".ovf.", StringComparison.Ordinal), conversion.Overflow);
            Assert.Equal(op.GetDisplayName().EndsWith(".un", StringComparison.Ordinal), conversion.UnsignedSource);
        }
        Assert.All(Enum.GetValues<ILOpCode>().Except(instructions), op => Assert.Null(NumericConversion.Decode(op)));
        Assert.Equal(IrConvKind.I8, NumericConversion.Select(PrimitiveTypeCode.UInt64, StackType.Int32, false, false));
        Assert.Equal(IrConvKind.OvfI8Un, NumericConversion.Select(PrimitiveTypeCode.Int64, StackType.Int32, true, true));
        Assert.Null(NumericConversion.Select(PrimitiveTypeCode.String, StackType.Object, false, false));
    }

    [Fact]
    public void BclBindingsExposeExplicitInterlockedAndSplitOverloads()
    {
        var bclMembers = WhiteList.Bcl.Members.Select(m => m.Signature).ToHashSet(StringComparer.Ordinal);
        Assert.Contains("generic<1> T System.Threading.Interlocked::CompareExchange(T&, T, T)", bclMembers);
        Assert.Contains("int32 System.Threading.Interlocked::CompareExchange(int32&, int32, int32)", bclMembers);
        Assert.DoesNotContain("int64 System.Threading.Interlocked::CompareExchange(int32&, int32, int32)", bclMembers);
        Assert.Contains("instance string[] System.String::Split(char, System.StringSplitOptions)", bclMembers);
        Assert.Contains("instance string[] System.String::Split(string[], System.StringSplitOptions)", bclMembers);
        Assert.DoesNotContain("instance string[] System.String::Split(string[], int32, System.StringSplitOptions)", bclMembers);
    }

    [Fact]
    public void NamedValueTypesAndDelegatesRequireTheDeclaredFrameworkIdentity()
    {
        using var fixture = new MetadataFixture();
        TypeReferenceHandle character = default, fakeCharacter = default, fakeCallback = default;
        using var set = fixture.OpenSingle("Business", builder =>
        {
            character = builder.AddTypeRef(builder.CoreLib, "System", "Char");
            var metadata = builder.Metadata;
            var other = metadata.AddAssemblyReference(metadata.GetOrAddString("System.Runtime"), new Version(11, 0),
                default, metadata.GetOrAddBlob(new byte[8]), 0, default);
            fakeCharacter = builder.AddTypeRef(other, "System", "Char");
            fakeCallback = builder.AddTypeRef(other, "System", "Action");
        });
        var formatter = new TypeNameFormatter(set);
        Assert.True(TypeFacts.IsValueType(set, set.Main.ReferenceType(character), formatter));
        Assert.False(TypeFacts.IsValueType(set, set.Main.ReferenceType(fakeCharacter), formatter));
        var callback = set.Main.ReferenceType(fakeCallback);
        Assert.False(TypeFacts.IsDelegateType(set, set.Main, callback, formatter));
        Assert.Null(TypeFacts.DelegateParameterCount(set, set.Main, callback, formatter));
    }

    [Theory]
    [InlineData("MulticastDelegate")]
    [InlineData("Delegate")]
    public void DelegateBasesAndInvokeSignaturesRequireTheirActualDefinitions(string baseName)
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("Callbacks", b =>
        {
            const System.Reflection.TypeAttributes type = System.Reflection.TypeAttributes.Public;
            var local = b.AddClass(type, "System", baseName, [], addModuleAttr: false);
            var framework = b.AddTypeRef(b.CoreLib, "System", baseName);
            var invoke = new AssemblyBuilder.MethodSpec("Invoke", b.VoidMethodSig(true, 0, p => p.Int32()),
                System.Reflection.MethodAttributes.Public);
            var other = new AssemblyBuilder.MethodSpec("Invoke", b.VoidMethodSig(false, 0));
            b.AddClass(type, "", "Business", [invoke], addModuleAttr: false, baseType: local);
            b.AddClass(type, "", "Callback", [other, invoke], addModuleAttr: false, baseType: framework);
            b.AddClass(type, "", "Ambiguous", [invoke, invoke with { Signature = b.VoidMethodSig(true, 0) }],
                addModuleAttr: false, baseType: framework);
        });
        var formatter = new TypeNameFormatter(set);
        void Check(string name, bool recognized, int? parameters)
        {
            Assert.True(set.Main.TryFindType(name, out var handle));
            var type = set.Main.DefinitionType(handle);
            Assert.Equal(recognized, TypeFacts.IsDelegateType(set, set.Main, type, formatter));
            Assert.Equal(parameters, TypeFacts.DelegateParameterCount(set, set.Main, type, formatter));
        }
        Check("Business", false, null);
        Check("Callback", true, 1);
        Check("Ambiguous", true, null);
    }

    [Theory]
    [InlineData("Business")]
    [InlineData("System.Private.CoreLib")]
    public void AClassWithTheSameNameAsAValueTypeKeepsItsReferenceRepresentation(string assemblyName)
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle(assemblyName, b =>
        {
            b.AddClass(System.Reflection.TypeAttributes.Public, "System", "Char", [], addModuleAttr: false);
            b.AddClass(System.Reflection.TypeAttributes.Public, "System", "Decimal", [], addModuleAttr: false);
        });
        var formatter = new TypeNameFormatter(set);
        foreach (var name in new[] { "System.Char", "System.Decimal" })
        {
            Assert.True(set.Main.TryFindType(name, out var handle));
            var type = set.Main.DefinitionType(handle);
            Assert.False(TypeFacts.IsValueType(set, type, formatter));
            Assert.False(FrameworkTypeInfo.IsCoreIdentity(set, set.Main, type, name));
            Assert.Equal(StackType.Object, IrBuilder.StackTypeOf(type));
        }
    }

    [Fact]
    public void FieldsFactoriesAndArrayShapesKeepDistinctContracts()
    {
        var bclMembers = WhiteList.Bcl.Members.ToDictionary(m => (m.TargetAssembly, m.Signature));
        Assert.Equal("System.Guid", bclMembers[(null, "ldsfld System.Guid System.Guid::Empty")].DefaultValueFor);
        Assert.True(bclMembers.ContainsKey((null, "ldsflda System.Guid System.Guid::Empty")));
        const string format = "string System.SR::Format(string, object)";
        Assert.NotEqual(bclMembers[("System.Private.CoreLib", format)].Implementation,
            bclMembers[("System.Net.Mail", format)].Implementation);
        Assert.Contains("instance !0 System.Linq.Expressions.Expression`1::Compile()", WhiteList.ExpressionFactories);
        Assert.Contains("instance !0 System.Linq.Expressions.Expression`1::Compile(bool)", WhiteList.ExpressionFactories);
        Assert.DoesNotContain("instance !0 System.Linq.Expressions.Expression`1::Compile(System.Runtime.CompilerServices.DebugInfoGenerator)",
            WhiteList.ExpressionFactories);
        using var set = AssemblySet.Open(typeof(object).Assembly.Location);
        var formatter = new TypeNameFormatter(set);
        var item = formatter.GetPrimitiveType(PrimitiveTypeCode.Int32);
        var array = formatter.GetSZArrayType(item);
        var byRef = formatter.GetByReferenceType(item);
        Assert.False(TypeShapeInfo.SameSignature(array, byRef));
        Assert.False(TypeShapeInfo.IsByReference(array, out _));
        Assert.False(TypeShapeInfo.TryGetArray(byRef, out _, out _));
        Assert.True(TypeShapeInfo.IsSZArray(array, out var element));
        Assert.Same(item, element);
        var matrix = formatter.GetArrayType(item, new ArrayShape(2, [], []));
        Assert.True(TypeShapeInfo.TryGetArray(matrix, out var matrixElement, out var rank));
        Assert.Same(item, matrixElement);
        Assert.Equal(2, rank);
        Assert.Equal("System.Int32[,]", TypeFacts.RuntimeTypeTag(matrix));
        Assert.False(TypeShapeInfo.IsSZArray(matrix, out _));
        Assert.Equal(StackType.ManagedRef, IrBuilder.StackTypeOf(byRef));
        Assert.Equal(StackType.NativeInt, IrBuilder.StackTypeOf(formatter.GetPointerType(item)));
        Assert.Equal(StackType.NativeInt, IrBuilder.StackTypeOf(formatter.GetFunctionPointerType(new(default, item, 1, 0, [item]))));
        Assert.Equal(StackType.Object, IrBuilder.StackTypeOf(new TypeInfo("System.Int32", TypeSource.Definition)));
        Assert.False(TypeShapeInfo.HasVectorShape(array with { Source = TypeSource.Reference }));
        var task = new TypeInfo("System.Threading.Tasks.Task<int32>", TypeSource.Other, GenericArgs: [item]);
        var valueTask = task with { Display = "System.Threading.Tasks.ValueTask<int32>" };
        Assert.True(SuspensionShape.Classify(task).IsTask);
        Assert.False(SuspensionShape.Classify(valueTask).IsTask);
        Assert.Equal(StateMachineKind.Async, SuspensionShape.Classify(valueTask).Kind);
        const ILOpCode store = ILOpCode.Stelem_i1;
        Assert.Equal("bool", MemoryAccess.ElementType(store, formatter.GetSZArrayType(
            formatter.GetPrimitiveType(PrimitiveTypeCode.Boolean))).Display);
        Assert.Equal("int8", MemoryAccess.ElementType(store, array).Display);
    }
}
