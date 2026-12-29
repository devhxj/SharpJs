using SharpJs.Bindings;
using SharpJs.Web;

namespace SharpJs.Runtime;

public static partial class RuntimeModule
{
    private const string ComparerCase = "language:generics/ComparerDispatch.cs";
    private const string ObjectComparerCase = "language:collections/ComparerIdentity.cs";
    private static object? _comparers;
    private static object? _ordinal, _ordinalIgnoreCase;

    /// <summary>缓存闭合比较器的实例。类型对象有自己的身份，不能复用 typeof(T)。</summary>
    /// <remarks>缓存命中不再拆分类型列表。可赋值类型取自元数据，载荷来自原工厂的 T，
    /// 通过逆变接口访问时也不能改用调用方更窄的类型。</remarks>
    [Jazor(Op.Import, "System.Collections.Generic.EqualityComparer<T> System.Collections.Generic.EqualityComparer<T>::get_Default()",
        PassResultType = typeof(EqualityComparer<>), DifferentialCase = ComparerCase)]
    public static object EqualityComparerDefault(string types, string element)
    {
        var table = _comparers ??= JsRuntime.NewMonitorTable();
        var value = JsRuntime.LookupIdentity(table, types);
        if (JsRuntime.IsNotNullish(value)) return value!;
        var comparer = JsRuntime.NewObject();
        TagResult(comparer, types);
        JsRuntime.Set(comparer, "$comparison", element);
        JsRuntime.RecordIdentity(table, types, comparer);
        return comparer;
    }

    /// <summary>两个序号比较器分别保留单例身份。查找、比较和散列使用相同的单字符大小写转换。</summary>
    public static unsafe object StringComparerInstance(string types, bool ignoreCase)
    {
        var value = ignoreCase ? _ordinalIgnoreCase : _ordinal;
        if (JsRuntime.IsNotNullish(value)) return value!;
        var comparer = JsRuntime.NewObject();
        TagResult(comparer, types);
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
        JsRuntime.IsNullish(key) ? null : OrdinalUpper(JsRuntime.ObjectText(key));

