using ICSharpCode.Decompiler.TypeSystem;
using SharpJs.Compiler.Ir.ILAst;
using IL = ICSharpCode.Decompiler.IL;

namespace SharpJs.Compiler.Ir;

internal sealed partial class ILAstTranslation
{
    private sealed partial class Expressions
    {
        protected override ILInstruction VisitLdVirtDelegate(IL.LdVirtDelegate inst, List<StLoc> prefix)
        {
            BoundLoadFunction? pointer = null;
            BoundNewDelegate? creation = null;
            for (int i = inst.StartILOffset; i < inst.EndILOffset; i++)
            {
                if (!owner.Sites.TryGetValue(i, out var site)) continue;
                if (site is [BoundLoadFunction { IsVirtual: true } p] &&
                    owner.source.OriginalMembers.TryGetValue(i, out var method) && method.Equals(inst.Method))
                {
                    if (pointer != null) throw new Rejected(inst, "ambiguous virtual delegate");
                    pointer = p;
                }
                if (site is [BoundNewDelegate c])
                {
                    if (creation != null) throw new Rejected(inst, "ambiguous delegate constructor");
                    creation = c;
                }
            }
            if (pointer == null || creation == null) throw new Rejected(inst, "unverified virtual delegate");
            return new DelegateValue(pointer, creation, Read(inst.Argument, prefix), owner.Origin(inst));
        }

        protected override ILInstruction VisitUserDefinedLogicOperator(IL.UserDefinedLogicOperator inst, List<StLoc> prefix)
        {
            var predicate = HighLevelStatements.ShortCircuitPredicate(inst.Method)
                ?? throw new Rejected(inst, "unknown conditional operator");
            BoundCall? check = null, combine = null;
            foreach (var (offset, member) in owner.source.OriginalMembers)
            {
                if (offset < inst.StartILOffset || offset >= inst.EndILOffset ||
                    !owner.Sites.TryGetValue(offset, out var site) || site is not [BoundCall call]) continue;
                if (member.Equals(inst.Method) && call.Arity == 2)
                {
                    if (combine != null) throw new Rejected(inst, "ambiguous binary operator");
                    combine = call;
                }
                if (member.Name == predicate && Equals(member.DeclaringType, inst.Method.DeclaringType) && call.Arity == 1)
                {
                    if (check != null) throw new Rejected(inst, "ambiguous truth operator");
                    check = call;
                }
            }
            combine ??= FindCombineBinding(inst, check);
            if (check == null || combine == null) throw new Rejected(inst, "missing short circuit binding");
            var origin = owner.Origin(inst);
            var left = owner.Snapshot(Read(inst.Left, prefix), prefix, "conditional operator");
            ILInstruction Load() => inst.Method.DeclaringType?.IsReferenceType == false
                ? new CopyValue(new LdLoc(left.Variable), left.Variable.StackType, origin) : new LdLoc(left.Variable);
            var test = new Transfer(new Predicate(true), [Operation(check, origin, Load())], origin);
            return new ConditionalValue(test, left, Operation(combine, origin, Load(), Lazy(inst.Right)));
        }

