using System.Reflection.Metadata;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Bindings;

internal sealed record ExceptionConstructor(System.Collections.Immutable.ImmutableArray<string> Types,
    string DefaultMessage, int MessageIndex, int InnerIndex, int ParameterIndex);

public enum BindingStatus
{
    Bound,
    Refused,
}

/// <summary>Points a <see cref="BindingEntry"/> to a self-hosted C# static method compiled by SharpJs into <c>bindings.mjs</c>.</summary>
public sealed record SelfHostedBinding(
    LoadedAssembly Assembly,
    MethodDefinitionHandle Handle,
    int Token,
    string ExportName,
    string SourceName = "");

/// <summary>
/// One JS primitive, inline/alias template, refused marker, or self-hosted C# binding entry in the live table (GOAL §8, §5.3).
/// Keys are full API signatures. CI hard rule: every <see cref="BindingStatus.Bound"/> row in the default primitive table
/// and core binding assembly must reference a differential case step verifying its CoreCLR-vs-Node behavior.
/// </summary>
public sealed record BindingEntry(
    string FullSignature,
    string RuntimeExport,
    string RuntimeCode,
    string FidelityNote,
    string DifferentialCase = "",
    BindingStatus Status = BindingStatus.Bound,
    string[]? HelperDependencies = null,
    SelfHostedBinding? SelfHosted = null,
    BindingKind Kind = BindingKind.Import,
    string? InlineTemplate = null)
{
    internal string? OriginalRuntimeExport { get; init; }
    internal string? DefaultValueFor { get; init; }
    internal Ir.RuntimeOp? CompileOperation { get; init; }
    internal ExceptionConstructor? ExceptionConstructor { get; init; }
}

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
    private readonly HashSet<string> _openMethodNames = new(StringComparer.Ordinal);

    public BindingTable(IEnumerable<BindingEntry> entries, IEnumerable<string>? extraRuntimeTypes = null)
    {
        _entries = new Dictionary<string, BindingEntry>(StringComparer.Ordinal);
        _byExport = new Dictionary<string, BindingEntry>(StringComparer.Ordinal);
        _openTemplates = new Dictionary<SignatureBucketKey, List<(SignatureTemplate Template, BindingEntry Entry)>>();
        _boundCtorTypeBases = new HashSet<string>(StringComparer.Ordinal);
        foreach (var rawEntry in entries)
        {
            var entry = NormalizeRuntimePrimitiveExport(rawEntry);
            _entries[entry.FullSignature] = entry;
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
        foreach (var list in _openTemplates.Values)
            list.Sort(static (l, r) => string.CompareOrdinal(l.Entry.FullSignature, r.Entry.FullSignature));

        _extraRuntimeTypes = new HashSet<string>(extraRuntimeTypes ?? [], StringComparer.Ordinal);
        foreach (var entry in _entries.Values)
            if (entry.DefaultValueFor is { Length: > 0 } type)
                _defaultValues[type] = entry;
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
        var merged = new Dictionary<string, BindingEntry>(_entries, StringComparer.Ordinal);
        foreach (var entry in overrides)
            merged[entry.FullSignature] = entry;
        var types = new HashSet<string>(_extraRuntimeTypes, StringComparer.Ordinal);
        if (extraRuntimeTypes is not null)
            foreach (var t in extraRuntimeTypes)
                types.Add(t);
        return new BindingTable(merged.Values, types) { Hosts = hosts };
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

    public bool IsRuntimeInterceptedType(string fullTypeName)
    {
        var baseName = NormalizeTypeBase(fullTypeName);
        return IsRuntimeProjection(fullTypeName) ||
               _boundCtorTypeBases.Contains(baseName) ||
               _extraRuntimeTypes.Contains(fullTypeName) ||
               _extraRuntimeTypes.Contains(baseName);
    }

    private static string NormalizeTypeBase(string fullTypeName)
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

    internal static bool IsRuntimeProjection(string fullTypeName) =>
        WhiteList.Runtime.Types.ContainsKey(fullTypeName) ||
        WhiteList.Runtime.Types.ContainsKey(NormalizeTypeBase(fullTypeName)) ||
        WhiteList.FrameworkInlineArrays.ContainsKey(NormalizeTypeBase(fullTypeName));


    public bool TryGet(string fullSignature, out BindingEntry entry)
    {
        if (_entries.TryGetValue(fullSignature, out entry!)) return true;
        if (MayMatchOpenMethod(fullSignature) && SignatureTemplate.TryParse(fullSignature, inferTypeVars: false, out var candidate) &&
            _openTemplates.TryGetValue(candidate.BucketKey, out var bucket))
        {
            BindingEntry? best = null;
            var bestConcrete = -1;
            var bestVars = int.MaxValue;
            foreach (var (template, candidateEntry) in bucket)
            {
                if (!template.TryMatch(candidate, out var concreteMatches, out var boundVarCount))
                    continue;
                if (best is null ||
                    concreteMatches > bestConcrete ||
                    (concreteMatches == bestConcrete && boundVarCount < bestVars))
                {
                    best = candidateEntry;
                    bestConcrete = concreteMatches;
                    bestVars = boundVarCount;
                }
            }
            if (best is not null)
            {
                entry = best;
                return true;
            }
        }
        entry = null!;
        return false;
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
