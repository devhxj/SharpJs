using ICSharpCode.Decompiler.TypeSystem;
using SharpJs.Compiler.Ir.ILAst;
using SharpJs.Compiler.Metadata;
using IL = ICSharpCode.Decompiler.IL;
using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Ir;

internal sealed partial class ILAstTranslation
{
    /// <summary>从词法块构造控制流，记录本次翻译实际消耗的异常区域。</summary>
    /// <remarks>每个受保护区域只允许认领一次。无法闭合的跳转或重复处理的 finally 会拒绝整个计划。</remarks>
    private sealed partial class Statements(ILAstTranslation owner) : IL.ILVisitor<Flow>
    {
        private readonly StructuredMethodIr function = owner.target;
        private readonly Expressions expressions = owner.expressions;
        private readonly HashSet<IL.Block> active = [];
        internal readonly HashSet<IL.ILVariable> Exceptions = [];
        internal readonly HashSet<int> Clauses = [];
        private readonly Stack<(IL.BlockContainer Container, IL.Block? Continue, IL.Block? Body)> scopes = [];
        private (IL.BlockContainer Switch, IL.Block Tail, IL.Leave Return)? sharedExit;
        private int visits;

        internal Flow Visit(IL.ILInstruction node)
        {
            if (++visits > 4096 + owner.Sites.Count * 16 || active.Count > 128)
                throw new Rejected(node, "shared or cyclic block expansion");
            owner.visited.Add(node.GetType().Name);
            return node.AcceptVisitor(this);
        }

        protected override Flow VisitILFunction(IL.ILFunction function) => Visit(function.Body);
        protected override Flow VisitNop(IL.Nop inst) => Group([]);
        protected override Flow VisitDebugBreak(IL.DebugBreak inst) => Group([DebugBreak(inst)]);

        private StLoc DebugBreak(IL.DebugBreak inst) =>
            new(null, Operation(new BoundDebugBreak(), owner.Origin(inst)), owner.Origin(inst));

        protected override Flow Default(IL.ILInstruction inst)
        {
            List<StLoc> stores = [];
            Effect(inst, stores);
            return Group(stores);
        }

        private Operations Group(List<StLoc> stores, Transfer? exit = null)
        {
            exit ??= new Transfer(new FallThrough(), [], null);
            var block = new ILBlock(stores, exit);
            function.Blocks.Add(block);
            return new Operations(block);
        }

        internal void Effect(IL.ILInstruction node, List<StLoc> stores)
        {
            owner.visited.Add(node.GetType().Name);
            if (node is IL.Nop) return;
            if (node is IL.DebugBreak debug)
            {
                stores.Add(DebugBreak(debug));
                return;
            }
            if (function.Suspension != null && owner.SuspensionEffect(node, stores)) return;
            if (node is IL.StLoc store)
            {
                var variable = owner.Variable(store.Variable);
                var value = expressions.Read(store.Value, stores);
                var origin = owner.Origin(store) ?? value.Origin;
                // ILSpy's synthetic initializer store has no stloc range.
                // The copy belongs before the first mutating setter.
                if (variable.Kind is VariableKind.Local or VariableKind.Parameter &&
                    (store.Variable.Kind == IL.VariableKind.InitializerTarget && variable.StackType == StackType.ValueType ||
                     owner.NeedsStoreCopy(store)))
                    value = new CopyValue(value, variable.StackType, origin);
                stores.Add(new StLoc(variable, value, origin));
                return;
            }
            if (node is IL.Call { Method.IsConstructor: true, Arguments.Count: 1 } ctor &&
                ctor.Method.DeclaringType?.IsKnownType(KnownTypeCode.Object) == true && owner.Site(ctor).Length == 0)
            {
                var receiver = expressions.Read(ctor.Arguments[0], stores);
                if (!SemanticHelper.IsPure(receiver.Flags)) stores.Add(new StLoc(null, receiver, receiver.Origin));
                return;
            }
            if (node is IL.StObj && owner.Site(node).LastOrDefault() is { } write &&
                owner.projection.Omitted.Contains(write) == true) return;
            var effect = expressions.Read(node, stores);
            if (!SemanticHelper.IsPure(effect.Flags)) stores.Add(new StLoc(null, effect, effect.Origin));
        }

