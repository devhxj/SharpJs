// Adapted from Jazor ECMAScript/internal/Intl.cs by scripts/csharp/sync-ecmascript.cs.
namespace SharpJs.Web;

/// <summary>
/// JavaScript ECMA-402 <c>Intl</c> host and its locale-aware formatting constructors.
/// JavaScript ECMA-402 <c>Intl</c> 宿主及其本地化格式化构造器。
/// </summary>
[Realm]
[Wire("Intl")]
public static class Intl
{
    /// <summary>
    /// Common JavaScript object shape returned by Intl <c>formatToParts()</c> APIs.
    /// This is not a runtime global; it models the part records produced by Intl host objects.
    /// Intl <c>formatToParts()</c> API 返回的通用 JavaScript 对象形状；不是运行时全局对象，而是 Intl 宿主生成的 part 记录模型。
    /// </summary>
    public sealed class FormatPart
    {
        /// <summary>Gets the semantic part type, such as <c>integer</c> or <c>currency</c>. 获取语义 part 类型，例如 <c>integer</c> 或 <c>currency</c>。</summary>
        [Wire("type")]
        public extern string Type { get; }

        /// <summary>Gets the localized text for this part. 获取此 part 的本地化文本。</summary>
        [Wire("value")]
        public extern string Value { get; }
    }

    /// <summary>
    /// JavaScript object shape returned by <c>Intl.ListFormat.prototype.formatToParts()</c>.
    /// <c>Intl.ListFormat.prototype.formatToParts()</c> 返回的 JavaScript 对象形状。
    /// </summary>
    public sealed class ListFormatPart
    {
        /// <summary>Gets the list part type, such as <c>element</c> or <c>literal</c>. 获取列表 part 类型，例如 <c>element</c> 或 <c>literal</c>。</summary>
        [Wire("type")]
        public extern string Type { get; }

        /// <summary>Gets the localized text for this part. 获取此 part 的本地化文本。</summary>
        [Wire("value")]
        public extern string Value { get; }
    }

    /// <summary>
    /// JavaScript object shape returned by Intl <c>formatRangeToParts()</c> APIs.
    /// In addition to <c>type</c> and <c>value</c>, the runtime exposes a <c>source</c> field telling whether a part came from the start range, end range, or a shared section.
    /// Intl <c>formatRangeToParts()</c> API 返回的 JavaScript 对象形状；除 <c>type</c>、<c>value</c> 外，运行时还通过 <c>source</c> 表示 part 来自起始、结束或共享区段。
    /// </summary>
    public sealed class RangeFormatPart
    {
        /// <summary>Gets the semantic part type. 获取语义 part 类型。</summary>
        [Wire("type")]
        public extern string Type { get; }

        /// <summary>Gets the localized text for this part. 获取此 part 的本地化文本。</summary>
        [Wire("value")]
        public extern string Value { get; }

        /// <summary>Gets whether this part comes from the start, end, or shared range section. 获取此 part 来自起始、结束或共享范围区段。</summary>
        [Wire("source")]
        public extern string Source { get; }
    }

    /// <summary>
    /// Canonicalizes a locale identifier using the JavaScript <c>Intl</c> host.
    /// 使用 JavaScript <c>Intl</c> 宿主规范化 locale 标识符。
    /// </summary>
    [Wire("getCanonicalLocales")]
    public static extern string[] GetCanonicalLocales(string locales);

    /// <summary>
    /// Canonicalizes a locale list using the JavaScript <c>Intl</c> host.
    /// Locale lists use <see cref="IEnumerable{T}"/> so C# sequence families map to JavaScript locale-list input.
    /// 使用 JavaScript <c>Intl</c> 宿主规范化 locale 列表；<see cref="IEnumerable{T}"/> 使 C# 序列族可映射到 JavaScript locale-list 输入。
    /// </summary>
    [Wire("getCanonicalLocales")]
    public static extern string[] GetCanonicalLocales(IEnumerable<string> locales);

    /// <summary>
    /// Returns values currently supported by the runtime for an ECMA-402 key such as <c>calendar</c>, <c>collation</c>, or <c>timeZone</c>.
    /// 返回运行时当前支持的 ECMA-402 键值，例如 <c>calendar</c>、<c>collation</c> 或 <c>timeZone</c>。
    /// </summary>
    [Wire("supportedValuesOf")]
    public static extern string[] SupportedValuesOf(string key);

    /// <summary>
    /// Specifies an <c>Intl.Collator</c> usage: <c>"sort"</c> or <c>"search"</c>.
    /// 指定 <c>Intl.Collator</c> 用途：<c>"sort"</c> 或 <c>"search"</c>。
    /// </summary>
    [String]
    public enum CollatorUsage
    {
        /// <summary>
        /// For sorting a list of strings.
        /// </summary>
        [Wire("sort")]
        Sort,

        /// <summary>
        /// For filtering a list of strings by testing each list item for a full-string match against a key. With &quot;search&quot;, the caller should only pay attention to whether compare() returns zero or non-zero and should not distinguish the non-zero return values from each other. That is, it is inappropriate to use &quot;search&quot; for sorting/ordering.
        /// </summary>
        [Wire("search")]
        Search
    }

    /// <summary>
    /// Selects locale matching: <c>"lookup"</c> or <c>"best fit"</c>.
    /// 选择本地化匹配算法：<c>"lookup"</c> 或 <c>"best fit"</c>。
    /// </summary>
    [String]
    public enum LocaleMatcher
    {
        /// <summary>
        /// 使用 RFC 4647 lookup 规则逐级回退匹配语言标签。
        /// </summary>
        [Wire("lookup")]
        Lookup,
        /// <summary>
        /// 由运行时选择最适合请求语言标签的可用 locale。
        /// </summary>
        [Wire("best fit")]
        BestFit
    }

    /// <summary>
    /// Controls uppercase/lowercase collation ordering.
    /// 控制大小写字母的排序顺序。
    /// </summary>
    [String]
    public enum CaseFirst
    {
        /// <summary>
        /// 其他排序条件相同时，大写字母排在小写字母之前。
        /// </summary>
        [Wire("upper")]
        Upper,
        /// <summary>
        /// 其他排序条件相同时，小写字母排在大写字母之前。
        /// </summary>
        [Wire("lower")]
        Lower,
        /// <summary>
        /// 不强制大小写排序优先级，使用当前 locale 的默认规则。
        /// </summary>
        [Wire("false")]
        False
    }

    /// <summary>
    /// Specifies collation sensitivity: base, accent, case, or variant.
    /// 指定比较敏感度级别：base、accent、case 或 variant。
    /// </summary>
    [String]
    public enum Sensitivity
    {
        /// <summary>
        /// Only strings that differ in base letters compare as unequal. Examples: a ≠ b, a = á, a = A. In the Unicode collation algorithm, this is equivalent to the primary strength level.
        /// </summary>
        [Wire("base")]
        Base,
        /// <summary>
        /// Only strings that differ in base letters or accents and other diacritic marks compare as unequal. Examples: a ≠ b, a ≠ á, a = A. In the Unicode collation algorithm, this is equivalent to the secondary strength level.
        /// </summary>
        [Wire("accent")]
        Accent,
        /// <summary>
        /// Only strings that differ in base letters or case compare as unequal. Examples: a ≠ b, a = á, a ≠ A. In the Unicode collation algorithm, this is equivalent to the primary strength level with case level handling.
        /// </summary>
        [Wire("case")]
        Case,
        /// <summary>
        /// Strings that differ in base letters, accents and other diacritic marks, or case compare as unequal. Other differences may also be taken into consideration. Examples: a ≠ b, a ≠ á, a ≠ A. In the Unicode collation algorithm, this is equivalent to the tertiary strength level.
        /// </summary>
        [Wire("variant")]
        Variant
    }

    /// <summary>
    /// Specifies a locale-specific collation algorithm supported by the JavaScript runtime.
    /// Omit the option to let locale defaults apply.
    /// 指定 JavaScript 运行时支持的 locale 特定排序算法；省略时使用 locale 默认规则。
    /// </summary>
    [String]
    public enum Collation
    {
        /// <summary>
        /// 按 Big5 汉字顺序比较。
        /// </summary>
        [Wire("big5han")]
        Big5han,
        /// <summary>
        /// 使用兼容排序规则。
        /// </summary>
        [Wire("compat")]
        Compat,
        /// <summary>
        /// 使用字典排序规则。
        /// </summary>
        [Wire("dict")]
        Dict,
        /// <summary>
        /// 按代码点直接排序。
        /// </summary>
        [Wire("direct")]
        Direct,
        /// <summary>
        /// 使用 Unicode 默认排序元素表规则。
        /// </summary>
        [Wire("ducet")]
        Ducet,
        /// <summary>
        /// 使用面向 Emoji 的排序规则。
        /// </summary>
        [Wire("emoji")]
        Emoji,
        /// <summary>
        /// 使用欧洲排序规则。
        /// </summary>
        [Wire("eor")]
        Eor,
        /// <summary>
        /// 按 GB2312 汉字顺序比较。
        /// </summary>
        [Wire("gb2312")]
        Gb2312,
        /// <summary>
        /// 使用电话簿排序规则。
        /// </summary>
        [Wire("phonebk")]
        Phonebk,
        /// <summary>
        /// 使用语音排序规则。
        /// </summary>
        [Wire("phonetic")]
        Phonetic,
        /// <summary>
        /// 按汉语拼音排序。
        /// </summary>
        [Wire("pinyin")]
        Pinyin,
        /// <summary>
        /// 使用改革后的语言排序规则。
        /// </summary>
        [Wire("reformed")]
        Reformed,
        /// <summary>
        /// 使用韩语初声搜索排序规则。
        /// </summary>
        [Wire("searchjl")]
        Searchjl,
        /// <summary>
        /// 按汉字笔画排序。
        /// </summary>
        [Wire("stroke")]
        Stroke,
        /// <summary>
        /// 使用该语言的传统排序规则。
        /// </summary>
        [Wire("trad")]
        Trad,
        /// <summary>
        /// 使用 Unicode 汉字排序规则。
        /// </summary>
        [Wire("unihan")]
        Unihan,
        /// <summary>
        /// 按注音符号排序。
        /// </summary>
        [Wire("zhuyin")]
        Zhuyin
    }

    /// <summary>
    /// Configuration for <c>Intl.Collator</c> string comparison, sorting, or searching.
    /// <c>Intl.Collator</c> 字符串比较、排序或搜索的配置。
    /// </summary>
    /// <param name="Usage">Sort or search intent. 排序或搜索用途。</param>
    /// <param name="LocaleMatcher">Locale selection algorithm. locale 选择算法。</param>
    /// <param name="Numeric">Whether digit runs compare numerically. 数字串是否按数值比较。</param>
    /// <param name="CaseFirst">Uppercase/lowercase ordering preference. 大小写排序优先级。</param>
    /// <param name="Sensitivity">Base, accent, case, or variant sensitivity. base、accent、case 或 variant 敏感度。</param>
    /// <param name="Collation">Locale-specific collation algorithm. locale 特定排序算法。</param>
    /// <param name="IgnorePunctuation">Whether punctuation participates in comparison. 标点是否参与比较。</param>
    [Shape]
    public class CollatorOptions(
        CollatorUsage? Usage = null,
        LocaleMatcher? LocaleMatcher = null,
        bool? Numeric = null,
        CaseFirst? CaseFirst = null,
        Sensitivity? Sensitivity = null,
        Collation? Collation = null,
        bool? IgnorePunctuation = null)
    {
        [Wire("usage")] public CollatorUsage? Usage { get; init; } = Usage;
        [Wire("localeMatcher")] public LocaleMatcher? LocaleMatcher { get; init; } = LocaleMatcher;
        [Wire("numeric")] public bool? Numeric { get; init; } = Numeric;
        [Wire("caseFirst")] public CaseFirst? CaseFirst { get; init; } = CaseFirst;
        [Wire("sensitivity")] public Sensitivity? Sensitivity { get; init; } = Sensitivity;
        [Wire("collation")] public Collation? Collation { get; init; } = Collation;
        [Wire("ignorePunctuation")] public bool? IgnorePunctuation { get; init; } = IgnorePunctuation;
    }

    /// <summary>
    /// Resolved runtime options returned by <c>Intl.Collator.prototype.resolvedOptions()</c>.
    /// <c>Intl.Collator.prototype.resolvedOptions()</c> 返回的运行时解析后选项。
    /// </summary>
    /// <param name="Locale">Resolved locale. 解析后的 locale。</param>
    /// <param name="usage">Resolved usage. 解析后的用途。</param>
    /// <param name="sensitivity">Resolved sensitivity. 解析后的敏感度。</param>
    /// <param name="ignorePunctuation">Resolved punctuation handling. 解析后的标点处理方式。</param>
    /// <param name="collation">Resolved collation. 解析后的排序规则。</param>
    /// <param name="caseFirst">Resolved case ordering. 解析后的大小写排序。</param>
    /// <param name="numeric">Resolved numeric comparison setting. 解析后的数值比较设置。</param>
    [Shape]
    public class ResolvedCollatorOptions(
        string Locale,
        CollatorUsage usage,
        Sensitivity sensitivity,
        bool ignorePunctuation,
        Collation collation,
        CaseFirst caseFirst,
        bool numeric)
    {
        [Wire("locale")] public string Locale { get; init; } = Locale;
        [Wire("usage")] public CollatorUsage usage { get; init; } = usage;
        [Wire("sensitivity")] public Sensitivity sensitivity { get; init; } = sensitivity;
        [Wire("ignorePunctuation")] public bool ignorePunctuation { get; init; } = ignorePunctuation;
        [Wire("collation")] public Collation collation { get; init; } = collation;
        [Wire("caseFirst")] public CaseFirst caseFirst { get; init; } = caseFirst;
        [Wire("numeric")] public bool numeric { get; init; } = numeric;
    }

    /// <summary>JavaScript <c>Intl.Collator</c> constructor host. JavaScript <c>Intl.Collator</c> 构造器宿主。</summary>
    [Wire("Collator")]
    public class Collator
    {
        /// <summary>
        /// Gets JavaScript <c>Intl.Collator.prototype</c> object.
        /// Keeping this on the constructor host preserves the recognizable runtime host boundary.
        /// 获取 JavaScript <c>Intl.Collator.prototype</c> 对象；保留在构造器宿主上可维持可辨识的运行时宿主边界。
        /// </summary>
        [Wire("prototype")]
        public extern static Collator Prototype { get; }

        /// <summary>Creates a collator using the runtime default locale and options. 使用运行时默认 locale 和选项创建比较器。</summary>
        public extern Collator();

        /// <summary>
        /// Creates a collator for a locale identifier. 为 locale 标识符创建比较器。
        /// </summary>
        public extern Collator(string locales);

        /// <summary>Creates a collator for a locale list. 为 locale 列表创建比较器。</summary>
        public extern Collator(IEnumerable<string> locales);

        /// <summary>
        /// C# convenience overload for JavaScript form that omits <c>locales</c> and supplies options only.
        /// This exists because C# cannot naturally express an omitted leading optional argument at construction sites.
        /// JavaScript 形式中省略 <c>locales</c>、仅提供 options 的 C# 便利重载；C# 无法在构造调用中自然表达省略前导可选参数。
        /// </summary>
        [Snippet("new Intl.Collator(void 0, __arg1)")] public extern Collator(CollatorOptions options);

        /// <summary>Creates a collator for a locale and options. 为 locale 和 options 创建比较器。</summary>
        public extern Collator(string locales, CollatorOptions options);

