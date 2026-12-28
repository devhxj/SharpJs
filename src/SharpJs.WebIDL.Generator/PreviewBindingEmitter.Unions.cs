using System.Text;

namespace SharpJs.WebIDL.Generator;

internal sealed partial class PreviewBindingEmitter
{
    private string EmitUnion(GeneratedUnionDefinition union)
    {
        var builder = new StringBuilder();
        AppendBridgeDocumentation(builder, $"WebIDL 联合值：{string.Join("、", union.Branches.Select(static branch => branch.Type))}。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。");
        builder.AppendLine("[ESHost]");
        if (union.SupportsSystemUnionContract)
        {
            builder.AppendLine("[System.Runtime.CompilerServices.Union]");
        }

        if (union.CollectionElementType is not null)
        {
            builder.AppendLine($"[System.Runtime.CompilerServices.CollectionBuilder(typeof({union.Name}CollectionBuilder), nameof({union.Name}CollectionBuilder.Create))]");
        }

        var interfaces = new List<string>();
        if (union.SupportsSystemUnionContract)
        {
            interfaces.Add("System.Runtime.CompilerServices.IUnion");
        }

        if (union.CollectionElementType is not null)
        {
            interfaces.Add($"IEnumerable<{union.CollectionElementType}>");
        }

        // WebIDL 的联合类型在 JS 中没有包装对象。声明转换与构造表达式共享同一条恒等投影，
        // 不把 CLR 的分支序号或装箱对象带到宿主调用中。
        builder.AppendLine(interfaces.Count == 0
            ? $"public readonly struct {union.Name}"
            : $"public readonly struct {union.Name} : {string.Join(", ", interfaces)}");
        builder.AppendLine("{");
        var conversions = new HashSet<string>(StringComparer.Ordinal);
        foreach (var branch in union.Branches)
        {
            if (union.SupportsSystemUnionContract)
            {
                AppendUnionConversionDocumentation(builder, branch.Type, constructor: true);
                builder.AppendLine("    [ESInline(\"__arg1\")]");
                builder.AppendLine($"    public extern {union.Name}({branch.Type} value);");
            }
            AppendUnionProjectionDocumentation(builder, branch);
            var template = UnionGuard(union, branch.Type) + " ? __arg1 : null";
            builder.AppendLine($"    public extern {ToOptionalType(branch.Type)} {branch.AccessorName} {{ [ESInline({EscapeInlineTemplate(template)})] get; }}");
            if (branch.SupportsImplicitConversion)
                Conversion(branch.Type);
            else
            {
                AppendUnionConversionDocumentation(builder, branch.Type);
                builder.AppendLine("    [ESInline(\"__arg1\")]");
                builder.AppendLine($"    public static extern {union.Name} From{branch.AccessorName[2..]}({branch.Type} value);");
                foreach (var concrete in GetForwardingImplicitConversionTypes(branch.Type)) Conversion(concrete);
            }
            // C# 不串联两次用户定义转换。外层联合直接接受嵌套 typedef 的每个合法输入。
            if (NestedUnion(union, branch.Type) is { } nested)
                foreach (var input in UnionInputs(nested)) Conversion(input);
            builder.AppendLine();
        }

        if (union.SupportsSystemUnionContract)
        {
            AppendBridgeDocumentation(builder, "读取传给 JS 的原始值。", 1);
            builder.AppendLine("    public extern object? Value { [ESInline(\"__arg1\")] get; }");
        }
        AppendUnionCollectionMembers(builder, union);
        builder.Append('}');
        AppendUnionCollectionBuilder(builder, union);
        return builder.ToString();

        void Conversion(string type)
        {
            if (!conversions.Add(type)) return;
            AppendUnionConversionDocumentation(builder, type);
            builder.AppendLine("    [ESInline(\"__arg1\")]");
            builder.AppendLine($"    public static extern implicit operator {union.Name}({type} value);");
        }
    }

    private GeneratedUnionDefinition? NestedUnion(GeneratedUnionDefinition owner, string type) =>
        _generatedUnionDefinitionsByQualifiedName.GetValueOrDefault(GetQualifiedTypeName(owner.NamespaceName, type))
        ?? _generatedUnionDefinitionsByQualifiedName.GetValueOrDefault(GetQualifiedTypeName(null, type));

    private IEnumerable<string> UnionInputs(GeneratedUnionDefinition union)
    {
        foreach (var branch in union.Branches)
        {
            if (branch.SupportsImplicitConversion) yield return branch.Type;
            else foreach (var concrete in GetForwardingImplicitConversionTypes(branch.Type)) yield return concrete;
            if (NestedUnion(union, branch.Type) is { } nested)
                foreach (var input in UnionInputs(nested)) yield return input;
        }
    }

