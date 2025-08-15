using System.Numerics;
using FluentUnions.Errors;

namespace FluentUnions;

/// <summary>Provides pre-defined validation predicates for numeric values in <see cref="Result{T}"/> types.</summary>
public static partial class EnsureBuilderExtensions
{
    /// <summary>
    /// Ensures that the numeric value is greater than the specified minimum.
    /// </summary>
    /// <typeparam name="TValue">The type of the numeric value.</typeparam>
    /// <param name="ensure">The ensure builder for the numeric value.</param>
    /// <param name="min">The minimum value (exclusive).</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the value is greater than the minimum.</returns>
    public static Result<TValue> GreaterThan<TValue>(
        in this EnsureBuilder<TValue> ensure,
        TValue min,
        Error? error = null) where TValue : IComparable<TValue> =>
        ensure.Satisfies(n => n.CompareTo(min) > 0, error ?? NumericErrors.TooSmall(min, false));

    /// <summary>
    /// Ensures that the numeric value is greater than or equal to the specified minimum.
    /// </summary>
    /// <typeparam name="TValue">The type of the numeric value.</typeparam>
    /// <param name="ensure">The ensure builder for the numeric value.</param>
    /// <param name="min">The minimum value (inclusive).</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the value is greater than or equal to the minimum.</returns>
    public static Result<TValue> GreaterThanOrEqualsTo<TValue>(
        in this EnsureBuilder<TValue> ensure,
        TValue min,
        Error? error = null) where TValue : IComparable<TValue> =>
        ensure.Satisfies(n => n.CompareTo(min) >= 0, error ?? NumericErrors.TooSmall(min, true));

    /// <summary>
    /// Ensures that the numeric value is less than the specified maximum.
    /// </summary>
    /// <typeparam name="TValue">The type of the numeric value.</typeparam>
    /// <param name="ensure">The ensure builder for the numeric value.</param>
    /// <param name="max">The maximum value (exclusive).</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the value is less than the maximum.</returns>
    public static Result<TValue> LessThan<TValue>(
        in this EnsureBuilder<TValue> ensure,
        TValue max,
        Error? error = null) where TValue : IComparable<TValue> =>
        ensure.Satisfies(n => n.CompareTo(max) < 0, error ?? NumericErrors.TooLarge(max, false));

    /// <summary>
    /// Ensures that the numeric value is less than or equal to the specified maximum.
    /// </summary>
    /// <typeparam name="TValue">The type of the numeric value.</typeparam>
    /// <param name="ensure">The ensure builder for the numeric value.</param>
    /// <param name="max">The maximum value (inclusive).</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the value is less than or equal to the maximum.</returns>
    public static Result<TValue> LessThanOrEqualsTo<TValue>(
        in this EnsureBuilder<TValue> ensure,
        TValue max,
        Error? error = null) where TValue : IComparable<TValue> =>
        ensure.Satisfies(n => n.CompareTo(max) <= 0, error ?? NumericErrors.TooLarge(max, true));

    /// <summary>
    /// Ensures that the numeric value is within the specified range.
    /// </summary>
    /// <typeparam name="TValue">The type of the numeric value.</typeparam>
    /// <param name="ensure">The ensure builder for the numeric value.</param>
    /// <param name="min">The minimum value of the range.</param>
    /// <param name="max">The maximum value of the range.</param>
    /// <param name="bounds">The inclusivity of the range boundaries. Defaults to Inclusive.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the value is within the specified range.</returns>
    public static Result<TValue> InRange<TValue>(
        in this EnsureBuilder<TValue> ensure,
        TValue min,
        TValue max,
        RangeBounds bounds = RangeBounds.Inclusive,
        Error? error = null) where TValue : IComparable<TValue> =>
        ensure.Satisfies(
            n =>
            {
                var minComparison = n.CompareTo(min);
                var maxComparison = n.CompareTo(max);

                bool minInclusive = bounds == RangeBounds.Inclusive || bounds == RangeBounds.LeftInclusive;
                bool maxInclusive = bounds == RangeBounds.Inclusive || bounds == RangeBounds.RightInclusive;

                return (minInclusive ? minComparison >= 0 : minComparison > 0) &&
                       (maxInclusive ? maxComparison <= 0 : maxComparison < 0);
            },
            error ?? NumericErrors.OutOfRange(min, bounds == RangeBounds.Inclusive || bounds == RangeBounds.LeftInclusive, max, bounds == RangeBounds.Inclusive || bounds == RangeBounds.RightInclusive));

    /// <summary>
    /// Ensures that the numeric value is positive (greater than zero).
    /// </summary>
    /// <typeparam name="TValue">The type of the numeric value.</typeparam>
    /// <param name="ensure">The ensure builder for the numeric value.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the value is positive.</returns>
    public static Result<TValue> Positive<TValue>(
        in this EnsureBuilder<TValue> ensure,
        Error? error = null) where TValue : INumberBase<TValue> =>
        ensure.Satisfies(
            TValue.IsPositive,
            error ?? NumericErrors.NotPositive);

