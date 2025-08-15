namespace FluentUnions;

/// <summary>
/// Provides collection operations for working with collections of <see cref="Result"/> instances.
/// </summary>
public static partial class UnitResultExtensions
{
    /// <summary>
    /// Applies a function that returns a result to each element of a collection and sequences the results.
    /// </summary>
    /// <typeparam name="TSource">The type of elements in the source collection.</typeparam>
    /// <param name="source">The source collection to traverse.</param>
    /// <param name="operation">A function to apply to each element that returns a result.</param>
    /// <returns>
    /// A successful result if all operations were successful;
    /// otherwise, a failure result with the first error encountered.
    /// </returns>
    /// <remarks>
    /// This method combines mapping and sequencing in a single operation. It's useful
    /// for applying the same validation or operation to multiple items.
    /// </remarks>
    /// <example>
    /// <code>
    /// var files = new[] { "file1.txt", "file2.txt", "file3.txt" };
    /// var result = files.Traverse(file => ValidateFile(file)); // Unit Result
    /// </code>
    /// </example>
    public static Result Traverse<TSource>(
        this IEnumerable<TSource> source,
        Func<TSource, Result> operation)
    {
        foreach (var item in source)
        {
            var result = operation(item);
            if (result.IsFailure)
                return result;
        }

        return Result.Success();
    }
}
