using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Il;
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
    public void MemberDefinitionsOnlyInheritArgumentsFromTheirOwnDeclaringChain()
    {
        using var fixture = new MetadataFixture();
        TypeDefinitionHandle nested = default, unrelated = default;
        MethodDefinitionHandle method = default;
        FieldDefinitionHandle field = default;
        MemberReferenceHandle reference = default;
        using var set = fixture.OpenSingle("GenericOwners", b =>
        {
            var signature = b.VoidMethodSig(false, 0, p => p.GenericTypeParameter(0));
            var fieldBlob = new BlobBuilder();
            new BlobEncoder(fieldBlob).FieldSignature().GenericTypeParameter(0);
            var owner = b.AddStaticClass("", "Outer`1",
                [new("Set", signature, Body: AssemblyBuilder.RetBody)], typeParams: ["T"], addModuleAttr: false,
                staticFields: [("Value", b.Metadata.GetOrAddBlob(fieldBlob))]);
            method = b.LastMethodHandle();
            field = MetadataTokens.FieldDefinitionHandle(1);
            reference = b.AddMemberRef(owner, "Set", signature);
            nested = b.AddStaticClass("", "Child", [], typeParams: ["T"], enclosing: owner, addModuleAttr: false);
            unrelated = b.AddStaticClass("", "Other`1", [], typeParams: ["T"], addModuleAttr: false);
        });
        var formatter = new TypeNameFormatter(set);
        var args = new Instantiation([formatter.GetPrimitiveType(PrimitiveTypeCode.Int32)], []);
        using var session = new Ir.ILAstSession(set, execution: true);
        var inner = session.Members(set.Main, nested, args, formatter);
        var other = session.Members(set.Main, unrelated, args, formatter);
        Assert.Equal("int32", inner.Field(field).Type.Display);
        Assert.Equal("!0", other.Field(field).Type.Display);
        foreach (EntityHandle target in new EntityHandle[] { method, reference })
        {
            Assert.Equal("int32", Assert.Single(inner.Method(target).Signature.ParameterTypes).Display);
            Assert.Equal("!0", Assert.Single(other.Method(target).Signature.ParameterTypes).Display);
        }
    }

    [Fact]
    public void SharedStandaloneSignaturesRetainTypeAndMethodArgumentsInEachScope()
    {
        using var fixture = new MetadataFixture();
        StandaloneSignatureHandle locals = default;
        StandaloneSignatureHandle indirect = default;
        TypeDefinitionHandle owner = default;
        using var set = fixture.OpenSingle("Locals", b =>
        {
            // LOCAL_SIG (!0, !!0)
            locals = b.AddStandaloneSignature([0x07, 0x02, 0x13, 0, 0x1e, 0]);
            // DEFAULT !!0 (!0, !!0)
            indirect = b.AddStandaloneSignature([0x00, 0x02, 0x1e, 0, 0x13, 0, 0x1e, 0]);
            owner = b.AddStaticClass("", "Box`1", [], typeParams: ["T"], addModuleAttr: false);
        });
        using var session = new ILAstSession(set, execution: true);
        var formatter = new TypeNameFormatter(set);
        var number = formatter.GetPrimitiveType(PrimitiveTypeCode.Int32);
        var text = formatter.GetPrimitiveType(PrimitiveTypeCode.String);
        var args = new Instantiation([number], [text]);
        var first = session.Members(set.Main, owner, args, formatter);
        var types = first.Locals(locals);
        Assert.Equal([number, text], types.ToArray());
        Assert.True(types == session.Members(set.Main, owner, args, formatter).Locals(locals));
        var other = session.Members(set.Main, owner, new([text], [number]), formatter);
        Assert.Equal([text, number], other.Locals(locals).ToArray());
        Assert.Empty(other.Locals(default));
        var call = first.IndirectCall(indirect);
        Assert.Equal(text, call.ReturnType);
        Assert.Equal(types.ToArray(), call.ParameterTypes.ToArray());
        Assert.True(call.ParameterTypes == first.IndirectCall(indirect).ParameterTypes);
        Assert.Equal(number, other.IndirectCall(indirect).ReturnType);
        Assert.Equal(other.Locals(locals).ToArray(), other.IndirectCall(indirect).ParameterTypes.ToArray());
    }

    [Fact]
    public void ClosedSignaturesDoNotMergeDistinctGenericOverloads()
    {
        using var fixture = new MetadataFixture();
        TypeDefinitionHandle owner = default;
        MemberReferenceHandle exact = default, generic = default;
        using var set = fixture.OpenSingle("Overloads", b =>
        {
            var number = b.VoidMethodSig(false, 0, p => p.Int32());
            var parameter = b.VoidMethodSig(false, 0, p => p.GenericTypeParameter(0));
            owner = b.AddStaticClass("", "Box`1",
                [new("Set", number, Body: AssemblyBuilder.RetBody), new("Set", parameter, Body: AssemblyBuilder.RetBody)],
                typeParams: ["T"], addModuleAttr: false);
            var closed = b.AddTypeSpec(t => t.GenericInstantiation(owner, 1, false).AddArgument().Int32());
            exact = b.AddMemberRef(closed, "Set", number);
            generic = b.AddMemberRef(closed, "Set", parameter);
        });
        var formatter = new TypeNameFormatter(set);
        var members = new MemberContext(set.Main, owner, Instantiation.Empty, formatter);
        var methods = set.Main.Metadata.GetTypeDefinition(owner).GetMethods().ToArray();
        var first = members.Method(exact);
        var second = members.Method(generic);
        Assert.Equal(first.FullSignature, second.FullSignature);
        Assert.Equal(methods[0], first.Resolve(set.Main, owner, formatter));
        Assert.Equal(methods[1], second.Resolve(set.Main, owner, formatter));
        var direct = new MemberContext(set.Main, owner, second.Context, formatter);
        Assert.Equal(methods[1], direct.Method(methods[1]).Resolve(set.Main, owner, formatter));
    }

    [Fact]
    public void AttributeArraysKeepBoxedValuesNullAndEmptyDistinct()
    {
        using var fixture = new MetadataFixture();
        TypeDefinitionHandle owner = default;
        using var set = fixture.OpenSingle("Arrays", b =>
        {
            var attribute = b.AddStaticClass("Cases", "ItemsAttribute", [], addModuleAttr: false);
            var ctor = b.AddMemberRef(attribute, ".ctor", b.VoidMethodSig(true, 0,
                p => p.SZArray().Object(), p => p.SZArray().String(), p => p.SZArray().Int32()));
            owner = b.AddStaticClass("", "Target", [], addModuleAttr: false);
            var blob = new BlobBuilder();
            blob.WriteUInt16(1);
            blob.WriteInt32(2);
            blob.WriteByte((byte)SerializationTypeCode.Byte);
            blob.WriteByte(255);
            blob.WriteByte((byte)SerializationTypeCode.String);
            blob.WriteSerializedString("tail");
            blob.WriteInt32(-1);
            blob.WriteInt32(0);
            blob.WriteUInt16(0);
            b.Metadata.AddCustomAttribute(owner, ctor, b.Metadata.GetOrAddBlob(blob));
        });
        var decoded = Assert.Single(AttributeDecoder.Decode(set.Main,
            set.Main.Metadata.GetTypeDefinition(owner).GetCustomAttributes(), new TypeNameFormatter(set)));
        Assert.True(decoded.ArgumentsComplete);
        Assert.Equal([byte.MaxValue, "tail"], Assert.IsType<object?[]>(decoded.Arguments[0]));
        Assert.Null(decoded.Arguments[1]);
        Assert.Empty(Assert.IsType<object?[]>(decoded.Arguments[2]));
    }

    [Theory]
    [InlineData("Api+Machine", false, true)]
    [InlineData("Api+Machine, Machines", false, true)]
    [InlineData("Api+Machine, Foreign", false, false)]
    [InlineData("Other+Machine", false, false)]
    [InlineData("Api+Machine", true, false)]
    [InlineData(null, false, false)]
    public void StateMachineDeclarationRequiresOneLocalNestedDefinition(string? name, bool conflict, bool expected)
    {
        using var fixture = new MetadataFixture();
        TypeDefinitionHandle machine = default;
        using var set = fixture.OpenSingle("Machines", b =>
        {
            var owner = b.AddStaticClass("", "Api",
                [new("Start", b.VoidMethodSig(false, 0), Body: AssemblyBuilder.RetBody)], addModuleAttr: false);
            var method = b.LastMethodHandle();
            machine = b.AddStaticClass("", "Machine", [], enclosing: owner, addModuleAttr: false);
            var other = b.AddStaticClass("", "Other", [], addModuleAttr: false);
            b.AddStaticClass("", "Machine", [], enclosing: other, addModuleAttr: false);
            var type = b.AddTypeRef(b.CoreLib, "System", "Type");
            var blob = new BlobBuilder();
            blob.WriteUInt16(1);
            if (name != null)
            {
                blob.WriteSerializedString(name);
                blob.WriteUInt16(0);
            }
            void Add(string attribute)
            {
                var reference = b.AddTypeRef(b.CoreLib, "System.Runtime.CompilerServices", attribute);
                var ctor = b.AddMemberRef(reference, ".ctor", b.VoidMethodSig(true, 0, p => p.Type(type, false)));
                b.Metadata.AddCustomAttribute(method, ctor, b.Metadata.GetOrAddBlob(blob));
            }
            Add("IteratorStateMachineAttribute");
            if (conflict) Add("AsyncStateMachineAttribute");
        });
        var declaration = StateMachineDeclaration.Read(set.Main, MetadataTokens.MethodDefinitionHandle(1), new TypeNameFormatter(set));
        if (expected) Assert.Equal(new StateMachineDeclaration(StateMachineKind.Iterator, machine), declaration);
        else Assert.Null(declaration);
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
    [InlineData(ILOpCode.Ldtoken, "ldtoken")]
    [InlineData(ILOpCode.Box, "box")]
    [InlineData(ILOpCode.Unbox, "unbox")]
    [InlineData(ILOpCode.Unbox_any, "unbox.any")]
    [InlineData(ILOpCode.Initobj, "initobj")]
    [InlineData(ILOpCode.Constrained, "constrained.")]
    [InlineData(ILOpCode.Newobj, "newobj")]
    [InlineData(ILOpCode.Isinst, "isinst")]
    [InlineData(ILOpCode.Castclass, "castclass")]
    [InlineData(ILOpCode.Sizeof, "sizeof")]
    [InlineData(ILOpCode.Ldobj, "ldobj")]
    [InlineData(ILOpCode.Stobj, "stobj")]
    [InlineData(ILOpCode.Cpobj, "cpobj")]
    [InlineData(ILOpCode.Mkrefany, "mkrefany")]
    [InlineData(ILOpCode.Refanytype, "refanytype")]
    [InlineData(ILOpCode.Refanyval, "refanyval")]
    [InlineData(ILOpCode.Ldarg_0, "ldarg.0")]
    [InlineData(ILOpCode.Nop, "nop")]
    [InlineData(ILOpCode.Ret, "ret")]
    public void ErasedGenericBody_RequiresConcreteTypeForTokenSensitiveOperations(ILOpCode opcode, string mnemonic)
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("Erasure", b => b.AddStaticClass("", "Api",
            [new("Echo", b.VoidMethodSig(false, 1), GenericParams: ["T"], Body: enc =>
            {
                enc.CodeBuilder.WriteBytes(0, 5);
                enc.OpCode(opcode);
                if (opcode == ILOpCode.Newobj) enc.Token(MetadataTokens.MethodDefinitionHandle(1));
                else if (opcode is not (ILOpCode.Ldarg_0 or ILOpCode.Nop or ILOpCode.Ret or ILOpCode.Refanytype))
                    enc.Token(MetadataTokens.TypeDefinitionHandle(2));
                enc.OpCode(ILOpCode.Ret);
            })], modulePath: "api.js"));
        var body = new IlMethodBody(set.Main, MetadataTokens.MethodDefinitionHandle(1));
        var site = Assert.Single(body.Instructions, instruction => instruction.Offset == 5);
        var error = IrBuilder.CheckErasure("Api::Echo", site);
        if (mnemonic is "ldarg.0" or "nop" or "ret")
        {
            Assert.Null(error);
            return;
        }
        Assert.NotNull(error);
        Assert.Equal(DiagnosticIds.UnsupportedGenericExport, error.Id);
        Assert.Contains("IL_0005 " + mnemonic, error.Message);
    }
}
