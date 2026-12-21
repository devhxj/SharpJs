namespace Disguiser.Cil.Bindings;

/// <summary>One JS binding entry in the live table (GOAL §8, §5.3). Keys are full API signatures, independent of attributes.</summary>
public sealed record BindingEntry(string FullSignature, string RuntimeExport, string RuntimeCode, string FidelityNote);

/// <summary>
/// Maps framework/BCL API full signatures to JS runtime helpers. Reachability stops descending into IL on any hit,
/// keeping shared-framework internals (P/Invoke, InternalCall) out of the closure (GOAL §5.3).
/// </summary>
public sealed class BindingTable
{
    public const string RuntimeModulePath = "runtime.mjs";

    private readonly Dictionary<string, BindingEntry> _entries;

    public BindingTable(IEnumerable<BindingEntry> entries)
        => _entries = entries.ToDictionary(entry => entry.FullSignature, StringComparer.Ordinal);

    public static BindingTable Empty { get; } = new([]);

    /// <summary>Minimal M1–M3 bindings keeping CoreLib string/exception internals out of the closure.</summary>
    public static BindingTable Default { get; } = new(
    [
        new BindingEntry(
            "string System.String::Concat(string, string)",
            "String_Concat2",
            "export function String_Concat2(a, b) {\n  return (a ?? \"\") + (b ?? \"\");\n}\n",
            "null operands coerce to empty string, matching System.String.Concat (GOAL §6.7)."),
    ]);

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
        "System.NullReferenceException";

    public static bool IsAsyncRuntimeType(string fullTypeName)
    {
        var genericTick = fullTypeName.IndexOf('<');
        var baseName = genericTick >= 0 ? fullTypeName[..genericTick] : fullTypeName;
        var tick = baseName.IndexOf('`');
        if (tick >= 0) baseName = baseName[..tick];
        return baseName is
            "System.Threading.Tasks.Task" or
            "System.Runtime.CompilerServices.AsyncTaskMethodBuilder" or
            "System.Runtime.CompilerServices.TaskAwaiter" or
            "System.Runtime.CompilerServices.YieldAwaitable" or
            "System.Runtime.CompilerServices.YieldAwaitable/YieldAwaiter" or
            "System.Runtime.CompilerServices.YieldAwaiter" or
            "System.Runtime.CompilerServices.IAsyncStateMachine";
    }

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

    public bool TryGet(string fullSignature, out BindingEntry entry)
        => _entries.TryGetValue(fullSignature, out entry!);

    public IEnumerable<BindingEntry> Entries => _entries.Values;
}
