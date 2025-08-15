using FluentUnions.Errors;

namespace FluentUnions;

/// <summary>Provides pre-defined validation predicates for collection values in <see cref="Result{T}"/> types.</summary>
public static partial class EnsureBuilderExtensions
{
    #region Base IEnumerable<T> Methods

    /// <summary>
    /// Ensures that the collection is not empty.
    /// </summary>
    /// <typeparam name="T">The type of elements in the collection.</typeparam>
    /// <param name="ensure">The ensure builder for the collection.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the collection is not empty.</returns>
    public static Result<IEnumerable<T>> NotEmpty<T>(
        in this EnsureBuilder<IEnumerable<T>> ensure,
        Error? error = null) =>
        ensure.Satisfies(c => c.Any(), error ?? CollectionErrors.Empty);

    /// <summary>
    /// Ensures that the collection is empty.
    /// </summary>
    /// <typeparam name="T">The type of elements in the collection.</typeparam>
    /// <param name="ensure">The ensure builder for the collection.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A unit result indicating success if the collection is empty; otherwise, a failure result.</returns>
    public static Result Empty<T>(
        in this EnsureBuilder<IEnumerable<T>> ensure,
        Error? error = null) =>
        ensure.Satisfies(c => !c.Any(), error ?? CollectionErrors.NotEmpty).DiscardValue();

    /// <summary>
    /// Ensures that the collection has exactly the specified number of elements.
    /// </summary>
    /// <typeparam name="T">The type of elements in the collection.</typeparam>
    /// <param name="ensure">The ensure builder for the collection.</param>
    /// <param name="expected">The expected number of elements.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the collection has the expected count.</returns>
    public static Result<IEnumerable<T>> HasCount<T>(
        in this EnsureBuilder<IEnumerable<T>> ensure,
        int expected,
        Error? error = null) =>
        ensure.Satisfies(c => c.Count() == expected, error ?? CollectionErrors.InvalidCount(expected));

    /// <summary>
    /// Ensures that the collection has at least the specified number of elements.
    /// </summary>
    /// <typeparam name="T">The type of elements in the collection.</typeparam>
    /// <param name="ensure">The ensure builder for the collection.</param>
    /// <param name="min">The minimum number of elements.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the collection has at least the minimum count.</returns>
    public static Result<IEnumerable<T>> HasMinCount<T>(
        in this EnsureBuilder<IEnumerable<T>> ensure,
        int min,
        Error? error = null) =>
        ensure.Satisfies(c => c.Count() >= min, error ?? CollectionErrors.TooFewElements(min));

    /// <summary>
    /// Ensures that the collection has at most the specified number of elements.
    /// </summary>
    /// <typeparam name="T">The type of elements in the collection.</typeparam>
    /// <param name="ensure">The ensure builder for the collection.</param>
    /// <param name="max">The maximum number of elements.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the collection has at most the maximum count.</returns>
    public static Result<IEnumerable<T>> HasMaxCount<T>(
        in this EnsureBuilder<IEnumerable<T>> ensure,
        int max,
        Error? error = null) =>
        ensure.Satisfies(c => c.Count() <= max, error ?? CollectionErrors.TooManyElements(max));

    /// <summary>
    /// Ensures that the collection contains the specified item.
    /// </summary>
    /// <typeparam name="T">The type of elements in the collection.</typeparam>
    /// <param name="ensure">The ensure builder for the collection.</param>
    /// <param name="item">The item that must be present in the collection.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the collection contains the item.</returns>
    public static Result<IEnumerable<T>> Contains<T>(
        in this EnsureBuilder<IEnumerable<T>> ensure,
        T item,
        Error? error = null) =>
        ensure.Satisfies(c => c.Contains(item), error ?? CollectionErrors.ItemNotFound);

    /// <summary>
    /// Ensures that the collection does not contain the specified item.
    /// </summary>
    /// <typeparam name="T">The type of elements in the collection.</typeparam>
    /// <param name="ensure">The ensure builder for the collection.</param>
    /// <param name="item">The item that must not be present in the collection.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates the collection does not contain the item.</returns>
    public static Result<IEnumerable<T>> NotContains<T>(
        in this EnsureBuilder<IEnumerable<T>> ensure,
        T item,
        Error? error = null) =>
        ensure.Satisfies(c => !c.Contains(item), error ?? CollectionErrors.ForbiddenItemFound);

