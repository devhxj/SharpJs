using System.Text.RegularExpressions;
using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class RegexModule
{
    private static RegExp Cursor(RegexPattern regex, string input)
    {
        Validate(regex, input);
        return new RegExp(regex.Expression, regex.Expression.Flags + "g");
    }

    private static RegExpResult? Advance(RegExp cursor, string input)
    {
        var result = cursor.Exec(input);
        // RegExp.exec 在空匹配后仍指向原位置。消费方共享的游标按一个码元推进，
        // 末尾的空匹配也只能返回一次，否则下一次 exec 将永久重复。
        if (result != null && JsRuntime.StringLength(result[0]!) == 0)
            cursor.LastIndex = (int)result.Index + 1;
        return result;
    }

    [Jazor(Op.Import, "instance System.Text.RegularExpressions.MatchCollection System.Text.RegularExpressions.Regex::Matches(string)",
        Context = ImportContext.ResultType, DifferentialCase = ScanCase)]
    public static Array<RegexCapture> Matches(RegexPattern regex, string input, string types)
    {
        var cursor = Cursor(regex, input);
        var matches = new Array<RegexCapture>();
        MetadataModule.TagResult(matches, types);
        while (Advance(cursor, input) is { } result) matches.Push(Capture(result));
        return matches;
    }

    [Jazor(Op.Import, "instance int32 System.Text.RegularExpressions.MatchCollection::get_Count()", DifferentialCase = ScanCase)]
    public static int Count(Array<RegexCapture> matches) => matches.Length;

    [Jazor(Op.Import, "instance System.Text.RegularExpressions.Match System.Text.RegularExpressions.MatchCollection::get_Item(int32)",
        DifferentialCase = ScanCase)]
    public static RegexCapture GetMatch(Array<RegexCapture> matches, int index)
    {
        if (index < 0 || index >= matches.Length) throw new ArgumentOutOfRangeException("i");
        return matches[index];
    }

    [Jazor(Op.Import, "instance string[] System.Text.RegularExpressions.Regex::Split(string)", DifferentialCase = ScanCase)]
    public static string[] Split(RegexPattern regex, string input)
    {
        var cursor = Cursor(regex, input);
        var parts = new string[0];
        int offset = 0;
        while (Advance(cursor, input) is { } match)
        {
            int index = match.Index;
            JsRuntime.Push(parts, JsRuntime.SliceText(input, offset, index - offset));
            // 未命中的组不占用结果位置。JS split 在这里会产生 undefined。
            for (int i = 1; i < (int)match.Length; i++)
                if (match[i] is { } text) JsRuntime.Push(parts, text);
            offset = index + JsRuntime.StringLength(match[0]!);
        }
        JsRuntime.Push(parts, JsRuntime.SliceText(input, offset, input.Length - offset));
        return parts;
    }

    [Jazor(Op.Import, "string System.Text.RegularExpressions.Regex::Replace(string, string, string)", DifferentialCase = ScanCase)]
    public static string ReplacePattern(string input, string pattern, string replacement) =>
        Replace(Compile(pattern, RegexOptions.None), input, replacement);

    [Jazor(Op.Import, "instance string System.Text.RegularExpressions.Regex::Replace(string, string)", DifferentialCase = ScanCase)]
    public static string Replace(RegexPattern regex, string input, string replacement)
    {
        var cursor = Cursor(regex, input);
        if (replacement == null) throw new ArgumentNullException("replacement");
        int offset = 0;
        var output = "";
        while (Advance(cursor, input) is { } match)
        {
            int index = match.Index;
            output += JsRuntime.SliceText(input, offset, index - offset);
            offset = index + JsRuntime.StringLength(match[0]!);
            output += Expand(replacement, match, input, index, offset, regex.Ecma);
        }
        return output + JsRuntime.SliceText(input, offset, input.Length - offset);
    }

    // 默认规则下不存在第十组的 $10 是字面文本。ECMAScript 模式允许匹配 $1 后保留 "0"。
    private static string Expand(string replacement, RegExpResult match, string input, int start, int end, bool ecma)
    {
        var output = "";
        for (int i = 0; i < replacement.Length; i++)
        {
            if (replacement[i] != '$' || i + 1 == replacement.Length)
            {
                output += JsRuntime.FromCharCode(replacement[i]);
                continue;
            }
            char next = replacement[i + 1];
            if (next == '$') output += "$";
            else if (next == '&') output += match[0];
            else if (next == '_') output += input;
            else if (next == '\x60') output += JsRuntime.SliceText(input, 0, start);
            else if (next == '\'') output += JsRuntime.SliceText(input, end, input.Length - end);
            else if (next == '+') output += match[(int)match.Length - 1] ?? "";
            else
            {
                bool braces = next == '{';
                int first = i + (braces ? 2 : 1), last = first;
                int group = 0;
                while (last < replacement.Length && replacement[last] is >= '0' and <= '9')
                {
                    int candidate = checked(group * 10 + (replacement[last] - '0'));
                    if (ecma && !braces && candidate >= (int)match.Length) break;
                    group = candidate;
                    last++;
                }
                if (first == last || group >= (int)match.Length || braces && (last == replacement.Length || replacement[last] != '}'))
                {
                    output += "$";
                    continue;
                }
                output += match[group] ?? "";
                i = braces ? last : last - 1;
                continue;
            }
            i++;
        }
        return output;
    }
}
