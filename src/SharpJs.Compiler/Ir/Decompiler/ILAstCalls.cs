using ICSharpCode.Decompiler.TypeSystem;
using SharpJs.Compiler.Ir.ILAst;
using IL = ICSharpCode.Decompiler.IL;

namespace SharpJs.Compiler.Ir;

internal sealed partial class ILAstTranslation
{
    private sealed partial class Expressions
    {
        // Translate in CIL order. Before a later prefix or a JS operation
        // (receiver lookup, ref.get, template substitution) can run, freeze
        // the preceding reads whose value could change.
        private List<StLoc>? scratch;

        private ILInstruction[] Arguments(IL.ILInstruction[] nodes, List<StLoc> prefix, BoundOperation? op = null)
        {
            if (nodes.Length == 0) return [];
            var values = new ILInstruction[nodes.Length];
            int pending = 0;
            for (int i = 0; i < nodes.Length; i++)
            {
                // Nested reads take a different buffer. On return the empty
                // list can be reused across siblings and later statements.
                var local = scratch ?? [];
                scratch = null;
                var value = Read(nodes[i], local);
                var force = op != null && ILInlining.NeedsSnapshot(op, i, values[0], value) &&
                    !(i > 0 && nodes[0] is IL.NullableUnwrap { RefInput: false } && CallTargetFacts.CanUseOptionalAccess(op)) &&
                    !(op is BoundStoreIndirect && i == 1 && values[0] is Instruction
                        { Operation: BoundMakeRef { Target: IrLocalReferenceTarget } } && SemanticHelper.IsPure(value.Flags));
                if (local.Count != 0 || force)
                {
                    // 这次前缀没有改写的局部变量仍可能被后一个实参改写。只越过常量和
                    // 已冻结的值，保留最早仍须核对的读点，例如 F(x, G(), x = H())。
                    int earliest = i;
                    for (int previous = pending; previous < i; previous++)
                    {
                        // ldloca 只选定局部存储。实参仍先求值，再由实例调用读取该位置，
                        // 即使实参通过 ref 替换了整个结构体也能看到新值。字段和元素取址可能抛错。
                        if (previous == 0 && nodes[0] is IL.LdLoca &&
                            values[0] is Instruction { Operation: BoundMakeRef { Target: IrLocalReferenceTarget or IrParameterReferenceTarget } } &&
                            op is BoundCall { Target: IrInstanceCallTarget { ReceiverIsByRef: true, ReceiverIsValueType: true } }
                                or BoundStoreField { ReceiverIsByRef: true } or BoundStoreIndirect)
                            continue;
                        if (!ILInlining.IsStableOperand(values[previous]) || values[previous] is LdLoc earlier &&
                            local.Any(s => s.Variable == earlier.Variable ||
                                (s.Value.Flags & InstructionFlags.MayWriteLocals) != 0))
                            values[previous] = owner.Snapshot(values[previous], prefix, "operand order");
                        else if (values[previous] is LdLoc { Variable.Kind: not VariableKind.StackSlot })
                            earliest = Math.Min(earliest, previous);
                    }
                    pending = earliest;
                    prefix.AddRange(local);
                }
                local.Clear();
                scratch = local;
                values[i] = force ? owner.Snapshot(value, prefix,
                    op is BoundCall { Target: IrInlineCallTarget } ? "template use" : "receiver or repeated operand") : value;
            }
            return values;
        }

        private ILInstruction Apply(IL.ILInstruction node, BoundOperation op, IL.ILInstruction[] args, List<StLoc> prefix)
        {
            if (op.OperandCount != args.Length)
                throw new Rejected(node, "operand count changed");
            return Operation(op, owner.Origin(node), Arguments(args, prefix, op));
        }

