using System.Reflection;
using System.Reflection.Metadata;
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
        public int OmittedFrameCount;
    }

    /// <summary>同模块的直接调用与方法取址。局部函数和转发器共享同一批验证结果，包含模块初始化器。</summary>
    private sealed class Uses
    {
        internal bool AddressTaken;
        internal readonly List<(IrMethod Caller, IrCall Call)> Calls = [];
    }

    private static Dictionary<(LoadedAssembly, MethodDefinitionHandle), Uses> IndexUses(
        List<(IrMethod Ir, bool IsExport)> methods, IReadOnlyList<IrMethod> initializers,
        IReadOnlyDictionary<IrMethod, ResumedOwner>? resumed)
    {
        var uses = new Dictionary<(LoadedAssembly, MethodDefinitionHandle), Uses>();
        foreach (var (method, _) in methods) Read(method);
        foreach (var initializer in initializers) Read(initializer);
        if (resumed != null)
            foreach (var owner in resumed.Values) Read(owner.MoveNext);
        return uses;

        Uses Get(IrModuleCallTarget target)
        {
            var key = (target.Assembly, target.Handle);
            if (!uses.TryGetValue(key, out var entry)) uses.Add(key, entry = new());
            return entry;
        }

        void Read(IrMethod method)
        {
            foreach (var block in method.Blocks)
            foreach (var op in block.Ops)
            {
                if (op is IrLoadFunction { ModuleMethod: { } pointer }) Get(pointer).AddressTaken = true;
                if (op is IrCall { Target: IrModuleCallTarget target } call) Get(target).Calls.Add((method, call));
            }
        }
    }

    /// <summary>仅在函数组内所有引用都可见时移动声明。捕获证明失败时整组保持原来的 ref 签名。</summary>
    internal void Build(List<(IrMethod Ir, bool IsExport)> methods, IReadOnlyList<IrMethod> initializers,
        IReadOnlySet<string>? required, IReadOnlyList<Candidate> candidates,
        IReadOnlyDictionary<IrMethod, LocalFunctionUseSiteProof> proofs,
        IReadOnlyDictionary<IrMethod, ResumedOwner>? resumed = null)
    {
        var uses = IndexUses(methods, initializers, resumed);
        foreach (var group in candidates.GroupBy(c => c.Owner))
        {
            var owner = group.Key;
            var recovered = resumed?.GetValueOrDefault(owner);
            var members = group.ToDictionary(c => c.Method.MethodHandle, c => c.Method);
            var names = group.Select(c => c.Name).ToHashSet(StringComparer.Ordinal);
            if (HasInline(owner) || group.Any(c => !CanNest(c.Method))) continue;
            visible.Add(owner, names);
            foreach (var candidate in group)
            {
                var parent = proofs[candidate.Method].Parent ?? owner;
                parents.Add(candidate.Method, parent);
                if (!Children.TryGetValue(parent, out var children)) Children.Add(parent, children = []);
                children.Add(candidate.Method);
                Names.Add(candidate.Method.JsName, candidate.Name);
                visible.Add(candidate.Method, names);
            }

            if (members.Values.Any(child => proofs[child].Parent != null))
                PlanNestedFrames(owner, recovered?.Body);
            else
                ProjectFrame(owner, members, members.Values.All(child => proofs[child].CapturesReadOnly), recovered?.Body);

            bool CanNest(IrMethod child)
            {
                if (!proofs.TryGetValue(child, out var proof) || proof.DelegateUsed ||
                    child.Parameters.Any(p => names.Contains(p.Name)) || HasInline(child)) return false;
                // 初始化器和其他方法不能引用词法作用域内的声明，取址也需要保留模块级身份。
                var parent = proof.Parent ?? owner;
                return uses.GetValueOrDefault((owner.Assembly!, child.MethodHandle)) is { AddressTaken: false } sites &&
                    sites.Calls.All(site => site.Caller == recovered?.MoveNext ? parent == owner :
                        site.Call.Target is IrModuleCallTarget { IsCrossModule: false } && Visible(site.Caller, parent));
            }

            bool Visible(IrMethod caller, IrMethod parent)
            {
                while (caller != parent)
                {
                    if (!members.ContainsValue(caller) || !proofs.TryGetValue(caller, out var proof)) return false;
                    caller = proof.Parent ?? owner;
                }
                return true;
            }
        }
        AnalyzeForwarders(methods, required, uses, proofs);

        static bool HasInline(IrMethod method) =>
            method.Blocks.Any(block => block.Ops.Any(op => op is IrCall { Target: IrInlineCallTarget }));
    }

    /// <summary>入口初始化给出的唯一帧身份和字段映射。可写字段要等全部调用方完成结构恢复再判断别名。</summary>
    internal sealed record Frame(IrMethod Owner, int Local, Dictionary<string, IrParameter> Fields,
        Dictionary<MethodDefinitionHandle, IrMethod> Functions);

    internal List<Frame> Frames { get; } = [];

    /// <summary>从最内层开始验证帧。内层调用可以同时携带本层和祖先的地址，
    /// 只有已验证的末尾实参才能去掉，未证明的参数继续使用原来的 ref 协议。</summary>
    private void PlanNestedFrames(IrMethod owner, StructuredMethodIr? recovered)
    {
        foreach (var child in Children[owner])
            if (Children.ContainsKey(child)) PlanNestedFrames(child, null);
        var members = Descendants(owner).ToArray();
        foreach (var local in recovered?.Method.Locals ?? owner.Locals)
        {
            if (!local.IsValueType) continue;
            var users = members.Where(member => member.Parameters.Any(parameter => parameter.IsByRef &&
                CompilerGeneratedName.TryGetDisplayClassFrame(parameter.Type, out var type) &&
                CompilerGeneratedName.IsSameDisplayClass(type, local.Type))).ToDictionary(member => member.MethodHandle);
            if (users.Count != 0) Frames.Add(new(owner, local.Index, [], users));
        }
    }

    internal IEnumerable<IrMethod> Descendants(IrMethod method)
    {
        if (!Children.TryGetValue(method, out var children)) yield break;
        foreach (var child in children)
        {
            yield return child;
            foreach (var nested in Descendants(child)) yield return nested;
        }
    }

    private void ProjectFrame(IrMethod owner, Dictionary<MethodDefinitionHandle, IrMethod> membersByHandle,
        bool readOnly, StructuredMethodIr? recovered)
    {
        var assembly = owner.Assembly!;
        var members = membersByHandle.Values;
        var hiddenParameters = new Dictionary<IrMethod, int>();
        IrLocal? frame = null;
        foreach (var child in members)
        {
            if (child.Parameters is not [.., { IsByRef: true } last] ||
                !CompilerGeneratedName.TryGetDisplayClassFrame(last.Type, out var type)) continue;
            frame ??= (recovered?.Method.Locals ?? owner.Locals).FirstOrDefault(l =>
                l.IsValueType && CompilerGeneratedName.IsSameDisplayClass(type, l.Type));
            if (frame == null || !TypeShapeInfo.SameSignature(type, frame.Type)) return;
            hiddenParameters.Add(child, last.Index);
        }
        if (frame == null) return;

        // async 入口的原始 CIL 只创建 builder。捕获初始化要在恢复后的词法入口证明。
        if (recovered != null)
        {
            Frames.Add(new(owner, frame.Index, [], hiddenParameters.Keys.ToDictionary(child => child.MethodHandle)));
            return;
        }

        var outer = new Projection { RemovedLocal = frame.Index };
        var fields = ReadInitialCaptures(owner, frame.Index, outer);
        if (fields.Values.Select(v => v.Index).Distinct().Count() != fields.Count ||
            hiddenParameters.Keys.Any(child =>
                child.Parameters.Any(p => fields.Values.Any(v => v.ArgName == p.Name)))) return;

        // 帧本身的额外读取、写入或跨分支初始化由结构化树核对。其他结构体的
        // 取址和字段写入不影响这个判断。此处只传递入口证据，不发布部分改写。
        void Defer() =>
            Frames.Add(new(owner, frame.Index, fields.ToDictionary(p => p.Key, p => owner.Parameters[p.Value.Index]),
                hiddenParameters.Keys.ToDictionary(child => child.MethodHandle)));
        if (fields.Count == 0 || !readOnly)
        {
            Defer();
            return;
        }

        // 每个被删除的帧地址都要紧邻已确认的直接调用。用一次额外读取也可能使别名逃逸。
        foreach (var block in owner.Blocks)
        {
            var ops = block.Ops;
            for (int i = 0; i < ops.Length; i++)
            {
                var op = ops[i];
                if (outer.Omitted.Contains(op)) continue;
                if (op is IrMakeRef { Target: IrLocalReferenceTarget local } reference && local.Index == frame.Index)
                {
                    if (!reference.NeedsClone || i + 1 >= ops.Length) return;
                    if (!ForwardFrame(ops[i + 1], reference.Slot, outer))
                    {
                        Defer();
                        return;
                    }
                    outer.Omitted.Add(reference);
                    i++;
                    continue;
                }
                if (op is IrLoadLocal load && load.Index == frame.Index ||
                    op is IrStoreField write && fields.ContainsKey(write.FieldJsName))
                {
                    Defer();
                    return;
                }
                if (op is IrStoreLocal store && store.Index == frame.Index ||
                    op is IrStoreArg arg && fields.Values.Any(v => v.Index == arg.Index) ||
                    op is IrMakeRef { Target: IrParameterReferenceTarget parameter } &&
                        fields.Values.Any(v => v.Index == parameter.Index) ||
                    op is IrCall call && Member(call) is { } child && !PlainCall(call, child)) return;
            }
        }

        // 先验证整组，再一次发布。递归或兄弟调用中只要仍有一个使用原帧，就不能删掉任何形参。
        var plans = new Dictionary<IrMethod, Projection> { [owner] = outer };
        foreach (var child in members)
        {
            bool hidden = hiddenParameters.TryGetValue(child, out var index);
            var inner = new Projection { OmittedFrameCount = hidden ? 1 : 0 };
            foreach (var block in child.Blocks)
            {
                var ops = block.Ops;
                for (int i = 0; i < ops.Length; i++)
                {
                    var op = ops[i];
                    if (hidden && op is IrLoadArg source && source.Index == index)
                    {
                        if (++i >= ops.Length) return;
                        var next = ops[i];
                        if (next is IrLoadField { ReceiverIsByRef: true, NeedsClone: false } read &&
                            fields.TryGetValue(read.FieldJsName, out var ownerArg) &&
                            read.Type == ownerArg.Type && read.ObjectSlot == source.Slot && read.Slot == source.Slot)
                        {
                            inner.Captures[source] = ownerArg.ArgName;
                            inner.Omitted.Add(read);
                        }
                        else if (ForwardFrame(next, source.Slot, inner)) inner.Omitted.Add(source);
                        else return;
                        continue;
                    }

                    if (op is IrCall call && Member(call) is { } target && PlainCall(call, target)) continue;
                    if (op is not (IrLoadArg or IrLoadLocal or IrStoreLocal or IrLoadConst or IrCopy or IrBinary or IrConv or IrUnary or
                        IrLoadField { ReceiverIsByRef: true, NeedsClone: false })) return;
                }
            }
            if (hidden) plans.Add(child, inner);
        }
        foreach (var (method, projection) in plans) Projections.Add(method, projection);

        IrMethod? Member(IrCall call) => call.Target is IrModuleCallTarget target && target.Assembly == assembly
            ? membersByHandle.GetValueOrDefault(target.Handle) : null;

        bool PlainCall(IrCall call, IrMethod child) =>
            !hiddenParameters.ContainsKey(child) && !call.CloneReturn && call.ArgSlots.Length == child.Parameters.Length;

        bool ForwardFrame(IrOp op, int slot, Projection plan)
        {
            if (op is not IrCall { CloneReturn: false } call || Member(call) is not { } target ||
                !hiddenParameters.ContainsKey(target) || call.ArgSlots.Length != target.Parameters.Length ||
                call.ArgSlots[^1] != slot) return false;
            plan.Calls.Add(call, call with { ArgSlots = call.ArgSlots.RemoveAt(call.ArgSlots.Length - 1) });
            return true;
        }
    }

    private static Dictionary<string, IrLoadArg> ReadInitialCaptures(IrMethod owner, int frameIndex, Projection plan)
    {
        // 只接受入口处从参数到闭包帧的连续初始化。在条件分支中才发生的赋值不能支配全部读取。
        var fields = new Dictionary<string, IrLoadArg>(StringComparer.Ordinal);
        var ops = owner.Blocks[0].Ops;
        for (int i = 0; i + 2 < ops.Length; i += 3)
        {
            if (ops[i] is not IrMakeRef { NeedsClone: true, Target: IrLocalReferenceTarget cell } address ||
                cell.Index != frameIndex ||
                ops[i + 1] is not IrLoadArg { NeedsClone: false } arg ||
                ops[i + 2] is not IrStoreField { ReceiverIsByRef: true, NeedsClone: false } store ||
                !CanCapture(owner.Parameters[arg.Index], store.FieldMarshal) ||
                store.ObjectSlot != address.Slot || store.ValueSlot != arg.Slot ||
                !fields.TryAdd(store.FieldJsName, arg)) break;
            plan.Omitted.Add(address);
            plan.Omitted.Add(arg);
            plan.Omitted.Add(store);
        }
        return fields;
    }

    internal static bool CanCapture(IrParameter parameter, MarshalSpec field) =>
        !parameter.IsByRef && parameter.Marshal.Kind == field.Kind &&
        TypeShapeInfo.PrimitiveCode(parameter.Type) is PrimitiveTypeCode.Int32 or PrimitiveTypeCode.Int64 or
            PrimitiveTypeCode.Double or PrimitiveTypeCode.Single or PrimitiveTypeCode.String or PrimitiveTypeCode.Boolean;

    /// <summary>私有恒等转发器只有在所有调用都可替换、方法身份没有被取址观察时才能省略。</summary>
    private void AnalyzeForwarders(List<(IrMethod Ir, bool IsExport)> methods, IReadOnlySet<string>? required,
        Dictionary<(LoadedAssembly, MethodDefinitionHandle), Uses> uses,
        IReadOnlyDictionary<IrMethod, LocalFunctionUseSiteProof> proofs)
    {
        foreach (var (proxy, export) in methods)
        {
            if (export || !Eligible(proxy) || required?.Contains(proxy.JsName) == true ||
                Names.ContainsKey(proxy.JsName) || Children.ContainsKey(proxy) || proofs.GetValueOrDefault(proxy).DelegateUsed)
                continue;
            if (proxy.Blocks[0].Ops is not [IrLoadArg { Index: 0, Slot: 0, NeedsClone: false },
                IrCall { ArgSlots: [0], ResultSlot: 0, CloneReturn: false, Target: IrModuleCallTarget { IsCrossModule: false } target }] ||
                target.Assembly != proxy.Assembly || target.Handle == proxy.MethodHandle) continue;
            var destination = methods.FirstOrDefault(m => !m.IsExport && m.Ir.Assembly == target.Assembly &&
                m.Ir.MethodHandle == target.Handle).Ir;
            if (destination == null || !Eligible(destination) || destination.Blocks[0].Ops.Any(op => op is IrCall) ||
                Names.ContainsKey(destination.JsName)) continue;
            if (uses.GetValueOrDefault((target.Assembly, proxy.MethodHandle)) is not { AddressTaken: false, Calls.Count: > 0 } sites ||
                sites.Calls.Any(site => site.Call.Target is IrModuleCallTarget { IsCrossModule: true } || site.Call.CloneReturn))
                continue;
            foreach (var (caller, call) in sites.Calls)
            {
                if (!Projections.TryGetValue(caller, out var plan)) Projections.Add(caller, plan = new());
                plan.Calls.Add(call, call with { Target = target });
            }
            Forwarders.Add(proxy);
        }

        static bool Eligible(IrMethod m) => m is { IsSingleBlock: true, IsInstance: false, GenericParameterCount: 0 } &&
            m.HasPrimitiveSignature(PrimitiveTypeCode.Int32, PrimitiveTypeCode.Int32) &&
            m.Blocks[0].Terminator is IrReturn { ValueSlot: 0 } && m.Assembly != null &&
            (m.Assembly.Metadata.GetMethodDefinition(m.MethodHandle).Attributes & MethodAttributes.MemberAccessMask) == MethodAttributes.Private;
    }
}
