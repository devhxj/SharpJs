using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Emit;

// Roslyn 名称的识别由 CompilerGeneratedName 负责，JS 输出格式由 JsNaming 负责。
// 这里只串联两者，并让未识别的普通名称保持原样。
internal static class GeneratedNames
{
    internal static string Type(string raw) =>
        CompilerGeneratedName.TryDecodeType(raw, out var generated)
            ? JsNaming.GeneratedTypeName(generated) ?? raw
            : raw;

    internal static string Method(string raw) =>
        CompilerGeneratedName.TryDecodeMethod(raw, out var generated)
            ? JsNaming.GeneratedMethodName(generated) ?? raw
            : raw;

    internal static string Field(string raw) =>
        CompilerGeneratedName.TryDecodeField(raw, out var generated)
            ? JsNaming.GeneratedFieldName(generated) ?? raw
            : raw;
}
