using ICSharpCode.Decompiler.IL.ControlFlow;
using ICSharpCode.Decompiler.TypeSystem;
using SharpJs.Compiler.Ir.ILAst;
using IL = ICSharpCode.Decompiler.IL;
using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Ir;

internal sealed partial class ILAstTranslation
{
    private sealed partial class Statements
    {
        private IL.BlockContainer? resultContainer;

        internal Flow ValueRegion(IL.BlockContainer container)
        {
            foreach (var node in container.Descendants)
            {
                var target = node switch
                {
                    IL.Branch b => b.TargetContainer,
                    IL.Leave l => l.TargetContainer,
                    _ => null
                };
                if (target != null && target != container && !target.Ancestors.Contains(container))
                    throw new Rejected(node, "control transfer across expression boundary");
            }
            var outer = resultContainer;
            resultContainer = container;
            try { return Visit(container); }
            finally { resultContainer = outer; }
        }
        private readonly Dictionary<IL.BlockContainer, string> labels = [];
        private readonly Dictionary<IL.Block, Flow> targets = [];
        private readonly HashSet<IL.BlockContainer> sharedRegions = [];
        private int labelIndex, dispatchDepth;

        private string LabelFor(IL.BlockContainer container)
        {
            if (!labels.TryGetValue(container, out var name))
                labels.Add(container, name = "$exit" + labelIndex++);
            return name;
        }

        // ILSpy has already identified loops, handlers and switch containers.
        // Visit each remaining shared destination in its owning scope. Branching
        // to an outer destination must first unwind any protected scopes.
        private Flow Region(IL.BlockContainer container, IL.Block first)
        {
            var step = container.Kind is IL.ContainerKind.For or IL.ContainerKind.DoWhile
                ? container.Blocks.Last() : null;
            var header = container.Kind is IL.ContainerKind.While or IL.ContainerKind.For or IL.ContainerKind.Loop
                ? container.EntryPoint : null;
            if (container.Blocks.Count == 1 && (first.IncomingEdgeCount <= 1 || header == first))
                return Visit(first);
            var graph = new ControlFlowGraph(container);
            var entry = graph.GetNode(first);
            var nodes = new List<ICSharpCode.Decompiler.FlowAnalysis.ControlFlowNode>();
            var seen = new HashSet<int>();
            var path = new HashSet<int>();
            bool cyclic = false;
            var pending = new Stack<(ICSharpCode.Decompiler.FlowAnalysis.ControlFlowNode Node, bool End)>();
            pending.Push((entry, false));
            while (pending.TryPop(out var item))
            {
                var node = item.Node;
                if (item.End)
                {
                    path.Remove(node.UserIndex);
                    nodes.Add(node);
                    continue;
                }
                if (!seen.Add(node.UserIndex))
                {
                    cyclic |= path.Contains(node.UserIndex);
                    continue;
                }
                path.Add(node.UserIndex);
                pending.Push((node, true));
                foreach (var next in node.Successors)
                    if (next.UserData != header && next.UserData != step) pending.Push((next, false));
            }
            nodes.Reverse();
            if (cyclic)
            {
                var blocks = nodes.Select(n => (IL.Block)n.UserData!).ToArray();
                if (TryResumeLoop(container, blocks) is { } loop) return loop;
                var state = dispatchDepth == 0 ? "$pc" : "$pc" + dispatchDepth;
                var label = "$dispatch" + labelIndex++;
                function.Fallback = "dispatcher: irreducible ILSpy block container";
                function.FallbackOffset = first.StartILOffset;
                for (int i = 0; i < blocks.Length; i++) targets.Add(blocks[i], new Resume(label, state, i));
                dispatchDepth++;
                sharedRegions.Add(container);
                try { return new Dispatch(label, state, [.. blocks.Select(Visit)]); }
                finally
                {
                    sharedRegions.Remove(container);
                    dispatchDepth--;
                    foreach (var block in blocks) targets.Remove(block);
                }
            }

            var crossing = container.Descendants.OfType<IL.Branch>()
                .Where(b => b.TargetContainer == container && IL.BlockContainer.FindClosestContainer(b) != container)
                .Select(b => b.TargetBlock).ToHashSet();
            var destinations = nodes.Skip(1).Select(n => (IL.Block)n.UserData!)
                .Where(block => block.IncomingEdgeCount > 1 || crossing.Contains(block)).ToArray();
            if (destinations.Length == 0) return Visit(first);
            foreach (var block in destinations) targets.Add(block, new Exit("$join" + labelIndex++));
            sharedRegions.Add(container);
            try
            {
                Flow current = Visit(first);
                foreach (var block in destinations)
                {
                    var exit = (Exit)targets[block];
                    current = new Sequence(JoinLabel(exit.Name, current), Visit(block));
                }
                return current;
            }
            finally
            {
                sharedRegions.Remove(container);
                foreach (var block in destinations) targets.Remove(block);
            }
        }

