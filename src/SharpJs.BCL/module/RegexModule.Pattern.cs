using System.Text.RegularExpressions;
using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class RegexModule
{
    private static string? _digits;
    private static string? _word;

    private static RegexPattern Compile(string pattern, RegexOptions options)
    {
        if (pattern == null) throw new ArgumentNullException("pattern");
        const RegexOptions supported = RegexOptions.CultureInvariant | RegexOptions.IgnoreCase | RegexOptions.Multiline
            | RegexOptions.Singleline | RegexOptions.ECMAScript | RegexOptions.Compiled;
        if ((options & ~supported) != 0) throw new NotSupportedException("Unsupported RegexOptions.");
        bool ecma = (options & RegexOptions.ECMAScript) != 0;
        bool single = (options & RegexOptions.Singleline) != 0;
        bool multiple = (options & RegexOptions.Multiline) != 0;
        if (ecma && single) throw new ArgumentOutOfRangeException("options");
        var source = Translate(pattern, ecma, single, multiple);
        try { return new RegexPattern(new RegExp(source, (options & RegexOptions.IgnoreCase) != 0 ? "di" : "d"), ecma); }
        catch { throw new ArgumentException("Invalid regular expression.", "pattern"); }
    }

    // 保持非 u 模式，才能按 UTF-16 码元匹配 . 和推进空匹配。只在首次使用时借助
    // Unicode 属性生成相应的 BMP 字符类。直接套用 JS 的 \d 和 \w 会漏掉非 ASCII 字符。
    private static string Ranges(string category)
    {
        var test = new RegExp(category, "u");
        var result = "";
        for (int code = 0; code <= 0xffff; code++)
        {
            if (!test.Test(JsRuntime.FromCharCode(code))) continue;
            int start = code;
            while (code < 0xffff && test.Test(JsRuntime.FromCharCode(code + 1))) code++;
            result += JsRuntime.FromCharCode(start);
            if (start != code) result += "-" + JsRuntime.FromCharCode(code);
        }
        return result;
    }

    private static string Word(bool ecma) => ecma ? "A-Za-z0-9_\u0130" :
        _word ??= Ranges(@"[\p{L}\p{Mn}\p{Nd}\p{Pc}]");

    private static string CharacterClass(char code, bool ecma, bool inClass)
    {
        var characters = code switch
        {
            'd' or 'D' => ecma ? "0-9" : _digits ??= Ranges(@"\p{Nd}"),
            'w' or 'W' => Word(ecma),
            _ => ecma ? @"\t-\r " : @"\t-\r \x85\xa0\u1680\u2000-\u200a\u2028\u2029\u202f\u205f\u3000"
        };
        bool exclude = code is 'D' or 'W' or 'S';
        if (inClass && exclude) throw new NotSupportedException("Negated escape inside a character class.");
        if (inClass) return characters;
        return (exclude ? "[^" : "[") + characters + "]";
    }

    private static string Boundary(bool ecma, bool inverse)
    {
        string word = "[" + Word(ecma) + (ecma ? "" : "\u200c\u200d") + "]";
        var start = inverse ? "(?<=" : "(?<!";
        var end = inverse ? "(?<!" : "(?<=";
        return "(?:" + start + word + ")(?=" + word + ")|" + end + word + ")(?!" + word + "))";
    }

    private static string Translate(string text, bool ecma, bool single, bool multiple)
    {
        bool inClass = false;
        var source = "";
        for (int i = 0; i < text.Length; i++)
        {
            char current = text[i];
            if (current == '\\')
            {
                if (++i == text.Length) throw new ArgumentException("Unterminated escape.", "pattern");
                char code = text[i];
                if (code is 's' or 'S' or 'd' or 'D' or 'w' or 'W')
                    source += CharacterClass(code, ecma, inClass);
                else if (!inClass && code is 'b' or 'B')
                    source += Boundary(ecma, code == 'B');
                else if (!inClass && code is 'A' or 'z' or 'Z')
                    source += code == 'A' ? "^" : code == 'z' ? "$" : @"(?=\n?$)";
                else if (code is 'p' or 'P' or 'G' or 'k' or 'e' or 'c' || code is >= '1' and <= '9')
                    throw new NotSupportedException("Unsupported .NET regular expression escape.");
                else source += "\\" + JsRuntime.FromCharCode(code);
                continue;
            }
            if (inClass)
            {
                if (current == '[' && i > 0 && text[i - 1] == '-')
                    throw new NotSupportedException("Character class subtraction.");
                if (current == ']') inClass = false;
            }
            else if (current == '[') inClass = true;
            else if (current == '(' && i + 1 < text.Length && text[i + 1] == '?' &&
                (i + 2 >= text.Length || text[i + 2] is not (':' or '=' or '!')))
                throw new NotSupportedException("Unsupported .NET group construct.");
            else if (current == '.') { source += single ? @"[\s\S]" : @"[^\n]"; continue; }
            else if (current == '$') { source += multiple ? @"(?=\n|$)" : @"(?=\n?$)"; continue; }
            else if (current == '^' && multiple) { source += @"(?<![^\n])"; continue; }
            source += JsRuntime.FromCharCode(current);
        }
        return source;
    }
}
