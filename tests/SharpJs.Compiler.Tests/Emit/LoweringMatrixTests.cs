using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class LoweringMatrixTests
{
    private static IrMethod Lower(Action<AssemblyBuilder, InstructionEncoder> emit)
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("OpCases", b =>
            b.AddStaticClass("", "Ops", [new("Case", b.VoidMethodSig(false, 0), Body: enc => emit(b, enc))],
                modulePath: "ops.js"));
        var diagnostics = new List<Diagnostic>();
        var method = IrBuilder.Build(set, null, set.Main, new Dictionary<(int, int), Modules.ModuleRecord>(),
            MetadataTokens.MethodDefinitionHandle(1), new TypeNameFormatter(set), BindingTable.Default, diagnostics);
        Assert.True(method is not null, string.Join("\n", diagnostics));
        Assert.Empty(diagnostics);
        return method;
    }

    [Theory]
    [InlineData("SByte", "Int8Array", "i1", StackType.Int32)]
    [InlineData("Byte", "Uint8Array", "u1", StackType.Int32)]
    [InlineData("Boolean", null, "u1", StackType.Int32)]
    [InlineData("Int16", "Int16Array", "i2", StackType.Int32)]
    [InlineData("UInt16", "Uint16Array", "u2", StackType.Int32)]
    [InlineData("Char", "Uint16Array", "u2", StackType.Int32)]
    [InlineData("Int32", "Int32Array", "i4", StackType.Int32)]
    [InlineData("UInt32", "Uint32Array", "i4", StackType.Int32)]
    [InlineData("Int64", "BigInt64Array", "i64", StackType.Int64)]
    [InlineData("UInt64", "BigUint64Array", "i64", StackType.Int64)]
    [InlineData("IntPtr", "Float64Array", "native", StackType.NativeInt)]
    [InlineData("UIntPtr", "Float64Array", "native", StackType.NativeInt)]
    [InlineData("Single", "Float32Array", "f32", StackType.Float64)]
    [InlineData("Double", "Float64Array", "f64", StackType.Float64)]
    [InlineData("String", null, "ref", StackType.Object)]
    public void ArrayToken_SelectsStorageAndReadCoercion(string name, string? ctor, string coercion, StackType stack)
    {
        var method = Lower((b, enc) =>
        {
            var element = b.AddTypeRef(b.CoreLib, "System", name);
            enc.LoadConstantI4(1);
            enc.OpCode(ILOpCode.Newarr);
            enc.Token(element);
            enc.OpCode(ILOpCode.Dup);
            enc.LoadConstantI4(0);
            enc.OpCode(ILOpCode.Ldelem);
            enc.Token(element);
            enc.OpCode(ILOpCode.Pop);
            enc.OpCode(ILOpCode.Dup);
            enc.LoadConstantI4(0);
            enc.OpCode(ILOpCode.Ldelema);
            enc.Token(element);
            enc.OpCode(ILOpCode.Dup);
            if (name != "String")
            {
                enc.OpCode(ILOpCode.Initobj);
                enc.Token(element);
                enc.OpCode(ILOpCode.Dup);
            }
            enc.OpCode(ILOpCode.Ldobj);
            enc.Token(element);
            enc.OpCode(ILOpCode.Stobj);
            enc.Token(element);
            enc.LoadConstantI4(0);
            enc.LoadConstantI4(1);
            enc.OpCode(ILOpCode.Newarr);
            enc.Token(element);
            enc.LoadConstantI4(0);
            enc.OpCode(ILOpCode.Ldelem);
            enc.Token(element);
            enc.OpCode(ILOpCode.Stelem);
            enc.Token(element);
            enc.OpCode(ILOpCode.Ret);
        });
        var ops = Assert.Single(method.Blocks).Ops;
        Assert.Equal(2, ops.OfType<IrNewArray>().Count());
        Assert.All(ops.OfType<IrNewArray>(), a => Assert.Equal(ctor, a.Layout.TypedArrayCtor));
        Assert.Equal(2, ops.OfType<IrLoadElem>().Count());
        Assert.All(ops.OfType<IrLoadElem>(), read =>
        {
            Assert.Equal(coercion, read.CoerceKind);
            Assert.Equal(stack, read.Type);
        });
        Assert.Equal(stack, Assert.Single(ops.OfType<IrLoadIndirect>()).Type);
        Assert.Equal(name == "String" ? 1 : 2, ops.OfType<IrStoreIndirect>().Count());
        Assert.False(Assert.Single(ops.OfType<IrStoreElem>()).CloneStruct);
    }

    [Fact]
    public void ConversionOpcodesRetainSignednessOverflowModeAndTargetWidth()
    {
        var conversions = Enum.GetValues<ILOpCode>().Where(op => op.ToString().StartsWith("Conv_", StringComparison.Ordinal)).ToArray();
        var method = Lower((_, enc) =>
        {
            foreach (var code in conversions)
            {
                enc.LoadConstantI4(7);
                enc.OpCode(code);
                enc.OpCode(ILOpCode.Pop);
            }
            enc.OpCode(ILOpCode.Ret);
        });
        var ops = Assert.Single(method.Blocks).Ops.OfType<IrConv>().ToArray();
        Assert.Equal(Enum.GetValues<IrConvKind>().Length, ops.Length);
        foreach (var (code, op) in conversions.Zip(ops))
        {
            var suffix = code.ToString()[5..].Replace("_", "", StringComparison.Ordinal);
            Assert.Equal(suffix, op.Kind.ToString(), ignoreCase: true);
            var width = suffix.Replace("ovf", "", StringComparison.OrdinalIgnoreCase)
                .Replace("un", "", StringComparison.OrdinalIgnoreCase).ToUpperInvariant();
            Assert.Equal(width switch
            {
                "I" or "U" => StackType.NativeInt,
                "I8" or "U8" => StackType.Int64,
                "R4" or "R8" or "R" => StackType.Float64,
                _ => StackType.Int32
            }, op.TargetType);
        }
    }

    [Theory]
    [InlineData(ILOpCode.Beq, ILOpCode.Beq_s, IrCmpKind.Eq)]
    [InlineData(ILOpCode.Bne_un, ILOpCode.Bne_un_s, IrCmpKind.NeUn)]
    [InlineData(ILOpCode.Bge, ILOpCode.Bge_s, IrCmpKind.Ge)]
    [InlineData(ILOpCode.Bge_un, ILOpCode.Bge_un_s, IrCmpKind.GeUn)]
    [InlineData(ILOpCode.Bgt, ILOpCode.Bgt_s, IrCmpKind.Gt)]
    [InlineData(ILOpCode.Bgt_un, ILOpCode.Bgt_un_s, IrCmpKind.GtUn)]
    [InlineData(ILOpCode.Ble, ILOpCode.Ble_s, IrCmpKind.Le)]
    [InlineData(ILOpCode.Ble_un, ILOpCode.Ble_un_s, IrCmpKind.LeUn)]
    [InlineData(ILOpCode.Blt, ILOpCode.Blt_s, IrCmpKind.Lt)]
    [InlineData(ILOpCode.Blt_un, ILOpCode.Blt_un_s, IrCmpKind.LtUn)]
    public void BranchEncodingsSharePredicateAndSuccessorOrder(ILOpCode wide, ILOpCode compact, IrCmpKind predicate)
    {
        foreach (var code in new[] { wide, compact })
        {
            var method = Lower((_, enc) =>
            {
                var label = enc.DefineLabel();
                enc.LoadConstantI4(-1);
                enc.LoadConstantI4(2);
                enc.Branch(code, label);
                enc.OpCode(ILOpCode.Ret);
                enc.MarkLabel(label);
                enc.OpCode(ILOpCode.Ret);
            });
            Assert.Equal(3, method.Blocks.Length);
            var branch = Assert.IsType<IrBranchCmp>(method.Blocks[0].Terminator);
            Assert.Equal(predicate, branch.Kind);
            Assert.Equal(2, branch.TrueBlockId);
            Assert.Equal(1, branch.FalseBlockId);
            Assert.Equal(0, branch.LeftSlot);
            Assert.Equal(1, branch.RightSlot);
        }
    }
}
