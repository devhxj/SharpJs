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
}
