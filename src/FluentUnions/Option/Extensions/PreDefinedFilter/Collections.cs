using System.Runtime.CompilerServices;

namespace FluentUnions;

/// <summary>Provides pre-defined filter methods for collection values in <see cref="Option{T}"/> types.</summary>
public static partial class FilterBuilderExtensions
{
    #region Base IEnumerable<T> Methods

    /// <summary>
    /// Filters options where the collection is not empty.
    /// </summary>
    /// <typeparam name="T">The type of elements in the collection.</typeparam>
    /// <param name="filter">The filter builder for the collection.</param>
    /// <returns>An option that validates the collection is not empty.</returns>
    public static Option<IEnumerable<T>> NotEmpty<T>(in this FilterBuilder<IEnumerable<T>> filter) =>
        filter.Satisfies(c => c.Any());

    /// <summary>
    /// Filters options where the collection is empty.
    /// </summary>
    /// <typeparam name="T">The type of elements in the collection.</typeparam>
    /// <param name="filter">The filter builder for the collection.</param>
    /// <returns>True if the collection is empty; otherwise, false.</returns>
    public static bool Empty<T>(in this FilterBuilder<IEnumerable<T>> filter) =>
        filter.Satisfies(c => !c.Any()).IsSome;

    /// <summary>
    /// Filters options where the collection has exactly the specified number of elements.
    /// </summary>
    /// <typeparam name="T">The type of elements in the collection.</typeparam>
    /// <param name="filter">The filter builder for the collection.</param>
    /// <param name="expected">The expected number of elements.</param>
    /// <returns>An option that validates the collection has the expected count.</returns>
    public static Option<IEnumerable<T>> HasCount<T>(in this FilterBuilder<IEnumerable<T>> filter, int expected) =>
        filter.Satisfies(c => c.Count() == expected);

    /// <summary>
    /// Filters options where the collection has at least the specified number of elements.
    /// </summary>
    /// <typeparam name="T">The type of elements in the collection.</typeparam>
    /// <param name="filter">The filter builder for the collection.</param>
    /// <param name="min">The minimum number of elements.</param>
    /// <returns>An option that validates the collection has at least the minimum count.</returns>
    public static Option<IEnumerable<T>> HasMinCount<T>(in this FilterBuilder<IEnumerable<T>> filter, int min) =>
        filter.Satisfies(c => c.Count() >= min);

    /// <summary>
    /// Filters options where the collection has at most the specified number of elements.
    /// </summary>
    /// <typeparam name="T">The type of elements in the collection.</typeparam>
    /// <param name="filter">The filter builder for the collection.</param>
    /// <param name="max">The maximum number of elements.</param>
    /// <returns>An option that validates the collection has at most the maximum count.</returns>
    public static Option<IEnumerable<T>> HasMaxCount<T>(in this FilterBuilder<IEnumerable<T>> filter, int max) =>
        filter.Satisfies(c => c.Count() <= max);

    /// <summary>
    /// Filters options where the collection contains the specified item.
    /// </summary>
    /// <typeparam name="T">The type of elements in the collection.</typeparam>
    /// <param name="filter">The filter builder for the collection.</param>
    /// <param name="item">The item that must be present in the collection.</param>
    /// <returns>An option that validates the collection contains the item.</returns>
    public static Option<IEnumerable<T>> Contains<T>(in this FilterBuilder<IEnumerable<T>> filter, T item) =>
        filter.Satisfies(c => c.Contains(item));

    /// <summary>
    /// Filters options where the collection does not contain the specified item.
    /// </summary>
    /// <typeparam name="T">The type of elements in the collection.</typeparam>
    /// <param name="filter">The filter builder for the collection.</param>
    /// <param name="item">The item that must not be present in the collection.</param>
    /// <returns>An option that validates the collection does not contain the item.</returns>
    public static Option<IEnumerable<T>> NotContains<T>(in this FilterBuilder<IEnumerable<T>> filter, T item) =>
        filter.Satisfies(c => !c.Contains(item));

