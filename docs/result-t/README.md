# Result<T> Type

Result<T> is a discriminated union representing Success(T value) | Failure(Error). It models operations that can fail while producing a value on success, making both the value and potential errors explicit in the type system.

## In this section

- [Core concepts](core-concepts.md) - Success with value vs Failure with error
- [Operations](operations.md) - Map, Bind, Match, and transformations
- [Validation](validation.md) - Built-in Ensure methods and predefined validations
- [Error accumulation](error-accumulation.md) - BindAll and EnsureAll patterns
- [Patterns](patterns.md) - Repository pattern, parsing, async workflows

## Quick example

```csharp
// Operations that return values or fail
public Result<User> GetUser(int id)
{
    if (id <= 0)
        return new ValidationError("Invalid user ID");
    
    var user = database.FindUser(id);
    if (user == null)
        return new NotFoundError($"User {id} not found");
    
    return user; // Implicit conversion from T to Result<T>
}

// Chain operations on the value
var email = GetUser(123)
    .Map(u => u.Email)
    .Ensure.NotEmpty()
    .Ensure.MatchesEmail()
    .Match(
        success: e => e,
        failure: error => "no-reply@example.com"
    );
```

## When to use

- Operations that produce values but can fail
- Replace exceptions for expected failures
- Parse operations that might not succeed
- Repository/data access patterns
- API responses that need error information

## Difference from Result

- **Result**: Success/failure without a value (void operations)
- **Result<T>**: Success with value T or failure with Error

```csharp
// Result<T> - returns value on success
Result<User> GetUser(int id) { /* ... */ }

// Result - no value, just success/failure
Result DeleteUser(int id) { /* ... */ }
```

## Rules

- Prefer implicit conversions from T and Error
- Use Map to transform success values
- Use Bind to chain operations that return Result<T>
- Access Value only after checking IsSuccess
- Use analyzers to catch unsafe value access

---

Back to index: [Docs index](../README.md) · Next: [Core concepts](core-concepts.md)