        protected override Flow VisitIfInstruction(IL.IfInstruction conditional)
        {
            List<StLoc> stores = [];
            var test = expressions.Test(conditional.Condition, stores);
            var head = Group(stores, test);
            var yes = Visit(conditional.TrueInst);
            var no = conditional.FalseInst is IL.Nop ? null : Visit(conditional.FalseInst);
            return new Sequence(head, new Choice(test, yes, no));
        }

        protected override Flow VisitBlock(IL.Block block)
        {
            if (!active.Add(block)) throw new Rejected(block, "unstructured backward edge");
            try
            {
                List<Flow> parts = [];
                List<StLoc> stores = [];
                var instructions = block.Instructions;
                for (int i = 0; i < instructions.Count; i++)
                {
                    var inst = instructions[i];
                    if (function.Suspension == StateMachineKind.Async && owner.recovery == null &&
                        inst is IL.StLoc && owner.TryConsumeYield(block, i, stores))
                    {
                        i += 3;
                        continue;
                    }
                    if (inst is IL.IfInstruction conditional)
                    {
                        owner.visited.Add(nameof(IL.IfInstruction));
                        var test = expressions.Test(conditional.Condition, stores);
                        if (test is { End: Predicate check, Children: [Instruction { Operation: BoundLoadConst { Value: int constant } }] })
                        {
                            function.Revisited++;
                            function.Rewrites++;
                            var selected = (constant != 0) == check.BranchWhenTrue ? conditional.TrueInst : conditional.FalseInst;
                            if (selected is IL.Nop) continue;
                            // 只剩顺序赋值时仍属于当前基本块，后续存储分析可消除被覆盖的临时值。
                            if (selected is IL.Block { FinalInstruction: IL.Nop } arm && arm.Instructions.All(s => s is IL.StLoc))
                            {
                                owner.visited.Add(nameof(IL.Block));
                                foreach (var store in arm.Instructions) Effect(store, stores);
                                continue;
                            }
                            parts.Add(Group(stores));
                            stores = [];
                            parts.Add(Visit(selected));
                            continue;
                        }
                        var head = Group(stores, test);
                        stores = [];
                        var yes = conditional.TrueInst is IL.Nop ? null : Visit(conditional.TrueInst);
                        var no = conditional.FalseInst is IL.Nop ? null : Visit(conditional.FalseInst);
                        // ILSpy places the fall-through return immediately after
                        // a terminal guard. Both values remain lazy.
                        if (no == null && i + 2 == instructions.Count && instructions[i + 1] is IL.Leave { IsLeavingFunction: true } ret &&
                            conditional.TrueInst.Flags.HasFlag(IL.InstructionFlags.EndPointUnreachable))
                        {
                            no = Visit(ret);
                            i++;
                        }
                        if (yes == null && no == null) yes = Group([]);
                        parts.Add(new Sequence(head, new Choice(test, yes, no)));
                    }
                    else if (inst is IL.Leave { IsLeavingFunction: true, Value: IL.SwitchInstruction selection })
                    {
                        if (stores.Count != 0) parts.Add(Group(stores));
                        stores = [];
                        parts.Add(Visit(selection));
                    }
                    else if (inst is IL.Leave { IsLeavingFunction: true } leave)
                    {
                        owner.visited.Add(nameof(IL.Leave));
                        parts.Add(Return(leave, stores));
                        stores = [];
                    }
                    else if (inst is IL.BlockContainer or IL.Block or IL.SwitchInstruction or IL.Branch or IL.Leave or IL.TryInstruction or IL.UsingInstruction or IL.LockInstruction or IL.PinnedRegion or IL.Rethrow)
                    {
                        if (inst is IL.BlockContainer { Kind: IL.ContainerKind.For } counted && stores.Count != 0)
                        {
                            owner.visited.Add(nameof(IL.BlockContainer));
                            var prefix = Group(stores);
                            parts.Add(prefix);
                            parts.Add(Container(counted, stores));
                            stores = [];
                            continue;
                        }
                        if (stores.Count != 0) parts.Add(Group(stores));
                        stores = [];
                        if (inst is IL.BlockContainer { Kind: IL.ContainerKind.Switch } dispatch &&
                            i + 2 == instructions.Count && instructions[i + 1] is IL.Leave loopExit &&
                            SharedTail(block, dispatch, loopExit) is { } shared)
                        {
                            parts.Add(shared);
                            i++;
                            continue;
                        }
                        // 共享后继会在这个块之后追加代码。此处的 continue 必须跨过它，
                        // 只有完整词法循环的末尾才可以把跳转消成自然落入。
                        if (inst is IL.Branch tail && i == instructions.Count - 1 && scopes.TryPeek(out var scope) &&
                            tail.TargetBlock == scope.Continue && block == scope.Body && !sharedRegions.Contains(scope.Container))
                        {
                            owner.visited.Add(nameof(IL.Branch));
                            continue;
                        }
                        if (inst is IL.Leave { Value: IL.Nop } done && done.TargetContainer == block.Parent &&
                            done.TargetContainer.Kind == IL.ContainerKind.Normal && !sharedRegions.Contains(done.TargetContainer) &&
                            i + 1 == instructions.Count)
                        {
                            owner.visited.Add(nameof(IL.Leave));
                            continue;
                        }
                        parts.Add(Visit(inst));
                    }
                    else Effect(inst, stores);
                }
                if (block.FinalInstruction is not IL.Nop) Effect(block.FinalInstruction, stores);
                if (stores.Count != 0 || parts.Count == 0) parts.Add(Group(stores));
                return Join(0, parts.Count);

                Flow Join(int first, int count)
                {
                    if (count == 1) return parts[first];
                    var n = count < 64 ? 1 : count / 2;
                    return new Sequence(Join(first, n), Join(first + n, count - n));
                }
            }
            finally { active.Remove(block); }
        }

