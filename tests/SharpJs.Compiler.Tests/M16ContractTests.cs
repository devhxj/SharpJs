using System.Collections.Immutable;
using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Il;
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
        var instructions = Enumerable.Range(0, 256).SelectMany(i => new[] { OpCodeTable.One((byte)i), OpCodeTable.Two((byte)i) })
            .OfType<IlOpCode>().Where(op => op.Mnemonic.StartsWith("conv.", StringComparison.Ordinal)).ToArray();
        var conversions = instructions.Select(op => NumericConversion.Decode(op.Mnemonic) ??
            throw new InvalidOperationException(op.Mnemonic)).ToArray();
        Assert.Equal(Enum.GetValues<IrConvKind>().Order(), conversions.Select(c => c.Kind).Order());
        foreach (var (op, conversion) in instructions.Zip(conversions))
        {
            Assert.Same(conversion, NumericConversion.For(conversion.Kind));
            Assert.Equal(op.Mnemonic.Contains(".ovf.", StringComparison.Ordinal), conversion.Overflow);
            Assert.Equal(op.Mnemonic.EndsWith(".un", StringComparison.Ordinal), conversion.UnsignedSource);
        }
        Assert.Null(NumericConversion.Decode("conv.ovf.r8"));
        Assert.Equal(IrConvKind.I8, NumericConversion.Select(PrimitiveTypeCode.UInt64, StackType.Int32, false, false));
        Assert.Equal(IrConvKind.OvfI8Un, NumericConversion.Select(PrimitiveTypeCode.Int64, StackType.Int32, true, true));
        Assert.Null(NumericConversion.Select(PrimitiveTypeCode.String, StackType.Object, false, false));
    }

    [Fact]
    public void SpecializationsUnifyTheReferenceValueAndResult()
    {
        const string open = "generic<1> !!0 System.Threading.Interlocked::CompareExchange(!!0&, !!0, !!0)";
        Assert.True(SignatureTemplate.TryParse(open, true, out var pattern));
        Assert.Equal(RuntimeOp.BclInterlockedCompareExchange, WhiteList.Runtime.CilCalls[open].Operation);
        bool Accept(string signature)
        {
            Assert.True(SignatureTemplate.TryParse(signature, false, out var candidate));
            Assert.False(pattern.TryMatch(candidate, out _, out _));
            return pattern.MatchesSpecialization(candidate);
        }
        const string valid = "int32 System.Threading.Interlocked::CompareExchange(int32&, int32, int32)";
        Assert.True(Accept(valid));
        Assert.Equal(WhiteList.Runtime.CilCalls[open], WhiteList.Runtime.CilCalls[valid]);
        Assert.False(Accept("int64 System.Threading.Interlocked::CompareExchange(int32&, int32, int32)"));
        Assert.False(Accept("int32 System.Threading.Interlocked::CompareExchange(int32, int32, int32)"));
        Assert.False(Accept("int32 System.Threading.Interlocked::CompareExchange(int32&, int64, int32)"));
    }

    [Fact]
    public void DefaultsAreCheckedAgainstTheImplementationBeforeEmission()
    {
        using var set = AssemblySet.Open(typeof(Runtime.RuntimeModule).Assembly.Location);
        var formatter = new TypeNameFormatter(set);
        var reader = set.Main.Metadata;
        var method = reader.GetMethodDefinition(reader.MethodDefinitions.Single(h =>
            reader.StringComparer.Equals(reader.GetMethodDefinition(h).Name, nameof(Runtime.RuntimeModule.SplitChar))));
        const string key = "instance string[] System.String::Split(char, System.StringSplitOptions)";
        static DecodedAttribute Attribute(int index, object value) => new(0, "", [], true,
            ImmutableDictionary<string, object?>.Empty.Add("InsertAt", index).Add("Defaults", new[] { value }));
        var valid = Attribute(2, int.MaxValue);
        Assert.Equal(new CilDefaults(2, int.MaxValue, null), WhiteList.Runtime.CilCalls[key].Defaults);
        Assert.Equal(WhiteList.Runtime.CilCalls[key].Defaults, CilDefaults.Read(valid, key, false, false, method, formatter));
        Assert.Throws<InvalidDataException>(() => CilDefaults.Read(valid, key, true, false, method, formatter));
        Assert.Throws<InvalidDataException>(() => CilDefaults.Read(valid, key, false, true, method, formatter));
        Assert.Throws<InvalidDataException>(() => CilDefaults.Read(Attribute(2, false), key, false, false, method, formatter));
        Assert.Throws<InvalidDataException>(() => CilDefaults.Read(Attribute(-1, 0), key, false, false, method, formatter));
        Assert.Throws<InvalidDataException>(() => CilDefaults.Read(Attribute(4, 0), key, false, false, method, formatter));
        Assert.DoesNotContain("instance string[] System.String::Split(string[], System.StringSplitOptions)", WhiteList.Runtime.CilCalls.Keys);
    }

    [Fact]
    public void FieldsFactoriesAndArrayShapesKeepDistinctContracts()
    {
        Assert.Equal(RuntimeOp.BclGuidEmpty, WhiteList.Runtime.CilFields["System.Guid System.Guid::Empty"]);
        Assert.Contains("instance !0 System.Linq.Expressions.Expression`1::Compile()", WhiteList.ExpressionFactories);
        Assert.DoesNotContain("instance !0 System.Linq.Expressions.Expression`1::Compile(bool)", WhiteList.ExpressionFactories);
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
        Assert.Equal(StackType.Object, IrBuilder.StackTypeOf(new TypeInfo("System.Int32", TypeSource.Definition)));
        Assert.False(TypeShapeInfo.HasVectorShape(array with { Source = TypeSource.Reference }));
        var task = new TypeInfo("System.Threading.Tasks.Task<int32>", TypeSource.Other, GenericArgs: [item]);
        var valueTask = task with { Display = "System.Threading.Tasks.ValueTask<int32>" };
        Assert.True(SuspensionShape.Classify(task).IsTask);
        Assert.False(SuspensionShape.Classify(valueTask).IsTask);
        Assert.Equal(StateMachineKind.Async, SuspensionShape.Classify(valueTask).Kind);
        var store = Assert.IsType<IlOpCode>(OpCodeTable.One((byte)System.Reflection.Emit.OpCodes.Stelem_I1.Value));
        Assert.Equal("bool", MemoryAccess.ElementType(store, formatter.GetSZArrayType(
            formatter.GetPrimitiveType(PrimitiveTypeCode.Boolean))).Display);
        Assert.Equal("int8", MemoryAccess.ElementType(store, array).Display);
    }
}
