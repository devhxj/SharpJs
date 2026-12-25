using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;
using Variance = System.Reflection.GenericParameterAttributes;

namespace SharpJs.Compiler.Reachability;

public static partial class ReachabilityAnalyzer
{
    private sealed partial class State
    {
        private readonly Dictionary<string, TypeInfo> _constructedDelegates = new(StringComparer.Ordinal);
        private readonly SortedDictionary<string, TypeInfo> _testedTypes = new(StringComparer.Ordinal);

        // Only materialize conversions used by a reachable cast or type test.
        // Variance belongs to the generic definition, including user delegates.
        private Dictionary<string, string[]> DelegateConversions()
        {
            var result = new Dictionary<string, string[]>(StringComparer.Ordinal);
            foreach (var (tag, source) in _constructedDelegates)
            {
                var accepted = _testedTypes.Where(pair => tag != pair.Key &&
                    source.DefinitionName == pair.Value.DefinitionName && VariantConversion(source, pair.Value))
                    .Select(pair => pair.Key).ToArray();
                if (accepted.Length != 0) result.Add(tag, accepted);
            }
            return result;
        }

        private bool VariantConversion(TypeInfo source, TypeInfo target)
        {
            if (source.Owner == null || source.Args.Length != target.Args.Length ||
                !TypePlan.TryResolve(set, source.Owner, source, out var assembly, out var definition)) return false;
            var metadata = assembly.Metadata;
            var parameters = metadata.GetTypeDefinition(definition).GetGenericParameters();
            if (parameters.Count != source.Args.Length) return false;
            for (int i = 0; i < parameters.Count; i++)
            {
                var from = source.Args[i];
                var to = target.Args[i];
                if (from.Display == to.Display) continue;
                var variance = metadata.GetGenericParameter(parameters[i]).Attributes & Variance.VarianceMask;
                if (variance == Variance.None) return false;
                if (variance == Variance.Contravariant) (from, to) = (to, from);
                if (!ReferenceConversion(from, to)) return false;
            }
            return true;
        }

        private bool ReferenceConversion(TypeInfo from, TypeInfo to)
        {
            if (TypePlan.IsValueType(set, from, _formatter) || TypePlan.IsValueType(set, to, _formatter)) return false;
            if (TypePlan.RuntimeTypeTag(to) == "System.Object") return true;
            if (from.Display.EndsWith("[]", StringComparison.Ordinal) && to.Display.EndsWith("[]", StringComparison.Ordinal))
                return ReferenceConversion(from.Args[0], to.Args[0]);
            if (from.DefinitionName == to.DefinitionName && !from.Args.IsEmpty)
                return VariantConversion(from, to);
            if (from.Owner == null || !TypePlan.TryResolve(set, from.Owner, from, out var assembly, out var handle)) return false;
            return TypePlan.CollectAssignableTypeTags(set, assembly, handle, _formatter, from.Args)
                .Contains(TypePlan.RuntimeTypeTag(to));
        }
    }
}
