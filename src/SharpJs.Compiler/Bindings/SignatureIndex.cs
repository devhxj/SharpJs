using System.Runtime.CompilerServices;

namespace SharpJs.Compiler.Bindings;

/// <summary>在一个已选定的程序集范围内匹配规范签名。基础声明、候选和排除项各自持有独立的索引。</summary>
/// <remarks>调用方先解决同键冲突。开放签名按具体程度、变量数和完整签名字典序裁决。
/// 基础表可指定必须先于精确实现检查的开放禁项。</remarks>
internal sealed class SignatureIndex<T> where T : class
{
    private static readonly ConditionalWeakTable<string, SignatureTemplate?> Templates = new();
    private readonly Dictionary<string, T> exact;
    private readonly Dictionary<SignatureBucketKey, List<(SignatureTemplate Template, T Entry)>> open = [];
    private readonly Dictionary<SignatureBucketKey, List<(SignatureTemplate Template, T Entry)>> priority = [];
#if !NETSTANDARD2_0
    private readonly HashSet<string> methodNames = new(StringComparer.Ordinal);
    // 同一 MemberRef 在闭包和验证中反复出现。只在本索引内缓存匹配，弱键随调用点释放。
    private readonly ConditionalWeakTable<string, T?> matches = new();
#endif

    internal static SignatureTemplate? Declaration(string key) =>
        Templates.GetValue(key, static signature =>
            SignatureTemplate.TryParse(signature, true, out var parsed) ? parsed : null);

    internal SignatureIndex(Dictionary<string, T> entries, Func<T, string> signature, Func<T, bool>? prioritize = null)
    {
        exact = entries;
        foreach (var pair in entries)
        {
            if (Declaration(pair.Key) is not { IsOpen: true } template) continue;
#if !NETSTANDARD2_0
            methodNames.Add(template.MethodName);
#endif
            var buckets = prioritize?.Invoke(pair.Value) == true ? priority : open;
            if (!buckets.TryGetValue(template.BucketKey, out var bucket))
                buckets.Add(template.BucketKey, bucket = []);
            bucket.Add((template, pair.Value));
        }
        foreach (var bucket in open.Values.Concat(priority.Values))
            bucket.Sort((a, b) => string.CompareOrdinal(signature(a.Entry), signature(b.Entry)));
    }

    internal T? Find(string key)
    {
        exact.TryGetValue(key, out var match);
        if (priority.Count == 0 && (match != null || open.Count == 0)) return match;
#if NETSTANDARD2_0
        // IDE 只匹配少量禁项和等待器。不要在长寿命的分析器里缓存业务签名。
        return Match(key, match);
#else
        if (!MayMatchOpenMethod(key)) return match;
        return matches.GetOrAdd(key, static (signature, state) => state.Index.Match(signature, state.Exact),
            (Index: this, Exact: match));
#endif
    }

    private T? Match(string key, T? exactMatch)
    {
        if (!SignatureTemplate.TryParse(key, false, out var candidate)) return exactMatch;
        if (priority.TryGetValue(candidate.BucketKey, out var first) &&
            SignatureTemplate.BestMatch(candidate, first) is { } result) return result;
        if (exactMatch != null) return exactMatch;
        return open.TryGetValue(candidate.BucketKey, out var bucket) ? SignatureTemplate.BestMatch(candidate, bucket) : null;
    }

#if !NETSTANDARD2_0
    private bool MayMatchOpenMethod(string signature)
    {
        if (methodNames.Count == 0) return false;
        var separator = signature.IndexOf("::", StringComparison.Ordinal);
        if (separator < 0) return false;
        var name = signature.AsSpan(separator + 2);
        var end = name.IndexOf('(');
        return end > 0 && methodNames.GetAlternateLookup<ReadOnlySpan<char>>().Contains(name[..end].Trim());
    }
#endif
}

/// <summary>调用点确认的声明范围。框架身份需要核实映像或引用，不能仅由简单名推断。</summary>
internal readonly record struct SignatureScope(string? AssemblyName, bool IsFramework)
{
    /// <summary>指定框架名称只收窄适用范围。未经确认的同名映像不能借显式声明绕过公钥标记核对。</summary>
    internal string? TargetAssembly => !IsFramework && AssemblyName != null &&
        WhiteList.FrameworkAssemblies.ContainsKey(AssemblyName) ? null : AssemblyName;
}

/// <summary>仅按签名和声明程序集分区。调用方先独立确认框架身份，再选择当前适用的规则。</summary>
internal sealed class ScopedSignatureIndex<T> where T : class, IScopedSignature
{
    private readonly SignatureIndex<T>? framework;
    private readonly Dictionary<string, SignatureIndex<T>> scoped = new(StringComparer.OrdinalIgnoreCase);

    internal ScopedSignatureIndex(IEnumerable<T> rules)
    {
        foreach (var group in rules.GroupBy(r => r.TargetAssembly, StringComparer.OrdinalIgnoreCase))
        {
            var rows = new Dictionary<string, T>(StringComparer.Ordinal);
            foreach (var row in group) rows[row.Signature] = row;
            var index = new SignatureIndex<T>(rows, static r => r.Signature);
            if (group.Key == null) framework = index;
            else scoped.Add(group.Key, index);
        }
    }

    internal T? Find(SignatureScope scope, string signature)
    {
        if (scope.TargetAssembly is { } name && scoped.TryGetValue(name, out var table) && table.Find(signature) is { } local)
            return local;
        return scope.IsFramework ? framework?.Find(signature) : null;
    }
}
