namespace FluentUnions.Errors;

/// <summary>
/// Provides pre-defined validation errors for string validation scenarios.
/// </summary>
/// <remarks>
/// This class contains static factory members and methods that create ValidationError instances
/// for comprehensive string validation failures. It covers common string validation scenarios
/// including length validation, pattern matching, content validation, and format validation
/// for specific string types like email addresses, URLs, and GUIDs.
/// </remarks>
public static class StringErrors
{
    /// <summary>
    /// Gets a validation error indicating that a string is not empty when it should be.
    /// </summary>
    /// <returns>
    /// A <see cref="ValidationError"/> with code "StringError.NotEmpty" and message "String must be empty."
    /// </returns>
    /// <remarks>
    /// Use this error when validation requires an empty string but a non-empty string was provided.
    /// </remarks>
    public static readonly ValidationError NotEmpty = new(
        "StringError.NotEmpty",
        "String must be empty.");

    /// <summary>
    /// Gets a validation error indicating that a string is empty when it should not be.
    /// </summary>
    /// <returns>
    /// A <see cref="ValidationError"/> with code "StringError.Empty" and message "String cannot be empty."
    /// </returns>
    /// <remarks>
    /// Use this error when validation requires a non-empty string but an empty string was provided.
    /// This is one of the most common string validation errors.
    /// </remarks>
    public static readonly ValidationError Empty = new(
        "StringError.Empty",
        "String cannot be empty.");

    /// <summary>
    /// Creates a validation error indicating that a string does not have the required exact length.
    /// </summary>
    /// <param name="length">The exact number of characters the string should have.</param>
    /// <returns>
    /// A <see cref="ValidationError"/> with code "StringError.InvalidLength" and a message indicating the required length.
    /// </returns>
    /// <remarks>
    /// Use this error when validation requires a string to have an exact number of characters.
    /// Common use cases include validation of fixed-length codes, postal codes, or identifiers.
    /// </remarks>
    public static ValidationError InvalidLength(int length) => new(
        "StringError.InvalidLength",
        $"String must have exactly {length} characters.");

    /// <summary>
    /// Creates a validation error indicating that a string is shorter than the minimum required length.
    /// </summary>
    /// <param name="length">The minimum length threshold.</param>
    /// <param name="inclusive">If true, the length must be at least the specified value; if false, it must be greater than the specified value.</param>
    /// <returns>
    /// A <see cref="ValidationError"/> with code "StringError.TooShort" and a message indicating the minimum length requirement.
    /// </returns>
    /// <remarks>
    /// Use this error when validation requires a string to meet a minimum length requirement.
    /// The inclusive parameter determines whether the exact length value satisfies the requirement.
    /// </remarks>
    public static ValidationError TooShort(int length, bool inclusive) => new(
        "StringError.TooShort",
        $"String must be {(inclusive ? "at least" : "longer than")} {length} characters.");

    /// <summary>
    /// Creates a validation error indicating that a string exceeds the maximum allowed length.
    /// </summary>
    /// <param name="length">The maximum length threshold.</param>
    /// <param name="inclusive">If true, the length must be at most the specified value; if false, it must be less than the specified value.</param>
    /// <returns>
    /// A <see cref="ValidationError"/> with code "StringError.TooLong" and a message indicating the maximum length requirement.
    /// </returns>
    /// <remarks>
    /// Use this error when validation requires a string to not exceed a maximum length.
    /// Common use cases include database field constraints or UI display limitations.
    /// </remarks>
    public static ValidationError TooLong(int length, bool inclusive) => new(
        "StringError.TooLong",
        $"String must be {(inclusive ? "at most" : "shorter than")} {length} characters.");

    /// <summary>
    /// Creates a validation error indicating that a string does not match the required pattern.
    /// </summary>
    /// <param name="pattern">The regular expression pattern the string should match.</param>
    /// <returns>
    /// A <see cref="ValidationError"/> with code "StringError.NotMatch" and a message indicating the required pattern.
    /// </returns>
    /// <remarks>
    /// Use this error when validation requires a string to match a specific regular expression pattern.
    /// The pattern parameter should be a valid regular expression.
    /// </remarks>
    public static ValidationError NotMatch(string pattern) => new(
        "StringError.NotMatch",
        $"String must match the pattern '{pattern}'.");

