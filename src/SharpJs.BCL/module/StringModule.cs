using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>
/// System.String bindings use internal <see cref="JsRuntime"/> operations for CLR-specific null and UTF-16 semantics.
/// </summary>
[SharpJs.Web.Chunk("bcl/StringModule.js")]
internal static partial class StringModule
{
    [Jazor(Op.Inline, "ldsfld string System.String::Empty", "\"\"",
        Note = "Reading the immutable empty string has no observable side effects.",
        DifferentialCase = "Strings.Empty")]
    public static extern string _2ec7f43f56a03a17();

    /// <summary>重复一个 UTF-16 码元。负次数在进入 JS repeat 前抛出 CLR 参数异常。</summary>
    [Jazor(Op.Import, "instance void System.String::.ctor(char, int32)", DifferentialCase = "Strings.Repeat")]
    public static string Repeat(char value, int count)
    {
        if (count < 0) throw new ArgumentOutOfRangeException(nameof(count));
        return JsRuntime.RepeatText(JsRuntime.FromCharCode(value), count);
    }

    /// <summary>string System.String::Concat(string, string)</summary>
    [Jazor(Op.Import,
        "string System.String::Concat(string, string)",
        Note = "null operands coerce to empty string, matching System.String.Concat (GOAL §6.7).",
        Optimize = ScalarRewrite.Concatenate, DifferentialCase = "Greetings.Create")]
    public static string _ed4005d0c4e10889(string? a, string? b)
        => JsRuntime.Concat2(a, b);

    /// <summary>instance int32 System.String::get_Length()</summary>
    [Jazor(Op.Import,
        "instance int32 System.String::get_Length()",
        Note = "Matches UTF-16 code unit length; throws NullReferenceException on null.",
        Optimize = ScalarRewrite.StringLength, DifferentialCase = "Strings.Length")]
    public static int _108a0cebdc4430d6(string s)
    {
        if (s is null) throw new NullReferenceException();
        return JsRuntime.StringLength(s);
    }

    /// <summary>instance char System.String::get_Chars(int32)</summary>
    [Jazor(Op.Import,
        "instance char System.String::get_Chars(int32)",
        Note = "Returns UTF-16 code unit; throws NullReferenceException on null or IndexOutOfRangeException when out of bounds.",
        Optimize = ScalarRewrite.StringCharacter, DifferentialCase = "Ranges.StringFromEnd")]
    public static char _c1eba4adc0194ef4(string s, int index)
    {
        if (s is null) throw new NullReferenceException();
        if (index < 0 || index >= JsRuntime.StringLength(s))
            throw new IndexOutOfRangeException();
        return (char)JsRuntime.StringCharCodeAt(s, index);
    }

    /// <summary>instance string System.String::ToUpperInvariant()</summary>
    [Jazor(Op.Import,
        "instance string System.String::ToUpperInvariant()",
        Note = "Invariant casing maps each scalar independently without length expansion.",
        DifferentialCase = "Strings.UpperLower")]
    public static string _f3b7f76a23265027(string s)
    {
        if (s is null) throw new NullReferenceException();
        return ChangeCase(s, upper: true, ordinal: false);
    }

    /// <summary>instance string System.String::ToLowerInvariant()</summary>
    [Jazor(Op.Import,
        "instance string System.String::ToLowerInvariant()",
        Note = "Invariant casing excludes contextual final sigma and length expansion.",
        DifferentialCase = "Strings.UpperLower")]
    public static string _9b0fa46f488792e9(string s)
    {
        if (s is null) throw new NullReferenceException();
        return ChangeCase(s, upper: false, ordinal: false);
    }

    /// <summary>instance string System.String::Trim()</summary>
    [Jazor(Op.Import,
        "instance string System.String::Trim()",
        Note = "Trims leading and trailing Unicode whitespace.",
        DifferentialCase = "Strings.Trim")]
    public static string _275e58df5357424c(string s)
    {
        if (s is null) throw new NullReferenceException();
        return Trim(s);
    }

    /// <summary>bool System.String::IsNullOrWhiteSpace(string)</summary>
    [Jazor(Op.Import,
        "bool System.String::IsNullOrWhiteSpace(string)",
        Note = "Uses CLR whitespace including U+0085 and excluding U+FEFF.",
        DifferentialCase = "Strings.NullChecks")]
    public static bool _6a9654f8b647bb98(string? s)
    {
        if (s is null) return true;
        return JsRuntime.StringLength(Trim(s)) == 0;
    }