        protected override ILInstruction VisitCall(IL.Call inst, List<StLoc> prefix) => Call(inst, prefix);
        protected override ILInstruction VisitCallVirt(IL.CallVirt inst, List<StLoc> prefix) => Call(inst, prefix);
        protected override ILInstruction VisitNewObj(IL.NewObj inst, List<StLoc> prefix) => Call(inst, prefix);
        protected override ILInstruction VisitLdVirtFtn(IL.LdVirtFtn inst, List<StLoc> prefix) => Unary(inst, prefix);
        protected override ILInstruction VisitLdFtn(IL.LdFtn inst, List<StLoc> prefix) =>
            owner.Site(inst) is [BoundLoadFunction pointer] ? Operation(pointer, owner.Origin(inst))
                : throw new Rejected(inst, "unresolved function pointer");

        private ILInstruction Call(IL.CallInstruction call, List<StLoc> prefix)
        {
            var site = owner.Site(call);
            var origin = owner.Origin(call);
            IL.ILInstruction[] nodes = [.. call.Arguments];
            if (site.Length == 0 && IsTreeCompile(call) && nodes is [var tree, ..] &&
                (tree is IL.ILFunction || tree is IL.LdLoc { Variable.StoreInstructions: [IL.StLoc { Value: IL.ILFunction }] }))
            {
                if (DirectTreeCompile(call)) return Read(tree, prefix);
                // 工厂不依赖解释偏好。照常传入实参，保证其副作用和异常发生在创建委托之前。
                return Apply(call, new BoundInvokeDelegate(StackType.Object, nodes.Length - 1, false), nodes, prefix);
            }
            if (call is IL.NewObj { ILRangeIsEmpty: true, Parent: IL.StLoc })
            {
                var (source, factory) = ConstructionSite(call, site);
                if (factory is [.., BoundStoreIndirect])
                    return StoredFactory(source, factory, nodes, prefix);
            }
            if (site.LastOrDefault() is not { } op) throw new Rejected(call, "missing verified call target");
            if (site is [BoundRuntimeCall { Operation: RuntimeOp.AwaitTask } direct] && nodes is [var inputTask])
                return AwaitTask(TaskAwaitProtocol.Direct(direct), Read(inputTask, prefix), origin, prefix);
            // 同一条可达性证明用于原生 async 恢复与回调捕获。只消去自举模块中无初始化
            // 副作用的协议调用。其余操作数必须是普通局部读取或常量，保留回调表达式的一次求值。
            if (site.Length == 1 && owner.target.Bindings?.Runtime?.IsIdentityCapture(op) == true &&
                nodes is [var callback, ..] && nodes.Skip(1).All(n => n is IL.LdLoc or IL.LdNull or IL.LdcI4))
            {
                owner.target.Rewrites++;
                return Read(callback, prefix);
            }
            if (call is IL.Call { IsLifted: true } && op is BoundCall or BoundRuntimeCall && nodes.Length is 1 or 2 && op.OperandCount == nodes.Length)
                return Lift(call, nodes, prefix, args => Operation(op, origin, args));
            if (owner.projection.Calls.TryGetValue(op, out var projected) == true)
            {
                owner.target.Rewrites++;
                op = projected;
                nodes = nodes[..projected.Arity];
            }
            if (op is BoundNewDelegate creation && nodes is [var receiver, IL.LdFtn or IL.LdVirtFtn] &&
                owner.Site(nodes[1]) is [BoundLoadFunction pointer] &&
                (!pointer.IsVirtual || receiver is IL.LdLoc a && nodes[1] is IL.LdVirtFtn { Argument: IL.LdLoc b } &&
                    a.Variable == b.Variable))
            {
                owner.visited.Add(nodes[1].GetType().Name);
                return new DelegateValue(pointer, creation, Read(receiver, prefix), origin);
            }
            if (op is BoundCopy && call is IL.NewObj && nodes.Length == 1)
                return Expand(call, site, Arguments(nodes, prefix), prefix);
            if (!IsCallTarget(call, op))
                throw new Rejected(call, "invalid verified call target");
            if (site is [BoundCall { Target.Web: { Arguments.IsDefault: false } host } invocation])
                return HostInvocation(call, invocation, host, nodes, prefix);
            // 仅有一次立即读取且其余操作数全是常量时，地址不会逃逸，也没有后续实参能改写它。
            // 在创建实参快照之前恢复读取，否则临时变量会把原本相邻的取址和解引用分开。
            if (nodes is [var address] && site is [BoundLoadIndirect { NeedsClone: false } read, ..] &&
                owner.Projection(call).ReadsReceiverWithConstants(site))
            {
                var input = ReadStorage(address, read, prefix);
                if (ILInlining.RequiresSnapshot(op, 0) && !ILInlining.IsStable(input))
                    input = owner.Snapshot(input, prefix, "receiver value");
                var operands = new ILInstruction[site.Length - 1];
                operands[0] = input;
                for (int i = 1; i < operands.Length; i++) operands[i] = Operation(site[i], origin);
                return Operation(op, origin, operands);
            }
            var values = Arguments(nodes, prefix, op);
            // A direct RVA initializer needs only the bytes. Do not embed the
            // input MVID and field identity in a literal array initializer.
            if (op.RuntimeOperation is RuntimeOp.InitializeArray or RuntimeOp.InitializeSpan &&
                values is [.., Instruction { Operation: BoundLoadConst { Value: string field } }] &&
                field.IndexOf('\0') is >= 0 and var start)
                values[^1] = Constant(field[start..], StackType.Object, origin);
            if (op is BoundNewException exception)
            {
                // These constructors only permute message, inner exception and parameter.
                // A changed call must not silently drop an argument or evaluate another twice.
                if (!owner.Projection(call).Arguments.TryGetValue(exception, out var order) ||
                    order.Length != values.Length || order.Length != op.OperandCount)
                    throw new Rejected(call, "invalid exception argument count");
                for (int index = 0; index < order.Length; index++)
                    if (!order.Contains(index)) throw new Rejected(call, "invalid exception argument order");
                return Operation(op, origin, order.Select(index => values[index]).ToArray());
            }
            if (site.Length == 1)
            {
                if (op.OperandCount != values.Length)
                    throw new Rejected(call, "verified call arity mismatch");
                // 闭合标量的本地地址只在自举入口读一次。先保存可能改写它的实参，再读取局部。
                // 不提前读取字段、数组或外部 ref，它们的取址可能先抛异常或执行用户代码。
                if (values is [Instruction { Operation: BoundMakeRef
                    { ValueStorage: not null and not StackType.ValueType, NeedsClone: false, Marshal.StoresBoundaryValue: false } local } cell, _, ..] &&
                    owner.target.LocalStorage(local) is { } variable &&
                    owner.target.Bindings?.Runtime?.AcceptsValue(op) == true)
                {
                    int last = values.Length - 1;
                    while (last > 0 && ILInlining.IsStableOperand(values[last])) last--;
                    // 后一个调用也能修改前一个实参读到的局部变量，按原序冻结到最后一个有副作用的实参。
                    for (int i = 1; i <= last; i++)
                        if (values[i] is not Instruction { Operation: BoundLoadConst })
                            values[i] = owner.Snapshot(values[i], prefix, "receiver read after arguments");
                    values[0] = new LdLoc(variable, cell.Origin);
                    owner.target.Rewrites++;
                }
                return Operation(op, origin, values);
            }
            return Expand(call, site, values, prefix);
        }

