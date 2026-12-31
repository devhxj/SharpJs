namespace SharpJs.Compiler.Bindings;

/// <summary>源码和 CIL 对同一方法分配独立的局部槽。0 表示无法追踪的值，临时完成值不需要槽。</summary>
internal readonly record struct TaskValue(int Slot = 0, bool Completed = false)
{
    internal static TaskValue Ready => new(Completed: true);
}

/// <summary>在每一条到达路径都成立的任务身份与完成事实。每个方法独立分配存储槽。</summary>
/// <remarks>按存储槽记录等价关系，避免把循环里同一调用点产生的多次任务误判成同一对象。
/// 赋值只切断被覆盖的槽，合流分别对完成性和等价关系求交，因此两支产生不同的已完成任务也安全。</remarks>
internal sealed class TaskFacts
{
    internal const string Reason = "Task.Result requires a proven completed task (blocking-over-async is not supported in JS runtimes).";
    private readonly HashSet<int> completed = [];
    private readonly HashSet<(int Slot, int Other)> aliases = [];

    internal TaskFacts Copy()
    {
        var copy = new TaskFacts();
        copy.completed.UnionWith(completed);
        copy.aliases.UnionWith(aliases);
        return copy;
    }

    internal bool Intersect(TaskFacts incoming)
    {
        int count = completed.Count + aliases.Count;
        completed.IntersectWith(incoming.completed);
        aliases.IntersectWith(incoming.aliases);
        return count != completed.Count + aliases.Count;
    }

    internal TaskValue Read(int slot) => new(slot, completed.Contains(slot));

    internal void Complete(int slot)
    {
        if (slot == 0 || !completed.Add(slot)) return;
        foreach (var pair in aliases)
            if (pair.Slot == slot) completed.Add(pair.Other);
    }

    internal void Assign(int slot, TaskValue value)
    {
        if (slot == 0 || slot == value.Slot) return;
        completed.Remove(slot);
        aliases.RemoveWhere(pair => pair.Slot == slot || pair.Other == slot);
        if (value.Completed) completed.Add(slot);
        if (value.Slot == 0) return;
        // 关系保持对称且传递。覆盖其中一个槽时，其余别名仍然互相等价。
        foreach (var pair in aliases.Where(pair => pair.Slot == value.Slot).ToArray())
            Connect(slot, pair.Other);
        Connect(slot, value.Slot);
    }

    private void Connect(int left, int right)
    {
        aliases.Add((left, right));
        aliases.Add((right, left));
    }
}

/// <summary>源码和 CIL 共用的完成性分析。方法内按存储身份跟踪别名，跨方法只传递实参的完成事实。</summary>
/// <remarks>入口和普通块一样对所有前驱求交。递归调用只能维持或削弱已有证明，
/// 无法枚举所有调用者的入口从空事实开始。调用不会把被调方法的局部赋值带回调用方。</remarks>
internal sealed class TaskFlow
{
    private int slots;
    private readonly Dictionary<int, TaskValue> parameters = [];
    private readonly List<Call> callers = [];
    private readonly Dictionary<int, Observation> observations = [];
    internal TaskValue Temporary() => new(++slots);
    internal Block Entry { get; } = new();
    internal bool Escapes { get; set; }

    internal void Parameter(int index, TaskValue slot) => parameters[index] = slot;

    // 当前参数的求值可能先于另一个参数对同一变量的赋值，调用点必须使用旧值。
    internal TaskValue Snapshot(Block block, TaskValue value)
    {
        if (value.Slot == 0) return value;
        var copy = Temporary();
        block.Assign(copy, value);
        return copy;
    }

    /// <summary>先按已解析的调用位置登记，再由恢复出的控制流绑定实参。遗漏的调用按未知入口处理。</summary>
    internal Call RegisterCall()
    {
        var call = new Call(this);
        callers.Add(call);
        return call;
    }

    internal sealed class Call(TaskFlow target)
    {
        internal bool Bound { get; set; }

        internal void Transfer(TaskFacts source, Dictionary<int, TaskValue> arguments, Queue<Block> work)
        {
            var facts = new TaskFacts();
            foreach (var pair in arguments)
                if (target.parameters.TryGetValue(pair.Key, out var parameter) &&
                    (pair.Value.Completed || source.Read(pair.Value.Slot).Completed))
                    facts.Complete(parameter.Slot);
            target.Entry.Merge(facts, work);
        }
    }

    internal sealed class Observation
    {
        // 同一条指令可能经多个展开路径到达。反例一旦出现，后续求值不能把它覆盖。
        internal bool? Proven { get; private set; }
        internal void Visit(bool completed) => Proven = completed && Proven != false;
    }

    internal void Read(Block block, TaskValue receiver, int site)
    {
        if (site < 0) return;
        if (!observations.TryGetValue(site, out var result)) observations.Add(site, result = new());
        block.Observe(receiver, result);
    }

    internal bool IsProven(int site) => observations.TryGetValue(site, out var result) && result.Proven == true;

    internal sealed class Block
    {
        private TaskFacts? input;
        private readonly List<Block> successors = [];
        private readonly List<(int Target, TaskValue Source, Observation? Read)> steps = [];
        private (Call Site, Dictionary<int, TaskValue> Arguments)? invocation;
        internal bool Reached => input != null;

        internal void Assign(TaskValue target, TaskValue source)
        {
            if (target.Slot != 0 && target.Slot != source.Slot) steps.Add((target.Slot, source, null));
        }

        internal void Complete(TaskValue value)
        {
            if (value.Slot != 0) steps.Add((0, value, null));
        }

        internal void Observe(TaskValue receiver, Observation result) => steps.Add((0, receiver, result));

        internal Block Invoke(Call call, Dictionary<int, TaskValue> arguments)
        {
            call.Bound = true;
            invocation = (call, arguments);
            return Fork();
        }

        internal void Connect(Block next) => successors.Add(next);

        internal Block Fork()
        {
            var successor = new Block();
            Connect(successor);
            return successor;
        }

        internal void Merge(TaskFacts facts, Queue<Block> work)
        {
            if (input == null) input = facts.Copy();
            else if (!input.Intersect(facts)) return;
            work.Enqueue(this);
        }

        internal void Visit(Queue<Block> work)
        {
            var facts = input!.Copy();
            foreach (var (target, value, site) in steps)
            {
                var source = value.Slot == 0 ? value : facts.Read(value.Slot);
                if (site != null) site.Visit(source.Completed);
                else if (target == 0) facts.Complete(source.Slot);
                else facts.Assign(target, source);
            }
            if (invocation is { } call) call.Site.Transfer(facts, call.Arguments, work);
            foreach (var next in successors) next.Merge(facts, work);
        }
    }

    internal static void Solve(IEnumerable<TaskFlow> methods)
    {
        var work = new Queue<Block>();
        foreach (var method in methods)
            if (method.Escapes || method.callers.Count == 0 || method.callers.Any(call => !call.Bound))
                method.Entry.Merge(new TaskFacts(), work);
        while (work.Count != 0) work.Dequeue().Visit(work);
        // 没有外部边的递归分量不能凭环本身证明参数已完成，方法内部的守卫仍然有效。
        foreach (var method in methods)
            if (!method.Entry.Reached) method.Entry.Merge(new TaskFacts(), work);
        while (work.Count != 0) work.Dequeue().Visit(work);
    }
}