    // JS 只能区分运行时仍可观察的值域。结构化字典没有独立的构造器。
    private string UnionGuard(GeneratedUnionDefinition owner, string type)
    {
        var key = type.TrimEnd('?');
        if (NestedUnion(owner, key) is { } nested)
            return "(" + string.Join(" || ", nested.Branches.Select(b => UnionGuard(nested, b.Type)).Distinct()) + ")";
        return key switch
        {
            "string" => "typeof __arg1 === 'string'",
            "bool" => "typeof __arg1 === 'boolean'",
            "object" => "true",
            "Number" => "typeof __arg1 === 'number'",
            "BigInt" => "typeof __arg1 === 'bigint'",
            _ when _typeMapper.IsEnumType(key) => $"{System.Text.Json.JsonSerializer.Serialize(_typeMapper.EnumTokens(key))}.includes(__arg1)",
            _ when WebIdlTypeCatalog.BufferGuard(key) is { } buffer => buffer,
            _ when _typeMapper.IsOptionalPrimitive(key) => "typeof __arg1 === 'number'",
            _ when key.EndsWith("[]", StringComparison.Ordinal) => "Array.isArray(__arg1)",
            _ when _callbackTypes.Contains(key) => "typeof __arg1 === 'function'",
            _ when _hostPaths.TryGetValue(key, out var path) => $"typeof {path} === 'function' && __arg1 instanceof {path}",
            _ => "__arg1 != null && typeof __arg1 === 'object' && !Array.isArray(__arg1)"
        };
    }

    private static void AppendUnionCollectionMembers(StringBuilder builder, GeneratedUnionDefinition union)
    {
        if (union.CollectionElementType is not null && union.CollectionBranch is not null)
        {
            builder.AppendLine();
            builder.AppendLine($"    IEnumerator<{union.CollectionElementType}> IEnumerable<{union.CollectionElementType}>.GetEnumerator()");
            builder.AppendLine($"        => ((IEnumerable<{union.CollectionElementType}>)({union.CollectionBranch.AccessorName} ?? Array.Empty<{union.CollectionElementType}>())).GetEnumerator();");
            builder.AppendLine();
            builder.AppendLine("    IEnumerator IEnumerable.GetEnumerator()");
            builder.AppendLine($"        => ((IEnumerable<{union.CollectionElementType}>)this).GetEnumerator();");
        }
    }

    private static void AppendUnionCollectionBuilder(StringBuilder builder, GeneratedUnionDefinition union)
    {
        if (union.CollectionElementType is not null)
        {
            builder.AppendLine();
            builder.AppendLine();
            AppendBridgeDocumentation(builder, $"为 {union.Name} 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。");
            builder.AppendLine("[EditorBrowsable(EditorBrowsableState.Never)]");
            builder.AppendLine($"public static class {union.Name}CollectionBuilder");
            builder.AppendLine("{");
            AppendBridgeDocumentation(builder, "按传入顺序复制元素到新数组，并保存为联合值的数组分支。", 1);
            builder.AppendLine("    /// <param name=\"items\">要复制的有序元素；方法不保留临时 Span。</param>");
            builder.AppendLine("    /// <returns>包含新数组的联合值。</returns>");
            builder.AppendLine($"    public static {union.Name} Create(ReadOnlySpan<{union.CollectionElementType}> items)");
            builder.AppendLine("        => items.ToArray();");
            builder.Append('}');
        }
    }

    private static void AppendBridgeDocumentation(StringBuilder builder, string text, int level = 0)
        => builder.Append(' ', level * 4).Append("/// <summary>")
            .Append(EscapeXmlDocumentation(text)).AppendLine("</summary>");

    private static void AppendUnionProjectionDocumentation(StringBuilder builder, GeneratedUnionBranch branch)
        => AppendBridgeDocumentation(builder, $"按 JS 可观察的值域读取 {branch.Type}。不匹配时返回 null，结构相同的分支可能同时匹配。", 1);

    private static void AppendUnionConversionDocumentation(StringBuilder builder, string type, bool constructor = false)
    {
        AppendBridgeDocumentation(builder, $"将 {type} 保存为联合值的对应分支，保留输入值。", 1);
        builder.AppendLine("    /// <param name=\"value\">要保存到该分支的值。</param>");
        if (!constructor)
            builder.AppendLine("    /// <returns>保存该分支值的联合值。</returns>");
    }

    private static bool SupportsSystemUnionContract(IReadOnlyList<GeneratedUnionBranch> branches)
        => branches.All(static branch => branch.SupportsImplicitConversion);

    private static bool SupportsImplicitConversion(string type)
    {
        if (string.Equals(type, "object", StringComparison.Ordinal))
        {
            return false;
        }

        var simpleTypeName = GetSimpleTypeName(type);
        return !(simpleTypeName.Length > 1
                 && simpleTypeName[0] == 'I'
                 && char.IsUpper(simpleTypeName[1]));
    }

    private static IReadOnlyList<string> GetForwardingImplicitConversionTypes(string type)
        => WebIdlTypeCatalog.GetForwardingImplicitConversionTypes(type);
}
