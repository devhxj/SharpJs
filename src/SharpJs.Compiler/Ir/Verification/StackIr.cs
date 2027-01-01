using System.Collections.Immutable;
using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

/// <summary>ECMA-335 evaluation stack verification types for typed stack-slot IR (GOAL §5.2).</summary>
public enum StackType
{
    Int32,
    Int64,
    NativeInt,
    Float64,
    ManagedRef,
    Object,
    ValueType,
}

/// <summary>一元算术、按位取反和逻辑归一化。</summary>
public enum IrUnaryOp
{
    Neg,
    Not,
    ToBoolean,
}

/// <summary>保留转换目标宽度、溢出检查和源操作数的无符号解释。</summary>
/// <remarks>数值直接采用对应的 CIL 编码，验证器只接受 NumericConversion 登记过的转换。</remarks>
public enum IrConvKind
{
    I1 = ILOpCode.Conv_i1,
    U1 = ILOpCode.Conv_u1,
    I2 = ILOpCode.Conv_i2,
    U2 = ILOpCode.Conv_u2,
    I4 = ILOpCode.Conv_i4,
    U4 = ILOpCode.Conv_u4,
    I8 = ILOpCode.Conv_i8,
    U8 = ILOpCode.Conv_u8,
    I = ILOpCode.Conv_i,
    U = ILOpCode.Conv_u,
    R4 = ILOpCode.Conv_r4,
    R8 = ILOpCode.Conv_r8,
    RUn = ILOpCode.Conv_r_un,
    OvfI1 = ILOpCode.Conv_ovf_i1,
    OvfU1 = ILOpCode.Conv_ovf_u1,
    OvfI2 = ILOpCode.Conv_ovf_i2,
    OvfU2 = ILOpCode.Conv_ovf_u2,
    OvfI4 = ILOpCode.Conv_ovf_i4,
    OvfU4 = ILOpCode.Conv_ovf_u4,
    OvfI8 = ILOpCode.Conv_ovf_i8,
    OvfU8 = ILOpCode.Conv_ovf_u8,
    OvfI = ILOpCode.Conv_ovf_i,
    OvfU = ILOpCode.Conv_ovf_u,
    OvfI1Un = ILOpCode.Conv_ovf_i1_un,
    OvfU1Un = ILOpCode.Conv_ovf_u1_un,
    OvfI2Un = ILOpCode.Conv_ovf_i2_un,
    OvfU2Un = ILOpCode.Conv_ovf_u2_un,
    OvfI4Un = ILOpCode.Conv_ovf_i4_un,
    OvfU4Un = ILOpCode.Conv_ovf_u4_un,
    OvfI8Un = ILOpCode.Conv_ovf_i8_un,
    OvfU8Un = ILOpCode.Conv_ovf_u8_un,
    OvfIUn = ILOpCode.Conv_ovf_i_un,
    OvfUUn = ILOpCode.Conv_ovf_u_un,
}

/// <summary>比较分支的谓词。浮点数的 Un 同时表示无序比较。</summary>
public enum IrCmpKind
{
    Eq, NeUn, Ge, GeUn, Gt, GtUn, Le, LeUn, Lt, LtUn,
}

/// <summary>方法形参同时记录签名、验证栈类型和模块边界表示。byref 传递位置而非值副本。</summary>
public sealed record IrParameter(int Index, string Name, TypeInfo Type, StackType StackType, MarshalSpec Marshal, bool IsValueType, bool IsByRef, bool IsFloat32);

/// <summary>按 CIL 局部索引记录存储类型，作用域中的用户变量由 ILAst 恢复。</summary>
public sealed record IrLocal(int Index, TypeInfo Type, StackType StackType, MarshalSpec Marshal, bool IsValueType, bool IsByRef, bool IsFloat32, string? StructInitTypeKey);

/// <summary>已解析的调用目标。绑定、模块调用和实例分派在这里固定，发射时无需再次搜索重载。</summary>
public abstract record IrCallTarget
{
    /// <summary>由调用点的闭合元数据签名确定。宿主成员与 extern 模板共用同一转换。</summary>
    internal WebSignature? Web { get; init; }
}

/// <summary>已按调用方向解析的闭合边界签名，供依赖收集和 JS 转换共同使用。</summary>
internal sealed record WebSignature(ImmutableArray<MarshalSpec> Parameters, MarshalSpec Result, int Offset,
    ImmutableArray<HostArgument> Arguments = default);

