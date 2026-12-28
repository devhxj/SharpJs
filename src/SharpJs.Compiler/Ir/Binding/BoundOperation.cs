using System.Collections.Immutable;
using SharpJs.Compiler.Emit;

namespace SharpJs.Compiler.Ir;

// A binding describes observable semantics only. Operands are children of the
// target expression. No evaluation-stack location survives this boundary.
internal abstract record BoundOperation
{
    /// <summary>直接调用可在 ILSpy 树上消去可证明的装箱。方法指针只能使用完整的动态转换。</summary>
    internal static BoundOperation? HostConversion(HostArgument argument) => argument switch
    {
        HostArgument.Boolean => new BoundUnary(StackType.Int32, IrUnaryOp.ToBoolean, false),
        HostArgument.Dereference => new BoundLoadIndirect(StackType.Object, false),
        HostArgument.Value => new BoundRuntimeCall(StackType.Object, RuntimeOp.HostValue, 1, false),
        HostArgument.SpreadValues => new BoundRuntimeCall(StackType.Object, RuntimeOp.HostArguments, 1, false),
        _ => null
    };

    /// <summary>协议只跟随已选中的实现。普通导入保留实际调用目标，无需改写成编译器操作。</summary>
    internal RuntimeOp? RuntimeOperation => this switch
    {
        BoundRuntimeCall call => call.Operation,
        BoundCall { Target: IrBoundCallTarget target } => target.Binding.RuntimeOperation,
        _ => null
    };

    internal StackType? Representation => this switch
    {
        BoundLoadConst c => c.Type,
        BoundLoadField f => f.Type,
        BoundLoadStaticField f => f.Type,
        BoundLoadIndirect l => l.Type,
        BoundLoadElem l => l.Type,
        BoundUnboxAny u => u.Type,
        BoundLoadFunction or BoundArrayLength => StackType.NativeInt,
        BoundUnary u => u.Type,
        BoundBinary b => b.Op is IrBinaryOp.Ceq or IrBinaryOp.Cgt or IrBinaryOp.CgtUn or IrBinaryOp.Clt or IrBinaryOp.CltUn
            ? StackType.Int32 : b.Type,
        BoundConv c => c.TargetType,
        BoundCall c => c.ResultType,
        BoundRuntimeCall c => c.ResultType,
        BoundArguments => StackType.Object,
        BoundInvokeDelegate d => d.ResultType,
        BoundNewObj { IsValueType: true } or BoundInitObj { IsRefCell: false } => StackType.ValueType,
        BoundMakeRef or BoundMakeModuleFieldRef or BoundMakeFieldRef or BoundArrayElemRef => StackType.ManagedRef,
        BoundLoadException or BoundNewObj or BoundNewArray or BoundNewDelegate or BoundNewException or
            BoundBox or BoundIsInst or BoundCastClass => StackType.Object,
        _ => null
    };

    internal int OperandCount => this switch
    {
        BoundCall c => c.Arity + c.SlotArity,
        BoundRuntimeCall c => c.Arity + c.SlotArity,
        BoundArguments c => c.Arity,
        BoundNewObj c => c.Arity,
        BoundInvokeDelegate c => 1 + c.Arity,
        BoundSuspend { Yield: true } => 1,
        BoundStoreElem => 3,
        BoundLoadElem or BoundArrayElemRef or BoundStoreField or BoundStoreIndirect or BoundBinary or BoundNewDelegate => 2,
        BoundStoreStaticField or BoundLoadField or BoundMakeFieldRef or BoundLoadIndirect or BoundInitObj { IsRefCell: true } or
            BoundUnary or BoundConv or BoundBox or BoundUnboxAny or BoundIsInst or BoundCastClass or BoundThrow or
            BoundLoadFunction { IsVirtual: true } or BoundNewArray or BoundArrayLength or BoundCopy => 1,
        _ => 0
    };

