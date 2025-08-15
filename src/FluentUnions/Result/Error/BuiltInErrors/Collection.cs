namespace FluentUnions.Errors;

/// <summary>
/// Provides pre-defined validation errors for collection validation scenarios.
/// </summary>
public static class CollectionErrors
{
    /// <summary>
    /// Gets a validation error indicating that a collection is empty when it should not be.
    /// </summary>
    public static readonly ConflictError Empty = new("CollectionError.Empty", "Collection cannot be empty.");

    /// <summary>
    /// Gets a validation error indicating that a collection is not empty when it should be.
    /// </summary>
    public static readonly ConflictError NotEmpty = new("CollectionError.NotEmpty", "Collection must be empty.");

    /// <summary>
    /// Creates a validation error indicating that a collection does not have the expected count.
    /// </summary>
    /// <param name="expected">The expected count.</param>
    /// <returns>A validation error with the appropriate message.</returns>
    public static ConflictError InvalidCount(int expected) => new(
        "CollectionError.InvalidCount",
        $"Collection must have exactly {expected} elements.");

    /// <summary>
    /// Creates a validation error indicating that a collection has fewer elements than required.
    /// </summary>
    /// <param name="min">The minimum required count.</param>
    /// <returns>A validation error with the appropriate message.</returns>
    public static ConflictError TooFewElements(int min) => new(
        "CollectionError.TooFewElements",
        $"Collection must have at least {min} elements.");

    /// <summary>
    /// Creates a validation error indicating that a collection has more elements than allowed.
    /// </summary>
    /// <param name="max">The maximum allowed count.</param>
    /// <returns>A validation error with the appropriate message.</returns>
    public static ConflictError TooManyElements(int max) => new(
        "CollectionError.TooManyElements",
        $"Collection must have at most {max} elements.");

    /// <summary>
    /// Gets a validation error indicating that a collection does not contain a required item.
    /// </summary>
    public static readonly NotFoundError ItemNotFound = new(
        "CollectionError.ItemNotFound",
        "Collection must contain the specified item.");

    /// <summary>
    /// Gets a validation error indicating that a collection contains a forbidden item.
    /// </summary>
    public static readonly ConflictError ForbiddenItemFound = new(
        "CollectionError.ForbiddenItemFound",
        "Collection must not contain the specified item.");

    /// <summary>
    /// Gets a validation error indicating that not all elements satisfy the required condition.
    /// </summary>
    public static readonly ConflictError NotAllMatch = new(
        "CollectionError.NotAllMatch",
        "All elements must satisfy the specified condition.");

    /// <summary>
    /// Gets a validation error indicating that no elements satisfy the required condition.
    /// </summary>
    public static readonly NotFoundError NoneMatch = new(
        "CollectionError.NoneMatch",
        "At least one element must satisfy the specified condition.");

    /// <summary>
    /// Gets a validation error indicating that some elements satisfy a forbidden condition.
    /// </summary>
    public static readonly ConflictError SomeMatch = new(
        "CollectionError.SomeMatch",
        "No elements must satisfy the specified condition.");

    /// <summary>
    /// Gets a validation error indicating that the collection contains duplicate elements.
    /// </summary>
    public static readonly ConflictError DuplicatesFound = new(
        "CollectionError.DuplicatesFound",
        "Collection must contain only unique elements.");

    /// <summary>
    /// Gets a validation error indicating that a dictionary does not contain a required key.
    /// </summary>
    public static readonly NotFoundError KeyNotFound = new(
        "CollectionError.KeyNotFound",
        "Dictionary must contain the specified key.");

    /// <summary>
    /// Gets a validation error indicating that a dictionary contains a forbidden key.
    /// </summary>
    public static readonly ConflictError ForbiddenKeyFound = new(
        "CollectionError.ForbiddenKeyFound",
        "Dictionary must not contain the specified key.");

    /// <summary>
    /// Gets a validation error indicating that a dictionary does not contain a required value.
    /// </summary>
    public static readonly NotFoundError ValueNotFound = new(
        "CollectionError.ValueNotFound",
        "Dictionary must contain the specified value.");
}
