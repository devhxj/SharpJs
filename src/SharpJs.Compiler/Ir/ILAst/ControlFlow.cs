using SharpJs.Compiler.Ir.ILAst;

namespace SharpJs.Compiler.Ir;

internal static partial class MethodStructurer
{
    // Lexical JS constructs. Block ownership and loop identities come from ILSpy.
    internal abstract record Flow;
    internal sealed record Operations(ILBlock Block) : Flow
    {
        public bool FallThrough { get; init; }
    }
    internal sealed record Sequence(Flow First, Flow Next) : Flow;
    internal sealed record Choice(Transfer Test, Flow? Yes, Flow? No) : Flow;
    internal sealed record DoWhile(Flow Body, Transfer Test) : Flow;
    internal sealed record Guard(Transfer Test, bool Positive);
    internal sealed record Forever(Flow Body) : Flow;
    // Keep the transfer so later inlining into the selector is visible here.
    // A null label is default. Every i4 value is available as a case label.
    internal sealed record Selection(Transfer Test, SwitchArm[] Arms) : Flow
    {
        public bool IsString { get; init; }
        public bool IsWide { get; init; }
        public ILInstruction Selector => Test.Children[0];
    }
    internal sealed record SwitchArm(int?[] Labels, Flow Body, bool Break, string?[]? Text = null, long[]? Wide = null);

    internal sealed record ReturnValue(ILInstruction Value) : Flow;
    internal sealed record AssignValue(StLoc Store) : Flow;
    internal sealed record While(Guard Condition, Flow Body) : Flow;
    internal sealed record For(StLoc Start, Guard Condition, StLoc Step, Flow Body) : Flow;
    internal sealed record ForEach(ILVariable Item, LdLoc Array, Flow Body) : Flow;
    internal sealed record LoopTransfer(bool Continue) : Flow;
    internal sealed record HandlerArm(IrExceptionRegion Clause, Flow Body, Flow? Filter = null);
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
