using System.Text.RegularExpressions;
using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>宿主表达式与 .NET 编号替换规则分开保存。ECMAScript 允许按存在的组号前缀解释 $10。</summary>
internal sealed class RegexPattern(RegExp expression, bool ecma) : IShapeObject
{
    public RegExp Expression { get; } = expression;
    public bool Ecma { get; } = ecma;
}

/// <summary>一次匹配在原字符串里的 UTF-16 区间。未参与的组没有文本，与匹配了空串的组不同。</summary>
internal sealed class RegexCapture(string? text, int offset) : IShapeObject
{
    public string? Text { get; } = text;
    public int Offset { get; } = offset;
    public Array<RegexCapture>? Groups { get; set; }
}

/// <summary>把正则表达式的公共子集投影到 ES2022 RegExp。连续搜索使用独立游标，单次查询不修改 lastIndex。</summary>
/// <remarks>仅接受能按捕获顺序编号的组。模式翻译负责边界、字符类、锚点和选项检查，
/// 不支持的引擎选项或专有语法抛出 NotSupportedException。</remarks>
[Jazor(Op.Allowed, "System.Text.RegularExpressions.Regex")]
[Jazor(Op.Allowed, "System.Text.RegularExpressions.Capture")]
[Jazor(Op.Allowed, "System.Text.RegularExpressions.Group")]
[Jazor(Op.Allowed, "System.Text.RegularExpressions.Match")]
[Jazor(Op.Allowed, "System.Text.RegularExpressions.MatchCollection")]
[Jazor(Op.Allowed, "System.Text.RegularExpressions.GroupCollection")]
[Chunk("bcl/RegexModule.js")]
internal static partial class RegexModule
{
    private const string MatchCase = "PatternMatching.Groups";
    private const string ScanCase = "PatternMatching.Scan";
    private const string GroupTypes = "System.Text.RegularExpressions.Group|System.Text.RegularExpressions.Capture";
    private const string MatchTypes = "System.Text.RegularExpressions.Match|" + GroupTypes;

    private static RegexCapture? _emptyGroup;
    private static RegexCapture? _emptyMatch;

    [Jazor(Op.Import, "instance void System.Text.RegularExpressions.Regex::.ctor(string, System.Text.RegularExpressions.RegexOptions)",
        Context = ImportContext.ResultType, DifferentialCase = MatchCase)]
    public static RegexPattern Create(string pattern, RegexOptions options, string types)
    {
        var regex = Compile(pattern, options);
        MetadataModule.TagResult(regex, types);
        return regex;
    }

    [Jazor(Op.Import, "instance bool System.Text.RegularExpressions.Regex::IsMatch(string)", DifferentialCase = MatchCase)]
    public static bool IsMatch(RegexPattern regex, string input)
    {
        Validate(regex, input);
        return regex.Expression.Test(input);
    }

    [Jazor(Op.Import, "instance System.Text.RegularExpressions.Match System.Text.RegularExpressions.Regex::Match(string)",
        DifferentialCase = MatchCase)]
    public static RegexCapture Match(RegexPattern regex, string input)
    {
        Validate(regex, input);
        var result = regex.Expression.Exec(input);
        return result == null ? _emptyMatch ??= Capture(null) : Capture(result);
    }

    private static void Validate(RegexPattern regex, string input)
    {
        if (regex == null) throw new NullReferenceException();
        if (input == null) throw new ArgumentNullException("input");
    }

    // d 标志提供每个捕获的精确区间，不能用 indexOf 在原串中猜测重复文本的位置。
    private static RegexCapture Capture(RegExpResult? result)
    {
        var groups = new Array<RegexCapture>();
        var match = new RegexCapture(result?[0] ?? null, result == null ? 0 : (int)result.Index) { Groups = groups };
        MetadataModule.TagResult(match, MatchTypes);
        groups.Push(match);
        if (result != null)
        {
            int count = result.Length;
            for (int i = 1; i < count; i++)
            {
                var pair = result.Indices![i];
                var group = pair == null ? EmptyGroup() : Group(result[i], pair[0]);
                groups.Push(group);
            }
        }
        return match;
    }

    private static RegexCapture EmptyGroup() => _emptyGroup ??= Group(null, 0);

    private static RegexCapture Group(string? text, int index)
    {
        var group = new RegexCapture(text, index);
        MetadataModule.TagResult(group, GroupTypes);
        return group;
    }

    [Jazor(Op.Import, "instance System.Text.RegularExpressions.GroupCollection System.Text.RegularExpressions.Match::get_Groups()",
        DifferentialCase = MatchCase)]
    public static Array<RegexCapture> Groups(RegexCapture match) => match.Groups!;

    [Jazor(Op.Import, "instance System.Text.RegularExpressions.Group System.Text.RegularExpressions.GroupCollection::get_Item(int32)",
        DifferentialCase = MatchCase)]
    public static RegexCapture GetGroup(Array<RegexCapture> groups, int index) =>
        index >= 0 && index < groups.Length ? groups[index] : EmptyGroup();

    [Jazor(Op.Import, "instance bool System.Text.RegularExpressions.Group::get_Success()", DifferentialCase = MatchCase)]
    public static bool Success(RegexCapture group) => group.Text != null;

    [Jazor(Op.Import, "instance string System.Text.RegularExpressions.Capture::get_Value()", DifferentialCase = MatchCase)]
    public static string Value(RegexCapture group) => group.Text ?? "";

    [Jazor(Op.Import, "instance int32 System.Text.RegularExpressions.Capture::get_Index()", DifferentialCase = MatchCase)]
    public static int Index(RegexCapture group) => group.Offset;

    [Jazor(Op.Import, "instance int32 System.Text.RegularExpressions.Capture::get_Length()", DifferentialCase = MatchCase)]
    public static int Length(RegexCapture group) => JsRuntime.StringLength(Value(group));
}