        // A MoveNext region can contain a two-entry cycle. One edge
        // initializes the loop, the other restores a suspended awaiter.
        // Route both to a single lexical loop, with a boolean controlling
        // whether GetResult runs on its first iteration.
        private Flow? TryResumeLoop(IL.BlockContainer container, IL.Block[]? region = null)
        {
            if (container.Kind is not (IL.ContainerKind.Switch or IL.ContainerKind.Normal) ||
                container.Blocks.Count < 3 || container.EntryPoint.IncomingEdgeCount != 1 ||
                owner.source.Function?.Method is not { IsStatic: false, Parameters.Count: 0 } method ||
                !method.ReturnType.IsKnownType(KnownTypeCode.Void))
                return null;
            foreach (var resume in container.Blocks)
            {
                if (resume.IncomingEdgeCount != 2) continue;
                // await 的结果可能直接作为条件，也可能先存入局部再与另一个表达式比较。
                // 保留整个恢复块及其唯一的循环内后继，退出边仍由原来的 leave 处理。
                if (resume.Instructions.FirstOrDefault() is not { } first ||
                    !first.Descendants.OfType<IL.Call>().Any(IsAwaitResult)) continue;
                bool conditional = resume.Instructions.LastOrDefault() is IL.Leave { Value: IL.Nop } end &&
                    end.TargetContainer == container;
                var edge = SingleEdge(container, resume);
                if (edge == null || !conditional && edge != resume.Instructions.Last()) continue;
                var test = edge.TargetBlock;
                if (test == resume || test.IncomingEdgeCount != 2) continue;
                // 短路条件可能让未执行 await 的路径直接与 GetResult 合流。只有合流块的
                // 两个入口都来自本轮测试和恢复时，才允许把它放回循环体的共同尾部。
                IL.Block? join = null;
                if (!conditional && SingleEdge(container, test)?.TargetBlock is { IncomingEdgeCount: 2 } guard &&
                    guard != resume && guard != test && IsSuspensionTest(container, guard, resume, test, requireBypass: true))
                {
                    join = test;
                    test = guard;
                }
                var after = (test.Instructions.LastOrDefault() as IL.Branch)?.TargetBlock;
                if (after == resume || after == join) after = null;
                if (join == null && (after != null && (after.Parent != container || after == test || after == resume ||
                        after.Descendants.OfType<IL.Branch>().Any(b => b.TargetContainer == container)) ||
                    after == null && test.Instructions.LastOrDefault() is not (IL.Leave or IL.Branch) ||
                    !IsSuspensionTest(container, test, resume, after)))
                    continue;

                // 普通区域中的短路分支可能在 GetResult 后单独合流。按可达块的职责验证覆盖，
                // 不用固定块数判定循环。遇到另一个未解释的入口或环时，仍由原区域保留全部边。
                if (region != null && region.Any(block => block != container.EntryPoint && block != test &&
                        block != resume && block != join && block != after))
                    continue;

                var ready = new ILVariable(VariableKind.Merge, StackType.Int32);
                function.Merges.Add(ready);
                Operations Set(int value) => Group([new StLoc(ready, Constant(value, StackType.Int32, null), null)]);
                var start = "$start" + labelIndex++;
                var loop = "$await" + labelIndex++;
                var done = "$done" + labelIndex++;
                targets[test] = new Sequence(Set(0), new Exit(start));
                targets[resume] = new Sequence(Set(1), new Exit(start));
                if (after != null) targets[after] = new Exit(done);
                sharedRegions.Add(container);
                try
                {
                    var entry = JoinLabel(start, Visit(container.EntryPoint));
                    if (join != null)
                    {
                        // 恢复时跳过已求值的左操作数。正常入口若短路则跳过 GetResult，
                        // 只有合流块决定是否开始下一轮，下一轮必须重新求值左操作数。
                        var read = "$read" + labelIndex++;
                        targets[test] = new Exit(loop, true);
                        targets[resume] = new Exit(read);
                        targets[join] = new Exit(done);
                        var initial = new Transfer(new Predicate(false), [new LdLoc(ready)], null);
                        var evaluate = new Choice(initial, JoinLabel(read, Visit(test)), null);
                        var result = new Sequence(evaluate, new Sequence(Set(0), Visit(resume)));
                        var iteration = new Sequence(JoinLabel(done, result), Visit(join));
                        function.Decisions.Add("await: short-circuit loop with shared condition");
                        return new Sequence(entry, new Label(loop, new Forever(iteration), true));
                    }
                    var advance = conditional ? "$advance" + labelIndex++ : null;
                    targets[test] = advance == null ? Group([]) : new Exit(advance);
                    targets[resume] = new Exit(loop, true);
                    var check = new Transfer(new Predicate(true), [new LdLoc(ready, null)], null);
                    var resumed = Visit(resume);
                    if (advance != null) resumed = JoinLabel(advance, resumed);
                    var body = new Sequence(new Choice(check, resumed, null), new Sequence(Set(1), Visit(test)));
                    var prefix = new Sequence(entry, new Label(loop, new Forever(body), true));
                    function.Decisions.Add(conditional ? "await: guarded resume and exit" :
                        "await: loop with separate initial and resume edges");
                    if (after == null) return prefix;
                    targets.Remove(after);
                    return new Sequence(JoinLabel(done, prefix), Visit(after));
                }
                finally
                {
                    sharedRegions.Remove(container);
                    targets.Remove(test);
                    targets.Remove(resume);
                    if (join != null) targets.Remove(join);
                    if (after != null) targets.Remove(after);
                }
            }
            return null;
        }

