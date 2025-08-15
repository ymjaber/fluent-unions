using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using FluentUnions.Analyzers.Common;

namespace FluentUnions.Analyzers.Option;

/// <summary>
/// Analyzer that suggests using positive property forms (IsNone/IsSome) over negated forms (!IsSome/!IsNone) for Option types.
/// </summary>
/// <remarks>
/// This analyzer promotes clearer and more readable code by suggesting:
/// - Use option.IsNone instead of !option.IsSome
/// - Use option.IsSome instead of !option.IsNone
/// 
/// Example of code that triggers this diagnostic:
/// <code>
/// if (!option.IsSome)
/// {
///     // Handle none case
/// }
/// </code>
/// 
/// Suggested improvement:
/// <code>
/// if (option.IsNone)
/// {
///     // Handle none case
/// }
/// </code>
/// </remarks>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class OptionPreferPositiveFormAnalyzer : DiagnosticAnalyzer
{
    /// <summary>
    /// The diagnostic descriptor for preferring positive forms over negated forms.
    /// </summary>
    /// <remarks>
    /// This rule produces an info-level diagnostic (hint) FU0008 when negated forms are used.
    /// It's a style preference and can be safely ignored if the team prefers negated forms.
    /// </remarks>
    private static readonly DiagnosticDescriptor Rule = new(
        id: DiagnosticIds.OptionPreferPositiveForm,
        title: "Prefer positive property form over negation",
        messageFormat: "Consider using '{0}' instead of '!{1}' for better readability",
        category: Categories.Style,
        defaultSeverity: DiagnosticSeverity.Info,
        isEnabledByDefault: true,
        description: "Using positive forms (IsNone/IsSome) is generally more readable than negated forms (!IsSome/!IsNone).");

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
    /// Analyzes logical not expressions to detect negated Option property access.
    /// </summary>
    /// <param name="context">The syntax node analysis context containing the negation expression to analyze.</param>
    private static void AnalyzeNegation(SyntaxNodeAnalysisContext context)
    {
        var negation = (PrefixUnaryExpressionSyntax)context.Node;
        
        // Check if the operand is a member access
        if (negation.Operand is not MemberAccessExpressionSyntax memberAccess)
            return;

        // Check if it's accessing IsSome or IsNone
        var propertyName = memberAccess.Name.Identifier.Text;
        if (propertyName != "IsSome" && propertyName != "IsNone")
            return;

        // Check if it's an Option type property
        var symbolInfo = context.SemanticModel.GetSymbolInfo(memberAccess);
        if (symbolInfo.Symbol is not IPropertySymbol propertySymbol)
            return;

        if (!SymbolHelpers.IsOptionType(propertySymbol.ContainingType))
            return;

        // Determine the suggested positive form
        var suggestedProperty = propertyName == "IsSome" ? "IsNone" : "IsSome";

        // Create and report the diagnostic
        var diagnostic = Diagnostic.Create(
            Rule, 
            negation.GetLocation(),
            suggestedProperty,
            propertyName);
            
        context.ReportDiagnostic(diagnostic);
    }
}