    internal static BoundOperation Bind(IrOp operation) => operation switch
    {
        IrLoadConst op => new BoundLoadConst(op.Type, op.Value),
        IrLoadArg op => new BoundLoadArg(op.Type, op.Index, op.ArgName, op.NeedsClone),
        IrStoreArg op => new BoundStoreArg(op.Index, op.ArgName, op.Type, op.NeedsClone),
        IrLoadLocal op => new BoundLoadLocal(op.Type, op.Index, op.NeedsClone),
        IrStoreLocal op => new BoundStoreLocal(op.Index, op.Type, op.NeedsClone),
        IrMakeRef op => new BoundMakeRef(op.Target, op.Marshal, op.TypeJsName, op.NeedsClone),
        IrMakeModuleFieldRef op => new BoundMakeModuleFieldRef(op.FromModulePath, op.JsName, op.SetterName, op.Projection),
        IrMakeFieldRef op => new BoundMakeFieldRef(op.FieldJsName, op.ReceiverIsByRef, op.ReceiverIsValueType, op.FieldIsStruct, op.Marshal),
        IrLoadIndirect op => new BoundLoadIndirect(op.Type, op.NeedsClone),
        IrStoreIndirect op => new BoundStoreIndirect(op.NeedsClone, op.Marshal),
        IrLoadStaticField op => new BoundLoadStaticField(op.Type, op.JsName, op.FromModulePath, op.IsCrossModule, op.IsInternalTypeField, op.InternalTypeJsName, op.NeedsClone, op.Projection),
        IrStoreStaticField op => new BoundStoreStaticField(op.JsName, op.FieldName, op.FromModulePath, op.IsCrossModule, op.IsInternalTypeField, op.InternalTypeJsName, op.Type, op.FieldMarshal, op.NeedsClone),
        IrLoadField op => new BoundLoadField(op.Type, op.FieldJsName, op.ReceiverIsByRef, op.ReceiverIsValueType, op.NeedsClone),
        IrStoreField op => new BoundStoreField(op.FieldJsName, op.ReceiverIsByRef, op.ReceiverIsValueType, op.NeedsClone, op.FieldMarshal),
        IrNewObj op => new BoundNewObj(op.TypeJsName, op.FactoryName, op.ArgSlots.Length, op.IsValueType),
        IrInitObj op => new BoundInitObj(op.TypeJsName, op.IsRefCell),
        IrBox op => new BoundBox(op.TypeTag, op.IsValueType, op.ReferenceIdentity, op.Nullable),
        IrUnboxAny op => new BoundUnboxAny(op.Type, op.TypeTag, op.IsValueType, op.Nullable),
        IrIsInst op => new BoundIsInst(op.TypeTag),
        IrCastClass op => new BoundCastClass(op.TypeTag),
        IrBinary op => new BoundBinary(op.Type, op.Op, op.IsFloat32),
        IrUnary op => new BoundUnary(op.Type, op.Op, op.IsFloat32),
        IrConv op => new BoundConv(op.TargetType, op.Kind, op.SourceType),
        IrCopy op => new BoundCopy(op.Type),
        IrCall op => new BoundCall(op.ResultType, op.Target, op.ArgSlots.Length, op.CloneReturn)
            { DispatchSlot = op.DispatchSlot, SlotArity = op.SlotArgSlots.IsDefaultOrEmpty ? 0 : op.SlotArgSlots.Length },
        IrRuntimeCall op => new BoundRuntimeCall(op.ResultType, op.Operation, op.ArgSlots.Length, op.CloneReturn)
        {
            TaskType = op.TaskType, ElementTag = op.ElementTag, StructFactory = op.StructFactory,
            CallbackSlot = op.CallbackSlot,
            DispatchSlot = op.DispatchSlot, SlotArity = op.SlotArgSlots.IsDefaultOrEmpty ? 0 : op.SlotArgSlots.Length
        },
        IrLoadFunction op => new BoundLoadFunction(op.MethodKey, op.IsVirtual, op.Invocation.Parameters.Length,
            BoundInvocation.Bind(op.Invocation, op.IsInstance)),
        IrNewDelegate op => new BoundNewDelegate(op.TypeTag, op.InvokeArity),
        IrInvokeDelegate op => new BoundInvokeDelegate(op.ResultType, op.ArgSlots.Length, op.CloneReturn),
        IrNewArray op => new BoundNewArray(op.TypedArrayCtor, op.ElemTypeTag, op.StructTypeJs, op.NullableElements, op.CovariantTags, op.NativeElement),
        IrArrayLength => new BoundArrayLength(),
        IrLoadElem op => new BoundLoadElem(op.Type, op.CloneStruct, op.CoerceKind),
        IrStoreElem op => new BoundStoreElem(op.CloneStruct, op.Marshal),
        IrArrayElemRef op => new BoundArrayElemRef(op.CloneStruct, op.ExpectedElementType),
        IrLoadException => new BoundLoadException(),
        IrNewException op => new BoundNewException(op.Types, op.DefaultMessage, op.MessageSlot.HasValue, op.InnerSlot.HasValue, op.ParameterSlot.HasValue),
        IrThrow => new BoundThrow(),
        IrRethrow => new BoundRethrow(),
        IrEndFinally => new BoundEndFinally(),
        IrEndFilter => new BoundEndFilter(),
        _ => throw new InvalidOperationException($"Missing binding for {operation.GetType().Name}.")
    };
}

