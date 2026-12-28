namespace SharpJs.Compiler.Metadata;

/// <summary>元数据与 Roslyn 共用的 CIL 名称规则。嵌套类型只去掉末段的泛型元数。</summary>
internal static class SignatureSyntax
{
    internal static string StripArity(string name)
    {
        var index = name.LastIndexOf('`');
        if (index <= 0 || index == name.Length - 1) return name;
        for (int i = index + 1; i < name.Length; i++)
            if (name[i] is < '0' or > '9') return name;
        return name.Substring(0, index);
    }
}
