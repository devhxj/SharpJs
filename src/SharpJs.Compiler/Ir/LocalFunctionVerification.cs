using System.Reflection;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Emit;

namespace SharpJs.Compiler.Ir.ILAst;

// Verification boundary for closure and local-function adoption. Every use of
// IrOp, stack-slot numbers and IrMethod.Blocks is confined to this file. The
// resulting Projection is consumed by BoundMethod, which maps it to the
// slot-free BoundOperation identity used by the target translator.
internal sealed partial class LocalFunctions
{
    internal sealed class Projection
    {
        public HashSet<IrOp> Omitted { get; } = new(ReferenceEqualityComparer.Instance);
        public Dictionary<IrOp, IrCall> Calls { get; } = new(ReferenceEqualityComparer.Instance);
        public Dictionary<IrOp, string> Captures { get; } = new(ReferenceEqualityComparer.Instance);
        public int? RemovedLocal;
        public bool OmitFrameParameter;
    }

    private sealed class ChildPlan
    {
        public bool HasHiddenParameter { get; init; }
        public HashSet<IrOp> Omitted { get; } = new(ReferenceEqualityComparer.Instance);
        public Dictionary<IrOp, string> Captures { get; } = new(ReferenceEqualityComparer.Instance);
        public Dictionary<IrOp, IrCall> Calls { get; } = new(ReferenceEqualityComparer.Instance);
    }

    private sealed class GroupPlan
    {
        public int? FrameLocal { get; init; }
        public Dictionary<string, IrLoadArg> Fields { get; } = new(StringComparer.Ordinal);
        public HashSet<IrOp> OwnerOmitted { get; } = new(ReferenceEqualityComparer.Instance);
        public Dictionary<IrOp, IrCall> OwnerCalls { get; } = new(ReferenceEqualityComparer.Instance);
        public Dictionary<IrMethod, ChildPlan> Children { get; } = new(ReferenceEqualityComparer.Instance);
    }

    private Projection Project(IrMethod method)
    {
        if (!Projections.TryGetValue(method, out var projection))
            Projections.Add(method, projection = new());
        return projection;
    }

    internal static void Build(LocalFunctions result, List<(IrMethod Ir, bool IsExport)> methods, IrMethod? initializer,
        IReadOnlySet<string>? required, IReadOnlyList<Candidate> candidates,
        IReadOnlyDictionary<System.Reflection.Metadata.MethodDefinitionHandle, LocalFunctionUseSiteProof>? proofs)
    {
        result.Children.Clear();
        result.Names.Clear();
        result.Projections.Clear();
        result.Forwarders.Clear();

        foreach (var group in candidates.GroupBy<Candidate, IrMethod>(static candidate => candidate.Owner, ReferenceEqualityComparer.Instance))
        {
            var owner = group.Key;
            var groupCandidates = group.ToList();
            var plan = ValidateGroup(owner, groupCandidates, methods, initializer, proofs);
            // A shared mutable frame cannot be scalarized. The lexical scope
            // is still recoverable when every use is a direct call within it.
            // Retain the actual ref argument and all loads/stores in that case.
            if (plan == null && !CanNestWithFrame(owner, groupCandidates, methods, initializer, proofs)) continue;

            var children = groupCandidates.Select(static candidate => candidate.Method).ToList();
            result.Children[owner] = children;
            foreach (var candidate in groupCandidates)
                result.Names[candidate.Method.JsName] = candidate.Name;

            if (plan?.FrameLocal is not int frame) continue;
            var outer = result.Project(owner);
            outer.RemovedLocal = frame;
            outer.Omitted.UnionWith(plan.OwnerOmitted);
            foreach (var (call, rewrite) in plan.OwnerCalls) outer.Calls[call] = rewrite;

            foreach (var child in children)
            {
                if (!plan.Children.TryGetValue(child, out var childPlan)) continue;
                var inner = result.Project(child);
                inner.OmitFrameParameter = childPlan.HasHiddenParameter;
                inner.Omitted.UnionWith(childPlan.Omitted);
                foreach (var (operation, name) in childPlan.Captures) inner.Captures[operation] = name;
                foreach (var (call, rewrite) in childPlan.Calls) inner.Calls[call] = rewrite;
            }
        }

        result.AnalyzeForwarders(methods, initializer, required, proofs);
    }

