using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Ir;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    // Reduce single-entry regions before emitting anything. A region owns all operations
    // in its body. Only its last transfer remains unresolved (null means all paths exit).
    private abstract record Flow;
    private sealed record Operations(IrBlock Block) : Flow;
    private sealed record Sequence(Flow First, Flow Next) : Flow;
    private sealed record Choice(IrTerminator Test, Flow? Yes, Flow? No) : Flow;
    private sealed record Loop(Flow Header, IrTerminator Test, bool RepeatOnTrue, Flow? Body) : Flow;
    private sealed record Guard(Flow Evaluation, IrTerminator Test, bool OnTrue, bool Exit);
    private sealed record GuardedLoop(int Id, List<Guard> Guards, Flow Body) : Flow;
    private sealed record Forever(Flow Body) : Flow;
    private sealed record Selection(IrSwitch Test, SwitchArm[] Arms) : Flow;
    private sealed record SwitchArm(int[] Labels, Flow Body, bool Break);

    private sealed class Region(IrBlock block)
    {
        public int Incoming;
        public Flow Body = new Operations(block);
        public IrTerminator? Exit = block.Terminator is IrReturn ? null : block.Terminator;
    }

    private static bool TryRenderStructured(StatementBuilder output, IrMethod ir, ModuleImports imports, bool isExport)
    {
        // Bound both the reduction work and nesting depth of the generated syntax tree.
        if (ir.Blocks.Length is < 2 or > 128) return false;
        var regions = ir.Blocks.ToDictionary(b => b.Id, b => new Region(b));
        Dictionary<IrSwitch, ILookup<int, int>>? switches = null;
        var entry = regions[ir.Blocks[0].Id];
        entry.Incoming++; // The external entry edge must never be absorbed by another region.
        foreach (var block in ir.Blocks)
        {
            switch (block.Terminator)
            {
                case IrJump jump:
                    regions[jump.TargetBlockId].Incoming++;
                    break;
                case IrSwitch sw:
                    // Label indexes are unique. The final index represents default.
                    var labels = SwitchLabels(sw);
                    (switches ??= new(ReferenceEqualityComparer.Instance)).Add(sw, labels);
                    foreach (var group in labels) regions[group.Key].Incoming += group.Count();
                    break;
                case IrReturn:
                    break;
                default:
                    if (!Targets(block.Terminator, out var yes, out var no)) return false;
                    regions[yes].Incoming++;
                    regions[no].Incoming++;
                    break;
            }
        }

        // Defer one-sided returns until the loop body has had a chance to reduce.
        // Otherwise an exit from a loop can be mistaken for an early return.
        var allowEarlyReturn = false;
        while (entry.Exit is not null)
        {
            var changed = false;
            for (var i = ir.Blocks.Length - 1; i >= 0; i--)
            {
                var id = ir.Blocks[i].Id;
                if (!regions.TryGetValue(id, out var region) || region.Exit is not { } exit) continue;
                if (exit is IrJump jump)
                {
                    var next = regions[jump.TargetBlockId];
                    if (next == region)
                    {
                        // An early return can leave an unconditional back edge.
                        region.Body = new Forever(region.Body);
                        region.Exit = null;
                        region.Incoming--;
                        changed = true;
                        continue;
                    }
                    if (next.Incoming != 1) continue;
                    region.Body = new Sequence(region.Body, next.Body);
                    region.Exit = next.Exit;
                    regions.Remove(jump.TargetBlockId);
                }
                else if (exit is IrSwitch sw)
                {
                    if (!ReduceSwitch(regions, region, sw, switches![sw])) continue;
                }
                else
                {
                    Targets(exit, out var yes, out var no);
                    var left = regions[yes];
                    var right = regions[no];
                    if (yes == no) return false;
                    if (yes == id || no == id)
                    {
                        region.Body = new Loop(region.Body, exit, yes == id, null);
                        region.Exit = new IrJump(yes == id ? no : yes);
                        region.Incoming--;
                    }
                    else if (JumpsTo(left, id) || JumpsTo(right, id))
                    {
                        var onTrue = JumpsTo(left, id);
                        region.Body = new Loop(region.Body, exit, onTrue, onTrue ? left.Body : right.Body);
                        region.Exit = new IrJump(onTrue ? no : yes);
                        region.Incoming--;
                        regions.Remove(onTrue ? yes : no);
                    }
                    else if (left.Incoming == 1 && right.Incoming == 1 &&
                        left.Exit is null or IrJump && left.Exit == right.Exit)
                    {
                        region.Body = new Sequence(region.Body, new Choice(exit, left.Body, right.Body));
                        region.Exit = left.Exit;
                        if (left.Exit is IrJump join)
                            regions[join.TargetBlockId].Incoming--;
                        regions.Remove(yes);
                        regions.Remove(no);
                    }
                    else if (CanInline(left, no, allowEarlyReturn) || CanInline(right, yes, allowEarlyReturn))
                    {
                        var onTrue = CanInline(left, no, allowEarlyReturn);
                        var arm = onTrue ? left : right;
                        region.Body = new Sequence(region.Body, new Choice(exit,
                            onTrue ? arm.Body : null, onTrue ? null : arm.Body));
                        region.Exit = new IrJump(onTrue ? no : yes);
                        if (arm.Exit is IrJump) regions[onTrue ? no : yes].Incoming--;
                        regions.Remove(onTrue ? yes : no);
                    }
                    else continue;
                }
                changed = true;
            }
            // Wait for body diamonds to collapse before looking for a chain of guards.
            if (!changed && ReduceGuardedLoop(ir, regions)) changed = true;
            if (!changed && allowEarlyReturn)
                return TryRenderForwardGraph(output, ir, imports, isExport, regions, switches);
            allowEarlyReturn = !changed;
        }

        if (regions.Count != 1) return false;
        RenderFlow(output, entry.Body, ir, imports, isExport);
        return true;

        static bool JumpsTo(Region arm, int target) =>
            arm.Incoming == 1 && arm.Exit is IrJump j && j.TargetBlockId == target;

        static bool CanInline(Region arm, int join, bool allowReturn) =>
            JumpsTo(arm, join) || allowReturn && arm.Incoming == 1 && arm.Exit is null;
    }

    // The loop body jumps back to the header. Each test either short-circuits
    // to the body/exit or advances to the next test, which has no other entry.
    private static bool ReduceGuardedLoop(IrMethod ir, Dictionary<int, Region> regions)
    {
        foreach (var block in ir.Blocks)
        {
            if (!regions.TryGetValue(block.Id, out var head) || head.Incoming < 2 ||
                head.Exit is not { } test || !Targets(test, out var yes, out var no)) continue;
            if (Match(block.Id, head, test, yes, no, true) || Match(block.Id, head, test, no, yes, false))
                return true;
        }
        return false;

        bool Match(int id, Region head, IrTerminator first, int exit, int next, bool exitOnTrue)
        {
            if (exit == id || next == id || next == exit) return false;
            var guards = new List<Guard> { new(head.Body, first, exitOnTrue, true) };
            var chain = new List<int>();
            int body = -1, bodyEdges = 0, exitEdges = 1;
            while (true)
            {
                var part = regions[next];
                if (part.Incoming != 1 || part.Exit is not { } test ||
                    !Targets(test, out var yes, out var no) || yes == no) return false;
                chain.Add(next);
                if (yes == exit || no == exit)
                {
                    guards.Add(new Guard(part.Body, test, yes == exit, true));
                    exitEdges++;
                    next = yes == exit ? no : yes;
                    if (!IsBody(next)) continue;
                    if (body != -1 && body != next) return false;
                    body = next;
                    bodyEdges++;
                    break;
                }

                var takeYes = IsBody(yes);
                var target = takeYes ? yes : no;
                if (!IsBody(target) || body != -1 && body != target) return false;
                body = target;
                bodyEdges++;
                guards.Add(new Guard(part.Body, test, takeYes, false));
                next = takeYes ? no : yes;
            }
            if (regions[body].Incoming != bodyEdges) return false;
            head.Body = new GuardedLoop(id, guards, regions[body].Body);
            head.Exit = new IrJump(exit);
            head.Incoming--;
            regions[exit].Incoming -= exitEdges - 1;
            foreach (var part in chain) regions.Remove(part);
            regions.Remove(body);
            return true;

            bool IsBody(int target) => regions[target].Exit is IrJump back && back.TargetBlockId == id;
        }
    }

    private static bool Targets(IrTerminator end, out int yes, out int no)
    {
        (yes, no) = end switch
        {
            IrBranchIf b => (b.TrueBlockId, b.FalseBlockId),
            IrBranchCmp b => (b.TrueBlockId, b.FalseBlockId),
            _ => (-1, -1)
        };
        return yes >= 0 && no >= 0;
    }

    // A shared forward destination is the end of a labelled block. Topologically
    // order every remaining region before emitting, so breaks never jump backwards
    // and a residual cycle can still fall back without allocating any import aliases.
    private static bool TryRenderForwardGraph(StatementBuilder output, IrMethod ir, ModuleImports imports,
        bool isExport, Dictionary<int, Region> regions, Dictionary<IrSwitch, ILookup<int, int>>? switches)
    {
        var ready = new Stack<int>();
        var order = new List<int>(regions.Count);
        Visit(ir.Blocks[0].Id);
        while (ready.TryPop(out var id))
        {
            order.Add(id);
            switch (regions[id].Exit)
            {
                case null: break;
                case IrJump j: Visit(j.TargetBlockId); break;
                case IrSwitch sw:
                    foreach (var group in switches![sw]) Visit(group.Key, group.Count());
                    break;
                case { } test:
                    Targets(test, out var yes, out var no);
                    Visit(yes);
                    Visit(no);
                    break;
            }
        }
        if (order.Count != regions.Count) return false;

        var forward = new ForwardBlocks();
        for (var i = 0; i < order.Count; i++)
        {
            var id = order[i];
            forward.Begin(id);
            var region = regions[id];
            RenderFlow(forward.Writer, region.Body, ir, imports, isExport);
            var next = i + 1 < order.Count ? order[i + 1] : -1;
            forward.Transfer(region.Exit, next, region.Exit is IrSwitch sw ? switches![sw] : null);
        }
        output.Items.AddRange(forward.Writer.Items);
        return true;

        void Visit(int id, int count = 1)
        {
            var target = regions[id];
            target.Incoming -= count;
            if (target.Incoming == 0) ready.Push(id);
        }
    }

    // A target belongs to the lexical scope that contains its destination.
    // Nested try/catch bodies may register a break with an enclosing scope.
    private sealed class ForwardBlocks
    {
        public StatementBuilder Writer { get; } = new();
        private readonly Dictionary<int, (Identifier Label, int FirstUse)> _labels = [];
        private readonly Stack<(int Index, int Offset)> _starts = new();
        private int _index;

        public void Begin(int id)
        {
            if (_labels.TryGetValue(id, out var target))
            {
                // Wrap only the suffix containing the first break. A previously
                // closed label is indivisible when two forward intervals cross.
                var body = TakeSuffix(target.FirstUse);
                Writer.Items.Add(new LabeledStatement(target.Label, body));
            }
            _starts.Push((_index++, Writer.Items.Count));
        }

        public NestedBlockStatement TakeSuffix(int firstUse)
        {
            while (_starts.Peek().Index > firstUse) _starts.Pop();
            var start = _starts.Peek().Offset;
            var body = new Statement[Writer.Items.Count - start];
            Writer.Items.CopyTo(start, body, 0, body.Length);
            Writer.Items.RemoveRange(start, body.Length);
            return Block(body);
        }

        public void Transfer(IrTerminator? exit, int next, ILookup<int, int>? switches = null)
        {
            var writer = Writer;
            switch (exit)
            {
                case null: break;
                case IrJump jump:
                    if (jump.TargetBlockId != next) writer.Add(BreakTo(jump.TargetBlockId));
                    break;
                case IrSwitch sw:
                    var cases = new List<SwitchCase>(sw.TargetBlockIds.Length + 1);
                    foreach (var group in switches ?? SwitchLabels(sw))
                    {
                        var last = group.Last();
                        foreach (var index in group)
                            cases.Add(new SwitchCase(index == sw.TargetBlockIds.Length ? null : Integer(index),
                                index != last ? NodeList.Empty<Statement>() : NodeList.From<Statement>(
                                    group.Key == next ? new BreakStatement(null) : BreakTo(group.Key))));
                    }
                    writer.Add(new SwitchStatement(Uint32Value(Slot(sw.ValueSlot)), NodeList.From(cases)));
                    break;
                case { } test:
                    Targets(test, out var yes, out var no);
                    writer.Add(yes == next
                        ? new IfStatement(Condition(test, false), Block(BreakTo(no)), null)
                        : new IfStatement(Condition(test, true), Block(BreakTo(yes)), no == next ? null : Block(BreakTo(no))));
                    break;
            }
        }

        public BreakStatement BreakTo(int id)
        {
            if (!_labels.TryGetValue(id, out var target))
                _labels.Add(id, target = (new Identifier("$b" + id), _starts.Peek().Index));
            return new BreakStatement(target.Label);
        }
    }

    private static ILookup<int, int> SwitchLabels(IrSwitch sw) =>
        sw.TargetBlockIds.Append(sw.FallthroughBlockId)
            .Select((target, index) => (target, index)).ToLookup(x => x.target, x => x.index);

    private static bool ReduceSwitch(Dictionary<int, Region> regions, Region owner, IrSwitch sw,
        ILookup<int, int> labels)
    {
        IrJump? join = null;
        var jumps = 0;
        foreach (var group in labels)
        {
            var arm = regions[group.Key];
            if (arm == owner || arm.Incoming != group.Count()) return false;
            if (arm.Exit is not null)
            {
                if (arm.Exit is not IrJump jump || join is not null && join != jump) return false;
                join = jump;
                jumps++;
            }
        }
        if (join is not null) regions[join.TargetBlockId].Incoming -= jumps - 1;
        var arms = new SwitchArm[labels.Count];
        var index = 0;
        foreach (var group in labels)
        {
            var arm = regions[group.Key];
            arms[index++] = new SwitchArm(group.ToArray(), arm.Body, arm.Exit is not null);
            regions.Remove(group.Key);
        }
        owner.Body = new Sequence(owner.Body, new Selection(sw, arms));
        owner.Exit = join;
        return true;
    }

    private static void RenderFlow(StatementBuilder output, Flow flow, IrMethod ir, ModuleImports imports, bool isExport)
    {
        switch (flow)
        {
            case Operations(var block):
                RenderOperations(output, block, imports);
                if (block.Terminator is IrReturn && !BlockOpTerminates(block))
                    RenderTerminator(output, block.Terminator, ir.ReturnMarshal, isExport, false, null);
                break;
            case Sequence(var first, var next):
                RenderFlow(output, first, ir, imports, isExport);
                RenderFlow(output, next, ir, imports, isExport);
                break;
            case Choice(var test, var yes, var no):
                // Roslyn frequently branches to the else arm on false. Keep a
                // positive condition when both arms are present.
                var condition = Condition(test, yes is not null);
                if (yes is not null && no is not null &&
                    condition is UnaryExpression { Operator: Operator.LogicalNot } negated)
                    output.Add(new IfStatement(negated.Argument, Nested(no), Nested(yes)));
                else
                    output.Add(new IfStatement(condition, Nested(yes ?? no!), yes is null || no is null ? null : Nested(no)));
                break;
            case Forever(var body):
                output.Origin = null;
                output.Add(new WhileStatement(ExprBoolean(true), Nested(body)));
                break;
            case GuardedLoop(var id, var guards, var body):
                var checks = new StatementBuilder();
                Identifier? run = null;
                foreach (var guard in guards)
                {
                    RenderFlow(checks, guard.Evaluation, ir, imports, isExport);
                    var label = guard.Exit ? null : run ??= new Identifier("$run" + id);
                    checks.Add(new IfStatement(Condition(guard.Test, guard.OnTrue), Block(new BreakStatement(label)), null));
                }
                if (run is not null)
                {
                    var group = new LabeledStatement(run, Block([.. checks.Items]));
                    checks = new StatementBuilder();
                    checks.Add(group);
                }
                RenderFlow(checks, body, ir, imports, isExport);
                output.Origin = null;
                output.Add(new WhileStatement(ExprBoolean(true), Block([.. checks.Items])));
                break;
            case Loop(var header, var test, var onTrue, var body):
                var loop = new StatementBuilder();
                RenderFlow(loop, header, ir, imports, isExport);
                if (body is null)
                {
                    output.Origin = loop.Origin;
                    output.Add(new DoWhileStatement(Block([.. loop.Items]), Condition(test, onTrue)));
                }
                else
                {
                    loop.Add(new IfStatement(Condition(test, !onTrue), Block(new BreakStatement(null)), null));
                    RenderFlow(loop, body, ir, imports, isExport);
                    output.Origin = null;
                    output.Add(new WhileStatement(ExprBoolean(true), Block([.. loop.Items])));
                }
                break;
            case Selection(var sw, var arms):
                var cases = new List<SwitchCase>(sw.TargetBlockIds.Length + 1);
                foreach (var arm in arms)
                {
                    var writer = new StatementBuilder();
                    RenderFlow(writer, arm.Body, ir, imports, isExport);
                    if (arm.Break) writer.Add(new BreakStatement(null));
                    foreach (var index in arm.Labels)
                        cases.Add(new SwitchCase(index == sw.TargetBlockIds.Length ? null : Integer(index),
                            index == arm.Labels[^1] ? NodeList.From<Statement>(Block([.. writer.Items])) : NodeList.Empty<Statement>()));
                }
                output.Add(new SwitchStatement(Uint32Value(Slot(sw.ValueSlot)), NodeList.From(cases)));
                break;
        }

        BlockStatement Nested(Flow arm)
        {
            var writer = new StatementBuilder();
            RenderFlow(writer, arm, ir, imports, isExport);
            return Block([.. writer.Items]);
        }
    }

    private static Expression Condition(IrTerminator test, bool positive)
    {
        var value = test is IrBranchIf branch ? BranchCondition(branch) : BranchComparison((IrBranchCmp)test);
        if (positive) return value;
        return value is UnaryExpression { Operator: Operator.LogicalNot } negated
            ? negated.Argument : Unary(Operator.LogicalNot, value);
    }
}