        private static IL.Branch? SingleEdge(IL.BlockContainer container, IL.Block block)
        {
            IL.Branch? edge = null;
            foreach (var node in block.Descendants)
            {
                if (node is not IL.Branch jump || jump.TargetContainer != container) continue;
                if (edge != null) return null;
                edge = jump;
            }
            return edge;
        }

        // 必须同时有已验证的挂起与取值操作，用户定义的同名 GetResult 不能决定控制流。
        private bool IsAwaitResult(IL.Call call) =>
            owner.Site(call) is [.., { RuntimeOperation: RuntimeOp.AwaiterGetResult }];

        // 名为 AwaitOnCompleted 的用户方法不能证明这里是挂起边。验证绑定和两条
        // 合法边共享一次遍历，遇到其他内部出口立即放弃该模式。
        private bool IsSuspensionTest(IL.BlockContainer container, IL.Block test, IL.Block resume, IL.Block? after,
            bool requireBypass = false)
        {
            bool suspends = false;
            bool resumes = false;
            bool bypass = false;
            foreach (var node in test.Descendants)
            {
                if (node is IL.Branch branch && branch.TargetContainer == container)
                {
                    if (branch.TargetBlock == resume) resumes = true;
                    else if (branch.TargetBlock == after) bypass = true;
                    else return false;
                }
                else if (!suspends && node is IL.Call call &&
                    owner.Site(call) is [.., BoundRuntimeCall { Operation: RuntimeOp.AsyncBuilderAwait }])
                    suspends = true;
            }
            return suspends && resumes && (!requireBypass || bypass);
        }