        private Operations Return(IL.Leave leave, List<StLoc> stores)
        {
            var value = leave.Value is IL.Nop ? null : expressions.Read(leave.Value, stores);
            // ILSpy 会把分支内的 flag ? 1 : 0 简化成 flag。bool 和整数共用 i4，
            // JS 端的布尔调用却可能返回 true。按返回位置转换，保留非规范 i4 的实际位值。
            if (value is { ResultType: StackType.Int32 } &&
                function.Method.ReturnMarshal.Kind is Emit.ValueKind.Int32 or Emit.ValueKind.UInt32 or Emit.ValueKind.Char &&
                !BooleanFacts.IsNormalized(value) && owner.source.Function?.Method is { } method &&
                leave.Value.InferType(method.Compilation).IsKnownType(KnownTypeCode.Boolean))
                value = Operation(new BoundConv(StackType.Int32, IrConvKind.I4, StackType.Int32), value.Origin, value);
            return Group(stores, new Transfer(new MethodReturn(value != null),
                // InlineReturn can give several catch arms the same epilogue.
                value == null ? [] : [value], value?.Origin ?? owner.Origin(leave)));
        }

        protected override Flow VisitLeave(IL.Leave leave)
        {
            if (sharedExit is { } shared && leave.TargetContainer == shared.Switch && leave.Value is IL.Nop)
                return Return(shared.Return, []);
            if (leave.IsLeavingFunction && leave.Value is IL.SwitchInstruction selection) return Visit(selection);
            if (leave.IsLeavingFunction) return Return(leave, []);
            if (leave.TargetContainer == resultContainer && leave.Value is not IL.Nop)
                return new FilterResult(expressions.Lazy(leave.Value));
            if (leave.Value is not IL.Nop) throw new Rejected(leave, "unexpected non-void container exit");
            if (scopes.TryPeek(out var scope) && leave.TargetContainer == scope.Container && dispatchDepth == 0 &&
                (leave.TargetContainer.Kind != IL.ContainerKind.Switch || !sharedRegions.Contains(leave.TargetContainer)))
                return new LoopTransfer(false);
            return new Exit(LabelFor(leave.TargetContainer));
        }

