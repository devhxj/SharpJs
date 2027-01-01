using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>System.Text.StringBuilder bindings built over <see cref="SharpJs.Web.Array{T}"/> and <see cref="JsRuntime"/>.</summary>
[SharpJs.Web.Chunk("bcl/StringBuilderModule.js")]
internal static class StringBuilderModule
{
    private const int DefaultCapacity = 16;
    private const int MaxChunk = 8000;

    [Snippet("({ $parts: [], $len: 0, $capacity: __arg1, $lastChunk: __arg1 })")]
    private static extern object Allocate(int capacity);

    private static object CreateEmpty(int capacity = DefaultCapacity)
    {
        var builder = Allocate(capacity);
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

    [Snippet("String((__arg1) >>> 0)")]
    private static extern string FormatUInt32(uint value);

    [Jazor(Op.Import, "instance int32 System.Text.StringBuilder::get_Capacity()", DifferentialCase = "TextWindows.Capacity")]
    public static int Capacity(object builder)
    {
        if (builder == null) throw new NullReferenceException();
        return JsRuntime.GetInt32(builder, "$capacity");
    }

    // JS 片段只保存内容。Capacity 观察的是 CoreLib 的字符块，先填满旧块，
    // 再按所需的剩余长度和已占满的容量中较大的值扩展，常规增长每块最多 8000。
    private static void AppendPart(object builder, string text, int count)
    {
        int length = GetLen(builder);
        if (count > int.MaxValue - length) throw new ArgumentOutOfRangeException("requiredLength");
        int next = length + count;
        int capacity = Capacity(builder);
        if (next > capacity)
        {
            int chunk = Math.Max(next - capacity, Math.Min(capacity, MaxChunk));
            if (chunk > int.MaxValue - capacity) throw new OutOfMemoryException();
            JsRuntime.SetInt32(builder, "$lastChunk", chunk);
            JsRuntime.SetInt32(builder, "$capacity", capacity + chunk);
        }
        GetParts(builder).Push(text);
        SetLen(builder, next);
    }

    [Jazor(Op.Import, "instance System.Text.StringBuilder System.Text.StringBuilder::Append(System.ReadOnlySpan<char>)",
        DifferentialCase = "TextWindows.Capacity")]
    public static object AppendSpan(object builder, object? value)
    {
        if (builder == null) throw new NullReferenceException();
        return _7c5a93b3187a7702(builder, SpanModule.SpanToString(value));
    }

    [Jazor(Op.Import, "instance System.Text.StringBuilder System.Text.StringBuilder::Append(char[], int32, int32)",
        DifferentialCase = "StreamText.Append")]
    public static object AppendCharacters(object builder, object? value, int start, int count)
    {
        RuntimeModule.EnsureNotNull(builder);
        if (start < 0) throw new ArgumentOutOfRangeException("startIndex");
        if (count < 0) throw new ArgumentOutOfRangeException("charCount");
        if (value == null)
        {
            if (start == 0 && count == 0) return builder;
            throw new ArgumentNullException("value");
        }
        if (count > JsRuntime.Length(value) - start) throw new ArgumentOutOfRangeException("charCount");
        return count == 0 ? builder : AppendSpan(builder, SpanModule.MakeSpan(value, start, count, false));
    }

    [Jazor(Op.Import, "instance System.Text.StringBuilder System.Text.StringBuilder::Append(uint32)",
        DifferentialCase = "TextWindows.Capacity")]
    public static object AppendUInt32(object builder, uint value) => _7c5a93b3187a7702(builder, FormatUInt32(value));

    [Jazor(Op.Import, "instance System.Text.StringBuilder System.Text.StringBuilder::Append(char, int32)", DifferentialCase = "TextWindows.Builder")]
    public static object AppendRepeated(object builder, char value, int count)
    {
        if (builder == null) throw new NullReferenceException();
        if (count < 0 || count > int.MaxValue - GetLen(builder)) throw new ArgumentOutOfRangeException("repeatCount");
        return _7c5a93b3187a7702(builder, StringModule.Repeat(value, count));
    }

    [Jazor(Op.Import, "instance char System.Text.StringBuilder::get_Chars(int32)", DifferentialCase = "TextWindows.Builder")]
    public static char Character(object builder, int index)
    {
        if (builder == null) throw new NullReferenceException();
        if (index < 0 || index >= GetLen(builder)) throw new IndexOutOfRangeException();
        // 从尾块向前走，避免为检查最后一个字符而反复合并整个缓冲区。
        var parts = GetParts(builder);
        int end = GetLen(builder);
        for (int i = parts.Length - 1; i >= 0; i--)
        {
            string part = parts[i];
            end -= JsRuntime.StringLength(part);
            if (index >= end) return (char)JsRuntime.CharCodeAt(part, index - end);
        }
        throw new IndexOutOfRangeException();
    }