/// <summary>自举实现对闭合委托的观察方式和调用约定。调用位置包含实例接收者。</summary>
internal readonly record struct CallbackArgument(int Index, WebSignature? Signature, bool InvocationOnly);

public sealed record IrBoundCallTarget(BindingEntry Binding) : IrCallTarget
{
    /// <summary>擦除泛型的自举实现返回 Task 时需要恢复闭合标签。</summary>
    internal string? TaskType { get; init; }
    /// <summary>开放声明可命中多个闭合调用，ILAst 上的精确排除只约束实际调用的实例。</summary>
    internal string Signature { get; init; } = Binding.FullSignature;
    internal SignatureScope DeclaringScope { get; init; }
    /// <summary>直接读取默认比较器时的闭合元素类型。保留原始身份，避免把可空值或同名业务类型当作数值载体。</summary>
    internal TypeInfo? DefaultComparison { get; init; }
    /// <summary>自举序列工厂擦除前的闭合元素类型。局部存储分析不能从装箱标签推断它。</summary>
    internal TypeInfo? SequenceElement { get; init; }
    /// <summary>只读实例适配器已经按此类型读出值。格式化规则使用实际声明，不能从数值或字符串猜测位宽。</summary>
    internal PrimitiveTypeCode PrimitiveReceiver { get; init; }
    /// <summary>自举实现按实际长度分配返回向量，布局由该调用的闭合结果提供。</summary>
    internal IrArrayLayout? ArrayFactory { get; init; }
    /// <summary>闭合的二进制读写布局。仅在最终调用仍可观察时生成对应的字段表和默认值工厂。</summary>
    internal ImmutableArray<BinaryStorage> Storage { get; init; } = [];
    /// <summary>完成异步操作时交给 JS 的值。托管等待器保留同一任务中的原始载荷。</summary>
    internal MarshalSpec? ValueProjection { get; init; }
    /// <summary>实现以托管存储调用的回调。位置按实际适配参数排列，实例接收者占首位。</summary>
    internal ImmutableArray<CallbackArgument> Callbacks { get; init; } = [];
    /// <summary>接收者可以是恢复后的生成器序列。具体集合自己的 GetEnumerator 不需要生成器协议。</summary>
    internal bool OpensIterator { get; init; }
}

public sealed record IrModuleCallTarget(LoadedAssembly Assembly, MethodDefinitionHandle Handle, string JsName, string? FromModulePath, bool IsCrossModule, MarshalSpec ReturnMarshal, ImmutableArray<MarshalSpec> ParameterMarshals) : IrCallTarget
{
    /// <summary>该函数入口已经执行 JS 边界转换。生成委托时可直接使用签名一致的入口。</summary>
    internal bool IsBoundary { get; init; }
    /// <summary>该次调用的结果只由已恢复的原生循环消费，未暴露托管接口。</summary>
    internal bool NativeIteration { get; init; }
}

public sealed record IrInternalStaticCallTarget(LoadedAssembly Assembly, MethodDefinitionHandle Handle, string TypeKey, string MethodJsName) : IrCallTarget
{
    /// <summary>调用点已解析的闭合实参。内建运算的分量类型不能从 JS 名称或格式化签名推断。</summary>
    internal Instantiation Instance { get; init; } = Instantiation.Empty;
    /// <summary>由验证器解析的闭合签名，供结构化变换查找候选。发射器只读取 JS 名。</summary>
    internal string? Signature { get; init; }
    internal SignatureScope DeclaringScope { get; init; }
}

internal sealed record IrInlineCallTarget(InlineTemplate Template) : IrCallTarget;

/// <summary>按闭合参数决定原生边界的转换。实例接收者占第一项，动态 params 必须保留原数组。</summary>
internal enum HostArgument { Pass, Boolean, Value, SpreadValues, Dereference }

internal sealed record IrHostCallTarget(HostMember Member, bool RequiresNullCheck = false) : IrCallTarget;

