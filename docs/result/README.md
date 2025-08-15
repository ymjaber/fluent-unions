# Result Type (Unit Result)

Result is a discriminated union representing Success | Failure(Error). It models operations that can fail without returning a value, focusing on the success/failure outcome rather than a return value.

## In this section

- [Core concepts](core-concepts.md) - Success vs Failure, unit results
- [Operations](operations.md) - Bind, Match, Ensure, side effects
- [Error handling](error-handling.md) - Error types, strategies, propagation
- [Patterns](patterns.md) - Command pattern, validation, workflows

## Quick example

```csharp
// Operations that succeed or fail without returning values
public Result ValidateAge(int age)
{
    if (age < 0)
        return new ValidationError("Age cannot be negative");
    if (age > 150)
        return new ValidationError("Invalid age");
    return Result.Success();
}

// Chain validations
var result = ValidateAge(25)
    .Bind(() => ValidateEmail(email))
    .Bind(() => CheckDuplicates(email))
    .Match(
        success: () => "Validation passed",
        failure: error => $"Validation failed: {error.Message}"
    );
```

## When to use

- Command operations (void methods that can fail)
- Validation without transformation
- Multi-step workflows where each step can fail
- Replace throwing exceptions for expected failures

## Difference from Result<T>

- **Result**: Operations that succeed/fail without producing a value
- **Result<T>**: Operations that succeed with a value T or fail

```csharp
// Result - no value on success
Result SendEmail(string to) { /* ... */ }

// Result<T> - value on success
Result<User> GetUser(int id) { /* ... */ }
```

## Rules

- Use for operations focused on success/failure, not values
- Chain with Bind for sequential operations
- Prefer Match over checking IsSuccess/IsFailure
- Use analyzers to ensure proper error handling

---

Back to index: [Docs index](../README.md) · Next: [Core concepts](core-concepts.md)