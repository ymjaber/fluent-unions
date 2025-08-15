namespace FluentUnions.Errors;

/// <summary>
/// Provides pre-defined validation errors for TimeSpan validation scenarios.
/// </summary>
public static class TimeSpanErrors
{
    /// <summary>
    /// Gets a validation error indicating that a TimeSpan value is not positive when it should be.
    /// </summary>
    public static readonly ValidationError NotPositive = new(
        "TimeSpanError.NotPositive",
        "TimeSpan must be positive.");

    /// <summary>
    /// Gets a validation error indicating that a TimeSpan value is not negative when it should be.
    /// </summary>
    public static readonly ValidationError NotNegative = new(
        "TimeSpanError.NotNegative",
        "TimeSpan must be negative.");

    /// <summary>
    /// Gets a validation error indicating that a TimeSpan value is not zero when it should be.
    /// </summary>
    public static readonly ValidationError NotZero = new(
        "TimeSpanError.NotZero",
        "TimeSpan must be zero.");

    /// <summary>
    /// Gets a validation error indicating that a TimeSpan value is zero when it should not be.
    /// </summary>
    public static readonly ValidationError Zero = new(
        "TimeSpanError.Zero",
        "TimeSpan cannot be zero.");

    /// <summary>
    /// Gets a validation error indicating that a TimeSpan value is positive when it should not be.
    /// </summary>
    public static readonly ValidationError Positive = new(
        "TimeSpanError.Positive",
        "TimeSpan cannot be positive.");

    /// <summary>
    /// Gets a validation error indicating that a TimeSpan value is negative when it should not be.
    /// </summary>
    public static readonly ValidationError Negative = new(
        "TimeSpanError.Negative",
        "TimeSpan cannot be negative.");
}