public sealed record IrInstanceCallTarget(
    LoadedAssembly Assembly,
    MethodDefinitionHandle Handle,
    string DeclaringTypeKey,
    string MethodJsName,
    bool IsVirtual,
    bool ReceiverIsValueType,
    bool ReceiverIsByRef,
    bool ConstrainedNeedsBox,
    string? ConstrainedTypeTag,
    bool IsConstructorCall,
    bool HasManagedOwner) : IrCallTarget
{
    // callvirt on a nonvirtual member checks the receiver. Hidden methods
    // have distinct property keys, so that check does not change the slot.
    internal bool RequiresNullCheck { get; init; } = IsVirtual;
    // 原生实例没有托管原型。辅助方法借用声明类的实现，仍按 callvirt 要求检查接收者。
    internal bool NativeReceiver { get; init; }
    // 托管结构体不能派生。仅当实现就声明在该值类型上时，实例的方法查找等价于指定原型。
    internal bool DeclaredOnStruct { get; init; }
    /// <summary>接收者即使是派生类，该声明的槽也没有可替换的实现。直接 call 基类虚方法不具备此保证。</summary>
    internal bool FixedImplementation { get; init; }
    internal bool UseMemberAccess => !NativeReceiver &&
        (RequiresNullCheck || IsVirtual || DeclaredOnStruct && ReceiverIsValueType && HasManagedOwner);
}

/// <summary>验证阶段的一步栈操作。槽号在求值栈弹出后可复用，不能充当变量身份。</summary>
public abstract record IrOp;

public sealed record IrLoadConst(int Slot, StackType Type, object? Value) : IrOp;

public sealed record IrLoadArg(int Slot, StackType Type, int Index, string ArgName, bool NeedsClone) : IrOp;

public sealed record IrStoreArg(int Index, string ArgName, int SourceSlot, StackType Type, bool NeedsClone) : IrOp;

public sealed record IrLoadLocal(int Slot, StackType Type, int Index, bool NeedsClone) : IrOp;

public sealed record IrStoreLocal(int Index, int SourceSlot, StackType Type, bool NeedsClone) : IrOp;

/// <summary>可寻址的存储位置。多个引用可共享同一位置，写回时必须保留别名。</summary>
public abstract record IrReferenceTarget;

public sealed record IrLocalReferenceTarget(int Index) : IrReferenceTarget;

/// <summary>结构体的实例地址。写入必须更新原对象的字段，保留箱和所有现存别名。</summary>
internal sealed record IrThisReferenceTarget : IrReferenceTarget;

/// <summary>按声明槽标识参数，避免与模块字段同名或重命名后丢失地址身份。</summary>
internal sealed record IrParameterReferenceTarget(int Index) : IrReferenceTarget;

public sealed record IrNamedReferenceTarget(string Name) : IrReferenceTarget;

public sealed record IrMemberReferenceTarget(string ReceiverTypeKey, string MemberName) : IrReferenceTarget
{
    internal bool InitializeOnAddress { get; init; }
}

/// <summary>生成托管存储的地址，保留已验证的值类型表示供即时解引用使用。</summary>
/// <remarks>引用类型和宿主对象可能带有同名的引用标志，不能把它们作为已解引用的值传入自举方法。</remarks>
public abstract record IrStorageAddress : IrOp
{
    internal StackType? ValueStorage { get; init; }
}

public sealed record IrMakeRef(int Slot, IrReferenceTarget Target, MarshalSpec Marshal, string? TypeKey = null) : IrStorageAddress
{
    public bool NeedsClone { get; init; }
}

public sealed record IrMakeModuleFieldRef(int Slot, string FromModulePath, string JsName, string? SetterName, MarshalSpec? Projection = null) : IrStorageAddress;

public sealed record IrMakeFieldRef(int Slot, int ObjectSlot, string FieldJsName, bool ReceiverIsByRef, bool ReceiverIsValueType, bool FieldIsStruct, MarshalSpec Marshal) : IrStorageAddress;

public sealed record IrLoadIndirect(int Slot, StackType Type, int RefSlot, bool NeedsClone) : IrOp;

public sealed record IrStoreIndirect(int RefSlot, int ValueSlot, bool NeedsClone, MarshalSpec Marshal) : IrOp;

public sealed record IrLoadStaticField(int Slot, StackType Type, string JsName, string? FromModulePath, bool IsCrossModule, bool IsInternalTypeField, string? InternalTypeKey, bool NeedsClone, MarshalSpec? Projection = null) : IrOp;