        // UserDefinedLogicTransform keeps the condition range on the logic node
        // and removes the bitwise call node. Recover that call through its
        // preserved operands instead of restricting lookup to the node range.
        private BoundCall? FindCombineBinding(IL.UserDefinedLogicOperator inst, BoundCall? check)
        {
            var left = RangeOf(inst.Left);
            var right = RangeOf(inst.Right);
            // ILSpy 可以在合并后将左侧临时量替换为其初值。此时新读取与旧 ldloc 范围不重合，
            // 仍可用同一真值测试的原始变量身份核实左侧。右侧仍须独立匹配，避免串用另一个短路点。
            IL.ILVariable? tested = null;
            foreach (var (node, range) in owner.source.OriginalRanges)
                if (node is IL.Call { Arguments: [IL.LdLoc read] } &&
                    owner.Sites.TryGetValue(range.Start, out var test) && test is [var binding] &&
                    ReferenceEquals(binding, check))
                    tested = read.Variable;
            BoundCall? combine = null;
            foreach (var (node, range) in owner.source.OriginalRanges)
            {
                if (node is not IL.CallInstruction call || call.Arguments.Count != 2 ||
                    !call.Method.Equals(inst.Method) ||
                    !(call.Arguments[0] is IL.LdLoc input && input.Variable == tested ||
                        Matches(call.Arguments[0], inst.Left, left)) ||
                    !Matches(call.Arguments[1], inst.Right, right) ||
                    !owner.Sites.TryGetValue(range.Start, out var site) ||
                    site is not [BoundCall bound] || bound.Arity != 2) continue;
                if (combine != null) throw new Rejected(inst, "ambiguous binary operator");
                combine = bound;
            }
            return combine;

            (int Start, int End)? RangeOf(IL.ILInstruction node)
            {
                if (node.ILRangeIsEmpty) return null;
                return owner.source.OriginalRanges.TryGetValue(node, out var found)
                    ? found : (node.StartILOffset, node.EndILOffset);
            }

            bool Matches(IL.ILInstruction actual, IL.ILInstruction expected, (int Start, int End)? expectedRange)
            {
                if (ReferenceEquals(actual, expected)) return true;
                if (expectedRange is null) return false;
                var want = expectedRange.Value;
                if (owner.source.OriginalRanges.TryGetValue(actual, out var found))
                    return found.Start < want.End && want.Start < found.End;
                return !actual.ILRangeIsEmpty &&
                    actual.StartILOffset < want.End && want.Start < actual.EndILOffset;
            }
        }

        protected override ILInstruction VisitMatchInstruction(IL.MatchInstruction inst, List<StLoc> prefix)
        {
            if (inst.IsDeconstructCall || inst.IsDeconstructTuple)
                throw new Rejected(inst, "positional condition requires the original out arguments");
            var variable = owner.Variable(inst.Variable);
            var value = Read(inst.TestedOperand, prefix);
            var origin = owner.Origin(inst) ?? value.Origin;
            var success = Constant(1, StackType.Int32, origin);
            var test = new Transfer(new Predicate(true), [success], origin);
            BoundUnboxAny? unbox = null;
            if (inst.CheckType)
            {
                var binding = PatternBinding(inst);
                value = Operation(binding.Check, origin, value);
                unbox = binding.Unbox;
            }
            if (inst.CheckType || inst.CheckNotNull)
            {
                if (value.ResultType != StackType.Object) throw new Rejected(inst, "non-object pattern input");
                // 引用模式的成功值就是被测试的引用。ILSpy 已把模式变量拆成独立生存期时，
                // 失败分支观察不到旧值，可让模式变量直接保存唯一一次求值的结果。
                // 拆箱只能发生在成功分支，取址或复用局部槽也必须保留条件写入。
                if (unbox == null && inst.Variable is { Kind: IL.VariableKind.PatternLocal, StoreCount: 1,
                    AddressCount: 0, UsesInitialValue: false, LoadCount: > 0 } && variable.StackType == StackType.Object &&
                    (variable.Kind != VariableKind.Local || !owner.projection.Addressed.ContainsKey(variable.Index)))
                {
                    prefix.Add(new StLoc(variable, value, origin));
                    test = new Transfer(new Predicate(true, StackType.Object), [new LdLoc(variable, origin)], origin);
                }
                else
                {
                    var matched = owner.Snapshot(value, prefix, "pattern input");
                    test = new Transfer(new Predicate(true, StackType.Object), [matched], origin);
                    value = new LdLoc(matched.Variable, origin);
                    if (unbox != null) value = Operation(unbox, origin, value);
                    if (inst.Variable.LoadCount + inst.Variable.AddressCount != 0)
                    {
                        var bind = new OrderedValue([new StLoc(variable, value, origin)], success);
                        Append(new Transfer(new Predicate(true), [bind], origin));
                    }
                }
            }
            else prefix.Add(new StLoc(variable, value, origin));
            foreach (var child in inst.SubPatterns) Append(LazyTest(child));
            return new ComparisonValue(test);

            void Append(Transfer part) => test = new Transfer(new Predicate(true), [new LogicalTest(test, part, true, true)], origin);
        }