    /// <summary>bool System.String::op_Equality(string, string)</summary>
    [Jazor(Op.Import,
        "bool System.String::op_Equality(string, string)",
        Note = "Exact ordinal equality with null treated consistently.",
        Optimize = ScalarRewrite.StringEquality, DifferentialCase = "Strings.CompareEq")]
    public static bool _9b73fcd16f4f84ce(string? a, string? b)
        => JsRuntime.Equal(a, b);

    /// <summary>string System.String::Concat(string, string, string)</summary>
    [Jazor(Op.Import,
        "string System.String::Concat(string, string, string)",
        Note = "Self-hosted C# binding composed over JsRuntime.Concat2; null operands coerce to empty string.",
        Optimize = ScalarRewrite.Concatenate, DifferentialCase = "Strings.Concat3")]
    public static string _8a1c3de10a2a14b1(string? a, string? b, string? c)
        => JsRuntime.Concat2(JsRuntime.Concat2(a, b), c);

    /// <summary>string System.String::Concat(string, string, string, string)</summary>
    [Jazor(Op.Import,
        "string System.String::Concat(string, string, string, string)",
        Note = "Self-hosted C# binding composed over JsRuntime.Concat2; null operands coerce to empty string.",
        Optimize = ScalarRewrite.Concatenate, DifferentialCase = "Strings.Concat4")]
    public static string _850320c7647fe9a4(string? a, string? b, string? c, string? d)
        => JsRuntime.Concat2(JsRuntime.Concat2(a, b), JsRuntime.Concat2(c, d));

    /// <summary>按源序列顺序消费一次，null 元素占一个空字段。枚举结束或抛出时均释放游标。</summary>
    [Jazor(Op.Import, "string System.String::Join(string, System.Collections.Generic.IEnumerable<string>)",
        DifferentialCase = "ListMutations.Join")]
    public static string JoinStrings(string? separator, object? values) => JoinSequence(separator, values, true);

    [Jazor(Op.Import, "generic<1> string System.String::Join(string, System.Collections.Generic.IEnumerable<T>)",
        DifferentialCase = "CompositeText.Join")]
    public static string JoinValues(string? separator, object? values) => JoinSequence(separator, values, false);

    private static string JoinSequence(string? separator, object? values, bool strings)
    {
        if (JsRuntime.IsNullish(values)) throw new ArgumentNullException("values");
        var cursor = CollectionModule.GetIterator(values);
        var parts = new SharpJs.Web.Array<string>();
        try
        {
            while (true)
            {
                var step = JsRuntime.Next(cursor);
                if (JsRuntime.GetBoolean(step, "done")) return parts.Join(separator ?? "");
                // T 可为值类型。先按源序列的闭合类型装箱，再通过 Object 槽调用用户重写。
                // 直接使用 JS join 会改变 bool、char 和 enum 的文本，并延迟 ToString 到枚举结束后。
                parts.Push(strings ? JsRuntime.GetText(step, "value") ?? "" :
                    CollectionModule.BoxElement(values, JsRuntime.Get(step, "value"))?.ToString() ?? "");
            }
        }
        finally { JsRuntime.CloseIterator(cursor); }
    }

    [Jazor(Op.Import, "string System.String::Join(string, object[])", DifferentialCase = "CompositeText.Join")]
    public static string JoinObjects(string? separator, object?[]? values)
    {
        if (values is null) throw new ArgumentNullException("values");
        return JoinSpan(separator, values);
    }

    [Jazor(Op.Import, "string System.String::Join(string, System.ReadOnlySpan<object>)", DifferentialCase = "CompositeText.Join")]
    public static string JoinSpan(string? separator, ReadOnlySpan<object?> values)
    {
        // 各元素的 ToString 可能修改同一窗口的后续元素，必须逐个读取。
        var parts = new SharpJs.Web.Array<string>();
        for (int i = 0; i < values.Length; i++) parts.Push(values[i]?.ToString() ?? "");
        return parts.Join(separator ?? "");
    }

    /// <summary>string System.String::Join(string, string[])</summary>
    [Jazor(Op.Import,
        "string System.String::Join(string, string[])",
        Note = "Self-hosted C# binding composed over JsRuntime.Concat2; null separator and elements coerce to empty string.",
        DifferentialCase = "Strings.Join")]
    public static string _b3781958dfa71c6e(string? separator, string?[] values)
    {
        if (values is null) throw new ArgumentNullException("values");
        return JoinRange(separator, values, 0, values.Length);
    }