public sealed record IrStoreStaticField(string JsName, string? SetterName, string? FromModulePath, bool IsCrossModule, bool IsInternalTypeField, string? InternalTypeKey, int SourceSlot, StackType Type, MarshalSpec FieldMarshal, bool NeedsClone) : IrOp;

public sealed record IrLoadField(int Slot, StackType Type, int ObjectSlot, string FieldJsName, bool ReceiverIsByRef, bool ReceiverIsValueType, bool NeedsClone) : IrOp;

public sealed record IrStoreField(int ObjectSlot, string FieldJsName, int ValueSlot, bool ReceiverIsByRef, bool ReceiverIsValueType, bool NeedsClone, MarshalSpec FieldMarshal) : IrOp;

public sealed record IrNewObj(int Slot, string TypeKey, string FactoryName, ImmutableArray<int> ArgSlots, bool IsValueType) : IrOp
{
    /// <summary>仅供局部变量可读性使用。类型身份和类绑定不能从候选名称反推。</summary>
    internal string? VariableName { get; init; }
}

public sealed record IrInitObj(int TargetSlot, string TypeKey, bool IsRefCell) : IrOp;

public sealed record IrBox(int Slot, int SourceSlot, string TypeTag, bool IsValueType) : IrOp
{
    // Resolution must establish a closed reference type. An unresolved
    // TypeRef also returns false from IsValueType, which alone is insufficient.
    internal bool ReferenceIdentity { get; init; }
    internal bool Nullable { get; init; }
}

public sealed record IrUnboxAny(int Slot, StackType Type, int SourceSlot, string TypeTag, bool IsValueType) : IrOp
{
    internal bool Nullable { get; init; }
}

public sealed record IrIsInst(int Slot, int SourceSlot, string TypeTag) : IrOp
{
    internal string? TargetTypeKey { get; init; }
}

public sealed record IrCastClass(int Slot, int SourceSlot, string TypeTag) : IrOp
{
    internal string? TargetTypeKey { get; init; }
}

public sealed record IrBinary(int Slot, StackType Type, IrBinaryOp Op, int LeftSlot, int RightSlot, bool IsFloat32 = false) : IrOp;

public sealed record IrUnary(int Slot, StackType Type, IrUnaryOp Op, int SourceSlot, bool IsFloat32 = false) : IrOp;

public sealed record IrConv(int Slot, StackType TargetType, IrConvKind Kind, int SourceSlot, StackType SourceType) : IrOp
{
    /// <summary>conv.r.un 的浮点结果紧接着存为 Single 时，必须保留原整数直到最终舍入。</summary>
    internal bool RoundToSingle { get; init; } = Kind == IrConvKind.R4;
}

public sealed record IrCopy(int Slot, StackType Type, int SourceSlot) : IrOp;

/// <summary>
/// 目标已解析的调用。<see cref="DispatchSlot"/> 非空时先调用接收者的接口实现或框架重写，
/// 槽不存在才执行 <see cref="Target"/> 描述的载体调用。
/// </summary>
public sealed record IrCall(int? ResultSlot, StackType? ResultType, IrCallTarget Target, ImmutableArray<int> ArgSlots, bool CloneReturn = false) : IrOp
{
    /// <summary>虚调用所用的槽名，与 类型桥接和 RTA 登记的槽同一来源。</summary>
    internal string? DispatchSlot { get; init; }

    /// <summary>
    /// 槽调用的操作数，接收者在首位。<see cref="ArgSlots"/> 已完成载体边界编整（布尔、值类型复制），
    /// 用户方法需要原始值。为空表示两组操作数相同。
    /// </summary>
    internal ImmutableArray<int> SlotArgSlots { get; init; }
}

/// <summary>已验证的自举操作。操作身份只在编译器与 BCL 之间传递。</summary>
internal sealed record IrRuntimeCall(int? ResultSlot, StackType? ResultType, RuntimeOp Operation, ImmutableArray<int> ArgSlots, bool CloneReturn = false) : IrOp
{
    /// <summary>calli 的独立签名。只在静态托管调用约定下与取址点比较。</summary>
    internal StaticPointerSignature? PointerSignature { get; init; }

    /// <summary>不能由单个 TypedArray 表示的连续元素的已验证布局。发射时与绑定共用描述符。</summary>
    internal BinaryStorage? Storage { get; init; }