        // ILSpy 将类型测试和变量初始化合成没有独立 IL 范围的模式。按原节点类型身份匹配，
        // 再从本次闭合方法的验证结果取实际标记。开放 T 的 IsReferenceType 可能为 null。
        private (BoundIsInst Check, BoundUnboxAny? Unbox) PatternBinding(IL.MatchInstruction pattern)
        {
            var type = pattern.Variable.Type;
            BoundIsInst? check = null;
            BoundUnboxAny? unbox = null;
            var sites = owner.recovery?.PatternSites(pattern) ??
                owner.source.PatternSites(pattern, TypeParameterSubstitution.Identity)
                    .Select(site => owner.Sites.GetValueOrDefault(site.Start));
            foreach (var site in sites)
            {
                if (site is [BoundIsInst candidate])
                {
                    if (check != null && check != candidate) throw new Rejected(pattern, "ambiguous pattern type");
                    check = candidate;
                }
                else if (site is [BoundUnboxAny conversion])
                {
                    if (unbox != null && unbox != conversion) throw new Rejected(pattern, "ambiguous pattern conversion");
                    unbox = conversion;
                }
            }
            if (check == null) throw new Rejected(pattern, "no verified pattern type");
            if (type.IsReferenceType != true && unbox == null)
                throw new Rejected(pattern, "no verified unbox for pattern");
            return (check, unbox is { IsValueType: true } ? unbox : null);
        }

        protected override ILInstruction VisitDeconstructInstruction(IL.DeconstructInstruction inst, List<StLoc> prefix)
        {
            foreach (var init in inst.Init) owner.statements.Effect(init, prefix);
            Invoke(inst.Pattern);
            foreach (var conversion in inst.Conversions.Instructions) owner.statements.Effect(conversion, prefix);
            foreach (var store in inst.Assignments.Instructions) owner.statements.Effect(store, prefix);
            return Constant(0, StackType.Int32, owner.Origin(inst));

            void Invoke(IL.MatchInstruction match)
            {
                if (!match.IsDeconstructCall || owner.source.Recovery is not { } sites)
                    throw new Rejected(match, "deconstruction without method");
                IL.CallInstruction? original = null;
                foreach (var call in sites.Deconstructors)
                {
                    if (!call.Method.Equals(match.Method) || call.Arguments.Count != match.SubPatterns.Count + 1) continue;
                    int i = 0;
                    while (i < match.SubPatterns.Count && match.SubPatterns[i] is IL.MatchInstruction child &&
                        child.TestedOperand is IL.DeconstructResultInstruction result && result.Index == i &&
                        call.Arguments[i + 1] is IL.LdLoca address && child.Variable == address.Variable) i++;
                    if (i != match.SubPatterns.Count) continue;
                    if (original != null) throw new Rejected(match, "ambiguous Deconstruct call");
                    original = call;
                }
                if (original == null) throw new Rejected(match, "missing original out arguments");
                if (match == inst.Pattern && !ReferenceEquals(original.Arguments[0], match.TestedOperand))
                {
                    // A folded temporary may no longer have a definition.
                    // Only reference receivers can use the replacement without
                    // changing defensive copy or managed-address semantics.
                    if (original.Method.IsStatic || original.Method.DeclaringType?.IsReferenceType != true ||
                        owner.Site(original) is not [BoundCall bound])
                        throw new Rejected(match, "deconstruction receiver requires its original storage");
                    owner.visited.Add(original.GetType().Name);
                    var call = Apply(original, bound, [match.TestedOperand, .. original.Arguments.Skip(1)], prefix);
                    prefix.Add(new StLoc(null, call, owner.Origin(original)));
                }
                else owner.statements.Effect(original, prefix);
                owner.visited.Add(nameof(IL.MatchInstruction));
                owner.visited.Add(nameof(IL.DeconstructResultInstruction));
                foreach (var child in match.SubPatterns.OfType<IL.MatchInstruction>())
                    if (child.IsDeconstructCall) Invoke(child);
            }
        }

