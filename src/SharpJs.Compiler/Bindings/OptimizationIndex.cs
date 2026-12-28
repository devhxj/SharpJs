namespace SharpJs.Compiler.Bindings;

/// <summary>对已解析的目标查找候选和排除项。声明不持有当前编译的映像，内置索引可以跨编译复用。</summary>
/// <remarks>未限定目标的声明只适用于框架。先在所有适用范围内检查排除，再选择候选，
/// 防止一个范围里的开放模板重新放行另一个范围已排除的闭合实例。</remarks>
internal sealed class OptimizationIndex(OptimizationDeclarations rules)
{
    private static readonly Lazy<OptimizationIndex> Generated = new(() => new(WhiteList.CreateOptimizations()));
    internal static OptimizationIndex BuiltIns => Generated.Value;

    private readonly ScopedSignatureIndex<OptimizationCandidate> candidates = new(rules.Candidates);
    private readonly ScopedSignatureIndex<OptimizationExclusion> exclusions = new(rules.Exclusions);

    internal OptimizationExclusion? Exclusion(SignatureScope scope, string signature) => exclusions.Find(scope, signature);

    internal OptimizationCandidate? Find(SignatureScope scope, string signature) =>
        exclusions.Find(scope, signature) == null ? candidates.Find(scope, signature) : null;
}
