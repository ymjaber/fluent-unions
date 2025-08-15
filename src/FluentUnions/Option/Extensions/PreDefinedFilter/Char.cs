using System.Runtime.CompilerServices;

namespace FluentUnions;

/// <summary>Provides pre-defined filter methods for char values in <see cref="Option{T}"/> types.</summary>
public static partial class FilterBuilderExtensions
{
    /// <summary>
    /// Filters options where the char value is a letter.
    /// </summary>
    /// <param name="filter">The filter builder for the char value.</param>
    /// <returns>An option that validates the value is a letter.</returns>
    public static Option<char> Letter(in this FilterBuilder<char> filter) =>
        filter.Satisfies(char.IsLetter);

    /// <summary>
    /// Filters options where the char value is a digit.
    /// </summary>
    /// <param name="filter">The filter builder for the char value.</param>
    /// <returns>An option that validates the value is a digit.</returns>
    public static Option<char> Digit(in this FilterBuilder<char> filter) =>
        filter.Satisfies(char.IsDigit);

    /// <summary>
    /// Filters options where the char value is a white-space character.
    /// </summary>
    /// <param name="filter">The filter builder for the char value.</param>
    /// <returns>An option that validates the value is white-space.</returns>
    public static Option<char> WhiteSpace(in this FilterBuilder<char> filter) =>
        filter.Satisfies(char.IsWhiteSpace);

    /// <summary>
    /// Filters options where the char value is an uppercase letter.
    /// </summary>
    /// <param name="filter">The filter builder for the char value.</param>
    /// <returns>An option that validates the value is uppercase.</returns>
    public static Option<char> Upper(in this FilterBuilder<char> filter) =>
        filter.Satisfies(char.IsUpper);

    /// <summary>
    /// Filters options where the char value is a lowercase letter.
    /// </summary>
    /// <param name="filter">The filter builder for the char value.</param>
    /// <returns>An option that validates the value is lowercase.</returns>
    public static Option<char> Lower(in this FilterBuilder<char> filter) =>
        filter.Satisfies(char.IsLower);

    /// <summary>
    /// Filters options where the char value is a punctuation mark.
    /// </summary>
    /// <param name="filter">The filter builder for the char value.</param>
    /// <returns>An option that validates the value is punctuation.</returns>
    public static Option<char> Punctuation(in this FilterBuilder<char> filter) =>
        filter.Satisfies(char.IsPunctuation);

    /// <summary>
    /// Filters options where the char value is a letter or digit.
    /// </summary>
    /// <param name="filter">The filter builder for the char value.</param>
    /// <returns>An option that validates the value is a letter or digit.</returns>
    public static Option<char> LetterOrDigit(in this FilterBuilder<char> filter) =>
        filter.Satisfies(char.IsLetterOrDigit);

    /// <summary>
    /// Filters options where the char value is a symbol character.
    /// </summary>
    /// <param name="filter">The filter builder for the char value.</param>
    /// <returns>An option that validates the value is a symbol.</returns>
    public static Option<char> Symbol(in this FilterBuilder<char> filter) =>
        filter.Satisfies(char.IsSymbol);

    /// <summary>
    /// Filters options where the char value is a special character (punctuation or symbol).
    /// </summary>
    /// <param name="filter">The filter builder for the char value.</param>
    /// <returns>An option that validates the value is a special character.</returns>
    public static Option<char> Special(in this FilterBuilder<char> filter) =>
        filter.Satisfies(c => char.IsPunctuation(c) || char.IsSymbol(c));
}
