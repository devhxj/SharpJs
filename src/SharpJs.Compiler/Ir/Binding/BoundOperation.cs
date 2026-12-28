using System.Collections.Immutable;
using SharpJs.Compiler.Emit;

namespace SharpJs.Compiler.Ir;

// A binding describes observable semantics only. Operands are children of the
// target expression. No evaluation-stack location survives this boundary.
internal abstract record BoundOperation
{
    /// <summary>取址时核实的值表示。引用类型、宿主值和不能借用的地址不提供这项证明。</summary>
    internal StackType? AddressedValue => this switch
    {
        BoundStorageAddress storage => storage.ValueStorage,
        BoundRuntimeCall { StorageRead: not null } storage => storage.ValueStorage,
        _ => null
    };

    /// <summary>只改变接收者的表示。值类型的存储身份保持不变，真实 ref 实参仍由原操作消费。</summary>
    internal BoundOperation? WithValueReceiver() => this switch
    {
        BoundCall { DispatchSlot: null, Target: IrInstanceCallTarget { ReceiverIsValueType: true,
            ReceiverIsByRef: true, ConstrainedNeedsBox: false } target } call =>
            call with { Target = target with { ReceiverIsByRef = false } },
        BoundLoadField { ReceiverIsByRef: true } load => load with { ReceiverIsByRef = false, ReceiverIsValueType = true },
        BoundStoreField { ReceiverIsByRef: true } store => store with { ReceiverIsByRef = false, ReceiverIsValueType = true },
        BoundMakeFieldRef { ReceiverIsByRef: true } field => field with { ReceiverIsByRef = false, ReceiverIsValueType = true },
        _ => null
    };

