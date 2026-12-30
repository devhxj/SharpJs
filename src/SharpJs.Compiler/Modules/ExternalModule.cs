namespace SharpJs;

/// <summary>外部模块声明的共享规则。包说明符按原文传给宿主，文件说明符统一相对输出根。</summary>
/// <remarks>Roslyn 与元数据读取器分别提取声明信息，二者必须给同一导入分配相同的语义。</remarks>
internal static class ExternalModule
{
    internal const string Import = nameof(Import);

    internal static bool TryRead(bool hasExport, string? value, out string source, out string? reason)
    {
        source = string.Empty;
        reason = "Chunk 不能同时指定 Export 和 Import";
        if (hasExport) return false;
        reason = "Import 必须是包说明符或以 ./ 开头的相对文件路径";
        if (value == null || value.Length == 0 || value.Trim() != value || value.Any(char.IsControl) ||
            value.IndexOf('\\') >= 0 || value[0] == '/' || value.EndsWith("/", StringComparison.Ordinal)) return false;
        if (value.StartsWith("./", StringComparison.Ordinal))
        {
            if (!ModuleOutputPath.TryNormalize(value, out var path, out reason)) return false;
            source = "./" + path;
        }
        else
        {
            if (value[0] == '.' || value.Any(char.IsWhiteSpace) ||
                value.Split('/').Any(part => part is "" or "." or "..") ||
                value.Length >= 2 && value[1] == ':') return false;
            source = value;
        }
        reason = null;
        return true;
    }

    internal const string InvalidDeclaration =
        "外部模块只允许静态 extern 方法和只读属性，不能包含托管实现、字段或类型初始化器";

    internal static string? CheckMember(bool validDeclaration, bool inline, bool byRef, string name)
    {
        if (!validDeclaration) return InvalidDeclaration;
        if (inline) return "外部模块的成员不能同时指定 Snippet";
        if (byRef) return "ESM 导入不支持托管引用参数或引用返回值";
        if (!JsIdentifier.IsIdentifierName(name)) return "外部成员名必须是 JS IdentifierName，可用 Wire 指定";
        return null;
    }
}