    /// <summary>
    /// Ensures that all elements in the collection satisfy the specified predicate.
    /// </summary>
    /// <typeparam name="T">The type of elements in the collection.</typeparam>
    /// <param name="ensure">The ensure builder for the collection.</param>
    /// <param name="predicate">The predicate that all elements must satisfy.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates all elements satisfy the predicate.</returns>
    public static Result<IEnumerable<T>> AllMatch<T>(
        in this EnsureBuilder<IEnumerable<T>> ensure,
        Predicate<T> predicate,
        Error? error = null) =>
        ensure.Satisfies(c => c.All(x => predicate(x)), error ?? CollectionErrors.NotAllMatch);

    /// <summary>
    /// Ensures that at least one element in the collection satisfies the specified predicate.
    /// </summary>
    /// <typeparam name="T">The type of elements in the collection.</typeparam>
    /// <param name="ensure">The ensure builder for the collection.</param>
    /// <param name="predicate">The predicate that at least one element must satisfy.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates at least one element satisfies the predicate.</returns>
    public static Result<IEnumerable<T>> AnyMatch<T>(
        in this EnsureBuilder<IEnumerable<T>> ensure,
        Predicate<T> predicate,
        Error? error = null) =>
        ensure.Satisfies(c => c.Any(x => predicate(x)), error ?? CollectionErrors.NoneMatch);

    /// <summary>
    /// Ensures that no elements in the collection satisfy the specified predicate.
    /// </summary>
    /// <typeparam name="T">The type of elements in the collection.</typeparam>
    /// <param name="ensure">The ensure builder for the collection.</param>
    /// <param name="predicate">The predicate that no elements must satisfy.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates no elements satisfy the predicate.</returns>
    public static Result<IEnumerable<T>> NoneMatch<T>(
        in this EnsureBuilder<IEnumerable<T>> ensure,
        Predicate<T> predicate,
        Error? error = null) =>
        ensure.Satisfies(c => !c.Any(x => predicate(x)), error ?? CollectionErrors.SomeMatch);

    /// <summary>
    /// Ensures that all elements in the collection are unique (no duplicates).
    /// </summary>
    /// <typeparam name="T">The type of elements in the collection.</typeparam>
    /// <param name="ensure">The ensure builder for the collection.</param>
    /// <param name="error">Optional custom error. If null, a default error message will be used.</param>
    /// <returns>A result that validates all elements are unique.</returns>
    public static Result<IEnumerable<T>> Unique<T>(
        in this EnsureBuilder<IEnumerable<T>> ensure,
        Error? error = null) =>
        ensure.Satisfies(c =>
        {
            var list = c.ToList();
            return list.Count == list.Distinct().Count();
        }, error ?? CollectionErrors.DuplicatesFound);

    #endregion

    #region List<T> Overloads

    /// <summary>
    /// Ensures that the list is not empty.
    /// </summary>
    public static Result<List<T>> NotEmpty<T>(
        in this EnsureBuilder<List<T>> ensure,
        Error? error = null) =>
        ensure.Satisfies(c => c.Count > 0, error ?? CollectionErrors.Empty);

    /// <summary>
    /// Ensures that the list is empty.
    /// </summary>
    public static Result Empty<T>(
        in this EnsureBuilder<List<T>> ensure,
        Error? error = null) =>
        ensure.Satisfies(c => c.Count == 0, error ?? CollectionErrors.NotEmpty).DiscardValue();

    /// <summary>
    /// Ensures that the list has exactly the specified number of elements.
    /// </summary>
    public static Result<List<T>> HasCount<T>(
        in this EnsureBuilder<List<T>> ensure,
        int expected,
        Error? error = null) =>
        ensure.Satisfies(c => c.Count == expected, error ?? CollectionErrors.InvalidCount(expected));

    /// <summary>
    /// Ensures that the list has at least the specified number of elements.
    /// </summary>
    public static Result<List<T>> HasMinCount<T>(
        in this EnsureBuilder<List<T>> ensure,
        int min,
        Error? error = null) =>
        ensure.Satisfies(c => c.Count >= min, error ?? CollectionErrors.TooFewElements(min));

    /// <summary>
    /// Ensures that the list has at most the specified number of elements.
    /// </summary>
    public static Result<List<T>> HasMaxCount<T>(
        in this EnsureBuilder<List<T>> ensure,
        int max,
        Error? error = null) =>
        ensure.Satisfies(c => c.Count <= max, error ?? CollectionErrors.TooManyElements(max));

