using SharpJs.Compiler.Diagnostics;
using Microsoft.CodeAnalysis;

namespace SharpJs.Analyzer;

/// <summary>将可在编辑期判定的编译器规则映射到 Roslyn 的位置、文本和严重性。</summary>
internal static class DiagnosticDescriptors
{
    public const string Category = "SharpJs";

    public static readonly DiagnosticDescriptor InvalidInlineTemplate = new(
        DiagnosticIds.InvalidInlineTemplate,
        "Invalid JavaScript inline expression",
        "无效的 JS 内联表达式（{0}）",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor ModuleWithoutPath = new(
        DiagnosticIds.ModuleWithoutPath,
        "Invalid ESModule output path",
        "模块类 '{0}' 的 [ESModule] 输出路径无效（{1}）",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor ModuleNotStaticClass = new(
        DiagnosticIds.ModuleNotStaticClass,
        "ESModule requires static class",
        "Module class '{0}' marked with [ESModule] must be declared static",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor DuplicateModulePath = new(
        DiagnosticIds.DuplicateModulePath,
        "Duplicate ESModule output path",
        "ESModule output path '{0}' conflicts across module classes {1}",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        customTags: [WellKnownDiagnosticTags.CompilationEnd]);

    public static readonly DiagnosticDescriptor ExportedGenericMethod = new(
        DiagnosticIds.ExportedGenericMethod,
        "Exported generic method",
        "'{0}.{1}' exports one type-erased JavaScript function for all type arguments and requires a type-independent body",
        Category,
        DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor ExportedMethodOverload = new(
        DiagnosticIds.ExportedMethodOverload,
        "Exported method overload not supported",
        "Module '{0}' exports duplicate member name '{1}' (JavaScript modules cannot export overloads)",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor BlockedApiInModule = new(
        DiagnosticIds.UnmappedApi,
        "Unsupported API in ESModule",
        "'{0}' is not supported inside an [ESModule] method body: {1}",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor EmptyContractArgument = new(
        DiagnosticIds.InvalidContractArgument,
        "Invalid contract attribute argument",
        "Attribute '[{0}]' argument '{1}' is missing or invalid",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);
}
