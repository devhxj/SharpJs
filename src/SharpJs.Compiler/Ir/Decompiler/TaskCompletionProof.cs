using ICSharpCode.Decompiler.IL;
using ICSharpCode.Decompiler.TypeSystem;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Metadata;
using State = SharpJs.Compiler.Bindings.TaskFlow.Block;

namespace SharpJs.Compiler.Ir;

/// <summary>在恢复的 ILFunction 上投影影响任务完成性的控制流。字典键为原方法的指令偏移，
/// 每个 ReadResult 必须与实际读取站点对应。局部以 ILVariable 身份区分，不读取 PDB 名称。</summary>
internal sealed class TaskCompletionProof(ILAstMethodResult original, RecoveredStateMachine? recovered,
    IReadOnlyDictionary<int, TaskEffect> effects, TaskFlow flow, IReadOnlyDictionary<int, TaskFlow.Call> calls)
{
    private readonly Dictionary<ILVariable, TaskValue> variables = [];
    private readonly Dictionary<Block, State> entries = [];
    private readonly Dictionary<BlockContainer, State> exits = [];
    private State current = null!;

    internal void Project(bool continuation)
    {
        var function = (recovered?.Body ?? original).Function;
        if (function == null) return;
        current = flow.Entry;
        foreach (var parameter in function.Variables)
        {
            if (parameter.Kind != VariableKind.Parameter || parameter.Index is not int index || index < 0) continue;
            flow.Parameter(index, Slot(parameter));
            if (continuation && index == 0) current.Complete(Slot(parameter));
        }
        Visit(function.Body);
    }

    private TaskValue Slot(ILVariable variable)
    {
        if (variables.TryGetValue(variable, out var slot)) return slot;
        // ref/out、捕获字段及可逃逸地址不能代表稳定局部。配置等待器按值传递，
        // CIL 在紧邻的 await 前为读取该值生成 ldloca。
        if (variable.AddressCount != 0 && variable.AddressInstructions.Any(a => a is not LdLoca { Parent: Await }))
            return default;
        return variables[variable] = flow.Temporary();
    }

    private int Offset(CallInstruction call)
    {
        if (recovered == null)
            return original.OriginalRanges.TryGetValue(call, out var range) ? range.Start : -1;
        foreach (var region in recovered.Regions)
            if (region.Method == recovered.MoveNext && region.Sites.TryGetValue(call, out var site)) return site.Offset;
        return -1;
    }

    private bool Bound(IMethod? method, TaskEffect effect) =>
        method != null && effects.Any(p => p.Value == effect && method.Equals(original.OriginalMembers.GetValueOrDefault(p.Key)));

    private TaskValue Visit(ILInstruction node)
    {
        switch (node)
        {
            case ILFunction:
                return default;
            case LdLoc read:
                return Slot(read.Variable);
            case LdLoca address:
                return Slot(address.Variable);
            case StLoc store:
                var value = Visit(store.Value);
                var target = Slot(store.Variable);
                current.Assign(target, value);
                return target;
            case AddressOf address:
                return Visit(address.Value);
            case Await step:
                var awaited = Visit(step.Value);
                if (Bound(step.GetAwaiterMethod, TaskEffect.GetAwaiter) && Bound(step.GetResultMethod, TaskEffect.GetResult))
                    current.Complete(awaited);
                return default;
            case CallInstruction call:
                return Call(call);
            case IfInstruction branch:
                return Conditional(branch);
            case BlockContainer container:
                return Container(container);
            case Block block:
                foreach (var instruction in block.Instructions) Visit(instruction);
                return Visit(block.FinalInstruction);
            case Branch jump:
                Transfer(jump, jump.TargetBlock, entries[jump.TargetBlock]);
                return default;
            case Leave leave:
                Visit(leave.Value);
                if (!leave.IsLeavingFunction) Transfer(leave, leave.TargetContainer, exits[leave.TargetContainer]);
                else current = new State();
                return default;
            case Throw thrown:
                Visit(thrown.Argument);
                current = new State();
                return default;
            case Rethrow:
                current = new State();
                return default;
            case SwitchInstruction selection:
                Visit(selection.Value);
                var dispatch = current;
                var join = new State();
                foreach (var section in selection.Sections)
                {
                    current = dispatch.Fork();
                    Visit(section.Body);
                    current.Connect(join);
                }
                current = join;
                return default;
            case TryCatch region:
                return Catch(region);
            case TryFinally cleanup:
                return Finally(cleanup);
            case NullCoalescingInstruction coalescing:
                var first = Visit(coalescing.ValueInst);
                var result = flow.Temporary();
                current.Assign(result, first);
                var skip = current.Fork();
                current = current.Fork();
                var next = Visit(coalescing.FallbackInst);
                current.Assign(result, next);
                current.Connect(skip);
                current = skip;
                return result;
            case NullableUnwrap unwrap:
                return Visit(unwrap.Argument);
            case NullableRewrap optional:
                // 可选访问可能跳过整个参数或实参内的赋值。
                var bypass = current.Fork();
                current = current.Fork();
                Visit(optional.Argument);
                current.Connect(bypass);
                current = bypass;
                return default;
            default:
                foreach (var child in node.Children) Visit(child);
                return default;
        }
    }

    private TaskValue Call(CallInstruction call)
    {
        int offset = Offset(call);
        var effect = effects.GetValueOrDefault(offset);
        var receiver = default(TaskValue);
        var edge = calls.GetValueOrDefault(offset);
        Dictionary<int, TaskValue>? arguments = edge == null ? null : [];
        int start = call.Method.IsStatic ? 0 : 1;
        for (int i = 0; i < call.Arguments.Count; i++)
        {
            var value = Visit(call.Arguments[i]);
            if (arguments != null && i >= start) arguments[i - start] = flow.Snapshot(current, value);
            if (i != 0) continue;
            receiver = effect == TaskEffect.Configure ? flow.Snapshot(current, value) : value;
        }
        if (edge != null) current = current.Invoke(edge, arguments!);
        if (effect == TaskEffect.ReadResult) flow.Read(current, receiver, offset);
        // runtime-async 将等待保留为单条框架调用。只在它正常返回的边上标记原任务，
        // 返回的值可能又是一个未完成的 Task，不能把完成事实传给它。
        if (effect == TaskEffect.Await) current.Complete(receiver);
        return effect switch
        {
            TaskEffect.Completed => TaskValue.Ready,
            TaskEffect.Configure => receiver,
            _ => default
        };
    }

    private TaskValue Conditional(IfInstruction branch)
    {
        var result = flow.Temporary();
        var join = new State();
        var yes = new State();
        var no = new State();
        Test(branch.Condition, yes, no);
        Arm(yes, branch.TrueInst);
        Arm(no, branch.FalseInst);
        current = join;
        return result;

        void Arm(State start, ILInstruction node)
        {
            current = start;
            var value = Visit(node);
            current.Assign(result, value);
            current.Connect(join);
        }
    }

    private void Test(ILInstruction condition, State yes, State no)
    {
        if (condition.MatchLogicNot(out var negated)) { Test(negated, no, yes); return; }
        if (condition.MatchLogicAnd(out var left, out var right))
        {
            var next = new State();
            Test(left, next, no);
            current = next;
            Test(right, yes, no);
            return;
        }
        if (condition.MatchLogicOr(out left, out right))
        {
            var next = new State();
            Test(left, yes, next);
            current = next;
            Test(right, yes, no);
            return;
        }
        if (condition is CallInstruction { Arguments: [var receiver] } call &&
            effects.GetValueOrDefault(Offset(call)) == TaskEffect.CompletedIfTrue)
        {
            var input = Visit(receiver);
            var success = current.Fork();
            success.Complete(input);
            success.Connect(yes);
        }
        else
        {
            Visit(condition);
            current.Connect(yes);
        }
        current.Connect(no);
    }

    private TaskValue Container(BlockContainer container)
    {
        var exit = exits[container] = new State();
        foreach (var block in container.Blocks) entries[block] = new State();
        current.Connect(entries[container.EntryPoint]);
        foreach (var block in container.Blocks)
        {
            current = entries[block];
            Visit(block);
            current.Connect(exit);
        }
        current = exit;
        return default;
    }

    private void Transfer(ILInstruction jump, ILInstruction target, State destination)
    {
        foreach (var cleanup in jump.Ancestors.OfType<TryFinally>())
            if (!target.Ancestors.Contains(cleanup)) ForgetWrites(cleanup.FinallyBlock);
        current.Connect(destination);
        current = new State();
    }

    // 异常可能发生在 try 的任意一个赋值之前或之后。只继承整个保护区未改写的入口事实。
    // 不从正常路径推断 catch 已经 await，异常也可能来自计算等待对象的过程。
    private void ForgetWrites(ILInstruction region)
    {
        foreach (var store in region.Descendants.OfType<StLoc>()) current.Assign(Slot(store.Variable), default);
    }

    private TaskValue Catch(TryCatch region)
    {
        var start = current;
        var join = new State();
        current = start.Fork();
        Visit(region.TryBlock);
        current.Connect(join);
        foreach (var handler in region.Handlers)
        {
            current = start.Fork();
            ForgetWrites(region);
            Visit(handler.Filter);
            Visit(handler.Body);
            current.Connect(join);
        }
        current = join;
        return default;
    }

    private TaskValue Finally(TryFinally cleanup)
    {
        var start = current;
        current = start.Fork();
        Visit(cleanup.TryBlock);
        var normal = current;
        // 清理体自身也可由异常路径进入。只把正常路径的事实带到后继，注销清理时可能改写的槽。
        current = start.Fork();
        ForgetWrites(cleanup.TryBlock);
        Visit(cleanup.FinallyBlock);
        current = normal;
        ForgetWrites(cleanup.FinallyBlock);
        return default;
    }

    /// <summary>只把直接作为回调构造的编译器 lambda 视为专属入口，不能给可任意调用的辅助方法授予完成事实。</summary>
    internal static IMethod? InlineCallback(ILInstruction value)
    {
        IField? cache = null;
        if (value is LdLoc load)
        {
            if (CachedCallback(load, out cache) is not { } creation) return null;
            value = creation;
        }
        else if (value is NullCoalescingInstruction
            {
                ValueInst: LdObj { Target: LdsFlda read },
                FallbackInst: StObj { Target: LdsFlda write } store
            } && read.Field.Equals(write.Field))
        {
            cache = read.Field;
            value = store.Value;
        }
        if (value is not NewObj { Arguments: [_, LdFtn pointer] }) return null;
        var method = pointer.Method;
        return CompilerGeneratedName.TryDecodeMethod(method.Name, out var generated) &&
            generated.Kind == CompilerGeneratedMethodKind.Lambda &&
            (cache == null || cache.DeclaringType.Equals(method.DeclaringType) &&
             CompilerGeneratedName.TryDecodeField(cache.Name, out var field) &&
             field.Kind == CompilerGeneratedFieldKind.Callback && field.Name == generated.Name) &&
            (method.HasAttribute(KnownAttribute.CompilerGenerated) ||
             method.DeclaringTypeDefinition?.HasAttribute(KnownAttribute.CompilerGenerated) == true) ? method : null;
    }

    // 无捕获 lambda 常被 Roslyn 缓存在静态字段中。ILSpy 在原始 MoveNext 中保留了
    // 栈合流，读取只能用于判空、回写同一缓存和当前参数。额外使用可能让委托收到未完成任务。
    private static NewObj? CachedCallback(LdLoc use, out IField? cache)
    {
        cache = null;
        if (use.Variable is not { Kind: VariableKind.StackSlot, AddressCount: 0, LoadCount: 3,
                StoreInstructions.Count: 2 } slot) return null;
        foreach (var instruction in slot.StoreInstructions)
        {
            if (instruction is not StLoc { Value: LdObj { Target: LdsFlda read }, Parent: Block block } load ||
                load.ChildIndex + 1 >= block.Instructions.Count ||
                block.Instructions[load.ChildIndex + 1] is not IfInstruction
                {
                    TrueInst: Block { Instructions: [StLoc { Value: NewObj creation } init,
                        StObj { Target: LdsFlda write, Value: LdLoc saved }] },
                    FalseInst: Nop
                } branch || init.Variable != slot || saved.Variable != slot || !read.Field.Equals(write.Field)) continue;
            var test = branch.Condition;
            bool negated = test.MatchLogicNot(out var inner);
            if ((negated ? inner : test) is not Comp { Left: LdLoc checkedValue, Right: LdNull } comparison ||
                comparison.Kind != (negated ? ComparisonKind.Inequality : ComparisonKind.Equality) ||
                checkedValue.Variable != slot || !use.Ancestors.Contains(block)) continue;
            cache = read.Field;
            return creation;
        }
        return null;
    }
}