    /// <summary>
    /// Ensures that the list contains the specified item.
    /// </summary>
    public static Result<List<T>> Contains<T>(
        in this EnsureBuilder<List<T>> ensure,
        T item,
        Error? error = null) =>
        ensure.Satisfies(c => c.Contains(item), error ?? CollectionErrors.ItemNotFound);

    /// <summary>
    /// Ensures that the list does not contain the specified item.
    /// </summary>
    public static Result<List<T>> NotContains<T>(
        in this EnsureBuilder<List<T>> ensure,
        T item,
        Error? error = null) =>
        ensure.Satisfies(c => !c.Contains(item), error ?? CollectionErrors.ForbiddenItemFound);

    /// <summary>
    /// Ensures that all elements in the list satisfy the specified predicate.
    /// </summary>
    public static Result<List<T>> AllMatch<T>(
        in this EnsureBuilder<List<T>> ensure,
        Predicate<T> predicate,
        Error? error = null) =>
        ensure.Satisfies(c => c.TrueForAll(predicate), error ?? CollectionErrors.NotAllMatch);

    /// <summary>
    /// Ensures that at least one element in the list satisfies the specified predicate.
    /// </summary>
    public static Result<List<T>> AnyMatch<T>(
        in this EnsureBuilder<List<T>> ensure,
        Predicate<T> predicate,
        Error? error = null) =>
        ensure.Satisfies(c => c.Exists(predicate), error ?? CollectionErrors.NoneMatch);

    /// <summary>
    /// Ensures that no elements in the list satisfy the specified predicate.
    /// </summary>
    public static Result<List<T>> NoneMatch<T>(
        in this EnsureBuilder<List<T>> ensure,
        Predicate<T> predicate,
        Error? error = null) =>
        ensure.Satisfies(c => !c.Exists(predicate), error ?? CollectionErrors.SomeMatch);

    /// <summary>
    /// Ensures that all elements in the list are unique (no duplicates).
    /// </summary>
    public static Result<List<T>> Unique<T>(
        in this EnsureBuilder<List<T>> ensure,
        Error? error = null) =>
        ensure.Satisfies(c => c.Count == c.Distinct().Count(), error ?? CollectionErrors.DuplicatesFound);

    #endregion

    #region T[] Array Overloads

    /// <summary>
    /// Ensures that the array is not empty.
    /// </summary>
    public static Result<T[]> NotEmpty<T>(
        in this EnsureBuilder<T[]> ensure,
        Error? error = null) =>
        ensure.Satisfies(c => c.Length > 0, error ?? CollectionErrors.Empty);

    /// <summary>
    /// Ensures that the array is empty.
    /// </summary>
    public static Result Empty<T>(
        in this EnsureBuilder<T[]> ensure,
        Error? error = null) =>
        ensure.Satisfies(c => c.Length == 0, error ?? CollectionErrors.NotEmpty).DiscardValue();

    /// <summary>
    /// Ensures that the array has exactly the specified number of elements.
    /// </summary>
    public static Result<T[]> HasCount<T>(
        in this EnsureBuilder<T[]> ensure,
        int expected,
        Error? error = null) =>
        ensure.Satisfies(c => c.Length == expected, error ?? CollectionErrors.InvalidCount(expected));

    /// <summary>
    /// Ensures that the array has at least the specified number of elements.
    /// </summary>
    public static Result<T[]> HasMinCount<T>(
        in this EnsureBuilder<T[]> ensure,
        int min,
        Error? error = null) =>
        ensure.Satisfies(c => c.Length >= min, error ?? CollectionErrors.TooFewElements(min));

    /// <summary>
    /// Ensures that the array has at most the specified number of elements.
    /// </summary>
    public static Result<T[]> HasMaxCount<T>(
        in this EnsureBuilder<T[]> ensure,
        int max,
        Error? error = null) =>
        ensure.Satisfies(c => c.Length <= max, error ?? CollectionErrors.TooManyElements(max));

    /// <summary>
    /// Ensures that the array contains the specified item.
    /// </summary>
    public static Result<T[]> Contains<T>(
        in this EnsureBuilder<T[]> ensure,
        T item,
        Error? error = null) =>
        ensure.Satisfies(c => Array.IndexOf(c, item) != -1, error ?? CollectionErrors.ItemNotFound);