    /// <summary>StringComparer 的空引用排序和 Equals 一致。Compare 返回首个差异，保留非单位的差值。</summary>
    public static int CompareOrdinal(object? comparer, string? left, string? right)
    {
        EnsureNotNull(comparer);
        if (JsRuntime.StrictEquals(left, right)) return 0;
        if (JsRuntime.IsNullish(left)) return -1;
        if (JsRuntime.IsNullish(right)) return 1;
        bool ignoreCase = JsRuntime.IsNotNullish(JsRuntime.Get(comparer, JsRuntime.KeyNormalizer));
        var a = ignoreCase ? OrdinalUpper(left!) : left!;
        var b = ignoreCase ? OrdinalUpper(right!) : right!;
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

    /// <summary>非泛型比较首先按引用短路。StringComparer 对非字符串调用原对象槽，默认比较器则检查 T。</summary>
    [Jazor(Op.Import, "instance bool System.Collections.IEqualityComparer::Equals(object, object)", DifferentialCase = ObjectComparerCase)]
    [Jazor(Op.Import, "instance bool System.StringComparer::Equals(object, object)", DifferentialCase = ObjectComparerCase)]
    public static bool ComparerObjectEquals(object? comparer, object? left, object? right)
    {
        EnsureNotNull(comparer);
        if (JsRuntime.StrictEquals(left, right)) return true;
        if (JsRuntime.IsNullish(left) || JsRuntime.IsNullish(right)) return false;
        if (JsRuntime.GetBoolean(comparer, "$ordinal"))
            return IsString(left) && IsString(right) ? OrdinalEquals(comparer, left, right) :
                FieldEquals(left, right, "System.Object");
        var tag = JsRuntime.GetText(comparer, "$comparison");
        return ValueEquals(ComparerArgument(left, tag), ComparerArgument(right, tag), tag);
    }

    [Jazor(Op.Import, "instance int32 System.Collections.IEqualityComparer::GetHashCode(object)", DifferentialCase = ObjectComparerCase)]
    [Jazor(Op.Import, "instance int32 System.StringComparer::GetHashCode(object)", DifferentialCase = ObjectComparerCase)]
    public static int ComparerObjectHash(object? comparer, object? value)
    {
        EnsureNotNull(comparer);
        if (JsRuntime.GetBoolean(comparer, "$ordinal"))
            return JsRuntime.IsNullish(value) || IsString(value) ? OrdinalHash(comparer, value) :
                ValueHash(value, "System.Object");
        if (JsRuntime.IsNullish(value)) return 0;
        var tag = JsRuntime.GetText(comparer, "$comparison");
        return ValueHash(ComparerArgument(value, tag), tag);
    }

    // Nullable<T> 非空时装箱成 T。仅拆开与声明载荷一致的箱，object 和接口参数仍传递箱本身。
    private static object? ComparerArgument(object? value, string tag)
    {
        if (IsBoxOf(value, tag)) return Clone(ReadBox(value));
        if (IsInstance(value, tag) is not null) return value;
        throw new ArgumentException(FrameworkResources.Argument_InvalidArgumentForComparison);
    }

    /// <summary>序号比较直接使用字符串表示，单独调用 StringComparer 时无需引用任意值类型的比较和散列。</summary>
    public static bool OrdinalEquals(object? comparer, object? left, object? right)
    {
        EnsureNotNull(comparer);
        return JsRuntime.IsNotNullish(JsRuntime.Get(comparer, JsRuntime.KeyNormalizer))
            ? JsRuntime.StrictEquals(NormalizeKey(left), NormalizeKey(right)) : JsRuntime.StrictEquals(left, right);
    }

    public static int OrdinalHash(object? comparer, object? value)
    {
        EnsureNotNull(comparer);
        if (JsRuntime.IsNullish(value)) throw new ArgumentNullException("obj");
        if (JsRuntime.IsNotNullish(JsRuntime.Get(comparer, JsRuntime.KeyNormalizer))) value = NormalizeKey(value);
        return TextHash(JsRuntime.ObjectText(value));
    }

    /// <summary>Enumerable 与 Span 的线性查找共享默认、内置载体和用户接口三种比较方式。</summary>
    private static bool MatchesElement(object? value, object? item, string tag, object? comparer, string? equals)
    {
        if (JsRuntime.IsNullish(comparer)) return ValueEquals(value, item, tag);
        if (JsRuntime.IsNotNullish(equals) && IsFunction(JsRuntime.Get(comparer, equals!)))
            return JsRuntime.Truthy(JsRuntime.InvokeMethod2(comparer, equals!, ValueArgument(value), ValueArgument(item)));
        return EqualityComparerEquals(comparer, value, item, tag);
    }

    /// <summary>用户实现由虚槽接收原实参。载体在所有实参求值后才检查接收者。</summary>
    [Jazor(Op.Import, "instance bool System.Collections.Generic.EqualityComparer<T>::Equals(T, T)",
        PassEqualityType = "T", Optimize = "__arg2 === __arg3", DifferentialCase = "language:generics/ScalarComparers.cs")]
    [Jazor(Op.Import, "instance bool System.Collections.Generic.IEqualityComparer<T>::Equals(T, T)",
        PassEqualityType = "T", DifferentialCase = ComparerCase)]
    public static bool EqualityComparerEquals(object? comparer, object? left, object? right, string tag)
    {
        EnsureNotNull(comparer);
        if (JsRuntime.GetBoolean(comparer, "$ordinal")) return OrdinalEquals(comparer, left, right);
        return ValueEquals(left, right, JsRuntime.GetText(comparer, "$comparison") ?? tag);
    }

    [Jazor(Op.Import, "instance int32 System.Collections.Generic.EqualityComparer<T>::GetHashCode(T)",
        PassHashType = "T", Optimize = "__arg2 | 0", DifferentialCase = "language:generics/ScalarComparers.cs")]
    [Jazor(Op.Import, "instance int32 System.Collections.Generic.IEqualityComparer<T>::GetHashCode(T)",
        PassHashType = "T", DifferentialCase = ComparerCase)]
    public static int EqualityComparerHash(object? comparer, object? value, string tag)
    {
        EnsureNotNull(comparer);
        if (JsRuntime.GetBoolean(comparer, "$ordinal")) return OrdinalHash(comparer, value);
        return ValueHash(value, JsRuntime.GetText(comparer, "$comparison") ?? tag);
    }
}
