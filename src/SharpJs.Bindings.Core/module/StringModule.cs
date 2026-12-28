using SharpJs.Bindings;
using SharpJs.Runtime;
using SharpJs.Web;

namespace SharpJs.Bindings.Core;

/// <summary>
/// System.String bindings built directly over <c>SharpJs.Web</c>'s <see cref="SharpJs.Web.String"/> host projection.
/// Bound entry points use <c>_</c> + first 8 bytes (16 lowercase hex chars) of SHA-256 over the canonical signature.
/// </summary>
[SharpJs.Web.ESModule("clr/StringModule.js")]
internal static partial class StringModule
{
    [Jazor(Op.Inline, "ldsfld string System.String::Empty", "\"\"",
        Note = "Reading the immutable empty string has no observable side effects.",
        DifferentialCase = "Strings.Empty")]
    public static extern string _2ec7f43f56a03a17();

    /// <summary>string System.String::Concat(string, string)</summary>
    [Jazor(Op.Import,
        "string System.String::Concat(string, string)",
        Note = "null operands coerce to empty string, matching System.String.Concat (GOAL §6.7).",
        DifferentialCase = "Greetings.Create")]
    public static string _ed4005d0c4e10889(string? a, string? b)
        => SharpJs.Web.String.Concat2(a, b);

    /// <summary>string System.String::Concat(System.ReadOnlySpan&lt;string&gt;)</summary>
    [Jazor(Op.Import,
        "string System.String::Concat(System.ReadOnlySpan<string>)",
        Note = "Handles C# 13+ / .NET 11 params ReadOnlySpan<string> lowering; null elements coerce to empty string.",
        DifferentialCase = "Strings.Concat5")]
    public static string _e4f1f762e29aa63f(object? span)
        => RuntimeModule.ConcatSpan(span);

    /// <summary>instance int32 System.String::get_Length()</summary>
    [Jazor(Op.Import,
        "instance int32 System.String::get_Length()",
        Note = "Matches UTF-16 code unit length; throws NullReferenceException on null.",
        DifferentialCase = "Strings.Length")]
    public static int _108a0cebdc4430d6(string s)
    {
        if (s is null) throw new NullReferenceException();
        return SharpJs.Web.String.Length(s);
    }

    /// <summary>instance char System.String::get_Chars(int32)</summary>
    [Jazor(Op.Import,
        "instance char System.String::get_Chars(int32)",
        Note = "Returns UTF-16 code unit; throws NullReferenceException on null or IndexOutOfRangeException when out of bounds.",
        DifferentialCase = "Ranges.StringFromEnd")]
    public static char _c1eba4adc0194ef4(string s, int index)
    {
        if (s is null) throw new NullReferenceException();
        if (index < 0 || index >= SharpJs.Web.String.Length(s))
            throw new IndexOutOfRangeException();
        return (char)SharpJs.Web.String.CharCodeAt(s, index);
    }

    /// <summary>instance string System.String::ToUpperInvariant()</summary>
    [Jazor(Op.Import,
        "instance string System.String::ToUpperInvariant()",
        Note = "Uses JS Unicode uppercasing; matches invariant for standard text.",
        DifferentialCase = "Strings.UpperLower")]
    public static string _f3b7f76a23265027(string s)
    {
        if (s is null) throw new NullReferenceException();
        return SharpJs.Web.String.ToUpperCase(s);
    }

    /// <summary>instance string System.String::ToLowerInvariant()</summary>
    [Jazor(Op.Import,
        "instance string System.String::ToLowerInvariant()",
        Note = "Uses JS Unicode lowercasing; matches invariant for standard text.",
        DifferentialCase = "Strings.UpperLower")]
    public static string _9b0fa46f488792e9(string s)
    {
        if (s is null) throw new NullReferenceException();
        return SharpJs.Web.String.ToLowerCase(s);
    }

