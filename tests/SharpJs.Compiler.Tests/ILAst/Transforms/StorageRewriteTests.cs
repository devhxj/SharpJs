using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Ir.ILAst;
using SharpJs.Compiler.Metadata;
using Xunit;
using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Tests;

/// <summary>用已绑定的读写检查复制与内联的前置条件，独立于上游是否合并了相邻 CIL 指令。</summary>
public sealed class StorageRewriteTests
{
    private static readonly MarshalSpec Object = new(ValueKind.Object, "object");
    private static readonly MarshalSpec Number = new(ValueKind.Int32, "number");
    private static readonly TypeInfo Reference = new("object", TypeSource.Other);
    private static Instruction Literal => new(new BoundLoadConst(StackType.Int32, 1), StackType.Int32, [], null);

    private static StructuredMethodIr Build(ILBlock block, params ILVariable[] variables)
    {
        var method = new StructuredMethodIr(new MethodSignature("Run", false, Reference, Object, [], [], [], null));
        method.Blocks.Add(block);
        method.Body = new Operations(block);
        foreach (var variable in variables)
            (variable.Kind switch
            {
                VariableKind.Local => method.Locals,
                VariableKind.Merge => method.Merges,
                _ => method.Temporaries
            }).Add(variable);
        new VariableAnalysis(method).Recount();
        return method;
    }

