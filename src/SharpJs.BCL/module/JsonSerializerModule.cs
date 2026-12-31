using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>在已解析的闭合类型上投影 JSON 可见值。</summary>
[SharpJs.Web.Chunk("bcl/JsonSerializerModule.js")]
internal static class JsonSerializerModule
{
    // 可达性按操作身份保留闭合 T 的公开 getter。实际调用只接收原始两个参数，可以直接导入。
    [Jazor(Op.Import, RuntimeOp.JsonSerialize, "generic<1> string System.Text.Json.JsonSerializer::Serialize(T, System.Text.Json.JsonSerializerOptions)", DifferentialCase = "language:bcl/Json.cs")]
    public static string SerializeJson(IFormattedValue? value, object? options)
    {
        if (JsRuntime.IsNotNullish(options)) throw new NotSupportedException("Custom JSON options.");
        return Write(value, 0);
    }

    // ES2022 的 JSON.stringify 会拒绝 BigInt，把非有限数写成 null，且不转义 HTML 敏感字符。
    // 每层只读取一次投影和属性，保持 getter 的求值顺序。与默认选项相同，最大嵌套深度为 64。
    private static string Write(object? item, int depth)
    {
        // 宿主数值投影会先把负槽移到 2^64 附近，最末几位在生成十进制文本之前就会丢失。
        if (RuntimeModule.IsBox(item))
        {
            var tag = MetadataModule.Read(item).TypeName;
            if (NumericModule.IsUnsignedWide(tag) || NumericModule.IsSignedWide(tag))
                return RuntimeModule.PrimitiveString(JsRuntime.Get(item, "value"), tag);
        }
        var value = RuntimeModule.HostScalar(item);
        if (value == null) return "null";
        var kind = JsRuntime.TypeOf(value);
        if (JsRuntime.Equal(kind, "string")) return Quote(JsRuntime.ObjectText(value));
        if (JsRuntime.Equal(kind, "bigint")) return JsRuntime.ObjectText(value);
        if (JsRuntime.Equal(kind, "number") && !JsRuntime.IsFiniteObject(value))
            throw new ArgumentException("Non-finite numbers cannot be written as JSON.");
        if (!JsRuntime.Equal(kind, "object")) return JsRuntime.JsonStringify(value) ?? "null";
        if (depth >= 64) throw new NotSupportedException("JSON depth exceeded.");

        if (CollectionModule.IsDictionaryCarrier(value)) value = KeyCollectionModule.JsonProperties(value);
        else if (CollectionModule.IsSetCarrier(value) || CollectionModule.IsBuffer(value) ||
            CollectionModule.IsCollectionView(value)) value = EnumerableModule.ReadValues(value);
        else if (MetadataModule.Method(value, "toJSON") != null) value = JsRuntime.InvokeMethod0(value, "toJSON");

        if (JsRuntime.IsArray(value) || JsRuntime.IsTypedArray(value))
        {
            var layout = MetadataModule.Read(value).ElementBox;
            var box = JsRuntime.IsNullish(layout) ? "" : RuntimeModule.BoxType(layout);
            if (JsRuntime.StrictEquals(box, "System.Byte")) return ByteString(value);
            var characters = JsRuntime.StrictEquals(box, "System.Char");
            var wide = NumericModule.IsUnsignedWide(box) || NumericModule.IsSignedWide(box);
            var array = "[";
            for (int i = 0; i < JsRuntime.Length(value); i++)
            {
                if (i > 0) array += ",";
                // 64 位整数和 double 共用 Float64Array。仅在元素布局为整数时解释 CIL 槽。
                var element = JsRuntime.GetIndex(value, i);
                array += wide ? RuntimeModule.PrimitiveString(element, box)
                    : Write(characters ? RuntimeModule.CharacterString(element) : element, depth + 1);
            }
            return array + "]";
        }

        var keys = object.Keys(value!);
        var result = "{";
        for (int i = 0; i < JsRuntime.Length(keys); i++)
        {
            if (i > 0) result += ",";
            var key = keys[i];
            result += Quote(key) + ":" + Write(JsRuntime.Get(value, key), depth + 1);
        }
        return result + "}";
    }

    /// <summary>默认编码器对属性名和字符串值使用同一套转义。普通 ASCII 由宿主直接复制。</summary>
    private static unsafe string Quote(string text) => EscapeString(text, JsRuntime.Function(&EscapeScalar));

    // Unicode 模式一次匹配整个标量。这样能区分合法代理对和需要替换为 U+FFFD 的孤立码元。
    [Snippet("""'"' + __arg1.replace(/[^\x20-\x7E]|["&'+<>\\\x60]/gu, __arg2) + '"'""")]
    private static extern string EscapeString(string text, object escape);

    private static object EscapeScalar(object? match)
    {
        string text = JsRuntime.ObjectText(match);
        int code = JsRuntime.StringCharCodeAt(text, 0);
        if (JsRuntime.StringLength(text) == 2)
            return JsRuntime.Concat2(EscapeUnit(code), EscapeUnit(JsRuntime.StringCharCodeAt(text, 1)));
        return code switch
        {
            '\b' => "\\b",
            '\t' => "\\t",
            '\n' => "\\n",
            '\f' => "\\f",
            '\r' => "\\r",
            '\\' => "\\\\",
            _ => EscapeUnit(code is >= 0xd800 and <= 0xdfff ? 0xfffd : code)
        };
    }

    [Snippet(@"'\\u' + __arg1.toString(16).toUpperCase().padStart(4, '0')")]
    private static extern string EscapeUnit(int code);

    /// <summary>System.Text.Json 把 byte[] 写为 Base64 字符串，sbyte[] 仍逐元素写入。</summary>
    private static string ByteString(object? bytes)
    {
        const string digits = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/";
        var text = "\"";
        int count = JsRuntime.Length(bytes);
        for (int i = 0; i < count; i += 3)
        {
            int bits = JsRuntime.IntegerValue(JsRuntime.GetIndex(bytes, i)) << 16;
            if (i + 1 < count) bits |= JsRuntime.IntegerValue(JsRuntime.GetIndex(bytes, i + 1)) << 8;
            if (i + 2 < count) bits |= JsRuntime.IntegerValue(JsRuntime.GetIndex(bytes, i + 2));
            text += JsRuntime.SliceText(digits, bits >> 18, 1);
            text += JsRuntime.SliceText(digits, (bits >> 12) & 63, 1);
            text += i + 1 < count ? JsRuntime.SliceText(digits, (bits >> 6) & 63, 1) : "=";
            text += i + 2 < count ? JsRuntime.SliceText(digits, bits & 63, 1) : "=";
        }
        return text + "\"";
    }
}
