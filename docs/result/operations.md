# Result Operations

## Bind - Chain operations

Chain operations that might fail:

```csharp
Result ValidateInput() => /* ... */;
Result CheckPermissions() => /* ... */;
Result SaveToDatabase() => /* ... */;

var result = ValidateInput()
    .Bind(() => CheckPermissions())
    .Bind(() => SaveToDatabase());

// With parameters
Result ValidateUser(User user) => /* ... */;

var result = GetUser()
    .Bind(() => ValidateUser(currentUser))
    .Bind(() => SaveUser(currentUser));
```

## Match - Handle both cases

```csharp
// Perform actions
result.Match(
    success: () => DisplaySuccessMessage(),
    failure: error => DisplayError(error)
);

// Return values
int code = result.Match(
    success: () => 200,
    failure: error => error switch
    {
        ValidationError => 400,
        NotFoundError => 404,
        _ => 500
    }
);
```

## Ensure - Add validations

```csharp
// Add validation conditions
var result = Result.Success()
    .Ensure(() => user.Age >= 18, "Must be 18 or older")
    .Ensure(() => user.HasConsent, "Consent required")
    .Ensure(() => IsEmailValid(user.Email), "Invalid email");

// With error factory
var result = Result.Success()
    .Ensure(
        () => inventory.Count > 0,
        () => new OutOfStockError("No items available")
    );
```

## EnsureAll - Validate all conditions

```csharp
// Collect all validation errors
var result = Result.Success()
    .EnsureAll(
        () => name.Length > 0,
        () => email.Contains("@"),
        () => age >= 18
    );
// Returns CompositeError if multiple fail
```

## Side effects

```csharp
// On success
result.OnSuccess(() => 
{
    LogSuccess();
    UpdateMetrics();
});

// On failure
result.OnFailure(error => 
{
    LogError(error);
    NotifyAdmin(error);
});

// Both
result.OnEither(
    success: () => LogSuccess(),
    failure: error => LogError(error)
);
```

## WithValue - Convert to Result<T>

```csharp
// Add value on success
Result<int> withValue = result.WithValue(42);

// Compute value lazily
Result<string> computed = result.WithValue(() => GenerateId());

// Different values for each case
Result<string> conditional = result.Match<Result<string>>(
    success: () => "OK",
    failure: error => error
);
```

## BindAll - Combine multiple Results

```csharp
Result Step1() => /* ... */;
Result Step2() => /* ... */;
Result Step3() => /* ... */;

// Short-circuit: stops at first failure
var result = Result.BindAll(Step1(), Step2(), Step3());

// Execute all and collect errors
var allResults = Result.BindAllAppend(
    Step1(),
    Step2(),
    Step3()
);
// Returns CompositeError with all failures
```

## Async operations

```csharp
// Async Bind
Task<Result> SaveAsync() => /* ... */;

var result = await ValidateAsync()
    .BindAsync(() => SaveAsync())
    .BindAsync(() => NotifyAsync());

// Async Match
await result.MatchAsync(
    success: async () => await LogSuccessAsync(),
    failure: async error => await LogErrorAsync(error)
);
```

## Error transformation

```csharp
// Map error to different type
var result = operation()
    .MapError(error => error switch
    {
        ValidationError v => new BadRequestError(v.Message),
        _ => new InternalError("Unexpected error")
    });

// Add context to error
var result = operation()
    .MapError(error => new ErrorWithMetadata(
        error,
        new Dictionary<string, object>
        {
            ["operation"] = "UserCreation",
            ["timestamp"] = DateTime.UtcNow
        }
    ));
```

## Compensate - Handle failure with fallback

```csharp
// Try fallback on failure
var result = primary()
    .Compensate(() => fallback());

// With error inspection
var result = primary()
    .Compensate(error => error switch
    {
        NetworkError => useCache(),
        _ => Result.Failure(error)
    });
```

## ThrowIfFailure

```csharp
// Convert to exception (use sparingly)
result.ThrowIfFailure(); // Throws if failure

// Custom exception
result.ThrowIfFailure(error => 
    new ApplicationException($"Operation failed: {error.Message}")
);
```

---

Previous: [Core concepts](core-concepts.md) · Next: [Error handling](error-handling.md) · Back to index: [Docs index](../README.md)