    [Jazor(Op.Import, "string System.String::Join(string, string[], int32, int32)", DifferentialCase = "TextEditing.Fields")]
    public static string JoinRange(string? separator, string?[] values, int start, int count)
    {
        if (values is null) throw new ArgumentNullException("value");
        if (start < 0) throw new ArgumentOutOfRangeException("startIndex");
        if (count < 0) throw new ArgumentOutOfRangeException("count");
        if (start > values.Length - count) throw new ArgumentOutOfRangeException("startIndex");
        if (count == 0) return "";
        var sep = separator ?? "";
        var result = values[start] ?? "";
        for (var i = start + 1; i < start + count; i++)
            result = JsRuntime.Concat2(JsRuntime.Concat2(result, sep), values[i]);
        return result;
    }

    /// <summary>instance bool System.String::Contains(string)</summary>
    [Jazor(Op.Import,
        "instance bool System.String::Contains(string)",
        Note = "Self-hosted C# binding with null guards over JsRuntime.Includes (ordinal search).",
        DifferentialCase = "Strings.Contains")]
    public static bool _6013ccfffe9216c8(string s, string value)
    {
        if (s is null) throw new NullReferenceException();
        if (value is null) throw new ArgumentNullException("value");
        return JsRuntime.Includes(s, value);
    }

    /// <summary>instance bool System.String::StartsWith(string)</summary>
    [Jazor(Op.Import,
        "instance bool System.String::StartsWith(string)",
        Note = "Self-hosted C# binding with null guards over JsRuntime.StartsWith (ordinal prefix check).",
        DifferentialCase = "Strings.StartsWith")]
    public static bool _bbb63a4a80bfa67b(string s, string value)
    {
        if (s is null) throw new NullReferenceException();
        if (value is null) throw new ArgumentNullException("value");
        return JsRuntime.StartsWith(s, value);
    }

    /// <summary>instance bool System.String::EndsWith(string)</summary>
    [Jazor(Op.Import,
        "instance bool System.String::EndsWith(string)",
        Note = "Self-hosted C# binding with null guards over JsRuntime.EndsWith (ordinal suffix check).",
        DifferentialCase = "Strings.EndsWith")]
    public static bool _67a378a45a4d18f1(string s, string value)
    {
        if (s is null) throw new NullReferenceException();
        if (value is null) throw new ArgumentNullException("value");
        return JsRuntime.EndsWith(s, value);
    }

    /// <summary>instance string System.String::Replace(string, string)</summary>
    [Jazor(Op.Import,
        "instance string System.String::Replace(string, string)",
        Note = "Literal ordinal replacement. Null deletes matches and $ has no substitution syntax.",
        DifferentialCase = "Strings.Replace")]
    public static string _a3e527a5dbffec72(string s, string oldValue, string? newValue)
    {
        if (s is null) throw new NullReferenceException();
        if (oldValue is null) throw new ArgumentNullException("oldValue");
        if (JsRuntime.StringLength(oldValue) == 0) throw new ArgumentException(FrameworkResources.Argument_EmptyString, "oldValue");
        return ReplaceLiteral(s, oldValue, newValue);
    }

    // JS replaceAll 的字符串替换参数会解释 $&、$$、$` 和 $'。用字符串分隔后连接可原样保留它们。
    [Snippet("(__arg1).split(__arg2).join(__arg3 ?? \"\")")]
    private static extern string ReplaceLiteral(string value, string oldValue, string? newValue);

    [Jazor(Op.Import, "instance string System.String::Remove(int32, int32)", DifferentialCase = "TextEditing.Window")]
    public static string RemoveRange(string text, int start, int count)
    {
        if (text is null) throw new NullReferenceException();
        int length = JsRuntime.StringLength(text);
        if (start < 0) throw new ArgumentOutOfRangeException("startIndex");
        if (count < 0 || start > length - count) throw new ArgumentOutOfRangeException("count");
        return count == 0 ? text : JsRuntime.Concat2(JsRuntime.SliceText(text, 0, start),
            JsRuntime.SliceText(text, start + count, length - start - count));
    }

    /// <summary>instance string System.String::Substring(int32)</summary>
    [Jazor(Op.Import,
        "instance string System.String::Substring(int32)",
        Note = "Self-hosted C# binding over JsRuntime.Slice; throws ArgumentOutOfRangeException outside [0, Length].",
        Optimize = ScalarRewrite.StringSlice, DifferentialCase = "Strings.Substring1")]
    public static string _d4513492f3afc741(string s, int start)
    {
        if (s is null) throw new NullReferenceException();
        var len = JsRuntime.StringLength(s);
        if (start < 0 || start > len) throw new ArgumentOutOfRangeException("startIndex");
        return JsRuntime.SliceText(s, start, len - start);
    }