    /// <summary>instance string System.String::Trim()</summary>
    [Jazor(Op.Import,
        "instance string System.String::Trim()",
        Note = "Trims leading and trailing Unicode whitespace.",
        DifferentialCase = "Strings.Trim")]
    public static string _275e58df5357424c(string s)
    {
        if (s is null) throw new NullReferenceException();
        return RuntimeModule.BclTrim(s);
    }

    /// <summary>bool System.String::IsNullOrWhiteSpace(string)</summary>
    [Jazor(Op.Import,
        "bool System.String::IsNullOrWhiteSpace(string)",
        Note = "Uses CLR whitespace including U+0085 and excluding U+FEFF.",
        DifferentialCase = "Strings.NullChecks")]
    public static bool _6a9654f8b647bb98(string? s)
    {
        if (s is null) return true;
        return SharpJs.Web.String.Length(RuntimeModule.BclTrim(s)) == 0;
    }

    /// <summary>bool System.String::op_Equality(string, string)</summary>
    [Jazor(Op.Import,
        "bool System.String::op_Equality(string, string)",
        Note = "Exact ordinal equality with null treated consistently.",
        DifferentialCase = "Strings.CompareEq")]
    public static bool _9b73fcd16f4f84ce(string? a, string? b)
        => SharpJs.Web.String.Equal(a, b);

    /// <summary>string System.String::Concat(string, string, string)</summary>
    [Jazor(Op.Import,
        "string System.String::Concat(string, string, string)",
        Note = "Self-hosted C# binding composed over SharpJs.Web.String.Concat2; null operands coerce to empty string.",
        DifferentialCase = "Strings.Concat3")]
    public static string _8a1c3de10a2a14b1(string? a, string? b, string? c)
        => SharpJs.Web.String.Concat2(SharpJs.Web.String.Concat2(a, b), c);

    /// <summary>string System.String::Concat(string, string, string, string)</summary>
    [Jazor(Op.Import,
        "string System.String::Concat(string, string, string, string)",
        Note = "Self-hosted C# binding composed over SharpJs.Web.String.Concat2; null operands coerce to empty string.",
        DifferentialCase = "Strings.Concat4")]
    public static string _850320c7647fe9a4(string? a, string? b, string? c, string? d)
        => SharpJs.Web.String.Concat2(SharpJs.Web.String.Concat2(a, b), SharpJs.Web.String.Concat2(c, d));

    /// <summary>string System.String::Join(string, string[])</summary>
    [Jazor(Op.Import,
        "string System.String::Join(string, string[])",
        Note = "Self-hosted C# binding composed over SharpJs.Web.String.Concat2; null separator and elements coerce to empty string.",
        DifferentialCase = "Strings.Join")]
    public static string _b3781958dfa71c6e(string? separator, string?[] values)
    {
        if (values is null) throw new ArgumentNullException("values");
        if (values.Length == 0) return "";
        var sep = separator ?? "";
        var result = values[0] ?? "";
        for (var i = 1; i < values.Length; i++)
            result = SharpJs.Web.String.Concat2(SharpJs.Web.String.Concat2(result, sep), values[i]);
        return result;
    }

    /// <summary>instance bool System.String::Contains(string)</summary>
    [Jazor(Op.Import,
        "instance bool System.String::Contains(string)",
        Note = "Self-hosted C# binding with null guards over SharpJs.Web.String.Includes (ordinal search).",
        DifferentialCase = "Strings.Contains")]
    public static bool _6013ccfffe9216c8(string s, string value)
    {
        if (s is null) throw new NullReferenceException();
        if (value is null) throw new ArgumentNullException("value");
        return SharpJs.Web.String.Includes(s, value);
    }

    /// <summary>instance bool System.String::StartsWith(string)</summary>
    [Jazor(Op.Import,
        "instance bool System.String::StartsWith(string)",
        Note = "Self-hosted C# binding with null guards over SharpJs.Web.String.StartsWith (ordinal prefix check).",
        DifferentialCase = "Strings.StartsWith")]
    public static bool _bbb63a4a80bfa67b(string s, string value)
    {
        if (s is null) throw new NullReferenceException();
        if (value is null) throw new ArgumentNullException("value");
        return SharpJs.Web.String.StartsWith(s, value);
    }

