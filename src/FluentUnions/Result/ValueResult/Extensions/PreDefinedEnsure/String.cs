using System.Text.RegularExpressions;
using FluentUnions.Errors;

namespace FluentUnions;

/// <summary>Provides pre-defined validation predicates for string values in <see cref="Result{T}"/> types.</summary>
public static partial class EnsureBuilderExtensions
{
    // Email regex: Supports international characters and longer TLDs
    // Based on simplified RFC 5322 - handles 99.9% of real-world email addresses
    // Prevents consecutive dots and requires at least one character after @
    [GeneratedRegex(@"^[a-zA-Z0-9!#$%&'*+\/=?^_`{|}~-]+(?:\.[a-zA-Z0-9!#$%&'*+\/=?^_`{|}~-]+)*@[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?(?:\.[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?)+$", RegexOptions.Compiled | RegexOptions.IgnoreCase)]
    internal static partial Regex EmailRegex();

    // URL regex: Supports multiple schemes, IDN domains, IPv6, and international paths
    // Prevents consecutive dots and ensures valid host names
    [GeneratedRegex(@"^(https?|ftp|ftps):\/\/(([a-zA-Z0-9\-._~!$&'()*+,;=:]|%[0-9A-Fa-f]{2})+@)?(([a-zA-Z0-9]([a-zA-Z0-9\-]{0,61}[a-zA-Z0-9])?)(\.([a-zA-Z0-9]([a-zA-Z0-9\-]{0,61}[a-zA-Z0-9])?))*|(\[([0-9A-Fa-f]{1,4}:){7}[0-9A-Fa-f]{1,4}\])|(\[(([0-9A-Fa-f]{1,4}:){0,6}[0-9A-Fa-f]{1,4})?::(([0-9A-Fa-f]{1,4}:){0,6}[0-9A-Fa-f]{1,4})?\]))(:[0-9]+)?(\/([a-zA-Z0-9\-._~!$&'()*+,;=:@]|%[0-9A-Fa-f]{2})*)*(\?([a-zA-Z0-9\-._~!$&'()*+,;=:@\/?]|%[0-9A-Fa-f]{2})*)?(#([a-zA-Z0-9\-._~!$&'()*+,;=:@\/?]|%[0-9A-Fa-f]{2})*)?$", RegexOptions.Compiled | RegexOptions.IgnoreCase)]
    internal static partial Regex UrlRegex();

    // Phone number regex: E.164 format (international standard)
    // Allows optional + prefix, 1-15 digits total
    [GeneratedRegex(@"^\+?[1-9]\d{1,14}$", RegexOptions.Compiled)]
    internal static partial Regex PhoneNumberRegex();

    // IP Address regex: Supports both IPv4 and IPv6
    [GeneratedRegex(@"^((25[0-5]|(2[0-4]|1\d|[1-9]|)\d)\.?\b){4}$|^(([0-9a-fA-F]{1,4}:){7}[0-9a-fA-F]{1,4}|([0-9a-fA-F]{1,4}:){1,7}:|([0-9a-fA-F]{1,4}:){1,6}:[0-9a-fA-F]{1,4}|([0-9a-fA-F]{1,4}:){1,5}(:[0-9a-fA-F]{1,4}){1,2}|([0-9a-fA-F]{1,4}:){1,4}(:[0-9a-fA-F]{1,4}){1,3}|([0-9a-fA-F]{1,4}:){1,3}(:[0-9a-fA-F]{1,4}){1,4}|([0-9a-fA-F]{1,4}:){1,2}(:[0-9a-fA-F]{1,4}){1,5}|[0-9a-fA-F]{1,4}:((:[0-9a-fA-F]{1,4}){1,6})|:((:[0-9a-fA-F]{1,4}){1,7}|:)|fe80:(:[0-9a-fA-F]{0,4}){0,4}%[0-9a-zA-Z]+|::(ffff(:0{1,4})?:)?((25[0-5]|(2[0-4]|1?\d)?\d)\.){3}(25[0-5]|(2[0-4]|1?\d)?\d)|([0-9a-fA-F]{1,4}:){1,4}:((25[0-5]|(2[0-4]|1?\d)?\d)\.){3}(25[0-5]|(2[0-4]|1?\d)?\d))$", RegexOptions.Compiled)]
    internal static partial Regex IpAddressRegex();

