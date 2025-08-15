using FluentUnions.Errors;

namespace FluentUnions;

/// <summary>Provides pre-defined validation predicates for char values in <see cref="Result{T}"/> types.</summary>
public static partial class EnsureBuilderExtensions
{
    /// <summary>
    /// Ensures that the char value is a letter.
    /// </summary>
    /// <param name="ensure">The ensure builder for the char value.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the value is a letter.</returns>
    public static Result<char> Letter(
        in this EnsureBuilder<char> ensure,
        Error? error = null) =>
        ensure.Satisfies(char.IsLetter, error ?? CharErrors.NotLetter);

    /// <summary>
    /// Ensures that the char value is a digit.
    /// </summary>
    /// <param name="ensure">The ensure builder for the char value.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the value is a digit.</returns>
    public static Result<char> Digit(
        in this EnsureBuilder<char> ensure,
        Error? error = null) =>
        ensure.Satisfies(char.IsDigit, error ?? CharErrors.NotDigit);

    /// <summary>
    /// Ensures that the char value is a white-space character.
    /// </summary>
    /// <param name="ensure">The ensure builder for the char value.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the value is white-space.</returns>
    public static Result<char> WhiteSpace(
        in this EnsureBuilder<char> ensure,
        Error? error = null) =>
        ensure.Satisfies(char.IsWhiteSpace, error ?? CharErrors.NotWhiteSpace);

    /// <summary>
    /// Ensures that the char value is an uppercase letter.
    /// </summary>
    /// <param name="ensure">The ensure builder for the char value.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the value is uppercase.</returns>
    public static Result<char> Upper(
        in this EnsureBuilder<char> ensure,
        Error? error = null) =>
        ensure.Satisfies(char.IsUpper, error ?? CharErrors.NotUpper);

    /// <summary>
    /// Ensures that the char value is a lowercase letter.
    /// </summary>
    /// <param name="ensure">The ensure builder for the char value.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the value is lowercase.</returns>
    public static Result<char> Lower(
        in this EnsureBuilder<char> ensure,
        Error? error = null) =>
        ensure.Satisfies(char.IsLower, error ?? CharErrors.NotLower);

    /// <summary>
    /// Ensures that the char value is a punctuation mark.
    /// </summary>
    /// <param name="ensure">The ensure builder for the char value.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the value is punctuation.</returns>
    public static Result<char> Punctuation(
        in this EnsureBuilder<char> ensure,
        Error? error = null) =>
        ensure.Satisfies(char.IsPunctuation, error ?? CharErrors.NotPunctuation);

    /// <summary>
    /// Ensures that the char value is a letter or digit.
    /// </summary>
    /// <param name="ensure">The ensure builder for the char value.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the value is a letter or digit.</returns>
    public static Result<char> LetterOrDigit(
        in this EnsureBuilder<char> ensure,
        Error? error = null) =>
        ensure.Satisfies(char.IsLetterOrDigit, error ?? CharErrors.NotLetterOrDigit);

    /// <summary>
    /// Ensures that the char value is a symbol character.
    /// </summary>
    /// <param name="ensure">The ensure builder for the char value.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the value is a symbol.</returns>
    public static Result<char> Symbol(
        in this EnsureBuilder<char> ensure,
        Error? error = null) =>
        ensure.Satisfies(char.IsSymbol, error ?? CharErrors.NotSymbol);

    /// <summary>
    /// Ensures that the char value is a special character (punctuation or symbol).
    /// </summary>
    /// <param name="ensure">The ensure builder for the char value.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the value is a special character.</returns>
    public static Result<char> Special(
            in this EnsureBuilder<char> ensure,
            Error? error = null) =>
                ensure.Satisfies(c => char.IsPunctuation(c) || char.IsSymbol(c), error ?? CharErrors.NotSpecial);

}