    /// <summary>
    /// Ensures that the array does not contain the specified item.
    /// </summary>
    public static Result<T[]> NotContains<T>(
        in this EnsureBuilder<T[]> ensure,
        T item,
        Error? error = null) =>
        ensure.Satisfies(c => Array.IndexOf(c, item) == -1, error ?? CollectionErrors.ForbiddenItemFound);

    /// <summary>
    /// Ensures that all elements in the array satisfy the specified predicate.
    /// </summary>
    public static Result<T[]> AllMatch<T>(
        in this EnsureBuilder<T[]> ensure,
        Predicate<T> predicate,
        Error? error = null) =>
        ensure.Satisfies(c => Array.TrueForAll(c, predicate), error ?? CollectionErrors.NotAllMatch);

    /// <summary>
    /// Ensures that at least one element in the array satisfies the specified predicate.
    /// </summary>
    public static Result<T[]> AnyMatch<T>(
        in this EnsureBuilder<T[]> ensure,
        Predicate<T> predicate,
        Error? error = null) =>
        ensure.Satisfies(c => Array.Exists(c, predicate), error ?? CollectionErrors.NoneMatch);

    /// <summary>
    /// Ensures that no elements in the array satisfy the specified predicate.
    /// </summary>
    public static Result<T[]> NoneMatch<T>(
        in this EnsureBuilder<T[]> ensure,
        Predicate<T> predicate,
        Error? error = null) =>
        ensure.Satisfies(c => !Array.Exists(c, predicate), error ?? CollectionErrors.SomeMatch);

    /// <summary>
    /// Ensures that all elements in the array are unique (no duplicates).
    /// </summary>
    public static Result<T[]> Unique<T>(
        in this EnsureBuilder<T[]> ensure,
        Error? error = null) =>
        ensure.Satisfies(c => c.Length == c.Distinct().Count(), error ?? CollectionErrors.DuplicatesFound);

    #endregion

    #region HashSet<T> Overloads

    /// <summary>
    /// Ensures that the HashSet is not empty.
    /// </summary>
    public static Result<HashSet<T>> NotEmpty<T>(
        in this EnsureBuilder<HashSet<T>> ensure,
        Error? error = null) =>
        ensure.Satisfies(c => c.Count > 0, error ?? CollectionErrors.Empty);

    /// <summary>
    /// Ensures that the HashSet is empty.
    /// </summary>
    public static Result Empty<T>(
        in this EnsureBuilder<HashSet<T>> ensure,
        Error? error = null) =>
        ensure.Satisfies(c => c.Count == 0, error ?? CollectionErrors.NotEmpty).DiscardValue();

    /// <summary>
    /// Ensures that the HashSet has exactly the specified number of elements.
    /// </summary>
    public static Result<HashSet<T>> HasCount<T>(
        in this EnsureBuilder<HashSet<T>> ensure,
        int expected,
        Error? error = null) =>
        ensure.Satisfies(c => c.Count == expected, error ?? CollectionErrors.InvalidCount(expected));

    /// <summary>
    /// Ensures that the HashSet has at least the specified number of elements.
    /// </summary>
    public static Result<HashSet<T>> HasMinCount<T>(
        in this EnsureBuilder<HashSet<T>> ensure,
        int min,
        Error? error = null) =>
        ensure.Satisfies(c => c.Count >= min, error ?? CollectionErrors.TooFewElements(min));

    /// <summary>
    /// Ensures that the HashSet has at most the specified number of elements.
    /// </summary>
    public static Result<HashSet<T>> HasMaxCount<T>(
        in this EnsureBuilder<HashSet<T>> ensure,
        int max,
        Error? error = null) =>
        ensure.Satisfies(c => c.Count <= max, error ?? CollectionErrors.TooManyElements(max));

    /// <summary>
    /// Ensures that the HashSet contains the specified item.
    /// </summary>
    public static Result<HashSet<T>> Contains<T>(
        in this EnsureBuilder<HashSet<T>> ensure,
        T item,
        Error? error = null) =>
        ensure.Satisfies(c => c.Contains(item), error ?? CollectionErrors.ItemNotFound);

    /// <summary>
    /// Ensures that the HashSet does not contain the specified item.
    /// </summary>
    public static Result<HashSet<T>> NotContains<T>(
        in this EnsureBuilder<HashSet<T>> ensure,
        T item,
        Error? error = null) =>
        ensure.Satisfies(c => !c.Contains(item), error ?? CollectionErrors.ForbiddenItemFound);