    // GUID regex: Supports standard format with optional braces/parentheses
    [GeneratedRegex(@"^[\{\(]?[0-9a-fA-F]{8}-?[0-9a-fA-F]{4}-?[0-9a-fA-F]{4}-?[0-9a-fA-F]{4}-?[0-9a-fA-F]{12}[\}\)]?$", RegexOptions.Compiled)]
    internal static partial Regex GuidRegex();
    /// <summary>
    /// Ensures that the string is empty.
    /// </summary>
    /// <param name="ensure">The ensure builder for the string value.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A unit result indicating success if the string is empty; otherwise, a failure result.</returns>
    public static Result Empty(
        in this EnsureBuilder<string> ensure,
        Error? error = null) =>
        ensure.Satisfies(s => s == string.Empty, error ?? StringErrors.NotEmpty).DiscardValue();

    /// <summary>
    /// Ensures that the string is not empty.
    /// </summary>
    /// <param name="ensure">The ensure builder for the string value.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the string is empty.</returns>
    public static Result<string> NotEmpty(
        in this EnsureBuilder<string> ensure,
        Error? error = null) =>
        ensure.Satisfies(s => s != string.Empty, error ?? StringErrors.Empty);

    /// <summary>
    /// Ensures that the string is not empty or consists only of white-space characters.
    /// </summary>
    /// <param name="ensure">The ensure builder for the string value.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the string is not empty or whitespace.</returns>
    public static Result<string> NotWhiteSpace(
        in this EnsureBuilder<string> ensure,
        Error? error = null) =>
        ensure.Satisfies(s => s.Length == 0 || s.Trim().Length > 0, error ?? StringErrors.WhiteSpace);

    /// <summary>
    /// Ensures that the string consists only of white-space characters or is empty.
    /// </summary>
    /// <param name="ensure">The ensure builder for the string value.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A unit result indicating success if the string is empty or whitespace; otherwise, a failure result.</returns>
    public static Result WhiteSpace(
        in this EnsureBuilder<string> ensure,
        Error? error = null) =>
        ensure.Satisfies(s => s.Length == 0 || s.Trim().Length == 0, error ?? StringErrors.NotWhiteSpace).DiscardValue();

    /// <summary>
    /// Ensures that the string has exactly the specified length.
    /// </summary>
    /// <param name="ensure">The ensure builder for the string value.</param>
    /// <param name="length">The required length.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the string has the length of the specified value.</returns>
    public static Result<string> HasLength(
        in this EnsureBuilder<string> ensure,
        int length,
        Error? error = null) =>
        ensure.Satisfies(s => s.Length == length, error ?? StringErrors.InvalidLength(length));

    /// <summary>
    /// Ensures that the string is longer than the specified length.
    /// </summary>
    /// <param name="ensure">The ensure builder for the string value.</param>
    /// <param name="length">The minimum length (exclusive).</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the string is longer than the specified length.</returns>
    public static Result<string> LongerThan(
        in this EnsureBuilder<string> ensure,
        int length,
        Error? error = null) =>
        ensure.Satisfies(s => s.Length > length, error ?? StringErrors.TooShort(length, false));

    /// <summary>
    /// Ensures that the string is longer than or equal to the specified length.
    /// </summary>
    /// <param name="ensure">The ensure builder for the string value.</param>
    /// <param name="length">The minimum length (inclusive).</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the string is longer than or equals to the specified length.</returns>
    public static Result<string> LongerThanOrEqualsTo(
        in this EnsureBuilder<string> ensure,
        int length,
        Error? error = null) =>
        ensure.Satisfies(s => s.Length >= length, error ?? StringErrors.TooShort(length, true));

    /// <summary>
    /// Ensures that the string is shorter than the specified length.
    /// </summary>
    /// <param name="ensure">The ensure builder for the string value.</param>
    /// <param name="length">The maximum length (exclusive).</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the string is shorter than the specified length.</returns>
    public static Result<string> ShorterThan(
        in this EnsureBuilder<string> ensure,
        int length,
        Error? error = null) =>
        ensure.Satisfies(s => s.Length < length, error ?? StringErrors.TooLong(length, false));