    /// <summary>instance bool System.String::EndsWith(string)</summary>
    [Jazor(Op.Import,
        "instance bool System.String::EndsWith(string)",
        Note = "Self-hosted C# binding with null guards over SharpJs.Web.String.EndsWith (ordinal suffix check).",
        DifferentialCase = "Strings.EndsWith")]
    public static bool _67a378a45a4d18f1(string s, string value)
    {
        if (s is null) throw new NullReferenceException();
        if (value is null) throw new ArgumentNullException("value");
        return SharpJs.Web.String.EndsWith(s, value);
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
        if (SharpJs.Web.String.Length(oldValue) == 0) throw new ArgumentException(FrameworkResources.Argument_EmptyString, "oldValue");
        return ReplaceLiteral(s, oldValue, newValue);
    }

    // JS replaceAll 的字符串替换参数会解释 $&、$$、$` 和 $'。用字符串分隔后连接可原样保留它们。
    [ESInline("(__arg1).split(__arg2).join(__arg3 ?? \"\")")]
    private static extern string ReplaceLiteral(string value, string oldValue, string? newValue);

    /// <summary>instance string System.String::Substring(int32)</summary>
    [Jazor(Op.Import,
        "instance string System.String::Substring(int32)",
        Note = "Self-hosted C# binding over SharpJs.Web.String.Slice; throws ArgumentOutOfRangeException outside [0, Length].",
        DifferentialCase = "Strings.Substring1")]
    public static string _d4513492f3afc741(string s, int start)
    {
        if (s is null) throw new NullReferenceException();
        var len = SharpJs.Web.String.Length(s);
        if (start < 0 || start > len) throw new ArgumentOutOfRangeException("startIndex");
        return SharpJs.Web.String.Slice(s, start, len - start);
    }

    /// <summary>instance string System.String::Substring(int32, int32)</summary>
    [Jazor(Op.Import,
        "instance string System.String::Substring(int32, int32)",
        Note = "Self-hosted C# binding with overflow-safe bounds check over SharpJs.Web.String.Slice.",
        DifferentialCase = "Strings.Substring")]
    public static string _7aecef16f5f90368(string s, int start, int length)
    {
        if (s is null) throw new NullReferenceException();
        var len = SharpJs.Web.String.Length(s);
        if (start < 0 || start > len) throw new ArgumentOutOfRangeException("startIndex");
        if (length < 0 || start > len - length) throw new ArgumentOutOfRangeException("length");
        return SharpJs.Web.String.Slice(s, start, length);
    }

    /// <summary>instance int32 System.String::IndexOf(string)</summary>
    [Jazor(Op.Import,
        "instance int32 System.String::IndexOf(string)",
        Note = "Self-hosted C# binding over SharpJs.Web.String.IndexOf (ordinal search); throws ArgumentNullException on null value.",
        DifferentialCase = "Strings.IndexOf")]
    public static int _6a06b2ed9198396f(string s, string value)
    {
        if (s is null) throw new NullReferenceException();
        if (value is null) throw new ArgumentNullException("value");
        return SharpJs.Web.String.IndexOf(s, value);
    }

    /// <summary>instance int32 System.String::LastIndexOf(string)</summary>
    [Jazor(Op.Import,
        "instance int32 System.String::LastIndexOf(string)",
        Note = "Self-hosted C# binding over SharpJs.Web.String.LastIndexOf (ordinal reverse search); throws ArgumentNullException on null value.",
        DifferentialCase = "Strings.LastIndexOf")]
    public static int _94c8cf38a1d97c60(string s, string value)
    {
        if (s is null) throw new NullReferenceException();
        if (value is null) throw new ArgumentNullException("value");
        return SharpJs.Web.String.LastIndexOf(s, value);
    }