        protected override ILInstruction VisitNumericCompoundAssign(IL.NumericCompoundAssign inst, List<StLoc> prefix) =>
            Update(inst, prefix);

        protected override ILInstruction VisitUserDefinedCompoundAssign(IL.UserDefinedCompoundAssign inst, List<StLoc> prefix) =>
            Update(inst, prefix);

        private ILInstruction Update(IL.CompoundAssignmentInstruction inst, List<StLoc> prefix)
        {
            // ILSpy 用原 ldloc 或 ldarg 的位置合成 ldloca。它选择赋值目标，变量本身不是引用单元。
            // 在右侧可能通过 ref 改写同一位置前先保存旧值。
            if (inst.Target is IL.LdLoca target && owner.Site(target) is [BoundLoadLocal or BoundLoadArg])
            {
                var variable = owner.Variable(target.Variable);
                var position = owner.Origin(inst);
                var previous = owner.Snapshot(new LdLoc(variable, owner.Origin(target)), prefix, "compound local");
                var assigned = ComputeUpdate(inst, inst, previous, prefix);
                prefix.Add(new StLoc(variable, assigned, position));
                return inst.EvalMode == IL.CompoundEvalMode.EvaluatesToNewValue
                    ? new LdLoc(variable, position) : new LdLoc(previous.Variable, previous.Origin);
            }
            if (owner.source.Recovery is not { } sites) throw new Rejected(inst, "missing assignment recovery");
            // ILInlining 可将 dup 临时量替换为原地址。窄整数的复合赋值还会吸收紧邻的
            // conv.u1/conv.u2 等转换。只匹配原运算或运算加该转换的完整范围。
            if (!sites.Updates.TryGetValue(inst.Target, out var update) && !inst.ILRangeIsEmpty)
                update = sites.Updates.Values.FirstOrDefault(u => !u.Operator.ILRangeIsEmpty &&
                    u.Operator.StartILOffset == inst.StartILOffset && (u.Operator.EndILOffset == inst.EndILOffset ||
                        u.Conversion is { ILRangeIsEmpty: false } conversionNode &&
                        u.Operator.EndILOffset == conversionNode.StartILOffset && conversionNode.EndILOffset == inst.EndILOffset));
            if (update == null) throw new Rejected(inst, "compound assignment lost original update");
            if (owner.Site(update.Load) is not [.., var load] reads || owner.Site(update.Store) is not [.., var store] writes)
                throw new Rejected(inst, "compound assignment lost verified operation");
            if (owner.Projection(update.Load).Omitted.Contains(load) || owner.Projection(update.Store).Omitted.Contains(store))
                throw new Rejected(inst, "compound assignment uses omitted storage");
            IL.ILInstruction[] operands = (load, store, inst.Target) switch
            {
                (BoundLoadField, BoundStoreField, IL.LdFlda field) => [field.Target],
                (BoundLoadStaticField, BoundStoreStaticField, IL.LdsFlda) => [],
                (BoundLoadIndirect, BoundStoreIndirect, _) => [inst.Target],
                (BoundRuntimeCall { Operation: RuntimeOp.MemoryLoad } read,
                    BoundRuntimeCall { Operation: RuntimeOp.MemoryStore } writeMemory, _)
                    when read.ElementTag == writeMemory.ElementTag && read.NativeFieldOffset == writeMemory.NativeFieldOffset =>
                    [read.NativeFieldOffset != null && inst.Target is IL.LdFlda location ? location.Target : inst.Target],
                (BoundLoadElem, BoundStoreElem, IL.LdElema element) => [element.Array, .. element.Indices],
                (BoundDispatchCall, BoundDispatchCall, IL.CallInstruction getter) => [.. getter.Arguments],
                _ => throw new Rejected(inst, "compound assignment to unsupported storage")
            };
            // 绑定的访问器可以穿插编译器提供的常量（如闭合 T 的默认值）。只接受验证器
            // 已证明按原序各消费一次的展开，仍由普通调用路径生成这些参数。
            bool Matches(IL.ILInstruction node, BoundOperation[] site, int count) => site.Length == 1
                ? site[0].OperandCount == count
                : node is IL.CallInstruction && owner.Projection(node).PassesInputsOnce(site, 0, count);
            if (!Matches(update.Load, reads, operands.Length) || !Matches(update.Store, writes, operands.Length + 1))
                throw new Rejected(inst, "compound assignment arity mismatch");
            // Freeze receiver and indices before the getter. The getter can
            // throw, and the RHS can mutate the same object or reference.
            var address = new ILInstruction[operands.Length];
            for (int i = 0; i < operands.Length; i++)
            {
                var value = Read(operands[i], prefix);
                // ILSpy 可将按值读字段和按地址写字段合并到同一个合成 ldloca。
                // 此时读写双方借用同一结构体，不能把写入方的接收者解释成带 get() 的引用单元。
                if (i == 0 && value is LdLoc { IsAddress: true, ResultType: StackType.ValueType })
                {
                    load = load.WithValueReceiver() ?? load;
                    store = store.WithValueReceiver() ?? store;
                }
                // A read of the same unaliased local can be used twice. No
                // user code can replace the reference during the getter.
                address[i] = value is Instruction { Operation: BoundMakeRef { Target: IrThisReferenceTarget } } ? value :
                    operands[i] is IL.LdLoc { Variable: { AddressCount: 0 } v } &&
                    (v.IsSingleDefinition || v.Kind == IL.VariableKind.Parameter && v.StoreInstructions.Count == 0) &&
                    value is LdLoc { Variable.AddressCount: 0 } stable
                    ? stable : owner.Snapshot(value, prefix, "compound target");
            }
            var readValue = reads.Length == 1 ? Operation(load, owner.Origin(update.Load), [.. address])
                : Expand(update.Load, reads, [.. address], prefix);
            var old = owner.Snapshot(readValue, prefix, "compound load");
            var origin = owner.Origin(update.Operator);
            var next = ComputeUpdate(inst, update.Operator, old, prefix);
            if (update.Conversion is { } conversion)
            {
                if (owner.Site(conversion) is not [BoundConv conv]) throw new Rejected(inst, "missing narrowing conversion");
                next = Operation(conv, owner.Origin(conversion), next);
            }
            var result = new LdLoc(old.Variable, old.Origin);
            if (inst.EvalMode == IL.CompoundEvalMode.EvaluatesToNewValue && inst.Parent is not IL.Block)
                next = result = owner.Snapshot(next, prefix, "compound result");
            var write = owner.Origin(update.Store);
            ILInstruction[] inputs = [.. address.Select(a => a is LdLoc local ? new LdLoc(local.Variable, a.Origin) : a), next];
            var storeValue = writes.Length == 1 ? Operation(store, write, inputs)
                : Expand(update.Store, writes, inputs, prefix);
            prefix.Add(new StLoc(null, storeValue, write));
            return inst.Parent is IL.Block ? Constant(0, StackType.Int32, origin) : result;
        }

        // 运算可以是动态绑定，读写位置仍由静态字段、属性、数组或托管引用的站点确定。
        private ILInstruction ComputeUpdate(IL.CompoundAssignmentInstruction inst, IL.ILInstruction operation,
            LdLoc old, List<StLoc> prefix)
        {
            if (inst is IL.DynamicCompoundAssign dynamicUpdate) return DynamicUpdate(dynamicUpdate, old, prefix);
            if (owner.Site(operation) is not [BoundBinary or BoundCall] ops)
                throw new Rejected(inst, "compound assignment lost verified operator");
            var origin = owner.Origin(operation);
            return ops[0].OperandCount switch
            {
                1 => Operation(ops[0], origin, old),
                2 => Operation(ops[0], origin, old, Read(inst.Value, prefix)),
                _ => throw new Rejected(inst, "compound assignment operator arity mismatch")
            };
        }
    }
}