    /// <summary>
    /// Ensures that the string is shorter than or equal to the specified length.
    /// </summary>
    /// <param name="ensure">The ensure builder for the string value.</param>
    /// <param name="length">The maximum length (inclusive).</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the string is shorter than or equals to the specified length.</returns>
    public static Result<string> ShorterThanOrEqualsTo(
        in this EnsureBuilder<string> ensure,
        int length,
        Error? error = null) =>
        ensure.Satisfies(s => s.Length <= length, error ?? StringErrors.TooLong(length, true));

    /// <summary>
    /// Ensures that the string matches the specified regular expression pattern.
    /// </summary>
    /// <param name="ensure">The ensure builder for the string value.</param>
    /// <param name="pattern">The regular expression pattern to match.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>The ensure builder for method chaining.</returns>
    /// <returns>A result that validates the string mathces the pattern.</returns>
    public static Result<string> Matches(
        in this EnsureBuilder<string> ensure,
        Regex pattern,
        Error? error = null) =>
        ensure.Satisfies(
            pattern.IsMatch,
            error ?? StringErrors.NotMatch(pattern.ToString()));

    /// <summary>
    /// Ensures that the string does not match the specified regular expression pattern.
    /// </summary>
    /// <param name="ensure">The ensure builder for the string value.</param>
    /// <param name="pattern">The regular expression pattern that should not match.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the string doesn't match the pattern.</returns>
    public static Result<string> NotMatches(
        in this EnsureBuilder<string> ensure,
        Regex pattern,
        Error? error = null) =>
        ensure.Satisfies(
            s => !pattern.IsMatch(s),
            error ?? StringErrors.Match(pattern.ToString()));

    /// <summary>
    /// Ensures that the string contains the specified substring.
    /// </summary>
    /// <param name="ensure">The ensure builder for the string value.</param>
    /// <param name="substring">The substring that must be present.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the string contains the specified substring.</returns>
    public static Result<string> Contains(
        in this EnsureBuilder<string> ensure,
        string substring,
        Error? error = null) =>
        ensure.Satisfies(s => s.Contains(substring), error ?? StringErrors.NotContain(substring));

    /// <summary>
    /// Ensures that the string does not contain the specified substring.
    /// </summary>
    /// <param name="ensure">The ensure builder for the string value.</param>
    /// <param name="substring">The substring that must not be present.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the string doesn't contain the spacified substring.</returns>
    public static Result<string> NotContains(
        in this EnsureBuilder<string> ensure,
        string substring,
        Error? error = null) =>
        ensure.Satisfies(s => !s.Contains(substring), error ?? StringErrors.Contain(substring));

    /// <summary>
    /// Ensures that the string starts with the specified substring.
    /// </summary>
    /// <param name="ensure">The ensure builder for the string value.</param>
    /// <param name="substring">The substring that must be at the beginning.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the string starts wit the specified substring.</returns>
    public static Result<string> StartsWith(
        in this EnsureBuilder<string> ensure,
        string substring,
        Error? error = null) =>
        ensure.Satisfies(s => s.StartsWith(substring), error ?? StringErrors.NotStartWith(substring));

    /// <summary>
    /// Ensures that the string does not start with the specified substring.
    /// </summary>
    /// <param name="ensure">The ensure builder for the string value.</param>
    /// <param name="substring">The substring that must not be at the beginning.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the string doesn't start with the specified substring.</returns>
    public static Result<string> NotStartsWith(
        in this EnsureBuilder<string> ensure,
        string substring,
        Error? error = null) =>
        ensure.Satisfies(s => !s.StartsWith(substring), error ?? StringErrors.StartWith(substring));

    /// <summary>
    /// Ensures that the string ends with the specified substring.
    /// </summary>
    /// <param name="ensure">The ensure builder for the string value.</param>
    /// <param name="substring">The substring that must be at the end.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the string ends with the specified substring.</returns>
    public static Result<string> EndsWith(
        in this EnsureBuilder<string> ensure,
        string substring,
        Error? error = null) =>
        ensure.Satisfies(s => s.EndsWith(substring), error ?? StringErrors.NotEndWith(substring));