    private static bool CanNestWithFrame(IrMethod owner, List<Candidate> group,
        List<(IrMethod Ir, bool IsExport)> methods, IrMethod? initializer,
        IReadOnlyDictionary<System.Reflection.Metadata.MethodDefinitionHandle, LocalFunctionUseSiteProof>? proofs)
    {
        if (proofs == null || owner.Assembly is not { } assembly ||
            group.Any(c => !proofs.TryGetValue(c.Method.MethodHandle, out var proof) ||
                !proof.TreeVerified || proof.DelegateUsed || group.Any(other =>
                    c.Method.Parameters.Any(p => p.Name == other.Name)))) return false;
        var names = group.Select(c => c.Method.JsName).ToHashSet(StringComparer.Ordinal);
        var handles = group.Select(c => c.Method.MethodHandle).ToHashSet();
        if (initializer != null && HasUnsafeReference(initializer, assembly, handles, names)) return false;
        foreach (var (method, _) in methods)
        {
            if (method != owner && !group.Any(c => c.Method == method))
            {
                if (HasUnsafeReference(method, assembly, handles, names)) return false;
                continue;
            }
            if (HasPointer(method, names) || method.Blocks.Any(block => block.Ops.Any(op =>
                op is IrCall { Target: IrInlineCallTarget } ||
                op is IrCall { Target: IrModuleCallTarget { IsCrossModule: true } target } &&
                target.Assembly == assembly && handles.Contains(target.Handle)))) return false;
        }
        return true;
    }

