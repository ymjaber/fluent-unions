using FluentUnions.Errors;

namespace FluentUnions;

/// <summary>Provides pre-defined validation predicates for TimeSpan values in <see cref="Result{T}"/> types.</summary>
public static partial class EnsureBuilderExtensions
{
    /// <summary>
    /// Ensures that the TimeSpan value is positive (greater than zero).
    /// </summary>
    /// <param name="ensure">The ensure builder for the TimeSpan value.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the value is positive.</returns>
    public static Result<TimeSpan> Positive(
        in this EnsureBuilder<TimeSpan> ensure,
        Error? error = null) =>
        ensure.Satisfies(t => t > TimeSpan.Zero, error ?? TimeSpanErrors.NotPositive);

    /// <summary>
    /// Ensures that the TimeSpan value is negative (less than zero).
    /// </summary>
    /// <param name="ensure">The ensure builder for the TimeSpan value.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the value is negative.</returns>
    public static Result<TimeSpan> Negative(
        in this EnsureBuilder<TimeSpan> ensure,
        Error? error = null) =>
        ensure.Satisfies(t => t < TimeSpan.Zero, error ?? TimeSpanErrors.NotNegative);

    /// <summary>
    /// Ensures that the TimeSpan value is zero.
    /// </summary>
    /// <param name="ensure">The ensure builder for the TimeSpan value.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A unit result indicating success if the value is zero; otherwise, a failure result.</returns>
    public static Result Zero(
        in this EnsureBuilder<TimeSpan> ensure,
        Error? error = null) =>
        ensure.Satisfies(t => t == TimeSpan.Zero, error ?? TimeSpanErrors.NotZero).DiscardValue();

    /// <summary>
    /// Ensures that the TimeSpan value is not zero.
    /// </summary>
    /// <param name="ensure">The ensure builder for the TimeSpan value.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the value is not zero.</returns>
    public static Result<TimeSpan> NonZero(
        in this EnsureBuilder<TimeSpan> ensure,
        Error? error = null) =>
        ensure.Satisfies(t => t != TimeSpan.Zero, error ?? TimeSpanErrors.Zero);

    /// <summary>
    /// Ensures that the TimeSpan value is non-positive (less than or equal to zero).
    /// </summary>
    /// <param name="ensure">The ensure builder for the TimeSpan value.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the value is non-positive.</returns>
    public static Result<TimeSpan> NonPositive(
        in this EnsureBuilder<TimeSpan> ensure,
        Error? error = null) =>
        ensure.Satisfies(t => t <= TimeSpan.Zero, error ?? TimeSpanErrors.Positive);

    /// <summary>
    /// Ensures that the TimeSpan value is non-negative (greater than or equal to zero).
    /// </summary>
    /// <param name="ensure">The ensure builder for the TimeSpan value.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the value is non-negative.</returns>
    public static Result<TimeSpan> NonNegative(
        in this EnsureBuilder<TimeSpan> ensure,
        Error? error = null) =>
        ensure.Satisfies(t => t >= TimeSpan.Zero, error ?? TimeSpanErrors.Negative);
}