    /// <summary>原生字段访问相对接收指针的字节偏移。零偏移也是字段，普通间接访问为 null。</summary>
    internal int? NativeFieldOffset { get; init; }

    /// <summary>复合存储的取址操作与普通取址共享闭合表示，其他调用留空。</summary>
    internal StackType? ValueStorage { get; init; }

    /// <summary>由验证器解析的无参实例回调槽。发射器在原操作数后追加接收实例的函数，不改变 CIL 栈形状。</summary>
    internal string? CallbackSlot { get; init; }
    /// <summary>自定义等待器的续体注册槽。内建等待器由任务模块登记，不读取宿主对象的属性。</summary>
    internal string? NotificationSlot { get; init; }

    /// <inheritdoc cref="IrCall.DispatchSlot"/>
    internal string? DispatchSlot { get; init; }

    /// <inheritdoc cref="IrCall.SlotArgSlots"/>
    internal ImmutableArray<int> SlotArgSlots { get; init; }
    public string? TaskType { get; init; }
    public string? ElementTag { get; init; }
}

/// <summary>静态托管方法指针的闭合签名。取址和使用可以来自不同的元数据行。</summary>
/// <remarks>MethodSpec 的泛型实参已经代入类型，calli 的独立签名不再声明这些形参。
/// 仍须比较参数的确切类型和顺序，包括 byref、返回类型和可变参数分界。</remarks>
internal sealed record StaticPointerSignature(SignatureIdentity Identity)
{
    internal static StaticPointerSignature? FromMethod(MethodSignature<TypeInfo> method)
    {
        if (method.Header.IsGeneric)
            method = new(new SignatureHeader(method.Header.Kind, method.Header.CallingConvention,
                method.Header.Attributes & ~SignatureAttributes.Generic), method.ReturnType,
                method.RequiredParameterCount, 0, method.ParameterTypes);
        return FromCall(method);
    }

    internal static StaticPointerSignature? FromCall(MethodSignature<TypeInfo> signature) =>
        signature.Header is { CallingConvention: SignatureCallingConvention.Default, Attributes: SignatureAttributes.None }
            ? new(new SignatureIdentity(signature)) : null;
}

/// <summary>取址仅记录捕获方式、闭合方法身份及每次间接调用时执行的操作。</summary>
/// <remarks>静态接口按约束分派后的实现标识。适配保留原方法身份。虚方法在取址时消耗接收者并判空。
/// 取址不绑定首参。每个使用者独立决定如何传入完整的调用参数。</remarks>
public sealed record IrLoadFunction(int Slot, bool IsInstance, string MethodKey, int? VirtualReceiverSlot,
    IrInvocation Invocation) : IrOp
{
    public bool IsVirtual => VirtualReceiverSlot.HasValue;
    internal StaticPointerSignature? PointerSignature { get; init; }

    /// <summary>从实际调用取得模块身份。局部函数与状态机恢复不能借用其他模块的同名导出。</summary>
    internal IrModuleCallTarget? ModuleMethod =>
        Invocation.Operations[^1] is IrCall { Target: IrModuleCallTarget module } ? module : null;
}

/// <summary>在独立求值栈上验证的非空调用体。参数按 CIL 顺序排列，实例接收者在最前。</summary>
/// <remarks>最后一步产生调用结果或执行无返回值的操作。中间操作按原顺序执行，不能泄漏到外层栈。</remarks>
public sealed record IrInvocation(ImmutableArray<StackType> Parameters, ImmutableArray<IrOp> Operations);

/// <summary>适配器按需调用的独立函数体。它不产生托管方法指针、委托身份或捕获对象。</summary>
internal sealed record IrLoadCallback(int Slot, IrInvocation Invocation) : IrOp;

/// <summary>用捕获目标和方法指针构造委托。InvokeArity 是委托 Invoke 的显式参数数目，不含 this。</summary>
public sealed record IrNewDelegate(int Slot, int TargetSlot, int FnSlot, string TypeTag, int InvokeArity) : IrOp
{
    internal WebSignature? Boundary { get; init; }
}

public sealed record IrInvokeDelegate(int? ResultSlot, StackType? ResultType, int DelegateSlot, ImmutableArray<int> ArgSlots, bool CloneReturn = false) : IrOp
{
    internal WebSignature? Boundary { get; init; }
}