    [Theory]
    [InlineData(true, true, false)]
    [InlineData(true, true, true)]
    [InlineData(true, false, false)]
    [InlineData(false, true, false)]
    public void ImmediateReferenceReadKeepsTheAddressCheckUntilTheAllocatedElementTypeIsKnown(
        bool allocated, bool exact, bool dynamicIndex)
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("References", _ => { });
        var text = PrimitiveSignature.Decode(System.Reflection.Metadata.PrimitiveTypeCode.String);
        var layout = new IrArrayLayout(text, null) { HasReferenceElements = true };
        ILInstruction vector = allocated
            ? new Instruction(new BoundNewArray(1, layout), StackType.Object, [Literal], null)
            : new LdLoc(new(VariableKind.Parameter, StackType.Object));
        ILInstruction index = dynamicIndex
            ? new LdLoc(new(VariableKind.Parameter, StackType.Int32))
            : new Instruction(new BoundLoadConst(StackType.Int32, 0), StackType.Int32, [], null);
        var address = new Instruction(new BoundArrayElemRef(false, exact ? text : Reference) { Storage = PrimitiveStorage.FromType(text) },
            StackType.ManagedRef, [vector, index], null);
        var read = new Instruction(new BoundLoadIndirect(StackType.Object, false), StackType.Object, [address], null);
        var block = new ILBlock([], new Transfer(new MethodReturn(true), [read], null));
        var method = new StructuredMethodIr(new MethodSignature("Run", false, Reference, Object, [], [], [], null))
        {
            Bindings = new BindingFacts(assemblies: set),
            Body = new Operations(block)
        };
        method.Blocks.Add(block);
        new LocalArrayAccess(method).Run();
        if (allocated && exact)
        {
            var load = Assert.IsType<BoundLoadElem>(read.Operation);
            Assert.Equal("ref", load.CoerceKind);
            Assert.Equal(dynamicIndex ? ArrayAccess.Managed : ArrayAccess.Direct, load.Access);
            Assert.Same(vector, read.Children[0]);
            Assert.Same(index, read.Children[1]);
        }
        else
        {
            // 即使地址只用于读取，ldelema object 作用于 string[] 仍可能抛出 ArrayTypeMismatchException。
            Assert.IsType<BoundLoadIndirect>(read.Operation);
            Assert.Same(address, Assert.Single(read.Children));
        }
    }

    [Theory]
    [InlineData(true, false, false)]
    [InlineData(true, true, false)]
    [InlineData(true, false, true)]
    [InlineData(false, false, false)]
    public void OnlyTheCurrentInstanceCanBypassTheFieldCell(bool current, bool valueField, bool clone)
    {
        var receiver = new Instruction(new BoundMakeRef(current ? new IrThisReferenceTarget() :
            new IrNamedReferenceTarget("other"), Object, null, false), StackType.ManagedRef, [], null);
        var field = new Instruction(new BoundMakeFieldRef("count", true, true, valueField, Number),
            StackType.ManagedRef, [receiver], null);
        var store = new Instruction(new BoundStoreIndirect(clone, Number), null, [field, Literal], null);
        var method = Build(new ILBlock([new(null, store, null)], new Transfer(new MethodReturn(false), [], null)));
        new CopyFacts(method).Run();
        if (current)
        {
            Assert.Equal(new BoundStoreField("count", true, true, valueField || clone, Number), store.Operation);
            Assert.Same(receiver, store.Children[0]);
        }
        else
        {
            Assert.IsType<BoundStoreIndirect>(store.Operation);
            Assert.Same(field, store.Children[0]);
        }
    }

    [Fact]
    public void IndirectReinterpretationCannotAdoptFieldMarshalling()
    {
        var receiver = new Instruction(new BoundMakeRef(new IrThisReferenceTarget(), Object, null, false),
            StackType.ManagedRef, [], null);
        var field = new Instruction(new BoundMakeFieldRef("count", true, true, false, Number),
            StackType.ManagedRef, [receiver], null);
        var store = new Instruction(new BoundStoreIndirect(false, new(ValueKind.Boolean, "boolean")), null,
            [field, Literal], null);
        var method = Build(new ILBlock([new(null, store, null)], new Transfer(new MethodReturn(false), [], null)));
        new CopyFacts(method).Run();
        Assert.IsType<BoundStoreIndirect>(store.Operation);
        Assert.Same(field, store.Children[0]);
    }

    [Fact]
    public void ContainerBodyCopiesStaticValuesOnceAtTheDestination()
    {
        var source = new BoundLoadStaticField(StackType.ValueType, "origin", null, false, false, null, true);
        var load = new Instruction(source, StackType.ValueType, [], null);
        var copy = new CopyValue(load, StackType.ValueType, null);
        var region = new ContainerValue(new ReturnValue(copy), StackType.ValueType, null);
        var method = Build(new ILBlock([], new Transfer(new MethodReturn(true), [region], null)));
        new CopyFacts(method).Run();
        Assert.Equal(source with { NeedsClone = false }, Assert.IsType<Instruction>(copy.Children[0]).Operation);
        Assert.Same(copy, Assert.IsType<ReturnValue>(region.Body).Value);
    }

    [Theory]
    [InlineData("array", true)]
    [InlineData("field", true)]
    [InlineData("method", true)]
    [InlineData("readPrior", false)]
    [InlineData("ownAddress", false)]
    [InlineData("wrongReceiver", false)]
    [InlineData("publishOther", false)]
    [InlineData("missingPublish", false)]
    [InlineData("notLocal", false)]
    [InlineData("returnedCall", false)]
    [InlineData("constructorCall", false)]
    [InlineData("byRef", false)]
    [InlineData("struct", false)]
    [InlineData("escapes", false)]
    public void CoalescingRequiresAnUnobservedStoreAfterAllWrites(string scenario, bool coalesces)
    {
        var temp = new ILVariable(VariableKind.StackSlot, StackType.Object);
        var local = new ILVariable(scenario == "notLocal" ? VariableKind.StackSlot : VariableKind.Local, StackType.Object);
        var other = new ILVariable(VariableKind.Local, StackType.Object);
        var allocate = scenario == "array"
            ? new Instruction(new BoundNewArray(1, new(Reference, null)), StackType.Object, [Literal], null)
            : new Instruction(new BoundNewObj("Bag", "make", 0, false), StackType.Object, [], null);
        var receiver = new LdLoc(scenario == "wrongReceiver" ? other : temp);
        var payload = scenario == "readPrior" ? (ILInstruction)new LdLoc(local) : Literal;
        var target = new IrInstanceCallTarget(null!, default, "Bag", "Add", false, scenario == "struct",
            scenario == "byRef", false, null, scenario == "constructorCall", true);
        var write = scenario switch
        {
            "array" => new Instruction(new BoundStoreElem(false, Object), null, [receiver, Literal, payload], null),
            "field" or "readPrior" => new Instruction(new BoundStoreField("value", false, false, false, Object),
                null, [receiver, payload], null),
            _ => new Instruction(new BoundCall(scenario == "returnedCall" ? StackType.Object : null,
                target, 2, false), null, [receiver, payload], null)
        };
        var stores = new List<StLoc> { new(temp, allocate, null), new(null, write, null) };
        if (scenario == "missingPublish")
            stores.Add(new StLoc(null, new Instruction(new BoundStoreField("field", false, false, false, Number),
                null, [new LdLoc(temp), Literal], null), null));
        else
            stores.Add(new StLoc(local, new LdLoc(scenario == "publishOther" ? other : temp), null));
        var exit = new Transfer(new MethodReturn(true), [new LdLoc(scenario == "escapes" ? temp : local)], null);
        var block = new ILBlock(stores, exit);
        var method = Build(block, temp, local, other);
        if (scenario == "ownAddress") local.AddressCount++;
        CopyPropagation.CoalesceInitializers(method);
        Assert.Equal(coalesces ? 2 : 3, stores.Count);
        Assert.Same(coalesces ? local : temp, stores[0].Variable);
        Assert.Same(allocate, stores[0].Value);
        Assert.Same(write, stores[1].Value);
        Assert.Same(coalesces ? local : scenario == "wrongReceiver" ? other : temp, receiver.Variable);
        Assert.Equal(!coalesces, method.Temporaries.Contains(temp));
    }

    [Theory]
    [InlineData("plain", true)]
    [InlineData("aliased", false)]
    [InlineData("cloned", false)]
    [InlineData("out", false)]
    [InlineData("changed", false)]
    [InlineData("different", false)]
    [InlineData("field", false)]
    [InlineData("named", false)]
    public void ALocalAddressCanMovePastOnlyItsOwnPureOperand(string scenario, bool moves)
    {
        var temp = new ILVariable(VariableKind.StackSlot, StackType.ManagedRef);
        var destination = new ILVariable(VariableKind.Local, StackType.Int32);
        var snapshot = new ILVariable(scenario == "named" ? VariableKind.Local : VariableKind.StackSlot, StackType.Int32);
        var address = new Instruction(new BoundMakeRef(scenario == "out" ? new IrNamedReferenceTarget("external") :
            new IrLocalReferenceTarget(0), Number, null, scenario == "cloned"), StackType.ManagedRef, [], null);
        var load = new LdLoc(temp);
        var prefix = scenario == "changed" ?
            new Instruction(new BoundInvokeDelegate(StackType.Int32, 0, false), StackType.Int32,
                [new LdLoc(destination)], null) : Literal;
        var store = scenario == "field"
            ? new Instruction(new BoundStoreField("x", true, true, false, Number), null, [load, new LdLoc(snapshot)], null)
            : new Instruction(new BoundStoreIndirect(false, Number), null,
                [scenario == "different" ? address : load, new LdLoc(snapshot)], null);
        var result = scenario == "different" ? load : new LdLoc(snapshot);
        var block = new ILBlock([new(temp, address, null), new(snapshot, prefix, null), new(null, store, null)],
            new Transfer(new MethodReturn(true), [result], null));
        var method = Build(block, destination, temp, snapshot);
        if (scenario == "aliased") temp.AddressCount++;
        ILInlining.Run(method);
        Assert.Equal(moves, block.Statements.All(s => s.Variable != temp));
        if (moves) Assert.Same(address, store.Children[0]);
        else Assert.Same(temp, block.Statements[0].Variable);
    }

    [Theory]
    [InlineData(IrCmpKind.GtUn)]
    [InlineData(IrCmpKind.LeUn)]
    [InlineData(IrCmpKind.Eq)]
    public void ReferenceComparisonsEvaluateBothOperandsOnce(IrCmpKind kind)
    {
        var variable = new ILVariable(VariableKind.StackSlot, StackType.Object);
        var read = new Instruction(new BoundLoadStaticField(StackType.Object, "Current", null, false, false, null, false),
            StackType.Object, [], null);
        var left = new Instruction(new BoundLoadConst(StackType.Object, null), StackType.Object, [], null);
        var comparison = new Transfer(new Comparison(StackType.Object, kind), [left, new LdLoc(variable)], null);
        Assert.True(ILInlining.TryInline(comparison, variable, read));
        Assert.Same(read, comparison.Children[1]);
        Assert.True(ILInlining.TryInline(new Transfer(new Comparison(StackType.Object, kind),
            [new LdLoc(variable), left], null), variable, read));
        var compare = new BoundBinary(StackType.Object, IrBinaryOp.CgtUn, false);
        Assert.False(ILInlining.RequiresSnapshot(compare, 0));
        Assert.False(ILInlining.RequiresSnapshot(compare, 1));
    }
}