        /// <summary>Creates a collator for a locale list and options. 为 locale 列表和 options 创建比较器。</summary>
        public extern Collator(IEnumerable<string> locales, CollatorOptions options);

        /// <summary>Returns supported locales from one locale identifier. 从单个 locale 标识符返回受支持 locale。</summary>
        /// <summary>Returns supported locales for a locale identifier. 返回单个 locale 标识符受支持的 locale。</summary>
        [Wire("supportedLocalesOf")]
        public static extern string[] SupportedLocalesOf(string locales);

        /// <summary>Returns supported locales from a locale list. 从 locale 列表返回受支持 locale。</summary>
        /// <summary>Returns supported locales for a locale list. 返回 locale 列表中受支持的 locale。</summary>
        [Wire("supportedLocalesOf")]
        public static extern string[] SupportedLocalesOf(IEnumerable<string> locales);

        /// <summary>Returns locales supported under the supplied collation options. 返回给定比较选项下受支持的 locale。</summary>
        [Wire("supportedLocalesOf")]
        public static extern string[] SupportedLocalesOf(string locales, CollatorOptions options);

        /// <summary>Returns a locale-list subset supported under the supplied collation options. 返回给定比较选项下受支持的 locale 列表子集。</summary>
        [Wire("supportedLocalesOf")]
        public static extern string[] SupportedLocalesOf(IEnumerable<string> locales, CollatorOptions options);

        /// <summary>Compares two strings using resolved locale collation rules. 使用解析后的 locale 排序规则比较两个字符串。</summary>
        [Wire("compare")]
        public virtual extern Number Compare(string x, string y);

        /// <summary>Returns the runtime-resolved options. 返回运行时解析后的选项。</summary>
        [Wire("resolvedOptions")]
        public virtual extern ResolvedCollatorOptions ResolvedOptions();
    }

    /// <summary>Output style for <c>Intl.NumberFormat</c>. <c>Intl.NumberFormat</c> 的输出样式。</summary>
    [String]
    public enum NumberFormatOptionsStyle
    {
        /// <summary>
        /// For plain number formatting.
        /// </summary>
        [Wire("decimal")]
        Decimal,  // 十进制格式（默认数字格式）
        /// <summary>
        /// For percent formatting.
        /// </summary>
        [Wire("percent")]
        Percent,  // 百分比格式（如 0.5 → "50%"）
        /// <summary>
        /// For currency formatting.
        /// </summary>
        [Wire("currency")]
        Currency,  // 货币格式（如 1000 → "$1,000.00"）
        /// <summary>
        /// For unit formatting.
        /// </summary>
        [Wire("unit")]
        Unit
    }

    /// <summary>Currency display form for <c>Intl.NumberFormat</c>. <c>Intl.NumberFormat</c> 的货币显示形式。</summary>
    [String]
    public enum NumberFormatOptionsCurrencyDisplay
    {
        /// <summary>
        /// Use the ISO currency code.
        /// </summary>
        [Wire("code")]
        Code,
        /// <summary>
        /// Use a localized currency symbol such as €.
        /// </summary>
        [Wire("symbol")]
        Symbol,
        /// <summary>
        /// Use a narrow format symbol (&quot;$100&quot; rather than &quot;US$100&quot;).
        /// </summary>
        [Wire("narrowSymbol")]
        NarrowSymbol,
        /// <summary>
        /// Use a localized currency name such as &quot;dollar&quot;.
        /// </summary>
        [Wire("name")]
        Name
    }

    /// <summary>Currency-sign treatment for <c>Intl.NumberFormat</c>. <c>Intl.NumberFormat</c> 的货币符号处理方式。</summary>
    [String]
    public enum NumberFormatCurrencySign
    {
        /// <summary>
        /// 使用常规的本地化货币正负号格式。
        /// </summary>
        [Wire("standard")]
        Standard,
        /// <summary>
        /// 使用财务记账形式表示负金额，例如括号；具体形式取决于 locale。
        /// </summary>
        [Wire("accounting")]
        Accounting
    }

    /// <summary>Number notation style for <c>Intl.NumberFormat</c>. <c>Intl.NumberFormat</c> 的数值记法样式。</summary>
    [String]
    public enum NumberFormatNotation
    {
        /// <summary>
        /// Plain number formatting.
        /// </summary>
        [Wire("standard")]
        Standard,
        /// <summary>
        /// Return the order-of-magnitude for formatted number.
        /// </summary>
        [Wire("scientific")]
        Scientific,
        /// <summary>
        /// Return the exponent of ten when divisible by three.
        /// </summary>
        [Wire("engineering")]
        Engineering,
        /// <summary>
        /// String representing exponent; defaults to using the &quot;short&quot; form.
        /// </summary>
        [Wire("compact")]
        Compact
    }

    /// <summary>Display width for compact notation. 紧凑记法的显示宽度。</summary>
    [String]
    public enum CompactDisplay
    {
        /// <summary>
        /// 使用缩写的紧凑计数名称，例如 M。
        /// </summary>
        [Wire("short")]
        Short,
        /// <summary>
        /// 使用完整的紧凑计数名称，例如本地化的 million。
        /// </summary>
        [Wire("long")]
        Long
    }

    /// <summary>Sign display policy for <c>Intl.NumberFormat</c>. <c>Intl.NumberFormat</c> 的符号显示策略。</summary>
    [String]
    public enum NumberFormatSignDisplay
    {
        /// <summary>
        /// Sign display for negative numbers only, including negative zero.
        /// </summary>
        [Wire("auto")]
        Auto,
        /// <summary>
        /// Never display sign.
        /// </summary>
        [Wire("never")]
        Never,
        /// <summary>
        /// Always display sign.
        /// </summary>
        [Wire("always")]
        Always,
        /// <summary>
        /// Sign display for positive and negative numbers, but not zero.
        /// </summary>
        [Wire("exceptZero")]
        ExceptZero,
        /// <summary>
        /// Sign display for negative numbers only, excluding negative zero.
        /// </summary>
        [Wire("negative")]
        Negative
    }

    /// <summary>Grouping mode for <c>Intl.NumberFormat</c>. <c>Intl.NumberFormat</c> 的分组模式。</summary>
    [String]
    public enum NumberFormatUseGrouping
    {
        /// <summary>
        /// Display grouping separators based on the locale preference, which may also be dependent on the currency.
        /// </summary>
        [Wire("auto")]
        Auto,
        /// <summary>
        /// Display grouping separators even if the locale prefers otherwise.
        /// </summary>
        [Wire("always")]
        Always,
        /// <summary>
        /// Display grouping separators when there are at least 2 digits in a group.
        /// </summary>
        [Wire("min2")]
        Min2
    }

    /// <summary>Rounding algorithm for ECMA-402 formatting. ECMA-402 格式化舍入算法。</summary>
    [String]
    public enum RoundingMode
    {
        /// <summary>
        /// Round toward +∞. Positive values round up. Negative values round &quot;more positive&quot;.
        /// </summary>
        [Wire("ceil")]
        Ceil,
        /// <summary>
        /// Round toward -∞. Positive values round down. Negative values round &quot;more negative&quot;.
        /// </summary>
        [Wire("floor")]
        Floor,
        /// <summary>
        /// Round away from 0. The magnitude of the value is always increased by rounding. Positive values round up. Negative values round &quot;more negative&quot;.
        /// </summary>
        [Wire("expand")]
        Expand,
        /// <summary>
        /// Round toward 0. This magnitude of the value is always reduced by rounding. Positive values round down. Negative values round &quot;less negative&quot;.
        /// </summary>
        [Wire("trunc")]
        Trunc,
        /// <summary>
        /// Ties toward +∞. Values above the half-increment round like &quot;ceil&quot; (towards +∞), and below like &quot;floor&quot; (towards -∞). On the half-increment, values round like &quot;ceil&quot;.
        /// </summary>
        [Wire("halfCeil")]
        HalfCeil,
        /// <summary>
        /// Ties toward -∞. Values above the half-increment round like &quot;ceil&quot; (towards +∞), and below like &quot;floor&quot; (towards -∞). On the half-increment, values round like &quot;floor&quot;.
        /// </summary>
        [Wire("halfFloor")]
        HalfFloor,
        /// <summary>
        /// Ties away from 0. Values above the half-increment round like &quot;expand&quot; (away from zero), and below like &quot;trunc&quot; (towards 0). On the half-increment, values round like &quot;expand&quot;.
        /// </summary>
        [Wire("halfExpand")]
        HalfExpand,
        /// <summary>
        /// Ties toward 0. Values above the half-increment round like &quot;expand&quot; (away from zero), and below like &quot;trunc&quot; (towards 0). On the half-increment, values round like &quot;trunc&quot;.
        /// </summary>
        [Wire("halfTrunc")]
        HalfTrunc,
        /// <summary>
        /// Ties towards the nearest even integer. Values above the half-increment round like &quot;expand&quot; (away from zero), and below like &quot;trunc&quot; (towards 0). On the half-increment values round towards the nearest even digit.
        /// </summary>
        [Wire("halfEven")]
        HalfEven
    }

    /// <summary>Priority when fraction and significant-digit options coexist. 小数位和有效位选项共存时的优先级。</summary>
    [String]
    public enum RoundingPriority
    {
        /// <summary>
        /// The result from the significant digits property is used.
        /// </summary>
        [Wire("auto")]
        Auto,
        /// <summary>
        /// The result from the property that results in more precision is used.
        /// </summary>
        [Wire("morePrecision")]
        MorePrecision,
        /// <summary>
        /// The result from the property that results in less precision is used.
        /// </summary>
        [Wire("lessPrecision")]
        LessPrecision
    }

    /// <summary>Trailing-zero display policy. 尾随零显示策略。</summary>
    [String]
    public enum TrailingZeroDisplay
    {
        /// <summary>
        /// Keep trailing zeros according to minimumFractionDigits and minimumSignificantDigits.
        /// </summary>
        [Wire("auto")]
        Auto,
        /// <summary>
        /// Remove the fraction digits if they are all zero. This is the same as &quot;auto&quot; if any of the fraction digits is non-zero.
        /// </summary>
        [Wire("stripIfInteger")]
        StripIfInteger
    }

    /// <summary>Configuration object for <c>Intl.NumberFormat</c>. <c>Intl.NumberFormat</c> 的配置对象。</summary>
        /// <summary>
        /// JavaScript accepts Boolean and string modes here.
        /// The union keeps the public host close to the runtime surface without forcing callers through CLR-only helper wrappers.
        /// JavaScript 在此接受布尔值和字符串模式；联合类型使公开宿主接近运行时表面，无需调用方通过仅 CLR 的辅助包装器。
        /// </summary>
    [Shape]
    public class NumberFormatOptions(
        LocaleMatcher? LocaleMatcher = null,
        string? NumberingSystem = null,
        NumberFormatOptionsStyle? Style = null,
        string? Currency = null,
        NumberFormatOptionsCurrencyDisplay? CurrencyDisplay = null,
        NumberFormatCurrencySign? CurrencySign = null,
        string? Unit = null,
        LongShortNarrow? UnitDisplay = null,
        NumberFormatNotation? Notation = null,
        CompactDisplay? CompactDisplay = null,
        IntlUseGrouping? UseGrouping = null,
        NumberFormatSignDisplay? SignDisplay = null,
        Number? MinimumIntegerDigits = null,
        Number? MinimumFractionDigits = null,
        Number? MaximumFractionDigits = null,
        Number? MinimumSignificantDigits = null,
        Number? MaximumSignificantDigits = null,
        Number? RoundingIncrement = null,
        RoundingMode? RoundingMode = null,
        RoundingPriority? RoundingPriority = null,
        TrailingZeroDisplay? TrailingZeroDisplay = null)
    {
        [Wire("localeMatcher")] public LocaleMatcher? LocaleMatcher { get; init; } = LocaleMatcher;
        [Wire("numberingSystem")] public string? NumberingSystem { get; init; } = NumberingSystem;
        [Wire("style")] public NumberFormatOptionsStyle? Style { get; init; } = Style;
        [Wire("currency")] public string? Currency { get; init; } = Currency;
        [Wire("currencyDisplay")] public NumberFormatOptionsCurrencyDisplay? CurrencyDisplay { get; init; } = CurrencyDisplay;
        [Wire("currencySign")] public NumberFormatCurrencySign? CurrencySign { get; init; } = CurrencySign;
        [Wire("unit")] public string? Unit { get; init; } = Unit;
        [Wire("unitDisplay")] public LongShortNarrow? UnitDisplay { get; init; } = UnitDisplay;
        [Wire("notation")] public NumberFormatNotation? Notation { get; init; } = Notation;
        [Wire("compactDisplay")] public CompactDisplay? CompactDisplay { get; init; } = CompactDisplay;
        [Wire("useGrouping")] public IntlUseGrouping? UseGrouping { get; init; } = UseGrouping;
        [Wire("signDisplay")] public NumberFormatSignDisplay? SignDisplay { get; init; } = SignDisplay;
        [Wire("minimumIntegerDigits")] public Number? MinimumIntegerDigits { get; init; } = MinimumIntegerDigits;
        [Wire("minimumFractionDigits")] public Number? MinimumFractionDigits { get; init; } = MinimumFractionDigits;
        [Wire("maximumFractionDigits")] public Number? MaximumFractionDigits { get; init; } = MaximumFractionDigits;
        [Wire("minimumSignificantDigits")] public Number? MinimumSignificantDigits { get; init; } = MinimumSignificantDigits;
        [Wire("maximumSignificantDigits")] public Number? MaximumSignificantDigits { get; init; } = MaximumSignificantDigits;
        [Wire("roundingIncrement")] public Number? RoundingIncrement { get; init; } = RoundingIncrement;
        [Wire("roundingMode")] public RoundingMode? RoundingMode { get; init; } = RoundingMode;
        [Wire("roundingPriority")] public RoundingPriority? RoundingPriority { get; init; } = RoundingPriority;
        [Wire("trailingZeroDisplay")] public TrailingZeroDisplay? TrailingZeroDisplay { get; init; } = TrailingZeroDisplay;
    }