/// <summary>原生引用使用声明的 JS 构造器校验。结构化记录没有构造器，擦除的联合值没有引用协变。</summary>
internal sealed record NativeArrayElement(string? Constructor, bool IsValueType);

/// <summary>直接分配与自举数组工厂共享的元素表示。ElementDefault 非空时逐项构造该闭合类型的默认值。</summary>
public sealed record IrArrayLayout(TypeInfo Element, TypeInfo? ElementDefault)
{
    internal PrimitiveStorage Storage { get; init; }
    internal string? TypedArrayCtor => Storage.TypedArray;
    /// <summary>基元、枚举及可空基元不具有协变写入和结构体复制语义。bool 与可空值使用普通 JS 数组。</summary>
    internal bool HasScalarElements => Storage.IsPrimitive ||
        NullableTypeInfo.TryGetUnderlying(Element, out var underlying) && PrimitiveStorage.FromType(underlying).IsPrimitive;
    /// <summary>普通托管引用。子向量、宿主投影及有值复制语义的元素各自保留其布局协议。</summary>
    internal bool HasReferenceElements { get; init; }
    internal string ElemTypeTag => TypeFacts.RuntimeTypeTag(Element);
    internal NativeArrayElement? NativeElement { get; init; }
    /// <summary>只在交错数组的入站边界登记子向量，普通 newarr 不遍历元素。</summary>
    internal MarshalSpec? Nested { get; init; }
    /// <summary>普通数组用元素类型直接装箱。可空值和枚举需要额外的载荷标签或声明表。</summary>
    internal object? ElementBox { get; init; }
    internal static RuntimeOp Allocation(int rank) => rank == 1 ? RuntimeOp.NewArr : RuntimeOp.RectangularArray;
}

/// <summary>向量与矩形数组共用按 CIL 顺序排列的各维长度。</summary>
public sealed record IrNewArray(int Slot, ImmutableArray<int> Dimensions, IrArrayLayout Layout) : IrOp;

public sealed record IrArrayLength(int Slot, int ArraySlot) : IrOp;

public sealed record IrLoadElem(int Slot, StackType Type, int ArraySlot, int IndexSlot, bool CloneStruct, string CoerceKind) : IrOp;

public sealed record IrStoreElem(int ArraySlot, int IndexSlot, int ValueSlot, bool CloneStruct, MarshalSpec Marshal) : IrOp
{
    /// <summary>写入值的静态类型。数组表达式可能已经向上转换，不能用它推断真实元素类型。</summary>
    internal TypeInfo? ValueType { get; init; }
}

public sealed record IrArrayElemRef(int Slot, int ArraySlot, int IndexSlot, bool CloneStruct) : IrStorageAddress
{
    /// <summary>ldelema 的闭合元素布局。读出栈类别不足以区分布尔数组、窄整数视图和无符号视图。</summary>
    internal PrimitiveStorage Storage { get; init; }
    /// <summary>可写引用必须精确匹配实际元素，跨映像比较保留完整的闭合元数据身份。</summary>
    internal TypeInfo? ExpectedElementType { get; init; }
}

public sealed record IrExceptionRegion(
    int Index,
    ExceptionRegionKind Kind,
    int TryOffset,
    int TryLength,
    int HandlerOffset,
    int HandlerLength,
    int HandlerBlockId,
    int FilterBlockId,
    int FilterOffset,
    string? CatchTypeTag);

public sealed record IrLoadException(int Slot) : IrOp;

public sealed record IrNewException(int Slot, ImmutableArray<string> Types, string? DefaultMessage,
    int? MessageSlot, int? InnerSlot, int? ParameterSlot) : IrOp;

public sealed record IrThrow(int ExceptionSlot) : IrOp;

public sealed record IrRethrow : IrOp;

public sealed record IrEndFinally : IrOp;

public sealed record IrEndFilter(int ValueSlot) : IrOp;

/// <summary>基本块的唯一出口。分支指向块身份，不能按物理排列推断目标。</summary>
public abstract record IrTerminator;

public sealed record IrReturn(int? ValueSlot) : IrTerminator;

public sealed record IrJump(int TargetBlockId) : IrTerminator;

public sealed record IrLeave(int TargetBlockId, int LeaveOffset) : IrTerminator;