    [Jazor(Op.Import, "instance string System.Text.StringBuilder::ToString(int32, int32)", DifferentialCase = "TextWindows.Builder")]
    public static string TextRange(object builder, int start, int length)
    {
        if (builder == null) throw new NullReferenceException();
        if (start < 0 || start > GetLen(builder)) throw new ArgumentOutOfRangeException("startIndex");
        if (length < 0 || length > GetLen(builder) - start) throw new ArgumentOutOfRangeException("length");
        return JsRuntime.SliceText(GetParts(builder).Join(""), start, length);
    }

    /// <summary>instance void System.Text.StringBuilder::.ctor()</summary>
    [Jazor(Op.Import,
        "instance void System.Text.StringBuilder::.ctor()",
        Note = "Chunked JS array buffer tracking UTF-16 length in O(1).",
        DifferentialCase = "Collections.StringBuilderOps")]
    public static object _9fa8913f0a8e5a50()
        => CreateEmpty();

    /// <summary>容量提示不产生字符。分块存储按 Append 的实际输入分配。</summary>
    [Jazor(Op.Import, "instance void System.Text.StringBuilder::.ctor(int32)",
        DifferentialCase = "LibraryBuffers.Builder")]
    public static object CreateWithCapacity(int capacity)
    {
        if (capacity < 0) throw new ArgumentOutOfRangeException("capacity");
        return CreateEmpty(capacity == 0 ? DefaultCapacity : capacity);
    }

    /// <summary>instance void System.Text.StringBuilder::.ctor(string)</summary>
    [Jazor(Op.Import,
        "instance void System.Text.StringBuilder::.ctor(string)",
        Note = "Null initial string produces empty builder, matching CoreCLR.",
        DifferentialCase = "Collections.StringBuilderNullAndChar")]
    public static object _2587605c713e2991(string? value)
    {
        var sb = CreateEmpty(value == null ? DefaultCapacity : Math.Max(DefaultCapacity, JsRuntime.StringLength(value)));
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
            if (len > 0) AppendPart(sb, value, len);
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

    /// <summary>先验证范围，再修改分块和长度。null 字符串只接受空范围。</summary>
    [Jazor(Op.Import, "instance System.Text.StringBuilder System.Text.StringBuilder::Append(string, int32, int32)",
        DifferentialCase = "LibraryBuffers.AppendRange")]
    public static object AppendRange(object builder, string? value, int start, int count)
    {
        if (builder is null) throw new NullReferenceException();
        if (start < 0) throw new ArgumentOutOfRangeException("startIndex");
        if (count < 0) throw new ArgumentOutOfRangeException("count");
        if (value is null)
        {
            if (start == 0 && count == 0) return builder;
            throw new ArgumentNullException("value");
        }
        if (start > JsRuntime.StringLength(value) - count) throw new ArgumentOutOfRangeException("startIndex");
        return _7c5a93b3187a7702(builder, JsRuntime.SliceText(value, start, count));
    }

    /// <summary>instance System.Text.StringBuilder System.Text.StringBuilder::Append(int32)</summary>
    [Jazor(Op.Import,
        "instance System.Text.StringBuilder System.Text.StringBuilder::Append(int32)",
        Note = "Formats signed 32-bit integer in base 10.",
        DifferentialCase = "Collections.StringBuilderOps")]
    public static object _8c5d10a844fc7217(object sb, int value)
    {
        return _7c5a93b3187a7702(sb, FormatI32(value));
    }

    /// <summary>instance System.Text.StringBuilder System.Text.StringBuilder::Append(char)</summary>
    [Jazor(Op.Import,
        "instance System.Text.StringBuilder System.Text.StringBuilder::Append(char)",
        Note = "Appends UTF-16 code unit as single-char chunk.",
        DifferentialCase = "Collections.StringBuilderNullAndChar")]
    public static object _0a36af34934186f7(object sb, char value)
    {
        if (sb is null) throw new NullReferenceException();
        AppendPart(sb, JsRuntime.FromCharCode(value), 1);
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
        // Clear 跨过块边界时会合并存储。CoreLib 为后续追加保留原长度的 120%，
        // 至少保留最后一块的大小，且不超过原有容量。单块容量不变。
        int capacity = Capacity(sb);
        int last = JsRuntime.GetInt32(sb, "$lastChunk");
        if (last < capacity)
        {
            capacity = Math.Min(capacity, Math.Max(GetLen(sb) * 6 / 5, last));
            JsRuntime.SetInt32(sb, "$capacity", capacity);
            JsRuntime.SetInt32(sb, "$lastChunk", capacity);
        }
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