    /// <summary>Resolved options returned by <c>Intl.NumberFormat</c>. <c>Intl.NumberFormat</c> 返回的解析后选项。</summary>
    [Shape]
    public class ResolvedNumberFormatOptions(
        string Locale,
        string NumberingSystem,
        NumberFormatOptionsStyle Style,
        string? Currency,
        NumberFormatOptionsCurrencyDisplay? CurrencyDisplay,
        NumberFormatCurrencySign? CurrencySign,
        string? Unit,
        LongShortNarrow? UnitDisplay,
        Number MinimumIntegerDigits,
        Number MinimumFractionDigits,
        Number MaximumFractionDigits,
        Number? MinimumSignificantDigits,
        Number? MaximumSignificantDigits,
        IntlUseGrouping UseGrouping,
        NumberFormatNotation Notation,
        CompactDisplay? CompactDisplay,
        NumberFormatSignDisplay SignDisplay,
        Number RoundingIncrement,
        RoundingMode RoundingMode,
        RoundingPriority RoundingPriority,
        TrailingZeroDisplay TrailingZeroDisplay)
    {
        [Wire("locale")] public string Locale { get; init; } = Locale;
        [Wire("numberingSystem")] public string NumberingSystem { get; init; } = NumberingSystem;
        [Wire("style")] public NumberFormatOptionsStyle Style { get; init; } = Style;
        [Wire("currency")] public string? Currency { get; init; } = Currency;
        [Wire("currencyDisplay")] public NumberFormatOptionsCurrencyDisplay? CurrencyDisplay { get; init; } = CurrencyDisplay;
        [Wire("currencySign")] public NumberFormatCurrencySign? CurrencySign { get; init; } = CurrencySign;
        [Wire("unit")] public string? Unit { get; init; } = Unit;
        [Wire("unitDisplay")] public LongShortNarrow? UnitDisplay { get; init; } = UnitDisplay;
        [Wire("minimumIntegerDigits")] public Number MinimumIntegerDigits { get; init; } = MinimumIntegerDigits;
        [Wire("minimumFractionDigits")] public Number MinimumFractionDigits { get; init; } = MinimumFractionDigits;
        [Wire("maximumFractionDigits")] public Number MaximumFractionDigits { get; init; } = MaximumFractionDigits;
        [Wire("minimumSignificantDigits")] public Number? MinimumSignificantDigits { get; init; } = MinimumSignificantDigits;
        [Wire("maximumSignificantDigits")] public Number? MaximumSignificantDigits { get; init; } = MaximumSignificantDigits;
        [Wire("useGrouping")] public IntlUseGrouping UseGrouping { get; init; } = UseGrouping;
        [Wire("notation")] public NumberFormatNotation Notation { get; init; } = Notation;
        [Wire("compactDisplay")] public CompactDisplay? CompactDisplay { get; init; } = CompactDisplay;
        [Wire("signDisplay")] public NumberFormatSignDisplay SignDisplay { get; init; } = SignDisplay;
        [Wire("roundingIncrement")] public Number RoundingIncrement { get; init; } = RoundingIncrement;
        [Wire("roundingMode")] public RoundingMode RoundingMode { get; init; } = RoundingMode;
        [Wire("roundingPriority")] public RoundingPriority RoundingPriority { get; init; } = RoundingPriority;
        [Wire("trailingZeroDisplay")] public TrailingZeroDisplay TrailingZeroDisplay { get; init; } = TrailingZeroDisplay;
    }

    /// <summary>JavaScript <c>Intl.NumberFormat</c> constructor host. JavaScript <c>Intl.NumberFormat</c> 构造器宿主。</summary>
    [Wire("NumberFormat")]
    public sealed class NumberFormat : IFormatProvider
    {
        /// <summary>
        /// Gets JavaScript <c>Intl.NumberFormat.prototype</c> object.
        /// Keeping this on the constructor host preserves the recognizable runtime host boundary.
        /// 获取 JavaScript <c>Intl.NumberFormat.prototype</c> 对象；保留在构造器宿主上可维持可辨识的运行时宿主边界。
        /// </summary>
        [Wire("prototype")]
        public extern static NumberFormat Prototype { get; }

        /// <summary>Creates a number formatter using runtime defaults. 使用运行时默认设置创建数值格式化器。</summary>
        public extern NumberFormat();

        /// <summary>
        /// Creates a number formatter for a locale identifier. 为 locale 标识符创建数值格式化器。
        /// </summary>
        public extern NumberFormat(string locales);

        /// <summary>Creates a number formatter for a locale list. 为 locale 列表创建数值格式化器。</summary>
        public extern NumberFormat(IEnumerable<string> locales);

        /// <summary>
        /// C# convenience overload for JavaScript form that omits <c>locales</c> and supplies options only.
        /// This exists because C# cannot naturally express an omitted leading optional argument at construction sites.
        /// JavaScript 形式中省略 <c>locales</c>、仅提供 options 的 C# 便利重载；C# 无法自然表达省略前导可选参数。
        /// </summary>
        [Snippet("new Intl.NumberFormat(void 0, __arg1)")] public extern NumberFormat(NumberFormatOptions options);

        /// <summary>Creates a number formatter for a locale and options. 为 locale 和 options 创建数值格式化器。</summary>
        public extern NumberFormat(string locales, NumberFormatOptions options);

        /// <summary>Creates a number formatter for a locale list and options. 为 locale 列表和 options 创建数值格式化器。</summary>
        public extern NumberFormat(IEnumerable<string> locales, NumberFormatOptions options);

        /// <summary>Returns supported locales for a locale identifier. 返回单个 locale 标识符受支持的 locale。</summary>
        [Wire("supportedLocalesOf")]
        public static extern string[] SupportedLocalesOf(string locales);

        /// <summary>Returns supported locales for a locale list. 返回 locale 列表中受支持的 locale。</summary>
        [Wire("supportedLocalesOf")]
        public static extern string[] SupportedLocalesOf(IEnumerable<string> locales);

        /// <summary>Returns locales supported with number-format options. 返回数值格式选项下受支持的 locale。</summary>
        [Wire("supportedLocalesOf")]
        public static extern string[] SupportedLocalesOf(string locales, NumberFormatOptions options);

        /// <summary>Returns locale-list entries supported with number-format options. 返回数值格式选项下受支持的 locale 列表项。</summary>
        [Wire("supportedLocalesOf")]
        public static extern string[] SupportedLocalesOf(IEnumerable<string> locales, NumberFormatOptions options);

        /// <summary>Formats a JavaScript number as localized text. 将 JavaScript Number 格式化为本地化文本。</summary>
        [Wire("format")]
        public extern string Format(Number value);

        /// <summary>
        /// Formats a JavaScript bigint without forcing callers through a CLR number conversion that JavaScript itself does not require.
        /// 格式化 JavaScript BigInt，无需调用方执行 JavaScript 本身不要求的 CLR 数值转换。
        /// </summary>
        [Wire("format")]
        public extern string Format(BigInt value);

        /// <summary>
        /// Formats any JavaScript mathematical value accepted by <c>Intl.NumberFormat</c>.
        /// The union keeps the public host aligned with JavaScript's runtime coercion surface for numbers, bigints, and decimal strings.
        /// 格式化 <c>Intl.NumberFormat</c> 接受的任意 JavaScript 数学值；联合类型与 JavaScript 对 Number、BigInt、十进制字符串的运行时转换表面保持一致。
        /// </summary>
        [Wire("format")]
        public extern string Format(IntlNumberInput value);

        /// <summary>
        /// Returns the localized number as JavaScript part records instead of a single concatenated string.
        /// 将本地化 Number 返回为 JavaScript part 记录，而不是单个拼接字符串。
        /// </summary>
        [Wire("formatToParts")]
        public extern Array<FormatPart> FormatToParts(Number value);

        /// <summary>
        /// Returns the localized bigint as JavaScript part records instead of a single concatenated string.
        /// 将本地化 BigInt 返回为 JavaScript part 记录，而不是单个拼接字符串。
        /// </summary>
        [Wire("formatToParts")]
        public extern Array<FormatPart> FormatToParts(BigInt value);

        /// <summary>
        /// Returns the localized mathematical value as JavaScript part records instead of a single concatenated string.
        /// 将本地化数学值返回为 JavaScript part 记录，而不是单个拼接字符串。
        /// </summary>
        [Wire("formatToParts")]
        public extern Array<FormatPart> FormatToParts(IntlNumberInput value);

        /// <summary>
        /// Returns a localized string representing a numeric range.
        /// This stays on the <c>Intl.NumberFormat</c> host because JavaScript exposes it as an instance method there.
        /// 返回表示 Number 范围的本地化字符串；保留在 <c>Intl.NumberFormat</c> 宿主上，因为 JavaScript 将其公开为实例方法。
        /// </summary>
        [Wire("formatRange")]
        public extern string FormatRange(Number start, Number end);

        /// <summary>
        /// Returns a localized string representing a bigint range.
        /// 返回表示 BigInt 范围的本地化字符串。
        /// </summary>
        [Wire("formatRange")]
        public extern string FormatRange(BigInt start, BigInt end);

        /// <summary>
        /// Returns a localized string representing a JavaScript mathematical-value range.
        /// The union keeps the public host aligned with JavaScript's runtime coercion surface for numbers, bigints, and decimal strings.
        /// 返回表示 JavaScript 数学值范围的本地化字符串；联合类型与 JavaScript 对 Number、BigInt、十进制字符串的运行时转换表面保持一致。
        /// </summary>
        [Wire("formatRange")]
        public extern string FormatRange(IntlNumberInput start, IntlNumberInput end);

        /// <summary>
        /// Returns a localized numeric range as JavaScript part records instead of a single concatenated string.
        /// 将本地化 Number 范围返回为 JavaScript part 记录，而不是单个拼接字符串。
        /// </summary>
        [Wire("formatRangeToParts")]
        public extern Array<RangeFormatPart> FormatRangeToParts(Number start, Number end);

        /// <summary>
        /// Returns a localized bigint range as JavaScript part records instead of a single concatenated string.
        /// 将本地化 BigInt 范围返回为 JavaScript part 记录，而不是单个拼接字符串。
        /// </summary>
        [Wire("formatRangeToParts")]
        public extern Array<RangeFormatPart> FormatRangeToParts(BigInt start, BigInt end);

        /// <summary>
        /// Returns a localized mathematical-value range as JavaScript part records instead of a single concatenated string.
        /// 将本地化数学值范围返回为 JavaScript part 记录，而不是单个拼接字符串。
        /// </summary>
        [Wire("formatRangeToParts")]
        public extern Array<RangeFormatPart> FormatRangeToParts(IntlNumberInput start, IntlNumberInput end);

        /// <summary>Returns the runtime-resolved number-format options. 返回运行时解析后的数值格式选项。</summary>
        [Wire("resolvedOptions")]
        public extern ResolvedNumberFormatOptions ResolvedOptions();

        /// <summary>CLR <see cref="IFormatProvider"/> bridge; runtime behavior is JavaScript-host-defined. CLR <see cref="IFormatProvider"/> 桥接；运行时行为由 JavaScript 宿主定义。</summary>
        [Snippet("null")]
    public extern object? GetFormat(Type? formatType);
    }

    /// <summary>JavaScript <c>Intl.Locale</c> constructor host. JavaScript <c>Intl.Locale</c> 构造器宿主。</summary>
    [Wire("Locale")]
    public sealed class Locale
    {
        /// <summary>
        /// Gets JavaScript <c>Intl.Locale.prototype</c> object.
        /// Keeping this on the constructor host preserves the recognizable runtime host boundary.
        /// 获取 JavaScript <c>Intl.Locale.prototype</c> 对象；保留在构造器宿主上可维持可辨识的运行时宿主边界。
        /// </summary>
        [Wire("prototype")]
        public extern static Locale Prototype { get; }

        /// <summary>Creates a locale from a BCP 47 language tag. 从 BCP 47 语言标记创建 locale。</summary>
        public extern Locale(string tag);

        /// <summary>
        /// Creates a locale while overriding individual Unicode locale components through the JavaScript options bag.
        /// 通过 JavaScript options bag 覆盖单独的 Unicode locale 组件并创建 locale。
        /// </summary>
        public extern Locale(string tag, LocaleOptions options);

        /// <summary>Returns a locale expanded with likely subtags. 返回补充 likely subtags 的 locale。</summary>
        [Wire("maximize")]
        public extern Locale Maximize();

        /// <summary>
        /// Returns a locale with likely-subtag information removed where possible.
        /// This stays on the <c>Intl.Locale</c> host to match the JavaScript runtime object directly.
        /// 返回尽可能移除 likely-subtag 信息的 locale；保留在 <c>Intl.Locale</c> 宿主上以直接对应 JavaScript 运行时对象。
        /// </summary>
        [Wire("minimize")]
        public extern Locale Minimize();

        /// <summary>Gets the language subtag. 获取语言子标记。</summary>
        [Wire("language")]
        public extern string Language { get; }

        /// <summary>Gets the Unicode calendar extension, when present. 获取存在时的 Unicode calendar 扩展。</summary>
        [Wire("calendar")]
        public extern string? Calendar { get; }

        /// <summary>Gets the case-first collation extension, when present. 获取存在时的 case-first 排序扩展。</summary>
        [Wire("caseFirst")]
        public extern CaseFirst? CaseFirst { get; }

        /// <summary>Gets the collation extension, when present. 获取存在时的排序扩展。</summary>
        [Wire("collation")]
        public extern string? Collation { get; }

        /// <summary>
        /// Gets the canonical Unicode first-day identifier such as <c>mon</c> or <c>sun</c>.
        /// 获取规范 Unicode 首日标识符，例如 <c>mon</c> 或 <c>sun</c>。
        /// </summary>
        [Wire("firstDayOfWeek")]
        public extern string? FirstDayOfWeek { get; }

        /// <summary>Gets the hour-cycle extension, when present. 获取存在时的小时制扩展。</summary>
        [Wire("hourCycle")]
        public extern HourCycle? HourCycle { get; }

        /// <summary>Gets the script subtag, when present. 获取存在时的文字子标记。</summary>
        [Wire("script")]
        public extern string? Script { get; }

        /// <summary>
        /// Gets canonical variant subtags carried by this locale.
        /// JavaScript exposes the canonicalized variant sequence as a single string and omits it when no variants exist, so the C# projection stays nullable.
        /// 获取此 locale 携带的规范 variant 子标记；JavaScript 将规范化序列公开为单个字符串，无 variant 时省略，因此 C# 投影保持可空。
        /// </summary>
        [Wire("variants")]
        public extern string? Variants { get; }

        /// <summary>Gets the numbering-system extension, when present. 获取存在时的编号系统扩展。</summary>
        [Wire("numberingSystem")]
        public extern string? NumberingSystem { get; }

        /// <summary>Gets the numeric collation extension, when present. 获取存在时的数值排序扩展。</summary>
        [Wire("numeric")]
        public extern bool? Numeric { get; }

        /// <summary>Gets the region subtag, when present. 获取存在时的地区子标记。</summary>
        [Wire("region")]
        public extern string? Region { get; }

        /// <summary>Gets the locale base name without Unicode extension keywords. 获取不含 Unicode 扩展关键字的 locale 基本名称。</summary>
        [Wire("baseName")]
        public extern string BaseName { get; }

        /// <summary>
        /// Returns runtime-supported calendar identifiers for this locale.
        /// 返回此 locale 运行时支持的 calendar 标识符。
        /// </summary>
        [Wire("getCalendars")]
        public extern string[] GetCalendars();

        /// <summary>
        /// Returns runtime-supported collation identifiers for this locale.
        /// 返回此 locale 运行时支持的排序标识符。
        /// </summary>
        [Wire("getCollations")]
        public extern string[] GetCollations();

        /// <summary>
        /// Returns runtime-supported hour cycles for this locale.
        /// 返回此 locale 运行时支持的小时制。
        /// </summary>
        [Wire("getHourCycles")]
        public extern string[] GetHourCycles();

        /// <summary>
        /// Returns runtime-supported numbering systems for this locale.
        /// 返回此 locale 运行时支持的编号系统。
        /// </summary>
        [Wire("getNumberingSystems")]
        public extern string[] GetNumberingSystems();

        /// <summary>
        /// Returns runtime-supported time zones for this locale.
        /// 返回此 locale 运行时支持的时区。
        /// </summary>
        [Wire("getTimeZones")]
        public extern string[] GetTimeZones();

        /// <summary>
        /// Returns the JavaScript text-info record for this locale.
        /// 返回此 locale 的 JavaScript 文本信息记录。
        /// </summary>
        [Wire("getTextInfo")]
        public extern LocaleTextInfo GetTextInfo();

        /// <summary>
        /// Returns the JavaScript week-info record for this locale.
        /// 返回此 locale 的 JavaScript 周信息记录。
        /// </summary>
        [Wire("getWeekInfo")]
        public extern LocaleWeekInfo GetWeekInfo();

        /// <summary>Returns the canonical locale string. 返回规范 locale 字符串。</summary>
        [Wire("toString")]
        public extern override string ToString();
    }

