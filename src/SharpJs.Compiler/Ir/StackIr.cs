using System.Collections.Immutable;
using System.Reflection.Metadata;
using System.Text;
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

public enum IrBinaryOp
{
    Add,
    Sub,
    Mul,
    Div,
    DivUn,
    Rem,
    RemUn,
    AddOvf,
    AddOvfUn,
    SubOvf,
    SubOvfUn,
    MulOvf,
    MulOvfUn,
    And,
    Or,
    Xor,
    Shl,
    Shr,
    ShrUn,
    Ceq,
    Cgt,
    CgtUn,
    Clt,
    CltUn,
}

public enum IrUnaryOp
{
    Neg,
    Not,
    ToBoolean,
}

public enum IrConvKind
{
    I1, U1, I2, U2, I4, U4, I8, U8, I, U, R4, R8, RUn,
    OvfI1, OvfU1, OvfI2, OvfU2, OvfI4, OvfU4, OvfI8, OvfU8, OvfI, OvfU,
    OvfI1Un, OvfU1Un, OvfI2Un, OvfU2Un, OvfI4Un, OvfU4Un, OvfI8Un, OvfU8Un, OvfIUn, OvfUUn,
}

public enum IrCmpKind
{
    Eq, NeUn, Ge, GeUn, Gt, GtUn, Le, LeUn, Lt, LtUn,
}

public sealed record IrParameter(int Index, string Name, TypeInfo Type, StackType StackType, MarshalSpec Marshal, bool IsValueType, bool IsByRef, bool IsFloat32);

public sealed record IrLocal(int Index, TypeInfo Type, StackType StackType, MarshalSpec Marshal, bool IsValueType, bool IsByRef, bool IsFloat32, string? StructInitJsType)
{
    internal bool HasScalarClone { get; init; }
}

public abstract record IrCallTarget;

public sealed record IrBoundCallTarget(BindingEntry Binding) : IrCallTarget;

public sealed record IrModuleCallTarget(LoadedAssembly Assembly, MethodDefinitionHandle Handle, string JsName, string? FromModulePath, bool IsCrossModule, MarshalSpec ReturnMarshal, ImmutableArray<MarshalSpec> ParameterMarshals) : IrCallTarget;

public sealed record IrInternalStaticCallTarget(LoadedAssembly Assembly, MethodDefinitionHandle Handle, string TypeJsName, string MethodJsName, bool NeedsTypesImport) : IrCallTarget;

internal sealed record IrInlineCallTarget(InlineTemplate Template) : IrCallTarget;

internal sealed record IrHostCallTarget(HostMember Member) : IrCallTarget;

public sealed record IrInstanceCallTarget(
    LoadedAssembly Assembly,
    MethodDefinitionHandle Handle,
    string DeclaringTypeJsName,
    string MethodJsName,
    bool IsVirtual,
    bool ReceiverIsValueType,
    bool ReceiverIsByRef,
    bool ConstrainedNeedsBox,
    string? ConstrainedTypeTag,
    bool IsConstructorCall,
    bool NeedsTypesImport) : IrCallTarget
{
    // callvirt on a nonvirtual member checks the receiver. Hidden methods
    // have distinct property keys, so that check does not change the slot.
    internal bool RequiresNullCheck { get; init; } = IsVirtual;
    internal bool UseMemberAccess => RequiresNullCheck || IsVirtual;
}

public abstract record IrOp;

public sealed record IrLoadConst(int Slot, StackType Type, object? Value) : IrOp;

public sealed record IrLoadArg(int Slot, StackType Type, int Index, string ArgName, bool NeedsClone) : IrOp;

public sealed record IrStoreArg(int Index, string ArgName, int SourceSlot, StackType Type, bool NeedsClone) : IrOp;

public sealed record IrLoadLocal(int Slot, StackType Type, int Index, bool NeedsClone) : IrOp;

public sealed record IrStoreLocal(int Index, int SourceSlot, StackType Type, bool NeedsClone) : IrOp;

public abstract record IrReferenceTarget;

