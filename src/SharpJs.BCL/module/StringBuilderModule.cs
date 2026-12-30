using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>System.Text.StringBuilder bindings built over <see cref="SharpJs.Web.Array{T}"/> and <see cref="JsRuntime"/>.</summary>
[SharpJs.Web.Chunk("bcl/StringBuilderModule.js")]
internal static class StringBuilderModule
{
    [Snippet("({ $parts: [], $len: 0 })")]
    private static extern object Allocate();

    private static object CreateEmpty()
    {
        var builder = Allocate();
        MetadataModule.Define(builder).TypeName = "System.Text.StringBuilder";
        return builder;
    }

    [Snippet("((__arg1).$parts)")]
    private static extern SharpJs.Web.Array<string> GetParts(object sb);

    [Snippet("((__arg1).$len | 0)")]
    private static extern int GetLen(object sb);

    [Snippet("((__arg1).$len = (__arg2) | 0)")]
    private static extern void SetLen(object sb, int len);

    [Snippet("String((__arg1) | 0)")]
    private static extern string FormatI32(int value);

    /// <summary>instance void System.Text.StringBuilder::.ctor()</summary>
    [Jazor(Op.Import,
        "instance void System.Text.StringBuilder::.ctor()",
        Note = "Chunked JS array buffer tracking UTF-16 length in O(1).",
        DifferentialCase = "Collections.StringBuilderOps")]
    public static object _9fa8913f0a8e5a50()
        => CreateEmpty();

    /// <summary>instance void System.Text.StringBuilder::.ctor(string)</summary>
    [Jazor(Op.Import,
        "instance void System.Text.StringBuilder::.ctor(string)",
        Note = "Null initial string produces empty builder, matching CoreCLR.",
        DifferentialCase = "Collections.StringBuilderNullAndChar")]
    public static object _2587605c713e2991(string? value)
    {
        var sb = CreateEmpty();
        if (value is not null)
        {
            var len = JsRuntime.StringLength(value);
            if (len > 0)
            {
                GetParts(sb).Push(value);
                SetLen(sb, len);
            }
        }
        return sb;
    }

    /// <summary>instance System.Text.StringBuilder System.Text.StringBuilder::Append(string)</summary>
    [Jazor(Op.Import,
        "instance System.Text.StringBuilder System.Text.StringBuilder::Append(string)",
        Note = "Null/empty string append is a no-op returning this.",
        DifferentialCase = "Collections.StringBuilderOps")]
    public static object _7c5a93b3187a7702(object sb, string? value)
    {
        if (sb is null) throw new NullReferenceException();
        if (value is not null)
        {
            var len = JsRuntime.StringLength(value);
            if (len > 0)
            {
                GetParts(sb).Push(value);
                SetLen(sb, GetLen(sb) + len);
            }
        }
        return sb;
    }

    /// <summary>记录的 PrintMembers 用此重载追加引用成员。null 不产生文本，其余值遵循托管 ToString。</summary>
    [Jazor(Op.Import,
        "instance System.Text.StringBuilder System.Text.StringBuilder::Append(object)",
        DifferentialCase = "language:objects-members/RecordObject.cs")]
    public static object AppendObject(object sb, object? value)
    {
        if (sb is null) throw new NullReferenceException();
        return value is null ? sb : _7c5a93b3187a7702(sb, value.ToString());
    }

    /// <summary>instance System.Text.StringBuilder System.Text.StringBuilder::Append(int32)</summary>
    [Jazor(Op.Import,
        "instance System.Text.StringBuilder System.Text.StringBuilder::Append(int32)",
        Note = "Formats signed 32-bit integer in base 10.",
        DifferentialCase = "Collections.StringBuilderOps")]
    public static object _8c5d10a844fc7217(object sb, int value)
    {
        if (sb is null) throw new NullReferenceException();
        var s = FormatI32(value);
        GetParts(sb).Push(s);
        SetLen(sb, GetLen(sb) + JsRuntime.StringLength(s));
        return sb;
    }

    /// <summary>instance System.Text.StringBuilder System.Text.StringBuilder::Append(char)</summary>
    [Jazor(Op.Import,
        "instance System.Text.StringBuilder System.Text.StringBuilder::Append(char)",
        Note = "Appends UTF-16 code unit as single-char chunk.",
        DifferentialCase = "Collections.StringBuilderNullAndChar")]
    public static object _0a36af34934186f7(object sb, char value)
    {
        if (sb is null) throw new NullReferenceException();
        GetParts(sb).Push(JsRuntime.FromCharCode(value));
        SetLen(sb, GetLen(sb) + 1);
        return sb;
    }

    /// <summary>instance System.Text.StringBuilder System.Text.StringBuilder::Clear()</summary>
    [Jazor(Op.Import,
        "instance System.Text.StringBuilder System.Text.StringBuilder::Clear()",
        Note = "Resets buffer and length to 0 returning this.",
        DifferentialCase = "Collections.StringBuilderOps")]
    public static object _9d51d559cc83d608(object sb)
    {
        if (sb is null) throw new NullReferenceException();
        GetParts(sb).Clear();
        SetLen(sb, 0);
        return sb;
    }

    /// <summary>instance int32 System.Text.StringBuilder::get_Length()</summary>
    [Jazor(Op.Import,
        "instance int32 System.Text.StringBuilder::get_Length()",
        Note = "O(1) accumulated UTF-16 length.",
        DifferentialCase = "Collections.StringBuilderOps")]
    public static int _5961ab6c54fb9292(object sb)
    {
        if (sb is null) throw new NullReferenceException();
        return GetLen(sb);
    }

    /// <summary>instance string System.Text.StringBuilder::ToString()</summary>
    [Jazor(Op.Import,
        "instance string System.Text.StringBuilder::ToString()",
        Note = "Joins accumulated chunks into a JS string.",
        DifferentialCase = "Collections.StringBuilderOps")]
    public static string _16e5e7739e396c58(object sb)
    {
        if (sb is null) throw new NullReferenceException();
        return GetParts(sb).Join("");
    }
}
