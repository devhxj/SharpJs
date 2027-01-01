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
                named.Marshal.StoresBoundaryValue ? named.Marshal : null),
        // 内部字段的访问器在取址点触发必要的类型初始化。
        BoundMakeRef { Target: IrMemberReferenceTarget field } member when member.NeedsClone == (type == StackType.ValueType) =>
            new BoundLoadStaticField(type, field.MemberName, null, false, true, field.ReceiverTypeKey, false),
        BoundMakeModuleFieldRef field =>
            new BoundLoadStaticField(type, field.JsName, field.FromModulePath, true, false, null, false, field.Projection),
        BoundMakeFieldRef field when field.FieldIsStruct == (type == StackType.ValueType) =>
            new BoundLoadField(type, field.FieldJsName, field.ReceiverIsByRef, field.ReceiverIsValueType, false),
        BoundArrayElemRef { ExpectedElementType: null } element when element.CloneStruct == (type == StackType.ValueType) =>
            new BoundLoadElem(type, false, element.Storage.LoadCoercion),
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
        BoundCapture { Access: CaptureAccess.Load or CaptureAccess.Assign } c => c.StackType,
        BoundLoadField f => f.Type,
        BoundLoadStaticField f => f.Type,
        BoundLoadIndirect l => l.Type,
        BoundLoadElem l => l.Type,
        BoundPostfixElement update => update.Read.Type,
        BoundStorageWrite write => write.AssignedType,
        BoundUnboxAny u => u.Type,
        BoundLoadFunction or BoundArrayLength => StackType.NativeInt,
        BoundUnary u => u.Type,
        BoundBinary b => b.ComparisonKind.HasValue ? StackType.Int32 : b.Type,
        BoundConv c => c.TargetType,
        BoundDispatchCall c => c.ResultType,
        BoundArguments or BoundLoadCallback => StackType.Object,
        BoundInvokeDelegate d => d.ResultType,
        BoundNewObj { IsValueType: true } or BoundInitObj { IsRefCell: false } => StackType.ValueType,
        BoundMakeRef or BoundMakeModuleFieldRef or BoundMakeFieldRef or BoundArrayElemRef => StackType.ManagedRef,
        BoundLoadException or BoundNewObj or BoundNewArray or BoundNewDelegate or BoundNewException or
            BoundBox or BoundIsInst or BoundCastClass => StackType.Object,
        _ => null
    };

    /// <summary>消费的栈操作数个数。对验证器产生的操作，必须与 IrOperationInfo.Inputs 的长度相同。</summary>
    internal int OperandCount => this switch
    {
        BoundDispatchCall c => c.Arity + c.SlotArity,
        BoundArguments c => c.Arity,
        BoundNewObj c => c.Arity,
        BoundNewArray a => a.InitializerCount > 0 ? a.InitializerCount : a.Rank,
        BoundNewException e => (e.HasMessage ? 1 : 0) + (e.HasInner ? 1 : 0) + (e.HasParameter ? 1 : 0),
        BoundInvokeDelegate c => 1 + c.Arity,
        BoundSuspend { Kind: SuspensionPoint.Yield } => 1,
        BoundSuspend { Kind: SuspensionPoint.Task } => 2,
        BoundStoreElem => 3,
        BoundLoadElem or BoundPostfixElement or BoundArrayElemRef or BoundStoreField or BoundStoreIndirect or BoundBinary or BoundNewDelegate => 2,
        BoundCapture { Access: not CaptureAccess.Load } or BoundStoreStaticField or BoundLoadField or BoundMakeFieldRef or
            BoundLoadIndirect or BoundInitObj { IsRefCell: true } or
            BoundUnary or BoundConv or BoundBox or BoundUnboxAny or BoundIsInst or BoundCastClass or BoundThrow or
            BoundLoadFunction { IsVirtual: true } or BoundArrayLength or BoundCopy or
            BoundStoreArg or BoundStoreLocal or BoundEndFilter => 1,
        _ => 0
    };

    internal static BoundOperation Bind(IrOp operation) => operation switch
    {
        IrLoadConst op => new BoundLoadConst(op.Type, op.Value),
        IrLoadArg op => new BoundLoadArg(op.Type, op.Index, op.ArgName, op.NeedsClone),
        IrStoreArg op => new BoundStoreArg(op.Index, op.ArgName, op.Type, op.NeedsClone),
        IrLoadLocal op => new BoundLoadLocal(op.Type, op.Index, op.NeedsClone),
        IrStoreLocal op => new BoundStoreLocal(op.Index, op.Type, op.NeedsClone),
        IrMakeRef op => new BoundMakeRef(op.Target, op.Marshal, op.TypeKey, op.NeedsClone) { ValueStorage = op.ValueStorage },
        IrMakeModuleFieldRef op => new BoundMakeModuleFieldRef(op.FromModulePath, op.JsName, op.SetterName, op.Projection)
            { ValueStorage = op.ValueStorage },
        IrMakeFieldRef op => new BoundMakeFieldRef(op.FieldJsName, op.ReceiverIsByRef, op.ReceiverIsValueType, op.FieldIsStruct, op.Marshal)
            { ValueStorage = op.ValueStorage },
        IrLoadIndirect op => new BoundLoadIndirect(op.Type, op.NeedsClone),
        IrStoreIndirect op => new BoundStoreIndirect(op.NeedsClone, op.Marshal),
        IrLoadStaticField op => new BoundLoadStaticField(op.Type, op.JsName, op.FromModulePath, op.IsCrossModule, op.IsInternalTypeField, op.InternalTypeKey, op.NeedsClone, op.Projection),
        IrStoreStaticField op => new BoundStoreStaticField(op.JsName, op.SetterName, op.FromModulePath, op.IsCrossModule, op.IsInternalTypeField, op.InternalTypeKey, op.Type, op.FieldMarshal, op.NeedsClone),
        IrLoadField op => new BoundLoadField(op.Type, op.FieldJsName, op.ReceiverIsByRef, op.ReceiverIsValueType, op.NeedsClone),
        IrStoreField op => new BoundStoreField(op.FieldJsName, op.ReceiverIsByRef, op.ReceiverIsValueType, op.NeedsClone, op.FieldMarshal),
        IrNewObj op => new BoundNewObj(op.TypeKey, op.FactoryName, op.ArgSlots.Length, op.IsValueType, op.VariableName),
        IrInitObj op => new BoundInitObj(op.TypeKey, op.IsRefCell),
        IrBox op => new BoundBox(op.TypeTag, op.IsValueType) { ReferenceIdentity = op.ReferenceIdentity, Nullable = op.Nullable },
        IrUnboxAny op => new BoundUnboxAny(op.Type, op.TypeTag, op.IsValueType, op.Nullable),
        IrIsInst op => new BoundIsInst(op.TypeTag, op.TargetTypeKey),
        IrCastClass op => new BoundCastClass(op.TypeTag, op.TargetTypeKey),
        IrBinary op => new BoundBinary(op.Type, op.Op, op.IsFloat32),
        IrUnary op => new BoundUnary(op.Type, op.Op, op.IsFloat32),
        IrConv op => new BoundConv(op.TargetType, op.Kind, op.SourceType) { RoundToSingle = op.RoundToSingle },
        IrCopy op => new BoundCopy(op.Type),
        IrCall op => new BoundCall(op.ResultType, op.Target, op.ArgSlots.Length, op.CloneReturn)
            { DispatchSlot = op.DispatchSlot, SlotArity = op.SlotArgSlots.IsDefaultOrEmpty ? 0 : op.SlotArgSlots.Length },
        IrRuntimeCall op => new BoundRuntimeCall(op.ResultType, op.Operation, op.ArgSlots.Length, op.CloneReturn)
        {
            PointerSignature = op.PointerSignature,
            TaskType = op.TaskType, ElementTag = op.ElementTag, ValueStorage = op.ValueStorage, Storage = op.Storage,
            NativeFieldOffset = op.NativeFieldOffset,
            CallbackSlot = op.CallbackSlot, NotificationSlot = op.NotificationSlot,
            DispatchSlot = op.DispatchSlot, SlotArity = op.SlotArgSlots.IsDefaultOrEmpty ? 0 : op.SlotArgSlots.Length
        },
        IrLoadCallback op => new BoundLoadCallback(BoundInvocation.Bind(op.Invocation, false)),
        IrLoadFunction op => new BoundLoadFunction(op.MethodKey, op.IsVirtual, op.Invocation.Parameters.Length,
            BoundInvocation.Bind(op.Invocation, op.IsInstance), op.PointerSignature),
        IrNewDelegate op => new BoundNewDelegate(op.TypeTag, op.InvokeArity) { Boundary = op.Boundary },
        IrInvokeDelegate op => new BoundInvokeDelegate(op.ResultType, op.ArgSlots.Length, op.CloneReturn) { Boundary = op.Boundary },
        IrNewArray op => new BoundNewArray(op.Dimensions.Length, op.Layout),
        IrArrayLength => new BoundArrayLength(),
        IrLoadElem op => new BoundLoadElem(op.Type, op.CloneStruct, op.CoerceKind),
        IrStoreElem op => new BoundStoreElem(op.CloneStruct, op.Marshal) { ValueType = op.ValueType },
        IrArrayElemRef op => new BoundArrayElemRef(op.CloneStruct, op.ExpectedElementType)
            { ValueStorage = op.ValueStorage, Storage = op.Storage },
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
/// <summary>所有词法使用点共用同一绑定。可写形参保持字段的值表示，独占的入口引用只声明一次。</summary>
internal sealed record BoundCapture(string Name, StackType StackType, MarshalSpec Marshal, CaptureAccess Access) : BoundOperation
{
    internal BoundCapture(IrParameter parameter, CaptureAccess access) :
        this(parameter.Name, parameter.StackType, parameter.Marshal, access) { }

    /// <summary>在当前方法内展开的回调使用同一个声明身份。待导入及嵌套函数确定后再分配名字。</summary>
    internal ILAst.ILVariable? Local { get; init; }
    internal string BindingName => Local?.Name ?? Name;

    /// <summary>整个捕获组都不能写此绑定时，外层的读取才可合并进初始化器。</summary>
    internal bool ReadOnly { get; init; }

    /// <summary>只读绑定的初始化器可追溯到 newobj 时，组内所有读点都持有这个确切类型。</summary>
    internal string? ConstructedType { get; init; }

    /// <summary>入口已证明初始化器的每条路径都产生已定义的值，允许显式 null。</summary>
    internal bool Defined { get; init; }
}
internal enum CaptureAccess { Load, Store, Assign, Declare }
internal sealed record BoundLoadArg(StackType Type, int Index, string ArgName, bool NeedsClone) : BoundOperation;
internal sealed record BoundStoreArg(int Index, string ArgName, StackType Type, bool NeedsClone) : BoundOperation;
internal sealed record BoundLoadLocal(StackType Type, int Index, bool NeedsClone) : BoundOperation;
internal sealed record BoundStoreLocal(int Index, StackType Type, bool NeedsClone) : BoundOperation;
/// <inheritdoc cref="IrStorageAddress"/>
internal abstract record BoundStorageAddress : BoundOperation
{
    internal StackType? ValueStorage { get; init; }
}
internal sealed record BoundMakeRef(IrReferenceTarget Target, MarshalSpec Marshal, string? TypeKey, bool NeedsClone) : BoundStorageAddress;
internal sealed record BoundMakeModuleFieldRef(string FromModulePath, string JsName, string? SetterName, MarshalSpec? Projection = null) : BoundStorageAddress;
internal sealed record BoundMakeFieldRef(string FieldJsName, bool ReceiverIsByRef, bool ReceiverIsValueType, bool FieldIsStruct, MarshalSpec Marshal) : BoundStorageAddress;
internal sealed record BoundLoadIndirect(StackType Type, bool NeedsClone) : BoundOperation;
internal sealed record BoundStoreIndirect(bool NeedsClone, MarshalSpec Marshal) : BoundOperation;
internal sealed record BoundLoadStaticField(StackType Type, string JsName, string? FromModulePath, bool IsCrossModule, bool IsInternalTypeField, string? InternalTypeKey, bool NeedsClone, MarshalSpec? Projection = null) : BoundOperation;
/// <summary>只有恢复了赋值结果的写入才交付一个值。此时不能依赖目标存储替右值截断或转换。</summary>
internal abstract record BoundStorageWrite : BoundOperation
{
    internal StackType? AssignedType { get; init; }
}
internal sealed record BoundStoreStaticField(string JsName, string? SetterName, string? FromModulePath, bool IsCrossModule, bool IsInternalTypeField, string? InternalTypeKey, StackType Type, MarshalSpec FieldMarshal, bool NeedsClone) : BoundStorageWrite;
internal sealed record BoundLoadField(StackType Type, string FieldJsName, bool ReceiverIsByRef, bool ReceiverIsValueType, bool NeedsClone) : BoundOperation;
internal sealed record BoundStoreField(string FieldJsName, bool ReceiverIsByRef, bool ReceiverIsValueType, bool NeedsClone, MarshalSpec FieldMarshal) : BoundStorageWrite;
internal sealed record BoundNewObj(string TypeKey, string FactoryName, int Arity, bool IsValueType, string? VariableName = null) : BoundOperation;
internal sealed record BoundInitObj(string TypeKey, bool IsRefCell) : BoundOperation;
internal sealed record BoundBox(string TypeTag, bool IsValueType) : BoundOperation
{
    internal bool ReferenceIdentity { get; init; }
    internal bool Nullable { get; init; }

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
internal sealed record BoundIsInst(string TypeTag, string? TargetTypeKey = null) : BoundOperation;
internal sealed record BoundCastClass(string TypeTag, string? TargetTypeKey = null) : BoundOperation;
internal sealed record BoundBinary(StackType Type, IrBinaryOp Op, bool IsFloat32) : BoundOperation
{
    /// <summary>当前位置的区间证明覆盖整次 i4 加减。离开循环或条件后不应沿用这项证明。</summary>
    internal bool FitsInt32 { get; init; }

    /// <summary>比较以操作数类型执行，结果始终是 i4。结果规范化与条件发射共用同一分类。</summary>
    internal IrCmpKind? ComparisonKind => Op switch
    {
        IrBinaryOp.Ceq => IrCmpKind.Eq,
        IrBinaryOp.Cgt => IrCmpKind.Gt,
        IrBinaryOp.CgtUn => IrCmpKind.GtUn,
        IrBinaryOp.Clt => IrCmpKind.Lt,
        IrBinaryOp.CltUn => IrCmpKind.LtUn,
        _ => null
    };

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
    internal bool RoundToSingle { get; init; } = Kind == IrConvKind.R4;
    internal RuntimeOp? RequiredHelper => Kind switch
    {
        IrConvKind.I8 or IrConvKind.I when SourceType == StackType.Float64 => RuntimeOp.ConvFloatI8,
        IrConvKind.U8 or IrConvKind.U when SourceType == StackType.Float64 => RuntimeOp.ConvFloatU8,
        IrConvKind.I1 or IrConvKind.U1 or IrConvKind.I2 or IrConvKind.U2 or IrConvKind.I4 or IrConvKind.U4 when SourceType == StackType.Float64 => RuntimeOp.ConvFloatI4,
        _ when NumericConversion.For(Kind).Overflow => SourceType == StackType.Int64 ||
            TargetType is StackType.Int64 or StackType.NativeInt
                ? SourceType == StackType.Float64 ? RuntimeOp.ConvOvfFloatWide : RuntimeOp.ConvOvfWide
                : RuntimeOp.ConvOvf,
        _ when SourceType == StackType.Int64 && RoundToSingle => RuntimeOp.ConvI8Float32,
        _ => null,
    };
}
internal sealed record BoundCopy(StackType Type) : BoundOperation;

/// <summary>原始虚槽与载体实现共享接收者和返回值复制规则，载体的实参可经过编组。</summary>
internal abstract record BoundDispatchCall(StackType? ResultType, int Arity, bool CloneReturn) : BoundOperation
{
    /// <summary>非空时先探测接收者的实现槽，缺少该槽时才调用载体。</summary>
    internal string? DispatchSlot { get; init; }
    /// <summary>原始槽操作数占据前 SlotArity 个子项，零表示两条路径共用全部子项。</summary>
    internal int SlotArity { get; init; }
}

internal sealed record BoundCall(StackType? ResultType, IrCallTarget Target, int Arity, bool CloneReturn)
    : BoundDispatchCall(ResultType, Arity, CloneReturn)
{
    /// <summary>具体集合的值类型游标每次打开都独立分配。接口、生成器及用户虚槽可能交回原对象。</summary>
    internal bool CreatesValueCursor => this is
        { ResultType: StackType.ValueType, DispatchSlot: null, SlotArity: 0,
          Target: IrBoundCallTarget { Binding.SelfHosted.IsBuiltIn: true },
          RuntimeOperation: RuntimeOp.CollectionGetEnumerator or RuntimeOp.BufferGetEnumerator };

    /// <summary>已证明内联结果为此区间内的整数。单凭 i4 签名无法排除 JS 布尔值或未截断的无符号值。</summary>
    internal ILAst.Int32Range? IntegerRange { get; init; }
    /// <summary>方法指针原样转发托管调用时，最后一个操作数是待展开的实参数组。</summary>
    internal bool SpreadLast { get; init; }
}
internal sealed record BoundArguments(int Arity) : BoundOperation;
internal sealed record BoundRuntimeCall(StackType? ResultType, RuntimeOp Operation, int Arity, bool CloneReturn)
    : BoundDispatchCall(ResultType, Arity, CloneReturn)
{
    /// <inheritdoc cref="IrRuntimeCall.PointerSignature"/>
    internal StaticPointerSignature? PointerSignature { get; init; }

    /// <inheritdoc cref="IrRuntimeCall.ValueStorage"/>
    internal StackType? ValueStorage { get; init; }
    /// <inheritdoc cref="IrRuntimeCall.Storage"/>
    internal BinaryStorage? Storage { get; init; }
    /// <inheritdoc cref="IrRuntimeCall.NativeFieldOffset"/>
    internal int? NativeFieldOffset { get; init; }

    /// <summary>复合存储的取址与读取共享位置操作数。元组取址末尾的复制标记只供写回使用。</summary>
    internal (RuntimeOp Operation, int Arity)? StorageRead => Operation switch
    {
        RuntimeOp.RectangularAddress => (RuntimeOp.RectangularGet, Arity),
        RuntimeOp.TupleAddress => (RuntimeOp.TupleGet, Arity - 1),
        _ => null
    };

    /// <inheritdoc cref="IrRuntimeCall.CallbackSlot"/>
    internal string? CallbackSlot { get; init; }
    /// <inheritdoc cref="IrRuntimeCall.NotificationSlot"/>
    internal string? NotificationSlot { get; init; }
    internal string? TaskType { get; init; }
    internal string? ElementTag { get; init; }
}
internal sealed record BoundLoadCallback(BoundInvocation Invocation) : BoundOperation;
internal sealed record BoundLoadFunction(string MethodKey, bool IsVirtual, int Arity, BoundInvocation Invocation,
    StaticPointerSignature? PointerSignature) : BoundOperation
{
    /// <summary>取址后没有额外动作，实参逐项透传，结果无需复制。虚取址仍须在原处检查接收者。</summary>
    internal BoundCall? ForwardedCall => !IsVirtual && Invocation is
        { ForwardsInputs: true, Result: ILAst.Instruction { Operation: BoundCall
            { CloneReturn: false, DispatchSlot: null, Target.Web: null } call } } ? call : null;
}
internal sealed record BoundNewDelegate(string TypeTag, int InvokeArity) : BoundOperation
{
    internal WebSignature? Boundary { get; init; }
}
internal sealed record BoundInvokeDelegate(StackType? ResultType, int Arity, bool CloneReturn) : BoundOperation
{
    internal WebSignature? Boundary { get; init; }
}
/// <summary>局部向量的证明结果。Checked 只保留尚未证明安全的长度或下标检查。</summary>
internal enum ArrayAccess { Managed, Checked, Direct }
/// <summary>普通分配的操作数是各维长度。合并初始化后，操作数为依次写入的元素，Access 决定是否需要登记布局。</summary>
internal sealed record BoundNewArray(int Rank, IrArrayLayout Layout, ArrayAccess Access = ArrayAccess.Managed,
    int InitializerCount = 0) : BoundOperation;
internal sealed record BoundArrayLength() : BoundOperation;
internal sealed record BoundLoadElem(StackType Type, bool CloneStruct, string CoerceKind,
    ArrayAccess Access = ArrayAccess.Managed, PrimitiveStorage? Storage = null) : BoundOperation;
/// <summary>已证明同一数值向量位置的一次读、无检查加减一及写回。表达式交付原读取的栈值。</summary>
internal sealed record BoundPostfixElement(BoundLoadElem Read, bool Increment) : BoundOperation;
internal sealed record BoundStoreElem(bool CloneStruct, MarshalSpec Marshal, PrimitiveStorage? DirectStorage = null) : BoundStorageWrite
{
    internal Metadata.TypeInfo? ValueType { get; init; }
}
internal sealed record BoundArrayElemRef(bool CloneStruct, Metadata.TypeInfo? ExpectedElementType) : BoundStorageAddress
{
    internal PrimitiveStorage Storage { get; init; }
}
internal sealed record BoundLoadException() : BoundOperation;
internal sealed record BoundNewException(ImmutableArray<string> Types, string? DefaultMessage, bool HasMessage, bool HasInner, bool HasParameter) : BoundOperation;
internal sealed record BoundThrow() : BoundOperation;
internal sealed record BoundRethrow() : BoundOperation;
internal sealed record BoundEndFinally() : BoundOperation;
internal sealed record BoundEndFilter() : BoundOperation;
/// <summary>Yield 交付一个元素，Tick 无条件等待一轮，Task 仅在等待器尚未完成时挂起。</summary>
internal enum SuspensionPoint { Yield, Tick, Task }
internal sealed record BoundSuspend(SuspensionPoint Kind) : BoundOperation;
internal sealed record BoundDebugBreak : BoundOperation;
internal abstract record TransferKind;
internal sealed record FallThrough : TransferKind;
internal sealed record MethodReturn(bool HasValue) : TransferKind;
internal sealed record Predicate(bool BranchWhenTrue, StackType ConditionType = StackType.Int32) : TransferKind;
internal sealed record Comparison(StackType OperandType, IrCmpKind Kind) : TransferKind;
internal sealed record SwitchTest : TransferKind;