public sealed record IrLocalReferenceTarget(int Index) : IrReferenceTarget;

public sealed record IrNamedReferenceTarget(string Name) : IrReferenceTarget;

public sealed record IrMemberReferenceTarget(string ReceiverName, string MemberName) : IrReferenceTarget
{
    internal bool InitializeOnAddress { get; init; }
}

public sealed record IrMakeRef(int Slot, IrReferenceTarget Target, MarshalSpec Marshal, bool NeedsTypesImport = false, string? TypeJsName = null) : IrOp
{
    public bool NeedsClone { get; init; }
}

public sealed record IrMakeModuleFieldRef(int Slot, string FromModulePath, string JsName, string? SetterName) : IrOp;

public sealed record IrMakeFieldRef(int Slot, int ObjectSlot, string FieldJsName, bool ReceiverIsByRef, bool ReceiverIsValueType, bool FieldIsStruct, MarshalSpec Marshal) : IrOp;

public sealed record IrLoadIndirect(int Slot, StackType Type, int RefSlot, bool NeedsClone) : IrOp;

public sealed record IrStoreIndirect(int RefSlot, int ValueSlot, bool NeedsClone, MarshalSpec Marshal) : IrOp;

public sealed record IrLoadStaticField(int Slot, StackType Type, string JsName, string? FromModulePath, bool IsCrossModule, bool IsInternalTypeField, string? InternalTypeJsName, bool NeedsClone) : IrOp;

public sealed record IrStoreStaticField(string JsName, string FieldName, string? FromModulePath, bool IsCrossModule, bool IsInternalTypeField, string? InternalTypeJsName, int SourceSlot, StackType Type, MarshalSpec FieldMarshal, bool NeedsClone) : IrOp;

public sealed record IrLoadField(int Slot, StackType Type, int ObjectSlot, string FieldJsName, bool ReceiverIsByRef, bool ReceiverIsValueType, bool NeedsClone) : IrOp;

public sealed record IrStoreField(int ObjectSlot, string FieldJsName, int ValueSlot, bool ReceiverIsByRef, bool ReceiverIsValueType, bool NeedsClone, MarshalSpec FieldMarshal) : IrOp;

public sealed record IrNewObj(int Slot, string TypeJsName, string FactoryName, ImmutableArray<int> ArgSlots, bool IsValueType) : IrOp;

public sealed record IrInitObj(int TargetSlot, string TypeJsName, bool IsRefCell) : IrOp;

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

public sealed record IrIsInst(int Slot, int SourceSlot, string TypeTag) : IrOp;

public sealed record IrCastClass(int Slot, int SourceSlot, string TypeTag) : IrOp;

public sealed record IrBinary(int Slot, StackType Type, IrBinaryOp Op, int LeftSlot, int RightSlot, bool IsFloat32 = false) : IrOp;

public sealed record IrUnary(int Slot, StackType Type, IrUnaryOp Op, int SourceSlot, bool IsFloat32 = false) : IrOp;

public sealed record IrConv(int Slot, StackType TargetType, IrConvKind Kind, int SourceSlot, StackType SourceType) : IrOp;

public sealed record IrCopy(int Slot, StackType Type, int SourceSlot) : IrOp;

public sealed record IrCall(int? ResultSlot, StackType? ResultType, IrCallTarget Target, ImmutableArray<int> ArgSlots, bool CloneReturn = false) : IrOp;

public sealed record IrRuntimeCall(int? ResultSlot, StackType? ResultType, RuntimeOp Operation, ImmutableArray<int> ArgSlots, bool CloneReturn = false) : IrOp
{
    public string? TaskType { get; init; }
    public string? ElementTag { get; init; }
    public string? StructFactory { get; init; }
}

public sealed record IrLoadFunction(
    int Slot,
    bool IsInstance,
    string MethodKey,
    bool IsVirtual,
    int? VirtualReceiverSlot,
    string? FromModulePath,
    bool IsCrossModule,
    string MethodJsName,
    string? InternalTypeJsName,
    bool NeedsTypesImport) : IrOp;