        protected override Flow VisitBranch(IL.Branch branch)
        {
            if (sharedExit is { } shared && branch.TargetBlock == shared.Tail &&
                scopes.Peek().Container == shared.Switch) return new LoopTransfer(false);
            if (targets.TryGetValue(branch.TargetBlock, out var transfer)) return transfer;
            var crossedLoop = false;
            foreach (var scope in scopes)
            {
                if (scope.Continue == branch.TargetBlock)
                    return crossedLoop || dispatchDepth != 0
                        ? new Exit(LabelFor(scope.Container), true) : new LoopTransfer(true);
                crossedLoop |= scope.Continue != null;
            }
            return Visit(branch.TargetBlock);
        }

        protected override Flow VisitBlockContainer(IL.BlockContainer container) => Container(container, null);

        // Switch containers can end in a loop exit, with several arms
        // branching to a common suffix inside the switch. When leaving the
        // loop immediately returns a local, give that return to the exiting
        // arms and use break for the shared suffix. Match by block identity.
        private Flow? SharedTail(IL.Block body, IL.BlockContainer selection, IL.Leave exit)
        {
            if (sharedExit != null || !owner.Method.ExceptionRegions.IsEmpty ||
                !scopes.TryPeek(out var loop) || loop.Body != body || loop.Container.Kind != IL.ContainerKind.While ||
                exit.TargetContainer != loop.Container || exit.Value is not IL.Nop ||
                loop.Container.Parent is not IL.Block outer ||
                outer.Instructions.Count < 2 || outer.Instructions[^2] != loop.Container ||
                outer.Instructions[^1] is not IL.Leave { IsLeavingFunction: true, Value: IL.LdLoc } ret)
                return null;
            var tail = selection.Blocks.FirstOrDefault(b => b != selection.EntryPoint && b.IncomingEdgeCount > 1 &&
                b.Instructions.Count > 1 && b.Instructions[^1] is IL.Branch step && step.TargetBlock == loop.Continue &&
                b.Instructions.SkipLast(1).All(i => i is IL.StLoc or IL.StObj or IL.Call or IL.CallVirt));
            if (tail == null || selection.Descendants.OfType<IL.Branch>().Any(b =>
                b.TargetBlock == tail && IL.BlockContainer.FindClosestContainer(b) != selection)) return null;
            sharedExit = (selection, tail, ret);
            Flow dispatch;
            try { dispatch = Visit(selection); }
            finally { sharedExit = null; }
            List<StLoc> suffix = [];
            foreach (var inst in tail.Instructions.SkipLast(1)) Effect(inst, suffix);
            return new Sequence(dispatch, Group(suffix));
        }

        private Flow Container(IL.BlockContainer container, List<StLoc>? prefix)
        {
            var body = ContainerBody(container, prefix);
            if (!labels.Remove(container, out var name)) return body;
            return container.Kind is IL.ContainerKind.Normal or IL.ContainerKind.Switch
                ? JoinLabel(name, body) : new Label(name, body, true);
        }