    /// <summary>Unicode hour-cycle identifiers. Unicode 小时制标识符。</summary>
    [String]
    public enum HourCycle
    {
        /// <summary>
        /// 使用 0 到 11 的小时编号。
        /// </summary>
        [Wire("h11")]
        H11,
        /// <summary>
        /// 使用 1 到 12 的小时编号。
        /// </summary>
        [Wire("h12")]
        H12,
        /// <summary>
        /// 使用 0 到 23 的小时编号。
        /// </summary>
        [Wire("h23")]
        H23,
        /// <summary>
        /// 使用 1 到 24 的小时编号。
        /// </summary>
        [Wire("h24")]
        H24
    }

    /// <summary>
    /// JavaScript options bag for <c>Intl.Locale</c>.
    /// JavaScript <c>Intl.Locale</c> 的 options bag。
    /// </summary>
    [Shape]
    public class LocaleOptions(
        string? Language = null,
        string? Script = null,
        string? Region = null,
        string? Variants = null,
        string? Calendar = null,
        string? Collation = null,
        string? FirstDayOfWeek = null,
        HourCycle? HourCycle = null,
        CaseFirst? CaseFirst = null,
        bool? Numeric = null,
        string? NumberingSystem = null)
    {
        [Wire("language")] public string? Language { get; init; } = Language;
        [Wire("script")] public string? Script { get; init; } = Script;
        [Wire("region")] public string? Region { get; init; } = Region;
        [Wire("variants")] public string? Variants { get; init; } = Variants;
        [Wire("calendar")] public string? Calendar { get; init; } = Calendar;
        [Wire("collation")] public string? Collation { get; init; } = Collation;
        [Wire("firstDayOfWeek")] public string? FirstDayOfWeek { get; init; } = FirstDayOfWeek;
        [Wire("hourCycle")] public HourCycle? HourCycle { get; init; } = HourCycle;
        [Wire("caseFirst")] public CaseFirst? CaseFirst { get; init; } = CaseFirst;
        [Wire("numeric")] public bool? Numeric { get; init; } = Numeric;
        [Wire("numberingSystem")] public string? NumberingSystem { get; init; } = NumberingSystem;
    }

    /// <summary>
    /// JavaScript object shape returned by <c>Intl.Locale.prototype.getTextInfo()</c>.
    /// <c>Intl.Locale.prototype.getTextInfo()</c> 返回的 JavaScript 对象形状。
    /// </summary>
    public sealed class LocaleTextInfo
    {
        /// <summary>Gets text direction, such as <c>ltr</c> or <c>rtl</c>. 获取文本方向，例如 <c>ltr</c> 或 <c>rtl</c>。</summary>
        [Wire("direction")]
        public extern string Direction { get; }
    }

    /// <summary>
    /// JavaScript object shape returned by <c>Intl.Locale.prototype.getWeekInfo()</c>.
    /// <c>Intl.Locale.prototype.getWeekInfo()</c> 返回的 JavaScript 对象形状。
    /// </summary>
    public sealed class LocaleWeekInfo
    {
        /// <summary>Gets the locale first day of week. 获取 locale 一周的首日。</summary>
        [Wire("firstDay")]
        public extern string FirstDay { get; }

        /// <summary>Gets locale weekend day identifiers. 获取 locale 周末日标识符。</summary>
        [Wire("weekend")]
        public extern string[] Weekend { get; }
    }

    /// <summary>Date/time format-matching algorithm. 日期时间格式匹配算法。</summary>
    [String]
    public enum FormatMatcher
    {
        /// <summary>
        /// 由运行时选择最适合当前 locale 的日期格式匹配算法。
        /// </summary>
        [Wire("best fit")]
        BestFit,
        /// <summary>
        /// 使用规范定义的基本日期格式匹配算法。
        /// </summary>
        [Wire("basic")]
        Basic
    }

    /// <summary>Long, short, and narrow localized display widths. long、short 和 narrow 的本地化显示宽度。</summary>
    [String]
    public enum LongShortNarrow
    {
        /// <summary>
        /// E.g., Thursday
        /// </summary>
        [Wire("long")]
        Long,
        /// <summary>
        /// E.g., Thu
        /// </summary>
        [Wire("short")]
        Short,
        /// <summary>
        /// E.g., T. Two weekdays may have the same narrow style for some locales (e.g., both Tuesday's and Thursday's narrow styles are T in the en-US locale).
        /// </summary>
        [Wire("narrow")]
        Narrow
    }

    /// <summary>Numeric or two-digit date/time field style. 数值或两位数字的日期时间字段样式。</summary>
    [String]
    public enum NumericTwoDigit
    {
        /// <summary>
        /// 按一般数值宽度显示日期时间字段。
        /// </summary>
        [Wire("numeric")]
        Numeric,
        /// <summary>
        /// 将日期时间字段补齐为两位数字。
        /// </summary>
        [Wire("2-digit")]
        TwoDigit
    }

    /// <summary>Date/time preset style. 日期时间预设样式。</summary>
    [String]
    public enum DateTimeStyle
    {
        /// <summary>
        /// 使用最完整的本地化日期或时间格式。
        /// </summary>
        [Wire("full")]
        Full,
        /// <summary>
        /// 使用较完整的本地化日期或时间格式。
        /// </summary>
        [Wire("long")]
        Long,
        /// <summary>
        /// 使用中等长度的本地化日期或时间格式。
        /// </summary>
        [Wire("medium")]
        Medium,
        /// <summary>
        /// 使用紧凑的本地化日期或时间格式。
        /// </summary>
        [Wire("short")]
        Short
    }

    /// <summary>Time-zone name display style. 时区名称显示样式。</summary>
    [String]
    public enum TimeZoneName
    {
        /// <summary>
        /// Short localized form (e.g.: PST, GMT-8)
        /// </summary>
        [Wire("short")]
        Short,
        /// <summary>
        /// Long localized form (e.g., Pacific Standard Time, Nordamerikanische Westküsten-Normalzeit)
        /// </summary>
        [Wire("long")]
        Long,
        /// <summary>
        /// Short localized GMT format (e.g., GMT-8)
        /// </summary>
        [Wire("shortOffset")]
        ShortOffset,
        /// <summary>
        /// Long localized GMT format (e.g., GMT-08:00)
        /// </summary>
        [Wire("longOffset")]
        LongOffset,
        /// <summary>
        /// Short generic non-location format (e.g.: PT, Los Angeles Zeit).
        /// </summary>
        [Wire("shortGeneric")]
        ShortGeneric,
        /// <summary>
        /// Long generic non-location format (e.g.: Pacific Time, Nordamerikanische Westküstenzeit)
        /// </summary>
        [Wire("longGeneric")]
        LongGeneric
    }

    /// <summary>Fractional-second precision from one through three digits. 一至三位的小数秒精度。</summary>
    public enum FractionalSecondDigits
    {
        /// <summary>
        /// 显示一位小数秒。
        /// </summary>
        [Wire("1")]
        One = 1,
        /// <summary>
        /// 显示两位小数秒。
        /// </summary>
        [Wire("2")]
        Two = 2,
        /// <summary>
        /// 显示三位小数秒。
        /// </summary>
        [Wire("3")]
        Three = 3
    }

    /// <summary>Configuration object for <c>Intl.DateTimeFormat</c>. <c>Intl.DateTimeFormat</c> 的配置对象。</summary>
    [Shape]
    public class DateTimeFormatOptions(
        LocaleMatcher? LocaleMatcher = null,
        string? Calendar = null,
        string? NumberingSystem = null,
        LongShortNarrow? Weekday = null,
        LongShortNarrow? Era = null,
        NumericTwoDigit? Year = null,
        IntlMonthStyle? Month = null,
        NumericTwoDigit? Day = null,
        LongShortNarrow? DayPeriod = null,
        NumericTwoDigit? Hour = null,
        NumericTwoDigit? Minute = null,
        NumericTwoDigit? Second = null,
        FractionalSecondDigits? FractionalSecondDigits = null,
        TimeZoneName? TimeZoneName = null,
        FormatMatcher? FormatMatcher = null,
        bool? Hour12 = null,
        HourCycle? HourCycle = null,
        DateTimeStyle? DateStyle = null,
        DateTimeStyle? TimeStyle = null,
        string? TimeZone = null)
    {
        [Wire("localeMatcher")] public LocaleMatcher? LocaleMatcher { get; init; } = LocaleMatcher;
        [Wire("calendar")] public string? Calendar { get; init; } = Calendar;
        [Wire("numberingSystem")] public string? NumberingSystem { get; init; } = NumberingSystem;
        [Wire("weekday")] public LongShortNarrow? Weekday { get; init; } = Weekday;
        [Wire("era")] public LongShortNarrow? Era { get; init; } = Era;
        [Wire("year")] public NumericTwoDigit? Year { get; init; } = Year;
        [Wire("month")] public IntlMonthStyle? Month { get; init; } = Month;
        [Wire("day")] public NumericTwoDigit? Day { get; init; } = Day;
        [Wire("dayPeriod")] public LongShortNarrow? DayPeriod { get; init; } = DayPeriod;
        [Wire("hour")] public NumericTwoDigit? Hour { get; init; } = Hour;
        [Wire("minute")] public NumericTwoDigit? Minute { get; init; } = Minute;
        [Wire("second")] public NumericTwoDigit? Second { get; init; } = Second;
        [Wire("fractionalSecondDigits")] public FractionalSecondDigits? FractionalSecondDigits { get; init; } = FractionalSecondDigits;
        [Wire("timeZoneName")] public TimeZoneName? TimeZoneName { get; init; } = TimeZoneName;
        [Wire("formatMatcher")] public FormatMatcher? FormatMatcher { get; init; } = FormatMatcher;
        [Wire("hour12")] public bool? Hour12 { get; init; } = Hour12;
        [Wire("hourCycle")] public HourCycle? HourCycle { get; init; } = HourCycle;
        [Wire("dateStyle")] public DateTimeStyle? DateStyle { get; init; } = DateStyle;
        [Wire("timeStyle")] public DateTimeStyle? TimeStyle { get; init; } = TimeStyle;
        [Wire("timeZone")] public string? TimeZone { get; init; } = TimeZone;
    }

    /// <summary>Resolved options returned by <c>Intl.DateTimeFormat</c>. <c>Intl.DateTimeFormat</c> 返回的解析后选项。</summary>
    [Shape]
    public class ResolvedDateTimeFormatOptions(
        string Locale,
        string Calendar,
        string NumberingSystem,
        string TimeZone,
        HourCycle? HourCycle = null,
        bool? Hour12 = null,
        string? Weekday = null,
        string? Era = null,
        string? Year = null,
        string? Month = null,
        string? Day = null,
        string? DayPeriod = null,
        string? Hour = null,
        string? Minute = null,
        string? Second = null,
        Number? FractionalSecondDigits = null,
        string? TimeZoneName = null,
        DateTimeStyle? DateStyle = null,
        DateTimeStyle? TimeStyle = null)
    {
        [Wire("locale")] public string Locale { get; init; } = Locale;
        [Wire("calendar")] public string Calendar { get; init; } = Calendar;
        [Wire("numberingSystem")] public string NumberingSystem { get; init; } = NumberingSystem;
        [Wire("timeZone")] public string TimeZone { get; init; } = TimeZone;
        [Wire("hourCycle")] public HourCycle? HourCycle { get; init; } = HourCycle;
        [Wire("hour12")] public bool? Hour12 { get; init; } = Hour12;
        [Wire("weekday")] public string? Weekday { get; init; } = Weekday;
        [Wire("era")] public string? Era { get; init; } = Era;
        [Wire("year")] public string? Year { get; init; } = Year;
        [Wire("month")] public string? Month { get; init; } = Month;
        [Wire("day")] public string? Day { get; init; } = Day;
        [Wire("dayPeriod")] public string? DayPeriod { get; init; } = DayPeriod;
        [Wire("hour")] public string? Hour { get; init; } = Hour;
        [Wire("minute")] public string? Minute { get; init; } = Minute;
        [Wire("second")] public string? Second { get; init; } = Second;
        [Wire("fractionalSecondDigits")] public Number? FractionalSecondDigits { get; init; } = FractionalSecondDigits;
        [Wire("timeZoneName")] public string? TimeZoneName { get; init; } = TimeZoneName;
        [Wire("dateStyle")] public DateTimeStyle? DateStyle { get; init; } = DateStyle;
        [Wire("timeStyle")] public DateTimeStyle? TimeStyle { get; init; } = TimeStyle;
    }

    /// <summary>JavaScript <c>Intl.DateTimeFormat</c> constructor host. JavaScript <c>Intl.DateTimeFormat</c> 构造器宿主。</summary>
    [Wire("DateTimeFormat")]
    public class DateTimeFormat
    {
        /// <summary>
        /// Gets JavaScript <c>Intl.DateTimeFormat.prototype</c> object.
        /// Keeping this on the constructor host preserves the recognizable runtime host boundary.
        /// 获取 JavaScript <c>Intl.DateTimeFormat.prototype</c> 对象；保留在构造器宿主上可维持可辨识的运行时宿主边界。
        /// </summary>
        [Wire("prototype")]
        public extern static DateTimeFormat Prototype { get; }

        /// <summary>Creates a date/time formatter using runtime defaults. 使用运行时默认设置创建日期时间格式化器。</summary>
        public extern DateTimeFormat();

        /// <summary>
        /// Creates a date/time formatter for a locale identifier. 为 locale 标识符创建日期时间格式化器。
        /// </summary>
        public extern DateTimeFormat(string locales);

        /// <summary>Creates a date/time formatter for a locale list. 为 locale 列表创建日期时间格式化器。</summary>
        public extern DateTimeFormat(IEnumerable<string> locales);

        /// <summary>
        /// C# convenience overload for JavaScript form that omits <c>locales</c> and supplies options only.
        /// This exists because C# cannot naturally express an omitted leading optional argument at construction sites.
        /// JavaScript 形式中省略 <c>locales</c>、仅提供 options 的 C# 便利重载；C# 无法自然表达省略前导可选参数。
        /// </summary>
        [Snippet("new Intl.DateTimeFormat(void 0, __arg1)")] public extern DateTimeFormat(DateTimeFormatOptions options);

        /// <summary>Creates a date/time formatter for a locale and options. 为 locale 和 options 创建日期时间格式化器。</summary>
        public extern DateTimeFormat(string locales, DateTimeFormatOptions options);

        /// <summary>Creates a date/time formatter for a locale list and options. 为 locale 列表和 options 创建日期时间格式化器。</summary>
        public extern DateTimeFormat(IEnumerable<string> locales, DateTimeFormatOptions options);

        /// <summary>
        /// The Intl.DateTimeFormat.supportedLocalesOf() static method returns an array containing those of the provided locales that are supported in date and time formatting without having to fall back to the runtime's default locale.
        /// </summary>
        [Wire("supportedLocalesOf")]
        public static extern string[] SupportedLocalesOf(string locales);

        /// <summary>
        /// The Intl.DateTimeFormat.supportedLocalesOf() static method returns an array containing those of the provided locales that are supported in date and time formatting without having to fall back to the runtime's default locale.
        /// </summary>
        [Wire("supportedLocalesOf")]
        public static extern string[] SupportedLocalesOf(IEnumerable<string> locales);

        /// <summary>Returns locales supported with date/time options. 返回日期时间选项下受支持的 locale。</summary>
        [Wire("supportedLocalesOf")]
        public static extern string[] SupportedLocalesOf(string locales, DateTimeFormatOptions options);

        /// <summary>Returns locale-list entries supported with date/time options. 返回日期时间选项下受支持的 locale 列表项。</summary>
        [Wire("supportedLocalesOf")]
        public static extern string[] SupportedLocalesOf(IEnumerable<string> locales, DateTimeFormatOptions options);

