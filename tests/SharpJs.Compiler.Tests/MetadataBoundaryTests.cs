using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class MetadataBoundaryTests
{
    private static readonly (PrimitiveTypeCode Code, string Name, StackType Stack)[] Primitives =
    [
        (PrimitiveTypeCode.Boolean, "bool", StackType.Int32),
        (PrimitiveTypeCode.Char, "char", StackType.Int32),
        (PrimitiveTypeCode.SByte, "int8", StackType.Int32),
        (PrimitiveTypeCode.Byte, "uint8", StackType.Int32),
        (PrimitiveTypeCode.Int16, "int16", StackType.Int32),
        (PrimitiveTypeCode.UInt16, "uint16", StackType.Int32),
        (PrimitiveTypeCode.Int32, "int32", StackType.Int32),
        (PrimitiveTypeCode.UInt32, "uint32", StackType.Int32),
        (PrimitiveTypeCode.Int64, "int64", StackType.Int64),
        (PrimitiveTypeCode.UInt64, "uint64", StackType.Int64),
        (PrimitiveTypeCode.IntPtr, "native int", StackType.NativeInt),
        (PrimitiveTypeCode.UIntPtr, "native uint", StackType.NativeInt),
        (PrimitiveTypeCode.Single, "float32", StackType.Float64),
        (PrimitiveTypeCode.Double, "float64", StackType.Float64),
    ];

    [Fact]
    public void PrimitiveSignaturesAndMetadataTokensAgree()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("Primitive", b => b.AddStaticClass("", "Ops", [], modulePath: "m.js"));
        var formatter = new TypeNameFormatter(set);
        foreach (var (code, name, stack) in Primitives)
        {
            var type = formatter.GetPrimitiveType(code);
            Assert.Equal(name, type.Display);
            Assert.Equal(stack, IrBuilder.StackTypeOf(type));
            Assert.True(TypePlan.IsPrimitiveValueType(type));
            var tokenType = new TypeInfo("System." + code, TypeSource.Other);
            Assert.Equal(tokenType.Display, TypePlan.RuntimeTypeTag(type));
            Assert.True(TypePlan.IsPrimitiveValueType(tokenType));
            Assert.False(TypePlan.IsStructType(set, tokenType, formatter));
            Assert.Equal(stack, IrBuilder.StackTypeOf(tokenType));
            Assert.Equal(MarshallingTable.For(type), MarshallingTable.For(tokenType));
        }
        Assert.Equal("typedref", formatter.GetPrimitiveType(PrimitiveTypeCode.TypedReference).Display);
        Assert.Equal("255", formatter.GetPrimitiveType((PrimitiveTypeCode)255).Display);
    }

    [Fact]
    public void FixedAndNamedAttributeArgumentsPreserveWidthSignAndOrder()
    {
        using var fixture = new MetadataFixture();
        (PrimitiveTypeCode Kind, object? Value, Action<BlobBuilder> Write)[] arguments =
        [
            (PrimitiveTypeCode.Boolean, true, w => w.WriteByte(1)),
            (PrimitiveTypeCode.Char, '界', w => w.WriteUInt16('界')),
            (PrimitiveTypeCode.SByte, sbyte.MinValue, w => w.WriteByte(128)),
            (PrimitiveTypeCode.Byte, byte.MaxValue, w => w.WriteByte(255)),
            (PrimitiveTypeCode.Int16, short.MinValue, w => w.WriteInt16(short.MinValue)),
            (PrimitiveTypeCode.UInt16, ushort.MaxValue, w => w.WriteUInt16(ushort.MaxValue)),
            (PrimitiveTypeCode.Int32, int.MinValue, w => w.WriteInt32(int.MinValue)),
            (PrimitiveTypeCode.UInt32, uint.MaxValue, w => w.WriteUInt32(uint.MaxValue)),
            (PrimitiveTypeCode.Int64, long.MinValue, w => w.WriteInt64(long.MinValue)),
            (PrimitiveTypeCode.UInt64, ulong.MaxValue, w => w.WriteUInt64(ulong.MaxValue)),
            (PrimitiveTypeCode.Single, -0.125f, w => w.WriteSingle(-0.125f)),
            (PrimitiveTypeCode.Double, double.PositiveInfinity, w => w.WriteDouble(double.PositiveInfinity)),
            (PrimitiveTypeCode.String, null, w => w.WriteSerializedString(null))
        ];
        TypeDefinitionHandle owner = default;
        using var set = fixture.OpenSingle("Attr", b =>
        {
            var attribute = b.AddStaticClass("Cases", "ArgsAttribute", [], addModuleAttr: false);
            var parameters = arguments.Select(arg => (Action<SignatureTypeEncoder>)(p => p.PrimitiveType(arg.Kind))).ToArray();
            var ctor = b.AddMemberRef(attribute, ".ctor", b.VoidMethodSig(true, 0, parameters));
            owner = b.AddStaticClass("", "Target", [], modulePath: "target.js");
            var blob = new BlobBuilder();
            blob.WriteUInt16(1);
            foreach (var arg in arguments) arg.Write(blob);
            blob.WriteUInt16((ushort)arguments.Length);
            foreach (var arg in arguments.Reverse())
            {
                blob.WriteByte((byte)(((int)arg.Kind & 1) == 0 ? 0x53 : 0x54));
                blob.WriteByte((byte)arg.Kind);
                blob.WriteSerializedString(arg.Kind.ToString());
                arg.Write(blob);
            }
            b.Metadata.AddCustomAttribute(owner, ctor, b.Metadata.GetOrAddBlob(blob));
        });
        var attrs = set.Main.Metadata.GetTypeDefinition(owner).GetCustomAttributes();
        var decoded = Assert.Single(AttributeDecoder.Decode(set.Main, attrs, new TypeNameFormatter(set), "Cases.ArgsAttribute"));
        Assert.True(decoded.ArgumentsComplete);
        Assert.Equal(arguments.Length, decoded.Named.Count);
        for (var i = 0; i < arguments.Length; i++)
        {
            Assert.Equal(arguments[i].Value, decoded.Arguments[i]);
            Assert.Equal(arguments[i].Value, decoded.Named[arguments[i].Kind.ToString()]);
        }
    }

    [Fact]
    public void TokenDescriptionsDistinguishGenericCallsFieldsSignaturesAndEscapedStrings()
    {
        using var fixture = new MetadataFixture();
        var tokens = new List<int>();
        using var set = fixture.OpenSingle("Tokens", b =>
        {
            var type = b.AddTypeRef(b.CoreLib, "Demo", "Container");
            var fieldSig = b.Metadata.GetOrAddBlob(new byte[] { 0x06, 0x08 });
            var field = b.AddMemberRef(type, "Amount", fieldSig);
            var call = b.AddMemberRef(type, "Accept", b.VoidMethodSig(false, 1, p => p.GenericMethodTypeParameter(0)));
            var spec = b.AddMethodSpec(call, p => p.Int32());
            var array = b.AddTypeSpec(p => p.SZArray().Int32());
            var owner = b.AddStaticClass("", "Owner", [new("Run", b.VoidMethodSig(false, 0), Body: AssemblyBuilder.RetBody)],
                modulePath: "m.js", staticFields: [("Value", fieldSig)]);
            foreach (var token in new EntityHandle[] { type, field, call, spec, array, owner,
                MetadataTokens.MethodDefinitionHandle(1), MetadataTokens.FieldDefinitionHandle(1) })
                tokens.Add(MetadataTokens.GetToken(token));
            tokens.Add(MetadataTokens.GetToken(b.Metadata.GetOrAddUserString("x\\\"\n\r\t")));
        });
        var fmt = new TypeNameFormatter(set);
        string Describe(int i) => TokenResolver.Describe(set.Main, tokens[i], fmt);
        Assert.Equal("Demo.Container", Describe(0));
        Assert.Equal("Demo.Container::Amount : int32", Describe(1));
        Assert.Contains("Demo.Container::Accept(!!0)", Describe(2));
        Assert.Equal(Describe(2) + "<int32>", Describe(3));
        Assert.Equal("int32[]", Describe(4));
        Assert.Equal("Owner", Describe(5));
        Assert.Equal("Owner::void Run()", Describe(6));
        Assert.Contains("Owner::Value", Describe(7));
        Assert.Equal("\"x\\\\\\\"\\n\\r\\t\"", Describe(8));
        Assert.Equal(Describe(6), TokenResolver.Describe(set.Main, tokens[6], fmt, Instantiation.Empty));
        Assert.Equal(Describe(7), TokenResolver.Describe(set.Main, tokens[7], fmt, Instantiation.Empty));
    }

    [Theory]
    [InlineData("ldtoken")]
    [InlineData("box")]
    [InlineData("unbox")]
    [InlineData("unbox.any")]
    [InlineData("initobj")]
    [InlineData("constrained.")]
    [InlineData("newobj")]
    [InlineData("isinst")]
    [InlineData("castclass")]
    [InlineData("sizeof")]
    [InlineData("ldobj")]
    [InlineData("stobj")]
    [InlineData("cpobj")]
    [InlineData("mkrefany")]
    [InlineData("refanytype")]
    [InlineData("refanyval")]
    [InlineData("ldarg.0")]
    [InlineData("nop")]
    [InlineData("ret")]
    public void ErasedGenericBody_RequiresConcreteTypeForTokenSensitiveOperations(string mnemonic)
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("Erasure", b => b.AddStaticClass("", "Api",
            [new("Echo", b.VoidMethodSig(false, 1), GenericParams: ["T"], Body: AssemblyBuilder.RetBody)], modulePath: "api.js"));
        var opcode = Enumerable.Range(0, 256).SelectMany(i => new[] { OpCodeTable.One((byte)i), OpCodeTable.Two((byte)i) })
            .Single(code => code?.Mnemonic == mnemonic)!;
        var diagnostics = new List<Diagnostic>();
        var body = new IlMethodBody
        {
            MaxStack = 2, LocalVariablesInitialized = false, LocalSignatureToken = 0, Size = 12,
            Instructions = [new IlInstruction(5, opcode, IlOperand.None, 5 + opcode.Size)], ExceptionRegions = []
        };
        var allowed = IrBuilder.ValidateErasedGenericBody(set.Main, MetadataTokens.MethodDefinitionHandle(1),
            body, new TypeNameFormatter(set), diagnostics);
        if (mnemonic is "ldarg.0" or "nop" or "ret")
        {
            Assert.True(allowed);
            Assert.Empty(diagnostics);
            return;
        }
        Assert.False(allowed);
        var error = Assert.Single(diagnostics);
        Assert.Equal(DiagnosticIds.UnsupportedGenericExport, error.Id);
        Assert.Contains("IL_0005 " + mnemonic, error.Message);
    }
}