        /// <summary>把一次性地址还原为原存储的读取。保留字段判空和数组边界检查，真实引用仍调用 getter。</summary>
        private ILInstruction ReadStorage(IL.ILInstruction address, BoundLoadIndirect read, List<StLoc> prefix)
        {
            var value = Read(address, prefix);
            // ILSpy 为可能是引用类型的泛型约束插入包装。此时绑定已经证明闭合接收者按值读取。
            if (address is IL.LdObjIfRef guarded) address = guarded.Target;
            var origin = owner.Origin(address);
            return value switch
            {
                Instruction { Operation: BoundMakeRef { Marshal.StoresBoundaryValue: false } reference }
                    when address is IL.LdLoca local && reference.NeedsClone == (read.Type == StackType.ValueType) =>
                    new LdLoc(owner.Variable(local.Variable), origin),
                Instruction location when location.ImmediateRead(read.Type) is { } load => load,
                _ => Operation(read, origin, value)
            };
        }

        // ILSpy 将原位构造收成 stloc(newobj(...)) 或 stloc(default(...))。原站点可能归属外层
        // stloc，也可能由恢复的 MoveNext 直接关联到值。源位置、操作及其参数映射必须来自同一站点。
        private (IL.ILInstruction Source, BoundOperation[] Site) ConstructionSite(IL.ILInstruction node, BoundOperation[] site) =>
            site.Length == 0 && node is { ILRangeIsEmpty: true, Parent: IL.StLoc store }
                ? (store, owner.Site(store)) : (node, site);

