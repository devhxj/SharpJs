using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using SharpJs.Compiler.Bindings;

namespace SharpJs.Analyzer;

/// <summary>
/// Validates non-empty literal arguments on SharpJs contract attributes even in binding
/// or host libraries that declare no <c>[ESModule]</c> entry point.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ContractAttributeAnalyzer : DiagnosticAnalyzer
{
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
        [DiagnosticDescriptors.EmptyContractArgument, DiagnosticDescriptors.InvalidInlineTemplate];

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSyntaxNodeAction(AnalyzeAttribute, SyntaxKind.Attribute);
    }

    private static void AnalyzeAttribute(SyntaxNodeAnalysisContext context)
    {
        var attribute = (AttributeSyntax)context.Node;
        if (attribute.ArgumentList is not { Arguments.Count: > 0 } list)
            return;

        if (context.SemanticModel.GetSymbolInfo(attribute, context.CancellationToken).Symbol is not IMethodSymbol ctor)
            return;

        var fullName = ctor.ContainingType.ToDisplayString();
        switch (fullName)
        {
            case "SharpJs.Web.ESImportAttribute":
                CheckStringArgument(context, list, 0, "ESImport", "module", allowEmpty: false);
                CheckStringArgument(context, list, 1, "ESImport", "name", allowEmpty: false);
                break;

            case "SharpJs.Web.ESInlineAttribute":
                CheckStringArgument(context, list, 0, "ESInline", "template", allowEmpty: false);
                break;

            case "SharpJs.Web.ESBindingAttribute":
                if (ctor.Parameters.Length == 1)
                    CheckStringArgument(context, list, 0, "ESBinding", "fullSignature", allowEmpty: false);
                else if (ctor.Parameters.Length >= 2)
                    CheckStringArgument(context, list, 1, "ESBinding", "fullSignature", allowEmpty: false);
                break;

            case "SharpJs.Web.ESNameAttribute":
                // WebIDL string enums may explicitly encode an empty wire value with [ESName("")].
                var isEnumMember = attribute.Parent?.Parent is EnumMemberDeclarationSyntax;
                CheckStringArgument(context, list, 0, "ESName", "name", allowEmpty: isEnumMember);
                break;
        }
    }

    private static void CheckStringArgument(
        SyntaxNodeAnalysisContext context,
        AttributeArgumentListSyntax list,
        int index,
        string attributeLabel,
        string parameterName,
        bool allowEmpty)
    {
        AttributeArgumentSyntax? argument = null;
        foreach (var candidate in list.Arguments)
        {
            if (candidate.NameEquals is not null)
                continue;
            if (candidate.NameColon is not null &&
                string.Equals(candidate.NameColon.Name.Identifier.ValueText, parameterName, StringComparison.Ordinal))
            {
                argument = candidate;
                break;
            }
        }

        if (argument is null && index < list.Arguments.Count)
        {
            var positional = list.Arguments[index];
            if (positional.NameEquals is null && positional.NameColon is null)
                argument = positional;
        }

        if (argument is null)
            return;

        var constant = context.SemanticModel.GetConstantValue(argument.Expression, context.CancellationToken);
        if (!constant.HasValue || constant.Value is not (null or string))
            return;

        var value = (string?)constant.Value;
        if (allowEmpty && value == string.Empty)
            return;

        if (string.IsNullOrWhiteSpace(value))
        {
            context.ReportDiagnostic(Diagnostic.Create(
                DiagnosticDescriptors.EmptyContractArgument,
                argument.GetLocation(),
                attributeLabel,
                parameterName));
            return;
        }

        if (attributeLabel != "ESInline" || list.Parent?.Parent?.Parent is not { } declaration ||
            context.SemanticModel.GetDeclaredSymbol(declaration, context.CancellationToken) is not IMethodSymbol method)
            return;
        var count = method.Parameters.Length + (method.IsStatic || method.MethodKind == MethodKind.Constructor ? 0 : 1);
        if (!InlineTemplate.TryParse(value!, count, out _, out var error))
            context.ReportDiagnostic(Diagnostic.Create(DiagnosticDescriptors.InvalidInlineTemplate, argument.GetLocation(), error));
    }
}