        /// <summary>Formats the current time using JavaScript runtime time. 使用 JavaScript 运行时时间格式化当前时刻。</summary>
        [Wire("format")]
        public virtual extern string Format();

        /// <summary>Formats a Date-or-timestamp input. 格式化 Date 或时间戳输入。</summary>
        [Wire("format")]
        public virtual extern string Format(IntlDateTimeInput date);

        /// <summary>Formats a JavaScript Date object. 格式化 JavaScript Date 对象。</summary>
        [Wire("format")]
        public virtual extern string Format(Date date);

        /// <summary>Formats a Unix-epoch millisecond timestamp. 格式化 Unix epoch 毫秒时间戳。</summary>
        [Wire("format")]
        public virtual extern string Format(Number date);

        /// <summary>
        /// Returns the current time as JavaScript part records instead of a single concatenated string.
        /// 将当前时刻返回为 JavaScript part 记录，而不是单个拼接字符串。
        /// </summary>
        [Wire("formatToParts")]
        public virtual extern Array<FormatPart> FormatToParts();

        /// <summary>
        /// Returns a Date-or-timestamp input as JavaScript part records instead of a single concatenated string.
        /// 将 Date 或时间戳输入返回为 JavaScript part 记录，而不是单个拼接字符串。
        /// </summary>
        [Wire("formatToParts")]
        public virtual extern Array<FormatPart> FormatToParts(IntlDateTimeInput date);

        /// <summary>
        /// Returns a JavaScript Date as JavaScript part records instead of a single concatenated string.
        /// 将 JavaScript Date 返回为 JavaScript part 记录，而不是单个拼接字符串。
        /// </summary>
        [Wire("formatToParts")]
        public virtual extern Array<FormatPart> FormatToParts(Date date);

        /// <summary>
        /// Returns a millisecond timestamp as JavaScript part records instead of a single concatenated string.
        /// 将毫秒时间戳返回为 JavaScript part 记录，而不是单个拼接字符串。
        /// </summary>
        [Wire("formatToParts")]
        public virtual extern Array<FormatPart> FormatToParts(Number date);

        /// <summary>
        /// Returns a localized string representing a Date-or-timestamp range.
        /// 返回表示 Date 或时间戳范围的本地化字符串。
        /// </summary>
        [Wire("formatRange")]
        public virtual extern string FormatRange(IntlDateTimeInput startDate, IntlDateTimeInput endDate);

        /// <summary>
        /// Returns a localized string representing a JavaScript Date range.
        /// 返回表示 JavaScript Date 范围的本地化字符串。
        /// </summary>
        [Wire("formatRange")]
        public virtual extern string FormatRange(Date startDate, Date endDate);

        /// <summary>
        /// Returns a localized string representing a millisecond timestamp range.
        /// 返回表示毫秒时间戳范围的本地化字符串。
        /// </summary>
        [Wire("formatRange")]
        public virtual extern string FormatRange(Number startDate, Number endDate);

        /// <summary>
        /// Returns a localized Date-or-timestamp range as JavaScript part records instead of a single concatenated string.
        /// 将本地化 Date 或时间戳范围返回为 JavaScript part 记录，而不是单个拼接字符串。
        /// </summary>
        [Wire("formatRangeToParts")]
        public virtual extern Array<RangeFormatPart> FormatRangeToParts(IntlDateTimeInput startDate, IntlDateTimeInput endDate);

        /// <summary>
        /// Returns a localized JavaScript Date range as JavaScript part records instead of a single concatenated string.
        /// 将本地化 JavaScript Date 范围返回为 JavaScript part 记录，而不是单个拼接字符串。
        /// </summary>
        [Wire("formatRangeToParts")]
        public virtual extern Array<RangeFormatPart> FormatRangeToParts(Date startDate, Date endDate);

        /// <summary>
        /// Returns a localized millisecond timestamp range as JavaScript part records instead of a single concatenated string.
        /// 将本地化毫秒时间戳范围返回为 JavaScript part 记录，而不是单个拼接字符串。
        /// </summary>
        [Wire("formatRangeToParts")]
        public virtual extern Array<RangeFormatPart> FormatRangeToParts(Number startDate, Number endDate);

        /// <summary>Returns runtime-resolved date/time options. 返回运行时解析后的日期时间选项。</summary>
        [Wire("resolvedOptions")]
        public virtual extern ResolvedDateTimeFormatOptions ResolvedOptions();
    }

    /// <summary>Relative-time display width. 相对时间显示宽度。</summary>
    [String]
    public enum RelativeTimeFormatStyle
    {
        /// <summary>
        /// E.g., &quot;in 1 month&quot;
        /// </summary>
        [Wire("long")]
        Long,
        /// <summary>
        /// E.g., &quot;in 1 mo.&quot;
        /// </summary>
        [Wire("short")]
        Short,
        /// <summary>
        /// E.g., &quot;in 1 mo.&quot;. The narrow style could be similar to the short style for some locales.
        /// </summary>
        [Wire("narrow")]
        Narrow
    }

    /// <summary>Relative-time numeric wording policy. 相对时间数值措辞策略。</summary>
    [String]
    public enum RelativeTimeFormatNumeric
    {
        /// <summary>
        /// 始终使用数值相对时间，例如 1 天前。
        /// </summary>
        [Wire("always")]
        Always,
        /// <summary>
        /// 在可用时使用昨天、今天、明天等本地化词语。
        /// </summary>
        [Wire("auto")]
        Auto
    }

    /// <summary>Unit accepted by <c>Intl.RelativeTimeFormat</c>. <c>Intl.RelativeTimeFormat</c> 接受的单位。</summary>
    [String]
    public enum RelativeTimeUnit
    {
        /// <summary>
        /// 以年为相对时间单位。
        /// </summary>
        [Wire("year")]
        Year,
        /// <summary>
        /// 以季度为相对时间单位。
        /// </summary>
        [Wire("quarter")]
        Quarter,
        /// <summary>
        /// 以月为相对时间单位。
        /// </summary>
        [Wire("month")]
        Month,
        /// <summary>
        /// 以周为相对时间单位。
        /// </summary>
        [Wire("week")]
        Week,
        /// <summary>
        /// 以天为相对时间单位。
        /// </summary>
        [Wire("day")]
        Day,
        /// <summary>
        /// 以小时为相对时间单位。
        /// </summary>
        [Wire("hour")]
        Hour,
        /// <summary>
        /// 以分钟为相对时间单位。
        /// </summary>
        [Wire("minute")]
        Minute,
        /// <summary>
        /// 以秒为相对时间单位。
        /// </summary>
        [Wire("second")]
        Second
    }

    /// <summary>
    /// JavaScript object shape returned by <c>Intl.RelativeTimeFormat.prototype.formatToParts()</c>.
    /// Relative time parts may also carry the formatted unit that produced the part.
    /// <c>Intl.RelativeTimeFormat.prototype.formatToParts()</c> 返回的 JavaScript 对象形状；相对时间 part 还可能携带生成它的格式化单位。
    /// </summary>
    public sealed class RelativeTimeFormatPart
    {
        /// <summary>Gets the semantic part type. 获取语义 part 类型。</summary>
        [Wire("type")]
        public extern string Type { get; }

        /// <summary>Gets localized text for this part. 获取此 part 的本地化文本。</summary>
        [Wire("value")]
        public extern string Value { get; }

        /// <summary>Gets the source unit when the part has one. 获取存在时的源单位。</summary>
        [Wire("unit")]
        public extern string? Unit { get; }
    }

    /// <summary>
    /// Configuration object for <c>Intl.RelativeTimeFormat</c>.
    /// It stays explicit so callers can see JavaScript option names and value domains directly from C#.
    /// <c>Intl.RelativeTimeFormat</c> 的配置对象；保持显式使调用方可从 C# 直接了解 JavaScript 选项名称和值域。
    /// </summary>
    [Shape]
    public class RelativeTimeFormatOptions(
        LocaleMatcher? LocaleMatcher = null,
        RelativeTimeFormatNumeric? Numeric = null,
        RelativeTimeFormatStyle? Style = null)
    {
        [Wire("localeMatcher")] public LocaleMatcher? LocaleMatcher { get; init; } = LocaleMatcher;
        [Wire("numeric")] public RelativeTimeFormatNumeric? Numeric { get; init; } = Numeric;
        [Wire("style")] public RelativeTimeFormatStyle? Style { get; init; } = Style;
    }

    /// <summary>
    /// JavaScript object shape returned by <c>Intl.RelativeTimeFormat.prototype.resolvedOptions()</c>.
    /// <c>Intl.RelativeTimeFormat.prototype.resolvedOptions()</c> 返回的 JavaScript 对象形状。
    /// </summary>
    [Shape]
    public class ResolvedRelativeTimeFormatOptions(
        string Locale,
        RelativeTimeFormatStyle Style,
        RelativeTimeFormatNumeric Numeric,
        string NumberingSystem)
    {
        [Wire("locale")] public string Locale { get; init; } = Locale;
        [Wire("style")] public RelativeTimeFormatStyle Style { get; init; } = Style;
        [Wire("numeric")] public RelativeTimeFormatNumeric Numeric { get; init; } = Numeric;
        [Wire("numberingSystem")] public string NumberingSystem { get; init; } = NumberingSystem;
    }

    /// <summary>
    /// Projection of JavaScript's <c>Intl.RelativeTimeFormat</c> constructor host.
    /// JavaScript <c>Intl.RelativeTimeFormat</c> 构造器宿主投影。
    /// </summary>
    [Wire("RelativeTimeFormat")]
    public sealed class RelativeTimeFormat
    {
        /// <summary>
        /// Gets JavaScript <c>Intl.RelativeTimeFormat.prototype</c> object.
        /// Keeping this on the constructor host preserves the recognizable runtime host boundary.
        /// 获取 JavaScript <c>Intl.RelativeTimeFormat.prototype</c> 对象；保留在构造器宿主上可维持可辨识的运行时宿主边界。
        /// </summary>
        [Wire("prototype")]
        public extern static RelativeTimeFormat Prototype { get; }

        /// <summary>Creates a relative-time formatter using runtime defaults. 使用运行时默认设置创建相对时间格式化器。</summary>
        public extern RelativeTimeFormat();

        /// <summary>
        /// Creates a relative-time formatter for a locale identifier. 为 locale 标识符创建相对时间格式化器。
        /// </summary>
        public extern RelativeTimeFormat(string locales);

        /// <summary>Creates a relative-time formatter for a locale list. 为 locale 列表创建相对时间格式化器。</summary>
        public extern RelativeTimeFormat(IEnumerable<string> locales);

        /// <summary>
        /// C# convenience overload for JavaScript form that omits <c>locales</c> and supplies options only.
        /// This exists because C# cannot naturally express an omitted leading optional argument at construction sites.
        /// JavaScript 形式中省略 <c>locales</c>、仅提供 options 的 C# 便利重载；C# 无法自然表达省略前导可选参数。
        /// </summary>
        [Snippet("new Intl.RelativeTimeFormat(void 0, __arg1)")] public extern RelativeTimeFormat(RelativeTimeFormatOptions options);

        /// <summary>Creates a formatter for a locale and options. 为 locale 和 options 创建格式化器。</summary>
        public extern RelativeTimeFormat(string locales, RelativeTimeFormatOptions options);

        /// <summary>Creates a formatter for a locale list and options. 为 locale 列表和 options 创建格式化器。</summary>
        public extern RelativeTimeFormat(IEnumerable<string> locales, RelativeTimeFormatOptions options);

        /// <summary>
        /// The Intl.RelativeTimeFormat.supportedLocalesOf() static method returns an array containing those of the provided locales that are supported in relative time formatting without having to fall back to the runtime's default locale.
        /// </summary>
        [Wire("supportedLocalesOf")]
        public static extern string[] SupportedLocalesOf(string locales);

        /// <summary>
        /// The Intl.RelativeTimeFormat.supportedLocalesOf() static method returns an array containing those of the provided locales that are supported in relative time formatting without having to fall back to the runtime's default locale.
        /// </summary>
        [Wire("supportedLocalesOf")]
        public static extern string[] SupportedLocalesOf(IEnumerable<string> locales);

        /// <summary>
        /// The Intl.RelativeTimeFormat.supportedLocalesOf() static method returns an array containing those of the provided locales that are supported in relative time formatting without having to fall back to the runtime's default locale.
        /// </summary>
        [Wire("supportedLocalesOf")]
        public static extern string[] SupportedLocalesOf(string locales, RelativeTimeFormatOptions options);

        /// <summary>
        /// The Intl.RelativeTimeFormat.supportedLocalesOf() static method returns an array containing those of the provided locales that are supported in relative time formatting without having to fall back to the runtime's default locale.
        /// </summary>
        [Wire("supportedLocalesOf")]
        public static extern string[] SupportedLocalesOf(IEnumerable<string> locales, RelativeTimeFormatOptions options);

        /// <summary>Formats a signed value relative to the supplied unit. 按给定单位格式化带符号的相对值。</summary>
        [Wire("format")]
        public extern string Format(Number value, RelativeTimeUnit unit);

        /// <summary>Formats a relative value as JavaScript part records. 将相对值格式化为 JavaScript part 记录。</summary>
        [Wire("formatToParts")]
        public extern Array<RelativeTimeFormatPart> FormatToParts(Number value, RelativeTimeUnit unit);

        /// <summary>Returns runtime-resolved relative-time options. 返回运行时解析后的相对时间选项。</summary>
        [Wire("resolvedOptions")]
        public extern ResolvedRelativeTimeFormatOptions ResolvedOptions();
    }

    /// <summary>Duration output style. Duration 输出样式。</summary>
    [String]
    public enum DurationFormatStyle
    {
        /// <summary>
        /// E.g., 1 hour and 50 minutes
        /// </summary>
        [Wire("long")]
        Long,
        /// <summary>
        /// E.g., 1 hr, 50 min
        /// </summary>
        [Wire("short")]
        Short,
        /// <summary>
        /// E.g., 1h 50m
        /// </summary>
        [Wire("narrow")]
        Narrow,
        /// <summary>
        /// E.g., 1:50:00
        /// </summary>
        [Wire("digital")]
        Digital
    }

    /// <summary>Whether a duration unit is automatically omitted or always shown. Duration 单位自动省略或始终显示的策略。</summary>
    [String]
    public enum DurationDisplay
    {
        /// <summary>
        /// 根据值与格式上下文自动决定是否显示该持续时间单位。
        /// </summary>
        [Wire("auto")]
        Auto,
        /// <summary>
        /// 即使持续时间的该单位为零，也显示该单位。
        /// </summary>
        [Wire("always")]
        Always
    }

    /// <summary>
    /// Numeric-only duration-unit style used by sub-second units.
    /// This stays separate because JavaScript allows <c>numeric</c> but not <c>2-digit</c> for these units.
    /// 用于次秒单位的仅数值 Duration 样式；JavaScript 对这些单位允许 <c>numeric</c> 而不允许 <c>2-digit</c>，故单独建模。
    /// </summary>
    [String]
    public enum DurationNumericStyle
    {
        /// <summary>
        /// 以数值字段显示持续时间单位，适用于数字时钟形式。
        /// </summary>
        [Wire("numeric")]
        Numeric
    }

