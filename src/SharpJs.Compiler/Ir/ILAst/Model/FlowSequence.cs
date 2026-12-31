using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>沿顺序节点查找相邻语句。分支、循环和异常区域都终止查找。</summary>
internal static class FlowSequence
{
    internal static Flow First(Flow flow)
    {
        while (flow is Sequence sequence) flow = sequence.First;
        return flow;
    }

    internal static Flow Last(Flow flow)
    {
        while (flow is Sequence sequence) flow = sequence.Next;
        return flow;
    }

    /// <summary>只有自然落入后继的赋值才能由后继消费，不能跨过 throw 或 return。</summary>
    internal static StLoc? TrailingStore(Flow tail) => tail switch
    {
        AssignValue assignment => assignment.Store,
        Operations { Block: { Exit.End: FallThrough, Statements: [.., var store] } } => store,
        _ => null
    };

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