internal sealed record BoundLoadConst(StackType Type, object? Value) : BoundOperation;
internal sealed record BoundLoadArg(StackType Type, int Index, string ArgName, bool NeedsClone) : BoundOperation;
internal sealed record BoundStoreArg(int Index, string ArgName, StackType Type, bool NeedsClone) : BoundOperation;
internal sealed record BoundLoadLocal(StackType Type, int Index, bool NeedsClone) : BoundOperation;
internal sealed record BoundStoreLocal(int Index, StackType Type, bool NeedsClone) : BoundOperation;
internal sealed record BoundMakeRef(IrReferenceTarget Target, MarshalSpec Marshal, string? TypeJsName, bool NeedsClone) : BoundOperation;
internal sealed record BoundMakeModuleFieldRef(string FromModulePath, string JsName, string? SetterName, MarshalSpec? Projection = null) : BoundOperation;
internal sealed record BoundMakeFieldRef(string FieldJsName, bool ReceiverIsByRef, bool ReceiverIsValueType, bool FieldIsStruct, MarshalSpec Marshal) : BoundOperation;
internal sealed record BoundLoadIndirect(StackType Type, bool NeedsClone) : BoundOperation;
internal sealed record BoundStoreIndirect(bool NeedsClone, MarshalSpec Marshal) : BoundOperation;
internal sealed record BoundLoadStaticField(StackType Type, string JsName, string? FromModulePath, bool IsCrossModule, bool IsInternalTypeField, string? InternalTypeJsName, bool NeedsClone, MarshalSpec? Projection = null) : BoundOperation;
internal sealed record BoundStoreStaticField(string JsName, string FieldName, string? FromModulePath, bool IsCrossModule, bool IsInternalTypeField, string? InternalTypeJsName, StackType Type, MarshalSpec FieldMarshal, bool NeedsClone) : BoundOperation;
internal sealed record BoundLoadField(StackType Type, string FieldJsName, bool ReceiverIsByRef, bool ReceiverIsValueType, bool NeedsClone) : BoundOperation;
internal sealed record BoundStoreField(string FieldJsName, bool ReceiverIsByRef, bool ReceiverIsValueType, bool NeedsClone, MarshalSpec FieldMarshal) : BoundOperation;
internal sealed record BoundNewObj(string TypeJsName, string FactoryName, int Arity, bool IsValueType) : BoundOperation;
internal sealed record BoundInitObj(string TypeJsName, bool IsRefCell) : BoundOperation;
internal sealed record BoundBox(string TypeTag, bool IsValueType, bool ReferenceIdentity, bool Nullable = false) : BoundOperation;
internal sealed record BoundUnboxAny(StackType Type, string TypeTag, bool IsValueType, bool Nullable = false) : BoundOperation;
internal sealed record BoundIsInst(string TypeTag) : BoundOperation;
internal sealed record BoundCastClass(string TypeTag) : BoundOperation;
internal sealed record BoundBinary(StackType Type, IrBinaryOp Op, bool IsFloat32) : BoundOperation
{
    internal RuntimeOp? RequiredHelper => (Type, Op) switch
    {
        (StackType.Int32, IrBinaryOp.Div) => RuntimeOp.DivI4,
        (StackType.Int32, IrBinaryOp.Rem) => RuntimeOp.RemI4,
        (StackType.Int32, IrBinaryOp.DivUn) => RuntimeOp.DivU4,
        (StackType.Int32, IrBinaryOp.RemUn) => RuntimeOp.RemU4,
        (StackType.Int32, IrBinaryOp.AddOvf) => RuntimeOp.AddOvfI4,
        (StackType.Int32, IrBinaryOp.AddOvfUn) => RuntimeOp.AddOvfU4,
        (StackType.Int32, IrBinaryOp.SubOvf) => RuntimeOp.SubOvfI4,
        (StackType.Int32, IrBinaryOp.SubOvfUn) => RuntimeOp.SubOvfU4,
        (StackType.Int32, IrBinaryOp.MulOvf) => RuntimeOp.MulOvfI4,
        (StackType.Int32, IrBinaryOp.MulOvfUn) => RuntimeOp.MulOvfU4,
        (StackType.Int64 or StackType.NativeInt, IrBinaryOp.Div) => RuntimeOp.DivI8,
        (StackType.Int64 or StackType.NativeInt, IrBinaryOp.Rem) => RuntimeOp.RemI8,
        (StackType.Int64 or StackType.NativeInt, IrBinaryOp.DivUn) => RuntimeOp.DivU8,
        (StackType.Int64 or StackType.NativeInt, IrBinaryOp.RemUn) => RuntimeOp.RemU8,
        (StackType.Int64 or StackType.NativeInt, IrBinaryOp.AddOvf) => RuntimeOp.AddOvfI8,
        (StackType.Int64 or StackType.NativeInt, IrBinaryOp.AddOvfUn) => RuntimeOp.AddOvfU8,
        (StackType.Int64 or StackType.NativeInt, IrBinaryOp.SubOvf) => RuntimeOp.SubOvfI8,
        (StackType.Int64 or StackType.NativeInt, IrBinaryOp.SubOvfUn) => RuntimeOp.SubOvfU8,
        (StackType.Int64 or StackType.NativeInt, IrBinaryOp.MulOvf) => RuntimeOp.MulOvfI8,
        (StackType.Int64 or StackType.NativeInt, IrBinaryOp.MulOvfUn) => RuntimeOp.MulOvfU8,
        _ => null,
    };
}
internal sealed record BoundUnary(StackType Type, IrUnaryOp Op, bool IsFloat32) : BoundOperation;
internal sealed record BoundConv(StackType TargetType, IrConvKind Kind, StackType SourceType) : BoundOperation
{
    internal RuntimeOp? RequiredHelper => Kind switch
    {
        IrConvKind.R4 when SourceType is StackType.Int64 or StackType.NativeInt => RuntimeOp.ConvI8Float32,
        IrConvKind.I8 or IrConvKind.I when SourceType == StackType.Float64 => RuntimeOp.ConvFloatI8,
        IrConvKind.U8 or IrConvKind.U when SourceType == StackType.Float64 => RuntimeOp.ConvFloatU8,
        IrConvKind.I1 or IrConvKind.U1 or IrConvKind.I2 or IrConvKind.U2 or IrConvKind.I4 or IrConvKind.U4 when SourceType == StackType.Float64 => RuntimeOp.ConvFloatI4,
        _ when NumericConversion.For(Kind).Overflow => RuntimeOp.ConvOvf,
        _ => null,
    };
}
internal sealed record BoundCopy(StackType Type) : BoundOperation;
internal sealed record BoundCall(StackType? ResultType, IrCallTarget Target, int Arity, bool CloneReturn) : BoundOperation
{
    /// <summary>方法指针原样转发托管调用时，最后一个操作数是待展开的实参数组。</summary>
    internal bool SpreadLast { get; init; }