        private ILInstruction StoredFactory(IL.ILInstruction source, BoundOperation[] site, IL.ILInstruction[] nodes, List<StLoc> prefix)
        {
            // 输入 0 只能由最后的写回使用。外层赋值已接管它，其余实参和隐式常量仍由展开表定位。
            if (!owner.Projection(source).StoresFactoryResult(site))
                throw new Rejected(source, "expansion signature mismatch for in-place construction");
            return ExpandSteps(source, site[..^1], Arguments(nodes, prefix), prefix, inputStart: 1);
        }

        private ILInstruction Expand(IL.ILInstruction node, BoundOperation[] site, ILInstruction[] values, List<StLoc> prefix)
        {
            var origin = owner.Origin(node);
            if (site.Length == 0) throw new Rejected(node, "empty expansion");
            if (site is [BoundArrayLength length, BoundConv conversion])
                return Operation(conversion, origin, Operation(length, origin, values));
            if (site is [var single] && single.OperandCount == values.Length)
                return single is BoundCopy ? values[0] : Operation(single, origin, values);
            // The default literal has no effects. Leave a local address next
            // to the intrinsic that consumes it, including inside lazy arms.
            if (site is [BoundLoadConst literal, BoundRuntimeCall { Operation: RuntimeOp.NullableDefault } fallback]
                && values is [Instruction { Operation: BoundMakeRef } cell])
                return Operation(fallback, origin, cell, Operation(literal, origin));
            if (site is [BoundLoadConst initial, BoundStoreIndirect store]
                && values is [Instruction { Operation: BoundMakeRef } destination])
                return Operation(store, origin, destination, Operation(initial, origin));
            // 局部与参数的地址没有求值副作用。把构造结果保留在写入点，避免先产生
            // 引用闭包再向它写一份副本。字段和数组元素仍须在构造前完成判空和边界检查。
            BoundOperation? writeBack = null;
            if (values is [Instruction { Operation: BoundMakeRef { Target: IrLocalReferenceTarget
                    or IrParameterReferenceTarget or IrThisReferenceTarget } }, ..] && owner.Projection(node).StoresFactoryResult(site))
            {
                writeBack = site[^1];
                site = site[..^1];
            }
            // ldloca/ldarga 选中的是位置。本次展开只解引用一次时，把读取留在所有
            // 实参的快照之后。先读值会错过实参中经 ref 写回的更改。
            ILVariable? receiver = null;
            if (values is [Instruction { Operation: BoundMakeRef { Marshal.StoresBoundaryValue: false } local }, ..] &&
                site is [BoundLoadIndirect { NeedsClone: false } read, ..] &&
                owner.target.LocalStorage(local) is { } storage && storage.StackType == read.Type &&
                owner.Projection(node).ReadsAddressOnce(site))
                receiver = storage;
            return ExpandSteps(node, site, values, prefix, writeBack, receiver);
        }