    /// <summary>
    /// JavaScript options bag for <c>Intl.DurationFormat</c>.
    /// Per-unit style properties mirror runtime option names directly; the runtime still validates legal combinations for each unit.
    /// JavaScript <c>Intl.DurationFormat</c> 的 options bag；按单位的样式属性直接映射运行时选项名称，合法组合仍由运行时验证。
    /// </summary>
    [Shape]
    public class DurationFormatOptions(
        LocaleMatcher? LocaleMatcher = null,
        string? NumberingSystem = null,
        DurationFormatStyle? Style = null,
        LongShortNarrow? Years = null,
        DurationDisplay? YearsDisplay = null,
        LongShortNarrow? Months = null,
        DurationDisplay? MonthsDisplay = null,
        LongShortNarrow? Weeks = null,
        DurationDisplay? WeeksDisplay = null,
        LongShortNarrow? Days = null,
        DurationDisplay? DaysDisplay = null,
        IntlDurationTextStyle? Hours = null,
        DurationDisplay? HoursDisplay = null,
        IntlDurationTextStyle? Minutes = null,
        DurationDisplay? MinutesDisplay = null,
        IntlDurationTextStyle? Seconds = null,
        DurationDisplay? SecondsDisplay = null,
        IntlDurationFractionStyle? Milliseconds = null,
        DurationDisplay? MillisecondsDisplay = null,
        IntlDurationFractionStyle? Microseconds = null,
        DurationDisplay? MicrosecondsDisplay = null,
        IntlDurationFractionStyle? Nanoseconds = null,
        DurationDisplay? NanosecondsDisplay = null,
        Number? FractionalDigits = null)
    {
        [Wire("localeMatcher")] public LocaleMatcher? LocaleMatcher { get; init; } = LocaleMatcher;
        [Wire("numberingSystem")] public string? NumberingSystem { get; init; } = NumberingSystem;
        [Wire("style")] public DurationFormatStyle? Style { get; init; } = Style;
        [Wire("years")] public LongShortNarrow? Years { get; init; } = Years;
        [Wire("yearsDisplay")] public DurationDisplay? YearsDisplay { get; init; } = YearsDisplay;
        [Wire("months")] public LongShortNarrow? Months { get; init; } = Months;
        [Wire("monthsDisplay")] public DurationDisplay? MonthsDisplay { get; init; } = MonthsDisplay;
        [Wire("weeks")] public LongShortNarrow? Weeks { get; init; } = Weeks;
        [Wire("weeksDisplay")] public DurationDisplay? WeeksDisplay { get; init; } = WeeksDisplay;
        [Wire("days")] public LongShortNarrow? Days { get; init; } = Days;
        [Wire("daysDisplay")] public DurationDisplay? DaysDisplay { get; init; } = DaysDisplay;
        [Wire("hours")] public IntlDurationTextStyle? Hours { get; init; } = Hours;
        [Wire("hoursDisplay")] public DurationDisplay? HoursDisplay { get; init; } = HoursDisplay;
        [Wire("minutes")] public IntlDurationTextStyle? Minutes { get; init; } = Minutes;
        [Wire("minutesDisplay")] public DurationDisplay? MinutesDisplay { get; init; } = MinutesDisplay;
        [Wire("seconds")] public IntlDurationTextStyle? Seconds { get; init; } = Seconds;
        [Wire("secondsDisplay")] public DurationDisplay? SecondsDisplay { get; init; } = SecondsDisplay;
        [Wire("milliseconds")] public IntlDurationFractionStyle? Milliseconds { get; init; } = Milliseconds;
        [Wire("millisecondsDisplay")] public DurationDisplay? MillisecondsDisplay { get; init; } = MillisecondsDisplay;
        [Wire("microseconds")] public IntlDurationFractionStyle? Microseconds { get; init; } = Microseconds;
        [Wire("microsecondsDisplay")] public DurationDisplay? MicrosecondsDisplay { get; init; } = MicrosecondsDisplay;
        [Wire("nanoseconds")] public IntlDurationFractionStyle? Nanoseconds { get; init; } = Nanoseconds;
        [Wire("nanosecondsDisplay")] public DurationDisplay? NanosecondsDisplay { get; init; } = NanosecondsDisplay;
        [Wire("fractionalDigits")] public Number? FractionalDigits { get; init; } = FractionalDigits;
    }

    /// <summary>
    /// JavaScript object shape returned by <c>Intl.DurationFormat.prototype.resolvedOptions()</c>.
    /// <c>Intl.DurationFormat.prototype.resolvedOptions()</c> 返回的 JavaScript 对象形状。
    /// </summary>
    [Shape]
    public class ResolvedDurationFormatOptions(
        string Locale,
        string NumberingSystem,
        DurationFormatStyle Style,
        LongShortNarrow? Years = null,
        DurationDisplay? YearsDisplay = null,
        LongShortNarrow? Months = null,
        DurationDisplay? MonthsDisplay = null,
        LongShortNarrow? Weeks = null,
        DurationDisplay? WeeksDisplay = null,
        LongShortNarrow? Days = null,
        DurationDisplay? DaysDisplay = null,
        IntlDurationTextStyle? Hours = null,
        DurationDisplay? HoursDisplay = null,
        IntlDurationTextStyle? Minutes = null,
        DurationDisplay? MinutesDisplay = null,
        IntlDurationTextStyle? Seconds = null,
        DurationDisplay? SecondsDisplay = null,
        IntlDurationFractionStyle? Milliseconds = null,
        DurationDisplay? MillisecondsDisplay = null,
        IntlDurationFractionStyle? Microseconds = null,
        DurationDisplay? MicrosecondsDisplay = null,
        IntlDurationFractionStyle? Nanoseconds = null,
        DurationDisplay? NanosecondsDisplay = null,
        Number? FractionalDigits = null)
    {
        [Wire("locale")] public string Locale { get; init; } = Locale;
        [Wire("numberingSystem")] public string NumberingSystem { get; init; } = NumberingSystem;
        [Wire("style")] public DurationFormatStyle Style { get; init; } = Style;
        [Wire("years")] public LongShortNarrow? Years { get; init; } = Years;
        [Wire("yearsDisplay")] public DurationDisplay? YearsDisplay { get; init; } = YearsDisplay;
        [Wire("months")] public LongShortNarrow? Months { get; init; } = Months;
        [Wire("monthsDisplay")] public DurationDisplay? MonthsDisplay { get; init; } = MonthsDisplay;
        [Wire("weeks")] public LongShortNarrow? Weeks { get; init; } = Weeks;
        [Wire("weeksDisplay")] public DurationDisplay? WeeksDisplay { get; init; } = WeeksDisplay;
        [Wire("days")] public LongShortNarrow? Days { get; init; } = Days;
        [Wire("daysDisplay")] public DurationDisplay? DaysDisplay { get; init; } = DaysDisplay;
        [Wire("hours")] public IntlDurationTextStyle? Hours { get; init; } = Hours;
        [Wire("hoursDisplay")] public DurationDisplay? HoursDisplay { get; init; } = HoursDisplay;
        [Wire("minutes")] public IntlDurationTextStyle? Minutes { get; init; } = Minutes;
        [Wire("minutesDisplay")] public DurationDisplay? MinutesDisplay { get; init; } = MinutesDisplay;
        [Wire("seconds")] public IntlDurationTextStyle? Seconds { get; init; } = Seconds;
        [Wire("secondsDisplay")] public DurationDisplay? SecondsDisplay { get; init; } = SecondsDisplay;
        [Wire("milliseconds")] public IntlDurationFractionStyle? Milliseconds { get; init; } = Milliseconds;
        [Wire("millisecondsDisplay")] public DurationDisplay? MillisecondsDisplay { get; init; } = MillisecondsDisplay;
        [Wire("microseconds")] public IntlDurationFractionStyle? Microseconds { get; init; } = Microseconds;
        [Wire("microsecondsDisplay")] public DurationDisplay? MicrosecondsDisplay { get; init; } = MicrosecondsDisplay;
        [Wire("nanoseconds")] public IntlDurationFractionStyle? Nanoseconds { get; init; } = Nanoseconds;
        [Wire("nanosecondsDisplay")] public DurationDisplay? NanosecondsDisplay { get; init; } = NanosecondsDisplay;
        [Wire("fractionalDigits")] public Number? FractionalDigits { get; init; } = FractionalDigits;
    }

    /// <summary>
    /// JavaScript duration-like input consumed by <c>Intl.DurationFormat</c>.
    /// This is not a global host; it models the object-shaped runtime input directly.
    /// <c>Intl.DurationFormat</c> 使用的 JavaScript duration 类输入；不是全局宿主，直接建模对象形状的运行时输入。
    /// </summary>
    [Shape]
    public class DurationInput(
        Number? Years = null,
        Number? Months = null,
        Number? Weeks = null,
        Number? Days = null,
        Number? Hours = null,
        Number? Minutes = null,
        Number? Seconds = null,
        Number? Milliseconds = null,
        Number? Microseconds = null,
        Number? Nanoseconds = null)
    {
        [Wire("years")] public Number? Years { get; init; } = Years;
        [Wire("months")] public Number? Months { get; init; } = Months;
        [Wire("weeks")] public Number? Weeks { get; init; } = Weeks;
        [Wire("days")] public Number? Days { get; init; } = Days;
        [Wire("hours")] public Number? Hours { get; init; } = Hours;
        [Wire("minutes")] public Number? Minutes { get; init; } = Minutes;
        [Wire("seconds")] public Number? Seconds { get; init; } = Seconds;
        [Wire("milliseconds")] public Number? Milliseconds { get; init; } = Milliseconds;
        [Wire("microseconds")] public Number? Microseconds { get; init; } = Microseconds;
        [Wire("nanoseconds")] public Number? Nanoseconds { get; init; } = Nanoseconds;
    }

    /// <summary>
    /// JavaScript object shape returned by <c>Intl.DurationFormat.prototype.formatToParts()</c>.
    /// <c>Intl.DurationFormat.prototype.formatToParts()</c> 返回的 JavaScript 对象形状。
    /// </summary>
    public sealed class DurationFormatPart
    {
        /// <summary>Gets the semantic part type. 获取语义 part 类型。</summary>
        [Wire("type")]
        public extern string Type { get; }

        /// <summary>Gets localized text for this part. 获取此 part 的本地化文本。</summary>
        [Wire("value")]
        public extern string Value { get; }

        /// <summary>Gets the duration unit when the part has one. 获取存在时的 Duration 单位。</summary>
        [Wire("unit")]
        public extern string? Unit { get; }
    }

    /// <summary>
    /// Projection of JavaScript's <c>Intl.DurationFormat</c> constructor host.
    /// JavaScript <c>Intl.DurationFormat</c> 构造器宿主投影。
    /// </summary>
    [Wire("DurationFormat")]
    public sealed class DurationFormat
    {
        /// <summary>
        /// Gets JavaScript <c>Intl.DurationFormat.prototype</c> object.
        /// Keeping this on the constructor host preserves the recognizable runtime host boundary.
        /// 获取 JavaScript <c>Intl.DurationFormat.prototype</c> 对象；保留在构造器宿主上可维持可辨识的运行时宿主边界。
        /// </summary>
        [Wire("prototype")]
        public extern static DurationFormat Prototype { get; }

        /// <summary>Creates a duration formatter using runtime defaults. 使用运行时默认设置创建 Duration 格式化器。</summary>
        public extern DurationFormat();

        /// <summary>
        /// Creates a duration formatter for a locale identifier. 为 locale 标识符创建 Duration 格式化器。
        /// </summary>
        public extern DurationFormat(string locales);

        /// <summary>Creates a duration formatter for a locale list. 为 locale 列表创建 Duration 格式化器。</summary>
        public extern DurationFormat(IEnumerable<string> locales);

        /// <summary>
        /// C# convenience overload for JavaScript form that omits <c>locales</c> and supplies options only.
        /// This exists because C# cannot naturally express an omitted leading optional argument at construction sites.
        /// JavaScript 形式中省略 <c>locales</c>、仅提供 options 的 C# 便利重载；C# 无法自然表达省略前导可选参数。
        /// </summary>
        [Snippet("new Intl.DurationFormat(void 0, __arg1)")] public extern DurationFormat(DurationFormatOptions options);

        /// <summary>Creates a duration formatter for a locale and options. 为 locale 和 options 创建 Duration 格式化器。</summary>
        public extern DurationFormat(string locales, DurationFormatOptions options);

        /// <summary>Creates a duration formatter for a locale list and options. 为 locale 列表和 options 创建 Duration 格式化器。</summary>
        public extern DurationFormat(IEnumerable<string> locales, DurationFormatOptions options);

        /// <summary>
        /// The Intl.DurationFormat.supportedLocalesOf() static method returns an array containing those of the provided locales that are supported in duration formatting without having to fall back to the runtime's default locale.
        /// </summary>
        [Wire("supportedLocalesOf")]
        public static extern string[] SupportedLocalesOf(string locales);

        /// <summary>
        /// The Intl.DurationFormat.supportedLocalesOf() static method returns an array containing those of the provided locales that are supported in duration formatting without having to fall back to the runtime's default locale.
        /// </summary>
        [Wire("supportedLocalesOf")]
        public static extern string[] SupportedLocalesOf(IEnumerable<string> locales);

        /// <summary>
        /// The Intl.DurationFormat.supportedLocalesOf() static method returns an array containing those of the provided locales that are supported in duration formatting without having to fall back to the runtime's default locale.
        /// </summary>
        [Wire("supportedLocalesOf")]
        public static extern string[] SupportedLocalesOf(string locales, DurationFormatOptions options);

        /// <summary>
        /// The Intl.DurationFormat.supportedLocalesOf() static method returns an array containing those of the provided locales that are supported in duration formatting without having to fall back to the runtime's default locale.
        /// </summary>
        [Wire("supportedLocalesOf")]
        public static extern string[] SupportedLocalesOf(IEnumerable<string> locales, DurationFormatOptions options);

        /// <summary>
        /// Formats a JavaScript duration-like input object.
        /// 格式化 JavaScript duration 类输入对象。
        /// </summary>
        [Wire("format")]
        public extern string Format(DurationInput duration);

        /// <summary>
        /// Returns the formatted duration as JavaScript part records instead of a single concatenated string.
        /// 将格式化的 Duration 返回为 JavaScript part 记录，而不是单个拼接字符串。
        /// </summary>
        [Wire("formatToParts")]
        public extern Array<DurationFormatPart> FormatToParts(DurationInput duration);

        /// <summary>Returns runtime-resolved duration-format options. 返回运行时解析后的 Duration 格式选项。</summary>
        [Wire("resolvedOptions")]
        public extern ResolvedDurationFormatOptions ResolvedOptions();
    }

    /// <summary>List relationship type: conjunction, disjunction, or unit. 列表关系类型：合取、析取或单位。</summary>
    [String]
    public enum ListFormatType
    {
        /// <summary>
        /// For &quot;and&quot;-based grouping of the list items: &quot;A, B, and C&quot;
        /// </summary>
        [Wire("conjunction")]
        Conjunction,
        /// <summary>
        /// For &quot;or&quot;-based grouping of the list items: &quot;A, B, or C&quot;
        /// </summary>
        [Wire("disjunction")]
        Disjunction,
        /// <summary>
        /// For grouping the list items as a compound unit (neither &quot;and&quot;-based nor &quot;or&quot;-based): &quot;A, B, C&quot;
        /// </summary>
        [Wire("unit")]
        Unit
    }

    /// <summary>
    /// Configuration object for <c>Intl.ListFormat</c>.
    /// <c>Intl.ListFormat</c> 的配置对象。
    /// </summary>
    [Shape]
    public class ListFormatOptions(
        LocaleMatcher? LocaleMatcher = null,
        ListFormatType? Type = null,
        LongShortNarrow? Style = null)
    {
        [Wire("localeMatcher")] public LocaleMatcher? LocaleMatcher { get; init; } = LocaleMatcher;
        [Wire("type")] public ListFormatType? Type { get; init; } = Type;
        [Wire("style")] public LongShortNarrow? Style { get; init; } = Style;
    }