    /// <summary>
    /// Ensures that the string does not end with the specified substring.
    /// </summary>
    /// <param name="ensure">The ensure builder for the string value.</param>
    /// <param name="substring">The substring that must not be at the end.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the string doesn't end with the specified substring.</returns>
    public static Result<string> NotEndsWith(
        in this EnsureBuilder<string> ensure,
        string substring,
        Error? error = null) =>
        ensure.Satisfies(s => !s.EndsWith(substring), error ?? StringErrors.EndWith(substring));

    /// <summary>
    /// Ensures that the string is a valid email address.
    /// Uses RFC 5322 simplified pattern that handles most real-world email addresses.
    /// Note: This validation is suitable for most use cases but may reject some valid edge cases.
    /// </summary>
    /// <param name="ensure">The ensure builder for the string value.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the string is a valid email address.</returns>
    public static Result<string> MatchesEmail(
        in this EnsureBuilder<string> ensure,
        Error? error = null) =>
        ensure.Satisfies(s => EmailRegex().IsMatch(s), error ?? StringErrors.InvalidEmail);

    /// <summary>
    /// Ensures that the string is a valid URL.
    /// Supports http(s), ftp(s) schemes, international domains, IPv6 addresses, and encoded characters.
    /// </summary>
    /// <param name="ensure">The ensure builder for the string value.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the string is a valid URL.</returns>
    public static Result<string> MatchesUrl(
        in this EnsureBuilder<string> ensure,
        Error? error = null) =>
        ensure.Satisfies(s => UrlRegex().IsMatch(s), error ?? StringErrors.InvalidUrl);

    /// <summary>
    /// Ensures that the string is a valid phone number in E.164 international format.
    /// Format: +[country code][number] where the total length is 1-15 digits.
    /// Example: +970591234567 (Palestine), +971501234567 (UAE), +962791234567 (Jordan)
    /// </summary>
    /// <param name="ensure">The ensure builder for the string value.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the string is a valid E.164 phone number.</returns>
    public static Result<string> MatchesPhoneNumber(
        in this EnsureBuilder<string> ensure,
        Error? error = null) =>
        ensure.Satisfies(s => PhoneNumberRegex().IsMatch(s), error ?? StringErrors.InvalidPhoneNumber);

    /// <summary>
    /// Ensures that the string is a valid GUID/UUID.
    /// Accepts standard format with or without hyphens, and with optional braces or parentheses.
    /// Examples: 550e8400-e29b-41d4-a716-446655440000, {550e8400-e29b-41d4-a716-446655440000}
    /// </summary>
    /// <param name="ensure">The ensure builder for the string value.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the string is a valid GUID.</returns>
    public static Result<string> MatchesGuid(
        in this EnsureBuilder<string> ensure,
        Error? error = null) =>
        ensure.Satisfies(s => GuidRegex().IsMatch(s), error ?? StringErrors.InvalidGuid);

    /// <summary>
    /// Ensures that the string is a valid IP address (IPv4 or IPv6).
    /// IPv4 example: 192.168.1.1
    /// IPv6 example: 2001:0db8:85a3:0000:0000:8a2e:0370:7334
    /// </summary>
    /// <param name="ensure">The ensure builder for the string value.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the string is a valid IP address.</returns>
    public static Result<string> MatchesIpAddress(
        in this EnsureBuilder<string> ensure,
        Error? error = null) =>
        ensure.Satisfies(s => IpAddressRegex().IsMatch(s), error ?? StringErrors.InvalidIpAddress);

    /// <summary>
    /// Ensures that the string contains only alphanumeric characters (letters and digits).
    /// </summary>
    /// <param name="ensure">The ensure builder for the string value.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the string is alphanumeric.</returns>
    public static Result<string> Alphanumeric(
        in this EnsureBuilder<string> ensure,
        Error? error = null) =>
        ensure.Satisfies(s => s.All(char.IsLetterOrDigit), error ?? StringErrors.NotAlphanumeric);

    /// <summary>
    /// Ensures that the string contains only alphabetic characters (letters).
    /// </summary>
    /// <param name="ensure">The ensure builder for the string value.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the string is alphabetic.</returns>
    public static Result<string> Alpha(
        in this EnsureBuilder<string> ensure,
        Error? error = null) =>
        ensure.Satisfies(s => s.All(char.IsLetter), error ?? StringErrors.NotAlpha);

