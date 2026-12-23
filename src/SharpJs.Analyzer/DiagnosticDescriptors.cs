using Microsoft.CodeAnalysis;

namespace SharpJs.Analyzer;

internal static class DiagnosticDescriptors
{
    public const string Category = "SharpJs";

    public static readonly DiagnosticDescriptor InvalidInlineTemplate = new(
        "SJS0015",
        "Invalid JavaScript inline expression",
        "无效的 JS 内联表达式（{0}）",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor ModuleWithoutPath = new(
        "SJS0001",
        "Invalid ESModule output path",
        "模块类 '{0}' 的 [ESModule] 输出路径无效（{1}）",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor ModuleNotStaticClass = new(
        "SJS0002",
        "ESModule requires static class",
        "Module class '{0}' marked with [ESModule] must be declared static",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor DuplicateModulePath = new(
        "SJS0003",
        "Duplicate ESModule output path",
        "ESModule output path '{0}' conflicts across module classes {1}",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        customTags: [WellKnownDiagnosticTags.CompilationEnd]);

    public static readonly DiagnosticDescriptor ExportedGenericMethod = new(
        "SJS0007",
        "Exported generic method",
        "'{0}.{1}' exports one type-erased JavaScript function for all type arguments and requires a type-independent body",
        Category,
        DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor ExportedMethodOverload = new(
        "SJS0008",
        "Exported method overload not supported",
        "Module '{0}' exports duplicate member name '{1}' (JavaScript modules cannot export overloads)",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor BlockedApiInModule = new(
        "SJS0009",
        "Unsupported API in ESModule",
        "'{0}' is not supported inside an [ESModule] method body: {1}",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor EmptyContractArgument = new(
        "SJS0014",
        "Invalid contract attribute argument",
        "Attribute '[{0}]' argument '{1}' is missing or invalid",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);
}