    /// <summary>把只在当前位置解引用的地址还原为存储读取，沿用字段判空和数组下标检查。</summary>
    /// <remarks>结构体接收者借用存储，不得克隆。带元素类型检查的地址不能改为普通数组读取。</remarks>
    internal BoundOperation? ImmediateRead(StackType type) => this switch
    {
        BoundMakeRef { Target: IrNamedReferenceTarget field } named when named.NeedsClone == (type == StackType.ValueType) =>
            new BoundLoadStaticField(type, field.Name, null, false, false, null, false,
                named.Marshal.TextEnum == null ? null : named.Marshal),
        // 内部字段的访问器在取址点触发必要的类型初始化。
        BoundMakeRef { Target: IrMemberReferenceTarget field } member when member.NeedsClone == (type == StackType.ValueType) =>
            new BoundLoadStaticField(type, field.MemberName, null, false, true, field.ReceiverName, false),
        BoundMakeModuleFieldRef field =>
            new BoundLoadStaticField(type, field.JsName, field.FromModulePath, true, false, null, false, field.Projection),
        BoundMakeFieldRef field when field.FieldIsStruct == (type == StackType.ValueType) =>
            new BoundLoadField(type, field.FieldJsName, field.ReceiverIsByRef, field.ReceiverIsValueType, false),
        BoundArrayElemRef { ExpectedElementType: null } element when element.CloneStruct == (type == StackType.ValueType) =>
            new BoundLoadElem(type, false, ""),
        BoundUnboxAny { Type: StackType.ManagedRef } box => box with { Type = type, BorrowValue = true },
        _ => null
    };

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
        BoundNewArray a => a.Rank,
        BoundInvokeDelegate c => 1 + c.Arity,
        BoundSuspend { Yield: true } => 1,
        BoundStoreElem => 3,
        BoundLoadElem or BoundArrayElemRef or BoundStoreField or BoundStoreIndirect or BoundBinary or BoundNewDelegate => 2,
        BoundStoreStaticField or BoundLoadField or BoundMakeFieldRef or BoundLoadIndirect or BoundInitObj { IsRefCell: true } or
            BoundUnary or BoundConv or BoundBox or BoundUnboxAny or BoundIsInst or BoundCastClass or BoundThrow or
            BoundLoadFunction { IsVirtual: true } or BoundArrayLength or BoundCopy => 1,
        _ => 0
    };

    internal static BoundOperation Bind(IrOp operation) => operation switch
    {
        IrLoadConst op => new BoundLoadConst(op.Type, op.Value),
        IrLoadArg op => new BoundLoadArg(op.Type, op.Index, op.ArgName, op.NeedsClone),
        IrStoreArg op => new BoundStoreArg(op.Index, op.ArgName, op.Type, op.NeedsClone),
        IrLoadLocal op => new BoundLoadLocal(op.Type, op.Index, op.NeedsClone),
        IrStoreLocal op => new BoundStoreLocal(op.Index, op.Type, op.NeedsClone),
        IrMakeRef op => new BoundMakeRef(op.Target, op.Marshal, op.TypeJsName, op.NeedsClone) { ValueStorage = op.ValueStorage },
        IrMakeModuleFieldRef op => new BoundMakeModuleFieldRef(op.FromModulePath, op.JsName, op.SetterName, op.Projection)
            { ValueStorage = op.ValueStorage },
        IrMakeFieldRef op => new BoundMakeFieldRef(op.FieldJsName, op.ReceiverIsByRef, op.ReceiverIsValueType, op.FieldIsStruct, op.Marshal)
            { ValueStorage = op.ValueStorage },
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
            TaskType = op.TaskType, ElementTag = op.ElementTag, ValueStorage = op.ValueStorage,
            CallbackSlot = op.CallbackSlot,
            DispatchSlot = op.DispatchSlot, SlotArity = op.SlotArgSlots.IsDefaultOrEmpty ? 0 : op.SlotArgSlots.Length
        },
        IrLoadFunction op => new BoundLoadFunction(op.MethodKey, op.IsVirtual, op.Invocation.Parameters.Length,
            BoundInvocation.Bind(op.Invocation, op.IsInstance)),
        IrNewDelegate op => new BoundNewDelegate(op.TypeTag, op.InvokeArity),
        IrInvokeDelegate op => new BoundInvokeDelegate(op.ResultType, op.ArgSlots.Length, op.CloneReturn),
        IrNewArray op => new BoundNewArray(op.Dimensions.Length, op.TypedArrayCtor, op.ElemTypeTag,
            op.ElementDefault, op.CovariantTags, op.NativeElement),
        IrArrayLength => new BoundArrayLength(),
        IrLoadElem op => new BoundLoadElem(op.Type, op.CloneStruct, op.CoerceKind),
        IrStoreElem op => new BoundStoreElem(op.CloneStruct, op.Marshal),
        IrArrayElemRef op => new BoundArrayElemRef(op.CloneStruct, op.ExpectedElementType) { ValueStorage = op.ValueStorage },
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
/// <inheritdoc cref="IrStorageAddress"/>
internal abstract record BoundStorageAddress : BoundOperation
{
    internal StackType? ValueStorage { get; init; }
}
internal sealed record BoundMakeRef(IrReferenceTarget Target, MarshalSpec Marshal, string? TypeJsName, bool NeedsClone) : BoundStorageAddress;
internal sealed record BoundMakeModuleFieldRef(string FromModulePath, string JsName, string? SetterName, MarshalSpec? Projection = null) : BoundStorageAddress;
internal sealed record BoundMakeFieldRef(string FieldJsName, bool ReceiverIsByRef, bool ReceiverIsValueType, bool FieldIsStruct, MarshalSpec Marshal) : BoundStorageAddress;
internal sealed record BoundLoadIndirect(StackType Type, bool NeedsClone) : BoundOperation;
internal sealed record BoundStoreIndirect(bool NeedsClone, MarshalSpec Marshal) : BoundOperation;
internal sealed record BoundLoadStaticField(StackType Type, string JsName, string? FromModulePath, bool IsCrossModule, bool IsInternalTypeField, string? InternalTypeJsName, bool NeedsClone, MarshalSpec? Projection = null) : BoundOperation;
internal sealed record BoundStoreStaticField(string JsName, string FieldName, string? FromModulePath, bool IsCrossModule, bool IsInternalTypeField, string? InternalTypeJsName, StackType Type, MarshalSpec FieldMarshal, bool NeedsClone) : BoundOperation;
internal sealed record BoundLoadField(StackType Type, string FieldJsName, bool ReceiverIsByRef, bool ReceiverIsValueType, bool NeedsClone) : BoundOperation;
internal sealed record BoundStoreField(string FieldJsName, bool ReceiverIsByRef, bool ReceiverIsValueType, bool NeedsClone, MarshalSpec FieldMarshal) : BoundOperation;
internal sealed record BoundNewObj(string TypeJsName, string FactoryName, int Arity, bool IsValueType) : BoundOperation;
internal sealed record BoundInitObj(string TypeJsName, bool IsRefCell) : BoundOperation;
internal sealed record BoundBox(string TypeTag, bool IsValueType, bool ReferenceIdentity, bool Nullable = false) : BoundOperation
{
    // 引用类型保留原值，Nullable<T> 无值时返回 null。两者都不能推导出非空。
    internal bool AlwaysAllocates => IsValueType && !Nullable;
}
internal sealed record BoundUnboxAny(StackType Type, string TypeTag, bool IsValueType, bool Nullable = false) : BoundOperation
{
    /// <summary>只借用箱内值。用于立即解引用或由外层完成复制的读取，不可作为独立副本保存。</summary>
    internal bool BorrowValue { get; init; }