    /// <summary>
    /// 非空时先调用接收者上同名的用户实现槽，子项的前 <see cref="SlotArity"/> 个是槽调用的原始操作数；
    /// 其余子项是 <see cref="Target"/> 的操作数。槽不存在才执行载体调用。
    /// </summary>
    internal string? DispatchSlot { get; init; }
    internal int SlotArity { get; init; }
}
internal sealed record BoundArguments(int Arity) : BoundOperation;
internal sealed record BoundRuntimeCall(StackType? ResultType, RuntimeOp Operation, int Arity, bool CloneReturn) : BoundOperation
{
    /// <inheritdoc cref="IrRuntimeCall.CallbackSlot"/>
    internal string? CallbackSlot { get; init; }
    internal string? TaskType { get; init; }
    internal string? ElementTag { get; init; }
    internal string? StructFactory { get; init; }
    /// <inheritdoc cref="BoundCall.DispatchSlot"/>
    internal string? DispatchSlot { get; init; }
    internal int SlotArity { get; init; }
}
internal sealed record BoundLoadFunction(string MethodKey, bool IsVirtual, int Arity, BoundInvocation Invocation) : BoundOperation;
internal sealed record BoundNewDelegate(string TypeTag, int InvokeArity) : BoundOperation;
internal sealed record BoundInvokeDelegate(StackType? ResultType, int Arity, bool CloneReturn) : BoundOperation;
internal sealed record BoundNewArray(string? TypedArrayCtor, string ElemTypeTag, string? StructTypeJs,
    bool NullableElements = false, ImmutableArray<string> CovariantTags = default, NativeArrayElement? NativeElement = null) : BoundOperation;
