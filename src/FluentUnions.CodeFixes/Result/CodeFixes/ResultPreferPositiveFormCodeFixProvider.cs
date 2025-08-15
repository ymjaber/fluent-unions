using System.Collections.Immutable;
using System.Composition;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Editing;
using FluentUnions.Analyzers.Common;

namespace FluentUnions.CodeFixes.Result.CodeFixes;

/// <summary>
/// Code fix provider for FU0106 that converts negated Result property forms to their positive equivalents.
/// </summary>
/// <remarks>
/// This code fix provider transforms:
/// - !result.IsSuccess → result.IsFailure
/// - !result.IsFailure → result.IsSuccess
/// 
/// The fix preserves all formatting and trivia to maintain code style consistency.
/// </remarks>
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(ResultPreferPositiveFormCodeFixProvider)), Shared]
public class ResultPreferPositiveFormCodeFixProvider : CodeFixProvider
{
    /// <summary>
    /// Gets the diagnostic IDs that this code fix provider can fix.
    /// </summary>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => 
        ImmutableArray.Create(DiagnosticIds.ResultPreferPositiveForm);

    /// <summary>
    /// Gets a value indicating whether this provider can return a fix all provider.
    /// </summary>
    public sealed override FixAllProvider GetFixAllProvider() => 
        WellKnownFixAllProviders.BatchFixer;

    /// <summary>
    /// Registers code fixes for the diagnostics reported by the analyzer.
    /// </summary>
    /// <param name="context">The code fix context containing diagnostic and document information.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public sealed override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        if (root == null)
            return;

        var diagnostic = context.Diagnostics.First();
        var diagnosticSpan = diagnostic.Location.SourceSpan;

        // Find the negation expression
        var negation = root.FindToken(diagnosticSpan.Start).Parent?.AncestorsAndSelf()
            .OfType<PrefixUnaryExpressionSyntax>()
            .FirstOrDefault(n => n.IsKind(SyntaxKind.LogicalNotExpression));

        if (negation?.Operand is not MemberAccessExpressionSyntax memberAccess)
            return;

        var propertyName = memberAccess.Name.Identifier.Text;
        var suggestedProperty = propertyName == "IsSuccess" ? "IsFailure" : "IsSuccess";

        var title = $"Use '{suggestedProperty}' instead of '!{propertyName}'";

        context.RegisterCodeFix(
            CodeAction.Create(
                title: title,
                createChangedDocument: c => ReplaceWithPositiveFormAsync(
                    context.Document, 
                    negation, 
                    memberAccess, 
                    suggestedProperty, 
                    c),
                equivalenceKey: title),
            diagnostic);
    }

    /// <summary>
    /// Replaces the negated property access with its positive form.
    /// </summary>
    /// <param name="document">The document to modify.</param>
    /// <param name="negation">The negation expression to replace.</param>
    /// <param name="memberAccess">The member access expression being negated.</param>
    /// <param name="newPropertyName">The name of the positive property to use.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The modified document.</returns>
    private static async Task<Document> ReplaceWithPositiveFormAsync(
        Document document,
        PrefixUnaryExpressionSyntax negation,
        MemberAccessExpressionSyntax memberAccess,
        string newPropertyName,
        CancellationToken cancellationToken)
    {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        if (root == null)
            return document;

        // Create the new member access with the positive property
        var newMemberAccess = memberAccess.WithName(
            SyntaxFactory.IdentifierName(newPropertyName)
                .WithTriviaFrom(memberAccess.Name));

        // Replace the entire negation expression with the new member access
        // Preserve leading and trailing trivia
        var newExpression = newMemberAccess
            .WithLeadingTrivia(negation.GetLeadingTrivia())
            .WithTrailingTrivia(negation.GetTrailingTrivia());

        var newRoot = root.ReplaceNode(negation, newExpression);
        return document.WithSyntaxRoot(newRoot);
    }
}