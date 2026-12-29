using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>在已解析的闭合类型上投影 JSON 可见值。</summary>
[SharpJs.Web.ESModule("bcl/JsonSerializerModule.js")]
internal static class JsonSerializerModule
{
    // 可达性按操作身份保留闭合 T 的公开 getter。实际调用只接收原始两个参数，可以直接导入。
    [Jazor(Op.Import, RuntimeOp.JsonSerialize, "generic<1> string System.Text.Json.JsonSerializer::Serialize(T, System.Text.Json.JsonSerializerOptions)", DifferentialCase = "language:bcl/Json.cs")]
    public static string SerializeJson(object? value, object? options)
    {
        if (JsRuntime.IsNotNullish(options)) throw new NotSupportedException("Custom JSON options.");
        return JsRuntime.JsonStringify(RuntimeModule.HostValue(value)) ?? "null";
    }
}