    /// <summary>
    /// Creates a validation error indicating that a string matches a forbidden pattern.
    /// </summary>
    /// <param name="pattern">The regular expression pattern the string should not match.</param>
    /// <returns>
    /// A <see cref="ValidationError"/> with code "StringError.Match" and a message indicating the forbidden pattern.
    /// </returns>
    /// <remarks>
    /// Use this error when validation requires a string to NOT match a specific pattern.
    /// Useful for blacklisting certain patterns or formats.
    /// </remarks>
    public static ValidationError Match(string pattern) => new(
        "StringError.Match",
        $"String cannot match the pattern '{pattern}'.");

    /// <summary>
    /// Creates a validation error indicating that a string does not contain the required substring.
    /// </summary>
    /// <param name="value">The substring that should be present in the string.</param>
    /// <returns>
    /// A <see cref="ValidationError"/> with code "StringError.NotContain" and a message indicating the required substring.
    /// </returns>
    /// <remarks>
    /// Use this error when validation requires a string to contain a specific substring.
    /// The search is typically case-sensitive unless otherwise specified.
    /// </remarks>
    public static ValidationError NotContain(string value) => new(
        "StringError.NotContain",
        $"String must contain '{value}'.");

    /// <summary>
    /// Creates a validation error indicating that a string contains a forbidden substring.
    /// </summary>
    /// <param name="value">The substring that should not be present in the string.</param>
    /// <returns>
    /// A <see cref="ValidationError"/> with code "StringError.Contain" and a message indicating the forbidden substring.
    /// </returns>
    /// <remarks>
    /// Use this error when validation requires a string to NOT contain a specific substring.
    /// Useful for preventing certain words, characters, or patterns within strings.
    /// </remarks>
    public static ValidationError Contain(string value) => new(
        "StringError.Contain",
        $"String cannot contain '{value}'.");

    /// <summary>
    /// Creates a validation error indicating that a string does not start with the required prefix.
    /// </summary>
    /// <param name="value">The prefix the string should start with.</param>
    /// <returns>
    /// A <see cref="ValidationError"/> with code "StringError.NotStartWith" and a message indicating the required prefix.
    /// </returns>
    /// <remarks>
    /// Use this error when validation requires a string to have a specific prefix.
    /// Common use cases include URL validation, code prefixes, or namespacing requirements.
    /// </remarks>
    public static ValidationError NotStartWith(string value) => new(
        "StringError.NotStartWith",
        $"String must start with '{value}'.");

    /// <summary>
    /// Creates a validation error indicating that a string starts with a forbidden prefix.
    /// </summary>
    /// <param name="value">The prefix the string should not start with.</param>
    /// <returns>
    /// A <see cref="ValidationError"/> with code "StringError.StartWith" and a message indicating the forbidden prefix.
    /// </returns>
    /// <remarks>
    /// Use this error when validation requires a string to NOT start with a specific prefix.
    /// Useful for security validations or format restrictions.
    /// </remarks>
    public static ValidationError StartWith(string value) => new(
        "StringError.StartWith",
        $"String cannot start with '{value}'.");

    /// <summary>
    /// Creates a validation error indicating that a string does not end with the required suffix.
    /// </summary>
    /// <param name="value">The suffix the string should end with.</param>
    /// <returns>
    /// A <see cref="ValidationError"/> with code "StringError.NotEndWith" and a message indicating the required suffix.
    /// </returns>
    /// <remarks>
    /// Use this error when validation requires a string to have a specific suffix.
    /// Common use cases include file extension validation or domain name requirements.
    /// </remarks>
    public static ValidationError NotEndWith(string value) => new(
        "StringError.NotEndWith",
        $"String must end with '{value}'.");

    /// <summary>
    /// Creates a validation error indicating that a string ends with a forbidden suffix.
    /// </summary>
    /// <param name="value">The suffix the string should not end with.</param>
    /// <returns>
    /// A <see cref="ValidationError"/> with code "StringError.EndWith" and a message indicating the forbidden suffix.
    /// </returns>
    /// <remarks>
    /// Use this error when validation requires a string to NOT end with a specific suffix.
    /// Useful for preventing certain file extensions or format restrictions.
    /// </remarks>
    public static ValidationError EndWith(string value) => new(
        "StringError.EndWith",
        $"String cannot end with '{value}'.");

