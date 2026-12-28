using SharpJs.Compiler.Metadata;
using Variance = System.Reflection.GenericParameterAttributes;

namespace SharpJs.Compiler.Reachability;

internal static partial class ReachabilityAnalyzer
{
    private sealed partial class State
    {
        private readonly Dictionary<string, TypeInfo> _constructedDelegates = new(StringComparer.Ordinal);
        private readonly SortedDictionary<string, TypeInfo> _testedTypes = new(StringComparer.Ordinal);

        /// <summary>闭包稳定后，将实际构造的委托与可达类型测试配对，按目标标签顺序生成运行时转换表。</summary>
        /// <remarks>变体方向取自泛型定义的参数属性，用户委托与框架委托遵循相同规则。</remarks>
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
                !TypeFacts.TryResolve(set, source.Owner, source, out var assembly, out var definition)) return false;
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
                // 逆变参数由目标调用方传给源委托，因此引用转换的方向与委托赋值方向相反。
                if (variance == Variance.Contravariant) (from, to) = (to, from);
                if (!ReferenceConversion(from, to)) return false;
            }
            return true;
        }

        private bool ReferenceConversion(TypeInfo from, TypeInfo to)
        {
            if (TypeFacts.IsValueType(set, from, _formatter) || TypeFacts.IsValueType(set, to, _formatter)) return false;
            if (TypeFacts.RuntimeTypeTag(to) == "System.Object") return true;
            if (TypeShapeInfo.IsSZArray(from, out var source) && TypeShapeInfo.IsSZArray(to, out var target))
                return ReferenceConversion(source, target);
            if (from.DefinitionName == to.DefinitionName && !from.Args.IsEmpty)
                return VariantConversion(from, to);
            if (from.Owner == null || !TypeFacts.TryResolve(set, from.Owner, from, out var assembly, out var handle)) return false;
            return TypeFacts.CollectAssignableTypeTags(set, assembly, handle, _formatter, from.Args)
                .Contains(TypeFacts.RuntimeTypeTag(to));
        }
    }
}
