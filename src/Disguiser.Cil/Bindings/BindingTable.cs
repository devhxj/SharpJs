namespace Disguiser.Cil.Bindings;

public enum BindingStatus
{
    Bound,
    Refused,
}

/// <summary>
/// One JS binding entry in the live table (GOAL §8, §5.3). Keys are full API signatures, independent of attributes.
/// CI hard rule: every <see cref="BindingStatus.Bound"/> row in <see cref="BindingTable.Default"/> must reference a
/// differential case step verifying its CoreCLR-vs-Node behavior.
/// </summary>
public sealed record BindingEntry(
    string FullSignature,
    string RuntimeExport,
    string RuntimeCode,
    string FidelityNote,
    string DifferentialCase = "",
    BindingStatus Status = BindingStatus.Bound,
    string[]? HelperDependencies = null);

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

    /// <summary>M1–M5 live binding table. Every bound row has a corresponding CoreCLR-vs-Node differential step.</summary>
    public static BindingTable Default { get; } = new(
    [
        new BindingEntry(
            "string System.String::Concat(string, string)",
            "String_Concat2",
            "export function String_Concat2(a, b) {\n  return (a ?? \"\") + (b ?? \"\");\n}\n",
            "null operands coerce to empty string, matching System.String.Concat (GOAL §6.7).",
            "Greetings.Create"),
        new BindingEntry(
            "string System.String::Concat(string, string, string)",
            "String_Concat3",
            "export function String_Concat3(a, b, c) {\n  return (a ?? \"\") + (b ?? \"\") + (c ?? \"\");\n}\n",
            "null operands coerce to empty string, matching System.String.Concat.",
            "Strings.Concat3"),
        new BindingEntry(
            "string System.String::Concat(string, string, string, string)",
            "String_Concat4",
            "export function String_Concat4(a, b, c, d) {\n  return (a ?? \"\") + (b ?? \"\") + (c ?? \"\") + (d ?? \"\");\n}\n",
            "null operands coerce to empty string, matching System.String.Concat.",
            "Strings.Concat4"),
        new BindingEntry(
            "string System.String::Concat(System.ReadOnlySpan<string>)",
            "String_ConcatSpan",
            "export function String_ConcatSpan(span) {\n  const s = span && span.get ? span.get() : span;\n  if (!s || s.$len === 0) return \"\";\n  let out = \"\";\n  for (let i = 0; i < s.$len; i++) {\n    const v = s.$arr[s.$start + i];\n    if (v !== null && v !== undefined) out += v;\n  }\n  return out;\n}\n",
            "Handles C# 13+ / .NET 11 params ReadOnlySpan<string> lowering; null elements coerce to empty string.",
            "Strings.Concat5"),
        new BindingEntry(
            "instance int32 System.String::get_Length()",
            "String_Length",
            "export function String_Length(s) {\n  return __dsg_nullCheck(s).length | 0;\n}\n",
            "Matches UTF-16 code unit length; throws NullReferenceException on null.",
            "Strings.Length",
            HelperDependencies: ["__dsg_nullCheck"]),
        new BindingEntry(
            "instance char System.String::get_Chars(int32)",
            "String_GetChars",
            "export function String_GetChars(s, index) {\n  __dsg_nullCheck(s);\n  const i = index | 0;\n  if (i < 0 || i >= s.length) __dsg_throw(\"System.IndexOutOfRangeException\", \"Index was outside the bounds of the array.\");\n  return s.charCodeAt(i);\n}\n",
            "Returns UTF-16 code unit; throws NullReferenceException on null or IndexOutOfRangeException when out of bounds.",
            "Ranges.StringFromEnd",
            HelperDependencies: ["__dsg_nullCheck", "__dsg_throw"]),
        new BindingEntry(
            "instance bool System.String::Contains(string)",
            "String_Contains",
            "export function String_Contains(s, value) {\n  __dsg_nullCheck(s);\n  if (value === null || value === undefined) __dsg_throw(\"System.ArgumentNullException\", \"value\");\n  return s.includes(value);\n}\n",
            "Ordinal substring search; throws ArgumentNullException on null value.",
            "Strings.Contains",
            HelperDependencies: ["__dsg_nullCheck", "__dsg_throw"]),
        new BindingEntry(
            "instance bool System.String::StartsWith(string)",
            "String_StartsWith",
            "export function String_StartsWith(s, value) {\n  __dsg_nullCheck(s);\n  if (value === null || value === undefined) __dsg_throw(\"System.ArgumentNullException\", \"value\");\n  return s.startsWith(value);\n}\n",
            "Ordinal prefix check (current-culture edge differences noted).",
            "Strings.StartsWith",
            HelperDependencies: ["__dsg_nullCheck", "__dsg_throw"]),
        new BindingEntry(
            "instance bool System.String::EndsWith(string)",
            "String_EndsWith",
            "export function String_EndsWith(s, value) {\n  __dsg_nullCheck(s);\n  if (value === null || value === undefined) __dsg_throw(\"System.ArgumentNullException\", \"value\");\n  return s.endsWith(value);\n}\n",
            "Ordinal suffix check (current-culture edge differences noted).",
            "Strings.EndsWith",
            HelperDependencies: ["__dsg_nullCheck", "__dsg_throw"]),
        new BindingEntry(
            "instance string System.String::Substring(int32, int32)",
            "String_Substring2",
            "export function String_Substring2(s, start, length) {\n  __dsg_nullCheck(s);\n  start |= 0; length |= 0;\n  if (start < 0 || length < 0 || start + length > s.length) __dsg_throw(\"System.ArgumentOutOfRangeException\", \"length\");\n  return s.slice(start, start + length);\n}\n",
            "Throws ArgumentOutOfRangeException on negative or out-of-bounds slices.",
            "Strings.Substring",
            HelperDependencies: ["__dsg_nullCheck", "__dsg_throw"]),
        new BindingEntry(
            "instance string System.String::ToUpperInvariant()",
            "String_ToUpperInvariant",
            "export function String_ToUpperInvariant(s) {\n  return __dsg_nullCheck(s).toUpperCase();\n}\n",
            "Uses JS Unicode uppercasing; matches invariant for standard text.",
            "Strings.UpperLower",
            HelperDependencies: ["__dsg_nullCheck"]),
        new BindingEntry(
            "instance string System.String::ToLowerInvariant()",
            "String_ToLowerInvariant",
            "export function String_ToLowerInvariant(s) {\n  return __dsg_nullCheck(s).toLowerCase();\n}\n",
            "Uses JS Unicode lowercasing; matches invariant for standard text.",
            "Strings.UpperLower",
            HelperDependencies: ["__dsg_nullCheck"]),
        new BindingEntry(
            "instance string System.String::Trim()",
            "String_Trim",
            "export function String_Trim(s) {\n  return __dsg_nullCheck(s).trim();\n}\n",
            "Trims leading and trailing Unicode whitespace.",
            "Strings.Trim",
            HelperDependencies: ["__dsg_nullCheck"]),
        new BindingEntry(
            "instance string System.String::Replace(string, string)",
            "String_Replace",
            "export function String_Replace(s, oldValue, newValue) {\n  __dsg_nullCheck(s);\n  if (oldValue === null || oldValue === undefined) __dsg_throw(\"System.ArgumentNullException\", \"oldValue\");\n  if (oldValue.length === 0) __dsg_throw(\"System.ArgumentException\", \"String cannot be of zero length.\");\n  return s.replaceAll(oldValue, newValue ?? \"\");\n}\n",
            "Uses replaceAll; null replacement coerces to empty string.",
            "Strings.Replace",
            HelperDependencies: ["__dsg_nullCheck", "__dsg_throw"]),
        new BindingEntry(
            "bool System.String::IsNullOrEmpty(string)",
            "String_IsNullOrEmpty",
            "export function String_IsNullOrEmpty(s) {\n  return s === null || s === undefined || s.length === 0;\n}\n",
            "Exact match for null or zero-length strings.",
            "Strings.NullChecks"),
        new BindingEntry(
            "bool System.String::IsNullOrWhiteSpace(string)",
            "String_IsNullOrWhiteSpace",
            "export function String_IsNullOrWhiteSpace(s) {\n  return s === null || s === undefined || s.trim().length === 0;\n}\n",
            "Uses JS trim semantics for Unicode whitespace.",
            "Strings.NullChecks"),
        new BindingEntry(
            "bool System.String::op_Equality(string, string)",
            "String_Eq",
            "export function String_Eq(a, b) {\n  return (a ?? null) === (b ?? null);\n}\n",
            "Exact ordinal equality with null treated consistently.",
            "Strings.CompareEq"),
        new BindingEntry(
            "bool System.String::op_Inequality(string, string)",
            "String_Ne",
            "export function String_Ne(a, b) {\n  return (a ?? null) !== (b ?? null);\n}\n",
            "Exact ordinal inequality with null treated consistently.",
            "Strings.CompareEq"),
        new BindingEntry(
            "int32 System.Math::Abs(int32)",
            "Math_AbsI32",
            "export function Math_AbsI32(x) {\n  x |= 0;\n  if (x === -2147483648) __dsg_throw(\"System.OverflowException\", \"Negating the minimum value of a twos complement number is invalid.\");\n  return x < 0 ? (-x) | 0 : x;\n}\n",
            "Throws OverflowException on int.MinValue, matching CoreCLR.",
            "MathOps.AbsI32",
            HelperDependencies: ["__dsg_throw"]),
        new BindingEntry(
            "int32 System.Math::Max(int32, int32)",
            "Math_MaxI32",
            "export function Math_MaxI32(a, b) {\n  a |= 0; b |= 0;\n  return a >= b ? a : b;\n}\n",
            "Exact 32-bit signed max.",
            "MathOps.MinMax"),
        new BindingEntry(
            "int32 System.Math::Min(int32, int32)",
            "Math_MinI32",
            "export function Math_MinI32(a, b) {\n  a |= 0; b |= 0;\n  return a <= b ? a : b;\n}\n",
            "Exact 32-bit signed min.",
            "MathOps.MinMax"),
        new BindingEntry(
            "instance void System.Collections.Generic.List<T>::.ctor()",
            "List_New",
            "export function List_New() {\n  return [];\n}\n",
            "Backed by JS Array; supports iteration for LINQ.",
            "Collections.ListOps"),
        new BindingEntry(
            "instance int32 System.Collections.Generic.List<T>::get_Count()",
            "List_Count",
            "export function List_Count(list) {\n  return __dsg_nullCheck(list).length | 0;\n}\n",
            "Returns JS Array length as int32.",
            "Collections.ListOps",
            HelperDependencies: ["__dsg_nullCheck"]),
        new BindingEntry(
            "instance void System.Collections.Generic.List<T>::Add(T)",
            "List_Add",
            "export function List_Add(list, item) {\n  __dsg_nullCheck(list).push(item);\n}\n",
            "Appends element to backing JS Array.",
            "Collections.ListOps",
            HelperDependencies: ["__dsg_nullCheck"]),
        new BindingEntry(
            "instance T System.Collections.Generic.List<T>::get_Item(int32)",
            "List_GetItem",
            "export function List_GetItem(list, index) {\n  __dsg_nullCheck(list);\n  index |= 0;\n  if (index < 0 || index >= list.length) __dsg_throw(\"System.ArgumentOutOfRangeException\", \"index\");\n  return list[index];\n}\n",
            "Bounds-checked read throwing ArgumentOutOfRangeException.",
            "Collections.ListOutOfRange",
            HelperDependencies: ["__dsg_nullCheck", "__dsg_throw"]),
        new BindingEntry(
            "instance void System.Collections.Generic.List<T>::set_Item(int32, T)",
            "List_SetItem",
            "export function List_SetItem(list, index, value) {\n  __dsg_nullCheck(list);\n  index |= 0;\n  if (index < 0 || index >= list.length) __dsg_throw(\"System.ArgumentOutOfRangeException\", \"index\");\n  list[index] = value;\n}\n",
            "Bounds-checked write throwing ArgumentOutOfRangeException.",
            "Collections.ListOps",
            HelperDependencies: ["__dsg_nullCheck", "__dsg_throw"]),
        new BindingEntry(
            "instance void System.Collections.Generic.Dictionary<K, V>::.ctor()",
            "Dict_New",
            "export function Dict_New() {\n  return new Map();\n}\n",
            "Backed by ES Map; reference/primitive equality matches default comparer for primitives and strings.",
            "Collections.DictOps"),
        new BindingEntry(
            "instance void System.Collections.Generic.Dictionary<K, V>::.ctor(System.Collections.Generic.IEqualityComparer<K>)",
            "Dict_NewWithComparer",
            "export function Dict_NewWithComparer(comparer) {\n  const m = new Map();\n  if (comparer && comparer.$norm) m.$norm = comparer.$norm;\n  return m;\n}\n",
            "Supports StringComparer.Ordinal and StringComparer.OrdinalIgnoreCase; other custom comparers not yet mapped.",
            "Collections.DictIgnoreCase"),
        new BindingEntry(
            "System.StringComparer System.StringComparer::get_Ordinal()",
            "StringComparer_Ordinal",
            "export function StringComparer_Ordinal() {\n  return { $kind: \"ordinal\", $norm: null };\n}\n",
            "Ordinal key equality matching JS Map string equality.",
            "Collections.DictOrdinal"),
        new BindingEntry(
            "System.StringComparer System.StringComparer::get_OrdinalIgnoreCase()",
            "StringComparer_OrdinalIgnoreCase",
            "export function StringComparer_OrdinalIgnoreCase() {\n  return { $kind: \"ordinalIgnoreCase\", $norm: k => typeof k === \"string\" ? k.toLowerCase() : k };\n}\n",
            "Uses JS toLowerCase() normalization for case-insensitive lookup.",
            "Collections.DictIgnoreCase"),
        new BindingEntry(
            "instance int32 System.Collections.Generic.Dictionary<K, V>::get_Count()",
            "Dict_Count",
            "export function Dict_Count(map) {\n  return __dsg_nullCheck(map).size | 0;\n}\n",
            "Returns Map size as int32.",
            "Collections.DictOps",
            HelperDependencies: ["__dsg_nullCheck"]),
        new BindingEntry(
            "instance void System.Collections.Generic.Dictionary<K, V>::set_Item(K, V)",
            "Dict_Set",
            "export function Dict_Set(map, key, value) {\n  __dsg_nullCheck(map);\n  if (key === null || key === undefined) __dsg_throw(\"System.ArgumentNullException\", \"key\");\n  const k = map.$norm ? map.$norm(key) : key;\n  map.set(k, value);\n}\n",
            "Rejects null keys with ArgumentNullException; applies optional comparer normalization.",
            "Collections.DictOps",
            HelperDependencies: ["__dsg_nullCheck", "__dsg_throw"]),
        new BindingEntry(
            "instance V System.Collections.Generic.Dictionary<K, V>::get_Item(K)",
            "Dict_Get",
            "export function Dict_Get(map, key) {\n  __dsg_nullCheck(map);\n  if (key === null || key === undefined) __dsg_throw(\"System.ArgumentNullException\", \"key\");\n  const k = map.$norm ? map.$norm(key) : key;\n  if (!map.has(k)) __dsg_throw(\"System.Collections.Generic.KeyNotFoundException\", \"The given key was not present in the dictionary.\");\n  return map.get(k);\n}\n",
            "Throws KeyNotFoundException on missing key; applies optional comparer normalization.",
            "Collections.DictMissing",
            HelperDependencies: ["__dsg_nullCheck", "__dsg_throw"]),
        new BindingEntry(
            "instance bool System.Collections.Generic.Dictionary<K, V>::ContainsKey(K)",
            "Dict_ContainsKey",
            "export function Dict_ContainsKey(map, key) {\n  __dsg_nullCheck(map);\n  if (key === null || key === undefined) __dsg_throw(\"System.ArgumentNullException\", \"key\");\n  const k = map.$norm ? map.$norm(key) : key;\n  return map.has(k);\n}\n",
            "Rejects null keys with ArgumentNullException; applies optional comparer normalization.",
            "Collections.DictOps",
            HelperDependencies: ["__dsg_nullCheck", "__dsg_throw"]),
        new BindingEntry(
            "instance bool System.Collections.Generic.Dictionary<K, V>::TryGetValue(K, V&)",
            "Dict_TryGetValue",
            "export function Dict_TryGetValue(map, key, outRef) {\n  __dsg_nullCheck(map);\n  if (key === null || key === undefined) __dsg_throw(\"System.ArgumentNullException\", \"key\");\n  const k = map.$norm ? map.$norm(key) : key;\n  if (map.has(k)) { outRef.set(map.get(k)); return true; }\n  const cur = outRef.get();\n  outRef.set(typeof cur === \"bigint\" ? 0n : (typeof cur === \"number\" ? 0 : (typeof cur === \"boolean\" ? false : null)));\n  return false;\n}\n",
            "Writes through M2 byref cell; resets default on miss; applies optional comparer normalization.",
            "Collections.DictTryGet",
            HelperDependencies: ["__dsg_nullCheck", "__dsg_throw"]),
        new BindingEntry(
            "System.Collections.Generic.IEnumerable<T> System.Linq.Enumerable::Where(System.Collections.Generic.IEnumerable<T>, System.Func<T, bool>)",
            "Linq_Where",
            "export function Linq_Where(source, predicate) {\n  __dsg_nullCheck(source);\n  __dsg_nullCheck(predicate);\n  return { *[Symbol.iterator]() { for (const x of source) if (predicate(x)) yield x; } };\n}\n",
            "Deferred generator iterable matching CoreCLR lazy evaluation.",
            "Collections.LinqPipeline",
            HelperDependencies: ["__dsg_nullCheck"]),
        new BindingEntry(
            "System.Collections.Generic.IEnumerable<R> System.Linq.Enumerable::Select(System.Collections.Generic.IEnumerable<T>, System.Func<T, R>)",
            "Linq_Select",
            "export function Linq_Select(source, selector) {\n  __dsg_nullCheck(source);\n  __dsg_nullCheck(selector);\n  return { *[Symbol.iterator]() { for (const x of source) yield selector(x); } };\n}\n",
            "Deferred generator iterable matching CoreCLR lazy evaluation.",
            "Collections.LinqPipeline",
            HelperDependencies: ["__dsg_nullCheck"]),
        new BindingEntry(
            "int32 System.Linq.Enumerable::Count(System.Collections.Generic.IEnumerable<T>)",
            "Linq_Count",
            "export function Linq_Count(source) {\n  __dsg_nullCheck(source);\n  if (Array.isArray(source)) return source.length | 0;\n  let n = 0;\n  for (const _ of source) n = (n + 1) | 0;\n  return n;\n}\n",
            "O(1) fast path for JS Array; iterates deferred sequences.",
            "Collections.LinqPipeline",
            HelperDependencies: ["__dsg_nullCheck"]),
        new BindingEntry(
            "int32 System.Linq.Enumerable::Sum(System.Collections.Generic.IEnumerable<int32>)",
            "Linq_SumI32",
            "export function Linq_SumI32(source) {\n  __dsg_nullCheck(source);\n  let sum = 0;\n  for (const x of source) {\n    const next = sum + (x | 0);\n    if (next < -2147483648 || next > 2147483647) __dsg_throw(\"System.OverflowException\", \"Arithmetic operation resulted in an overflow.\");\n    sum = next | 0;\n  }\n  return sum;\n}\n",
            "Checked int32 accumulation throwing OverflowException, matching CoreCLR.",
            "Collections.LinqPipeline",
            HelperDependencies: ["__dsg_nullCheck", "__dsg_throw"]),
        new BindingEntry(
            "T System.Linq.Enumerable::First(System.Collections.Generic.IEnumerable<T>)",
            "Linq_First",
            "export function Linq_First(source) {\n  __dsg_nullCheck(source);\n  for (const x of source) return x;\n  __dsg_throw(\"System.InvalidOperationException\", \"Sequence contains no elements\");\n}\n",
            "Returns first element or throws InvalidOperationException on empty sequence.",
            "Collections.LinqFirstEmpty",
            HelperDependencies: ["__dsg_nullCheck", "__dsg_throw"]),
        new BindingEntry(
            "System.Collections.Generic.List<T> System.Linq.Enumerable::ToList(System.Collections.Generic.IEnumerable<T>)",
            "Linq_ToList",
            "export function Linq_ToList(source) {\n  __dsg_nullCheck(source);\n  return Array.from(source);\n}\n",
            "Materializes iterable into a new JS Array.",
            "Collections.LinqToList",
            HelperDependencies: ["__dsg_nullCheck"]),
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
            "System.Linq.Enumerable";
    }

    public bool TryGet(string fullSignature, out BindingEntry entry)
    {
        if (_entries.TryGetValue(fullSignature, out entry!)) return true;
        var normalized = TryNormalizeGenericKey(fullSignature);
        if (normalized is not null && _entries.TryGetValue(normalized, out entry!)) return true;
        entry = null!;
        return false;
    }

    private static string? TryNormalizeGenericKey(string fullSignature)
    {
        var sep = fullSignature.IndexOf("::", StringComparison.Ordinal);
        if (sep < 0) return null;
        var paren = fullSignature.IndexOf('(', sep);
        if (paren < 0) return null;
        var methodName = fullSignature[(sep + 2)..paren];
        var argsText = fullSignature[(paren + 1)..^1];
        var argCount = argsText.Length == 0 ? 0 : CountTopLevelArgs(argsText);

        var isInstance = fullSignature.StartsWith("instance ", StringComparison.Ordinal);
        var beforeSep = fullSignature[..sep];
        var lastSpace = beforeSep.LastIndexOf(' ');
        if (lastSpace < 0) return null;
        var declType = beforeSep[(lastSpace + 1)..];
        var genericIdx = declType.IndexOf('<');
        var declBase = genericIdx >= 0 ? declType[..genericIdx] : declType;
        var tick = declBase.IndexOf('`');
        if (tick >= 0) declBase = declBase[..tick];

        if (declBase == "System.Collections.Generic.List" && isInstance)
        {
            return (methodName, argCount) switch
            {
                (".ctor", 0) => "instance void System.Collections.Generic.List<T>::.ctor()",
                ("get_Count", 0) => "instance int32 System.Collections.Generic.List<T>::get_Count()",
                ("Add", 1) => "instance void System.Collections.Generic.List<T>::Add(T)",
                ("get_Item", 1) => "instance T System.Collections.Generic.List<T>::get_Item(int32)",
                ("set_Item", 2) => "instance void System.Collections.Generic.List<T>::set_Item(int32, T)",
                _ => null,
            };
        }
        if (declBase == "System.Collections.Generic.Dictionary" && isInstance)
        {
            return (methodName, argCount) switch
            {
                (".ctor", 0) => "instance void System.Collections.Generic.Dictionary<K, V>::.ctor()",
                (".ctor", 1) => "instance void System.Collections.Generic.Dictionary<K, V>::.ctor(System.Collections.Generic.IEqualityComparer<K>)",
                ("get_Count", 0) => "instance int32 System.Collections.Generic.Dictionary<K, V>::get_Count()",
                ("set_Item", 2) => "instance void System.Collections.Generic.Dictionary<K, V>::set_Item(K, V)",
                ("get_Item", 1) => "instance V System.Collections.Generic.Dictionary<K, V>::get_Item(K)",
                ("ContainsKey", 1) => "instance bool System.Collections.Generic.Dictionary<K, V>::ContainsKey(K)",
                ("TryGetValue", 2) => "instance bool System.Collections.Generic.Dictionary<K, V>::TryGetValue(K, V&)",
                _ => null,
            };
        }
        if (declBase == "System.Linq.Enumerable" && !isInstance)
        {
            return (methodName, argCount) switch
            {
                ("Where", 2) => "System.Collections.Generic.IEnumerable<T> System.Linq.Enumerable::Where(System.Collections.Generic.IEnumerable<T>, System.Func<T, bool>)",
                ("Select", 2) => "System.Collections.Generic.IEnumerable<R> System.Linq.Enumerable::Select(System.Collections.Generic.IEnumerable<T>, System.Func<T, R>)",
                ("Count", 1) => "int32 System.Linq.Enumerable::Count(System.Collections.Generic.IEnumerable<T>)",
                ("First", 1) => "T System.Linq.Enumerable::First(System.Collections.Generic.IEnumerable<T>)",
                ("ToList", 1) => "System.Collections.Generic.List<T> System.Linq.Enumerable::ToList(System.Collections.Generic.IEnumerable<T>)",
                _ => null,
            };
        }
        return null;
    }

    private static int CountTopLevelArgs(string text)
    {
        var depth = 0;
        var count = 1;
        foreach (var c in text)
        {
            if (c is '<' or '(' or '[') depth++;
            else if (c is '>' or ')' or ']') depth--;
            else if (c == ',' && depth == 0) count++;
        }
        return count;
    }

    public IEnumerable<BindingEntry> Entries => _entries.Values;
}