    /// <summary>
    /// Gets a validation error indicating that a string consists only of white-space characters when it should not.
    /// </summary>
    /// <returns>
    /// A <see cref="ValidationError"/> with code "StringError.WhiteSpace" and message "String cannot be empty or consist only of white-space characters."
    /// </returns>
    /// <remarks>
    /// Use this error when validation requires a string with non-whitespace content but only whitespace was provided.
    /// </remarks>
    public static readonly ValidationError WhiteSpace = new(
        "StringError.WhiteSpace",
        "String cannot be empty or consist only of white-space characters.");

    /// <summary>
    /// Gets a validation error indicating that a string contains non-whitespace characters when it should not.
    /// </summary>
    /// <returns>
    /// A <see cref="ValidationError"/> with code "StringError.NotWhiteSpace" and message "String must be empty or consist only of white-space characters."
    /// </returns>
    /// <remarks>
    /// Use this error when validation requires an empty string or whitespace-only content but non-whitespace characters were found.
    /// </remarks>
    public static readonly ValidationError NotWhiteSpace = new(
        "StringError.NotWhiteSpace",
        "String must be empty or consist only of white-space characters.");

    /// <summary>
    /// Gets a validation error indicating that a string is not a valid email address.
    /// </summary>
    /// <returns>
    /// A <see cref="ValidationError"/> with code "StringError.InvalidEmail" and message "String must be a valid email address."
    /// </returns>
    /// <remarks>
    /// Use this error when email validation fails. The validation uses RFC 5322 simplified pattern.
    /// </remarks>
    public static readonly ValidationError InvalidEmail = new(
        "StringError.InvalidEmail",
        "String must be a valid email address.");

    /// <summary>
    /// Gets a validation error indicating that a string is not a valid URL.
    /// </summary>
    /// <returns>
    /// A <see cref="ValidationError"/> with code "StringError.InvalidUrl" and message "String must be a valid URL."
    /// </returns>
    /// <remarks>
    /// Use this error when URL validation fails. Supports http(s), ftp(s) schemes.
    /// </remarks>
    public static readonly ValidationError InvalidUrl = new(
        "StringError.InvalidUrl",
        "String must be a valid URL.");

    /// <summary>
    /// Gets a validation error indicating that a string is not a valid phone number.
    /// </summary>
    /// <returns>
    /// A <see cref="ValidationError"/> with code "StringError.InvalidPhoneNumber" and message "String must be a valid E.164 phone number format."
    /// </returns>
    /// <remarks>
    /// Use this error when phone number validation fails. Expects E.164 international format.
    /// </remarks>
    public static readonly ValidationError InvalidPhoneNumber = new(
        "StringError.InvalidPhoneNumber",
        "String must be a valid E.164 phone number format.");

    /// <summary>
    /// Gets a validation error indicating that a string is not a valid GUID.
    /// </summary>
    /// <returns>
    /// A <see cref="ValidationError"/> with code "StringError.InvalidGuid" and message "String must be a valid GUID."
    /// </returns>
    /// <remarks>
    /// Use this error when GUID/UUID validation fails. Accepts standard formats with or without hyphens.
    /// </remarks>
    public static readonly ValidationError InvalidGuid = new(
        "StringError.InvalidGuid",
        "String must be a valid GUID.");

    /// <summary>
    /// Gets a validation error indicating that a string is not a valid IP address.
    /// </summary>
    /// <returns>
    /// A <see cref="ValidationError"/> with code "StringError.InvalidIpAddress" and message "String must be a valid IP address."
    /// </returns>
    /// <remarks>
    /// Use this error when IP address validation fails. Supports both IPv4 and IPv6 formats.
    /// </remarks>
    public static readonly ValidationError InvalidIpAddress = new(
        "StringError.InvalidIpAddress",
        "String must be a valid IP address.");

    /// <summary>
    /// Gets a validation error indicating that a string is not alphanumeric.
    /// </summary>
    public static readonly ValidationError NotAlphanumeric = new(
        "StringError.NotAlphanumeric",
        "String must contain only alphanumeric characters.");

    /// <summary>
    /// Gets a validation error indicating that a string is not alphabetic.
    /// </summary>
    public static readonly ValidationError NotAlpha = new(
        "StringError.NotAlpha",
        "String must contain only alphabetic characters.");

    /// <summary>
    /// Gets a validation error indicating that a string is not numeric.
    /// </summary>
    public static readonly ValidationError NotNumeric = new(
        "StringError.NotNumeric",
        "String must contain only numeric characters.");

