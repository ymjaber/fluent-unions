using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using FluentUnions.Analyzers.Common;

namespace FluentUnions.Analyzers.Result;

/// <summary>
/// Analyzer that suggests using positive property forms (IsFailure/IsSuccess) over negated forms (!IsSuccess/!IsFailure) for Result types.
/// </summary>
/// <remarks>
/// This analyzer promotes clearer and more readable code by suggesting:
/// - Use result.IsFailure instead of !result.IsSuccess
/// - Use result.IsSuccess instead of !result.IsFailure
/// 
/// Example of code that triggers this diagnostic:
/// <code>
/// if (!result.IsSuccess)
/// {
///     // Handle failure case
/// }
/// </code>
/// 
/// Suggested improvement:
/// <code>
/// if (result.IsFailure)
/// {
///     // Handle failure case
/// }
/// </code>
/// </remarks>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class ResultPreferPositiveFormAnalyzer : DiagnosticAnalyzer
{
    /// <summary>
    /// The diagnostic descriptor for preferring positive forms over negated forms.
    /// </summary>
    /// <remarks>
    /// This rule produces an info-level diagnostic (hint) FU0106 when negated forms are used.
    /// It's a style preference and can be safely ignored if the team prefers negated forms.
    /// </remarks>
    private static readonly DiagnosticDescriptor Rule = new(
        id: DiagnosticIds.ResultPreferPositiveForm,
        title: "Prefer positive property form over negation",
        messageFormat: "Consider using '{0}' instead of '!{1}' for better readability",
        category: Categories.Style,
        defaultSeverity: DiagnosticSeverity.Info,
        isEnabledByDefault: true,
        description: "Using positive forms (IsFailure/IsSuccess) is generally more readable than negated forms (!IsSuccess/!IsFailure).");

    /// <summary>
    /// Gets the collection of diagnostics supported by this analyzer.
    /// </summary>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

    /// <summary>
    /// Initializes the analyzer by registering actions to be performed during compilation.
    /// </summary>
    /// <param name="context">The analysis context used to register analyzer actions.</param>
    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSyntaxNodeAction(AnalyzeNegation, SyntaxKind.LogicalNotExpression);
    }

    /// <summary>
    /// Analyzes logical not expressions to detect negated Result property access.
    /// </summary>
    /// <param name="context">The syntax node analysis context containing the negation expression to analyze.</param>
    private static void AnalyzeNegation(SyntaxNodeAnalysisContext context)
    {
        var negation = (PrefixUnaryExpressionSyntax)context.Node;
        
        // Check if the operand is a member access
        if (negation.Operand is not MemberAccessExpressionSyntax memberAccess)
            return;

        // Check if it's accessing IsSuccess or IsFailure
        var propertyName = memberAccess.Name.Identifier.Text;
        if (propertyName != "IsSuccess" && propertyName != "IsFailure")
            return;

        // Check if it's a Result type property
        var symbolInfo = context.SemanticModel.GetSymbolInfo(memberAccess);
        if (symbolInfo.Symbol is not IPropertySymbol propertySymbol)
            return;

        if (!SymbolHelpers.IsResultType(propertySymbol.ContainingType))
            return;

        // Determine the suggested positive form
        var suggestedProperty = propertyName == "IsSuccess" ? "IsFailure" : "IsSuccess";

        // Create and report the diagnostic
        var diagnostic = Diagnostic.Create(
            Rule, 
            negation.GetLocation(),
            suggestedProperty,
            propertyName);
            
        context.ReportDiagnostic(diagnostic);
    }
}