namespace FluentUnions;

/// <summary>Provides pre-defined general-purpose filter methods for <see cref="Option{T}"/> types.</summary>
public static partial class FilterBuilderExtensions
{
    /// <summary>
    /// Filters options where the value is equal to the specified value.
    /// </summary>
    /// <typeparam name="TValue">The type of the value to compare.</typeparam>
    /// <param name="filter">The filter builder for the value.</param>
    /// <param name="value">The value to compare with.</param>
    /// <returns>True if the value passes the filter (is equal); otherwise, false.</returns>
    public static bool EqualsTo<TValue>(
        in this FilterBuilder<TValue> filter,
        TValue value)
        where TValue : IEquatable<TValue>
        => filter.Satisfies(v => v.Equals(value)).IsSome;

    /// <summary>
    /// Filters options where the value is not equal to the specified value.
    /// </summary>
    /// <typeparam name="TValue">The type of the value to compare.</typeparam>
    /// <param name="filter">The filter builder for the value.</param>
    /// <param name="value">The value to compare with.</param>
    /// <returns>An option that validates the values are not equal.</returns>
    public static Option<TValue> NotEqualsTo<TValue>(
        in this FilterBuilder<TValue> filter,
        TValue value)
        where TValue : IEquatable<TValue>
        => filter.Satisfies(v => !v.Equals(value));

    /// <summary>
    /// Filters options where the value is contained in the specified set of allowed values.
    /// </summary>
    /// <typeparam name="TValue">The type of the value being validated. Must implement IEquatable.</typeparam>
    /// <param name="filter">The filter builder for the value.</param>
    /// <param name="allowedValues">The set of allowed values.</param>
    /// <returns>An option that validates the value is in the allowed set.</returns>
    public static Option<TValue> In<TValue>(
        in this FilterBuilder<TValue> filter,
        params ReadOnlySpan<TValue> allowedValues)
        where TValue : IEquatable<TValue>
    {
        var allowedArray = allowedValues.ToArray();
        return filter.Satisfies(value => allowedArray.Any(v => v.Equals(value)));
    }

    /// <summary>
    /// Filters options where the value is contained in the specified collection of allowed values.
    /// </summary>
    /// <typeparam name="TValue">The type of the value being validated. Must implement IEquatable.</typeparam>
    /// <param name="filter">The filter builder for the value.</param>
    /// <param name="allowedValues">The collection of allowed values.</param>
    /// <returns>An option that validates the value is in the allowed collection.</returns>
    public static Option<TValue> In<TValue>(
        in this FilterBuilder<TValue> filter,
        IEnumerable<TValue> allowedValues)
        where TValue : IEquatable<TValue> =>
        filter.Satisfies(value => allowedValues.Any(v => v.Equals(value)));

    /// <summary>
    /// Filters options where the value is not contained in the specified set of forbidden values.
    /// </summary>
    /// <typeparam name="TValue">The type of the value being validated. Must implement IEquatable.</typeparam>
    /// <param name="filter">The filter builder for the value.</param>
    /// <param name="forbiddenValues">The set of forbidden values.</param>
    /// <returns>An option that validates the value is not in the forbidden set.</returns>
    public static Option<TValue> NotIn<TValue>(
        in this FilterBuilder<TValue> filter,
        params ReadOnlySpan<TValue> forbiddenValues)
        where TValue : IEquatable<TValue>
    {
        var forbiddenArray = forbiddenValues.ToArray();
        return filter.Satisfies(value => !forbiddenArray.Any(v => v.Equals(value)));
    }

    /// <summary>
    /// Filters options where the value is not contained in the specified collection of forbidden values.
    /// </summary>
    /// <typeparam name="TValue">The type of the value being validated. Must implement IEquatable.</typeparam>
    /// <param name="filter">The filter builder for the value.</param>
    /// <param name="forbiddenValues">The collection of forbidden values.</param>
    /// <returns>An option that validates the value is not in the forbidden collection.</returns>
    public static Option<TValue> NotIn<TValue>(
        in this FilterBuilder<TValue> filter,
        IEnumerable<TValue> forbiddenValues)
        where TValue : IEquatable<TValue> =>
        filter.Satisfies(value => !forbiddenValues.Any(v => v.Equals(value)));
}