    /// <summary>
    /// JavaScript object shape returned by <c>Intl.ListFormat.prototype.resolvedOptions()</c>.
    /// <c>Intl.ListFormat.prototype.resolvedOptions()</c> 返回的 JavaScript 对象形状。
    /// </summary>
    [Shape]
    public class ResolvedListFormatOptions(
        string Locale,
        ListFormatType Type,
        LongShortNarrow Style)
    {
        [Wire("locale")] public string Locale { get; init; } = Locale;
        [Wire("type")] public ListFormatType Type { get; init; } = Type;
        [Wire("style")] public LongShortNarrow Style { get; init; } = Style;
    }

    /// <summary>
    /// Projection of JavaScript's <c>Intl.ListFormat</c> constructor host.
    /// JavaScript <c>Intl.ListFormat</c> 构造器宿主投影。
    /// </summary>
    [Wire("ListFormat")]
    public sealed class ListFormat
    {
        /// <summary>
        /// Gets JavaScript <c>Intl.ListFormat.prototype</c> object.
        /// Keeping this on the constructor host preserves the recognizable runtime host boundary.
        /// 获取 JavaScript <c>Intl.ListFormat.prototype</c> 对象；保留在构造器宿主上可维持可辨识的运行时宿主边界。
        /// </summary>
        [Wire("prototype")]
        public extern static ListFormat Prototype { get; }

        /// <summary>Creates a list formatter using runtime defaults. 使用运行时默认设置创建列表格式化器。</summary>
        public extern ListFormat();

        /// <summary>
        /// Creates a list formatter for a locale identifier. 为 locale 标识符创建列表格式化器。
        /// </summary>
        public extern ListFormat(string locales);

        /// <summary>Creates a list formatter for a locale list. 为 locale 列表创建列表格式化器。</summary>
        public extern ListFormat(IEnumerable<string> locales);

        /// <summary>
        /// C# convenience overload for JavaScript form that omits <c>locales</c> and supplies options only.
        /// This exists because C# cannot naturally express an omitted leading optional argument at construction sites.
        /// JavaScript 形式中省略 <c>locales</c>、仅提供 options 的 C# 便利重载；C# 无法自然表达省略前导可选参数。
        /// </summary>
        [Snippet("new Intl.ListFormat(void 0, __arg1)")] public extern ListFormat(ListFormatOptions options);

        /// <summary>Creates a list formatter for a locale and options. 为 locale 和 options 创建列表格式化器。</summary>
        public extern ListFormat(string locales, ListFormatOptions options);

        /// <summary>Creates a list formatter for a locale list and options. 为 locale 列表和 options 创建列表格式化器。</summary>
        public extern ListFormat(IEnumerable<string> locales, ListFormatOptions options);

        /// <summary>
        /// The Intl.ListFormat.supportedLocalesOf() static method returns an array containing those of the provided locales that are supported in list formatting without having to fall back to the runtime's default locale.
        /// </summary>
        [Wire("supportedLocalesOf")]
        public static extern string[] SupportedLocalesOf(string locales);

        /// <summary>
        /// The Intl.ListFormat.supportedLocalesOf() static method returns an array containing those of the provided locales that are supported in list formatting without having to fall back to the runtime's default locale.
        /// </summary>
        [Wire("supportedLocalesOf")]
        public static extern string[] SupportedLocalesOf(IEnumerable<string> locales);

        /// <summary>
        /// The Intl.ListFormat.supportedLocalesOf() static method returns an array containing those of the provided locales that are supported in list formatting without having to fall back to the runtime's default locale.
        /// </summary>
        [Wire("supportedLocalesOf")]
        public static extern string[] SupportedLocalesOf(string locales, ListFormatOptions options);

        /// <summary>
        /// The Intl.ListFormat.supportedLocalesOf() static method returns an array containing those of the provided locales that are supported in list formatting without having to fall back to the runtime's default locale.
        /// </summary>
        [Wire("supportedLocalesOf")]
        public static extern string[] SupportedLocalesOf(IEnumerable<string> locales, ListFormatOptions options);

        /// <summary>
        /// Formats a JavaScript iterable of strings into a localized list.
        /// <see cref="IEnumerable{T}"/> is used as the common C# input surface for JavaScript iterables.
        /// 将 JavaScript 字符串 iterable 格式化为本地化列表；<see cref="IEnumerable{T}"/> 作为 JavaScript iterable 的通用 C# 输入表面。
        /// </summary>
        [Wire("format")]
        public extern string Format(IEnumerable<string> list);

        /// <summary>
        /// Compatibility overload that lets C# pass separate items while JavaScript itself takes a single iterable.
        /// 兼容重载允许 C# 传入分离项，而 JavaScript 本身接收单个 iterable。
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Wire("format")]
        public extern string Format([Pack] params string[] list);

        /// <summary>
        /// Returns the localized list as JavaScript part records instead of a single concatenated string.
        /// 将本地化列表返回为 JavaScript part 记录，而不是单个拼接字符串。
        /// </summary>
        [Wire("formatToParts")]
        public extern Array<ListFormatPart> FormatToParts(IEnumerable<string> list);

