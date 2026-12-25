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
    internal const string StageName = "StateMachineRecovery";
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

        var types = execution.GetPipeline(assembly)?.TypeSystem;
        ILAstMethodResult result;
        if (types != null && types.MainModule.MetadataFile.Metadata.GetGuid(
            types.MainModule.MetadataFile.Metadata.GetModuleDefinition().Mvid) ==
            assembly.Metadata.GetGuid(assembly.Metadata.GetModuleDefinition().Mvid))
        {
            if (!profiles.TryGetValue(assembly, out var profile))
                profiles[assembly] = profile = new ILAstPipeline(types, types.MainModule, null, execution: false);
            result = profile.Read(method, cancellationToken: cancellationToken);
        }
        else result = (fallback ??= new ILAstSession(set)).Read(assembly, method, cancellationToken: cancellationToken);
        if (result.Failure is not null || result.Function is null) return null;
        if (!MatchesRecoveredShape(result.Function, kind)) return null;

        return result with
        {
            CompletedStages = result.CompletedStages.Add(StageName),
            Warnings = [.. result.Warnings],
            Failure = null,
        };
    }

    internal void Dispose() => fallback?.Dispose();

    private static bool MatchesRecoveredShape(ICSharpCode.Decompiler.IL.ILFunction function, StateMachineKind kind) =>
        function.IsAsync == (kind != StateMachineKind.Iterator) &&
        function.IsIterator == (kind != StateMachineKind.Async);

}