internal sealed record BoundArrayLength() : BoundOperation;
internal sealed record BoundLoadElem(StackType Type, bool CloneStruct, string CoerceKind) : BoundOperation;
internal sealed record BoundStoreElem(bool CloneStruct, MarshalSpec Marshal) : BoundOperation;
internal sealed record BoundArrayElemRef(bool CloneStruct, string? ExpectedElementType) : BoundOperation;
internal sealed record BoundLoadException() : BoundOperation;
internal sealed record BoundNewException(ImmutableArray<string> Types, string DefaultMessage, bool HasMessage, bool HasInner, bool HasParameter) : BoundOperation;
internal sealed record BoundThrow() : BoundOperation;
internal sealed record BoundRethrow() : BoundOperation;
internal sealed record BoundEndFinally() : BoundOperation;
internal sealed record BoundEndFilter() : BoundOperation;
internal sealed record BoundSuspend(bool Yield) : BoundOperation;
internal sealed record BoundDebugBreak : BoundOperation;
internal abstract record TransferKind;
internal sealed record FallThrough : TransferKind;
internal sealed record MethodReturn(bool HasValue) : TransferKind;
internal sealed record Predicate(bool BranchWhenTrue, StackType ConditionType = StackType.Int32) : TransferKind;
internal sealed record Comparison(StackType OperandType, IrCmpKind Kind) : TransferKind;
internal sealed record SwitchTest : TransferKind;