    /// <summary>bool System.String::IsNullOrEmpty(string)</summary>
    [Jazor(Op.Import,
        "bool System.String::IsNullOrEmpty(string)",
        Note = "Self-hosted C# binding over SharpJs.Web.String.Length; exact match for null or empty string.",
        DifferentialCase = "Strings.NullChecks")]
    public static bool _12fb2fe624432eb1(string? s)
    {
        if (s is null) return true;
        return SharpJs.Web.String.Length(s) == 0;
    }

    /// <summary>bool System.String::op_Inequality(string, string)</summary>
    [Jazor(Op.Import,
        "bool System.String::op_Inequality(string, string)",
        Note = "Self-hosted C# binding over SharpJs.Web.String.Equal; exact ordinal inequality.",
        DifferentialCase = "Strings.CompareEq")]
    public static bool _a4879e29d219af22(string? a, string? b)
        => !SharpJs.Web.String.Equal(a, b);

    [Jazor(Op.Import, "instance bool System.String::Contains(string, System.StringComparison)",
        DifferentialCase = "language:audit/text/StringOrdinal.cs")]
    public static bool ContainsComparison(string s, string value, int comparison)
        => RuntimeModule.ContainsStringComparison(s, value, comparison);

    [Jazor(Op.Import, "instance string[] System.String::Split(char, System.StringSplitOptions)",
        DifferentialCase = "language:m16-contracts/M16SplitArguments.cs")]
    public static object? SplitCharOptions(string s, char separator, int options)
        => RuntimeModule.SplitChar(s, separator, int.MaxValue, options);

    [Jazor(Op.Import, "instance string[] System.String::Split(char, int32, System.StringSplitOptions)",
        DifferentialCase = "language:audit/text/SplitTrim.cs")]
    public static object? SplitCharCountOptions(string s, char separator, int count, int options)
        => RuntimeModule.SplitChar(s, separator, count, options);

    [Jazor(Op.Import, "instance string[] System.String::Split(char[])",
        DifferentialCase = "language:m16-contracts/M16SplitArguments.cs")]
    public static object? SplitChars(string s, object? separators)
        => RuntimeModule.SplitChars(s, separators, int.MaxValue, 0);

    [Jazor(Op.Import, "instance string[] System.String::Split(char[], int32)",
        DifferentialCase = "language:m16-contracts/M16SplitArguments.cs")]
    public static object? SplitCharsCount(string s, object? separators, int count)
        => RuntimeModule.SplitChars(s, separators, count, 0);

    [Jazor(Op.Import, "instance string[] System.String::Split(char[], System.StringSplitOptions)",
        DifferentialCase = "language:strings/StringSplit.cs")]
    public static object? SplitCharsOptions(string s, object? separators, int options)
        => RuntimeModule.SplitChars(s, separators, int.MaxValue, options);

    [Jazor(Op.Import, "instance string[] System.String::Split(char[], int32, System.StringSplitOptions)",
        DifferentialCase = "language:audit/text/SplitTrim.cs")]
    public static object? SplitCharsCountOptions(string s, object? separators, int count, int options)
        => RuntimeModule.SplitChars(s, separators, count, options);

    [Jazor(Op.Import, "instance string[] System.String::Split(string, System.StringSplitOptions)",
        DifferentialCase = "language:audit/text/SplitTrim.cs")]
    public static object? SplitStringOptions(string s, string? separator, int options)
        => RuntimeModule.SplitString(s, separator, int.MaxValue, options);

    [Jazor(Op.Import, "instance string[] System.String::Split(string, int32, System.StringSplitOptions)",
        DifferentialCase = "language:m16-contracts/M16SplitArguments.cs")]
    public static object? SplitStringCountOptions(string s, string? separator, int count, int options)
        => RuntimeModule.SplitString(s, separator, count, options);
}
