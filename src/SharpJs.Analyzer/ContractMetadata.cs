using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using SharpJs.Compiler.Bindings;

namespace SharpJs.Analyzer;

/// <summary>Roslyn 侧的 SharpJs 契约特性名称、参数定位和元数据匹配规则。</summary>
/// <remarks>
/// 独立分析器不引用 SharpJs.Web 或 SharpJs.Runtime 程序集，特性身份统一由
/// <see cref="ContractNames"/> 的元数据全名决定。属性标签和参数名在这里定义一次，
/// 供属性语法检查与导出成员检查共用。
/// </remarks>
internal static class ContractMetadata
{
    public const string ESInlineLabel = "ESInline";
    public const string ESInlineParameter = "template";
    public const string JazorLabel = "Jazor";
    public const string JazorMemberParameter = "member";
    public const string JazorValueParameter = "value";
    public const string ESNameLabel = "ESName";
    public const string ESNameParameter = "name";

    public static bool Is(ITypeSymbol? type, string fullMetadataName) =>
        type is { ContainingType: null } && string.Equals(type.ContainingNamespace.ToDisplayString() + "." +
            type.MetadataName, fullMetadataName, StringComparison.Ordinal);

    public static AttributeData? FindAttribute(ISymbol symbol, string fullMetadataName)
    {
        foreach (var attribute in symbol.GetAttributes())
        {
            if (Is(attribute.AttributeClass, fullMetadataName))
                return attribute;
        }
        return null;
    }

    /// <summary>按契约参数名定位实参，缺少该参数时回退到旧版按构造器位置判定。</summary>
    public static int FindParameterIndex(IMethodSymbol constructor, string parameterName, int fallbackIndex = 0)
    {
        for (var i = 0; i < constructor.Parameters.Length; i++)
        {
            if (string.Equals(constructor.Parameters[i].Name, parameterName, StringComparison.Ordinal))
                return i;
        }
        return fallbackIndex >= 0 && fallbackIndex < constructor.Parameters.Length ? fallbackIndex : -1;
    }

    public static string? ReadStringArgument(AttributeData? attribute, int index = 0)
    {
        if (attribute is null || index < 0 || index >= attribute.ConstructorArguments.Length)
            return null;
        var argument = attribute.ConstructorArguments[index];
        return argument.Kind == TypedConstantKind.Primitive ? argument.Value as string : null;
    }

    public static bool IsEnumMember(AttributeSyntax attribute) =>
        attribute.Parent?.Parent is EnumMemberDeclarationSyntax;
}