    /// <summary>
    /// Ensures that the numeric value is negative (less than zero).
    /// </summary>
    /// <typeparam name="TValue">The type of the numeric value.</typeparam>
    /// <param name="ensure">The ensure builder for the numeric value.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the value is negative.</returns>
    public static Result<TValue> Negative<TValue>(
        in this EnsureBuilder<TValue> ensure,
        Error? error = null) where TValue : INumberBase<TValue> =>
        ensure.Satisfies(
            TValue.IsNegative,
            error ?? NumericErrors.NotNegative);

    /// <summary>
    /// Ensures that the numeric value is zero.
    /// </summary>
    /// <typeparam name="TValue">The type of the numeric value.</typeparam>
    /// <param name="ensure">The ensure builder for the numeric value.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A unit result indicating success if the value is zero; otherwise, a failure result.</returns>
    public static Result Zero<TValue>(
        in this EnsureBuilder<TValue> ensure,
        Error? error = null) where TValue : INumberBase<TValue> =>
        ensure.Satisfies(
            TValue.IsZero,
            error ?? NumericErrors.NotZero).DiscardValue();

    /// <summary>
    /// Ensures that the numeric value is not zero.
    /// </summary>
    /// <typeparam name="TValue">The type of the numeric value.</typeparam>
    /// <param name="ensure">The ensure builder for the numeric value.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the value is not zero.</returns>
    public static Result<TValue> NonZero<TValue>(
        in this EnsureBuilder<TValue> ensure,
        Error? error = null) where TValue : INumberBase<TValue> =>
        ensure.Satisfies(
            n => !TValue.IsZero(n),
            error ?? NumericErrors.Zero);

    /// <summary>
    /// Ensures that the numeric value is non-positive (zero or negative).
    /// </summary>
    /// <typeparam name="TValue">The type of the numeric value.</typeparam>
    /// <param name="ensure">The ensure builder for the numeric value.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the value is non-positive.</returns>
    public static Result<TValue> NonPositive<TValue>(
        in this EnsureBuilder<TValue> ensure,
        Error? error = null) where TValue : INumberBase<TValue> =>
        ensure.Satisfies(
            n => !TValue.IsPositive(n),
            error ?? NumericErrors.Positive);

    /// <summary>
    /// Ensures that the numeric value is non-negative (zero or positive).
    /// </summary>
    /// <typeparam name="TValue">The type of the numeric value.</typeparam>
    /// <param name="ensure">The ensure builder for the numeric value.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the value is non-negative.</returns>
    public static Result<TValue> NonNegative<TValue>(
        in this EnsureBuilder<TValue> ensure,
        Error? error = null) where TValue : INumberBase<TValue> =>
        ensure.Satisfies(
            n => !TValue.IsNegative(n),
            error ?? NumericErrors.Negative);

    /// <summary>
    /// Ensures that the numeric value is even.
    /// </summary>
    /// <typeparam name="TValue">The type of the numeric value.</typeparam>
    /// <param name="ensure">The ensure builder for the numeric value.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the value is even.</returns>
    public static Result<TValue> Even<TValue>(
        in this EnsureBuilder<TValue> ensure,
        Error? error = null) where TValue : INumberBase<TValue> =>
        ensure.Satisfies(
            TValue.IsEvenInteger,
            error ?? NumericErrors.NotEven);

    /// <summary>
    /// Ensures that the numeric value is odd.
    /// </summary>
    /// <typeparam name="TValue">The type of the numeric value.</typeparam>
    /// <param name="ensure">The ensure builder for the numeric value.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the value is odd.</returns>
    public static Result<TValue> Odd<TValue>(
        in this EnsureBuilder<TValue> ensure,
        Error? error = null) where TValue : INumberBase<TValue> =>
        ensure.Satisfies(
            TValue.IsOddInteger,
            error ?? NumericErrors.NotOdd);

    /// <summary>
    /// Ensures that the integer value is divisible by the specified divisor.
    /// </summary>
    /// <param name="ensure">The ensure builder for the integer value.</param>
    /// <param name="divisor">The divisor to check divisibility against.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the value is divisible by the divisor.</returns>
    public static Result<int> DivisibleBy(
        in this EnsureBuilder<int> ensure,
        int divisor,
        Error? error = null) =>
        ensure.Satisfies(
            n => n % divisor == 0,
            error ?? NumericErrors.NotDivisibleBy(divisor));

    /// <summary>
    /// Ensures that the long value is divisible by the specified divisor.
    /// </summary>
    /// <param name="ensure">The ensure builder for the long value.</param>
    /// <param name="divisor">The divisor to check divisibility against.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the value is divisible by the divisor.</returns>
    public static Result<long> DivisibleBy(
        in this EnsureBuilder<long> ensure,
        long divisor,
        Error? error = null) =>
        ensure.Satisfies(
            n => n % divisor == 0,
            error ?? NumericErrors.NotDivisibleBy(divisor));
}
