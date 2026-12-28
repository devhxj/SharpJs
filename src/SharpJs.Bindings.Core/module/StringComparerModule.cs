using SharpJs.Bindings;
using SharpJs.Runtime;

namespace SharpJs.Bindings.Core;

/// <summary>System.StringComparer bindings (Ordinal and OrdinalIgnoreCase).</summary>
[Jazor(Op.Allowed, "System.StringComparer")]
[SharpJs.Web.ESModule("clr/StringComparerModule.js")]
internal static class StringComparerModule
{
    /// <summary>System.StringComparer System.StringComparer::get_Ordinal()</summary>
    [Jazor(Op.Import,
        "System.StringComparer System.StringComparer::get_Ordinal()",
        Note = "Ordinal key equality matching JS Map/Set string equality.",
        DifferentialCase = "Collections.DictOrdinal")]
    public static object _385e69a409204609()
        => RuntimeModule.CreateStringComparer(false);

    /// <summary>System.StringComparer System.StringComparer::get_OrdinalIgnoreCase()</summary>
    [Jazor(Op.Import,
        "System.StringComparer System.StringComparer::get_OrdinalIgnoreCase()",
        Note = "Uses JS toLowerCase() normalization for case-insensitive lookup.",
        DifferentialCase = "Collections.DictIgnoreCase")]
    public static object _579156d59679511e()
        => RuntimeModule.CreateStringComparer(true);
}
