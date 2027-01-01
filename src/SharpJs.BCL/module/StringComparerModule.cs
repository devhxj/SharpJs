using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>内置字符串比较器按各自的单例身份参与直接调用、接口分派和集合操作。</summary>
/// <remarks>声明保留抽象基类的托管构造器，派生类仍可重写三个比较槽。</remarks>
[SharpJs.Web.Chunk("bcl/StringComparerModule.js")]
internal static class StringComparerModule
{
    private const string Case = "language:collections/OrdinalComparers.cs";

    [Jazor(Op.Import, "System.StringComparer System.StringComparer::get_Ordinal()",
        FactoryType = typeof(StringComparer), DifferentialCase = "Collections.DictOrdinal")]
    public static object Ordinal(string types) => StringComparerInstance(types, false);

    [Jazor(Op.Import, "System.StringComparer System.StringComparer::get_OrdinalIgnoreCase()",
        Note = "Single-scalar ordinal folding uses the host Unicode version.",
        FactoryType = typeof(StringComparer), DifferentialCase = "Collections.DictIgnoreCase")]
    public static object OrdinalIgnoreCase(string types) => StringComparerInstance(types, true);

    private static object? _invariantIgnoreCase;
    private static Intl.Collator? _invariantCollation;

    [Jazor(Op.Import, "System.StringComparer System.StringComparer::get_InvariantCultureIgnoreCase()",
        Note = "Invariant comparisons use the host ICU collation and Unicode version.",
        FactoryType = typeof(StringComparer), DifferentialCase = "OrdinalText.Invariant")]
    public static object InvariantIgnoreCase(string types)
    {
        if (_invariantIgnoreCase != null) return _invariantIgnoreCase;
        var comparer = JsRuntime.NewObject();
        MetadataModule.TagResult(comparer, types).BuiltinStringComparer = true;
        return _invariantIgnoreCase = comparer;
    }

    internal static bool UsesCollation(object? comparer) =>
        _invariantIgnoreCase != null && JsRuntime.StrictEquals(comparer, _invariantIgnoreCase);

    /// <summary>固定排序区域，避免浏览器首选语言改变比较结果。忽略大小写，保留重音差异。</summary>
    internal static int CompareInvariant(string left, string right)
    {
        var collation = _invariantCollation ??= new Intl.Collator("en", new Intl.CollatorOptions(Sensitivity: Intl.Sensitivity.Accent));
        return collation.Compare(left, right);
    }

    [Jazor(Op.Import, "instance bool System.StringComparer::Equals(string, string)", DifferentialCase = Case)]
    public static bool Equal(object? comparer, string? left, string? right) =>
        StringEquals(comparer, left, right);

    [Jazor(Op.Import, "instance int32 System.StringComparer::GetHashCode(string)", DifferentialCase = Case)]
    public static int Hash(object? comparer, string? value) =>
        StringHash(comparer, value);

    private static object? _ordinal, _ordinalIgnoreCase;

    /// <summary>两个序号比较器分别保留单例身份。查找、比较和散列使用相同的单字符大小写转换。</summary>
    private static unsafe object StringComparerInstance(string types, bool ignoreCase)
    {
        var value = ignoreCase ? _ordinalIgnoreCase : _ordinal;
        if (JsRuntime.IsNotNullish(value)) return value!;
        var comparer = JsRuntime.NewObject();
        var layout = MetadataModule.TagResult(comparer, types);
        layout.BuiltinStringComparer = true;
        if (ignoreCase)
        {
            layout.KeyNormalizer = JsRuntime.Function(&NormalizeKey);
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
    public static int Compare(object? comparer, string? left, string? right)
    {
        RuntimeModule.EnsureNotNull(comparer);
        if (JsRuntime.StrictEquals(left, right)) return 0;
        if (JsRuntime.IsNullish(left)) return -1;
        if (JsRuntime.IsNullish(right)) return 1;
        if (UsesCollation(comparer)) return CompareInvariant(left!, right!);
        bool ignoreCase = JsRuntime.IsNotNullish(MetadataModule.Read(comparer).KeyNormalizer);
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

    /// <summary>直接使用字符串表示，单独调用 StringComparer 时无需引用任意值类型的比较和散列。</summary>
    internal static bool StringEquals(object? comparer, object? left, object? right)
    {
        RuntimeModule.EnsureNotNull(comparer);
        if (UsesCollation(comparer))
            return JsRuntime.StrictEquals(left, right) || JsRuntime.IsNotNullish(left) && JsRuntime.IsNotNullish(right) &&
                CompareInvariant(JsRuntime.ObjectText(left), JsRuntime.ObjectText(right)) == 0;
        return JsRuntime.IsNotNullish(MetadataModule.Read(comparer).KeyNormalizer)
            ? JsRuntime.StrictEquals(NormalizeKey(left), NormalizeKey(right)) : JsRuntime.StrictEquals(left, right);
    }

    internal static int StringHash(object? comparer, object? value)
    {
        RuntimeModule.EnsureNotNull(comparer);
        if (JsRuntime.IsNullish(value)) throw new ArgumentNullException("obj");
        // Intl.Collator 不暴露 ICU 排序键。不能把简单大写当作等价键，例如规范组合和
        // 可忽略字符可能不同。统一进入一个桶，由相同比较器判等，保留相等必同散列的约定。
        if (UsesCollation(comparer)) return 0;
        if (JsRuntime.IsNotNullish(MetadataModule.Read(comparer).KeyNormalizer)) value = NormalizeKey(value);
        return HashCodeModule.TextHash(JsRuntime.ObjectText(value));
    }
}