    /// <summary>
    /// Gets a validation error indicating that a string is not valid Base64.
    /// </summary>
    public static readonly ValidationError InvalidBase64 = new(
        "StringError.InvalidBase64",
        "String must be valid Base64 encoded.");

    /// <summary>
    /// Creates a validation error indicating that a string does not contain the required substring (case-insensitive).
    /// </summary>
    public static ValidationError NotContainIgnoreCase(string value) => new(
        "StringError.NotContainIgnoreCase",
        $"String must contain '{value}' (case-insensitive).");

    /// <summary>
    /// Creates a validation error indicating that a string contains a forbidden substring (case-insensitive).
    /// </summary>
    public static ValidationError ContainIgnoreCase(string value) => new(
        "StringError.ContainIgnoreCase",
        $"String cannot contain '{value}' (case-insensitive).");

    /// <summary>
    /// Creates a validation error indicating that a string does not start with the required prefix (case-insensitive).
    /// </summary>
    public static ValidationError NotStartWithIgnoreCase(string value) => new(
        "StringError.NotStartWithIgnoreCase",
        $"String must start with '{value}' (case-insensitive).");

    /// <summary>
    /// Creates a validation error indicating that a string starts with a forbidden prefix (case-insensitive).
    /// </summary>
    public static ValidationError StartWithIgnoreCase(string value) => new(
        "StringError.StartWithIgnoreCase",
        $"String cannot start with '{value}' (case-insensitive).");

    /// <summary>
    /// Creates a validation error indicating that a string does not end with the required suffix (case-insensitive).
    /// </summary>
    public static ValidationError NotEndWithIgnoreCase(string value) => new(
        "StringError.NotEndWithIgnoreCase",
        $"String must end with '{value}' (case-insensitive).");

    /// <summary>
    /// Creates a validation error indicating that a string ends with a forbidden suffix (case-insensitive).
    /// </summary>
    public static ValidationError EndWithIgnoreCase(string value) => new(
        "StringError.EndWithIgnoreCase",
        $"String cannot end with '{value}' (case-insensitive).");

    /// <summary>
    /// Gets a validation error indicating that a string does not include at least one letter.
    /// </summary>
    public static readonly ValidationError MissingLetter = new(
        "StringError.MissingLetter",
        "String must include at least one letter.");

    /// <summary>
    /// Gets a validation error indicating that a string does not include at least one digit.
    /// </summary>
    public static readonly ValidationError MissingDigit = new(
        "StringError.MissingDigit",
        "String must include at least one digit.");

    /// <summary>
    /// Gets a validation error indicating that a string does not include at least one white-space character.
    /// </summary>
    public static readonly ValidationError MissingWhiteSpace = new(
        "StringError.MissingWhiteSpace",
        "String must include at least one white-space character.");

    /// <summary>
    /// Gets a validation error indicating that a string does not include at least one uppercase letter.
    /// </summary>
    public static readonly ValidationError MissingUpper = new(
        "StringError.MissingUpper",
        "String must include at least one uppercase letter.");

    /// <summary>
    /// Gets a validation error indicating that a string does not include at least one lowercase letter.
    /// </summary>
    public static readonly ValidationError MissingLower = new(
        "StringError.MissingLower",
        "String must include at least one lowercase letter.");

    /// <summary>
    /// Gets a validation error indicating that a string does not include at least one punctuation character.
    /// </summary>
    public static readonly ValidationError MissingPunctuation = new(
        "StringError.MissingPunctuation",
        "String must include at least one punctuation character.");

    /// <summary>
    /// Gets a validation error indicating that a string does not include at least one letter or digit.
    /// </summary>
    public static readonly ValidationError MissingLetterOrDigit = new(
        "StringError.MissingLetterOrDigit",
        "String must include at least one letter or digit.");

    /// <summary>
    /// Gets a validation error indicating that a string does not include at least one symbol character.
    /// </summary>
    public static readonly ValidationError MissingSymbol = new(
        "StringError.MissingSymbol",
        "String must include at least one symbol character.");

    /// <summary>
    /// Gets a validation error indicating that a string does not include at least one special character (punctuation or symbol).
    /// </summary>
    public static readonly ValidationError MissingSpecial = new(
        "StringError.MissingSpecial",
        "String must include at least one special character.");
}
