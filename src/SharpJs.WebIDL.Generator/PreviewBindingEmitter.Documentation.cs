using System.Text;
using System.Text.Json;

namespace SharpJs.WebIDL.Generator;

internal sealed partial class PreviewBindingEmitter
{
    private static void AppendDocumentation(StringBuilder builder, WebIdlDocumentation? documentation, int level = 0)
    {
        if (documentation is null)
        {
            return;
        }

        var indent = new string(' ', level * 4);
        builder.Append(indent).AppendLine("/// <summary>");
        builder.Append(indent).Append("/// ");
        if (string.IsNullOrWhiteSpace(documentation.Prose))
        {
            AppendDocumentationLink(builder, documentation);
        }
        else
        {
            builder.Append(EscapeXmlDocumentation(documentation.Prose));
        }

        builder.AppendLine();
        builder.Append(indent).AppendLine("/// </summary>");

        if (!string.IsNullOrWhiteSpace(documentation.Prose))
        {
            builder.Append(indent).AppendLine("/// <remarks>");
            builder.Append(indent).Append("/// ");
            AppendDocumentationLink(builder, documentation);
            builder.AppendLine();
            builder.Append(indent).AppendLine("/// </remarks>");
        }

        if (!string.IsNullOrWhiteSpace(documentation.Usage))
        {
            builder.Append(indent).AppendLine("/// <example>");
            builder.Append(indent).Append("/// <code>")
                .Append(EscapeXmlDocumentation(documentation.Usage))
                .AppendLine("</code>");
            builder.Append(indent).AppendLine("/// </example>");
        }
    }

    private static void AppendParameterDocumentation(StringBuilder builder, IEnumerable<MethodParameterEmission> parameters, int level = 0)
    {
        var indent = new string(' ', level * 4);
        foreach (var parameter in parameters)
        {
            if (parameter.Documentation is null)
            {
                continue;
            }

            builder.Append(indent).Append("/// <param name=\"")
                .Append(EscapeXmlDocumentation(parameter.CommentName))
                .Append("\">");
            if (!string.IsNullOrWhiteSpace(parameter.Documentation.Prose))
            {
                builder.Append(EscapeXmlDocumentation(parameter.Documentation.Prose)).Append(' ');
            }

            AppendDocumentationLink(builder, parameter.Documentation);
            builder.AppendLine("</param>");
        }
    }

    private static void AppendDictionaryParameterDocumentation(
        StringBuilder builder,
        IEnumerable<DictionaryParameterEmission> parameters,
        int level = 0,
        bool factory = false)
    {
        var indent = new string(' ', level * 4);
        foreach (var parameter in parameters)
        {
            if (parameter.Documentation is null)
            {
                continue;
            }

            builder.Append(indent).Append("/// <param name=\"")
                .Append(EscapeXmlDocumentation(factory ? parameter.ArgumentName : parameter.PascalName))
                .Append("\">");
            if (!string.IsNullOrWhiteSpace(parameter.Documentation.Prose))
            {
                builder.Append(EscapeXmlDocumentation(parameter.Documentation.Prose)).Append(' ');
            }

            AppendDocumentationLink(builder, parameter.Documentation);
            builder.AppendLine("</param>");
        }
    }

    private static void AppendDocumentationLink(StringBuilder builder, WebIdlDocumentation documentation)
    {
        var label = string.IsNullOrWhiteSpace(documentation.Heading)
            ? documentation.SpecificationTitle
            : $"{documentation.SpecificationTitle}: {documentation.Heading}";
        builder.Append("<see href=\"")
            .Append(EscapeXmlDocumentation(documentation.Href))
            .Append("\">")
            .Append(EscapeXmlDocumentation(label))
            .Append("</see>");
    }

    private static string EscapeXmlDocumentation(string value)
        => value
            .Replace("&", "&amp;", StringComparison.Ordinal)
            .Replace("<", "&lt;", StringComparison.Ordinal)
            .Replace(">", "&gt;", StringComparison.Ordinal)
            .Replace("\"", "&quot;", StringComparison.Ordinal)
            .Replace("'", "&apos;", StringComparison.Ordinal)
            // Source prose/default literals can contain line breaks. Keep them inside
            // the XML node rather than letting an unprefixed line become C# source.
            .Replace("\r\n", "\n", StringComparison.Ordinal)
            .Replace("\r", "\n", StringComparison.Ordinal)
            .Replace("\n", "&#10;", StringComparison.Ordinal);

    private static WebIdlDocumentation? SelectDocumentation(IEnumerable<WebIdlDeclarationInventory> declarations)
    {
        return declarations
            .Select(static declaration => declaration.Documentation)
            .Where(static documentation => documentation is not null)
            .Cast<WebIdlDocumentation>()
            .OrderByDescending(static documentation => !string.IsNullOrWhiteSpace(documentation.Prose))
            .ThenBy(static documentation => documentation.Href, StringComparer.Ordinal)
            .FirstOrDefault();
    }

    private WebIdlMemberDocumentation? GetMemberDocumentation(WebIdlDeclarationInventory declaration, int memberIndex)
    {
        return declaration.MemberDocumentation?
            .FirstOrDefault(documentation => documentation.MemberIndex == memberIndex);
    }

    private WebIdlMemberDocumentation? GetMemberDocumentation(InterfaceEmissionContext context, JsonElement member)
    {
        return context.MemberDocumentationByKey.TryGetValue(BuildMemberKey(member, context.NamespaceName), out var documentation)
            ? documentation
            : null;
    }

    private static WebIdlDocumentation? GetArgumentDocumentation(WebIdlMemberDocumentation? documentation, int argumentIndex)
    {
        return documentation?.Arguments?
            .FirstOrDefault(argumentDocumentation => argumentDocumentation.ArgumentIndex == argumentIndex)
            ?.Documentation;
    }

    // 文档索引对应原始声明的成员顺序。合并 partial 和 mixin 前先转为与去重相同的成员键。
    private IReadOnlyDictionary<string, WebIdlMemberDocumentation> BuildMemberDocumentationByKey(
        IEnumerable<WebIdlDeclarationInventory> declarations,
        string? namespaceName)
    {
        var result = new Dictionary<string, WebIdlMemberDocumentation>(StringComparer.Ordinal);
        foreach (var declaration in declarations)
        {
            if (declaration.MemberDocumentation is null)
            {
                continue;
            }

            var members = declaration.Payload.GetArray("members");
            foreach (var documentation in declaration.MemberDocumentation)
            {
                if (documentation.MemberIndex < 0 || documentation.MemberIndex >= members.Count)
                {
                    continue;
                }

                var key = BuildMemberKey(members[documentation.MemberIndex], namespaceName);
                if (!result.TryGetValue(key, out var existing)
                    || PreferDocumentation(documentation.Documentation, existing.Documentation))
                {
                    result[key] = documentation;
                }
            }
        }

        return result;
    }

    private static bool PreferDocumentation(WebIdlDocumentation? candidate, WebIdlDocumentation? existing)
    {
        if (candidate is null)
        {
            return false;
        }

        if (existing is null)
        {
            return true;
        }

        return !string.IsNullOrWhiteSpace(candidate.Prose)
            && string.IsNullOrWhiteSpace(existing.Prose);
    }
}
