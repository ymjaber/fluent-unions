namespace FluentUnions;

/// <summary>
/// Provides extension methods for working with collections of <see cref="Result{TValue}"/> instances.
/// </summary>
public static partial class ValueResultExtensions
{
    /// <summary>
    /// Applies a function that returns a result to each element of a collection and sequences the results.
    /// </summary>
    /// <typeparam name="TSource">The type of elements in the source collection.</typeparam>
    /// <typeparam name="TTarget">The type of value in the resulting results.</typeparam>
    /// <param name="source">The source collection to traverse.</param>
    /// <param name="selector">A function to apply to each element that returns a result.</param>
    /// <returns>
    /// A successful result containing all transformed values if all operations were successful;
    /// otherwise, a failure result with the first error encountered.
    /// </returns>
    /// <remarks>
    /// This method combines mapping and sequencing in a single operation. It's equivalent to
    /// calling Select followed by Sequence but more efficient.
    /// </remarks>
    /// <example>
    /// <code>
    /// var numbers = new[] { "1", "2", "3" };
    /// var parsed = numbers.Traverse(s => ParseInt(s)); // Result&lt;IEnumerable&lt;int&gt;&gt;
    /// </code>
    /// </example>
    public static Result<IEnumerable<TTarget>> Traverse<TSource, TTarget>(
        this IEnumerable<TSource> source,
        Func<TSource, Result<TTarget>> selector)
    {
        var results = new List<TTarget>();

        foreach (var item in source)
        {
            var result = selector(item);
            if (result.IsFailure)
                return Result.Failure<IEnumerable<TTarget>>(result.Error);

            results.Add(result.Value);
        }

        return Result.Success<IEnumerable<TTarget>>(results);
    }
}