        // Only a tail exit to this exact label can fall through. In
        // particular a transfer from a case or a loop still needs a break.
        private Flow JoinLabel(string name, Flow body)
        {
            int jumps = 0;
            Flow Trim(Flow node, bool tail)
            {
                if (node is Exit jump && jump.Name == name)
                {
                    if (tail && !jump.Continue) return Group([]);
                    jumps++;
                    return jump;
                }
                if (node is Sequence pair)
                {
                    var right = Trim(pair.Next, tail);
                    if (right is Operations { Block: { Statements.Count: 0, Exit.End: FallThrough } })
                        return Trim(pair.First, tail);
                    return new Sequence(Trim(pair.First, false), right);
                }
                if (tail && node is Choice or Protected or Label { Iteration: false })
                    return RewriteChildren(node, child => Trim(child, true));
                return RewriteChildren(node, child => Trim(child, false));
            }
            var trimmed = Trim(body, true);
            if (jumps == 0) return trimmed;
            return SwitchContinuation(name, trimmed, jumps) ?? new Label(name, trimmed);
        }

        /// <summary>还原 switch 中跳到公共后继的 break 和跳过后继的 continue。</summary>
        /// <remarks>要求有 default，且每条命名跳转都在分支末尾。只允许跨越无处理器的
        /// try/finally，此时两种跳转仍各自执行一次清理。catch 正常返回也可能到达原来的
        /// continue，不能把它只放在 switch 内。循环的非平凡步进随后仍由 BeforeStep 接管。</remarks>
        private Flow? SwitchContinuation(string name, Flow body, int jumps)
        {
            if (body is not Sequence(var first, LoopTransfer { Continue: true } step)) return null;
            var selection = first switch
            {
                Selection direct => direct,
                Protected { Body: Selection inner, Handlers.Length: 0, Fault: false, Search: false,
                    Register: false } => inner,
                _ => null
            };
            if (selection == null || !selection.Arms.Any(a => a.Labels is [null])) return null;
            foreach (var arm in selection.Arms)
            {
                if (arm.Break) continue;
                var end = arm.Body is Sequence pair ? pair.Next : arm.Body;
                if (end is not Exit { Continue: false } jump || jump.Name != name) return null;
                jumps--;
            }
            if (jumps != 0) return null;

            var result = selection with { Arms = [.. selection.Arms.Select(arm => arm.Break
                ? arm with { Break = false, Body = ReturnTransform.Empty(arm.Body) ? step : new Sequence(arm.Body, step) }
                : arm with { Break = true, Body = arm.Body is Sequence pair ? pair.First : Group([]) })] };
            return first is Protected region ? region with { Body = result } : result;
        }

        // A continue in a lowered for must execute the whole increment,
        // including any conditional side effects. Break out of just the body.
        private Flow BeforeStep(Flow body)
        {
            labels.TryGetValue(scopes.Peek().Container, out var outer);
            string? step = null;
            Flow Rewrite(Flow flow, bool nested)
            {
                if ((!nested && flow is LoopTransfer { Continue: true }) ||
                    flow is Exit { Continue: true } jump && jump.Name == outer)
                    return new Exit(step ??= "$step" + labelIndex++);
                bool inside = nested || flow is DoWhile or Forever or While or For or ForEach;
                return inside && outer == null ? flow : RewriteChildren(flow, child => Rewrite(child, inside));
            }
            var result = Rewrite(body, false);
            return step == null ? result : new Label(step, result);
        }
    }
}