        private Flow ContainerBody(IL.BlockContainer container, List<StLoc>? prefix)
        {
            var entry = container.EntryPoint;
            if (container.Kind == IL.ContainerKind.Normal) return Region(container, entry);
            var last = container.Blocks.Last();
            var continuation = container.Kind switch
            {
                IL.ContainerKind.For or IL.ContainerKind.DoWhile => last,
                IL.ContainerKind.Switch => null,
                _ => entry
            };
            scopes.Push((container, continuation, entry));
            try
            {
                if (container.Kind == IL.ContainerKind.Switch)
                {
                    if (TryResumeLoop(container) is { } resumed) return resumed;
                    // Several resume states may branch to the same protected
                    // suffix. Emit that suffix once, outside the switch arms.
                    if (container.Blocks.Any(b => b.IncomingEdgeCount > 1 && b.Descendants.Any(n => n is IL.TryInstruction)))
                        return Region(container, entry);
                    return Visit(entry);
                }
                if (container.Kind == IL.ContainerKind.Loop) return new Forever(Region(container, entry));
                var post = container.Kind == IL.ContainerKind.DoWhile;
                if (!container.MatchConditionBlock(post ? last : entry, out var condition, out var start))
                    throw new Rejected(container, "loop condition");
                var test = expressions.LazyTest(condition);
                scopes.Pop();
                scopes.Push((container, continuation, start));
                var body = Region(container, start);
                if (post) return new DoWhile(body, test);
                if (container.Kind == IL.ContainerKind.For)
                {
                    if (last.Instructions.LastOrDefault() is not IL.Branch step || step.TargetBlock != entry ||
                        last.Instructions.SkipLast(1).Any(inst => inst is IL.IfInstruction or IL.BlockContainer or IL.SwitchInstruction or IL.TryInstruction))
                    {
                        body = BeforeStep(body);
                        scopes.Pop();
                        scopes.Push((container, entry, last));
                        return new While(new Guard(test, true), new Sequence(body, Visit(last)));
                    }
                    List<StLoc> increment = [];
                    foreach (var item in last.Instructions.SkipLast(1)) Effect(item, increment);
                    // ILSpy has identified the increment block as the continue
                    // target. Keep it in the header even for a nested switch.
                    if (increment is [var stepStore] &&
                        LoopRecovery.CountedLoop(prefix, new Guard(test, true), stepStore, body) is { } counted)
                        return counted;
                    body = BeforeStep(body);
                    if (body is Operations ops && ops.Block.Exit.End is FallThrough)
                        ops.Block.Statements.AddRange(increment);
                    else body = new Sequence(body, Group(increment));
                }
                return new While(new Guard(test, true), body);
            }
            finally { scopes.Pop(); }
        }

        protected override Flow VisitTryCatch(IL.TryCatch region)
        {
            var body = Visit(region.TryBlock);
            var arms = new List<HandlerArm>();
            foreach (var handler in region.Handlers)
            {
                owner.visited.Add(nameof(IL.TryCatchHandler));
                var clause = owner.recovery != null ? owner.recovery.Clause(handler) :
                    owner.Method.ExceptionRegions.FirstOrDefault(r => r.HandlerOffset == handler.Body.StartILOffset &&
                    r.Kind is System.Reflection.Metadata.ExceptionRegionKind.Catch or System.Reflection.Metadata.ExceptionRegionKind.Filter);
                if (clause == null || !Clauses.Add(clause.Index)) throw new Rejected(handler, "catch clause identity");
                var captured = handler.Variable.AddressCount != 0 || handler.Variable.StoreCount > 1 ||
                    handler.Variable.LoadInstructions.Any(load => load.Ancestors.OfType<IL.TryCatchHandler>().FirstOrDefault() != handler);
                if (!captured) Exceptions.Add(handler.Variable);
                Flow? filter = null;
                if (clause.Kind == System.Reflection.Metadata.ExceptionRegionKind.Filter)
                {
                    filter = handler.Filter is IL.BlockContainer container
                        ? ValueRegion(container) : new FilterResult(expressions.Lazy(handler.Filter));
                }
                var caught = Visit(handler.Body);
                if (captured)
                {
                    var store = new StLoc(owner.Variable(handler.Variable), Operation(new BoundLoadException(), null), null);
                    if (filter == null) caught = new Sequence(Group([store]), caught);
                    else filter = new Sequence(Group([store]), filter);
                }
                arms.Add(new HandlerArm(clause, caught, filter));
                Exceptions.Remove(handler.Variable);
            }
            return new Protected(body, [.. arms], null)
            {
                Register = arms.Any(h => h.Filter != null || owner.plan?.Frames.Contains(h.Clause.Index) == true)
            };
        }

