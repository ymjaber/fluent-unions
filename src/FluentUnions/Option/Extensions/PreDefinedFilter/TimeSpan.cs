using System.Runtime.CompilerServices;

namespace FluentUnions;

/// <summary>Provides pre-defined filter methods for TimeSpan values in <see cref="Option{T}"/> types.</summary>
public static partial class FilterBuilderExtensions
{
    /// <summary>
    /// Filters options where the TimeSpan value is positive (greater than zero).
    /// </summary>
    /// <param name="filter">The filter builder for the TimeSpan value.</param>
    /// <returns>An option that validates the value is positive.</returns>
    public static Option<TimeSpan> Positive(in this FilterBuilder<TimeSpan> filter) =>
        filter.Satisfies(t => t > TimeSpan.Zero);

    /// <summary>
    /// Filters options where the TimeSpan value is negative (less than zero).
    /// </summary>
    /// <param name="filter">The filter builder for the TimeSpan value.</param>
    /// <returns>An option that validates the value is negative.</returns>
    public static Option<TimeSpan> Negative(in this FilterBuilder<TimeSpan> filter) =>
        filter.Satisfies(t => t < TimeSpan.Zero);

    /// <summary>
    /// Filters options where the TimeSpan value is zero.
    /// </summary>
    /// <param name="filter">The filter builder for the TimeSpan value.</param>
    /// <returns>True if the value is zero; otherwise, false.</returns>
    public static bool Zero(in this FilterBuilder<TimeSpan> filter) =>
        filter.Satisfies(t => t == TimeSpan.Zero).IsSome;

    /// <summary>
    /// Filters options where the TimeSpan value is not zero.
    /// </summary>
    /// <param name="filter">The filter builder for the TimeSpan value.</param>
    /// <returns>An option that validates the value is not zero.</returns>
    public static Option<TimeSpan> NonZero(in this FilterBuilder<TimeSpan> filter) =>
        filter.Satisfies(t => t != TimeSpan.Zero);

    /// <summary>
    /// Filters options where the TimeSpan value is non-positive (less than or equal to zero).
    /// </summary>
    /// <param name="filter">The filter builder for the TimeSpan value.</param>
    /// <returns>An option that validates the value is non-positive.</returns>
    public static Option<TimeSpan> NonPositive(in this FilterBuilder<TimeSpan> filter) =>
        filter.Satisfies(t => t <= TimeSpan.Zero);

    /// <summary>
    /// Filters options where the TimeSpan value is non-negative (greater than or equal to zero).
    /// </summary>
    /// <param name="filter">The filter builder for the TimeSpan value.</param>
    /// <returns>An option that validates the value is non-negative.</returns>
    public static Option<TimeSpan> NonNegative(in this FilterBuilder<TimeSpan> filter) =>
        filter.Satisfies(t => t >= TimeSpan.Zero);
}
