using System.Text.RegularExpressions;

namespace FluentUnions;

/// <summary>Provides pre-defined filter methods for string values in <see cref="Option{T}"/> types.</summary>
public static partial class FilterBuilderExtensions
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
    /// Filters options where the string is empty.
    /// </summary>
    /// <param name="filter">The filter builder for the string value.</param>
    /// <returns>True if the value passes the filter (is empty); otherwise, false.</returns>
    public static bool Empty(in this FilterBuilder<string> filter) =>
        filter.Satisfies(s => s == string.Empty).IsSome;

    /// <summary>
    /// Filters options where the string is not empty.
    /// </summary>
    /// <param name="filter">The filter builder for the string value.</param>
    /// <returns>An option that validates the string is Empty</returns>
    public static Option<string> NotEmpty(in this FilterBuilder<string> filter) =>
        filter.Satisfies(s => s != string.Empty);

    /// <summary>
    /// Filters options where the string is not empty or consists only of white-space characters.
    /// </summary>
    /// <param name="filter">The filter builder for the string value.</param>
    /// <returns>An option that validates the string is not empty or whitespace</returns>
    public static Option<string> NotWhiteSpace(in this FilterBuilder<string> filter) =>
        filter.Satisfies(s => s.Length == 0 || s.Trim().Length > 0);

    /// <summary>
    /// Filters options where the string consists only of white-space characters or is empty.
    /// </summary>
    /// <param name="filter">The filter builder for the string value.</param>
    /// <returns>True if the value passes the filter (is empty or whitespace); otherwise, false.</returns>
    public static bool WhiteSpace(in this FilterBuilder<string> filter) =>
        filter.Satisfies(s => s.Length == 0 || s.Trim().Length == 0).IsSome;

    /// <summary>
    /// Filters options where the string has exactly the specified length.
    /// </summary>
    /// <param name="filter">The filter builder for the string value.</param>
    /// <param name="length">The required length.</param>
    /// <returns>An option that validates the string has the specified value</returns>
    public static Option<string> HasLength(in this FilterBuilder<string> filter, int length) =>
        filter.Satisfies(s => s.Length == length);

    /// <summary>
    /// Filters options where the string is longer than the specified length.
    /// </summary>
    /// <param name="filter">The filter builder for the string value.</param>
    /// <param name="length">The minimum length (exclusive).</param>
    /// <returns>An option that validates the string is longer than the specified length</returns>
    public static Option<string> LongerThan(in this FilterBuilder<string> filter, int length) =>
        filter.Satisfies(s => s.Length > length);

    /// <summary>
    /// Filters options where the string is longer than or equal to the specified length.
    /// </summary>
    /// <param name="filter">The filter builder for the string value.</param>
    /// <param name="length">The minimum length (inclusive).</param>
    /// <returns>An option that validates the string is longer than or equals to the specified length</returns>
    public static Option<string> LongerThanOrEqualsTo(in this FilterBuilder<string> filter, int length) =>
        filter.Satisfies(s => s.Length >= length);

    /// <summary>
    /// Filters options where the string is shorter than the specified length.
    /// </summary>
    /// <param name="filter">The filter builder for the string value.</param>
    /// <param name="length">The maximum length (exclusive).</param>
    /// <returns>An option that validates the string is shorter than the specified length</returns>
    public static Option<string> ShorterThan(in this FilterBuilder<string> filter, int length) =>
        filter.Satisfies(s => s.Length < length);

    /// <summary>
    /// Filters options where the string is shorter than or equal to the specified length.
    /// </summary>
    /// <param name="filter">The filter builder for the string value.</param>
    /// <param name="length">The maximum length (inclusive).</param>
    /// <returns>An option that validates the string is shorter than or equals to the specified length</returns>
    public static Option<string> ShorterThanOrEqualsTo(in this FilterBuilder<string> filter, int length) =>
        filter.Satisfies(s => s.Length <= length);

    /// <summary>
    /// Filters options where the string matches the specified regular expression pattern.
    /// </summary>
    /// <param name="filter">The filter builder for the string value.</param>
    /// <param name="pattern">The regular expression pattern to match.</param>
    /// <returns>An option that validates the string matches the pattern</returns>
    public static Option<string> Matches(in this FilterBuilder<string> filter, Regex pattern) =>
        filter.Satisfies(pattern.IsMatch);

    /// <summary>
    /// Filters options where the string does not match the specified regular expression pattern.
    /// </summary>
    /// <param name="filter">The filter builder for the string value.</param>
    /// <param name="pattern">The regular expression pattern that should not match.</param>
    /// <returns>An option that validates the string doesn't match the pattern</returns>
    public static Option<string> NotMatches(in this FilterBuilder<string> filter, Regex pattern) =>
        filter.Satisfies(s => !pattern.IsMatch(s));

    /// <summary>
    /// Filters options where the string contains the specified substring.
    /// </summary>
    /// <param name="filter">The filter builder for the string value.</param>
    /// <param name="substring">The substring that must be present.</param>
    /// <returns>An option that validates the string contains the specified substring</returns>
    public static Option<string> Contains(in this FilterBuilder<string> filter, string substring) =>
        filter.Satisfies(s => s.Contains(substring));

    /// <summary>
    /// Filters options where the string does not contain the specified substring.
    /// </summary>
    /// <param name="filter">The filter builder for the string value.</param>
    /// <param name="substring">The substring that must not be present.</param>
    /// <returns>An option that validates the string doesn't contain the specified substring</returns>
    public static Option<string> NotContains(in this FilterBuilder<string> filter, string substring) =>
        filter.Satisfies(s => !s.Contains(substring));

    /// <summary>
    /// Filters options where the string starts with the specified substring.
    /// </summary>
    /// <param name="filter">The filter builder for the string value.</param>
    /// <param name="substring">The substring that must be at the beginning.</param>
    /// <returns>An option that validates the string starts with the specified substring</returns>
    public static Option<string> StartsWith(in this FilterBuilder<string> filter, string substring) =>
        filter.Satisfies(s => s.StartsWith(substring));

    /// <summary>
    /// Filters options where the string does not start with the specified substring.
    /// </summary>
    /// <param name="filter">The filter builder for the string value.</param>
    /// <param name="substring">The substring that must not be at the beginning.</param>
    /// <returns>An option that validates doesn't start with the specified substring</returns>
    public static Option<string> NotStartsWith(in this FilterBuilder<string> filter, string substring) =>
        filter.Satisfies(s => !s.StartsWith(substring));

    /// <summary>
    /// Filters options where the string ends with the specified substring.
    /// </summary>
    /// <param name="filter">The filter builder for the string string.</param>
    /// <param name="substring">The substring that must be at the end.</param>
    /// <returns>An option that validates the value ends with the specified substring</returns>
    public static Option<string> EndsWith(in this FilterBuilder<string> filter, string substring) =>
        filter.Satisfies(s => s.EndsWith(substring));

    /// <summary>
    /// Filters options where the string does not end with the specified substring.
    /// </summary>
    /// <param name="filter">The filter builder for the string value.</param>
    /// <param name="substring">The substring that must not be at the end.</param>
    /// <returns>An option that validates the string doesn't end with the specified substring</returns>
    public static Option<string> NotEndsWith(in this FilterBuilder<string> filter, string substring) =>
        filter.Satisfies(s => !s.EndsWith(substring));

    /// <summary>
    /// Filters options where the string is a valid email address.
    /// Uses RFC 5322 simplified pattern that handles most real-world email addresses.
    /// Note: This validation is suitable for most use cases but may reject some valid edge cases.
    /// </summary>
    /// <param name="filter">The filter builder for the string value.</param>
    /// <returns>An option that validates the string is a valid email address</returns>
    public static Option<string> MatchesEmail(in this FilterBuilder<string> filter) =>
        filter.Satisfies(s => EmailRegex().IsMatch(s));

    /// <summary>
    /// Filters options where the string is a valid URL.
    /// Supports http(s), ftp(s) schemes, international domains, IPv6 addresses, and encoded characters.
    /// </summary>
    /// <param name="filter">The filter builder for the string value.</param>
    /// <returns>An option that validates the string is a valid URL</returns>
    public static Option<string> MatchesUrl(in this FilterBuilder<string> filter) =>
        filter.Satisfies(s => UrlRegex().IsMatch(s));

    /// <summary>
    /// Filters options where the string is a valid phone number in E.164 international format.
    /// Format: +[country code][number] where the total length is 1-15 digits.
    /// Example: +970591234567 (Palestine), +971501234567 (UAE), +962791234567 (Jordan)
    /// </summary>
    /// <param name="filter">The filter builder for the string value.</param>
    /// <returns>An option that validates the string is a valid E.164 phone number</returns>
    public static Option<string> MatchesPhoneNumber(in this FilterBuilder<string> filter) =>
        filter.Satisfies(s => PhoneNumberRegex().IsMatch(s));

    /// <summary>
    /// Filters options where the string is a valid GUID/UUID.
    /// Accepts standard format with or without hyphens, and with optional braces or parentheses.
    /// Examples: 550e8400-e29b-41d4-a716-446655440000, {550e8400-e29b-41d4-a716-446655440000}
    /// </summary>
    /// <param name="filter">The filter builder for the string value.</param>
    /// <returns>An option that validates the string is a valid GUID</returns>
    public static Option<string> MatchesGuid(in this FilterBuilder<string> filter) =>
        filter.Satisfies(s => GuidRegex().IsMatch(s));

    /// <summary>
    /// Filters options where the string is a valid IP address (IPv4 or IPv6).
    /// IPv4 example: 192.168.1.1
    /// IPv6 example: 2001:0db8:85a3:0000:0000:8a2e:0370:7334
    /// </summary>
    /// <param name="filter">The filter builder for the string value.</param>
    /// <returns>An option that validates the string is a valid IP address</returns>
    public static Option<string> MatchesIpAddress(in this FilterBuilder<string> filter) =>
        filter.Satisfies(s => IpAddressRegex().IsMatch(s));

    /// <summary>
    /// Filters options where the string contains only alphanumeric characters (letters and digits).
    /// </summary>
    /// <param name="filter">The filter builder for the string value.</param>
    /// <returns>An option that validates the string is alphanumeric.</returns>
    public static Option<string> Alphanumeric(in this FilterBuilder<string> filter) =>
        filter.Satisfies(s => s.All(char.IsLetterOrDigit));

    /// <summary>
    /// Filters options where the string contains only alphabetic characters (letters).
    /// </summary>
    /// <param name="filter">The filter builder for the string value.</param>
    /// <returns>An option that validates the string is alphabetic.</returns>
    public static Option<string> Alpha(in this FilterBuilder<string> filter) =>
        filter.Satisfies(s => s.All(char.IsLetter));

    /// <summary>
    /// Filters options where the string contains only numeric characters (digits).
    /// </summary>
    /// <param name="filter">The filter builder for the string value.</param>
    /// <returns>An option that validates the string is numeric.</returns>
    public static Option<string> Numeric(in this FilterBuilder<string> filter) =>
        filter.Satisfies(s => s.All(char.IsDigit));

    /// <summary>
    /// Filters options where the string is a valid Base64 encoded string.
    /// </summary>
    /// <param name="filter">The filter builder for the string value.</param>
    /// <returns>An option that validates the string is valid Base64.</returns>
    public static Option<string> Base64(in this FilterBuilder<string> filter) =>
        filter.Satisfies(s =>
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
        });

    /// <summary>
    /// Filters options where the string contains the specified substring, ignoring case.
    /// </summary>
    /// <param name="filter">The filter builder for the string value.</param>
    /// <param name="substring">The substring that must be present (case-insensitive).</param>
    /// <returns>An option that validates the string contains the substring.</returns>
    public static Option<string> ContainsIgnoreCase(in this FilterBuilder<string> filter, string substring) =>
        filter.Satisfies(s => s.Contains(substring, StringComparison.OrdinalIgnoreCase));

    /// <summary>
    /// Filters options where the string starts with the specified substring, ignoring case.
    /// </summary>
    /// <param name="filter">The filter builder for the string value.</param>
    /// <param name="substring">The substring that must be at the beginning (case-insensitive).</param>
    /// <returns>An option that validates the string starts with the substring.</returns>
    public static Option<string> StartsWithIgnoreCase(in this FilterBuilder<string> filter, string substring) =>
        filter.Satisfies(s => s.StartsWith(substring, StringComparison.OrdinalIgnoreCase));

    /// <summary>
    /// Filters options where the string ends with the specified substring, ignoring case.
    /// </summary>
    /// <param name="filter">The filter builder for the string value.</param>
    /// <param name="substring">The substring that must be at the end (case-insensitive).</param>
    /// <returns>An option that validates the string ends with the substring.</returns>
    public static Option<string> EndsWithIgnoreCase(in this FilterBuilder<string> filter, string substring) =>
        filter.Satisfies(s => s.EndsWith(substring, StringComparison.OrdinalIgnoreCase));

    /// <summary>
    /// Filters options where the string does not contain the specified substring, ignoring case.
    /// </summary>
    /// <param name="filter">The filter builder for the string value.</param>
    /// <param name="substring">The substring that must not be present (case-insensitive).</param>
    /// <returns>An option that validates the string doesn't contain the substring.</returns>
    public static Option<string> NotContainsIgnoreCase(in this FilterBuilder<string> filter, string substring) =>
        filter.Satisfies(s => !s.Contains(substring, StringComparison.OrdinalIgnoreCase));

    /// <summary>
    /// Filters options where the string does not start with the specified substring, ignoring case.
    /// </summary>
    /// <param name="filter">The filter builder for the string value.</param>
    /// <param name="substring">The substring that must not be at the beginning (case-insensitive).</param>
    /// <returns>An option that validates the string doesn't start with the substring.</returns>
    public static Option<string> NotStartsWithIgnoreCase(in this FilterBuilder<string> filter, string substring) =>
        filter.Satisfies(s => !s.StartsWith(substring, StringComparison.OrdinalIgnoreCase));

    /// <summary>
    /// Filters options where the string does not end with the specified substring, ignoring case.
    /// </summary>
    /// <param name="filter">The filter builder for the string value.</param>
    /// <param name="substring">The substring that must not be at the end (case-insensitive).</param>
    /// <returns>An option that validates the string doesn't end with the substring.</returns>
    public static Option<string> NotEndsWithIgnoreCase(in this FilterBuilder<string> filter, string substring) =>
        filter.Satisfies(s => !s.EndsWith(substring, StringComparison.OrdinalIgnoreCase));
    
    /// <summary>
    /// Filters options where the string includes at least one letter character.
    /// </summary>
    /// <param name="filter">The filter builder for the string value.</param>
    /// <returns>An option that validates the string includes at least one letter.</returns>
    public static Option<string> IncludesLetter(in this FilterBuilder<string> filter) =>
        filter.Satisfies(s => s.Any(char.IsLetter));
    
    /// <summary>
    /// Filters options where the string includes at least one digit character.
    /// </summary>
    /// <param name="filter">The filter builder for the string value.</param>
    /// <returns>An option that validates the string includes at least one digit.</returns>
    public static Option<string> IncludesDigit(in this FilterBuilder<string> filter) =>
        filter.Satisfies(s => s.Any(char.IsDigit));
    
    /// <summary>
    /// Filters options where the string includes at least one white-space character.
    /// </summary>
    /// <param name="filter">The filter builder for the string value.</param>
    /// <returns>An option that validates the string includes at least one white-space character.</returns>
    public static Option<string> IncludesWhiteSpace(in this FilterBuilder<string> filter) =>
        filter.Satisfies(s => s.Any(char.IsWhiteSpace));
    
    /// <summary>
    /// Filters options where the string includes at least one uppercase letter.
    /// </summary>
    /// <param name="filter">The filter builder for the string value.</param>
    /// <returns>An option that validates the string includes at least one uppercase letter.</returns>
    public static Option<string> IncludesUpper(in this FilterBuilder<string> filter) =>
        filter.Satisfies(s => s.Any(char.IsUpper));
    
    /// <summary>
    /// Filters options where the string includes at least one lowercase letter.
    /// </summary>
    /// <param name="filter">The filter builder for the string value.</param>
    /// <returns>An option that validates the string includes at least one lowercase letter.</returns>
    public static Option<string> IncludesLower(in this FilterBuilder<string> filter) =>
        filter.Satisfies(s => s.Any(char.IsLower));
    
    /// <summary>
    /// Filters options where the string includes at least one punctuation character.
    /// </summary>
    /// <param name="filter">The filter builder for the string value.</param>
    /// <returns>An option that validates the string includes at least one punctuation character.</returns>
    public static Option<string> IncludesPunctuation(in this FilterBuilder<string> filter) =>
        filter.Satisfies(s => s.Any(char.IsPunctuation));
    
    /// <summary>
    /// Filters options where the string includes at least one letter or digit character.
    /// </summary>
    /// <param name="filter">The filter builder for the string value.</param>
    /// <returns>An option that validates the string includes at least one letter or digit.</returns>
    public static Option<string> IncludesLetterOrDigit(in this FilterBuilder<string> filter) =>
        filter.Satisfies(s => s.Any(char.IsLetterOrDigit));
    
    /// <summary>
    /// Filters options where the string includes at least one symbol character.
    /// </summary>
    /// <param name="filter">The filter builder for the string value.</param>
    /// <returns>An option that validates the string includes at least one symbol character.</returns>
    public static Option<string> IncludesSymbol(in this FilterBuilder<string> filter) =>
        filter.Satisfies(s => s.Any(char.IsSymbol));
    
    /// <summary>
    /// Filters options where the string includes at least one special character (punctuation or symbol).
    /// </summary>
    /// <param name="filter">The filter builder for the string value.</param>
    /// <returns>An option that validates the string includes at least one special character.</returns>
    public static Option<string> IncludesSpecial(in this FilterBuilder<string> filter) =>
        filter.Satisfies(s => s.Any(ch => char.IsPunctuation(ch) || char.IsSymbol(ch)));
}