    /// <summary>instance string System.String::Substring(int32, int32)</summary>
    [Jazor(Op.Import,
        "instance string System.String::Substring(int32, int32)",
        Note = "Self-hosted C# binding with overflow-safe bounds check over JsRuntime.Slice.",
        Optimize = ScalarRewrite.StringSlice, DifferentialCase = "Strings.Substring")]
    public static string _7aecef16f5f90368(string s, int start, int length)
    {
        if (s is null) throw new NullReferenceException();
        var len = JsRuntime.StringLength(s);
        if (start < 0 || start > len) throw new ArgumentOutOfRangeException("startIndex");
        if (length < 0 || start > len - length) throw new ArgumentOutOfRangeException("length");
        return JsRuntime.SliceText(s, start, length);
    }

    /// <summary>instance int32 System.String::IndexOf(string)</summary>
    [Jazor(Op.Import,
        "instance int32 System.String::IndexOf(string)",
        Note = "Self-hosted C# binding over JsRuntime.IndexOf (ordinal search); throws ArgumentNullException on null value.",
        DifferentialCase = "Strings.IndexOf")]
    public static int _6a06b2ed9198396f(string s, string value)
    {
        if (s is null) throw new NullReferenceException();
        if (value is null) throw new ArgumentNullException("value");
        return JsRuntime.StringIndexOf(s, value);
    }

    /// <summary>instance int32 System.String::LastIndexOf(string)</summary>
    [Jazor(Op.Import,
        "instance int32 System.String::LastIndexOf(string)",
        Note = "Self-hosted C# binding over JsRuntime.LastIndexOf (ordinal reverse search); throws ArgumentNullException on null value.",
        DifferentialCase = "Strings.LastIndexOf")]
    public static int _94c8cf38a1d97c60(string s, string value)
    {
        if (s is null) throw new NullReferenceException();
        if (value is null) throw new ArgumentNullException("value");
        return JsRuntime.LastIndexOf(s, value);
    }

    /// <summary>bool System.String::IsNullOrEmpty(string)</summary>
    [Jazor(Op.Import,
        "bool System.String::IsNullOrEmpty(string)",
        Note = "Self-hosted C# binding over JsRuntime.Length; exact match for null or empty string.",
        Optimize = ScalarRewrite.StringNullOrEmpty, DifferentialCase = "Strings.NullChecks")]
    public static bool _12fb2fe624432eb1(string? s)
    {
        if (s is null) return true;
        return JsRuntime.StringLength(s) == 0;
    }

    /// <summary>bool System.String::op_Inequality(string, string)</summary>
    [Jazor(Op.Import,
        "bool System.String::op_Inequality(string, string)",
        Note = "Self-hosted C# binding over JsRuntime.Equal; exact ordinal inequality.",
        Optimize = ScalarRewrite.StringInequality, DifferentialCase = "Strings.CompareEq")]
    public static bool _a4879e29d219af22(string? a, string? b)
        => !JsRuntime.Equal(a, b);

    [Jazor(Op.Import, "instance string[] System.String::Split(char, System.StringSplitOptions)",
        DifferentialCase = "language:m16-contracts/M16SplitArguments.cs")]
    public static object? SplitCharOptions(string s, char separator, int options)
        => SplitCharCountOptions(s, separator, int.MaxValue, options);

    [Jazor(Op.Import, "instance string[] System.String::Split(char[])",
        DifferentialCase = "language:m16-contracts/M16SplitArguments.cs")]
    public static object? SplitChars(string s, object? separators)
        => SplitCharsCountOptions(s, separators, int.MaxValue, 0);

    [Jazor(Op.Import, "instance string[] System.String::Split(char[], int32)",
        DifferentialCase = "language:m16-contracts/M16SplitArguments.cs")]
    public static object? SplitCharsCount(string s, object? separators, int count)
        => SplitCharsCountOptions(s, separators, count, 0);

    [Jazor(Op.Import, "instance string[] System.String::Split(char[], System.StringSplitOptions)",
        DifferentialCase = "language:strings/StringSplit.cs")]
    public static object? SplitCharsOptions(string s, object? separators, int options)
        => SplitCharsCountOptions(s, separators, int.MaxValue, options);

    [Jazor(Op.Import, "instance string[] System.String::Split(string, System.StringSplitOptions)",
        DifferentialCase = "language:audit/text/SplitTrim.cs")]
    public static object? SplitStringOptions(string s, string? separator, int options)
        => SplitStringCountOptions(s, separator, int.MaxValue, options);
}