    /// <summary>
    /// Ensures that all elements in the HashSet satisfy the specified predicate.
    /// </summary>
    public static Result<HashSet<T>> AllMatch<T>(
        in this EnsureBuilder<HashSet<T>> ensure,
        Predicate<T> predicate,
        Error? error = null) =>
        ensure.Satisfies(c => c.All(x => predicate(x)), error ?? CollectionErrors.NotAllMatch);

    /// <summary>
    /// Ensures that at least one element in the HashSet satisfies the specified predicate.
    /// </summary>
    public static Result<HashSet<T>> AnyMatch<T>(
        in this EnsureBuilder<HashSet<T>> ensure,
        Predicate<T> predicate,
        Error? error = null) =>
        ensure.Satisfies(c => c.Any(x => predicate(x)), error ?? CollectionErrors.NoneMatch);

    /// <summary>
    /// Ensures that no elements in the HashSet satisfy the specified predicate.
    /// </summary>
    public static Result<HashSet<T>> NoneMatch<T>(
        in this EnsureBuilder<HashSet<T>> ensure,
        Predicate<T> predicate,
        Error? error = null) =>
        ensure.Satisfies(c => !c.Any(x => predicate(x)), error ?? CollectionErrors.SomeMatch);

    // Note: Unique is not needed for HashSet as it inherently contains unique elements

    #endregion

    #region Queue<T> Overloads

    /// <summary>
    /// Ensures that the queue is not empty.
    /// </summary>
    public static Result<Queue<T>> NotEmpty<T>(
        in this EnsureBuilder<Queue<T>> ensure,
        Error? error = null) =>
        ensure.Satisfies(c => c.Count > 0, error ?? CollectionErrors.Empty);

    /// <summary>
    /// Ensures that the queue is empty.
    /// </summary>
    public static Result Empty<T>(
        in this EnsureBuilder<Queue<T>> ensure,
        Error? error = null) =>
        ensure.Satisfies(c => c.Count == 0, error ?? CollectionErrors.NotEmpty).DiscardValue();

    /// <summary>
    /// Ensures that the queue has exactly the specified number of elements.
    /// </summary>
    public static Result<Queue<T>> HasCount<T>(
        in this EnsureBuilder<Queue<T>> ensure,
        int expected,
        Error? error = null) =>
        ensure.Satisfies(c => c.Count == expected, error ?? CollectionErrors.InvalidCount(expected));

    /// <summary>
    /// Ensures that the queue has at least the specified number of elements.
    /// </summary>
    public static Result<Queue<T>> HasMinCount<T>(
        in this EnsureBuilder<Queue<T>> ensure,
        int min,
        Error? error = null) =>
        ensure.Satisfies(c => c.Count >= min, error ?? CollectionErrors.TooFewElements(min));

    /// <summary>
    /// Ensures that the queue has at most the specified number of elements.
    /// </summary>
    public static Result<Queue<T>> HasMaxCount<T>(
        in this EnsureBuilder<Queue<T>> ensure,
        int max,
        Error? error = null) =>
        ensure.Satisfies(c => c.Count <= max, error ?? CollectionErrors.TooManyElements(max));

    /// <summary>
    /// Ensures that the queue contains the specified item.
    /// </summary>
    public static Result<Queue<T>> Contains<T>(
        in this EnsureBuilder<Queue<T>> ensure,
        T item,
        Error? error = null) =>
        ensure.Satisfies(c => c.Contains(item), error ?? CollectionErrors.ItemNotFound);

    /// <summary>
    /// Ensures that the queue does not contain the specified item.
    /// </summary>
    public static Result<Queue<T>> NotContains<T>(
        in this EnsureBuilder<Queue<T>> ensure,
        T item,
        Error? error = null) =>
        ensure.Satisfies(c => !c.Contains(item), error ?? CollectionErrors.ForbiddenItemFound);

    /// <summary>
    /// Ensures that all elements in the queue satisfy the specified predicate.
    /// </summary>
    public static Result<Queue<T>> AllMatch<T>(
        in this EnsureBuilder<Queue<T>> ensure,
        Predicate<T> predicate,
        Error? error = null) =>
        ensure.Satisfies(c => c.All(x => predicate(x)), error ?? CollectionErrors.NotAllMatch);

