using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Reachability;

internal static partial class ReachabilityAnalyzer
{
    internal sealed partial class State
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
                if (source.Owner == null || !TypeFacts.TryResolve(set, source.Owner, source, out var assembly, out var definition))
                    continue;
                var accepted = _testedTypes.Where(pair => tag != pair.Key &&
                    TypeVariance.Accepts(set, _formatter, assembly, definition, source.Args, pair.Value))
                    .Select(pair => pair.Key).ToArray();
                if (accepted.Length != 0) result.Add(tag, accepted);
            }
            return result;
        }

    }
}
