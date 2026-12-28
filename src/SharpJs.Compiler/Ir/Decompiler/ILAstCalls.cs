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
                var force = op != null && ILInlining.RequiresSnapshot(op, i) && !ILInlining.IsStable(value) &&
                    !(i > 0 && nodes[0] is IL.NullableUnwrap { RefInput: false } && CanUseOptionalAccess(op)) &&
                    !(op is BoundStoreIndirect && i == 1 && values[0] is Instruction
                        { Operation: BoundMakeRef { Target: IrLocalReferenceTarget } } && SemanticHelper.IsPure(value.Flags));
                if (local.Count != 0 || force)
                {
                    // 这次前缀没有改写的局部变量仍可能被后一个实参改写。只越过常量和
                    // 已冻结的值，保留最早仍须核对的读点，例如 F(x, G(), x = H())。
                    int earliest = i;
                    for (int previous = pending; previous < i; previous++)
                    {
                        if (!Stable(values[previous]) || values[previous] is LdLoc earlier &&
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

        private static bool Stable(ILInstruction value) =>
            value is Instruction { Operation: BoundLoadConst } or LdLoc { Variable.AddressCount: 0 };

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
            if (site.Length == 0 && IsTreeCompile(call) && nodes is [var tree] &&
                (tree is IL.ILFunction || tree is IL.LdLoc { Variable.StoreInstructions: [IL.StLoc { Value: IL.ILFunction }] }))
                return Operation(new BoundInvokeDelegate(StackType.Object, 0, false), origin, Read(tree, prefix));
            // ILSpy can contract stobj(ldloca v, newobj(...)) into a stloc
            // with the original ctor range. Its outer store now performs the
            // write. Evaluate just the verified constructor and its literals.
            if (call is IL.NewObj { ILRangeIsEmpty: true, Parent: IL.StLoc store } &&
                owner.Site(store) is [.. var constants, var constructor, BoundStoreIndirect] &&
                constructor is BoundRuntimeCall or BoundCall &&
                constructor.OperandCount == nodes.Length + constants.Length && constants.All(c => c is BoundLoadConst))
            {
                var location = owner.Origin(store);
                var args = Arguments(nodes, prefix, constructor);
                return Operation(constructor, location, [.. args, .. constants.Select(c => Operation(c, location))]);
            }
            if (site.LastOrDefault() is not { } op) throw new Rejected(call, "missing verified call target");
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
            if (!IsCallTarget(op))
                throw new Rejected(call, "invalid verified call target");
            if (site is [BoundCall { Target.Web: { Arguments.IsDefault: false } host } invocation])
                return HostInvocation(call, invocation, host, nodes, prefix);
            // 仅有一次立即读取且其余操作数全是常量时，地址不会逃逸，也没有后续实参能改写它。
            // 在创建实参快照之前恢复读取，否则临时变量会把原本相邻的取址和解引用分开。
            if (nodes is [var address] && site is [BoundLoadIndirect { NeedsClone: false } read, ..] &&
                owner.projection.ReadsReceiverWithConstants(site))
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
            if (op.RuntimeOperation == RuntimeOp.InitializeArray &&
                values is [_, Instruction { Operation: BoundLoadConst { Value: string field } }] &&
                field.IndexOf('\0') is >= 0 and var start)
                values[1] = Constant(field[start..], StackType.Object, origin);
            if (op is BoundNewException exception)
            {
                // The runtime has a fixed message/inner/parameter order.
                var order = owner.projection.Arguments[exception];
                if (order.Any(index => (uint)index >= values.Length))
                    throw new Rejected(call, "invalid exception argument");
                return Operation(op, origin, order.Select(index => values[index]).ToArray());
            }
            if (site.Length == 1)
            {
                if (op.OperandCount != values.Length)
                    throw new Rejected(call, "verified call arity mismatch");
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
                Instruction { Operation: BoundMakeRef { NeedsClone: false, Marshal.TextEnum: null } }
                    when address is IL.LdLoca local => new LdLoc(owner.Variable(local.Variable), origin),
                Instruction { Operation: BoundMakeRef { NeedsClone: false, Marshal.TextEnum: null,
                    Target: IrNamedReferenceTarget field } } when address is IL.LdsFlda =>
                    Operation(new BoundLoadStaticField(read.Type, field.Name, null, false, false, null, false), origin),
                Instruction { Operation: BoundMakeModuleFieldRef field } =>
                    Operation(new BoundLoadStaticField(read.Type, field.JsName, field.FromModulePath, true, false,
                        null, false, field.Projection), origin),
                Instruction { Operation: BoundMakeFieldRef { FieldIsStruct: false } field, Children: var children } =>
                    Operation(new BoundLoadField(read.Type, field.FieldJsName, field.ReceiverIsByRef,
                        field.ReceiverIsValueType, false), origin, children),
                Instruction { Operation: BoundArrayElemRef { CloneStruct: false, ExpectedElementType: null }, Children: var children } =>
                    Operation(new BoundLoadElem(read.Type, false, ""), origin, children),
                _ => Operation(read, origin, value)
            };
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
            if (site is [BoundLoadConst { Value: null } empty, BoundStoreIndirect store]
                && values is [Instruction { Operation: BoundMakeRef } destination])
                return Operation(store, origin, destination, Operation(empty, origin));
            // Expansion can drop, permute or reuse an operand. Materialize
            // each effect in CIL order and let ILInlining prove single uses.
            for (int i = 0; i < values.Length; i++)
                if (!Stable(values[i]))
                    values[i] = owner.Snapshot(values[i], prefix, "intrinsic argument");
            var steps = new ILInstruction[site.Length];
            for (int i = 0; i < site.Length; i++)
            {
                var operation = site[i];
                if (!owner.projection.Arguments.TryGetValue(operation, out var indices))
                    throw new Rejected(node, "expansion signature mismatch");
                var step = Instruction.ExpandStep(operation, indices, values, steps.AsSpan(0, i), origin)
                    ?? throw new Rejected(node, "invalid expansion argument");
                if (i + 1 < site.Length && step is not (Instruction { Operation: BoundLoadConst } or LdLoc))
                {
                    if (step.ResultType != null) step = owner.Snapshot(step, prefix, "intrinsic result");
                    else prefix.Add(new StLoc(null, step, origin));
                }
                steps[i] = step;
            }
            return steps[^1];
        }

        protected override ILInstruction VisitNewArr(IL.NewArr inst, List<StLoc> prefix) =>
            owner.Site(inst) switch
            {
                [BoundNewArray array] => Apply(inst, array, [.. inst.Indices], prefix),
                [.., BoundRuntimeCall { Operation: RuntimeOp.TupleArray }] site =>
                    Expand(inst, site, Arguments([.. inst.Indices], prefix), prefix),
                [BoundRuntimeCall { Operation: RuntimeOp.RectangularArray } rect] => Apply(inst, rect, [.. inst.Indices], prefix),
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
                [.., BoundRuntimeCall { Operation: RuntimeOp.TupleAddress } address] site =>
                    Expand(inst, site, Arguments([inst.Target], prefix, address), prefix),
                // ExpressionTransforms rewrites nested struct reads to
                // delayex.ldflda. The verified ldfld still consumes a value.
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
                var op = new BoundLoadField(Representation(load.ResultType), Emit.TypePlan.MangledInstanceFieldName(field.Field.Name),
                    false, false, false);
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
                return Operation(new BoundLoadIndirect(StackType.ValueType, false), owner.Origin(node), Read(address, prefix));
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
                if (op is BoundInitObj { IsRefCell: false }) throw new Rejected(node, "direct initialization");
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
                    { Operation: RuntimeOp.MemoryLoad or RuntimeOp.MemoryStore }, _):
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