    private static GroupPlan? ValidateGroup(IrMethod owner, List<Candidate> candidates,
        List<(IrMethod Ir, bool IsExport)> methods, IrMethod? initializer,
        IReadOnlyDictionary<System.Reflection.Metadata.MethodDefinitionHandle, LocalFunctionUseSiteProof>? proofs)
    {
        if (owner.Assembly is not { } assembly || owner == initializer || owner.GenericParameterCount != 0) return null;
        if (owner.Blocks.Any(block => block.Ops.Any(op => op is IrCall { Target: IrInlineCallTarget }))) return null;

        var members = candidates.Select(static candidate => candidate.Method).ToHashSet<IrMethod>(ReferenceEqualityComparer.Instance);
        var membersByHandle = candidates.ToDictionary(static candidate => candidate.Method.MethodHandle,
            static candidate => candidate.Method);
        var memberNames = candidates.Select(static candidate => candidate.Method.JsName).ToHashSet(StringComparer.Ordinal);

        if (proofs is not null)
        {
            foreach (var candidate in candidates)
            {
                if (!proofs.TryGetValue(candidate.Method.MethodHandle, out var proof) ||
                    !proof.TreeVerified || proof.DelegateUsed || !proof.CapturesReadOnly) return null;
            }
        }

        foreach (var (caller, _) in methods)
        {
            if (caller == owner || members.Contains(caller)) continue;
            if (HasUnsafeReference(caller, assembly, membersByHandle.Keys, memberNames)) return null;
        }
        if (initializer is not null && HasUnsafeReference(initializer, assembly, membersByHandle.Keys, memberNames)) return null;
        if (HasPointer(owner, memberNames)) return null;

        var hiddenParameters = new Dictionary<IrMethod, int>(ReferenceEqualityComparer.Instance);
        int? frame = null;
        foreach (var child in members)
        {
            if (child.Parameters.Length == 0) continue;
            var last = child.Parameters[^1];
            if (!last.IsByRef || !last.Type.Display.Contains("<>c__DisplayClass", StringComparison.Ordinal)) continue;
            var match = -1;
            for (int i = 0; i < owner.Locals.Length; i++)
            {
                var local = owner.Locals[i];
                if (local.IsValueType && local.Type.Display.Contains("<>c__DisplayClass", StringComparison.Ordinal) &&
                    last.Type.Display == local.Type.Display + "&")
                {
                    match = i;
                    break;
                }
            }
            if (match < 0) return null;
            if (frame is int existing && existing != match) return null;
            frame = match;
            hiddenParameters[child] = last.Index;
        }

        var plan = new GroupPlan { FrameLocal = frame };
        if (frame is int frameIndex)
        {
            if (!TryReadFrame(owner, frameIndex, out var fields, out var initOps)) return null;
            foreach (var (field, arg) in fields) plan.Fields[field] = arg;
            plan.OwnerOmitted.UnionWith(initOps);
            foreach (var child in members)
            {
                if (!hiddenParameters.ContainsKey(child)) continue;
                if (child.Parameters.Any(p => fields.Values.Any(v => v.ArgName == p.Name))) return null;
            }
        }

        // First pass: locate and rewrite calls from the owner to group members.
        foreach (var block in owner.Blocks)
        {
            var ops = block.Ops;
            for (int i = 0; i < ops.Length; i++)
            {
                var op = ops[i];
                if (op is IrCall { Target: IrModuleCallTarget target } call &&
                    target.Assembly == assembly && membersByHandle.TryGetValue(target.Handle, out var child))
                {
                    if (target.IsCrossModule || call.CloneReturn) return null;
                    if (hiddenParameters.ContainsKey(child))
                    {
                        if (frame is not int fi || i == 0 ||
                            ops[i - 1] is not IrMakeRef { NeedsClone: true, Target: IrLocalReferenceTarget local } reference ||
                            local.Index != fi || call.ArgSlots.Length != child.Parameters.Length ||
                            call.ArgSlots[^1] != reference.Slot) return null;
                        plan.OwnerOmitted.Add(reference);
                        plan.OwnerCalls[call] = call with { ArgSlots = call.ArgSlots.RemoveAt(call.ArgSlots.Length - 1) };
                    }
                    else if (call.ArgSlots.Length != child.Parameters.Length) return null;
                }
            }
        }

        // Second pass: reject any remaining escape, mutation or unapproved frame use.
        if (frame is int selectedFrame)
        {
            foreach (var block in owner.Blocks)
            foreach (var op in block.Ops)
            {
                if (op is IrLoadLocal load && load.Index == selectedFrame ||
                    op is IrStoreLocal store && store.Index == selectedFrame) return null;
                if (op is IrMakeRef { Target: IrLocalReferenceTarget local } && local.Index == selectedFrame &&
                    !plan.OwnerOmitted.Contains(op)) return null;
                if (op is IrStoreArg storeArg && plan.Fields.Values.Any(v => v.Index == storeArg.Index)) return null;
                if (op is IrMakeRef { Target: IrNamedReferenceTarget named } &&
                    plan.Fields.Values.Any(v => v.ArgName == named.Name)) return null;
                if (op is IrStoreField storeField && plan.Fields.ContainsKey(storeField.FieldJsName) &&
                    !plan.OwnerOmitted.Contains(op)) return null;
            }
        }

        foreach (var child in members)
        {
            if (!TryReadChild(child, assembly, membersByHandle, hiddenParameters, plan.Fields, out var childPlan)) return null;
            plan.Children[child] = childPlan;
        }
        return plan;
    }

