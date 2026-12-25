using System.Reflection.Metadata;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

/// <summary>
/// Recovers the original async/iterator method through the complete standard
/// ILSpy inspection pipeline, then applies a narrow post-recovery admission
/// check. A failed or unsupported candidate leaves the existing explicit
/// state-machine lowering in charge.
/// </summary>
internal sealed class StateMachineRecovery(AssemblySet set, ILAstSession execution)
{
    internal const string StageName = nameof(StateMachineRecovery);
    private ILAstSession? fallback;
    private readonly Dictionary<LoadedAssembly, ILAstPipeline> profiles = [];

    internal ILAstMethodResult? TryRecover(
        LoadedAssembly assembly,
        MethodDefinitionHandle method,
        StateMachineKind kind,
        CancellationToken cancellationToken = default)
    {
        var admission = StateMachineAdoption.Classify(assembly.Metadata, method);
        if (!admission.Accepted || admission.Kind != kind) return null;

        // 执行计划刻意保留状态机调用。恢复必须用完整检查计划重新读取入口，
        // 避免修改显式状态机回退时仍需使用的树。
        if (!profiles.TryGetValue(assembly, out var profile) &&
            execution.GetPipeline(assembly)?.ForInspection(assembly) is { } inspection)
            profiles[assembly] = profile = inspection;
        var result = profile != null
            ? profile.Read(method, cancellationToken: cancellationToken)
            : (fallback ??= new ILAstSession(set)).Read(assembly, method, cancellationToken: cancellationToken);
        if (result.Failure is not null || result.Function is null) return null;
        if (!MatchesRecoveredShape(result.Function, kind)) return null;

        return result with { CompletedStages = result.CompletedStages.Add(StageName) };
    }

    internal void Dispose() => fallback?.Dispose();

    private static bool MatchesRecoveredShape(ICSharpCode.Decompiler.IL.ILFunction function, StateMachineKind kind) =>
        function.IsAsync == (kind != StateMachineKind.Iterator) &&
        function.IsIterator == (kind != StateMachineKind.Async);
}
