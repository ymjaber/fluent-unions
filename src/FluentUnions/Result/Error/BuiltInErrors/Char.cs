namespace FluentUnions.Errors;

/// <summary>
/// Provides pre-defined validation errors for char validation scenarios.
/// </summary>
public static class CharErrors
{
    /// <summary>
    /// Gets a validation error indicating that a char is not a letter when it should be.
    /// </summary>
    public static readonly ValidationError NotLetter = new(
        "CharError.NotLetter",
        "Character must be a letter.");

    /// <summary>
    /// Gets a validation error indicating that a char is not a digit when it should be.
    /// </summary>
    public static readonly ValidationError NotDigit = new(
        "CharError.NotDigit",
        "Character must be a digit.");

    /// <summary>
    /// Gets a validation error indicating that a char is not white-space when it should be.
    /// </summary>
    public static readonly ValidationError NotWhiteSpace = new(
        "CharError.NotWhiteSpace",
        "Character must be white-space.");

    /// <summary>
    /// Gets a validation error indicating that a char is not uppercase when it should be.
    /// </summary>
    public static readonly ValidationError NotUpper = new(
        "CharError.NotUpper",
        "Character must be uppercase.");

    /// <summary>
    /// Gets a validation error indicating that a char is not lowercase when it should be.
    /// </summary>
    public static readonly ValidationError NotLower = new(
        "CharError.NotLower",
        "Character must be lowercase.");

    /// <summary>
    /// Gets a validation error indicating that a char is not punctuation when it should be.
    /// </summary>
    public static readonly ValidationError NotPunctuation = new(
        "CharError.NotPunctuation",
        "Character must be punctuation.");

    /// <summary>
    /// Gets a validation error indicating that a char is not a letter or digit when it should be.
    /// </summary>
    public static readonly ValidationError NotLetterOrDigit = new(
        "CharError.NotLetterOrDigit",
        "Character must be a letter or digit.");

    /// <summary>
    /// Gets a validation error indicating that a char is not a symbol when it should be.
    /// </summary>
    public static readonly ValidationError NotSymbol = new(
        "CharError.NotSymbol",
        "Character must be a symbol.");

    /// <summary>
    /// Gets a validation error indicating that a char is not a special character when it should be.
    /// </summary>
    public static readonly ValidationError NotSpecial = new(
        "CharError.NotSpecial",
        "Character must be a special character.");
}
