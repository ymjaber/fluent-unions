# ErrorWithMetadata

ErrorWithMetadata wraps any error with additional context information. It's useful for adding debugging information, correlation IDs, timestamps, or any other contextual data without modifying the original error.

## Creating ErrorWithMetadata

```csharp
// Wrap an error with metadata
var error = new ValidationError("Invalid input");
var withMetadata = new ErrorWithMetadata(
    error,
    new Dictionary<string, object>
    {
        ["field"] = "email",
        ["value"] = userInput,
        ["timestamp"] = DateTime.UtcNow,
        ["correlationId"] = Guid.NewGuid()
    }
);

// Access the inner error and metadata
Console.WriteLine(withMetadata.InnerError.Message);
Console.WriteLine(withMetadata.Metadata["field"]);
```

## Common metadata patterns

### Request context

```csharp
public class RequestContext
{
    public static ErrorWithMetadata AddContext(Error error, HttpRequest request)
    {
        return new ErrorWithMetadata(
            error,
            new Dictionary<string, object>
            {
                ["requestId"] = request.Headers["X-Request-Id"].FirstOrDefault(),
                ["path"] = request.Path,
                ["method"] = request.Method,
                ["userId"] = request.HttpContext.User?.Identity?.Name,
                ["timestamp"] = DateTime.UtcNow
            }
        );
    }
}

// Usage in API
public IActionResult CreateUser(UserDto dto)
{
    var result = userService.Create(dto);
    
    if (result.IsFailure)
    {
        var errorWithContext = RequestContext.AddContext(result.Error, Request);
        logger.LogError("User creation failed: {@Error}", errorWithContext);
        return BadRequest(errorWithContext);
    }
    
    return Ok(result.Value);
}
```

### Validation context

```csharp
public static class ValidationContext
{
    public static Result<T> ValidateWithContext<T>(
        T value,
        string fieldName,
        Func<T, Result<T>> validator)
    {
        return validator(value)
            .MapError(error => new ErrorWithMetadata(
                error,
                new Dictionary<string, object>
                {
                    ["field"] = fieldName,
                    ["value"] = value,
                    ["type"] = typeof(T).Name
                }
            ));
    }
}

// Usage
var result = ValidationContext.ValidateWithContext(
    email,
    "user.email",
    e => Result.For(e).Ensure.MatchesEmail()
);
```

### Operation tracking

```csharp
public class OperationTracker
{
    private readonly string _operationName;
    private readonly Guid _correlationId;
    private readonly DateTime _startTime;
    
    public OperationTracker(string operationName)
    {
        _operationName = operationName;
        _correlationId = Guid.NewGuid();
        _startTime = DateTime.UtcNow;
    }
    
    public Result<T> Track<T>(Func<Result<T>> operation)
    {
        return operation()
            .MapError(error => new ErrorWithMetadata(
                error,
                new Dictionary<string, object>
                {
                    ["operation"] = _operationName,
                    ["correlationId"] = _correlationId,
                    ["startTime"] = _startTime,
                    ["duration"] = DateTime.UtcNow - _startTime,
                    ["machineName"] = Environment.MachineName
                }
            ));
    }
}

// Usage
var tracker = new OperationTracker("ProcessOrder");
var result = tracker.Track(() => ProcessOrder(orderId));
```

## Nested metadata

```csharp
// Metadata can be nested
var error = new ErrorWithMetadata(
    new ValidationError("Invalid order"),
    new Dictionary<string, object>
    {
        ["order"] = new
        {
            id = orderId,
            total = orderTotal,
            items = itemCount
        },
        ["customer"] = new
        {
            id = customerId,
            tier = customerTier
        },
        ["processing"] = new
        {
            attempt = attemptNumber,
            retryAfter = nextRetryTime
        }
    }
);
```

## Extracting metadata

```csharp
public static class ErrorMetadataExtensions
{
    public static T? GetMetadata<T>(this Error error, string key)
    {
        if (error is ErrorWithMetadata withMeta &&
            withMeta.Metadata.TryGetValue(key, out var value))
        {
            return value is T typed ? typed : default;
        }
        return default;
    }
    
    public static Dictionary<string, object> GetAllMetadata(this Error error)
    {
        var metadata = new Dictionary<string, object>();
        
        if (error is ErrorWithMetadata withMeta)
        {
            foreach (var kvp in withMeta.Metadata)
                metadata[kvp.Key] = kvp.Value;
            
            // Recursively get metadata from inner error
            var innerMetadata = GetAllMetadata(withMeta.InnerError);
            foreach (var kvp in innerMetadata)
                metadata[$"inner.{kvp.Key}"] = kvp.Value;
        }
        
        return metadata;
    }
}

// Usage
var fieldName = error.GetMetadata<string>("field");
var allMetadata = error.GetAllMetadata();
```

## Logging with metadata

```csharp
public class ErrorLogger
{
    private readonly ILogger _logger;
    
    public void LogError(Error error)
    {
        if (error is ErrorWithMetadata withMeta)
        {
            _logger.LogError(
                "Operation failed: {ErrorType} - {Message} | Metadata: {@Metadata}",
                withMeta.InnerError.GetType().Name,
                withMeta.InnerError.Message,
                withMeta.Metadata
            );
        }
        else if (error is CompositeError composite)
        {
            foreach (var innerError in composite.Errors)
                LogError(innerError);
        }
        else
        {
            _logger.LogError(
                "Operation failed: {ErrorType} - {Message}",
                error.GetType().Name,
                error.Message
            );
        }
    }
}
```

## Testing with metadata

```csharp
[Fact]
public void Should_AddMetadataToError()
{
    var originalError = new ValidationError("Failed");
    var withMetadata = new ErrorWithMetadata(
        originalError,
        new Dictionary<string, object>
        {
            ["key"] = "value",
            ["number"] = 42
        }
    );
    
    withMetadata.InnerError.Should().Be(originalError);
    withMetadata.Metadata["key"].Should().Be("value");
    withMetadata.Metadata["number"].Should().Be(42);
}

[Fact]
public void Result_Should_FailWithMetadata()
{
    var result = OperationWithMetadata();
    
    result.Should().Fail();
    
    var error = result.Error as ErrorWithMetadata;
    error.Should().NotBeNull();
    error.Metadata.Should().ContainKey("correlationId");
    error.InnerError.Should().BeOfType<ValidationError>();
}
```

## Serialization

```csharp
public static class ErrorSerializer
{
    public static object ToJson(Error error)
    {
        return error switch
        {
            ErrorWithMetadata withMeta => new
            {
                error = ToJson(withMeta.InnerError),
                metadata = withMeta.Metadata
            },
            CompositeError composite => new
            {
                code = composite.Code,
                message = composite.Message,
                errors = composite.Errors.Select(ToJson)
            },
            _ => new
            {
                code = error.Code,
                message = error.Message
            }
        };
    }
}

// Usage
var json = JsonSerializer.Serialize(ErrorSerializer.ToJson(error));
```

## Best practices

- Add metadata at system boundaries (API, database, external services)
- Include correlation IDs for distributed tracing
- Add timestamps for debugging time-sensitive issues
- Don't include sensitive data in metadata
- Keep metadata serializable for logging
- Use consistent key names across your application

---

Previous: [Custom errors](custom-errors.md) · Back to [Error types overview](README.md) · Back to index: [Docs index](../README.md)