    private static bool TryReadFrame(IrMethod owner, int frameIndex,
        out Dictionary<string, IrLoadArg> fields, out HashSet<IrOp> initOps)
    {
        fields = new(StringComparer.Ordinal);
        initOps = new(ReferenceEqualityComparer.Instance);
        if (owner.Locals[frameIndex] is not { IsValueType: true } frame ||
            !frame.Type.Display.Contains("<>c__DisplayClass", StringComparison.Ordinal)) return false;

        foreach (var block in owner.Blocks)
        {
            var ops = block.Ops;
            for (int i = 0; i + 2 < ops.Length; i++)
            {
                if (ops[i] is not IrMakeRef { NeedsClone: true, Target: IrLocalReferenceTarget local } reference ||
                    local.Index != frameIndex ||
                    ops[i + 1] is not IrLoadArg { NeedsClone: false } input ||
                    input.Index < 0 || input.Index >= owner.Parameters.Length ||
                    ops[i + 2] is not IrStoreField { ReceiverIsByRef: true, NeedsClone: false } first ||
                    !CanCapture(owner.Parameters[input.Index], first) ||
                    first.ObjectSlot != reference.Slot || first.ValueSlot != input.Slot) continue;

                var candidateFields = new Dictionary<string, IrLoadArg>(StringComparer.Ordinal);
                var candidateOps = new HashSet<IrOp>(ReferenceEqualityComparer.Instance);
                int j = i;
                while (j + 2 < ops.Length &&
                    ops[j] is IrMakeRef { NeedsClone: true, Target: IrLocalReferenceTarget cell } cellRef &&
                    cell.Index == frameIndex &&
                    ops[j + 1] is IrLoadArg { NeedsClone: false } arg &&
                    arg.Index >= 0 && arg.Index < owner.Parameters.Length &&
                    ops[j + 2] is IrStoreField { ReceiverIsByRef: true, NeedsClone: false } next &&
                    CanCapture(owner.Parameters[arg.Index], next) &&
                    next.ObjectSlot == cellRef.Slot && next.ValueSlot == arg.Slot &&
                    candidateFields.TryAdd(next.FieldJsName, arg))
                {
                    candidateOps.Add(ops[j]);
                    candidateOps.Add(ops[j + 1]);
                    candidateOps.Add(ops[j + 2]);
                    j += 3;
                }
                if (candidateFields.Count == 0) continue;
                fields = candidateFields;
                initOps = candidateOps;
                return true;
            }
        }
        return false;
    }

    private static bool CanCapture(IrParameter parameter, IrStoreField store) =>
        !parameter.IsByRef && parameter.Marshal.Kind == store.FieldMarshal.Kind &&
        parameter.Type.Display is "int32" or "int64" or "float64" or "float32" or "string" or "bool";

    private static bool TryReadChild(IrMethod child, LoadedAssembly assembly,
        Dictionary<System.Reflection.Metadata.MethodDefinitionHandle, IrMethod> membersByHandle,
        Dictionary<IrMethod, int> hiddenParameters, Dictionary<string, IrLoadArg> fields, out ChildPlan plan)
    {
        plan = new ChildPlan { HasHiddenParameter = hiddenParameters.TryGetValue(child, out _) };
        var hiddenIndex = hiddenParameters.TryGetValue(child, out var hidden) ? hidden : -1;

        foreach (var block in child.Blocks)
        {
            var ops = block.Ops;
            for (int i = 0; i < ops.Length; i++)
            {
                var op = ops[i];
                if (op is IrLoadArg source && source.Index == hiddenIndex)
                {
                    if (i + 1 >= ops.Length) return false;
                    var next = ops[i + 1];
                    if (next is IrLoadField { ReceiverIsByRef: true, NeedsClone: false } read &&
                        fields.TryGetValue(read.FieldJsName, out var ownerArg) &&
                        read.Type == ownerArg.Type &&
                        read.ObjectSlot == source.Slot && read.Slot == source.Slot)
                    {
                        plan.Captures[source] = ownerArg.ArgName;
                        plan.Omitted.Add(read);
                        i++;
                        continue;
                    }
                    if (next is IrCall { Target: IrModuleCallTarget dest } nested &&
                        dest.Assembly == assembly && !dest.IsCrossModule && !nested.CloneReturn &&
                        membersByHandle.TryGetValue(dest.Handle, out var sibling) &&
                        hiddenParameters.ContainsKey(sibling) &&
                        nested.ArgSlots.Length == sibling.Parameters.Length && nested.ArgSlots[^1] == source.Slot)
                    {
                        plan.Calls[nested] = nested with { ArgSlots = nested.ArgSlots.RemoveAt(nested.ArgSlots.Length - 1) };
                        plan.Omitted.Add(source);
                        i++;
                        continue;
                    }
                    return false;
                }

                if (op is IrCall { Target: IrModuleCallTarget callee } call &&
                    callee.Assembly == assembly && !callee.IsCrossModule && !call.CloneReturn &&
                    membersByHandle.TryGetValue(callee.Handle, out var target))
                {
                    if (hiddenParameters.ContainsKey(target) || call.ArgSlots.Length != target.Parameters.Length) return false;
                    continue;
                }
                if (op is IrLoadFunction) return false;
                if (op is not (IrLoadArg or IrLoadLocal or IrStoreLocal or IrLoadConst or IrCopy or IrBinary or IrConv or IrUnary or
                    IrLoadField { ReceiverIsByRef: true, NeedsClone: false })) return false;
            }
        }
        return true;
    }