    internal RuntimeOp Helper => Nullable ? RuntimeOp.NullableUnbox :
        Type == StackType.ManagedRef ? RuntimeOp.UnboxReference : BorrowValue ? RuntimeOp.UnboxValue : RuntimeOp.UnboxAny;
}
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
    /// <inheritdoc cref="IrRuntimeCall.ValueStorage"/>
    internal StackType? ValueStorage { get; init; }

    /// <summary>复合存储的取址与读取共享位置操作数。元组取址末尾的复制标记只供写回使用。</summary>
    internal (RuntimeOp Operation, int Arity)? StorageRead => Operation switch
    {
        RuntimeOp.RectangularAddress => (RuntimeOp.RectangularGet, Arity),
        RuntimeOp.TupleAddress => (RuntimeOp.TupleGet, Arity - 1),
        _ => null
    };

    /// <inheritdoc cref="IrRuntimeCall.CallbackSlot"/>
    internal string? CallbackSlot { get; init; }
    internal string? TaskType { get; init; }
    internal string? ElementTag { get; init; }
    /// <inheritdoc cref="BoundCall.DispatchSlot"/>
    internal string? DispatchSlot { get; init; }
    internal int SlotArity { get; init; }
}
internal sealed record BoundLoadFunction(string MethodKey, bool IsVirtual, int Arity, BoundInvocation Invocation) : BoundOperation;
internal sealed record BoundNewDelegate(string TypeTag, int InvokeArity) : BoundOperation;
internal sealed record BoundInvokeDelegate(StackType? ResultType, int Arity, bool CloneReturn) : BoundOperation;
internal sealed record BoundNewArray(int Rank, string? TypedArrayCtor, string ElemTypeTag, Metadata.TypeInfo? ElementDefault,
    ImmutableArray<string> CovariantTags, NativeArrayElement? NativeElement) : BoundOperation
{
    internal RuntimeOp Allocation => Rank == 1 ? RuntimeOp.NewArr : RuntimeOp.RectangularArray;
}
internal sealed record BoundArrayLength() : BoundOperation;
internal sealed record BoundLoadElem(StackType Type, bool CloneStruct, string CoerceKind) : BoundOperation;
internal sealed record BoundStoreElem(bool CloneStruct, MarshalSpec Marshal) : BoundOperation;
internal sealed record BoundArrayElemRef(bool CloneStruct, string? ExpectedElementType) : BoundStorageAddress;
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
