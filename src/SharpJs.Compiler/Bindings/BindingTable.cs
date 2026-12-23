using System.Reflection.Metadata;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Bindings;

public enum BindingStatus
{
    Bound,
    Refused,
}

/// <summary>Matches Jazor's <c>Op</c> lowering strategy: runtime helper/self-hosted <see cref="Import"/>, expression <see cref="Inline"/>, native <see cref="Alias"/>, or refused <see cref="Discard"/>.</summary>
public enum BindingKind
{
    Import = 0,
    Inline = 1,
    Alias = 2,
    Discard = 3,
}

/// <summary>Points a <see cref="BindingEntry"/> to a self-hosted C# static method compiled by SharpJs into <c>__bindings.js</c>.</summary>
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
}

/// <summary>
/// Maps framework/BCL API full signatures to JS runtime primitives or self-hosted C# methods.
/// Reachability stops descending into IL on any hit, keeping shared-framework internals (P/Invoke, InternalCall)
/// out of the closure (GOAL §5.3).
/// </summary>
public sealed class BindingTable
{
    public const string RuntimeModulePath = "runtime.mjs";
    public const string SelfHostedModulePath = "__bindings.js";

    private readonly Dictionary<string, BindingEntry> _entries;
    private readonly Dictionary<string, BindingEntry> _byExport;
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
            if (entry.SelfHosted is null && !string.IsNullOrEmpty(entry.RuntimeExport))
                _byExport[entry.RuntimeExport] = entry;

            if (SignatureTemplate.TryParse(entry.FullSignature, inferTypeVars: true, out var template))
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
    {
        var merged = new Dictionary<string, BindingEntry>(_entries, StringComparer.Ordinal);
        foreach (var entry in overrides)
            merged[entry.FullSignature] = entry;
        var types = new HashSet<string>(_extraRuntimeTypes, StringComparer.Ordinal);
        if (extraRuntimeTypes is not null)
            foreach (var t in extraRuntimeTypes)
                types.Add(t);
        return new BindingTable(merged.Values, types);
    }

    public bool TryGetByExport(string runtimeExport, out BindingEntry entry)
        => _byExport.TryGetValue(runtimeExport, out entry!);

    public bool IsRuntimeInterceptedType(string fullTypeName)
    {
        var baseName = NormalizeTypeBase(fullTypeName);
        return IsStandardExceptionType(fullTypeName) ||
               IsAsyncRuntimeType(fullTypeName) ||
               IsDelegateRuntimeType(fullTypeName) ||
               IsDecimalRuntimeType(fullTypeName) ||
               IsSpanRuntimeType(fullTypeName) ||
               IsRangeRuntimeType(fullTypeName) ||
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
    /// Built-in compiler binding table. All 88 core BCL bindings now live declaratively in
    /// <c>SharpJs.Bindings.Core/module/*Module.cs</c> (built on top of <c>SharpJs.Web</c>), leaving zero
    /// hand-written JS BCL wrapper strings inside the compiler library.
    /// </summary>
    public static BindingTable Default { get; } = new([]);

    public static bool IsStandardExceptionType(string fullTypeName) => fullTypeName is
        "System.Exception" or
        "System.SystemException" or
        "System.ApplicationException" or
        "System.InvalidOperationException" or
        "System.ArgumentException" or
        "System.ArgumentNullException" or
        "System.ArgumentOutOfRangeException" or
        "System.ArithmeticException" or
        "System.OverflowException" or
        "System.DivideByZeroException" or
        "System.InvalidCastException" or
        "System.NullReferenceException" or
        "System.IndexOutOfRangeException" or
        "System.ArrayTypeMismatchException" or
        "System.Collections.Generic.KeyNotFoundException";

    public static bool IsAsyncRuntimeType(string fullTypeName)
    {
        var genericTick = fullTypeName.IndexOf('<');
        var baseName = genericTick >= 0 ? fullTypeName[..genericTick] : fullTypeName;
        var tick = baseName.IndexOf('`');
        if (tick >= 0) baseName = baseName[..tick];
        return baseName is
            "System.Threading.Tasks.Task" or
            "System.Threading.Tasks.ValueTask" or
            "System.Runtime.CompilerServices.AsyncTaskMethodBuilder" or
            "System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder" or
            "System.Runtime.CompilerServices.TaskAwaiter" or
            "System.Runtime.CompilerServices.ValueTaskAwaiter" or
            "System.Runtime.CompilerServices.ConfiguredTaskAwaitable" or
            "System.Runtime.CompilerServices.ConfiguredTaskAwaitable/ConfiguredTaskAwaiter" or
            "System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable" or
            "System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable/ConfiguredValueTaskAwaiter" or
            "System.Runtime.CompilerServices.YieldAwaitable" or
            "System.Runtime.CompilerServices.YieldAwaitable/YieldAwaiter" or
            "System.Runtime.CompilerServices.YieldAwaiter" or
            "System.Runtime.CompilerServices.IAsyncStateMachine";
    }

    public static bool IsDecimalRuntimeType(string fullTypeName)
        => fullTypeName is "System.Decimal" or "decimal";

    public static bool IsSpanRuntimeType(string fullTypeName)
    {
        var genericTick = fullTypeName.IndexOf('<');
        var baseName = genericTick >= 0 ? fullTypeName[..genericTick] : fullTypeName;
        var tick = baseName.IndexOf('`');
        if (tick >= 0) baseName = baseName[..tick];
        return baseName is "System.Span" or "System.ReadOnlySpan" or "System.StringComparer" ||
               baseName.StartsWith("System.Runtime.CompilerServices.InlineArray", StringComparison.Ordinal);
    }

    public static bool IsRangeRuntimeType(string fullTypeName)
        => fullTypeName is "System.Index" or "System.Range";

    public static bool IsDelegateRuntimeType(string fullTypeName)
    {
        var genericTick = fullTypeName.IndexOf('<');
        var baseName = genericTick >= 0 ? fullTypeName[..genericTick] : fullTypeName;
        var tick = baseName.IndexOf('`');
        if (tick >= 0) baseName = baseName[..tick];
        return baseName is
            "System.Delegate" or
            "System.MulticastDelegate" or
            "System.Action" or
            "System.Func" or
            "System.Predicate" or
            "System.Comparison";
    }

    public static bool IsCollectionRuntimeType(string fullTypeName)
    {
        var genericTick = fullTypeName.IndexOf('<');
        var baseName = genericTick >= 0 ? fullTypeName[..genericTick] : fullTypeName;
        var tick = baseName.IndexOf('`');
        if (tick >= 0) baseName = baseName[..tick];
        return baseName is
            "System.Collections.Generic.List" or
            "System.Collections.Generic.Dictionary" or
            "System.Collections.Generic.HashSet" or
            "System.Collections.Generic.Stack" or
            "System.Collections.Generic.Queue" or
            "System.Linq.Enumerable";
    }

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