public sealed record IrNewDelegate(int Slot, int TargetSlot, int FnSlot, string TypeTag) : IrOp;

public sealed record IrInvokeDelegate(int? ResultSlot, StackType? ResultType, int DelegateSlot, ImmutableArray<int> ArgSlots, bool CloneReturn = false) : IrOp;

public sealed record IrNewArray(int Slot, int LengthSlot, string? TypedArrayCtor, string ElemTypeTag, string? StructTypeJs) : IrOp
{
    internal bool NullableElements { get; init; }
    internal ImmutableArray<string> CovariantTags { get; init; }
}

public sealed record IrArrayLength(int Slot, int ArraySlot) : IrOp;

public sealed record IrLoadElem(int Slot, StackType Type, int ArraySlot, int IndexSlot, bool CloneStruct, string CoerceKind) : IrOp;

public sealed record IrStoreElem(int ArraySlot, int IndexSlot, int ValueSlot, bool CloneStruct, MarshalSpec Marshal) : IrOp;

public sealed record IrArrayElemRef(int Slot, int ArraySlot, int IndexSlot, bool CloneStruct) : IrOp
{
    internal string? ExpectedElementType { get; init; }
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

public sealed record IrNewException(int Slot, ImmutableArray<string> Types, string DefaultMessage,
    int? MessageSlot, int? InnerSlot, int? ParameterSlot) : IrOp;

public sealed record IrThrow(int ExceptionSlot) : IrOp;

public sealed record IrRethrow : IrOp;

public sealed record IrEndFinally : IrOp;

public sealed record IrEndFilter(int ValueSlot) : IrOp;

public abstract record IrTerminator;

public sealed record IrReturn(int? ValueSlot) : IrTerminator;

public sealed record IrJump(int TargetBlockId) : IrTerminator;

public sealed record IrLeave(int TargetBlockId, int LeaveOffset) : IrTerminator;

public sealed record IrBranchIf(int ConditionSlot, bool BranchWhenTrue, int TrueBlockId, int FalseBlockId, StackType ConditionType = StackType.Int32) : IrTerminator;

public sealed record IrBranchCmp(int LeftSlot, int RightSlot, StackType OperandType, IrCmpKind Kind, int TrueBlockId, int FalseBlockId) : IrTerminator;

public sealed record IrSwitch(int ValueSlot, ImmutableArray<int> TargetBlockIds, int FallthroughBlockId) : IrTerminator;

public sealed record IrBlock(int Id, int StartOffset, ImmutableArray<IrOp> Ops, IrTerminator Terminator)
{
    internal ImmutableArray<StackType> EntryStack { get; init; } = [];
    internal int ExitDepth { get; init; }
    internal int[]? InstructionOffsets { get; init; }
    internal int? TerminatorOffset { get; init; }
    internal SourcePosition?[]? Origins { get; init; }
    internal SourcePosition? TerminatorOrigin { get; init; }
}

/// <summary>A method lowered to typed stack-slot IR + explicit CFG (no SSA/phi, GOAL §5.2).</summary>
public sealed class IrMethod
{
    internal AssemblySet? Context { get; init; }
    internal SourceSymbols.MethodPoints? Symbols { get; init; }
    internal LoadedAssembly? Assembly { get; init; }
    internal MethodDefinitionHandle MethodHandle { get; init; }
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
    public ImmutableArray<IrExceptionRegion> ExceptionRegions { get; init; } = [];

    public bool IsSingleBlock => Blocks.Length == 1 && Blocks[0].Terminator is IrReturn && ExceptionRegions.IsDefaultOrEmpty;

    /// <summary>Describe the recovered control flow, including any dispatcher fallback.</summary>
    public string FormatStructure()
    {
        if (Context == null) return $"{DisplayName} verification-only blocks={Blocks.Length} slots={MaxStackSlots}";
        using var pipeline = new StructuredMethodPipeline(Context);
        return pipeline.Run(this, ExceptionRegions.IsEmpty ? null :
            MethodStructurer.PlanExceptionScopes(this, true), null).Describe();
    }

