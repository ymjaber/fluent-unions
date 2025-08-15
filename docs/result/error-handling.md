# Result Error Handling

## Error propagation

Errors automatically propagate through operation chains:

```csharp
Result Step1() => new ValidationError("Invalid input");
Result Step2() => Result.Success();
Result Step3() => Result.Success();

// Error from Step1 propagates, Step2 and Step3 never execute
var result = Step1()
    .Bind(() => Step2())
    .Bind(() => Step3());
// result.Error is ValidationError("Invalid input")
```

## Short-circuit vs accumulation

### Short-circuit (default)

Stops at first error:

```csharp
var result = Result.Success()
    .Ensure(() => condition1, "Error 1") // If fails, stops here
    .Ensure(() => condition2, "Error 2") // Not checked
    .Ensure(() => condition3, "Error 3"); // Not checked
```

### Accumulate all errors

Collects all errors:

```csharp
// EnsureAll - check all conditions
var result = Result.Success()
    .EnsureAll(
        () => condition1,
        () => condition2,
        () => condition3
    );
// Returns CompositeError if multiple fail

// BindAllAppend - execute all operations
var result = Result.BindAllAppend(
    Operation1(),
    Operation2(),
    Operation3()
);
// Combines all errors into CompositeError
```

## Error recovery

```csharp
// Compensate with fallback
var result = primaryOperation()
    .Compensate(() => fallbackOperation());

// Conditional recovery
var result = operation()
    .Compensate(error => error switch
    {
        NetworkError => retryOperation(),
        ValidationError => Result.Failure(error), // Don't retry
        _ => fallbackOperation()
    });

// Multiple fallbacks
var result = primary()
    .Compensate(() => secondary())
    .Compensate(() => tertiary())
    .Compensate(() => new CriticalError("All attempts failed"));
```

## Error transformation

```csharp
// Change error type
var result = operation()
    .MapError(error => new ApplicationError(error.Message));

// Add context
var result = operation()
    .MapError(error => new ErrorWithMetadata(
        error,
        new Dictionary<string, object>
        {
            ["user"] = userId,
            ["action"] = "CreateOrder"
        }
    ));

// Normalize errors
var result = operation()
    .MapError(error => error switch
    {
        DbException => new DataError("Database operation failed"),
        NetworkException => new NetworkError("Connection failed"),
        _ => error
    });
```

## Error inspection

```csharp
// Check error type
if (result.IsFailure && result.Error is ValidationError validation)
{
    Console.WriteLine($"Validation failed: {validation.Message}");
}

// Pattern matching on error
var response = result.Match(
    success: () => "OK",
    failure: error => error switch
    {
        ValidationError v => $"Invalid: {v.Message}",
        NotFoundError n => $"Not found: {n.ResourceType}",
        ConflictError c => $"Conflict: {c.Message}",
        _ => "Unknown error"
    }
);
```

## Composite errors

When multiple operations fail:

```csharp
var result = Result.BindAllAppend(
    ValidateName(name),      // Returns ValidationError
    ValidateEmail(email),    // Returns ValidationError  
    ValidateAge(age)         // Returns ValidationError
);

if (result.IsFailure && result.Error is CompositeError composite)
{
    Console.WriteLine($"Found {composite.Errors.Count} errors:");
    foreach (var error in composite.Errors)
    {
        Console.WriteLine($"- {error.Message}");
    }
}
```

## Error logging patterns

```csharp
public Result ProcessWithLogging()
{
    return operation()
        .OnFailure(error => 
        {
            logger.LogError("Operation failed: {Error}", error);
            metrics.IncrementErrorCount(error.Code);
        })
        .MapError(error => 
        {
            // Add correlation ID for tracking
            return new ErrorWithMetadata(
                error,
                new Dictionary<string, object>
                {
                    ["correlationId"] = Guid.NewGuid(),
                    ["timestamp"] = DateTime.UtcNow
                }
            );
        });
}
```

## Circuit breaker pattern

```csharp
public class CircuitBreaker
{
    private int _failureCount;
    private DateTime _lastFailureTime;
    private const int Threshold = 3;
    private const int TimeoutSeconds = 60;
    
    public Result Execute(Func<Result> operation)
    {
        if (IsOpen())
            return new ServiceUnavailableError("Circuit breaker is open");
            
        var result = operation();
        
        if (result.IsFailure)
        {
            _failureCount++;
            _lastFailureTime = DateTime.UtcNow;
            
            if (_failureCount >= Threshold)
                return new ServiceUnavailableError("Too many failures");
        }
        else
        {
            _failureCount = 0;
        }
        
        return result;
    }
    
    private bool IsOpen() =>
        _failureCount >= Threshold && 
        DateTime.UtcNow.Subtract(_lastFailureTime).TotalSeconds < TimeoutSeconds;
}
```

---

Previous: [Operations](operations.md) · Next: [Patterns](patterns.md) · Back to index: [Docs index](../README.md)