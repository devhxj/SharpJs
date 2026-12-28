namespace SharpJs.Compiler.Bindings;

/// <summary>构建期声明的可选表达式。自举调用须同时匹配生产者映像、方法和声明行。</summary>
internal sealed record OptimizationCandidate(string Signature, string? TargetAssembly, string Expression,
    string DifferentialCase, Guid ProducerId, int MethodToken) : IScopedSignature;

/// <summary>只排除匹配的可选改写。保留原因供内部清单显示。</summary>
internal sealed record OptimizationExclusion(string Signature, string? TargetAssembly, string? Note) : IScopedSignature;

/// <summary>生成器单独写出的优化数据。基础表、模块扫描和分析器均无需构造这些记录。</summary>
internal sealed class OptimizationDeclarations
{
    internal List<OptimizationCandidate> Candidates { get; } = [];
    internal List<OptimizationExclusion> Exclusions { get; } = [];
}
