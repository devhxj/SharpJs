using System.Reflection;
using SharpJs.Compiler.Emit;

namespace SharpJs.Compiler.Ir.ILAst;

// Accessibility, method identity and every use site must agree. Raw stack-slot
// verification lives in LocalFunctionVerification.cs; this file only discovers
// candidate local functions and their lexical owner from metadata.
internal sealed partial class LocalFunctions
{
    public Dictionary<IrMethod, List<IrMethod>> Children { get; } = new(ReferenceEqualityComparer.Instance);
    public Dictionary<string, string> Names { get; } = new(StringComparer.Ordinal);

    public Dictionary<IrMethod, Projection> Projections { get; } = new(ReferenceEqualityComparer.Instance);
    public HashSet<IrMethod> Forwarders { get; } = new(ReferenceEqualityComparer.Instance);

    internal sealed record Candidate(IrMethod Method, IrMethod Owner, string RawName, string Name, string OwnerName);

    public static LocalFunctions Analyze(List<(IrMethod Ir, bool IsExport)> methods, IrMethod? initializer,
        IReadOnlySet<string>? required, Func<string, bool> reserved, Func<ILAstSession> inspection)
    {
        var result = new LocalFunctions();
        var candidates = Discover(methods, initializer, required, reserved);
        // Reuse the inspection pipeline's real LocalFunctionDecompiler,
        // DelegateConstruction and TransformDisplayClassUsage results. The
        // inspection session is owned by the caller; execution semantics
        // continue to use the verified CFG.
        var proofs = candidates.Count > 0 ? LocalFunctionUseSites.Prove(candidates, inspection()) : null;
        Build(result, methods, initializer, required, candidates, proofs);
        return result;
    }

    private static List<Candidate> Discover(List<(IrMethod Ir, bool IsExport)> methods, IrMethod? initializer,
        IReadOnlySet<string>? required, Func<string, bool> reserved)
    {
        var candidates = new List<Candidate>();
        foreach (var (candidate, export) in methods)
        {
            if (export || candidate.IsInstance || candidate.GenericParameterCount != 0 ||
                candidate.Assembly is not { } assembly || required?.Contains(candidate.JsName) == true) continue;
            var metadata = assembly.Metadata;
            var definition = metadata.GetMethodDefinition(candidate.MethodHandle);
            var raw = metadata.GetString(definition.Name);
            var marker = raw.IndexOf(">g__", StringComparison.Ordinal);
            int end = raw.LastIndexOf('|');
            if (!raw.StartsWith('<') || marker < 2 || end <= marker + 4 ||
                !definition.GetCustomAttributes().Any(a => assembly.AttributeTypeName(metadata.GetCustomAttribute(a).Constructor) ==
                    "System.Runtime.CompilerServices.CompilerGeneratedAttribute") ||
                (definition.Attributes & MethodAttributes.MemberAccessMask) is not (MethodAttributes.Private or MethodAttributes.Assembly)) continue;
            var name = raw[(marker + 4)..end];
            if (!JsIdentifier.CanBindImport(name) || JsIdentifier.IsEmitterName(name) ||
                reserved(name)) continue;

            var ownerName = raw[1..marker];
            var declaringType = definition.GetDeclaringType();
            IrMethod? owner = null;
            int owners = 0;
            foreach (var (caller, _) in methods)
            {
                if (caller.IsInstance || caller.GenericParameterCount != 0 ||
                    caller.Assembly != assembly || caller == candidate || caller == initializer) continue;
                var callerDefinition = metadata.GetMethodDefinition(caller.MethodHandle);
                if (callerDefinition.GetDeclaringType() != declaringType ||
                    metadata.GetString(callerDefinition.Name) != ownerName) continue;
                owner = caller;
                owners++;
            }
            if (owner is null || owners != 1 || owner.Parameters.Any(p => p.Name == name) ||
                candidates.Any(c => c.Owner == owner && c.Name == name)) continue;
            candidates.Add(new Candidate(candidate, owner, raw, name, ownerName));
        }
        return candidates;
    }
}
