# Result<T> Core Concepts

## What it is

Result<T> is a discriminated union with two states:

- **Success(T value)**: Operation succeeded with a value
- **Failure(Error error)**: Operation failed with an error

This makes both success values and failures explicit.

## Creating Results

```csharp
// Explicit success
Result<int> success = Result.Success(42);

// Explicit failure
Result<int> failure = Result.Failure<int>(new ValidationError("Invalid"));

// Implicit from value
Result<string> implicit1 = "Hello"; // Success("Hello")

// Implicit from error
Result<string> implicit2 = new NotFoundError("Not found"); // Failure

// From nullable
string? nullable = GetNullableString();
Result<string> result = nullable != null 
    ? Result.Success(nullable) 
    : Result.Failure<string>(new NotFoundError());
```

## Checking state

```csharp
if (result.IsSuccess)
{
    // Safe to access Value
    T value = result.Value;
}

if (result.IsFailure)
{
    // Safe to access Error
    Error error = result.Error;
}

// Pattern matching
var message = result switch
{
    { IsSuccess: true } => $"Got {result.Value}",
    { IsFailure: true } => $"Error: {result.Error.Message}"
};
```

## Match - Handle both cases

```csharp
// Transform to different type
string display = result.Match(
    success: value => $"Success: {value}",
    failure: error => $"Failed: {error.Message}"
);

// Perform actions
result.Match(
    success: value => ProcessValue(value),
    failure: error => LogError(error)
);

// Different return types
object response = result.Match<object>(
    success: value => new SuccessResponse(value),
    failure: error => new ErrorResponse(error)
);
```

## Value and Error properties

```csharp
// Value - only safe when IsSuccess
if (result.IsSuccess)
{
    var value = result.Value; // OK
}
// var value = failedResult.Value; // ⚠️ Throws InvalidOperationException

// Error - only safe when IsFailure
if (result.IsFailure)
{
    var error = result.Error; // OK
}
// var error = successResult.Error; // ⚠️ Throws InvalidOperationException
```

## Implicit conversions

```csharp
// From value to Success
Result<int> r1 = 42; // Success(42)

// From Error to Failure
Result<int> r2 = new ValidationError("Failed"); // Failure

// In method returns
public Result<string> GetName()
{
    if (condition)
        return "Alice"; // Implicit Success
    return new NotFoundError(); // Implicit Failure
}

// In method parameters
void Process(Result<int> result) { }
Process(42); // Implicit Success(42)
Process(new ValidationError("Failed")); // Implicit Failure
```

## Equality

Results compare by state, value, and error:

```csharp
Result.Success(5) == Result.Success(5) // true
Result.Success(5) == Result.Success(6) // false

var e1 = new ValidationError("Failed");
var e2 = new ValidationError("Failed");
Result.Failure<int>(e1) == Result.Failure<int>(e2) // true

Result.Success(5) == Result.Failure<int>(e1) // false
```

## Generic constraints

Result<T> works with any type T:

```csharp
// Value types
Result<int> number = 42;
Result<DateTime> date = DateTime.Now;
Result<Guid> id = Guid.NewGuid();

// Reference types  
Result<string> text = "Hello";
Result<User> user = new User();

// Nullable reference types (avoid)
Result<string?> nullable = null; // ⚠️ Prefer Option<string>

// Collections
Result<List<int>> list = new List<int> { 1, 2, 3 };
Result<int[]> array = new[] { 1, 2, 3 };
```

## Struct implementation

Like Option<T> and Result, Result<T> is a struct:

- Zero heap allocations for success path
- Efficient copying
- Stack allocated

```csharp
Result<int> r1 = 42;
Result<int> r2 = r1; // Efficient struct copy
```

## Binary compatibility with EnsureBuilder

Result<T> is binary compatible with EnsureBuilder<T>:

```csharp
// Zero-cost conversion
Result<string> result = Result.Success("test");
EnsureBuilder<string> ensure = result.Ensure;
Result<string> back = ensure.NotEmpty(); // Same memory layout

// Enables fluent validation
var validated = Result.For(email)
    .Ensure.NotEmpty()
    .Ensure.MatchesEmail();
```

---

Previous: [Result<T> overview](README.md) · Next: [Operations](operations.md) · Back to index: [Docs index](../README.md)