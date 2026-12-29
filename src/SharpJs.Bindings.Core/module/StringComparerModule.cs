using SharpJs.Bindings;
using SharpJs.Runtime;

namespace SharpJs.Bindings.Core;

/// <summary>序号比较器按各自的单例身份参与直接调用、接口分派和集合操作。</summary>
/// <remarks>声明保留抽象基类的托管构造器，派生类仍可重写三个比较槽。</remarks>
[SharpJs.Web.ESModule("clr/StringComparerModule.js")]
internal static class StringComparerModule
{
    private const string Case = "language:collections/OrdinalComparers.cs";

    [Jazor(Op.Import, "System.StringComparer System.StringComparer::get_Ordinal()",
        PassResultType = typeof(StringComparer), DifferentialCase = "Collections.DictOrdinal")]
    public static object Ordinal(string types) => RuntimeModule.StringComparerInstance(types, false);

    [Jazor(Op.Import, "System.StringComparer System.StringComparer::get_OrdinalIgnoreCase()",
        Note = "Single-scalar ordinal folding uses the host Unicode version.",
        PassResultType = typeof(StringComparer), DifferentialCase = "Collections.DictIgnoreCase")]
    public static object OrdinalIgnoreCase(string types) => RuntimeModule.StringComparerInstance(types, true);

    [Jazor(Op.Import, "instance bool System.StringComparer::Equals(string, string)", DifferentialCase = Case)]
    public static bool Equal(object? comparer, string? left, string? right) =>
        RuntimeModule.OrdinalEquals(comparer, left, right);

    [Jazor(Op.Import, "instance int32 System.StringComparer::GetHashCode(string)", DifferentialCase = Case)]
    public static int Hash(object? comparer, string? value) =>
        RuntimeModule.OrdinalHash(comparer, value);

    [Jazor(Op.Import, "instance int32 System.StringComparer::Compare(string, string)", DifferentialCase = Case)]
    [Jazor(Op.Import, "instance int32 System.Collections.Generic.IComparer<string>::Compare(string, string)", DifferentialCase = Case)]
    public static int Compare(object? comparer, string? left, string? right) =>
        RuntimeModule.CompareOrdinal(comparer, left, right);
}