    /// <summary>
    /// Filters options where all elements in the collection satisfy the specified predicate.
    /// </summary>
    /// <typeparam name="T">The type of elements in the collection.</typeparam>
    /// <param name="filter">The filter builder for the collection.</param>
    /// <param name="predicate">The predicate that all elements must satisfy.</param>
    /// <returns>An option that validates all elements satisfy the predicate.</returns>
    public static Option<IEnumerable<T>> AllMatch<T>(in this FilterBuilder<IEnumerable<T>> filter, Predicate<T> predicate) =>
        filter.Satisfies(c => c.All(x => predicate(x)));

    /// <summary>
    /// Filters options where at least one element in the collection satisfies the specified predicate.
    /// </summary>
    /// <typeparam name="T">The type of elements in the collection.</typeparam>
    /// <param name="filter">The filter builder for the collection.</param>
    /// <param name="predicate">The predicate that at least one element must satisfy.</param>
    /// <returns>An option that validates at least one element satisfies the predicate.</returns>
    public static Option<IEnumerable<T>> AnyMatch<T>(in this FilterBuilder<IEnumerable<T>> filter, Predicate<T> predicate) =>
        filter.Satisfies(c => c.Any(x => predicate(x)));

    /// <summary>
    /// Filters options where no elements in the collection satisfy the specified predicate.
    /// </summary>
    /// <typeparam name="T">The type of elements in the collection.</typeparam>
    /// <param name="filter">The filter builder for the collection.</param>
    /// <param name="predicate">The predicate that no elements must satisfy.</param>
    /// <returns>An option that validates no elements satisfy the predicate.</returns>
    public static Option<IEnumerable<T>> NoneMatch<T>(in this FilterBuilder<IEnumerable<T>> filter, Predicate<T> predicate) =>
        filter.Satisfies(c => !c.Any(x => predicate(x)));

    /// <summary>
    /// Filters options where all elements in the collection are unique (no duplicates).
    /// </summary>
    /// <typeparam name="T">The type of elements in the collection.</typeparam>
    /// <param name="filter">The filter builder for the collection.</param>
    /// <returns>An option that validates all elements are unique.</returns>
    public static Option<IEnumerable<T>> Unique<T>(in this FilterBuilder<IEnumerable<T>> filter) =>
        filter.Satisfies(c =>
        {
            var list = c.ToList();
            return list.Count == list.Distinct().Count();
        });

    #endregion

    #region List<T> Overloads

    /// <summary>
    /// Filters options where the list is not empty.
    /// </summary>
    public static Option<List<T>> NotEmpty<T>(in this FilterBuilder<List<T>> filter) =>
        filter.Satisfies(c => c.Count > 0);

    /// <summary>
    /// Filters options where the list is empty.
    /// </summary>
    public static bool Empty<T>(in this FilterBuilder<List<T>> filter) =>
        filter.Satisfies(c => c.Count == 0).IsSome;

    /// <summary>
    /// Filters options where the list has exactly the specified number of elements.
    /// </summary>
    public static Option<List<T>> HasCount<T>(in this FilterBuilder<List<T>> filter, int expected) =>
        filter.Satisfies(c => c.Count == expected);

    /// <summary>
    /// Filters options where the list has at least the specified number of elements.
    /// </summary>
    public static Option<List<T>> HasMinCount<T>(in this FilterBuilder<List<T>> filter, int min) =>
        filter.Satisfies(c => c.Count >= min);

    /// <summary>
    /// Filters options where the list has at most the specified number of elements.
    /// </summary>
    public static Option<List<T>> HasMaxCount<T>(in this FilterBuilder<List<T>> filter, int max) =>
        filter.Satisfies(c => c.Count <= max);

    /// <summary>
    /// Filters options where the list contains the specified item.
    /// </summary>
    public static Option<List<T>> Contains<T>(in this FilterBuilder<List<T>> filter, T item) =>
        filter.Satisfies(c => c.Contains(item));

    /// <summary>
    /// Filters options where the list does not contain the specified item.
    /// </summary>
    public static Option<List<T>> NotContains<T>(in this FilterBuilder<List<T>> filter, T item) =>
        filter.Satisfies(c => !c.Contains(item));