        protected override Flow VisitTryFinally(IL.TryFinally region)
        {
            // 只有从 MoveNext 恢复的 finally 不属于入口的异常表。直接异步 CIL 与普通方法
            // 一样拥有自己的处理器，必须按原偏移核实并登记，包含不跨越 await 的清理块。
            if (owner.recovery == null)
                Clause(region.FinallyBlock, System.Reflection.Metadata.ExceptionRegionKind.Finally);
            var body = Visit(region.TryBlock);
            var cleanup = Visit(region.FinallyBlock);
            var search = owner.plan?.SearchBeforeCleanup == true;
            return !search && body is Protected { Cleanup: null, Register: false } inner
                ? inner with { Cleanup = cleanup } : new Protected(body, [], cleanup) { Search = search };
        }

        protected override Flow VisitTryFault(IL.TryFault region)
        {
            Clause(region.FaultBlock, System.Reflection.Metadata.ExceptionRegionKind.Fault);
            return new Protected(Visit(region.TryBlock), [], Visit(region.FaultBlock))
                { Fault = true, Search = owner.plan?.SearchBeforeCleanup == true };
        }

        private IrExceptionRegion Clause(IL.ILInstruction body, System.Reflection.Metadata.ExceptionRegionKind kind)
        {
            var clause = owner.Method.ExceptionRegions.FirstOrDefault(r => r.HandlerOffset == body.StartILOffset && r.Kind == kind);
            if (clause == null || !Clauses.Add(clause.Index)) throw new Rejected(body, "exception clause identity");
            return clause;
        }

        protected override Flow VisitRethrow(IL.Rethrow inst) =>
            Group([new StLoc(null, Operation(new BoundRethrow(), owner.Origin(inst)), owner.Origin(inst))]);

        protected override Flow VisitSwitchInstruction(IL.SwitchInstruction inst)
        {
            var text = inst.Value as IL.StringToInt;
            var selector = owner.Selector(inst);
            var fallback = inst.GetDefaultSection();
            var compact = text == null && inst.Sections.Any(s => s != fallback && s.Labels.Count() > 16);
            var wide = !compact && text == null && selector.ResultType is StackType.Int64 or StackType.NativeInt;
            List<StLoc> prefix = [];
            if (compact)
            {
                // Keep large intervals as tests. Mapping to an arm ordinal
                // preserves switch break/continue semantics without enumerating keys.
                var input = owner.Snapshot(selector, prefix, "range selector");
                selector = Constant(-1, StackType.Int32, input.Origin);
                for (int i = inst.Sections.Count - 1; i >= 0; i--)
                {
                    var item = inst.Sections[i];
                    if (item == fallback || Expressions.MatchSection(inst, item, input) is not { } condition) continue;
                    selector = new ConditionalValue(condition, Constant(i, StackType.Int32, input.Origin), selector);
                }
            }
            var test = new Transfer(new SwitchTest(), [selector], owner.Origin(inst));
            var arms = new List<SwitchArm>();
            foreach (var section in inst.Sections.OrderBy(s => s == fallback))
            {
                owner.visited.Add(nameof(IL.SwitchSection));
                int?[] labels = section == fallback ? [null] : text != null || wide ? [] :
                    compact ? [inst.Sections.IndexOf(section)] :
                    [.. section.Labels.Values.Select(k => (int?)unchecked((int)k))];
                var keys = text?.Map.Where(pair => section.Labels.Contains(pair.Value)).Select(pair => pair.Key).ToArray();
                long[]? wideKeys = wide && section != fallback ? [.. section.Labels.Values] : null;
                if (labels.Length == 0 && keys is not { Length: > 0 } && wideKeys is not { Length: > 0 }) continue;
                var arm = inst.Parent is IL.Leave { IsLeavingFunction: true }
                    ? new ReturnValue(expressions.Lazy(section.Body)) : Visit(section.Body);
                var breaks = arm is LoopTransfer { Continue: false };
                if (breaks) arm = Group([]);
                else if (arm is Sequence(var first, LoopTransfer { Continue: false }))
                {
                    arm = first;
                    breaks = true;
                }
                arms.Add(new SwitchArm(labels, arm, breaks, keys is { Length: > 0 } ? keys : null, wideKeys));
            }
            var result = new Selection(test, [.. arms]) { IsString = text != null, IsWide = wide };
            return prefix.Count == 0 ? result : new Sequence(Group(prefix), result);
        }
    }
}
