using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>序号比较器按各自的单例身份参与直接调用、接口分派和集合操作。</summary>
/// <remarks>声明保留抽象基类的托管构造器，派生类仍可重写三个比较槽。</remarks>
[SharpJs.Web.ESModule("bcl/StringComparerModule.js")]
internal static class StringComparerModule
{
    private const string Case = "language:collections/OrdinalComparers.cs";

    [Jazor(Op.Import, "System.StringComparer System.StringComparer::get_Ordinal()",
        PassResultType = typeof(StringComparer), DifferentialCase = "Collections.DictOrdinal")]
    public static object Ordinal(string types) => StringComparerInstance(types, false);

    [Jazor(Op.Import, "System.StringComparer System.StringComparer::get_OrdinalIgnoreCase()",
        Note = "Single-scalar ordinal folding uses the host Unicode version.",
        PassResultType = typeof(StringComparer), DifferentialCase = "Collections.DictIgnoreCase")]
    public static object OrdinalIgnoreCase(string types) => StringComparerInstance(types, true);

    [Jazor(Op.Import, "instance bool System.StringComparer::Equals(string, string)", DifferentialCase = Case)]
    public static bool Equal(object? comparer, string? left, string? right) =>
        OrdinalEquals(comparer, left, right);

    [Jazor(Op.Import, "instance int32 System.StringComparer::GetHashCode(string)", DifferentialCase = Case)]
    public static int Hash(object? comparer, string? value) =>
        OrdinalHash(comparer, value);

    private static object? _ordinal, _ordinalIgnoreCase;

    /// <summary>两个序号比较器分别保留单例身份。查找、比较和散列使用相同的单字符大小写转换。</summary>
    private static unsafe object StringComparerInstance(string types, bool ignoreCase)
    {
        var value = ignoreCase ? _ordinalIgnoreCase : _ordinal;
        if (JsRuntime.IsNotNullish(value)) return value!;
        var comparer = JsRuntime.NewObject();
        CollectionModule.TagResult(comparer, types);
        JsRuntime.SetBoolean(comparer, "$ordinal", true);
        if (ignoreCase)
        {
            JsRuntime.Set(comparer, JsRuntime.KeyNormalizer, JsRuntime.Function(&NormalizeKey));
            _ordinalIgnoreCase = comparer;
        }
        else _ordinal = comparer;
        return comparer;
    }

    // HashSet<string> 可以存放 null。字典的非空检查由查找入口先行完成。
    private static object? NormalizeKey(object? key) =>
        JsRuntime.IsNullish(key) ? null : StringModule.OrdinalUpper(JsRuntime.ObjectText(key));

    /// <summary>StringComparer 的空引用排序和 Equals 一致。Compare 返回首个差异，保留非单位的差值。</summary>
    [Jazor(Op.Import, "instance int32 System.StringComparer::Compare(string, string)", DifferentialCase = Case)]
    [Jazor(Op.Import, "instance int32 System.Collections.Generic.IComparer<string>::Compare(string, string)", DifferentialCase = Case)]
    public static int Compare(object? comparer, string? left, string? right)
    {
        RuntimeModule.EnsureNotNull(comparer);
        if (JsRuntime.StrictEquals(left, right)) return 0;
        if (JsRuntime.IsNullish(left)) return -1;
        if (JsRuntime.IsNullish(right)) return 1;
        bool ignoreCase = JsRuntime.IsNotNullish(JsRuntime.Get(comparer, JsRuntime.KeyNormalizer));
        var a = ignoreCase ? StringModule.OrdinalUpper(left!) : left!;
        var b = ignoreCase ? StringModule.OrdinalUpper(right!) : right!;
        int lengthA = JsRuntime.StringLength(a), lengthB = JsRuntime.StringLength(b);
        int i = 0;
        while (i < lengthA && i < lengthB)
        {
            int x = JsRuntime.StringCharCodeAt(a, i);
            int y = JsRuntime.StringCharCodeAt(b, i);
            if (ignoreCase)
            {
                // 有效代理对按标量比较。单独的代理项仍是一个 UTF-16 代码单元。
                bool pairA = IsSurrogatePair(a, i, x, lengthA);
                bool pairB = IsSurrogatePair(b, i, y, lengthB);
                if (pairA != pairB) return pairA ? 1 : -1;
                if (pairA)
                {
                    i++;
                    int difference = (x - y) * 1024 + JsRuntime.StringCharCodeAt(a, i) - JsRuntime.StringCharCodeAt(b, i);
                    if (difference != 0) return difference;
                }
            }
            if (x != y) return x - y;
            i++;
        }
        // CoreCLR 的 Ordinal 先读取首两个单元，包括字符串结束位置的零单元。
        if (!ignoreCase && i < 2 && lengthA != lengthB)
        {
            int delta = i < lengthA ? JsRuntime.StringCharCodeAt(a, i) : -JsRuntime.StringCharCodeAt(b, i);
            if (delta != 0) return delta;
        }
        return lengthA - lengthB;
    }

    private static bool IsSurrogatePair(string text, int index, int first, int length) =>
        first is >= 0xd800 and <= 0xdbff && index + 1 < length &&
        JsRuntime.StringCharCodeAt(text, index + 1) is >= 0xdc00 and <= 0xdfff;

    /// <summary>序号比较直接使用字符串表示，单独调用 StringComparer 时无需引用任意值类型的比较和散列。</summary>
    internal static bool OrdinalEquals(object? comparer, object? left, object? right)
    {
        RuntimeModule.EnsureNotNull(comparer);
        return JsRuntime.IsNotNullish(JsRuntime.Get(comparer, JsRuntime.KeyNormalizer))
            ? JsRuntime.StrictEquals(NormalizeKey(left), NormalizeKey(right)) : JsRuntime.StrictEquals(left, right);
    }

    internal static int OrdinalHash(object? comparer, object? value)
    {
        RuntimeModule.EnsureNotNull(comparer);
        if (JsRuntime.IsNullish(value)) throw new ArgumentNullException("obj");
        if (JsRuntime.IsNotNullish(JsRuntime.Get(comparer, JsRuntime.KeyNormalizer))) value = NormalizeKey(value);
        return HashCodeModule.TextHash(JsRuntime.ObjectText(value));
    }
}