    /// <summary>
    /// Filters options where all elements in the list satisfy the specified predicate.
    /// </summary>
    public static Option<List<T>> AllMatch<T>(in this FilterBuilder<List<T>> filter, Predicate<T> predicate) =>
        filter.Satisfies(c => c.TrueForAll(predicate));

    /// <summary>
    /// Filters options where at least one element in the list satisfies the specified predicate.
    /// </summary>
    public static Option<List<T>> AnyMatch<T>(in this FilterBuilder<List<T>> filter, Predicate<T> predicate) =>
        filter.Satisfies(c => c.Exists(predicate));

    /// <summary>
    /// Filters options where no elements in the list satisfy the specified predicate.
    /// </summary>
    public static Option<List<T>> NoneMatch<T>(in this FilterBuilder<List<T>> filter, Predicate<T> predicate) =>
        filter.Satisfies(c => !c.Exists(predicate));

    /// <summary>
    /// Filters options where all elements in the list are unique (no duplicates).
    /// </summary>
    public static Option<List<T>> Unique<T>(in this FilterBuilder<List<T>> filter) =>
        filter.Satisfies(c => c.Count == c.Distinct().Count());

    #endregion

    #region T[] Array Overloads

    /// <summary>
    /// Filters options where the array is not empty.
    /// </summary>
    public static Option<T[]> NotEmpty<T>(in this FilterBuilder<T[]> filter) =>
        filter.Satisfies(c => c.Length > 0);

    /// <summary>
    /// Filters options where the array is empty.
    /// </summary>
    public static bool Empty<T>(in this FilterBuilder<T[]> filter) =>
        filter.Satisfies(c => c.Length == 0).IsSome;

    /// <summary>
    /// Filters options where the array has exactly the specified number of elements.
    /// </summary>
    public static Option<T[]> HasCount<T>(in this FilterBuilder<T[]> filter, int expected) =>
        filter.Satisfies(c => c.Length == expected);

    /// <summary>
    /// Filters options where the array has at least the specified number of elements.
    /// </summary>
    public static Option<T[]> HasMinCount<T>(in this FilterBuilder<T[]> filter, int min) =>
        filter.Satisfies(c => c.Length >= min);

    /// <summary>
    /// Filters options where the array has at most the specified number of elements.
    /// </summary>
    public static Option<T[]> HasMaxCount<T>(in this FilterBuilder<T[]> filter, int max) =>
        filter.Satisfies(c => c.Length <= max);

    /// <summary>
    /// Filters options where the array contains the specified item.
    /// </summary>
    public static Option<T[]> Contains<T>(in this FilterBuilder<T[]> filter, T item) =>
        filter.Satisfies(c => Array.IndexOf(c, item) != -1);

    /// <summary>
    /// Filters options where the array does not contain the specified item.
    /// </summary>
    public static Option<T[]> NotContains<T>(in this FilterBuilder<T[]> filter, T item) =>
        filter.Satisfies(c => Array.IndexOf(c, item) == -1);

    /// <summary>
    /// Filters options where all elements in the array satisfy the specified predicate.
    /// </summary>
    public static Option<T[]> AllMatch<T>(in this FilterBuilder<T[]> filter, Predicate<T> predicate) =>
        filter.Satisfies(c => Array.TrueForAll(c, predicate));

    /// <summary>
    /// Filters options where at least one element in the array satisfies the specified predicate.
    /// </summary>
    public static Option<T[]> AnyMatch<T>(in this FilterBuilder<T[]> filter, Predicate<T> predicate) =>
        filter.Satisfies(c => Array.Exists(c, predicate));

    /// <summary>
    /// Filters options where no elements in the array satisfy the specified predicate.
    /// </summary>
    public static Option<T[]> NoneMatch<T>(in this FilterBuilder<T[]> filter, Predicate<T> predicate) =>
        filter.Satisfies(c => !Array.Exists(c, predicate));

    /// <summary>
    /// Filters options where all elements in the array are unique (no duplicates).
    /// </summary>
    public static Option<T[]> Unique<T>(in this FilterBuilder<T[]> filter) =>
        filter.Satisfies(c => c.Length == c.Distinct().Count());