        /// <summary>
        /// Compatibility overload that lets C# pass separate items while JavaScript itself takes a single iterable.
        /// 兼容重载允许 C# 传入分离项，而 JavaScript 本身接收单个 iterable。
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Wire("formatToParts")]
        public extern Array<ListFormatPart> FormatToParts([Pack] params string[] list);

        /// <summary>Returns runtime-resolved list-format options. 返回运行时解析后的列表格式选项。</summary>
        [Wire("resolvedOptions")]
        public extern ResolvedListFormatOptions ResolvedOptions();
    }

    /// <summary>Plural-rule category family. 复数规则类别族。</summary>
    [String]
    public enum PluralRulesType
    {
        /// <summary>
        /// For cardinal numbers (referring to the quantity of things).
        /// </summary>
        [Wire("cardinal")]
        Cardinal,
        /// <summary>
        /// For ordinal number (referring to the ordering or ranking of things, e.g., &quot;1st&quot;, &quot;2nd&quot;, &quot;3rd&quot; in English).
        /// </summary>
        [Wire("ordinal")]
        Ordinal
    }

    /// <summary>
    /// Configuration object for <c>Intl.PluralRules</c>.
    /// <c>Intl.PluralRules</c> 的配置对象。
    /// </summary>
    [Shape]
    public class PluralRulesOptions(
        LocaleMatcher? LocaleMatcher = null,
        PluralRulesType? Type = null,
        NumberFormatNotation? Notation = null,
        CompactDisplay? CompactDisplay = null,
        Number? MinimumIntegerDigits = null,
        Number? MinimumFractionDigits = null,
        Number? MaximumFractionDigits = null,
        Number? MinimumSignificantDigits = null,
        Number? MaximumSignificantDigits = null,
        Number? RoundingIncrement = null,
        RoundingMode? RoundingMode = null,
        RoundingPriority? RoundingPriority = null,
        TrailingZeroDisplay? TrailingZeroDisplay = null)
    {
        [Wire("localeMatcher")] public LocaleMatcher? LocaleMatcher { get; init; } = LocaleMatcher;
        [Wire("type")] public PluralRulesType? Type { get; init; } = Type;
        [Wire("notation")] public NumberFormatNotation? Notation { get; init; } = Notation;
        [Wire("compactDisplay")] public CompactDisplay? CompactDisplay { get; init; } = CompactDisplay;
        [Wire("minimumIntegerDigits")] public Number? MinimumIntegerDigits { get; init; } = MinimumIntegerDigits;
        [Wire("minimumFractionDigits")] public Number? MinimumFractionDigits { get; init; } = MinimumFractionDigits;
        [Wire("maximumFractionDigits")] public Number? MaximumFractionDigits { get; init; } = MaximumFractionDigits;
        [Wire("minimumSignificantDigits")] public Number? MinimumSignificantDigits { get; init; } = MinimumSignificantDigits;
        [Wire("maximumSignificantDigits")] public Number? MaximumSignificantDigits { get; init; } = MaximumSignificantDigits;
        [Wire("roundingIncrement")] public Number? RoundingIncrement { get; init; } = RoundingIncrement;
        [Wire("roundingMode")] public RoundingMode? RoundingMode { get; init; } = RoundingMode;
        [Wire("roundingPriority")] public RoundingPriority? RoundingPriority { get; init; } = RoundingPriority;
        [Wire("trailingZeroDisplay")] public TrailingZeroDisplay? TrailingZeroDisplay { get; init; } = TrailingZeroDisplay;
    }

    /// <summary>
    /// JavaScript object shape returned by <c>Intl.PluralRules.prototype.resolvedOptions()</c>.
    /// <c>Intl.PluralRules.prototype.resolvedOptions()</c> 返回的 JavaScript 对象形状。
    /// </summary>
    [Shape]
    public class ResolvedPluralRulesOptions(
        string Locale,
        PluralRulesType Type,
        NumberFormatNotation Notation,
        CompactDisplay? CompactDisplay,
        string[] PluralCategories,
        Number MinimumIntegerDigits,
        Number? MinimumFractionDigits,
        Number? MaximumFractionDigits,
        Number? MinimumSignificantDigits,
        Number? MaximumSignificantDigits,
        Number RoundingIncrement,
        RoundingMode RoundingMode,
        RoundingPriority RoundingPriority,
        TrailingZeroDisplay TrailingZeroDisplay)
    {
        [Wire("locale")] public string Locale { get; init; } = Locale;
        [Wire("type")] public PluralRulesType Type { get; init; } = Type;
        [Wire("notation")] public NumberFormatNotation Notation { get; init; } = Notation;
        [Wire("compactDisplay")] public CompactDisplay? CompactDisplay { get; init; } = CompactDisplay;
        [Wire("pluralCategories")] public string[] PluralCategories { get; init; } = PluralCategories;
        [Wire("minimumIntegerDigits")] public Number MinimumIntegerDigits { get; init; } = MinimumIntegerDigits;
        [Wire("minimumFractionDigits")] public Number? MinimumFractionDigits { get; init; } = MinimumFractionDigits;
        [Wire("maximumFractionDigits")] public Number? MaximumFractionDigits { get; init; } = MaximumFractionDigits;
        [Wire("minimumSignificantDigits")] public Number? MinimumSignificantDigits { get; init; } = MinimumSignificantDigits;
        [Wire("maximumSignificantDigits")] public Number? MaximumSignificantDigits { get; init; } = MaximumSignificantDigits;
        [Wire("roundingIncrement")] public Number RoundingIncrement { get; init; } = RoundingIncrement;
        [Wire("roundingMode")] public RoundingMode RoundingMode { get; init; } = RoundingMode;
        [Wire("roundingPriority")] public RoundingPriority RoundingPriority { get; init; } = RoundingPriority;
        [Wire("trailingZeroDisplay")] public TrailingZeroDisplay TrailingZeroDisplay { get; init; } = TrailingZeroDisplay;
    }

    /// <summary>
    /// Projection of JavaScript's <c>Intl.PluralRules</c> constructor host.
    /// JavaScript <c>Intl.PluralRules</c> 构造器宿主投影。
    /// </summary>
    [Wire("PluralRules")]
    public sealed class PluralRules
    {
        /// <summary>
        /// Gets JavaScript <c>Intl.PluralRules.prototype</c> object.
        /// Keeping this on the constructor host preserves the recognizable runtime host boundary.
        /// 获取 JavaScript <c>Intl.PluralRules.prototype</c> 对象；保留在构造器宿主上可维持可辨识的运行时宿主边界。
        /// </summary>
        [Wire("prototype")]
        public extern static PluralRules Prototype { get; }

        /// <summary>Creates plural rules using runtime defaults. 使用运行时默认设置创建复数规则。</summary>
        public extern PluralRules();

        /// <summary>
        /// Creates plural rules for a locale identifier. 为 locale 标识符创建复数规则。
        /// </summary>
        public extern PluralRules(string locales);

        /// <summary>Creates plural rules for a locale list. 为 locale 列表创建复数规则。</summary>
        public extern PluralRules(IEnumerable<string> locales);

        /// <summary>
        /// C# convenience overload for JavaScript form that omits <c>locales</c> and supplies options only.
        /// This exists because C# cannot naturally express an omitted leading optional argument at construction sites.
        /// JavaScript 形式中省略 <c>locales</c>、仅提供 options 的 C# 便利重载；C# 无法自然表达省略前导可选参数。
        /// </summary>
        [Snippet("new Intl.PluralRules(void 0, __arg1)")] public extern PluralRules(PluralRulesOptions options);

        /// <summary>Creates plural rules for a locale and options. 为 locale 和 options 创建复数规则。</summary>
        public extern PluralRules(string locales, PluralRulesOptions options);

        /// <summary>Creates plural rules for a locale list and options. 为 locale 列表和 options 创建复数规则。</summary>
        public extern PluralRules(IEnumerable<string> locales, PluralRulesOptions options);

        /// <summary>
        /// The Intl.PluralRules.supportedLocalesOf() static method returns an array containing those of the provided locales that are supported in plural rules without having to fall back to the runtime's default locale.
        /// </summary>
        [Wire("supportedLocalesOf")]
        public static extern string[] SupportedLocalesOf(string locales);

        /// <summary>
        /// The Intl.PluralRules.supportedLocalesOf() static method returns an array containing those of the provided locales that are supported in plural rules without having to fall back to the runtime's default locale.
        /// </summary>
        [Wire("supportedLocalesOf")]
        public static extern string[] SupportedLocalesOf(IEnumerable<string> locales);

        /// <summary>
        /// The Intl.PluralRules.supportedLocalesOf() static method returns an array containing those of the provided locales that are supported in plural rules without having to fall back to the runtime's default locale.
        /// </summary>
        [Wire("supportedLocalesOf")]
        public static extern string[] SupportedLocalesOf(string locales, PluralRulesOptions options);

        /// <summary>
        /// The Intl.PluralRules.supportedLocalesOf() static method returns an array containing those of the provided locales that are supported in plural rules without having to fall back to the runtime's default locale.
        /// </summary>
        [Wire("supportedLocalesOf")]
        public static extern string[] SupportedLocalesOf(IEnumerable<string> locales, PluralRulesOptions options);

        /// <summary>Returns the plural category for a JavaScript number. 返回 JavaScript Number 的复数类别。</summary>
        [Wire("select")]
        public extern string Select(Number value);

        /// <summary>
        /// Returns the plural category for any JavaScript mathematical value accepted by <c>Intl.PluralRules</c>.
        /// The union keeps the public host aligned with JavaScript's runtime coercion surface for numbers, bigints, and decimal strings.
        /// 返回 <c>Intl.PluralRules</c> 接受的任意 JavaScript 数学值的复数类别；联合类型与 JavaScript 对 Number、BigInt、十进制字符串的运行时转换表面保持一致。
        /// </summary>
        [Wire("select")]
        public extern string Select(IntlNumberInput value);

        /// <summary>
        /// Returns the plural category for a numeric range.
        /// This stays explicit because JavaScript exposes it separately from <c>select</c>.
        /// 返回 Number 范围的复数类别；明确提供是因为 JavaScript 将其与 <c>select</c> 分别公开。
        /// </summary>
        [Wire("selectRange")]
        public extern string SelectRange(Number start, Number end);

        /// <summary>
        /// Returns the plural category for any JavaScript mathematical-value range accepted by <c>Intl.PluralRules</c>.
        /// 返回 <c>Intl.PluralRules</c> 接受的任意 JavaScript 数学值范围的复数类别。
        /// </summary>
        [Wire("selectRange")]
        public extern string SelectRange(IntlNumberInput start, IntlNumberInput end);

        /// <summary>Returns runtime-resolved plural-rule options. 返回运行时解析后的复数规则选项。</summary>
        [Wire("resolvedOptions")]
        public extern ResolvedPluralRulesOptions ResolvedOptions();
    }

    /// <summary>Code domain accepted by <c>Intl.DisplayNames</c>. <c>Intl.DisplayNames</c> 接受的代码域。</summary>
    [String]
    public enum DisplayNamesType
    {
        /// <summary>
        /// 把语言标识转换为本地化语言名称。
        /// </summary>
        [Wire("language")]
        Language,
        /// <summary>
        /// 把地区代码转换为本地化地区名称。
        /// </summary>
        [Wire("region")]
        Region,
        /// <summary>
        /// 把文字系统代码转换为本地化文字系统名称。
        /// </summary>
        [Wire("script")]
        Script,
        /// <summary>
        /// 把货币代码转换为本地化货币名称。
        /// </summary>
        [Wire("currency")]
        Currency,
        /// <summary>
        /// 把历法标识转换为本地化历法名称。
        /// </summary>
        [Wire("calendar")]
        Calendar,
        /// <summary>
        /// 把日期时间字段标识转换为本地化名称。
        /// </summary>
        [Wire("dateTimeField")]
        DateTimeField
    }

    /// <summary>Fallback policy when a display name is unavailable. 显示名称不可用时的回退策略。</summary>
    [String]
    public enum DisplayNamesFallback
    {
        /// <summary>
        /// Return the input code itself.
        /// </summary>
        [Wire("code")]
        Code,
        /// <summary>
        /// Return undefined.
        /// </summary>
        [Wire("none")]
        None
    }

    /// <summary>Language-name display form. 语言名称显示形式。</summary>
    [String]
    public enum DisplayNamesLanguageDisplay
    {
        /// <summary>
        /// Display special regional dialects using their own name. E.g. &quot;nl-BE&quot; will be displayed as &quot;Flemish&quot;.
        /// </summary>
        [Wire("dialect")]
        Dialect,
        /// <summary>
        /// Display all languages using standard format. E.g. &quot;nl-BE&quot; will be displayed as &quot;Dutch (Belgium)&quot;.
        /// </summary>
        [Wire("standard")]
        Standard
    }

    /// <summary>
    /// Configuration object for <c>Intl.DisplayNames</c>.
    /// <c>Intl.DisplayNames</c> 的配置对象。
    /// </summary>
    [Shape]
    public class DisplayNamesOptions(
        LocaleMatcher? LocaleMatcher = null,
        LongShortNarrow? Style = null,
        DisplayNamesType? Type = null,
        DisplayNamesFallback? Fallback = null,
        DisplayNamesLanguageDisplay? LanguageDisplay = null)
    {
        [Wire("localeMatcher")] public LocaleMatcher? LocaleMatcher { get; init; } = LocaleMatcher;
        [Wire("style")] public LongShortNarrow? Style { get; init; } = Style;
        [Wire("type")] public DisplayNamesType? Type { get; init; } = Type;
        [Wire("fallback")] public DisplayNamesFallback? Fallback { get; init; } = Fallback;
        [Wire("languageDisplay")] public DisplayNamesLanguageDisplay? LanguageDisplay { get; init; } = LanguageDisplay;
    }

    /// <summary>
    /// JavaScript object shape returned by <c>Intl.DisplayNames.prototype.resolvedOptions()</c>.
    /// <c>Intl.DisplayNames.prototype.resolvedOptions()</c> 返回的 JavaScript 对象形状。
    /// </summary>
    [Shape]
    public class ResolvedDisplayNamesOptions(
        string Locale,
        LongShortNarrow Style,
        DisplayNamesType Type,
        DisplayNamesFallback Fallback,
        DisplayNamesLanguageDisplay? LanguageDisplay = null)
    {
        [Wire("locale")] public string Locale { get; init; } = Locale;
        [Wire("style")] public LongShortNarrow Style { get; init; } = Style;
        [Wire("type")] public DisplayNamesType Type { get; init; } = Type;
        [Wire("fallback")] public DisplayNamesFallback Fallback { get; init; } = Fallback;
        [Wire("languageDisplay")] public DisplayNamesLanguageDisplay? LanguageDisplay { get; init; } = LanguageDisplay;
    }

    /// <summary>
    /// Projection of JavaScript's <c>Intl.DisplayNames</c> constructor host.
    /// JavaScript <c>Intl.DisplayNames</c> 构造器宿主投影。
    /// </summary>
    [Wire("DisplayNames")]
    public sealed class DisplayNames
    {
        /// <summary>
        /// Gets JavaScript <c>Intl.DisplayNames.prototype</c> object.
        /// Keeping this on the constructor host preserves the recognizable runtime host boundary.
        /// 获取 JavaScript <c>Intl.DisplayNames.prototype</c> 对象；保留在构造器宿主上可维持可辨识的运行时宿主边界。
        /// </summary>
        [Wire("prototype")]
        public extern static DisplayNames Prototype { get; }

        /// <summary>
        /// C# convenience overload for JavaScript form that omits <c>locales</c> and supplies options only.
        /// This exists because C# cannot naturally express an omitted leading optional argument at construction sites.
        /// JavaScript 形式中省略 <c>locales</c>、仅提供 options 的 C# 便利重载；C# 无法自然表达省略前导可选参数。
        /// </summary>
        [Snippet("new Intl.DisplayNames(void 0, __arg1)")] public extern DisplayNames(DisplayNamesOptions options);

        /// <summary>
        /// Creates display names for a locale identifier and options. 为 locale 标识符和 options 创建显示名称格式化器。
        /// </summary>
        public extern DisplayNames(string locales, DisplayNamesOptions options);

        /// <summary>Creates display names for a locale list and options. 为 locale 列表和 options 创建显示名称格式化器。</summary>
        public extern DisplayNames(IEnumerable<string> locales, DisplayNamesOptions options);

        /// <summary>
        /// The Intl.DisplayNames.supportedLocalesOf() static method returns an array containing those of the provided locales that are supported in display names without having to fall back to the runtime's default locale.
        /// </summary>
        [Wire("supportedLocalesOf")]
        public static extern string[] SupportedLocalesOf(string locales);

        /// <summary>
        /// The Intl.DisplayNames.supportedLocalesOf() static method returns an array containing those of the provided locales that are supported in display names without having to fall back to the runtime's default locale.
        /// </summary>
        [Wire("supportedLocalesOf")]
        public static extern string[] SupportedLocalesOf(IEnumerable<string> locales);

        /// <summary>
        /// The Intl.DisplayNames.supportedLocalesOf() static method returns an array containing those of the provided locales that are supported in display names without having to fall back to the runtime's default locale.
        /// </summary>
        [Wire("supportedLocalesOf")]
        public static extern string[] SupportedLocalesOf(string locales, DisplayNamesOptions options);

        /// <summary>
        /// The Intl.DisplayNames.supportedLocalesOf() static method returns an array containing those of the provided locales that are supported in display names without having to fall back to the runtime's default locale.
        /// </summary>
        [Wire("supportedLocalesOf")]
        public static extern string[] SupportedLocalesOf(IEnumerable<string> locales, DisplayNamesOptions options);

        /// <summary>
        /// Returns the localized display name for the supplied code.
        /// JavaScript may return <c>undefined</c> when no display name exists, so the C# projection stays nullable and maps that absence to <see langword="null"/>.
        /// 返回给定代码的本地化显示名称；JavaScript 无显示名称时可能返回 <c>undefined</c>，故 C# 投影保持可空并将缺失映射为 <see langword="null"/>。
        /// </summary>
        [Wire("of")]
        public extern string? Of(string code);

        /// <summary>Returns runtime-resolved display-name options. 返回运行时解析后的显示名称选项。</summary>
        [Wire("resolvedOptions")]
        public extern ResolvedDisplayNamesOptions ResolvedOptions();
    }

    /// <summary>Text segmentation granularity. 文本分词粒度。</summary>
    [String]
    public enum SegmenterGranularity
    {
        /// <summary>
        /// Split the input into segments at grapheme cluster (user-perceived character) boundaries, as determined by the locale.
        /// </summary>
        [Wire("grapheme")]
        Grapheme,
        /// <summary>
        /// Split the input into segments at word boundaries, as determined by the locale.
        /// </summary>
        [Wire("word")]
        Word,
        /// <summary>
        /// Split the input into segments at sentence boundaries, as determined by the locale.
        /// </summary>
        [Wire("sentence")]
        Sentence
    }

    /// <summary>
    /// Configuration object for <c>Intl.Segmenter</c>.
    /// <c>Intl.Segmenter</c> 的配置对象。
    /// </summary>
    [Shape]
    public class SegmenterOptions(
        LocaleMatcher? LocaleMatcher = null,
        SegmenterGranularity? Granularity = null)
    {
        [Wire("localeMatcher")] public LocaleMatcher? LocaleMatcher { get; init; } = LocaleMatcher;
        [Wire("granularity")] public SegmenterGranularity? Granularity { get; init; } = Granularity;
    }

    /// <summary>
    /// JavaScript object shape returned by <c>Intl.Segmenter.prototype.resolvedOptions()</c>.
    /// <c>Intl.Segmenter.prototype.resolvedOptions()</c> 返回的 JavaScript 对象形状。
    /// </summary>
    [Shape]
    public class ResolvedSegmenterOptions(
        string Locale,
        SegmenterGranularity Granularity)
    {
        [Wire("locale")] public string Locale { get; init; } = Locale;
        [Wire("granularity")] public SegmenterGranularity Granularity { get; init; } = Granularity;
    }

    /// <summary>
    /// JavaScript object shape produced while iterating <c>Intl.Segmenter</c> results.
    /// 迭代 <c>Intl.Segmenter</c> 结果时产生的 JavaScript 对象形状。
    /// </summary>
    public sealed class SegmentData
    {
        /// <summary>Gets the segmented text. 获取分段文本。</summary>
        [Wire("segment")]
        public extern string Segment { get; }

        /// <summary>Gets the zero-based UTF-16 code-unit index in the input. 获取输入中的零基 UTF-16 代码单元索引。</summary>
        [Wire("index")]
        public extern Number Index { get; }

        /// <summary>Gets the original input text. 获取原始输入文本。</summary>
        [Wire("input")]
        public extern string Input { get; }

        /// <summary>
        /// Gets whether the segment is word-like for word segmentation.
        /// JavaScript leaves this absent for other granularities, so the host projection stays nullable.
        /// 获取分词模式下该段是否为 word-like；JavaScript 在其他粒度下省略此字段，因此宿主投影保持可空。
        /// </summary>
        [Wire("isWordLike")]
        public extern bool? IsWordLike { get; }
    }

    /// <summary>
    /// JavaScript iterable object returned by <c>Intl.Segmenter.prototype.segment()</c>.
    /// This is not a global host; it models the runtime result object directly, including <c>containing()</c>.
    /// <c>Intl.Segmenter.prototype.segment()</c> 返回的 JavaScript iterable 对象；不是全局宿主，直接建模运行时结果对象（包括 <c>containing()</c>）。
    /// </summary>
    public sealed class Segments : IEnumerable<SegmentData>
    {
        /// <summary>
        /// Returns the segment containing the supplied code-unit index, or <see langword="null"/> when the index is outside the input.
        /// 返回包含给定代码单元索引的分段；索引超出输入时为 <see langword="null"/>。
        /// </summary>
        [Wire("containing")]
        public extern SegmentData? Containing(Number index);

        extern IEnumerator<SegmentData> IEnumerable<SegmentData>.GetEnumerator();

        extern IEnumerator IEnumerable.GetEnumerator();
    }

    /// <summary>
    /// Projection of JavaScript's <c>Intl.Segmenter</c> constructor host.
    /// JavaScript <c>Intl.Segmenter</c> 构造器宿主投影。
    /// </summary>
    [Wire("Segmenter")]
    public sealed class Segmenter
    {
        /// <summary>
        /// Gets JavaScript <c>Intl.Segmenter.prototype</c> object.
        /// Keeping this on the constructor host preserves the recognizable runtime host boundary.
        /// 获取 JavaScript <c>Intl.Segmenter.prototype</c> 对象；保留在构造器宿主上可维持可辨识的运行时宿主边界。
        /// </summary>
        [Wire("prototype")]
        public extern static Segmenter Prototype { get; }

        /// <summary>Creates a segmenter using runtime defaults. 使用运行时默认设置创建分词器。</summary>
        public extern Segmenter();

        /// <summary>
        /// Creates a segmenter for a locale identifier. 为 locale 标识符创建分词器。
        /// </summary>
        public extern Segmenter(string locales);

        /// <summary>Creates a segmenter for a locale list. 为 locale 列表创建分词器。</summary>
        public extern Segmenter(IEnumerable<string> locales);

        /// <summary>
        /// C# convenience overload for JavaScript form that omits <c>locales</c> and supplies options only.
        /// This exists because C# cannot naturally express an omitted leading optional argument at construction sites.
        /// JavaScript 形式中省略 <c>locales</c>、仅提供 options 的 C# 便利重载；C# 无法自然表达省略前导可选参数。
        /// </summary>
        [Snippet("new Intl.Segmenter(void 0, __arg1)")] public extern Segmenter(SegmenterOptions options);

        /// <summary>Creates a segmenter for a locale and options. 为 locale 和 options 创建分词器。</summary>
        public extern Segmenter(string locales, SegmenterOptions options);

        /// <summary>Creates a segmenter for a locale list and options. 为 locale 列表和 options 创建分词器。</summary>
        public extern Segmenter(IEnumerable<string> locales, SegmenterOptions options);

        /// <summary>
        /// The Intl.Segmenter.supportedLocalesOf() static method returns an array containing those of the provided locales that are supported in segmentation without having to fall back to the runtime's default locale.
        /// </summary>
        [Wire("supportedLocalesOf")]
        public static extern string[] SupportedLocalesOf(string locales);

        /// <summary>
        /// The Intl.Segmenter.supportedLocalesOf() static method returns an array containing those of the provided locales that are supported in segmentation without having to fall back to the runtime's default locale.
        /// </summary>
        [Wire("supportedLocalesOf")]
        public static extern string[] SupportedLocalesOf(IEnumerable<string> locales);

        /// <summary>
        /// The Intl.Segmenter.supportedLocalesOf() static method returns an array containing those of the provided locales that are supported in segmentation without having to fall back to the runtime's default locale.
        /// </summary>
        [Wire("supportedLocalesOf")]
        public static extern string[] SupportedLocalesOf(string locales, SegmenterOptions options);

        /// <summary>
        /// The Intl.Segmenter.supportedLocalesOf() static method returns an array containing those of the provided locales that are supported in segmentation without having to fall back to the runtime's default locale.
        /// </summary>
        [Wire("supportedLocalesOf")]
        public static extern string[] SupportedLocalesOf(IEnumerable<string> locales, SegmenterOptions options);

        /// <summary>
        /// Segments the input string and returns the JavaScript iterable result object.
        /// 对输入字符串分段并返回 JavaScript iterable 结果对象。
        /// </summary>
        [Wire("segment")]
        public extern Segments Segment(string input);

        /// <summary>Returns runtime-resolved segmenter options. 返回运行时解析后的分词器选项。</summary>
        [Wire("resolvedOptions")]
        public extern ResolvedSegmenterOptions ResolvedOptions();
    }
}