    /// <summary>
    /// Ensures that at least one element in the queue satisfies the specified predicate.
    /// </summary>
    public static Result<Queue<T>> AnyMatch<T>(
        in this EnsureBuilder<Queue<T>> ensure,
        Predicate<T> predicate,
        Error? error = null) =>
        ensure.Satisfies(c => c.Any(x => predicate(x)), error ?? CollectionErrors.NoneMatch);

    /// <summary>
    /// Ensures that no elements in the queue satisfy the specified predicate.
    /// </summary>
    public static Result<Queue<T>> NoneMatch<T>(
        in this EnsureBuilder<Queue<T>> ensure,
        Predicate<T> predicate,
        Error? error = null) =>
        ensure.Satisfies(c => !c.Any(x => predicate(x)), error ?? CollectionErrors.SomeMatch);

    /// <summary>
    /// Ensures that all elements in the queue are unique (no duplicates).
    /// </summary>
    public static Result<Queue<T>> Unique<T>(
        in this EnsureBuilder<Queue<T>> ensure,
        Error? error = null) =>
        ensure.Satisfies(c => c.Count == c.Distinct().Count(), error ?? CollectionErrors.DuplicatesFound);

    #endregion

    #region Stack<T> Overloads

    /// <summary>
    /// Ensures that the stack is not empty.
    /// </summary>
    public static Result<Stack<T>> NotEmpty<T>(
        in this EnsureBuilder<Stack<T>> ensure,
        Error? error = null) =>
        ensure.Satisfies(c => c.Count > 0, error ?? CollectionErrors.Empty);

    /// <summary>
    /// Ensures that the stack is empty.
    /// </summary>
    public static Result Empty<T>(
        in this EnsureBuilder<Stack<T>> ensure,
        Error? error = null) =>
        ensure.Satisfies(c => c.Count == 0, error ?? CollectionErrors.NotEmpty).DiscardValue();

    /// <summary>
    /// Ensures that the stack has exactly the specified number of elements.
    /// </summary>
    public static Result<Stack<T>> HasCount<T>(
        in this EnsureBuilder<Stack<T>> ensure,
        int expected,
        Error? error = null) =>
        ensure.Satisfies(c => c.Count == expected, error ?? CollectionErrors.InvalidCount(expected));

    /// <summary>
    /// Ensures that the stack has at least the specified number of elements.
    /// </summary>
    public static Result<Stack<T>> HasMinCount<T>(
        in this EnsureBuilder<Stack<T>> ensure,
        int min,
        Error? error = null) =>
        ensure.Satisfies(c => c.Count >= min, error ?? CollectionErrors.TooFewElements(min));

    /// <summary>
    /// Ensures that the stack has at most the specified number of elements.
    /// </summary>
    public static Result<Stack<T>> HasMaxCount<T>(
        in this EnsureBuilder<Stack<T>> ensure,
        int max,
        Error? error = null) =>
        ensure.Satisfies(c => c.Count <= max, error ?? CollectionErrors.TooManyElements(max));

    /// <summary>
    /// Ensures that the stack contains the specified item.
    /// </summary>
    public static Result<Stack<T>> Contains<T>(
        in this EnsureBuilder<Stack<T>> ensure,
        T item,
        Error? error = null) =>
        ensure.Satisfies(c => c.Contains(item), error ?? CollectionErrors.ItemNotFound);

    /// <summary>
    /// Ensures that the stack does not contain the specified item.
    /// </summary>
    public static Result<Stack<T>> NotContains<T>(
        in this EnsureBuilder<Stack<T>> ensure,
        T item,
        Error? error = null) =>
        ensure.Satisfies(c => !c.Contains(item), error ?? CollectionErrors.ForbiddenItemFound);

    /// <summary>
    /// Ensures that all elements in the stack satisfy the specified predicate.
    /// </summary>
    public static Result<Stack<T>> AllMatch<T>(
        in this EnsureBuilder<Stack<T>> ensure,
        Predicate<T> predicate,
        Error? error = null) =>
        ensure.Satisfies(c => c.All(x => predicate(x)), error ?? CollectionErrors.NotAllMatch);

    /// <summary>
    /// Ensures that at least one element in the stack satisfies the specified predicate.
    /// </summary>
    public static Result<Stack<T>> AnyMatch<T>(
        in this EnsureBuilder<Stack<T>> ensure,
        Predicate<T> predicate,
        Error? error = null) =>
        ensure.Satisfies(c => c.Any(x => predicate(x)), error ?? CollectionErrors.NoneMatch);

