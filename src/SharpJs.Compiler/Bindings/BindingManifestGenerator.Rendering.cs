using System.Collections.Immutable;
using System.Globalization;
using System.Text;

namespace SharpJs.Compiler.Bindings;

internal static partial class BindingManifestGenerator
{
    private static string Heading(MemberKind kind) => kind switch
    {
        MemberKind.Constructor => "构造器",
        MemberKind.StaticField => "静态字段",
        MemberKind.InstanceField => "实例字段",
        MemberKind.Property => "属性",
        MemberKind.Indexer => "索引器",
        MemberKind.Operator => "运算符",
        MemberKind.Method => "普通方法",
        MemberKind.ExplicitInterface => "显式接口实现",
        _ => throw new ArgumentOutOfRangeException(nameof(kind)),
    };

    private static string RenderMarkdown(string moduleName, string displayTypeName, string assemblyName, Manifest manifest)
    {
        var boundCount = manifest.Rows.Count(static r => r.IsActiveBound && !r.IsExplicitReject);
        var rejectedCount = manifest.Rows.Count(static r => r.IsExplicitReject);
        // 适配与排除可以同时存在。统计按基础状态分组，排除原因单独列在对应行。
        var discardedCount = manifest.Rows.Count(static r => !r.IsActiveBound && r.Exclusion != null);
        var optimizedCount = manifest.Rows.Count(static r => !r.IsActiveBound && r.Candidate != null);
        var pendingCount = manifest.Rows.Length - boundCount - rejectedCount - discardedCount - optimizedCount;
        var sb = new StringBuilder();
        sb.Append("# ").Append(moduleName).Append("\n\n");
        sb.Append("> 目标类型：").Append(Code(displayTypeName)).Append("（").Append(Code(assemblyName)).Append("）  \n");
        sb.Append("> 命名规则：`签名 = _ + SHA256(UTF8(规范签名))[0..8]`（16 位小写十六进制，对齐 Jazor `Format.HashName`）  \n");
        sb.Append("> 统计：共 ").Append(manifest.Rows.Length.ToString(CultureInfo.InvariantCulture))
          .Append(" 项 · 已映射 ").Append(boundCount.ToString(CultureInfo.InvariantCulture))
          .Append(" 项 · 仅优化 ").Append(optimizedCount.ToString(CultureInfo.InvariantCulture))
          .Append(" 项 · Reject ").Append(rejectedCount.ToString(CultureInfo.InvariantCulture))
          .Append(" 项 · Discard ").Append(discardedCount.ToString(CultureInfo.InvariantCulture))
          .Append(" 项 · 待实现 ").Append(pendingCount.ToString(CultureInfo.InvariantCulture)).Append(" 项\n");
        if (manifest.Interfaces.Length > 0)
        {
            sb.Append("\n## 已实现接口\n\n");
            foreach (var contract in manifest.Interfaces) sb.Append("- ").Append(Code(contract)).Append('\n');
        }
        foreach (var group in manifest.Rows.GroupBy(r => r.Order.Kind))
        {
            sb.Append("\n## ").Append(Heading(group.Key)).Append("\n\n");
            sb.Append("| 签名 | 状态 | 规范签名 | 差分/注记 |\n");
            sb.Append("| --- | --- | --- | --- |\n");
            foreach (var row in group)
            {
                var notes = new List<string>();
                if (row.InheritedFrom != null) notes.Add("继承自 " + Code(row.InheritedFrom));
                if (!string.IsNullOrWhiteSpace(row.Binding?.DifferentialCase)) notes.Add(Code(row.Binding.DifferentialCase));
                if (row.Candidate is { } candidate && candidate.DifferentialCase != row.Binding?.DifferentialCase)
                    notes.Add(Code(candidate.DifferentialCase));
                if (!string.IsNullOrWhiteSpace(row.Binding?.FidelityNote)) notes.Add(EscapeMd(row.Binding.FidelityNote));
                if (row.Exclusion is { } exclusion)
                    notes.Add(string.IsNullOrWhiteSpace(exclusion.Note) ? "排除优化" : "排除优化 " + EscapeMd(exclusion.Note));
                sb.Append("| ").Append(Code(row.HashName)).Append(" | ").Append(Code(row.Status)).Append(" | ")
                  .Append(Code(row.FullSignature)).Append(" | ").Append(string.Join(" — ", notes)).Append(" |\n");
            }
        }
        return sb.ToString();

        // 嵌套泛型的外层元数含反引号，Markdown 代码跨度必须使用更长的定界符。
        static string Code(string text)
        {
            var delimiter = text.Contains('`') ? "``" : "`";
            return delimiter + EscapeMd(text) + delimiter;
        }
    }

    private static string RenderScaffold(string moduleName, string displayTypeName,
        ImmutableArray<TypeParameter> typeGenericParams, Manifest manifest)
    {
        var sb = new StringBuilder();
        sb.Append("using SharpJs.BCL.Contracts;\n\n");
        sb.Append("namespace ").Append(WhiteList.AssemblyName).Append(";\n\n");
        sb.Append("/// <summary>为 <c>").Append(EscapeXml(displayTypeName)).Append("</c> 生成的绑定骨架。</summary>\n");
        sb.Append("// [SharpJs.Web.ESModule(\"bcl/").Append(EscapeCSharpString(moduleName)).Append(".js\")]\n");
        sb.Append("// [Jazor(Op.Alias, \"").Append(EscapeCSharpString(displayTypeName)).Append("\", \"<TodoJsAlias>\")]\n");
        sb.Append("internal static class ").Append(moduleName).Append(TypeParameters(typeGenericParams))
          .Append(Constraints(typeGenericParams)).Append("\n{\n");
        foreach (var group in manifest.Rows.GroupBy(r => r.Order.Kind))
        {
            sb.Append("    // ").Append(Heading(group.Key)).Append("\n\n");
            foreach (var row in group)
            {
                if (row.InheritedFrom != null) sb.Append("    // 继承自 ").Append(row.InheritedFrom).Append('\n');
                if (row.IsActiveBound || row.Candidate != null)
                {
                    sb.Append("    // [").Append(row.Status).Append("] ").Append(row.HashName).Append(' ').Append(row.FullSignature).Append('\n');
                    continue;
                }
                sb.Append("    /// <summary>").Append(EscapeXml(row.FullSignature)).Append("</summary>\n");
                sb.Append("    [Jazor(Op.Discard, \"").Append(EscapeCSharpString(row.FullSignature))
                    .Append("\", TargetAssembly = \"").Append(EscapeCSharpString(row.TargetAssembly)).Append("\")]\n");
                sb.Append("    ").Append(row.Declaration).Append("\n\n");
            }
        }
        sb.Append("}\n");
        return sb.ToString();
    }

    private static string EscapeCSharpString(string value)
        => value.Replace("\\", "\\\\", StringComparison.Ordinal).Replace("\"", "\\\"", StringComparison.Ordinal);

    private static string EscapeXml(string value)
        => value.Replace("&", "&amp;", StringComparison.Ordinal).Replace("<", "&lt;", StringComparison.Ordinal).Replace(">", "&gt;", StringComparison.Ordinal);

    private static string EscapeMd(string value)
        => value.Replace("|", "\\|", StringComparison.Ordinal).Replace("\r\n", " ", StringComparison.Ordinal).Replace("\n", " ", StringComparison.Ordinal);
}
