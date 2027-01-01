using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>沿顺序节点查找相邻语句。分支、循环和异常区域都终止查找。</summary>
internal static class FlowSequence
{
    /// <summary>按词法顺序展开顺序节点。分支、循环、处理器等区域整体交给调用方，不能进入其内部。</summary>
    internal static IEnumerable<Flow> Parts(Flow flow)
    {
        Stack<Flow> remaining = new();
        remaining.Push(flow);
        while (remaining.TryPop(out var part))
        {
            if (part is Sequence(var first, var next))
            {
                remaining.Push(next);
                remaining.Push(first);
            }
            else yield return part;
        }
    }

    internal static Flow First(Flow flow)
    {
        while (flow is Sequence sequence) flow = sequence.First;
        return flow;
    }

    /// <summary>非循环标签只提供向外 break 的出口，不会绕过块的第一条指令。</summary>
    internal static Flow Entry(Flow flow)
    {
        var first = First(flow);
        while (first is Label { Iteration: false } label) first = First(label.Body);
        return first;
    }

    internal static Flow Last(Flow flow)
    {
        while (flow is Sequence sequence) flow = sequence.Next;
        return flow;
    }

    /// <summary>仅当一臂直接返回且另一臂为空时，后继语句才能沿用测试后的事实和唯一分支的极性。</summary>
    internal static bool? ContinuingBranch(Choice choice) => choice switch
    {
        { Yes: null, No: ReturnValue or Operations { Block.Exit.End: MethodReturn } } => true,
        { No: null, Yes: ReturnValue or Operations { Block.Exit.End: MethodReturn } } => false,
        _ => null
    };

    /// <summary>两个分支各自写入同一引用槽，且已用尽全部写点。初始化器的字段写入不改变该槽的引用。</summary>
    internal static ILVariable? JoinedReference(Flow flow)
    {
        if (Last(flow) is not Choice { Yes: { } yes, No: { } no } ||
            Assigned(yes) is not { Kind: VariableKind.Merge, StackType: StackType.Object,
                AddressCount: 0, StoreCount: 2 } slot || Assigned(no) != slot) return null;
        return slot;

        // 嵌套的对象初始化器会先固定外层引用，再通过一个独立分支计算字段值。只在顺序层
        // 找写点，绝不把内层 if 的某一臂、异常处理器或循环内写点当成外层必经的赋值。
        static ILVariable? Assigned(Flow arm) => arm switch
        {
            Sequence(var before, var after) => Assigned(after) ?? Assigned(before),
            AssignValue assignment => assignment.Store.Variable,
            Operations { Block: { Exit.End: FallThrough or Predicate or Comparison } block } =>
                block.Statements.FindLast(static store => store.Variable?.Kind == VariableKind.Merge)?.Variable,
            _ => null
        };
    }

    /// <summary>只有自然落入后继的赋值才能由后继消费，不能跨过 throw 或 return。</summary>
    internal static StLoc? TrailingStore(Flow tail) => tail switch
    {
        AssignValue assignment => assignment.Store,
        Operations { Block: { Exit.End: FallThrough, Statements: [.., var store] } } => store,
        _ => null
    };

    /// <summary>只接受不带前置语句的返回值。顺序节点中的空测试块已由其后继接管。</summary>
    internal static ILInstruction? Returned(Flow flow) => flow switch
    {
        Operations { Block: { Statements.Count: 0, Exit: { End: MethodReturn, Children: [var value] } } } => value,
        ReturnValue result => result.Value,
        Sequence(Operations { Block: { Statements.Count: 0, Exit.End: not MethodReturn } }, var tail) => Returned(tail),
        _ => null
    };

    /// <summary>两臂必须直接返回或各自只写同一个非取址槽。选择器拒绝合并时不改变写入次数。</summary>
    internal static Flow? JoinValues(Transfer test, Flow yes, Flow no,
        Func<Transfer, ILInstruction, ILInstruction, ILInstruction?> select)
    {
        if (Returned(yes) is { } a && Returned(no) is { } b)
            return select(test, a, b) is { } result ? new ReturnValue(result) : null;
        if (Assigned(yes) is not { Variable: { AddressCount: 0, Kind: VariableKind.Merge or VariableKind.Local } slot } left ||
            Assigned(no) is not { } right || right.Variable != slot ||
            select(test, left.Value, right.Value) is not { } value) return null;
        slot.StoreCount--;
        return new AssignValue(new StLoc(slot, value, test.Origin));

        static StLoc? Assigned(Flow flow) => flow switch
        {
            Operations { Block: { Statements: [var store], Exit.End: FallThrough } } => store,
            // 合流槽只为传递条件值而存在。保留多次更新局部变量的分支，避免嵌套赋值。
            Sequence(Operations { Block: { Statements: [], Exit.End: Predicate or Comparison } },
                AssignValue { Store.Variable.Kind: VariableKind.Merge } nested) => nested.Store,
            AssignValue a => a.Store,
            _ => null
        };
    }

    /// <summary>找出各分支的末尾赋值。只有这些写入共同产生后继的唯一读值时才能改写。</summary>
    /// <remarks>直接返回或抛出的 switch 分支不经过后继。内联 return 还要用索引替换完整分支，
    /// 因此只接受直接位于各 case 末尾的赋值。重定向存储则可以递归进入独立的分支。</remarks>
    internal static List<(int Index, StLoc Store)>? ResultStores(Flow branch, ILVariable variable, bool directArms = false)
    {
        if (variable is not { Kind: VariableKind.Local or VariableKind.Merge, LoadCount: 1, AddressCount: 0 })
            return null;
        List<(int, StLoc)> stores = [];
        return Collect(branch) && stores.Count > 0 && stores.Count == variable.StoreCount ? stores : null;

        bool Collect(Flow tail)
        {
            if (tail is Choice { Yes: { } yes, No: { } no })
                return Add(yes, 0) && Add(no, 1);
            if (tail is not Selection selection || !selection.Arms.Any(a => a.Labels is [null])) return false;
            for (int i = 0; i < selection.Arms.Length; i++)
            {
                var arm = selection.Arms[i];
                if (arm.Break && !Add(arm.Body, i)) return false;
            }
            return true;
        }

        bool Add(Flow body, int index)
        {
            var last = Last(body);
            if (!directArms && last is Selection or Choice) return Collect(last);
            var store = TrailingStore(last);
            if (store?.Variable != variable) return false;
            stores.Add((index, store));
            return true;
        }
    }
}