    #endregion

    #region HashSet<T> Overloads

    /// <summary>
    /// Filters options where the HashSet is not empty.
    /// </summary>
    public static Option<HashSet<T>> NotEmpty<T>(in this FilterBuilder<HashSet<T>> filter) =>
        filter.Satisfies(c => c.Count > 0);

    /// <summary>
    /// Filters options where the HashSet is empty.
    /// </summary>
    public static bool Empty<T>(in this FilterBuilder<HashSet<T>> filter) =>
        filter.Satisfies(c => c.Count == 0).IsSome;

    /// <summary>
    /// Filters options where the HashSet has exactly the specified number of elements.
    /// </summary>
    public static Option<HashSet<T>> HasCount<T>(in this FilterBuilder<HashSet<T>> filter, int expected) =>
        filter.Satisfies(c => c.Count == expected);

    /// <summary>
    /// Filters options where the HashSet has at least the specified number of elements.
    /// </summary>
    public static Option<HashSet<T>> HasMinCount<T>(in this FilterBuilder<HashSet<T>> filter, int min) =>
        filter.Satisfies(c => c.Count >= min);

    /// <summary>
    /// Filters options where the HashSet has at most the specified number of elements.
    /// </summary>
    public static Option<HashSet<T>> HasMaxCount<T>(in this FilterBuilder<HashSet<T>> filter, int max) =>
        filter.Satisfies(c => c.Count <= max);

    /// <summary>
    /// Filters options where the HashSet contains the specified item.
    /// </summary>
    public static Option<HashSet<T>> Contains<T>(in this FilterBuilder<HashSet<T>> filter, T item) =>
        filter.Satisfies(c => c.Contains(item));

    /// <summary>
    /// Filters options where the HashSet does not contain the specified item.
    /// </summary>
    public static Option<HashSet<T>> NotContains<T>(in this FilterBuilder<HashSet<T>> filter, T item) =>
        filter.Satisfies(c => !c.Contains(item));

    /// <summary>
    /// Filters options where all elements in the HashSet satisfy the specified predicate.
    /// </summary>
    public static Option<HashSet<T>> AllMatch<T>(in this FilterBuilder<HashSet<T>> filter, Predicate<T> predicate) =>
        filter.Satisfies(c => c.All(x => predicate(x)));

    /// <summary>
    /// Filters options where at least one element in the HashSet satisfies the specified predicate.
    /// </summary>
    public static Option<HashSet<T>> AnyMatch<T>(in this FilterBuilder<HashSet<T>> filter, Predicate<T> predicate) =>
        filter.Satisfies(c => c.Any(x => predicate(x)));

    /// <summary>
    /// Filters options where no elements in the HashSet satisfy the specified predicate.
    /// </summary>
    public static Option<HashSet<T>> NoneMatch<T>(in this FilterBuilder<HashSet<T>> filter, Predicate<T> predicate) =>
        filter.Satisfies(c => !c.Any(x => predicate(x)));

    // Note: Unique is not needed for HashSet as it inherently contains unique elements

    #endregion

    #region Queue<T> Overloads

    /// <summary>
    /// Filters options where the queue is not empty.
    /// </summary>
    public static Option<Queue<T>> NotEmpty<T>(in this FilterBuilder<Queue<T>> filter) =>
        filter.Satisfies(c => c.Count > 0);

    /// <summary>
    /// Filters options where the queue is empty.
    /// </summary>
    public static bool Empty<T>(in this FilterBuilder<Queue<T>> filter) =>
        filter.Satisfies(c => c.Count == 0).IsSome;

    /// <summary>
    /// Filters options where the queue has exactly the specified number of elements.
    /// </summary>
    public static Option<Queue<T>> HasCount<T>(in this FilterBuilder<Queue<T>> filter, int expected) =>
        filter.Satisfies(c => c.Count == expected);

    /// <summary>
    /// Filters options where the queue has at least the specified number of elements.
    /// </summary>
    public static Option<Queue<T>> HasMinCount<T>(in this FilterBuilder<Queue<T>> filter, int min) =>
        filter.Satisfies(c => c.Count >= min);