    /// <summary>
    /// Ensures that no elements in the stack satisfy the specified predicate.
    /// </summary>
    public static Result<Stack<T>> NoneMatch<T>(
        in this EnsureBuilder<Stack<T>> ensure,
        Predicate<T> predicate,
        Error? error = null) =>
        ensure.Satisfies(c => !c.Any(x => predicate(x)), error ?? CollectionErrors.SomeMatch);

    /// <summary>
    /// Ensures that all elements in the stack are unique (no duplicates).
    /// </summary>
    public static Result<Stack<T>> Unique<T>(
        in this EnsureBuilder<Stack<T>> ensure,
        Error? error = null) =>
        ensure.Satisfies(c => c.Count == c.Distinct().Count(), error ?? CollectionErrors.DuplicatesFound);

    #endregion

    #region Dictionary<TKey, TValue> Overloads

    /// <summary>
    /// Ensures that the dictionary is not empty.
    /// </summary>
    public static Result<Dictionary<TKey, TValue>> NotEmpty<TKey, TValue>(
        in this EnsureBuilder<Dictionary<TKey, TValue>> ensure,
        Error? error = null)
        where TKey : notnull =>
        ensure.Satisfies(c => c.Count > 0, error ?? CollectionErrors.Empty);

    /// <summary>
    /// Ensures that the dictionary is empty.
    /// </summary>
    public static Result Empty<TKey, TValue>(
        in this EnsureBuilder<Dictionary<TKey, TValue>> ensure,
        Error? error = null)
        where TKey : notnull =>
        ensure.Satisfies(c => c.Count == 0, error ?? CollectionErrors.NotEmpty).DiscardValue();

    /// <summary>
    /// Ensures that the dictionary has exactly the specified number of key-value pairs.
    /// </summary>
    public static Result<Dictionary<TKey, TValue>> HasCount<TKey, TValue>(
        in this EnsureBuilder<Dictionary<TKey, TValue>> ensure,
        int expected,
        Error? error = null)
        where TKey : notnull =>
        ensure.Satisfies(c => c.Count == expected, error ?? CollectionErrors.InvalidCount(expected));

    /// <summary>
    /// Ensures that the dictionary has at least the specified number of key-value pairs.
    /// </summary>
    public static Result<Dictionary<TKey, TValue>> HasMinCount<TKey, TValue>(
        in this EnsureBuilder<Dictionary<TKey, TValue>> ensure,
        int min,
        Error? error = null)
        where TKey : notnull =>
        ensure.Satisfies(c => c.Count >= min, error ?? CollectionErrors.TooFewElements(min));

    /// <summary>
    /// Ensures that the dictionary has at most the specified number of key-value pairs.
    /// </summary>
    public static Result<Dictionary<TKey, TValue>> HasMaxCount<TKey, TValue>(
        in this EnsureBuilder<Dictionary<TKey, TValue>> ensure,
        int max,
        Error? error = null)
        where TKey : notnull =>
        ensure.Satisfies(c => c.Count <= max, error ?? CollectionErrors.TooManyElements(max));

    /// <summary>
    /// Ensures that the dictionary contains the specified key.
    /// </summary>
    public static Result<Dictionary<TKey, TValue>> ContainsKey<TKey, TValue>(
        in this EnsureBuilder<Dictionary<TKey, TValue>> ensure,
        TKey key,
        Error? error = null)
        where TKey : notnull =>
        ensure.Satisfies(c => c.ContainsKey(key), error ?? CollectionErrors.KeyNotFound);

    /// <summary>
    /// Ensures that the dictionary does not contain the specified key.
    /// </summary>
    public static Result<Dictionary<TKey, TValue>> NotContainsKey<TKey, TValue>(
        in this EnsureBuilder<Dictionary<TKey, TValue>> ensure,
        TKey key,
        Error? error = null)
        where TKey : notnull =>
        ensure.Satisfies(c => !c.ContainsKey(key), error ?? CollectionErrors.ForbiddenKeyFound);

    /// <summary>
    /// Ensures that the dictionary contains the specified value.
    /// </summary>
    public static Result<Dictionary<TKey, TValue>> ContainsValue<TKey, TValue>(
        in this EnsureBuilder<Dictionary<TKey, TValue>> ensure,
        TValue value,
        Error? error = null)
        where TKey : notnull =>
        ensure.Satisfies(c => c.ContainsValue(value), error ?? CollectionErrors.ValueNotFound);

    #endregion
}