        private ILInstruction ExpandSteps(IL.ILInstruction node, BoundOperation[] site, ILInstruction[] values,
            List<StLoc> prefix, BoundOperation? writeBack = null, ILVariable? receiver = null, int inputStart = 0)
        {
            var origin = owner.Origin(node);
            var projection = owner.Projection(node);
            // Expansion can drop, permute or reuse an operand. Materialize
            // each effect in CIL order and let ILInlining prove single uses.
            int first = writeBack == null && receiver == null ? 0 : 1;
            if (!projection.PassesInputsOnce(site, first + inputStart, values.Length + inputStart))
                for (int i = first; i < values.Length; i++)
                    if (!ILInlining.IsStableOperand(values[i]))
                        values[i] = owner.Snapshot(values[i], prefix, "intrinsic argument");
            var steps = new ILInstruction[site.Length];
            for (int i = 0; i < site.Length; i++)
            {
                var operation = site[i];
                if (!projection.Arguments.TryGetValue(operation, out var indices))
                    throw new Rejected(node, "expansion signature mismatch");
                var step = i == 0 && receiver != null ? (ILInstruction)new LdLoc(receiver, values[0].Origin) :
                    Instruction.ExpandStep(operation, indices, values, steps.AsSpan(0, i), origin, inputStart)
                        ?? throw new Rejected(node, "invalid expansion argument");
                if (i + 1 < site.Length && step is not (Instruction { Operation: BoundLoadConst } or LdLoc))
                {
                    if (step.ResultType != null) step = owner.Snapshot(step, prefix, "intrinsic result");
                    else prefix.Add(new StLoc(null, step, origin));
                }
                steps[i] = step;
            }
            return writeBack == null ? steps[^1] : Operation(writeBack, origin, values[0], steps[^1]);
        }

        protected override ILInstruction VisitNewArr(IL.NewArr inst, List<StLoc> prefix) =>
            owner.Site(inst) switch
            {
                [BoundNewArray array] => Apply(inst, array, [.. inst.Indices], prefix),
                _ => throw new Rejected(inst, "unknown array constructor")
            };
        protected override ILInstruction VisitLdLen(IL.LdLen inst, List<StLoc> prefix) =>
            owner.Site(inst) is [BoundArrayLength, ..] site ? Expand(inst, site, [Read(inst.Array, prefix)], prefix)
                : throw new Rejected(inst, "unknown array length");
        protected override ILInstruction VisitLdElema(IL.LdElema inst, List<StLoc> prefix) =>
            owner.Site(inst) switch
            {
                [BoundArrayElemRef address] => Apply(inst, inst.IsReadOnly ? address with { ExpectedElementType = null } : address,
                    [inst.Array, .. inst.Indices], prefix),
                // ILSpy 可把 addressof(ldelem(...)) 折叠成 delayex.ldelema。
                // 读取值元素的子字段仍用原始 ldelem，保留越界检查和值复制，不暴露源数组地址。
                [BoundLoadElem load] when inst.DelayExceptions && inst.Parent is IL.LdFlda =>
                    Apply(inst, load, [inst.Array, .. inst.Indices], prefix),
                [BoundRuntimeCall { Operation: RuntimeOp.RectangularAddress } rect] => Apply(inst, rect, [inst.Array, .. inst.Indices], prefix),
                _ => throw new Rejected(inst, "unknown element address")
            };
        protected override ILInstruction VisitLdElemaInlineArray(IL.LdElemaInlineArray inst, List<StLoc> prefix)
        {
            if (owner.Site(inst) is not [{ RuntimeOperation: RuntimeOp.InlineArrayFirstRef or RuntimeOp.InlineArrayReadOnlyFirstRef
                or RuntimeOp.InlineArrayElementRef or RuntimeOp.InlineArrayReadOnlyElementRef } call])
                throw new Rejected(inst, "unknown inline array helper");
            return Apply(inst, call, call.OperandCount == 1 ? [inst.Array] : [inst.Array, .. inst.Indices], prefix);
        }
        protected override ILInstruction VisitLdFlda(IL.LdFlda inst, List<StLoc> prefix) =>
            owner.Site(inst) switch
            {
                [BoundMakeFieldRef address] => Apply(inst, address, [inst.Target], prefix),
                [BoundRuntimeCall { NativeFieldOffset: not null } field] => Apply(inst, field, [inst.Target], prefix),
                [.., BoundRuntimeCall { Operation: RuntimeOp.TupleAddress } address] site =>
                    Expand(inst, site, Arguments([inst.Target], prefix, address), prefix),
                // ILSpy 把嵌套值字段的读取改写为 delayex.ldflda。原 ldfld 仍按值读取，
                // 元组字段和普通字段均不能据此合成指向源值的可写地址。
                [.., BoundRuntimeCall { Operation: RuntimeOp.TupleGet, ResultType: StackType.ValueType } get] site
                    when inst.DelayExceptions && inst.Parent is IL.LdFlda =>
                    Expand(inst, site, Arguments([inst.Target], prefix, get), prefix),
                [BoundLoadField load] when inst.DelayExceptions && inst.Parent is IL.LdFlda =>
                    Apply(inst, load, [inst.Target], prefix),
                _ => throw new Rejected(inst, "unknown field address")
            };
        // 绑定声明的只读静态字段地址是一个无参调用，返回托管引用。实现方可以是运行时原语，
        // 也可以是自托管绑定（如 Guid.Empty）；两者在验证层都已带上同一地址语义。
        protected override ILInstruction VisitLdsFlda(IL.LdsFlda inst, List<StLoc> prefix) =>
            owner.Site(inst) is [BoundMakeRef or BoundMakeModuleFieldRef
                    or BoundRuntimeCall { Arity: 0, ResultType: StackType.ManagedRef or StackType.NativeInt }
                    or BoundCall { Arity: 0, ResultType: StackType.ManagedRef or StackType.NativeInt }] site
                ? Operation(site[0], owner.Origin(inst))
                : throw new Rejected(inst, "unknown static field address");

