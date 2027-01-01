using SharpJs.BCL.Contracts;

namespace SharpJs.BCL;

internal static partial class StringBuilderModule
{
    [Jazor(Op.Import, "instance void System.Text.StringBuilder::set_Length(int32)", DifferentialCase = "TextEditing.Builder")]
    public static void SetLength(object builder, int value)
    {
        if (builder is null) throw new NullReferenceException();
        if (value < 0) throw new ArgumentOutOfRangeException("value");
        int length = GetLen(builder);
        if (value == length) return;
        if (value > length)
        {
            AppendRepeated(builder, '\0', value - length);
            return;
        }
        // 截断跨过块边界时会合并存储。CoreLib 为后续追加保留原长度的 120%，
        // 至少保留最后一块的大小，且不超过原有容量。单块容量不变。
        int capacity = Capacity(builder);
        int last = JsRuntime.GetInt32(builder, "$lastChunk");
        if (value < capacity - last)
        {
            capacity = Math.Min(capacity, Math.Max(length * 6 / 5, last));
            JsRuntime.SetInt32(builder, "$capacity", capacity);
            JsRuntime.SetInt32(builder, "$lastChunk", capacity);
        }
        var parts = GetParts(builder);
        while (length > value)
        {
            string part = parts.Pop()!;
            length -= JsRuntime.StringLength(part);
            if (length < value) parts.Push(JsRuntime.SliceText(part, 0, value - length));
        }
        SetLen(builder, value);
    }

    [Jazor(Op.Import, "instance void System.Text.StringBuilder::set_Chars(int32, char)", DifferentialCase = "TextEditing.Builder")]
    public static void SetCharacter(object builder, int index, char value)
    {
        if (builder is null) throw new NullReferenceException();
        if (index < 0 || index >= GetLen(builder)) throw new ArgumentOutOfRangeException("index");
        var parts = GetParts(builder);
        int end = GetLen(builder);
        for (int i = parts.Length - 1; i >= 0; i--)
        {
            var part = parts[i];
            int length = JsRuntime.StringLength(part);
            end -= length;
            if (index < end) continue;
            int position = index - end;
            parts[i] = JsRuntime.SliceText(part, 0, position) + JsRuntime.FromCharCode(value)
                + JsRuntime.SliceText(part, position + 1, length - position - 1);
            return;
        }
    }

    [Jazor(Op.Import, "instance System.Text.StringBuilder System.Text.StringBuilder::Insert(int32, string)",
        DifferentialCase = "TextEditing.Builder")]
    public static object Insert(object builder, int index, string? value)
    {
        if (builder is null) throw new NullReferenceException();
        int length = GetLen(builder);
        if (index < 0 || index > length) throw new ArgumentOutOfRangeException("index");
        if (value == null || value.Length == 0) return builder;
        if (value.Length > int.MaxValue - length) throw new OutOfMemoryException();
        // 小块有剩余空间时原地挪动，否则插入独立块，后续块的逻辑偏移增加。
        int capacity = Capacity(builder);
        int offset = capacity - JsRuntime.GetInt32(builder, "$lastChunk");
        if (index < offset || length - offset > 32 || value.Length > capacity - length)
            JsRuntime.SetInt32(builder, "$capacity", capacity + value.Length);
        var parts = GetParts(builder);
        var text = parts.Join("");
        parts.Clear();
        if (index > 0) parts.Push(JsRuntime.SliceText(text, 0, index));
        parts.Push(value);
        if (index < length) parts.Push(JsRuntime.SliceText(text, index, length - index));
        SetLen(builder, length + value.Length);
        return builder;
    }
}
