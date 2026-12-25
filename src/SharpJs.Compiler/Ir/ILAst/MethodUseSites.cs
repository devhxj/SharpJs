using System.Collections.Immutable;
using System.Reflection.Metadata;
using ICSharpCode.Decompiler.IL.Transforms;
using ICSharpCode.Decompiler.Metadata;
using ICSharpCode.Decompiler.TypeSystem;
using SharpJs.Compiler.Metadata;
using IL = ICSharpCode.Decompiler.IL;

namespace SharpJs.Compiler.Ir.ILAst;

internal sealed class CapturedValue(string name, Metadata.SourcePosition? origin, StackType type = StackType.Int32) : ILInstruction(type, origin)
{
    public string Name { get; } = name;
    public override InstructionFlags DirectFlags => InstructionFlags.MayReadLocals;
}

// Evidence extracted from the real ILSpy inspection tree. The tree has already
// run LocalFunctionDecompiler, DelegateConstruction and TransformDisplayClassUsage,
// so Kind, DeclarationScope, CapturedVariables and delegate-shaped nodes are the
// upstream analysis results rather than guesses from raw stack slots.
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
            var functions = new List<IL.ILFunction>();
            CollectLocalFunctions(root, functions);
            foreach (var candidate in group)
                proofs[candidate.Method.MethodHandle] = InspectCandidate(module, root, candidate, functions);
        }
        return proofs;
    }

    private static void CollectLocalFunctions(IL.ILFunction root, List<IL.ILFunction> functions)
    {
        var seen = new HashSet<IL.ILFunction>(ReferenceEqualityComparer.Instance);
        void Visit(IL.ILFunction function)
        {
            foreach (var local in function.LocalFunctions)
            {
                if (!seen.Add(local)) continue;
                functions.Add(local);
                Visit(local);
            }
            foreach (var nested in function.Descendants.OfType<IL.ILFunction>())
            {
                if (!seen.Add(nested)) continue;
                if (nested.Kind == IL.ILFunctionKind.LocalFunction) functions.Add(nested);
                Visit(nested);
            }
        }
        Visit(root);
    }

    private static LocalFunctionUseSiteProof InspectCandidate(MetadataFile? module, IL.ILFunction root,
        LocalFunctions.Candidate candidate, List<IL.ILFunction> functions)
    {
        var handle = candidate.Method.MethodHandle;
        var local = functions.FirstOrDefault(function =>
            function.Kind == IL.ILFunctionKind.LocalFunction && Matches(function.Method, handle, candidate.Name));
        if (local is null) return new LocalFunctionUseSiteProof();

        var scopeIsOwner = false;
        if (local.DeclarationScope is { } scope)
            scopeIsOwner = ReferenceEquals(EnclosingFunction(scope), root);

        var recognized = module is not null && LocalFunctionDecompiler.IsLocalFunctionMethod(module, handle);
        var delegateUsed = local.DelegateType is not null || HasDelegateUse(root, handle, candidate.Name);
        var capturesReadOnly = true;
        var capturedNames = new List<string>();
        foreach (var captured in local.CapturedVariables)
        {
            capturedNames.Add(captured.Name ?? string.Empty);
            foreach (var node in local.Descendants)
            {
                if (node is IL.StLoc store && ReferenceEquals(store.Variable, captured) ||
                    node is IL.LdLoca address && ReferenceEquals(address.Variable, captured))
                {
                    capturesReadOnly = false;
                    break;
                }
            }
            if (!capturesReadOnly) break;
        }

        var calls = new HashSet<MethodDefinitionHandle>();
        foreach (var node in local.Descendants)
        {
            if (node is IL.Call or IL.CallVirt)
            {
                var method = ((IL.CallInstruction)node).Method;
                if (HandleOf(method) is { } callHandle) calls.Add(callHandle);
            }
        }

        return new LocalFunctionUseSiteProof
        {
            TreeVerified = local.Kind == IL.ILFunctionKind.LocalFunction && scopeIsOwner &&
                (recognized || local.Method is not null),
            IsLocalFunctionKind = local.Kind == IL.ILFunctionKind.LocalFunction,
            DeclarationScopeIsOwnerRoot = scopeIsOwner,
            RecognizedByIlSpy = recognized,
            DelegateUsed = delegateUsed,
            CapturesReadOnly = capturesReadOnly,
            Recursive = calls.Contains(handle),
            CapturedVariableCount = capturedNames.Count,
            CapturedVariables = [.. capturedNames],
            Calls = calls,
        };
    }

    private static bool HasDelegateUse(IL.ILFunction root, MethodDefinitionHandle target, string name)
    {
        foreach (var node in root.Descendants)
        {
            switch (node)
            {
                case IL.LdFtn ftn when Matches(ftn.Method, target, name):
                case IL.LdVirtDelegate vdel when Matches(vdel.Method, target, name):
                    return true;
                case IL.NewObj { Arguments.Count: 2 } obj when obj.Arguments[1] is IL.LdFtn ftn2 &&
                    Matches(ftn2.Method, target, name):
                    return true;
            }
        }
        return false;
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

    private static bool Matches(IMethod? method, MethodDefinitionHandle target, string name)
    {
        if (method is null) return false;
        return HandleOf(method) == target;
    }
}
