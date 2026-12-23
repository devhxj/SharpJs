using SharpJs.Web;

namespace SharpJs.Bindings.Core;

/// <summary>System.StringComparer bindings (Ordinal and OrdinalIgnoreCase).</summary>
internal static class StringComparerModule
{
    [ESImport("runtime.mjs", "__sjs_stringComparer")]
    private static extern object CreateComparer(bool ignoreCase);

    /// <summary>System.StringComparer System.StringComparer::get_Ordinal()</summary>
    [ESBinding(
        "System.StringComparer System.StringComparer::get_Ordinal()",
        FidelityNote = "Ordinal key equality matching JS Map/Set string equality.",
        DifferentialCase = "Collections.DictOrdinal")]
    public static object _385e69a409204609()
        => CreateComparer(false);

    /// <summary>System.StringComparer System.StringComparer::get_OrdinalIgnoreCase()</summary>
    [ESBinding(
        "System.StringComparer System.StringComparer::get_OrdinalIgnoreCase()",
        FidelityNote = "Uses JS toLowerCase() normalization for case-insensitive lookup.",
        DifferentialCase = "Collections.DictIgnoreCase")]
    public static object _579156d59679511e()
        => CreateComparer(true);
}