    /// <summary>Deterministic textual dump for diagnostics and unit tests.</summary>
    public string Format()
    {
        var sb = new StringBuilder();
        sb.Append("method ").Append(DisplayName);
        if (GenericParameterCount > 0) sb.Append(" generic<").Append(GenericParameterCount).Append('>');
        sb.Append(" (slots=").Append(MaxStackSlots).Append(", locals=").Append(Locals.Length).Append(")\n");
        foreach (var block in Blocks)
        {
            sb.Append("  B").Append(block.Id).Append(" @IL_").Append(block.StartOffset.ToString("X4")).Append(":\n");
            foreach (var op in block.Ops)
                sb.Append("    ").Append(FormatOp(op)).Append('\n');
            sb.Append("    ").Append(FormatTerminator(block.Terminator)).Append('\n');
        }
        return sb.ToString();
    }

    private static string FormatOp(IrOp op) => op switch
    {
        IrLoadConst c => $"s{c.Slot}:{c.Type} = const {c.Value ?? "null"}",
        IrLoadArg a => $"s{a.Slot}:{a.Type} = ldarg {a.Index} ({a.ArgName})",
        IrStoreArg a => $"starg {a.Index} ({a.ArgName}) = s{a.SourceSlot}:{a.Type}",
        IrLoadLocal l => $"s{l.Slot}:{l.Type} = ldloc {l.Index}",
        IrStoreLocal l => $"stloc {l.Index} = s{l.SourceSlot}:{l.Type}",
        IrMakeRef r => $"s{r.Slot}:ManagedRef = ref ({r.Target})",
        IrMakeModuleFieldRef r => $"s{r.Slot}:ManagedRef = ldsflda {r.FromModulePath}:{r.JsName}",
        IrMakeFieldRef f => $"s{f.Slot}:ManagedRef = ldflda s{f.ObjectSlot}.{f.FieldJsName}",
        IrLoadIndirect l => $"s{l.Slot}:{l.Type} = ldind s{l.RefSlot}",
        IrStoreIndirect s => $"stind s{s.RefSlot} = s{s.ValueSlot}",
        IrLoadStaticField f => $"s{f.Slot}:{f.Type} = ldsfld {f.JsName}",
        IrStoreStaticField f => $"stsfld {f.JsName} = s{f.SourceSlot}:{f.Type}",
        IrLoadField f => $"s{f.Slot}:{f.Type} = ldfld s{f.ObjectSlot}.{f.FieldJsName}",
        IrStoreField f => $"stfld s{f.ObjectSlot}.{f.FieldJsName} = s{f.ValueSlot}",
        IrNewObj n => $"s{n.Slot} = newobj {n.TypeJsName}.{n.FactoryName}({string.Join(", ", n.ArgSlots.Select(static s => "s" + s))})",
        IrInitObj i => $"initobj s{i.TargetSlot} : {i.TypeJsName}",
        IrBox b => $"s{b.Slot}:Object = box {b.TypeTag} s{b.SourceSlot}",
        IrUnboxAny u => $"s{u.Slot}:{u.Type} = unbox.any {u.TypeTag} s{u.SourceSlot}",
        IrIsInst i => $"s{i.Slot}:Object = isinst {i.TypeTag} s{i.SourceSlot}",
        IrCastClass c => $"s{c.Slot}:Object = castclass {c.TypeTag} s{c.SourceSlot}",
        IrBinary b => $"s{b.Slot}:{b.Type} = {b.Op.ToString().ToLowerInvariant()} s{b.LeftSlot}, s{b.RightSlot}",
        IrUnary u => $"s{u.Slot}:{u.Type} = {u.Op.ToString().ToLowerInvariant()} s{u.SourceSlot}",
        IrConv c => $"s{c.Slot}:{c.TargetType} = conv.{c.Kind} s{c.SourceSlot}",
        IrCopy c => $"s{c.Slot}:{c.Type} = copy s{c.SourceSlot}",
        IrCall c => FormatCall(c),
        IrRuntimeCall rc => rc.ResultSlot is { } rcs ? $"s{rcs} = runtime {rc.Operation}({string.Join(", ", rc.ArgSlots.Select(static s => "s" + s))})" : $"runtime {rc.Operation}({string.Join(", ", rc.ArgSlots.Select(static s => "s" + s))})",
        IrLoadFunction lf => $"s{lf.Slot}:NativeInt = {(lf.IsVirtual ? "ldvirtftn" : "ldftn")} {lf.MethodKey}",
        IrNewDelegate nd => $"s{nd.Slot}:Object = newdel (s{nd.TargetSlot}, s{nd.FnSlot})",
        IrInvokeDelegate id => id.ResultSlot is { } ids ? $"s{ids} = invoke s{id.DelegateSlot}({string.Join(", ", id.ArgSlots.Select(static s => "s" + s))})" : $"invoke s{id.DelegateSlot}({string.Join(", ", id.ArgSlots.Select(static s => "s" + s))})",
        IrNewArray na => $"s{na.Slot}:Object = newarr {na.ElemTypeTag}[s{na.LengthSlot}]",
        IrArrayLength al => $"s{al.Slot}:NativeInt = ldlen s{al.ArraySlot}",
        IrLoadElem le => $"s{le.Slot}:{le.Type} = ldelem s{le.ArraySlot}[s{le.IndexSlot}]",
        IrStoreElem se => $"stelem s{se.ArraySlot}[s{se.IndexSlot}] = s{se.ValueSlot}",
        IrArrayElemRef ae => $"s{ae.Slot}:ManagedRef = ldelema s{ae.ArraySlot}[s{ae.IndexSlot}]",
        IrThrow t => $"throw s{t.ExceptionSlot}",
        IrLoadException le => $"s{le.Slot}:Object = ldex",
        IrNewException ne => $"s{ne.Slot}:Object = newex {ne.Types[0]}",
        IrRethrow => "rethrow",
        IrEndFinally => "endfinally",
        IrEndFilter ef => $"endfilter s{ef.ValueSlot}",
        _ => op.ToString() ?? string.Empty,
    };