public sealed record IrBranchIf(int ConditionSlot, bool BranchWhenTrue, int TrueBlockId, int FalseBlockId, StackType ConditionType = StackType.Int32) : IrTerminator;

public sealed record IrBranchCmp(int LeftSlot, int RightSlot, StackType OperandType, IrCmpKind Kind, int TrueBlockId, int FalseBlockId) : IrTerminator;

public sealed record IrSwitch(int ValueSlot, ImmutableArray<int> TargetBlockIds, int FallthroughBlockId) : IrTerminator;

/// <summary>ILSpy 原始块对应的站点操作、出口与源码位置。槽号仅在块内使用。</summary>
public sealed record IrBlock(int Id, int StartOffset, ImmutableArray<IrOp> Ops, IrTerminator Terminator)
{
    internal int[]? InstructionOffsets { get; init; }
    internal int? TerminatorOffset { get; init; }
    internal SourcePosition?[]? Origins { get; init; }
    internal SourcePosition? TerminatorOrigin { get; init; }
}

/// <summary>A method lowered to typed stack-slot IR + explicit CFG (no SSA/phi, GOAL §5.2).</summary>
public sealed partial class IrMethod
{
    internal AssemblySet? Context { get; init; }
    internal Modules.ModuleRecord? OwnerModule { get; init; }
    internal SourceSymbols.MethodPoints? Symbols { get; init; }
    internal LoadedAssembly? Assembly { get; init; }
    internal MethodDefinitionHandle MethodHandle { get; init; }
    internal StateMachineDeclaration? StateMachine { get; init; }
    /// <summary>只有带 MethodImplAttributes.Async 的 CIL 方法才在 ret 处交付解包后的值。</summary>
    internal TypeInfo? AsyncResult { get; init; }
    internal IteratorLayout? Iterator { get; init; }
    internal Instantiation Instantiation { get; init; } = Instantiation.Empty;
    public required string DisplayName { get; init; }
    public required string JsName { get; init; }
    public required bool IsInstance { get; init; }
    public required bool IsConstructor { get; init; }
    public required int GenericParameterCount { get; init; }
    public required TypeInfo ReturnType { get; init; }
    public required MarshalSpec ReturnMarshal { get; init; }
    public required ImmutableArray<IrParameter> Parameters { get; init; }
    public required ImmutableArray<IrLocal> Locals { get; init; }
    public required int MaxStackSlots { get; init; }
    public required ImmutableArray<IrBlock> Blocks { get; init; }
    /// <summary>恢复出的 lambda 在委托调用时才执行。保留其操作绑定，不写入构造工厂的控制流。</summary>
    internal ImmutableArray<IrOp>[]? TreeOperations { get; init; }
    public ImmutableArray<IrExceptionRegion> ExceptionRegions { get; init; } = [];

    /// <summary>验证器已解码的基元签名。比较闭合存储类型，不能让同名的用户类型触发标量变换。</summary>
    internal bool HasPrimitiveSignature(PrimitiveTypeCode result, params ReadOnlySpan<PrimitiveTypeCode> parameters)
    {
        if (Parameters.Length != parameters.Length || !TypeShapeInfo.IsPrimitive(ReturnType, result)) return false;
        for (int i = 0; i < parameters.Length; i++)
            if (!TypeShapeInfo.IsPrimitive(Parameters[i].Type, parameters[i])) return false;
        return true;
    }

    /// <summary>按 CFG 边中的块身份查找后继。重排块不能改变分支的目标。</summary>
    internal IrBlock? FindBlock(int id)
    {
        if ((uint)id < (uint)Blocks.Length && Blocks[id].Id == id) return Blocks[id];
        foreach (var block in Blocks)
            if (block.Id == id) return block;
        return null;
    }

    public bool IsSingleBlock => Blocks.Length == 1 && Blocks[0].Terminator is IrReturn && ExceptionRegions.IsDefaultOrEmpty;

    /// <summary>Describe the structured method, or the verified graph if no source image is attached.</summary>
    public string FormatStructure()
    {
        if (Context == null) return $"{DisplayName} verification-only blocks={Blocks.Length} slots={MaxStackSlots}";
        using var pipeline = new StructuredMethodPipeline(Context);
        return pipeline.Preview(this).Describe();
    }
}
