using SharpJs.Compiler.Ir.ILAst;

namespace SharpJs.Compiler.Ir;

internal static partial class MethodStructurer
{
    /// <summary>由 ILSpy 翻译器建立的词法区域，供目标变换和 JS 语句发射器共用。</summary>
    /// <remarks>
    /// 区域拥有控制转移，块保留原始操作。重写某个区域不能改变外层循环、标签或异常处理器的归属。
    /// </remarks>
    internal abstract record Flow;

    /// <summary>保留按顺序执行的语句。FallThrough 表示末尾的空返回可由自然退出代替。</summary>
    internal sealed record Operations(ILBlock Block) : Flow
    {
        public bool FallThrough { get; init; }
    }
    internal sealed record Sequence(Flow First, Flow Next) : Flow;
    internal sealed record Choice(Transfer Test, Flow? Yes, Flow? No) : Flow;
    internal sealed record ReturnValue(ILInstruction Value) : Flow;
    internal sealed record AssignValue(StLoc Store) : Flow;

    /// <summary>保留原始测试指令，内联替换操作数后发射器仍能读取最新的选择值。</summary>
    internal sealed record Selection(Transfer Test, SwitchArm[] Arms) : Flow
    {
        public bool IsString { get; init; }
        public bool IsWide { get; init; }
        public ILInstruction Selector => Test.Children[0];
    }
    /// <summary>用空标签表示 default，保留完整的 i4 取值范围作为合法分支键。</summary>
    internal sealed record SwitchArm(int?[] Labels, Flow Body, bool Break, string?[]? Text = null, long[]? Wide = null);

    internal sealed record Guard(Transfer Test, bool Positive);
    internal sealed record Forever(Flow Body) : Flow;
    internal sealed record DoWhile(Flow Body, Transfer Test) : Flow;
    internal sealed record While(Guard Condition, Flow Body) : Flow;
    internal sealed record For(StLoc Start, Guard Condition, StLoc Step, Flow Body) : Flow;
    /// <summary>一个绑定直接接收元素，多个绑定按数组解构。索引投影与普通元组共享解构语法。</summary>
    internal sealed record ForEach(ILVariable[] Bindings, ILInstruction Source, Flow Body) : Flow
    {
        internal bool Await { get; init; }
        /// <summary>固定长度向量的输入索引。entries 在过滤或 continue 前即已推进。</summary>
        internal bool Entries { get; init; }
    }
    internal sealed record LoopTransfer(bool Continue) : Flow;

    internal sealed record HandlerArm(IrExceptionRegion Clause, Flow Body, Flow? Filter = null);
    /// <summary>将处理器与清理区绑定到同一保护范围，保留 CLR 搜索和展开的先后关系。</summary>
    /// <remarks>Fault 只在异常展开时执行。Search 和 Register 由异常计划决定，变换必须保留。</remarks>
    internal sealed record Protected(Flow Body, HandlerArm[] Handlers, Flow? Cleanup) : Flow
    {
        public bool Register { get; init; }
        public bool Search { get; init; }
        public bool Fault { get; init; }
    }
    internal sealed record FilterResult(ILInstruction Value) : Flow;

    internal sealed record Label(string Name, Flow Body, bool Iteration = false) : Flow;
    internal sealed record Exit(string Name, bool Continue = false) : Flow;
    internal sealed record Dispatch(string Label, string State, Flow[] Arms) : Flow;
    internal sealed record Resume(string Label, string State, int Index) : Flow;
}
