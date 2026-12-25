using System.Text;

namespace SharpJs.WebIDL.Generator;

internal sealed partial class PreviewBindingEmitter
{
    private string EmitUnion(GeneratedUnionDefinition union)
    {
        var supportsNativeUnionSyntax = SupportsNativeUnionSyntax(union.NamespaceName, union.Branches);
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

        // 可空分支或存在继承关系的分支需要显式记录所选分支，不能仅靠运行时类型判断。
        if (union.SupportsSystemUnionContract && supportsNativeUnionSyntax)
        {
            builder.Append($"public readonly union {union.Name}(");
            builder.Append(string.Join(", ", union.Branches.Select(static branch => branch.Type)));
            builder.Append(')');
            if (union.CollectionElementType is not null)
            {
                builder.Append($" : IEnumerable<{union.CollectionElementType}>");
            }

            builder.AppendLine();
            builder.AppendLine("{");

            foreach (var branch in union.Branches)
            {
                builder.AppendLine();
                AppendUnionProjectionDocumentation(builder, branch);
                builder.AppendLine($"    public {ToOptionalType(branch.Type)} {branch.AccessorName} => Value {BuildNativeUnionAccessorExpression(branch.Type)};");
            }

            foreach (var branch in union.Branches)
            {
                builder.AppendLine();
                AppendUnionConversionDocumentation(builder, branch.Type);
                builder.AppendLine($"    public static implicit operator {union.Name}({branch.Type} value)");
                builder.AppendLine("        => new(value);");
            }

            AppendUnionCollectionMembers(builder, union);
            builder.Append('}');
            AppendUnionCollectionBuilder(builder, union);
            return builder.ToString();
        }

        builder.AppendLine(interfaces.Count == 0
            ? $"public readonly struct {union.Name}"
            : $"public readonly struct {union.Name} : {string.Join(", ", interfaces)}");
        builder.AppendLine("{");
        builder.AppendLine("    private readonly byte _kind;");
        foreach (var branch in union.Branches)
        {
            builder.AppendLine($"    private readonly {ToOptionalType(branch.Type)} _value{branch.Kind};");
        }

        foreach (var branch in union.Branches)
        {
            builder.AppendLine();
            if (union.SupportsSystemUnionContract)
                AppendUnionConversionDocumentation(builder, branch.Type, constructor: true);
            builder.AppendLine($"    {GetUnionConstructorAccessibility(union)} {union.Name}({branch.Type} value)");
            builder.AppendLine("    {");
            builder.AppendLine($"        _kind = {branch.Kind};");
            foreach (var fieldBranch in union.Branches)
            {
                builder.AppendLine($"        _value{fieldBranch.Kind} = {(fieldBranch.Kind == branch.Kind ? "value" : "default")};");
            }

            builder.AppendLine("    }");
        }

        foreach (var branch in union.Branches)
        {
            builder.AppendLine();
            AppendUnionProjectionDocumentation(builder, branch);
            builder.AppendLine($"    public {ToOptionalType(branch.Type)} {branch.AccessorName} => _kind == {branch.Kind} ? _value{branch.Kind} : default;");
        }

        if (union.SupportsSystemUnionContract)
        {
            builder.AppendLine();
            AppendBridgeDocumentation(builder, "读取当前分支保存的原始值；未初始化的联合值返回 null。此属性不进行分支转换。", 1);
            builder.AppendLine("    public object? Value => _kind switch");
            builder.AppendLine("    {");
            foreach (var branch in union.Branches)
            {
                builder.AppendLine($"        {branch.Kind} => _value{branch.Kind},");
            }

            builder.AppendLine("        _ => default");
            builder.AppendLine("    };");
        }

        foreach (var branch in union.Branches)
        {
            builder.AppendLine();
            AppendUnionConversionDocumentation(builder, branch.Type);
            if (branch.SupportsImplicitConversion)
            {
                builder.AppendLine($"    public static implicit operator {union.Name}({branch.Type} value)");
                builder.AppendLine("        => new(value);");
            }
            else
            {
                builder.AppendLine($"    public static {union.Name} From{branch.AccessorName[2..]}({branch.Type} value)");
                builder.AppendLine("        => new(value);");

                foreach (var concreteType in GetForwardingImplicitConversionTypes(branch.Type))
                {
                    builder.AppendLine();
                    AppendUnionConversionDocumentation(builder, concreteType);
                    builder.AppendLine($"    public static implicit operator {union.Name}({concreteType} value)");
                    builder.AppendLine("        => new(value);");
                }
            }
        }

        AppendUnionCollectionMembers(builder, union);
        builder.Append('}');
        AppendUnionCollectionBuilder(builder, union);

        return builder.ToString();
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
        => AppendBridgeDocumentation(builder, $"读取 {branch.Type} 分支；当前值不属于该分支时返回 null，不进行类型强制转换。", 1);

    private static void AppendUnionConversionDocumentation(StringBuilder builder, string type, bool constructor = false)
    {
        AppendBridgeDocumentation(builder, $"将 {type} 保存为联合值的对应分支，保留输入值。", 1);
        builder.AppendLine("    /// <param name=\"value\">要保存到该分支的值。</param>");
        if (!constructor)
            builder.AppendLine("    /// <returns>保存该分支值的联合值。</returns>");
    }

    private static string BuildNativeUnionAccessorExpression(string type)
        => $"is {type} value ? value : default({ToOptionalType(type)})";

    private static bool SupportsSystemUnionContract(IReadOnlyList<GeneratedUnionBranch> branches)
        => branches.All(static branch => branch.SupportsImplicitConversion);

    private bool SupportsNativeUnionSyntax(string? namespaceName, IReadOnlyList<GeneratedUnionBranch> branches)
        => branches.All(static branch => !branch.Type.Contains('?', StringComparison.Ordinal))
           && !HasAssignableGeneratedInterfaceBranches(namespaceName, branches);

    private bool HasAssignableGeneratedInterfaceBranches(string? namespaceName, IReadOnlyList<GeneratedUnionBranch> branches)
    {
        for (var leftIndex = 0; leftIndex < branches.Count; leftIndex++)
        {
            for (var rightIndex = leftIndex + 1; rightIndex < branches.Count; rightIndex++)
            {
                if (IsGeneratedInterfaceAssignable(namespaceName, branches[leftIndex].Type, branches[rightIndex].Type)
                    || IsGeneratedInterfaceAssignable(namespaceName, branches[rightIndex].Type, branches[leftIndex].Type))
                {
                    return true;
                }
            }
        }

        return false;
    }

    private bool IsGeneratedInterfaceAssignable(string? namespaceName, string sourceType, string targetType)
    {
        var sourceIsArray = sourceType.EndsWith("[]", StringComparison.Ordinal);
        var targetIsArray = targetType.EndsWith("[]", StringComparison.Ordinal);
        if (sourceIsArray || targetIsArray)
        {
            // An element is never assignable to its array; compare covariance only for two array branches.
            return sourceIsArray
                && targetIsArray
                && IsGeneratedInterfaceAssignable(
                    namespaceName,
                    sourceType[..^2],
                    targetType[..^2]);
        }

        var sourceKey = ResolveInterfaceKey(namespaceName, sourceType);
        var targetKey = ResolveInterfaceKey(namespaceName, targetType);
        if (sourceKey is null || targetKey is null)
        {
            return false;
        }

        while (true)
        {
            if (string.Equals(sourceKey, targetKey, StringComparison.Ordinal))
            {
                return true;
            }

            if (!_interfaceCachesByKey.TryGetValue(sourceKey, out var sourceCache)
                || string.IsNullOrWhiteSpace(sourceCache.ParentKey))
            {
                return false;
            }

            sourceKey = sourceCache.ParentKey;
        }
    }

    private static string GetUnionConstructorAccessibility(GeneratedUnionDefinition union)
        => union.SupportsSystemUnionContract ? "public" : "private";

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
