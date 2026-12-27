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

        var type = ctor.ContainingType;
        if (ContractMetadata.Is(type, ContractNames.ESInlineAttribute))
        {
            var index = ContractMetadata.FindParameterIndex(ctor, ContractMetadata.ESInlineParameter);
            if (index >= 0 &&
                CheckStringArgument(context, list, index, ContractMetadata.ESInlineLabel,
                    ContractMetadata.ESInlineParameter, allowEmpty: false) is { } inline)
                CheckInline(context, list, inline.Argument, inline.Value);
        }
        else if (ContractMetadata.Is(type, ContractNames.JazorAttribute))
        {
            var index = ContractMetadata.FindParameterIndex(ctor, ContractMetadata.JazorMemberParameter,
                ctor.Parameters.Length >= 2 ? 1 : -1);
            if (index >= 0)
                CheckStringArgument(context, list, index, ContractMetadata.JazorLabel,
                    ContractMetadata.JazorMemberParameter, allowEmpty: false);
            else if (ctor.Parameters.Length == 1)
            {
                var valueIndex = ContractMetadata.FindParameterIndex(ctor, ContractMetadata.JazorValueParameter, 0);
                if (valueIndex >= 0)
                    CheckStringArgument(context, list, valueIndex, ContractMetadata.JazorLabel,
                        ContractMetadata.JazorValueParameter, allowEmpty: false);
            }
        }
        else if (ContractMetadata.Is(type, ContractNames.ESNameAttribute))
        {
            // WebIDL string enums may explicitly encode an empty wire value with [ESName("")].
            var index = ContractMetadata.FindParameterIndex(ctor, ContractMetadata.ESNameParameter);
            if (index >= 0)
            {
                CheckStringArgument(context, list, index, ContractMetadata.ESNameLabel,
                    ContractMetadata.ESNameParameter, allowEmpty: ContractMetadata.IsEnumMember(attribute));
            }
        }
    }

    private static (AttributeArgumentSyntax Argument, string Value)? CheckStringArgument(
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
            return null;

        var constant = context.SemanticModel.GetConstantValue(argument.Expression, context.CancellationToken);
        if (!constant.HasValue || constant.Value is not (null or string))
            return null;

        var value = (string?)constant.Value;
        if (allowEmpty && value == string.Empty)
            return (argument, value);

        if (string.IsNullOrWhiteSpace(value))
        {
            context.ReportDiagnostic(Diagnostic.Create(
                DiagnosticDescriptors.EmptyContractArgument,
                argument.GetLocation(),
                attributeLabel,
                parameterName));
            return null;
        }
        return (argument, value!);
    }

    private static void CheckInline(SyntaxNodeAnalysisContext context, AttributeArgumentListSyntax list,
        AttributeArgumentSyntax argument, string value)
    {
        if (list.Parent?.Parent?.Parent is not { } declaration ||
            context.SemanticModel.GetDeclaredSymbol(declaration, context.CancellationToken) is not IMethodSymbol method)
            return;
        if (!method.IsExtern)
        {
            context.ReportDiagnostic(Diagnostic.Create(DiagnosticDescriptors.InvalidInlineTemplate,
                argument.GetLocation(), ContractMetadata.ESInlineLabel + " requires an extern member"));
            return;
        }
        var count = method.Parameters.Length + (method.IsStatic || method.MethodKind == MethodKind.Constructor ? 0 : 1);
        if (!InlineTemplate.TryParse(value, count, out _, out var error))
            context.ReportDiagnostic(Diagnostic.Create(DiagnosticDescriptors.InvalidInlineTemplate, argument.GetLocation(), error));
    }
}