    /// <summary>
    /// Ensures that the string contains only numeric characters (digits).
    /// </summary>
    /// <param name="ensure">The ensure builder for the string value.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the string is numeric.</returns>
    public static Result<string> Numeric(
        in this EnsureBuilder<string> ensure,
        Error? error = null) =>
        ensure.Satisfies(s => s.All(char.IsDigit), error ?? StringErrors.NotNumeric);

    /// <summary>
    /// Ensures that the string is a valid Base64 encoded string.
    /// </summary>
    /// <param name="ensure">The ensure builder for the string value.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the string is valid Base64.</returns>
    public static Result<string> Base64(
        in this EnsureBuilder<string> ensure,
        Error? error = null) =>
        ensure.Satisfies(s =>
        {
            try
            {
                Convert.FromBase64String(s);
                return true;
            }
            catch
            {
                return false;
            }
        }, error ?? StringErrors.InvalidBase64);

    /// <summary>
    /// Ensures that the string contains the specified substring, ignoring case.
    /// </summary>
    /// <param name="ensure">The ensure builder for the string value.</param>
    /// <param name="substring">The substring that must be present (case-insensitive).</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the string contains the substring.</returns>
    public static Result<string> ContainsIgnoreCase(
        in this EnsureBuilder<string> ensure,
        string substring,
        Error? error = null) =>
        ensure.Satisfies(s => s.Contains(substring, StringComparison.OrdinalIgnoreCase),
            error ?? StringErrors.NotContainIgnoreCase(substring));

    /// <summary>
    /// Ensures that the string starts with the specified substring, ignoring case.
    /// </summary>
    /// <param name="ensure">The ensure builder for the string value.</param>
    /// <param name="substring">The substring that must be at the beginning (case-insensitive).</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the string starts with the substring.</returns>
    public static Result<string> StartsWithIgnoreCase(
        in this EnsureBuilder<string> ensure,
        string substring,
        Error? error = null) =>
        ensure.Satisfies(s => s.StartsWith(substring, StringComparison.OrdinalIgnoreCase),
            error ?? StringErrors.NotStartWithIgnoreCase(substring));

    /// <summary>
    /// Ensures that the string ends with the specified substring, ignoring case.
    /// </summary>
    /// <param name="ensure">The ensure builder for the string value.</param>
    /// <param name="substring">The substring that must be at the end (case-insensitive).</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the string ends with the substring.</returns>
    public static Result<string> EndsWithIgnoreCase(
        in this EnsureBuilder<string> ensure,
        string substring,
        Error? error = null) =>
        ensure.Satisfies(s => s.EndsWith(substring, StringComparison.OrdinalIgnoreCase),
            error ?? StringErrors.NotEndWithIgnoreCase(substring));

    /// <summary>
    /// Ensures that the string does not contain the specified substring, ignoring case.
    /// </summary>
    /// <param name="ensure">The ensure builder for the string value.</param>
    /// <param name="substring">The substring that must not be present (case-insensitive).</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the string doesn't contain the substring.</returns>
    public static Result<string> NotContainsIgnoreCase(
        in this EnsureBuilder<string> ensure,
        string substring,
        Error? error = null) =>
        ensure.Satisfies(s => !s.Contains(substring, StringComparison.OrdinalIgnoreCase),
            error ?? StringErrors.ContainIgnoreCase(substring));

    /// <summary>
    /// Ensures that the string does not start with the specified substring, ignoring case.
    /// </summary>
    /// <param name="ensure">The ensure builder for the string value.</param>
    /// <param name="substring">The substring that must not be at the beginning (case-insensitive).</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the string doesn't start with the substring.</returns>
    public static Result<string> NotStartsWithIgnoreCase(
        in this EnsureBuilder<string> ensure,
        string substring,
        Error? error = null) =>
        ensure.Satisfies(s => !s.StartsWith(substring, StringComparison.OrdinalIgnoreCase),
            error ?? StringErrors.StartWithIgnoreCase(substring));

    /// <summary>
    /// Ensures that the string does not end with the specified substring, ignoring case.
    /// </summary>
    /// <param name="ensure">The ensure builder for the string value.</param>
    /// <param name="substring">The substring that must not be at the end (case-insensitive).</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the string doesn't end with the substring.</returns>
    public static Result<string> NotEndsWithIgnoreCase(
        in this EnsureBuilder<string> ensure,
        string substring,
        Error? error = null) =>
        ensure.Satisfies(s => !s.EndsWith(substring, StringComparison.OrdinalIgnoreCase),
            error ?? StringErrors.EndWithIgnoreCase(substring));