    private static string FormatCall(IrCall call)
    {
        var args = string.Join(", ", call.ArgSlots.Select(static s => "s" + s));
        var target = call.Target switch
        {
            IrBoundCallTarget b => $"bound:{b.Binding.RuntimeExport}",
            IrHostCallTarget h => $"host:{h.Member.Operation} {h.Member.Global ?? "this"}.{h.Member.Name}",
            IrModuleCallTarget m => (m.IsCrossModule ? m.FromModulePath + ":" : string.Empty) + m.JsName,
            IrInternalStaticCallTarget i => $"{i.TypeJsName}.{i.MethodJsName}",
            IrInstanceCallTarget inst => $"{(inst.IsVirtual ? "virt " : "")}{inst.DeclaringTypeJsName}.{inst.MethodJsName}",
            _ => "?",
        };
        return call.ResultSlot is { } r
            ? $"s{r}:{call.ResultType} = call {target}({args})"
            : $"call {target}({args})";
    }

    private static string FormatTerminator(IrTerminator terminator) => terminator switch
    {
        IrReturn r => r.ValueSlot is { } v ? $"ret s{v}" : "ret",
        IrJump j => $"br B{j.TargetBlockId}",
        IrLeave l => $"leave B{l.TargetBlockId}",
        IrBranchIf b => $"br{(b.BranchWhenTrue ? "true" : "false")} s{b.ConditionSlot} -> B{b.TrueBlockId} else B{b.FalseBlockId}",
        IrBranchCmp b => $"b{b.Kind} s{b.LeftSlot}, s{b.RightSlot} -> B{b.TrueBlockId} else B{b.FalseBlockId}",
        IrSwitch sw => $"switch s{sw.ValueSlot} [{string.Join(", ", sw.TargetBlockIds.Select(static b => "B" + b))}] default B{sw.FallthroughBlockId}",
        _ => terminator.ToString() ?? string.Empty,
    };
}
