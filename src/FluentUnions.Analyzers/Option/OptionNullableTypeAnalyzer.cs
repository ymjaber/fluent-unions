using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using FluentUnions.Analyzers.Common;

namespace FluentUnions.Analyzers.Option;

/// <summary>
/// Analyzer that detects usage of Option with nullable reference types (Option&lt;T?&gt;).
/// </summary>
/// <remarks>
/// This analyzer warns when Option is used with nullable reference types, which is redundant
/// since Option itself represents the concept of nullable values. Using Option&lt;string?&gt;
/// instead of Option&lt;string&gt; adds unnecessary complexity and confusion.
/// 
/// Example of code that triggers this diagnostic:
/// <code>
/// Option&lt;string?&gt; option = Option.Some("value");  // Warning: Use Option&lt;string&gt; instead
/// </code>
/// 
/// Suggested improvement:
/// <code>
/// Option&lt;string&gt; option = Option.Some("value");
/// </code>
/// </remarks>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class OptionNullableTypeAnalyzer : DiagnosticAnalyzer
{
    /// <summary>
    /// The diagnostic descriptor for Option with nullable type usage.
    /// </summary>
    /// <remarks>
    /// This rule produces a warning FU0009 when Option is used with nullable reference types.
    /// The warning helps maintain consistency and clarity in the codebase.
    /// </remarks>
    private static readonly DiagnosticDescriptor Rule = new(
        id: DiagnosticIds.OptionNullableType,
        title: "Avoid using Option with nullable reference types",
        messageFormat: "Option<{0}> should not use nullable reference type. Use Option<{1}> instead.",
        category: Categories.Usage,
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: "Option already represents nullable values. Using Option with nullable reference types (T?) is redundant and should be avoided.");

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
        
        // Register for generic name syntax to catch Option<T?> usage
        context.RegisterSyntaxNodeAction(AnalyzeGenericName, SyntaxKind.GenericName);
        
        // Register for variable declarations to catch implicit Option<T?> usage
        context.RegisterSyntaxNodeAction(AnalyzeVariableDeclaration, SyntaxKind.VariableDeclaration);
    }

    /// <summary>
    /// Analyzes generic name syntax nodes to detect Option with nullable types.
    /// </summary>
    /// <param name="context">The syntax node analysis context.</param>
    private static void AnalyzeGenericName(SyntaxNodeAnalysisContext context)
    {
        var genericName = (GenericNameSyntax)context.Node;
        
        // Check if this is an Option type
        if (genericName.Identifier.Text != "Option")
            return;
            
        var symbolInfo = context.SemanticModel.GetSymbolInfo(genericName);
        if (symbolInfo.Symbol is not INamedTypeSymbol typeSymbol)
            return;
            
        if (!SymbolHelpers.IsOptionType(typeSymbol))
            return;
            
        // Check if the type argument is nullable
        if (typeSymbol.TypeArguments.Length != 1)
            return;
            
        var typeArgument = typeSymbol.TypeArguments[0];
        
        // Check for nullable reference types (string?)
        if (typeArgument.NullableAnnotation == NullableAnnotation.Annotated)
        {
            var nullableTypeName = typeArgument.ToDisplayString();
            var nonNullableTypeName = typeArgument.WithNullableAnnotation(NullableAnnotation.NotAnnotated).ToDisplayString();
            
            var diagnostic = Diagnostic.Create(
                Rule,
                genericName.GetLocation(),
                nullableTypeName,
                nonNullableTypeName);
                
            context.ReportDiagnostic(diagnostic);
            return;
        }
        
        // Check for nullable value types (int?, Nullable<int>)
        if (IsNullableValueType(typeArgument, out var underlyingType))
        {
            var nullableTypeName = typeArgument.ToDisplayString();
            var nonNullableTypeName = underlyingType!.ToDisplayString();
            
            var diagnostic = Diagnostic.Create(
                Rule,
                genericName.GetLocation(),
                nullableTypeName,
                nonNullableTypeName);
                
            context.ReportDiagnostic(diagnostic);
        }
    }
    
    /// <summary>
    /// Analyzes variable declarations to detect Option with nullable types.
    /// </summary>
    /// <param name="context">The syntax node analysis context.</param>
    private static void AnalyzeVariableDeclaration(SyntaxNodeAnalysisContext context)
    {
        var variableDeclaration = (VariableDeclarationSyntax)context.Node;
        
        // Get the type of the variable
        var typeInfo = context.SemanticModel.GetTypeInfo(variableDeclaration.Type);
        if (typeInfo.Type is not INamedTypeSymbol namedType)
            return;
            
        if (!SymbolHelpers.IsOptionType(namedType))
            return;
            
        // Check if the type argument is nullable
        if (namedType.TypeArguments.Length != 1)
            return;
            
        var typeArgument = namedType.TypeArguments[0];
        
        // Check for nullable reference types (string?)
        if (typeArgument.NullableAnnotation == NullableAnnotation.Annotated)
        {
            var nullableTypeName = typeArgument.ToDisplayString();
            var nonNullableTypeName = typeArgument.WithNullableAnnotation(NullableAnnotation.NotAnnotated).ToDisplayString();
            
            var diagnostic = Diagnostic.Create(
                Rule,
                variableDeclaration.Type.GetLocation(),
                nullableTypeName,
                nonNullableTypeName);
                
            context.ReportDiagnostic(diagnostic);
            return;
        }
        
        // Check for nullable value types (int?, Nullable<int>)
        if (IsNullableValueType(typeArgument, out var underlyingType))
        {
            var nullableTypeName = typeArgument.ToDisplayString();
            var nonNullableTypeName = underlyingType!.ToDisplayString();
            
            var diagnostic = Diagnostic.Create(
                Rule,
                variableDeclaration.Type.GetLocation(),
                nullableTypeName,
                nonNullableTypeName);
                
            context.ReportDiagnostic(diagnostic);
        }
    }
    
    /// <summary>
    /// Determines if a type is a nullable value type (Nullable&lt;T&gt;).
    /// </summary>
    /// <param name="type">The type to check.</param>
    /// <param name="underlyingType">The underlying non-nullable type if the type is nullable.</param>
    /// <returns>True if the type is a nullable value type; otherwise, false.</returns>
    private static bool IsNullableValueType(ITypeSymbol type, out ITypeSymbol? underlyingType)
    {
        underlyingType = null;
        
        if (type is not INamedTypeSymbol namedType)
            return false;
            
        // Check if it's System.Nullable<T>
        if (namedType.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T)
        {
            underlyingType = namedType.TypeArguments[0];
            return true;
        }
        
        return false;
    }
}