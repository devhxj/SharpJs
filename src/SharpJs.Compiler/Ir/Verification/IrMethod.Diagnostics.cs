using System.Text;

namespace SharpJs.Compiler.Ir;

public sealed partial class IrMethod
{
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
        IrNewObj n => $"s{n.Slot} = newobj {n.TypeKey}.{n.FactoryName}({string.Join(", ", n.ArgSlots.Select(static s => "s" + s))})",
        IrInitObj i => $"initobj s{i.TargetSlot} : {i.TypeKey}",
        IrBox b => $"s{b.Slot}:Object = box {b.TypeTag} s{b.SourceSlot}",
        IrUnboxAny u => $"s{u.Slot}:{u.Type} = unbox.any {u.TypeTag} s{u.SourceSlot}",
        IrIsInst i => $"s{i.Slot}:Object = isinst {i.TypeTag} s{i.SourceSlot}",
        IrCastClass c => $"s{c.Slot}:Object = castclass {c.TypeTag} s{c.SourceSlot}",
        IrBinary b => $"s{b.Slot}:{b.Type} = {b.Op.ToString().ToLowerInvariant()} s{b.LeftSlot}, s{b.RightSlot}",
        IrUnary u => $"s{u.Slot}:{u.Type} = {u.Op.ToString().ToLowerInvariant()} s{u.SourceSlot}",
        IrConv c => $"s{c.Slot}:{c.TargetType} = conv.{c.Kind} s{c.SourceSlot}",
        IrCopy c => $"s{c.Slot}:{c.Type} = copy s{c.SourceSlot}",
        IrCall c => FormatCall(c),
        IrRuntimeCall rc => FormatDispatch(rc.DispatchSlot) + (rc.ResultSlot is { } rcs ? $"s{rcs} = runtime {rc.Operation}({string.Join(", ", rc.ArgSlots.Select(static s => "s" + s))})" : $"runtime {rc.Operation}({string.Join(", ", rc.ArgSlots.Select(static s => "s" + s))})"),
        IrLoadCallback callback => $"s{callback.Slot}:Object = callback/{callback.Invocation.Parameters.Length}",
        IrLoadFunction lf => $"s{lf.Slot}:NativeInt = {(lf.IsVirtual ? "ldvirtftn" : "ldftn")} {lf.MethodKey}",
        IrNewDelegate nd => $"s{nd.Slot}:Object = newdel (s{nd.TargetSlot}, s{nd.FnSlot}) {nd.TypeTag} Invoke/{nd.InvokeArity}",
        IrInvokeDelegate id => id.ResultSlot is { } ids ? $"s{ids} = invoke s{id.DelegateSlot}({string.Join(", ", id.ArgSlots.Select(static s => "s" + s))})" : $"invoke s{id.DelegateSlot}({string.Join(", ", id.ArgSlots.Select(static s => "s" + s))})",
        IrNewArray na => $"s{na.Slot}:Object = newarr {na.Layout.ElemTypeTag}[{string.Join(", ", na.Dimensions.Select(static i => "s" + i))}]",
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
            IrInternalStaticCallTarget i => $"{i.TypeKey}.{i.MethodJsName}",
            IrInstanceCallTarget inst => $"{(inst.IsVirtual ? "virt " : "")}{inst.DeclaringTypeKey}.{inst.MethodJsName}",
            _ => "?",
        };
        return call.ResultSlot is { } r
            ? $"s{r}:{call.ResultType} = {FormatDispatch(call.DispatchSlot)}call {target}({args})"
            : $"{FormatDispatch(call.DispatchSlot)}call {target}({args})";
    }

    private static string FormatDispatch(string? slot) => slot is null ? "" : $"dispatch {slot} | ";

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