    /// <summary>
    /// Filters options where the queue has at most the specified number of elements.
    /// </summary>
    public static Option<Queue<T>> HasMaxCount<T>(in this FilterBuilder<Queue<T>> filter, int max) =>
        filter.Satisfies(c => c.Count <= max);

    /// <summary>
    /// Filters options where the queue contains the specified item.
    /// </summary>
    public static Option<Queue<T>> Contains<T>(in this FilterBuilder<Queue<T>> filter, T item) =>
        filter.Satisfies(c => c.Contains(item));

    /// <summary>
    /// Filters options where the queue does not contain the specified item.
    /// </summary>
    public static Option<Queue<T>> NotContains<T>(in this FilterBuilder<Queue<T>> filter, T item) =>
        filter.Satisfies(c => !c.Contains(item));

    /// <summary>
    /// Filters options where all elements in the queue satisfy the specified predicate.
    /// </summary>
    public static Option<Queue<T>> AllMatch<T>(in this FilterBuilder<Queue<T>> filter, Predicate<T> predicate) =>
        filter.Satisfies(c => c.All(x => predicate(x)));

    /// <summary>
    /// Filters options where at least one element in the queue satisfies the specified predicate.
    /// </summary>
    public static Option<Queue<T>> AnyMatch<T>(in this FilterBuilder<Queue<T>> filter, Predicate<T> predicate) =>
        filter.Satisfies(c => c.Any(x => predicate(x)));

    /// <summary>
    /// Filters options where no elements in the queue satisfy the specified predicate.
    /// </summary>
    public static Option<Queue<T>> NoneMatch<T>(in this FilterBuilder<Queue<T>> filter, Predicate<T> predicate) =>
        filter.Satisfies(c => !c.Any(x => predicate(x)));

    /// <summary>
    /// Filters options where all elements in the queue are unique (no duplicates).
    /// </summary>
    public static Option<Queue<T>> Unique<T>(in this FilterBuilder<Queue<T>> filter) =>
        filter.Satisfies(c => c.Count == c.Distinct().Count());

    #endregion

    #region Stack<T> Overloads

    /// <summary>
    /// Filters options where the stack is not empty.
    /// </summary>
    public static Option<Stack<T>> NotEmpty<T>(in this FilterBuilder<Stack<T>> filter) =>
        filter.Satisfies(c => c.Count > 0);

    /// <summary>
    /// Filters options where the stack is empty.
    /// </summary>
    public static bool Empty<T>(in this FilterBuilder<Stack<T>> filter) =>
        filter.Satisfies(c => c.Count == 0).IsSome;

    /// <summary>
    /// Filters options where the stack has exactly the specified number of elements.
    /// </summary>
    public static Option<Stack<T>> HasCount<T>(in this FilterBuilder<Stack<T>> filter, int expected) =>
        filter.Satisfies(c => c.Count == expected);

    /// <summary>
    /// Filters options where the stack has at least the specified number of elements.
    /// </summary>
    public static Option<Stack<T>> HasMinCount<T>(in this FilterBuilder<Stack<T>> filter, int min) =>
        filter.Satisfies(c => c.Count >= min);

    /// <summary>
    /// Filters options where the stack has at most the specified number of elements.
    /// </summary>
    public static Option<Stack<T>> HasMaxCount<T>(in this FilterBuilder<Stack<T>> filter, int max) =>
        filter.Satisfies(c => c.Count <= max);

    /// <summary>
    /// Filters options where the stack contains the specified item.
    /// </summary>
    public static Option<Stack<T>> Contains<T>(in this FilterBuilder<Stack<T>> filter, T item) =>
        filter.Satisfies(c => c.Contains(item));

    /// <summary>
    /// Filters options where the stack does not contain the specified item.
    /// </summary>
    public static Option<Stack<T>> NotContains<T>(in this FilterBuilder<Stack<T>> filter, T item) =>
        filter.Satisfies(c => !c.Contains(item));

