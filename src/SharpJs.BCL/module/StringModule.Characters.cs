using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class StringModule
{
    /// <summary>按扩展字素簇返回 UTF-16 起点。分段使用宿主的 Unicode 数据，
    /// 不将代理项、组合重音或连接符序列中的单个码点视作独立文本元素。</summary>
    [Jazor(Op.Import, "int32[] System.Globalization.StringInfo::ParseCombiningCharacters(string)",
        DifferentialCase = "TextWindows.Graphemes")]
    public static int[] TextElementOffsets(string text)
    {
        if (text == null) throw new ArgumentNullException("str");
        var segments = new Intl.Segmenter().Segment(text);
        var iterator = JsRuntime.Iterator(segments);
        var offsets = JsRuntime.NewArray();
        while (true)
        {
            var step = JsRuntime.Next(iterator);
            if (JsRuntime.GetBoolean(step, "done")) break;
            JsRuntime.Push(offsets, JsRuntime.Get(JsRuntime.Get(step, "value"), "index"));
        }
        int count = JsRuntime.Length(offsets);
        var result = new int[count];
        for (int i = 0; i < count; i++) result[i] = JsRuntime.IntegerValue(JsRuntime.GetIndex(offsets, i));
        return result;
    }

    // CoreLib 的调用方负责校验标量并拆成代理项。此处逐码元构造字符串，不能再次按码点编码。
    [Jazor(Op.Inline, "string System.String::CreateFromChar(char)", "String.fromCharCode(__arg1)",
        DifferentialCase = "FrameworkMessages.Read")]
    public static extern string CreateFromChar(char value);

    [Jazor(Op.Inline, "string System.String::CreateFromChar(char, char)", "String.fromCharCode(__arg1, __arg2)",
        DifferentialCase = "FrameworkMessages.Read")]
    public static extern string CreateFromChar(char first, char second);

    /// <summary>返回首个 UTF-16 码元的只读引用。空字符串仍具有结束码元，不能当成 null 引用。</summary>
    [Jazor(Op.Import, "instance char& System.String::GetPinnableReference()", DifferentialCase = "TextWindows.Pinnable")]
    [Jazor(Op.Import, "instance char& System.String::GetRawStringData()", DifferentialCase = "MemoryWindows.Alias")]
    public static object? Pinnable(string text)
    {
        if (text is null) throw new NullReferenceException();
        return ArrayModule.ElementRef(text, 0, false, true);
    }

    [Jazor(Op.Import, "instance char[] System.String::ToCharArray()", DifferentialCase = "TextWindows.Characters")]
    public static char[] ToCharArray(string text)
    {
        if (text == null) throw new NullReferenceException();
        int length = JsRuntime.StringLength(text);
        var result = new char[length];
        for (int i = 0; i < length; i++) result[i] = (char)JsRuntime.CharCodeAt(text, i);
        return result;
    }

    [Jazor(Op.Import, "instance int32 System.String::IndexOfAny(char[])", DifferentialCase = "TextWindows.Characters")]
    public static int IndexOfAny(string text, object? values)
    {
        if (text == null) throw new NullReferenceException();
        if (values == null) throw new ArgumentNullException("anyOf");
        if (JsRuntime.Length(values) == 0) return -1;
        for (int i = 0; i < JsRuntime.StringLength(text); i++)
            if (SeparatorContains(values, JsRuntime.CharCodeAt(text, i))) return i;
        return -1;
    }

    [Jazor(Op.Import, "instance string System.String::Insert(int32, string)", DifferentialCase = "TextWindows.Insert")]
    public static string Insert(string text, int start, string value)
    {
        if (text == null) throw new NullReferenceException();
        if (value == null) throw new ArgumentNullException("value");
        CheckRange(text, start, 0);
        return JsRuntime.SliceText(text, 0, start) + value + JsRuntime.SliceText(text, start, JsRuntime.StringLength(text) - start);
    }

    [Jazor(Op.Import, "instance void System.String::CopyTo(System.Span<char>)", DifferentialCase = "TextWindows.Copy")]
    public static void CopyToSpan(string text, object destination)
    {
        if (text == null) throw new NullReferenceException();
        SpanModule.CopySpanTo(SpanModule.StringAsSpan(text), destination);
    }

    [Jazor(Op.Import, "instance void System.String::CopyTo(int32, char[], int32, int32)", DifferentialCase = "TextWindows.Copy")]
    public static void CopyToArray(string text, int start, object destination, int offset, int count)
    {
        if (text == null) throw new NullReferenceException();
        if (destination == null) throw new ArgumentNullException("destination");
        CheckRange(text, start, count);
        if (offset < 0 || offset > JsRuntime.Length(destination) - count)
            throw new ArgumentOutOfRangeException("destinationIndex");
        SpanModule.CopySpanTo(SpanModule.StringAsSpanSlice(text, start, count), SpanModule.MakeSpan(destination, offset, count, false));
    }

    [Snippet("(__arg1).normalize(__arg2)")]
    private static extern string NormalizeText(string text, string form);

    /// <summary>JS normalize 保留孤立代理项。托管规范化要求先拒绝无效 UTF-16 及 U+FFFE。</summary>
    [Jazor(Op.Import, "instance string System.String::Normalize(System.Text.NormalizationForm)", DifferentialCase = "TextWindows.Normalize")]
    public static string Normalize(string text, System.Text.NormalizationForm form)
    {
        if (text == null) throw new NullReferenceException();
        var name = form switch
        {
            System.Text.NormalizationForm.FormC => "NFC",
            System.Text.NormalizationForm.FormD => "NFD",
            System.Text.NormalizationForm.FormKC => "NFKC",
            System.Text.NormalizationForm.FormKD => "NFKD",
            _ => throw new ArgumentException("Invalid normalization form.")
        };
        for (int i = 0; i < JsRuntime.StringLength(text); i++)
        {
            int code = JsRuntime.CharCodeAt(text, i);
            if (code == 0xfffe) throw new ArgumentException("Invalid character.");
            if (code < 0xd800 || code > 0xdfff) continue;
            if (code >= 0xdc00 || ++i == JsRuntime.StringLength(text) || JsRuntime.CharCodeAt(text, i) is < 0xdc00 or > 0xdfff)
                throw new ArgumentException("Invalid surrogate.");
        }
        return NormalizeText(text, name);
    }

    [Jazor(Op.Import, "instance void System.String::.ctor(char[])", DifferentialCase = "TextCodecs.Characters")]
    public static string FromArray(object? chars) => SpanModule.SpanToString(SpanModule.SpanFromArray(chars));

    [Jazor(Op.Import, "instance void System.String::.ctor(char[], int32, int32)", DifferentialCase = "TextCodecs.Characters")]
    public static string FromRange(object? chars, int start, int count)
    {
        if (JsRuntime.IsNullish(chars)) throw new ArgumentNullException("value");
        if (start < 0) throw new ArgumentOutOfRangeException("startIndex");
        if (count < 0) throw new ArgumentOutOfRangeException("length");
        if (start > JsRuntime.Length(chars) - count) throw new ArgumentOutOfRangeException("startIndex");
        return SpanModule.SpanToString(SpanModule.MakeSpan(chars, start, count, false));
    }

    /// <summary>char 表示单个 UTF-16 码元，不能按 Unicode 标量或十进制文本查找。</summary>
    [Jazor(Op.Import, "instance int32 System.String::IndexOf(char)", DifferentialCase = "OrdinalText.Character")]
    public static int IndexOfChar(string text, char value)
    {
        if (JsRuntime.IsNullish(text)) throw new NullReferenceException();
        return JsRuntime.StringIndexOf(text, JsRuntime.FromCharCode(value));
    }

    [Jazor(Op.Import, "instance int32 System.String::LastIndexOf(char)", DifferentialCase = "OrdinalText.Character")]
    public static int LastIndexOfChar(string text, char value)
    {
        if (JsRuntime.IsNullish(text)) throw new NullReferenceException();
        return JsRuntime.LastIndexOf(text, JsRuntime.FromCharCode(value));
    }

    [Jazor(Op.Import, "instance int32 System.String::LastIndexOf(char, int32)", DifferentialCase = "TextEditing.Window")]
    public static int LastIndexOfCharFrom(string text, char value, int start)
    {
        if (text is null) throw new NullReferenceException();
        if (JsRuntime.StringLength(text) == 0) return -1;
        if (start < 0 || start >= JsRuntime.StringLength(text)) throw new ArgumentOutOfRangeException("startIndex");
        return JsRuntime.LastIndexOf(JsRuntime.SliceText(text, 0, start + 1), JsRuntime.FromCharCode(value));
    }

    [Jazor(Op.Import, "instance bool System.String::TryCopyTo(System.Span<char>)", DifferentialCase = "TextEditing.Window")]
    public static bool TryCopyTo(string text, object? destination)
    {
        if (text is null) throw new NullReferenceException();
        return SpanModule.TryCopySpanTo(SpanModule.MakeSpan(text, 0, JsRuntime.StringLength(text), true), destination);
    }

    [Jazor(Op.Import, "instance bool System.String::Contains(char)", DifferentialCase = "OrdinalText.Character")]
    public static bool ContainsChar(string text, char value) => IndexOfChar(text, value) >= 0;

    [Jazor(Op.Import, "instance bool System.String::StartsWith(char)", DifferentialCase = "OrdinalText.Character")]
    public static bool StartsWithChar(string text, char value)
    {
        if (JsRuntime.IsNullish(text)) throw new NullReferenceException();
        return JsRuntime.StartsWith(text, JsRuntime.FromCharCode(value));
    }

    [Jazor(Op.Import, "instance bool System.String::EndsWith(char)", DifferentialCase = "OrdinalText.Character")]
    public static bool EndsWithChar(string text, char value)
    {
        if (JsRuntime.IsNullish(text)) throw new NullReferenceException();
        return JsRuntime.EndsWith(text, JsRuntime.FromCharCode(value));
    }

    [Jazor(Op.Import, "instance string System.String::Replace(char, char)", DifferentialCase = "OrdinalText.Replace")]
    public static string ReplaceChar(string text, char oldValue, char newValue)
    {
        if (JsRuntime.IsNullish(text)) throw new NullReferenceException();
        return ReplaceLiteral(text, JsRuntime.FromCharCode(oldValue), JsRuntime.FromCharCode(newValue));
    }

    [Snippet("(__arg1).indexOf(__arg2, __arg3)")]
    private static extern int SearchFrom(string text, string value, int start);

    [Jazor(Op.Import, "instance int32 System.String::IndexOf(char, int32)", DifferentialCase = "OrdinalText.CharacterFrom")]
    public static int IndexOfCharFrom(string text, char value, int start)
    {
        if (JsRuntime.IsNullish(text)) throw new NullReferenceException();
        CheckRange(text, start, 0);
        return SearchFrom(text, JsRuntime.FromCharCode(value), start);
    }

    [Jazor(Op.Import, "instance int32 System.String::IndexOf(char, int32, int32)", DifferentialCase = "OrdinalText.CharacterRange")]
    public static int IndexOfCharWithin(string text, char value, int start, int count)
    {
        if (JsRuntime.IsNullish(text)) throw new NullReferenceException();
        CheckRange(text, start, count);
        int result = SearchFrom(text, JsRuntime.FromCharCode(value), start);
        return result < start + count ? result : -1;
    }

    private static void CheckRange(string text, int start, int count)
    {
        int length = JsRuntime.StringLength(text);
        if (start < 0 || start > length) throw new ArgumentOutOfRangeException("startIndex");
        if (count < 0 || count > length - start) throw new ArgumentOutOfRangeException("count");
    }
}