        protected override ILInstruction VisitLdObj(IL.LdObj load, List<StLoc> prefix)
        {
            if (treeParameters != null && load.Target is IL.LdFlda field && !field.Field.IsStatic &&
                field.Field.DeclaringType.IsReferenceType == true)
            {
                owner.visited.Add(nameof(IL.LdFlda));
                var op = owner.Types.LoadField(field.Field, owner.session?.MemberNames ??
                    throw new Rejected(field, "missing field layout"));
                return Operation(op, owner.Origin(load), Read(field.Target, prefix));
            }
            return Memory(load, load.Target, null, prefix);
        }
        protected override ILInstruction VisitStObj(IL.StObj store, List<StLoc> prefix) =>
            Memory(store, store.Target, store.Value, prefix);

        private ILInstruction Memory(IL.ILInstruction node, IL.ILInstruction address, IL.ILInstruction? value, List<StLoc> prefix)
        {
            var site = owner.Site(node);
            var op = site.LastOrDefault();
            if (op == null && node is IL.LdObj { ILRangeIsEmpty: true, Type: { } type } &&
                type.IsKnownType(KnownTypeCode.NullableOfT) && address.ResultType == IL.StackType.Ref)
                // ILSpy 为 ?? 合成的可空读取没有独立站点。Nullable 的存储是 null 或载荷，
                // 与 StorageStack 保持 Object 表示，沿用普通字段、数组和真实 ref 的读取规则。
                return ReadStorage(address, new BoundLoadIndirect(StackType.Object, false), prefix);
            if (op == null) throw new Rejected(node, "unresolved storage");
            if (value is IL.NewObj { ILRangeIsEmpty: true } constructor)
            {
                // ILReader models a call to a value-type .ctor on existing
                // storage as stobj(address, newobj(args)). Keep the original
                // call or binding and its byref receiver.
                owner.visited.Add(nameof(IL.NewObj));
                IL.ILInstruction[] args = [address, .. constructor.Arguments];
                if (site.Length == 1 && op is BoundCall or BoundRuntimeCall) return Apply(node, op, args, prefix);
                if (op is BoundStoreIndirect or BoundRuntimeCall) return Expand(node, site, Arguments(args, prefix, op), prefix);
                throw new Rejected(node, "unknown value-type initialization");
            }
            if (value is IL.DefaultValue)
            {
                owner.visited.Add(nameof(IL.DefaultValue));
                return Expand(node, site, [Read(address, prefix)], prefix);
            }
            if (op is BoundCopy) return Read(address, prefix);
            IL.ILInstruction[] operands;
            switch (op, address)
            {
                case (BoundLoadConst or BoundCall or BoundRuntimeCall, IL.LdsFlda):
                    owner.visited.Add(nameof(IL.LdsFlda));
                    return Expand(node, site, [], prefix);
                case (BoundLoadStaticField or BoundStoreStaticField, IL.LdsFlda):
                    owner.visited.Add(nameof(IL.LdsFlda));
                    operands = [];
                    break;
                case (BoundRuntimeCall { NativeFieldOffset: not null }, IL.LdFlda pointer):
                    owner.visited.Add(nameof(IL.LdFlda));
                    operands = [pointer.Target];
                    break;
                case (BoundRuntimeCall, IL.LdFlda member):
                    owner.visited.Add(nameof(IL.LdFlda));
                    return Expand(node, site, Arguments(value == null ? [member.Target] : [member.Target, value], prefix), prefix);
                case (BoundLoadField or BoundStoreField, IL.LdFlda field):
                    owner.visited.Add(nameof(IL.LdFlda));
                    if (owner.projection.Omitted.Contains(op) == true)
                    {
                        var projected = Read(field.Target, prefix);
                        return op is BoundLoadField load && projected is CapturedValue captured
                            ? new CapturedValue(captured.Name, captured.Origin, load.Type) : projected;
                    }
                    operands = [field.Target];
                    break;
                case (BoundLoadElem or BoundStoreElem or BoundRuntimeCall
                    { Operation: RuntimeOp.RectangularGet or RuntimeOp.RectangularSet }, IL.LdElema element):
                    owner.visited.Add(nameof(IL.LdElema));
                    operands = [element.Array, .. element.Indices];
                    break;
                case (BoundLoadIndirect or BoundStoreIndirect or BoundRuntimeCall
                    { Operation: RuntimeOp.MemoryLoad or RuntimeOp.MemoryStore or RuntimeOp.MemoryStructLoad or RuntimeOp.MemoryStructStore }, _):
                    operands = [address];
                    break;
                default: throw new Rejected(node, "unverified memory access");
            }
            owner.visited.Add(address.GetType().Name);
            if (value != null && node.Parent is not IL.Block)
            {
                // ILSpy can fold a write into a value-producing assignment.
                // A CLR indirect store has no result and a JS ref setter
                // may return anything. Return the saved RHS after the write.
                var args = Arguments([.. operands, value], prefix, op);
                if (args.Length != op.OperandCount || args[^1].ResultType == null)
                    throw new Rejected(node, "invalid assignment result");
                var saved = args[^1] as LdLoc ?? owner.Snapshot(args[^1], prefix, "assignment result");
                if (saved.Variable.AddressCount != 0 || saved.Variable.Kind is VariableKind.Parameter or VariableKind.Local)
                    saved = owner.Snapshot(saved, prefix, "assignment result");
                args[^1] = saved;
                var origin = owner.Origin(node);
                prefix.Add(new StLoc(null, Operation(op, origin, args), origin));
                return new LdLoc(saved.Variable, saved.Origin);
            }
            return Apply(node, op, value == null ? operands : [.. operands, value], prefix);
        }

        protected override ILInstruction VisitThrow(IL.Throw inst, List<StLoc> prefix) =>
            Expand(inst, owner.Site(inst), [Read(inst.Argument, prefix)], prefix);
    }
}
