using System.Collections.Immutable;
using System.Reflection.Metadata;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class InitializerProofTests
{
    private static readonly MarshalSpec Object = new(ValueKind.Object, "object");
    private static readonly IrStoreStaticField Write = new("instance", null, null, false, true,
        "Owner", 0, StackType.Object, Object, false);
    private static readonly IrNewObj Allocate = new(0, "Owner", "create", [], false);

    private static VerifiedMethodSemantics Body(ImmutableArray<IrOp> operations,
        IrTerminator? exit = null, ImmutableArray<IrExceptionRegion> handlers = default) =>
        VerifiedMethodSemantics.Read(new IrMethod
        {
            DisplayName = "Owner::.cctor", JsName = "initialize", IsInstance = false,
            IsConstructor = true, GenericParameterCount = 0, ReturnType = TypeInfo.Void,
            ReturnMarshal = new(ValueKind.Void, "void"), Parameters = [], Locals = [], MaxStackSlots = 2,
            Blocks = [new IrBlock(7, 12, operations, exit ?? new IrReturn(null))],
            Symbols = new SourceSymbols.MethodPoints([(12, new SourcePosition("Init.cs", 21, 2)), (19, null)]),
            ExceptionRegions = handlers.IsDefault ? [] : handlers
        });

    [Fact]
    public void StaticInitializationMayOnlyAllocateItsOwnProvenEmptyConstructor()
    {
        static bool CanAllocate(string factory) => factory == "create";
        static bool Safe(IrOp value, IrStoreStaticField store) =>
            Body([value, store]).WritesOnlyInitialValues("Owner", CanAllocate);
        Assert.True(Safe(Allocate, Write));
        Assert.False(Safe(Allocate with { FactoryName = "observesFields" }, Write));
        Assert.False(Safe(Allocate with { TypeKey = "Peer" }, Write));
        Assert.False(Safe(Allocate with { IsValueType = true }, Write));
        Assert.False(Safe(Allocate with { ArgSlots = [1] }, Write));
        Assert.False(Safe(Allocate, Write with { InternalTypeKey = "Peer" }));
        Assert.False(Safe(Allocate, Write with { IsInternalTypeField = false }));
        Assert.False(Safe(Allocate, Write with { NeedsClone = true }));
        Assert.False(Safe(new IrLoadStaticField(0, StackType.Object, "instance", null, false, true, "Owner", false), Write));
        Assert.False(Body([Allocate]).WritesOnlyInitialValues("Owner", CanAllocate));
        Assert.False(Body([Allocate, new IrThrow(0)]).WritesOnlyInitialValues("Owner", CanAllocate));
        Assert.False(Body([Allocate, Write], new IrJump(7)).WritesOnlyInitialValues("Owner", CanAllocate));
    }

    [Fact]
    public void LiteralInitializersNeedNoFactoryProof()
    {
        var values = new IrLoadConst[]
        {
            new(0, StackType.Object, null), new(0, StackType.Int32, 0), new(0, StackType.Int64, 1L),
            new(0, StackType.Float64, 1.5f), new(0, StackType.Float64, 2.5), new(0, StackType.Object, "text")
        };
        var operations = values.SelectMany((value, i) => new IrOp[]
        {
            value, Write with { JsName = "s" + i, Type = value.Type }
        }).ToImmutableArray();
        Assert.True(Body(operations).WritesOnlyInitialValues("Owner", _ => throw new InvalidOperationException()));
    }

    [Fact]
    public void OnlyThePlainReadOfThisIsAnEmptyBaseCall()
    {
        var receiver = new IrLoadArg(0, StackType.Object, 0, "this", false);
        Assert.True(Body([]).IsEmptyConstructor);
        Assert.True(Body([receiver]).IsEmptyConstructor);
        Assert.False(Body([receiver with { Index = 1 }]).IsEmptyConstructor);
        Assert.False(Body([receiver with { NeedsClone = true }]).IsEmptyConstructor);
        Assert.False(Body([Allocate]).IsEmptyConstructor);
        Assert.False(Body([receiver], new IrReturn(0)).IsEmptyConstructor);
        Assert.False(Body([receiver], handlers: [new(0, ExceptionRegionKind.Finally, 12, 1, 13, 1, 8, -1, -1, null)])
            .IsEmptyConstructor);
    }

    [Fact]
    public void LookupUsesBlockIdentityAndDoesNotShiftHiddenSourcePoints()
    {
        var method = Body([Allocate, Write]);
        Assert.Equal(1, method.Blocks.Length);
        Assert.Equal(0, default(VerifiedBlockList).Length);
        Assert.False(default(VerifiedBlockList).GetEnumerator().MoveNext());
        Assert.False(method.TryGetBlock(0, out _));
        Assert.False(method.BlockStartsInRange(0, 0, 42));
        Assert.Contains("B0", Assert.Throws<InvalidOperationException>(() => method.Block(0)).Message);
        var block = method.Block(7);
        Assert.Equal(12, block.InstructionOffsetAt(1));
        Assert.Equal(12, block.TerminatorOffset);
        Assert.Null(method.LineAt(11));
        Assert.Equal(21, method.LineAt(17));
        Assert.Null(method.LineAt(19));
        Assert.Throws<ArgumentNullException>(() => VerifiedMethodSemantics.Read(null!));
    }
}
