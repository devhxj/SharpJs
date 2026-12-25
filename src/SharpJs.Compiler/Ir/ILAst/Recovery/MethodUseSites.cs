using System.Collections.Immutable;
using System.Reflection.Metadata;
using ICSharpCode.Decompiler.IL.Transforms;
using ICSharpCode.Decompiler.Metadata;
using ICSharpCode.Decompiler.TypeSystem;
using IL = ICSharpCode.Decompiler.IL;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>记录 ILSpy 恢复的声明范围、委托用途、调用目标和捕获证据。</summary>
/// <remarks>未命中的候选保留默认值。最终能否嵌套或移除闭包帧由 LocalFunctions.Build 验证。</remarks>
internal sealed class LocalFunctionUseSiteProof
{
    public bool TreeVerified { get; init; }
    public bool IsLocalFunctionKind { get; init; }
    public bool DeclarationScopeIsOwnerRoot { get; init; }
    public bool RecognizedByIlSpy { get; init; }
    public bool DelegateUsed { get; init; }
    public bool CapturesReadOnly { get; init; }
    public bool Recursive { get; init; }
    public int CapturedVariableCount { get; init; }
    public ImmutableArray<string> CapturedVariables { get; init; } = [];
    public HashSet<MethodDefinitionHandle> Calls { get; init; } = [];
}

/// <summary>按外层方法读取一次检查树，沿用 ILSpy 的局部函数、委托和显示类分析结果。</summary>
internal static class LocalFunctionUseSites
{
    internal static Dictionary<MethodDefinitionHandle, LocalFunctionUseSiteProof>? Prove(
        IReadOnlyList<LocalFunctions.Candidate> candidates, ILAstSession? session)
    {
        if (session is null) return null;
        var proofs = new Dictionary<MethodDefinitionHandle, LocalFunctionUseSiteProof>();
        foreach (var group in candidates.GroupBy<LocalFunctions.Candidate, IrMethod>(static candidate => candidate.Owner, ReferenceEqualityComparer.Instance))
        {
            var owner = group.Key;
            if (owner.Assembly is not { } assembly) continue;
            var result = session.Read(assembly, owner.MethodHandle);
            if (result.Failure is not null || result.Function is not { } root) continue;
            var module = session.GetPipeline(assembly)?.TypeSystem.MainModule.MetadataFile;
            var functions = CollectLocalFunctions(root);
            var delegates = DelegateTargets(root);
            foreach (var candidate in group)
            {
                var handle = candidate.Method.MethodHandle;
                proofs[handle] = functions.TryGetValue(handle, out var local)
                    ? InspectCandidate(module, root, local, handle, delegates.Contains(handle))
                    : new LocalFunctionUseSiteProof();
            }
        }
        return proofs;
    }

    private static Dictionary<MethodDefinitionHandle, IL.ILFunction> CollectLocalFunctions(IL.ILFunction root)
    {
        var functions = new Dictionary<MethodDefinitionHandle, IL.ILFunction>();
        var seen = new HashSet<IL.ILFunction>(ReferenceEqualityComparer.Instance);
        Visit(root);
        return functions;

        // 函数可能同时出现在 LocalFunctions 和指令子树中。保持声明列表优先和首次命中顺序。
        void Visit(IL.ILFunction function)
        {
            foreach (var local in function.LocalFunctions) Collect(local);
            foreach (var nested in function.Descendants.OfType<IL.ILFunction>()) Collect(nested);
        }

        void Collect(IL.ILFunction nested)
        {
            if (!seen.Add(nested)) return;
            if (nested.Kind == IL.ILFunctionKind.LocalFunction && HandleOf(nested.Method) is { } handle)
                functions.TryAdd(handle, nested);
            Visit(nested);
        }
    }

    private static LocalFunctionUseSiteProof InspectCandidate(MetadataFile? module, IL.ILFunction root,
        IL.ILFunction local, MethodDefinitionHandle handle, bool delegateUsed)
    {
        var scopeIsOwner = false;
        if (local.DeclarationScope is { } scope)
            scopeIsOwner = ReferenceEquals(EnclosingFunction(scope), root);

        var recognized = module is not null && LocalFunctionDecompiler.IsLocalFunctionMethod(module, handle);
        var mutable = new HashSet<IL.ILVariable>(ReferenceEqualityComparer.Instance);
        var calls = new HashSet<MethodDefinitionHandle>();
        foreach (var node in local.Descendants)
        {
            switch (node)
            {
                case IL.StLoc store: mutable.Add(store.Variable); break;
                case IL.LdLoca address: mutable.Add(address.Variable); break;
                case IL.Call or IL.CallVirt:
                    if (HandleOf(((IL.CallInstruction)node).Method) is { } callHandle) calls.Add(callHandle);
                    break;
            }
        }

        // 取址允许被调方写回。遇到首个可能变化的捕获就停止，保留原有的证据前缀。
        var capturesReadOnly = true;
        var capturedNames = new List<string>();
        foreach (var captured in local.CapturedVariables)
        {
            capturedNames.Add(captured.Name ?? string.Empty);
            if (!mutable.Contains(captured)) continue;
            capturesReadOnly = false;
            break;
        }

        return new LocalFunctionUseSiteProof
        {
            TreeVerified = scopeIsOwner && (recognized || local.Method is not null),
            IsLocalFunctionKind = local.Kind == IL.ILFunctionKind.LocalFunction,
            DeclarationScopeIsOwnerRoot = scopeIsOwner,
            RecognizedByIlSpy = recognized,
            DelegateUsed = local.DelegateType is not null || delegateUsed,
            CapturesReadOnly = capturesReadOnly,
            Recursive = calls.Contains(handle),
            CapturedVariableCount = capturedNames.Count,
            CapturedVariables = [.. capturedNames],
            Calls = calls,
        };
    }

    private static HashSet<MethodDefinitionHandle> DelegateTargets(IL.ILFunction root)
    {
        var targets = new HashSet<MethodDefinitionHandle>();
        foreach (var node in root.Descendants)
        {
            var method = node switch
            {
                IL.LdFtn ftn => ftn.Method,
                IL.LdVirtDelegate vdel => vdel.Method,
                IL.NewObj { Arguments.Count: 2 } obj when obj.Arguments[1] is IL.LdFtn pointer => pointer.Method,
                _ => null
            };
            if (HandleOf(method) is { } handle) targets.Add(handle);
        }
        return targets;
    }

    private static IL.ILFunction? EnclosingFunction(IL.ILInstruction node)
    {
        for (var parent = node.Parent; parent is not null; parent = parent.Parent)
            if (parent is IL.ILFunction function) return function;
        return null;
    }

    private static MethodDefinitionHandle? HandleOf(IMethod? method) =>
        method is not null && !method.MetadataToken.IsNil && method.MetadataToken.Kind == HandleKind.MethodDefinition
            ? (MethodDefinitionHandle)method.MetadataToken : null;
}
