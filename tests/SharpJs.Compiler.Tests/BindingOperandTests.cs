using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class BindingOperandTests
{
    private static readonly MarshalSpec Number = new(ValueKind.Int32, "number");
    private static readonly IrBoundCallTarget Target = new(new BindingEntry("int32 N.Math::Sum(int32, int32)", "sum", "exact"));
    private const StackType I4 = StackType.Int32;

    [Fact]
    public void ReusedResultSlotsReferToTheLastWriterAndDoNotRenumberParameters()
    {
        var call = new IrCall(0, I4, Target, [2, 0]) { DispatchSlot = "sum", SlotArgSlots = [2, 1] };
        var runtime = new IrRuntimeCall(2, I4, RuntimeOp.DivI4, [0, 1]) { DispatchSlot = "div", SlotArgSlots = [2, 1] };
        var inputs = BoundMethod.ExpansionOperands([
            new IrLoadConst(0, I4, 5), call, new IrCopy(1, I4, 0), runtime, new IrStoreArg(0, "x", 2, I4, false)
        ], parameterCount: 3);
        Assert.Empty(inputs[0]);
        Assert.Equal([2, 1, 2, ~0], inputs[1]);
        Assert.Equal([~1], inputs[2]);
        Assert.Equal([2, ~2, ~1, ~2], inputs[3]);
        Assert.Equal([~3], inputs[4]);
        Assert.Equal([2, 0], call.ArgSlots);
        Assert.Equal([0, 1], runtime.ArgSlots);
    }

    [Fact]
    public void ExceptionArgumentsUseRuntimeOrderEvenWhenParameterNameIsFirst()
    {
        var exception = new IrNewException(3, ["System.ArgumentException"], "", 4, 5, 3);
        var (method, site) = Site(exception, new IrThrow(3));
        Assert.Equal([1, 2, 0], method.Arguments[site[0]]);
        Assert.Equal([~0], method.Arguments[site[1]]);
        Assert.Equal([5], IrOperationInfo.Inputs(exception with { MessageSlot = null, ParameterSlot = null }));
        Assert.Empty(IrOperationInfo.Inputs(exception with { MessageSlot = null, InnerSlot = null, ParameterSlot = null }));
    }

    [Fact]
    public void AddressAndDelegateOperationsPreserveTheReceiverBeforeTheValue()
    {
        var load = new IrLoadFunction(0, true, "method", 1,
            new([StackType.Object], [new IrLoadArg(0, StackType.Object, 0, "this", false)]));
        Check(load, 0, 1);
        Check(load with { VirtualReceiverSlot = null }, 0);
        Check(new IrNewDelegate(0, 1, 2, "D", 1), 0, 1, 2);
        Check(new IrInvokeDelegate(0, I4, 1, [3, 2]), 0, 1, 3, 2);
        Check(new IrMakeModuleFieldRef(2, "./other.js", "count", "setCount"), 2);
        Check(new IrMakeFieldRef(0, 1, "x", true, true, false, Number), 0, 1);
        Check(new IrStoreField(1, "x", 2, true, true, false, Number), null, 1, 2);
        Check(new IrInitObj(1, "Point", true), null, 1);
        Check(new IrInitObj(1, "Point", false), 1);
        Check(new IrLoadException(2), 2);
        Check(new IrNewException(1, ["System.ArgumentException"], "", 2, 3, 1), 1, 2, 3, 1);
        Check(new IrNewException(1, ["System.ArgumentException"], "", 1, null, null), 1, 1);
        Check(new IrNewException(1, ["System.Exception"], "", null, null, null), 1);
        Check(new IrEndFilter(2), null, 2);
        Check(new IrNewArray(1, [3, 2], new(new("int32", TypeSource.Other), null)), 1, 3, 2);
        Check(new IrArrayLength(0, 3), 0, 3);
        Check(new IrArrayElemRef(0, 3, 2, false), 0, 3, 2);
        Check(new IrLoadElem(0, I4, 3, 2, false, "i4"), 0, 3, 2);
        Check(new IrStoreElem(3, 2, 1, false, Number), null, 3, 2, 1);
        Check(new IrStoreLocal(1, 2, I4, false), null, 2);
        Check(new IrStoreArg(1, "x", 2, I4, false), null, 2);
        Check(new IrStoreStaticField("s", null, null, false, false, null, 2, I4, Number, false), null, 2);
        Check(new IrLoadField(0, I4, 1, "x", false, false, false), 0, 1);
        Check(new IrLoadStaticField(0, I4, "s", null, false, false, null, false), 0);
        Check(new IrIsInst(0, 1, "N.Type"), 0, 1);
        Check(new IrCastClass(0, 1, "N.Type"), 0, 1);
        Check(new IrUnboxAny(0, I4, 1, "System.Int32", true), 0, 1);
        Check(new IrNewObj(0, "Point", "new", [1, 2], false), 0, 1, 2);
        Check(new IrLoadArg(1, I4, 0, "n", false), 1);
        Check(new IrLoadLocal(1, I4, 2, false), 1);
        Check(new IrLoadConst(1, I4, 42), 1);
        Check(new IrLoadIndirect(2, I4, 0, false), 2, 0);
        Check(new IrStoreIndirect(2, 0, false, Number), null, 2, 0);
        Check(new IrMakeRef(1, new IrLocalReferenceTarget(0), Number), 1);
        Check(new IrBox(2, 1, "System.Int32", true), 2, 1);
        Check(new IrBinary(0, I4, IrBinaryOp.Sub, 3, 1), 0, 3, 1);
        Check(new IrUnary(1, I4, IrUnaryOp.Not, 2), 1, 2);
        Check(new IrConv(1, StackType.Int64, IrConvKind.I8, 3, I4), 1, 3);
        Check(new IrCopy(1, I4, 2), 1, 2);
        Check(new IrThrow(1), null, 1);
        Check(new IrRethrow(), null);
        Check(new IrRuntimeCall(2, I4, RuntimeOp.DivI4, [1, 0]), 2, 1, 0);
        Check(new IrCall(2, I4, Target, [0, 1]) { DispatchSlot = "sum", SlotArgSlots = [3] }, 2, 3, 0, 1);

        static void Check(IrOp operation, int? result, params int[] inputs)
        {
            Assert.Equal(result, IrOperationInfo.ResultSlot(operation));
            Assert.Equal(inputs, IrOperationInfo.Inputs(operation));
            Assert.Equal(inputs.Length, BoundOperation.Bind(operation).OperandCount);
        }
    }

    [Fact]
    public void RecoveredOperationsKeepTheirActualOperandsWhenRewritten()
    {
        Assert.Equal(0, new BoundSuspend(SuspensionPoint.Tick).OperandCount);
        Assert.Equal(1, new BoundSuspend(SuspensionPoint.Yield).OperandCount);
        Assert.Equal(2, new BoundSuspend(SuspensionPoint.Task).OperandCount);
        Assert.Equal(3, new BoundArguments(3).OperandCount);
        var vector = new BoundNewArray(1, new(new("int32", TypeSource.Other), null));
        Assert.Equal(1, vector.OperandCount);
        Assert.Equal(4, (vector with { InitializerCount = 4 }).OperandCount);

        var call = new BoundRuntimeCall(I4, RuntimeOp.DivI4, 2, false);
        var value = new Ir.ILAst.Instruction(new BoundLoadConst(I4, 4), I4, [], null);
        var expression = new Ir.ILAst.Instruction(call, I4, [value, value], null);
        Assert.Throws<InvalidOperationException>(() => expression.Rewrite(call, [value]));
        Assert.Throws<InvalidOperationException>(() => expression.Rewrite(call with { ResultType = StackType.Object }));
        Assert.Same(call, expression.Operation);
        Assert.Equal(2, expression.Children.Length);
        expression.Rewrite(new BoundUnary(I4, IrUnaryOp.Neg, false), [value]);
        Assert.Same(value, Assert.Single(expression.Children));
    }

    [Fact]
    public void InliningADefaultFactoryCannotReadOrOverwriteTheOriginalAddressEarly()
    {
        var read = new IrLoadIndirect(2, I4, 0, false);
        var marker = new IrLoadConst(3, I4, 7);
        var use = new IrCall(1, I4, Target, [2, 3]);
        var write = new IrStoreIndirect(0, 1, false, Number);
        var (method, site) = Site(read, marker, use);
        Assert.True(method.ReadsAddressOnce(site));
        Assert.True(method.ReadsReceiverWithConstants(site));
        (method, site) = Site(read, marker, use with { ArgSlots = [2, 0] });
        Assert.False(method.ReadsAddressOnce(site));
        Assert.False(method.ReadsReceiverWithConstants(site));
        (method, site) = Site(read, new IrCopy(3, I4, 2), use);
        Assert.False(method.ReadsReceiverWithConstants(site));
        (method, site) = Site(read, marker, use with { ArgSlots = [2] });
        Assert.False(method.ReadsReceiverWithConstants(site));
        (method, site) = Site(marker, read, use);
        Assert.False(method.ReadsReceiverWithConstants(site));
        Assert.False(method.ReadsAddressOnce(site));
        (method, site) = Site(use, write);
        Assert.True(method.StoresFactoryResult(site));
        (method, site) = Site(use with { ArgSlots = [0, 3] }, write);
        Assert.False(method.StoresFactoryResult(site));
        (method, site) = Site(use, write with { ValueSlot = 3 });
        Assert.False(method.StoresFactoryResult(site));
        (method, site) = Site(marker, use with { ArgSlots = [0, 3] });
        Assert.True(method.PassesInputsOnce(site, 0, 1));
        Assert.False(method.PassesInputsOnce(site, 0, 2));
        Assert.False(method.PassesInputsOnce(site, 1, 2));
        Assert.False(method.StoresFactoryResult(site));
    }

    private static (BoundMethod Method, BoundOperation[] Site) Site(params IrOp[] operations)
    {
        var method = new IrMethod
        {
            DisplayName = "Call", JsName = "call", IsInstance = false, IsConstructor = false,
            GenericParameterCount = 0, ReturnType = TypeInfo.Void, ReturnMarshal = new(ValueKind.Void, "void"),
            Parameters = [], Locals = [], MaxStackSlots = 6,
            Blocks = [new IrBlock(0, 0, [.. operations], new IrReturn(null)) { InstructionOffsets = new int[operations.Length] }]
        };
        var bound = new BoundMethod(method, null);
        return (bound, bound.Sites[0]);
    }
}
