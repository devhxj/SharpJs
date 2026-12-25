using SharpJs.Compiler.Ir.ILAst;

namespace SharpJs.Compiler.Ir;

/// <summary>连接 ILSpy 翻译入口与目标层的词法分析、结构恢复和语句变换。</summary>
/// <remarks>执行顺序和阶段记录由 FinishTranslation 维护。各次分析只持有当前方法的数据。</remarks>
internal static partial class MethodStructurer
{
    private static void Recount(StructuredMethodIr function) => new VariableAnalysis(function).Recount();

    private static void PlaceDeclarations(StructuredMethodIr function, Flow body) =>
        new DeclareVariables(function).Run(body);

    private static Flow HighLevelLoops(StructuredMethodIr function, Flow flow) => LoopRecovery.Run(function, flow);

    internal static Flow AnnotateEnumeratorIteration(StructuredMethodIr function, While loop) =>
        LoopRecovery.AnnotateEnumeratorIteration(function, loop);

    internal static bool IsDisposeCall(BoundOperation operation, out BoundCall call) =>
        CallTargetFacts.IsDisposeCall(operation, out call);

    private static Flow SimplifyStatements(StructuredMethodIr function, Flow flow) =>
        StatementTransform.Run(function, flow);

    private static Flow RemoveRedundantReturn(Flow flow) => ReturnTransform.RemoveRedundantReturn(flow);

    private static void ConsolidateCopies(StructuredMethodIr function) => CopyFacts.ConsolidateCopies(function);
}
