using System.Reflection.Metadata;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Bindings;

/// <summary>
/// Maps framework/BCL API full signatures to JS runtime primitives or self-hosted C# methods.
/// Reachability stops descending into IL on any hit, keeping shared-framework internals (P/Invoke, InternalCall)
/// out of the closure (GOAL §5.3).
/// </summary>
public sealed class BindingTable
{
    // The generated whitelist owns stable signature strings. Reuse only the
    // immutable parse tree, never an entry referring to a previous PEReader.
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<string, SignatureTemplate?> Templates = new();
    internal HostBindings Hosts { get; init; } = new();
    internal bool HasFieldBindings { get; }
    private readonly Dictionary<string, BindingEntry> _entries;
    private readonly Dictionary<string, BindingEntry> _byExport;
    private readonly Dictionary<string, BindingEntry> _defaultValues = new(StringComparer.Ordinal);
    private readonly Dictionary<SignatureBucketKey, List<(SignatureTemplate Template, BindingEntry Entry)>> _openTemplates;
    private readonly HashSet<string> _boundCtorTypeBases;
    private readonly HashSet<string> _extraRuntimeTypes;
    private readonly HashSet<string> _extraRuntimeTypeBases;
    private readonly HashSet<string> _openMethodNames = new(StringComparer.Ordinal);
    // 同一 MemberRef 的闭合签名会依次经过可达性、验证与分派。只在这张表内复用
    // 匹配结果，弱键随调用点释放，使长期持有的表也不会积累任意用户传入的签名。
    private readonly System.Runtime.CompilerServices.ConditionalWeakTable<string, BindingEntry?> _matches = new();

    public BindingTable(IEnumerable<BindingEntry> entries, IEnumerable<string>? extraRuntimeTypes = null)
    {
        // 最后声明的项覆盖同签名的旧项。泛型匹配、构造器、默认值和导出反查必须
        // 一起看到最终决定，否则被拒绝的开放签名仍可通过闭合调用命中旧实现。
        _entries = new Dictionary<string, BindingEntry>(entries.TryGetNonEnumeratedCount(out var size) ? size : 0,
            StringComparer.Ordinal);
        foreach (var entry in entries)
            _entries[entry.FullSignature] = NormalizeRuntimePrimitiveExport(entry);
        _byExport = new Dictionary<string, BindingEntry>(StringComparer.Ordinal);
        _openTemplates = new Dictionary<SignatureBucketKey, List<(SignatureTemplate Template, BindingEntry Entry)>>();
        _boundCtorTypeBases = new HashSet<string>(StringComparer.Ordinal);
        foreach (var entry in _entries.Values)
        {
            if (entry.DefaultValueFor is { Length: > 0 } type)
                _defaultValues[type] = entry;
            if (FieldBindings.IsFieldSignature(entry.FullSignature)) HasFieldBindings = true;
            if (entry.SelfHosted is null && !string.IsNullOrEmpty(entry.RuntimeExport))
                _byExport[entry.RuntimeExport] = entry;

            if (Templates.GetValue(entry.FullSignature, static signature =>
                SignatureTemplate.TryParse(signature, true, out var parsed) ? parsed : null) is { } template)
            {
                if (entry.Status == BindingStatus.Bound && template.MethodName == ".ctor")
                    _boundCtorTypeBases.Add(template.DeclaringTypeBase);

                if (template.IsOpen)
                {
                    _openMethodNames.Add(template.MethodName);
                    if (!_openTemplates.TryGetValue(template.BucketKey, out var list))
                        _openTemplates[template.BucketKey] = list = [];
                    list.Add((template, entry));
                }
            }
        }
        // TryGet 在分数相同时保留首个命中项，固定桶内顺序使结果与程序集枚举顺序无关。
        foreach (var list in _openTemplates.Values)
            list.Sort(static (l, r) => string.CompareOrdinal(l.Entry.FullSignature, r.Entry.FullSignature));

        _extraRuntimeTypes = new HashSet<string>(extraRuntimeTypes ?? [], StringComparer.Ordinal);
        _extraRuntimeTypeBases = new HashSet<string>(_extraRuntimeTypes.Select(NormalizeTypeBase), StringComparer.Ordinal);
    }

    private static BindingEntry NormalizeRuntimePrimitiveExport(BindingEntry entry)
    {
        if (entry.SelfHosted is not null ||
            entry.Status != BindingStatus.Bound ||
            string.IsNullOrEmpty(entry.RuntimeExport) ||
            string.IsNullOrEmpty(entry.RuntimeCode))
            return entry;

        var hashName = Emit.JsNaming.HashName(entry.FullSignature);
        if (string.Equals(entry.RuntimeExport, hashName, StringComparison.Ordinal))
            return entry;

        return entry with { RuntimeExport = hashName, OriginalRuntimeExport = entry.RuntimeExport };
    }

    public static BindingTable Empty { get; } = new([]);

    /// <summary>Merges declarative binding overrides and extra runtime-intercepted type names on top of this table.</summary>
    public BindingTable Merge(IEnumerable<BindingEntry> overrides, IEnumerable<string>? extraRuntimeTypes = null)
        => Merge(overrides, extraRuntimeTypes, Hosts);