    /// <summary>
    /// Filters options where all elements in the stack satisfy the specified predicate.
    /// </summary>
    public static Option<Stack<T>> AllMatch<T>(in this FilterBuilder<Stack<T>> filter, Predicate<T> predicate) =>
        filter.Satisfies(c => c.All(x => predicate(x)));

    /// <summary>
    /// Filters options where at least one element in the stack satisfies the specified predicate.
    /// </summary>
    public static Option<Stack<T>> AnyMatch<T>(in this FilterBuilder<Stack<T>> filter, Predicate<T> predicate) =>
        filter.Satisfies(c => c.Any(x => predicate(x)));

    /// <summary>
    /// Filters options where no elements in the stack satisfy the specified predicate.
    /// </summary>
    public static Option<Stack<T>> NoneMatch<T>(in this FilterBuilder<Stack<T>> filter, Predicate<T> predicate) =>
        filter.Satisfies(c => !c.Any(x => predicate(x)));

    /// <summary>
    /// Filters options where all elements in the stack are unique (no duplicates).
    /// </summary>
    public static Option<Stack<T>> Unique<T>(in this FilterBuilder<Stack<T>> filter) =>
        filter.Satisfies(c => c.Count == c.Distinct().Count());

    #endregion

    #region Dictionary<TKey, TValue> Overloads

    /// <summary>
    /// Filters options where the dictionary is not empty.
    /// </summary>
    public static Option<Dictionary<TKey, TValue>> NotEmpty<TKey, TValue>(in this FilterBuilder<Dictionary<TKey, TValue>> filter)
        where TKey : notnull =>
        filter.Satisfies(c => c.Count > 0);

    /// <summary>
    /// Filters options where the dictionary is empty.
    /// </summary>
    public static bool Empty<TKey, TValue>(in this FilterBuilder<Dictionary<TKey, TValue>> filter)
        where TKey : notnull =>
        filter.Satisfies(c => c.Count == 0).IsSome;

    /// <summary>
    /// Filters options where the dictionary has exactly the specified number of key-value pairs.
    /// </summary>
    public static Option<Dictionary<TKey, TValue>> HasCount<TKey, TValue>(in this FilterBuilder<Dictionary<TKey, TValue>> filter, int expected)
        where TKey : notnull =>
        filter.Satisfies(c => c.Count == expected);

    /// <summary>
    /// Filters options where the dictionary has at least the specified number of key-value pairs.
    /// </summary>
    public static Option<Dictionary<TKey, TValue>> HasMinCount<TKey, TValue>(in this FilterBuilder<Dictionary<TKey, TValue>> filter, int min)
        where TKey : notnull =>
        filter.Satisfies(c => c.Count >= min);

    /// <summary>
    /// Filters options where the dictionary has at most the specified number of key-value pairs.
    /// </summary>
    public static Option<Dictionary<TKey, TValue>> HasMaxCount<TKey, TValue>(in this FilterBuilder<Dictionary<TKey, TValue>> filter, int max)
        where TKey : notnull =>
        filter.Satisfies(c => c.Count <= max);

    /// <summary>
    /// Filters options where the dictionary contains the specified key.
    /// </summary>
    public static Option<Dictionary<TKey, TValue>> ContainsKey<TKey, TValue>(in this FilterBuilder<Dictionary<TKey, TValue>> filter, TKey key)
        where TKey : notnull =>
        filter.Satisfies(c => c.ContainsKey(key));

    /// <summary>
    /// Filters options where the dictionary does not contain the specified key.
    /// </summary>
    public static Option<Dictionary<TKey, TValue>> NotContainsKey<TKey, TValue>(in this FilterBuilder<Dictionary<TKey, TValue>> filter, TKey key)
        where TKey : notnull =>
        filter.Satisfies(c => !c.ContainsKey(key));

    /// <summary>
    /// Filters options where the dictionary contains the specified value.
    /// </summary>
    public static Option<Dictionary<TKey, TValue>> ContainsValue<TKey, TValue>(in this FilterBuilder<Dictionary<TKey, TValue>> filter, TValue value)
        where TKey : notnull =>
        filter.Satisfies(c => c.ContainsValue(value));

    #endregion
}