    private static bool HasUnsafeReference(IrMethod caller, LoadedAssembly assembly,
        IEnumerable<System.Reflection.Metadata.MethodDefinitionHandle> handles, HashSet<string> names)
    {
        var set = handles.ToHashSet();
        foreach (var block in caller.Blocks)
        foreach (var op in block.Ops)
        {
            if (op is IrLoadFunction pointer && names.Contains(pointer.MethodJsName)) return true;
            if (op is IrCall { Target: IrModuleCallTarget call } &&
                call.Assembly == assembly && set.Contains(call.Handle)) return true;
        }
        return false;
    }

    private static bool HasPointer(IrMethod caller, HashSet<string> names)
    {
        foreach (var block in caller.Blocks)
        foreach (var op in block.Ops)
            if (op is IrLoadFunction pointer && names.Contains(pointer.MethodJsName)) return true;
        return false;
    }

    // A private i4 identity wrapper contributes no conversion, EH, binding
    // or dispatch. References to its method identity veto replacement.
    private void AnalyzeForwarders(List<(IrMethod Ir, bool IsExport)> methods, IrMethod? initializer,
        IReadOnlySet<string>? required,
        IReadOnlyDictionary<System.Reflection.Metadata.MethodDefinitionHandle, LocalFunctionUseSiteProof>? proofs)
    {
        foreach (var (proxy, export) in methods)
        {
            if (export || !Eligible(proxy) || proxy.Assembly == null || required?.Contains(proxy.JsName) == true ||
                Names.ContainsKey(proxy.JsName) || Children.ContainsKey(proxy)) continue;
            if (proofs?.TryGetValue(proxy.MethodHandle, out var proof) == true && proof.DelegateUsed) continue;
            if (proxy.Blocks[0].Ops is not [IrLoadArg { Index: 0, Slot: 0, NeedsClone: false },
                IrCall { ArgSlots: [0], ResultSlot: 0, CloneReturn: false, Target: IrModuleCallTarget { IsCrossModule: false } target }] ||
                target.Assembly != proxy.Assembly || target.Handle == proxy.MethodHandle) continue;
            var destination = methods.FirstOrDefault(m => !m.IsExport && m.Ir.Assembly == target.Assembly &&
                m.Ir.MethodHandle == target.Handle).Ir;
            if (destination == null || !Eligible(destination) || destination.Blocks[0].Ops.Any(op => op is IrCall) ||
                Names.ContainsKey(destination.JsName)) continue;
            var sites = new List<(IrMethod Caller, IrCall Call)>();
            if (methods.Any(m => !Inspect(m.Ir)) || initializer != null && !Inspect(initializer) || sites.Count == 0) continue;
            foreach (var (caller, call) in sites) Project(caller).Calls.Add(call, call with { Target = target });
            Forwarders.Add(proxy);

            bool Inspect(IrMethod caller)
            {
                foreach (var block in caller.Blocks)
                foreach (var op in block.Ops)
                {
                    if (op is IrLoadFunction pointer && pointer.MethodJsName == proxy.JsName) return false;
                    if (op is IrCall { Target: IrModuleCallTarget m } call && m.Assembly == proxy.Assembly &&
                        m.Handle == proxy.MethodHandle)
                    {
                        if (m.IsCrossModule || call.CloneReturn || caller == destination) return false;
                        sites.Add((caller, call));
                    }
                }
                return true;
            }
        }

        static bool Eligible(IrMethod m) => m is { IsSingleBlock: true, IsInstance: false, GenericParameterCount: 0,
            ReturnType.Display: "int32", Parameters: [{ Type.Display: "int32" }] } &&
            m.Blocks[0].Terminator is IrReturn { ValueSlot: 0 } && m.Assembly != null &&
            (m.Assembly.Metadata.GetMethodDefinition(m.MethodHandle).Attributes & MethodAttributes.MemberAccessMask) == MethodAttributes.Private;
    }
}