    internal BindingTable Merge(IEnumerable<BindingEntry> overrides, IEnumerable<string>? extraRuntimeTypes, HostBindings hosts)
    {
        var types = extraRuntimeTypes is null ? _extraRuntimeTypes : _extraRuntimeTypes.Concat(extraRuntimeTypes);
        return new BindingTable(_entries.Values.Concat(overrides), types) { Hosts = hosts };
    }

    public bool TryGetByExport(string runtimeExport, out BindingEntry entry)
        => _byExport.TryGetValue(runtimeExport, out entry!);

    internal bool TryGetDefaultValue(string type, out BindingEntry entry)
        => _defaultValues.TryGetValue(type, out entry!);

    internal bool TryGetCall(string declaredSignature, MethodSignature<TypeInfo> signature, string name,
        TypeInfo? receiver, out string matchedSignature, out BindingEntry entry)
    {
        matchedSignature = declaredSignature;
        if (TryGet(declaredSignature, out entry)) return true;
        if (!signature.Header.IsInstance || receiver is null || name == ".ctor") return false;
        matchedSignature = Naming.MethodSignatureText(signature, receiver.Display + "::" + name);
        return matchedSignature != declaredSignature && TryGet(matchedSignature, out entry);
    }

    /// <summary>判断类型是否已由运行时投影、绑定构造器或显式类型声明接管。</summary>
    public bool IsRuntimeInterceptedType(string fullTypeName)
    {
        var baseName = NormalizeTypeBase(fullTypeName);
        return HasRuntimeProjection(fullTypeName, baseName) ||
               _boundCtorTypeBases.Contains(baseName) ||
               _extraRuntimeTypes.Contains(fullTypeName) ||
               _extraRuntimeTypes.Contains(baseName) ||
               _extraRuntimeTypeBases.Contains(baseName);
    }

    internal static string NormalizeTypeBase(string fullTypeName)
    {
        var genericTick = fullTypeName.IndexOf('<');
        var baseName = genericTick >= 0 ? fullTypeName[..genericTick] : fullTypeName;
        return Metadata.Naming.StripArity(baseName);
    }

    public IReadOnlyCollection<string> ExtraRuntimeTypes => _extraRuntimeTypes;

    /// <summary>
    /// BindingScanner combines this empty base with the generated producer catalogs.
    /// </summary>
    public static BindingTable Default { get; } = new([]);

    private static readonly Lazy<HashSet<string>> ProjectionBases = new(() =>
        new HashSet<string>(
            WhiteList.Runtime.Types.Keys
                .Concat(WhiteList.CoreBindings.Types.Keys)
                .Select(NormalizeTypeBase),
            StringComparer.Ordinal));

    internal static bool IsRuntimeProjection(string fullTypeName) =>
        HasRuntimeProjection(fullTypeName, NormalizeTypeBase(fullTypeName));

    private static bool HasRuntimeProjection(string fullTypeName, string baseName) =>
        WhiteList.Runtime.Types.ContainsKey(fullTypeName) ||
        WhiteList.CoreBindings.Types.ContainsKey(fullTypeName) ||
        ProjectionBases.Value.Contains(baseName) ||
        WhiteList.FrameworkInlineArrays.ContainsKey(baseName);

    /// <summary>精确签名优先。开放模板依次按具体匹配数降序、变量数升序、签名字典序选择。</summary>
    /// <remarks>显式拒绝也是命中，调用方需检查 <see cref="BindingEntry.Status"/>。</remarks>
    public bool TryGet(string fullSignature, out BindingEntry entry)
    {
        if (_entries.TryGetValue(fullSignature, out entry!)) return true;
        if (!MayMatchOpenMethod(fullSignature)) return false;
        entry = _matches.GetOrAdd(fullSignature, static (signature, table) => table.MatchOpen(signature), this)!;
        return entry != null;
    }

    private BindingEntry? MatchOpen(string fullSignature)
    {
        if (!SignatureTemplate.TryParse(fullSignature, inferTypeVars: false, out var candidate) ||
            !_openTemplates.TryGetValue(candidate.BucketKey, out var bucket)) return null;
        BindingEntry? best = null;
        var bestConcrete = -1;
        var bestVars = int.MaxValue;
        foreach (var (template, candidateEntry) in bucket)
        {
            if (!template.TryMatch(candidate, out var concreteMatches, out var boundVarCount))
                continue;
            if (concreteMatches > bestConcrete ||
                (concreteMatches == bestConcrete && boundVarCount < bestVars))
            {
                best = candidateEntry;
                bestConcrete = concreteMatches;
                bestVars = boundVarCount;
            }
        }
        return best;
    }

    private bool MayMatchOpenMethod(string signature)
    {
        if (_openMethodNames.Count == 0) return false;
        var separator = signature.IndexOf("::", StringComparison.Ordinal);
        if (separator < 0) return false;
        var name = signature.AsSpan(separator + 2);
        var end = name.IndexOf('(');
        return end > 0 && _openMethodNames.GetAlternateLookup<ReadOnlySpan<char>>().Contains(name[..end].Trim());
    }

    public IEnumerable<BindingEntry> Entries => _entries.Values;
}