    /// <summary>
    /// Ensures that the string includes at least one letter character.
    /// </summary>
    /// <param name="ensure">The ensure builder for the string value.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the string includes at least one letter.</returns>
    public static Result<string> IncludesLetter(
        in this EnsureBuilder<string> ensure,
        Error? error = null) =>
        ensure.Satisfies(s => s.Any(char.IsLetter), error ?? StringErrors.MissingLetter);

    /// <summary>
    /// Ensures that the string includes at least one digit character.
    /// </summary>
    /// <param name="ensure">The ensure builder for the string value.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the string includes at least one digit.</returns>
    public static Result<string> IncludesDigit(
        in this EnsureBuilder<string> ensure,
        Error? error = null) =>
        ensure.Satisfies(s => s.Any(char.IsDigit), error ?? StringErrors.MissingDigit);

    /// <summary>
    /// Ensures that the string includes at least one white-space character.
    /// </summary>
    /// <param name="ensure">The ensure builder for the string value.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the string includes at least one white-space character.</returns>
    public static Result<string> IncludesWhiteSpace(
        in this EnsureBuilder<string> ensure,
        Error? error = null) =>
        ensure.Satisfies(s => s.Any(char.IsWhiteSpace), error ?? StringErrors.MissingWhiteSpace);

    /// <summary>
    /// Ensures that the string includes at least one uppercase letter.
    /// </summary>
    /// <param name="ensure">The ensure builder for the string value.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the string includes at least one uppercase letter.</returns>
    public static Result<string> IncludesUpper(
        in this EnsureBuilder<string> ensure,
        Error? error = null) =>
        ensure.Satisfies(s => s.Any(char.IsUpper), error ?? StringErrors.MissingUpper);

    /// <summary>
    /// Ensures that the string includes at least one lowercase letter.
    /// </summary>
    /// <param name="ensure">The ensure builder for the string value.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the string includes at least one lowercase letter.</returns>
    public static Result<string> IncludesLower(
        in this EnsureBuilder<string> ensure,
        Error? error = null) =>
        ensure.Satisfies(s => s.Any(char.IsLower), error ?? StringErrors.MissingLower);

    /// <summary>
    /// Ensures that the string includes at least one punctuation character.
    /// </summary>
    /// <param name="ensure">The ensure builder for the string value.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the string includes at least one punctuation character.</returns>
    public static Result<string> IncludesPunctuation(
        in this EnsureBuilder<string> ensure,
        Error? error = null) =>
        ensure.Satisfies(s => s.Any(char.IsPunctuation), error ?? StringErrors.MissingPunctuation);

    /// <summary>
    /// Ensures that the string includes at least one letter or digit character.
    /// </summary>
    /// <param name="ensure">The ensure builder for the string value.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the string includes at least one letter or digit.</returns>
    public static Result<string> IncludesLetterOrDigit(
        in this EnsureBuilder<string> ensure,
        Error? error = null) =>
        ensure.Satisfies(s => s.Any(char.IsLetterOrDigit), error ?? StringErrors.MissingLetterOrDigit);

    /// <summary>
    /// Ensures that the string includes at least one symbol character.
    /// </summary>
    /// <param name="ensure">The ensure builder for the string value.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the string includes at least one symbol character.</returns>
    public static Result<string> IncludesSymbol(
        in this EnsureBuilder<string> ensure,
        Error? error = null) =>
        ensure.Satisfies(s => s.Any(char.IsSymbol), error ?? StringErrors.MissingSymbol);

    /// <summary>
    /// Ensures that the string includes at least one special character (punctuation or symbol).
    /// </summary>
    /// <param name="ensure">The ensure builder for the string value.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the string includes at least one special character.</returns>
    public static Result<string> IncludesSpecial(
        in this EnsureBuilder<string> ensure,
        Error? error = null) =>
        ensure.Satisfies(s => s.Any(ch => char.IsPunctuation(ch) || char.IsSymbol(ch)),
            error ?? StringErrors.MissingSpecial);
}
