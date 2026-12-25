using ICSharpCode.Decompiler.IL.ControlFlow;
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
                if (nodes.Count == 3 && TryResumeLoop(container) is { } loop) return loop;
                var state = dispatchDepth == 0 ? "$pc" : "$pc" + dispatchDepth;
                var label = "$dispatch" + labelIndex++;
                var blocks = nodes.Select(n => (IL.Block)n.UserData!).ToArray();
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
        private Flow? TryResumeLoop(IL.BlockContainer container)
        {
            if (container.Kind is not (IL.ContainerKind.Switch or IL.ContainerKind.Normal) ||
                container.Blocks.Count < 3 || container.EntryPoint.IncomingEdgeCount != 1 || !owner.Method.DisplayName.Contains(" MoveNext(", StringComparison.Ordinal))
                return null;
            foreach (var resume in container.Blocks)
            {
                if (resume.IncomingEdgeCount != 2) continue;
                // await foreach branches on the result of MoveNextAsync. Its
                // false arm and a user break both leave the protected region,
                // while the true arm alone may request the next item.
                bool conditional = resume.Instructions.FirstOrDefault() is IL.IfInstruction condition &&
                    condition.Condition.Descendants.OfType<IL.Call>().Any(c => c.Method.Name == "GetResult") &&
                    resume.Instructions.LastOrDefault() is IL.Leave { Value: IL.Nop } end && end.TargetContainer == container;
                if (!conditional && resume.Instructions.FirstOrDefault() is not IL.Call { Method.Name: "GetResult" }) continue;
                var edges = resume.Descendants.OfType<IL.Branch>().Where(b => b.TargetContainer == container).ToArray();
                if (edges.Length != 1 || !conditional && edges[0] != resume.Instructions.Last()) continue;
                var test = edges[0].TargetBlock;
                if (test == resume || test.IncomingEdgeCount != 2) continue;
                var after = (test.Instructions.LastOrDefault() as IL.Branch)?.TargetBlock;
                if (after == resume) after = null;
                if (after != null && (after.Parent != container || after == test || after == resume ||
                        after.Descendants.OfType<IL.Branch>().Any(b => b.TargetContainer == container)) ||
                    after == null && test.Instructions.LastOrDefault() is not (IL.Leave or IL.Branch) ||
                    !test.Descendants.OfType<IL.Call>().Any(c => c.Method.Name is "AwaitUnsafeOnCompleted" or "AwaitOnCompleted") ||
                    !test.Descendants.OfType<IL.Branch>().Any(b => b.TargetBlock == resume) ||
                    test.Descendants.OfType<IL.Branch>().Any(b => b.TargetContainer == container &&
                        b.TargetBlock != resume && b.TargetBlock != after))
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
                    var advance = conditional ? "$advance" + labelIndex++ : null;
                    targets[test] = advance == null ? Group([]) : new Exit(advance);
                    targets[resume] = new Exit(loop, true);
                    var check = new Transfer(new Predicate(true), [new LdLoc(ready, null)], null);
                    var resumed = Visit(resume);
                    if (advance != null) resumed = JoinLabel(advance, resumed);
                    var body = new Sequence(new Choice(check, resumed, null), new Sequence(Set(1), Visit(test)));
                    var prefix = new Sequence(entry, new Label(loop, new Forever(body), true));
                    function.Decisions.Add(conditional ? "await foreach: guarded resume and disposal" :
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
                    if (after != null) targets.Remove(after);
                }
            }
            return null;
        }

        // Only a tail exit to this exact label can fall through. In
        // particular a transfer from a case or a loop still needs a break.
        private Flow JoinLabel(string name, Flow body)
        {
            bool needed = false;
            Flow Trim(Flow node, bool tail)
            {
                if (node is Exit jump && jump.Name == name)
                {
                    if (tail && !jump.Continue) return Group([]);
                    needed = true;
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
            return needed ? new Label(name, trimmed) : trimmed;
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
