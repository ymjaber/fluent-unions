# Result Core Concepts

## What it is

Result is a discriminated union with two states:

- **Success**: Operation completed successfully (no value)
- **Failure(Error)**: Operation failed with an error

This makes failures explicit without exceptions.

## Creating Results

```csharp
// Success
Result success = Result.Success();

// Failure with different error types
Result validation = Result.Failure(new ValidationError("Invalid input"));
Result notFound = Result.Failure(new NotFoundError("Resource not found"));
Result conflict = Result.Failure(new ConflictError("Already exists"));

// Implicit conversion from Error
Result result = new ValidationError("Failed");
```

## Checking state

```csharp
if (result.IsSuccess)
{
    // Operation succeeded
}

if (result.IsFailure)
{
    // Safe to access Error
    var error = result.Error;
}

// Pattern matching
var message = result switch
{
    { IsSuccess: true } => "Success",
    { IsFailure: true } => $"Failed: {result.Error.Message}"
};
```

## Match - Handle both cases

```csharp
// Actions for each case
result.Match(
    success: () => Console.WriteLine("Success"),
    failure: error => Console.WriteLine($"Error: {error}")
);

// Return values
string message = result.Match(
    success: () => "Operation completed",
    failure: error => $"Operation failed: {error.Message}"
);
```

## Error property

```csharp
// Only safe when IsFailure is true
if (result.IsFailure)
{
    Error error = result.Error;
    string message = error.Message;
    string code = error.Code;
}

// Throws InvalidOperationException if Success
// Error error = successResult.Error; // ⚠️ Throws!
```

## Equality

Results compare by state and error:

```csharp
Result.Success() == Result.Success() // true

var error1 = new ValidationError("Failed");
var error2 = new ValidationError("Failed");
Result.Failure(error1) == Result.Failure(error2) // true

Result.Success() == Result.Failure(error1) // false
```

## Conversion to Result<T>

```csharp
// Add a value to success
Result<int> withValue = result.WithValue(42);

// Conditional value
Result<string> withConditional = result.WithValue(() => "computed value");

// Map to Result<T>
Result<User> userResult = result.Match<Result<User>>(
    success: () => new User(),
    failure: error => error
);
```

## Unit pattern

Result represents the "unit" pattern - operations that don't produce values:

```csharp
// Traditional void with exceptions
public void SaveToDatabase(Data data)
{
    if (!IsValid(data))
        throw new ValidationException("Invalid data");
    // Save logic
}

// With Result
public Result SaveToDatabase(Data data)
{
    if (!IsValid(data))
        return new ValidationError("Invalid data");
    // Save logic
    return Result.Success();
}
```

## Struct implementation

Like Option<T>, Result is a struct:

- Zero heap allocations for success path
- Efficient copying
- Stack allocated

```csharp
Result r1 = Result.Success();
Result r2 = r1; // Efficient struct copy
```

---

Previous: [Result overview](README.md) · Next: [Operations](operations.md) · Back to index: [Docs index](../README.md)