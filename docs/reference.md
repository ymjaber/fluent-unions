# API Reference

Quick reference for all FluentUnions types and operations.

## Option<T>

### Creation
```csharp
Option.Some(value)                  // Create Some
Option<T>.None                      // Create None
value.AsOption()                    // Convert to Option
nullable.AsOption()                 // null → None
```

### Properties
```csharp
option.IsSome                       // Has value?
option.IsNone                       // No value?
option.Value                        // Get value (throws if None)
```

### Operations
```csharp
option.Map(x => x * 2)              // Transform value
option.Bind(x => GetOption(x))      // Chain Options
option.Filter(x => x > 0)           // Keep if predicate true
option.Match(some: x => x, none: () => 0)  // Handle both cases
option.GetValueOrDefault(defaultValue)     // Unwrap with default
option.OrElse(fallbackOption)       // Provide fallback
option.ToResult(error)              // Convert to Result
```

### Side effects
```csharp
option.OnSome(x => Console.WriteLine(x))
option.OnNone(() => Console.WriteLine("None"))
option.OnEither(some: x => f(x), none: () => g())
```

### Collections
```csharp
options.Sequence()                  // List<Option<T>> → Option<List<T>>
options.Flatten()                   // Extract Some values
list.FirstOrNone()                  // Safe head
dict.TryGet(key)                    // Safe dictionary access
```

## Result

### Creation
```csharp
Result.Success()                    // Create success
Result.Failure(error)               // Create failure
new ValidationError("msg")          // Implicit failure
```

### Properties
```csharp
result.IsSuccess                    // Succeeded?
result.IsFailure                    // Failed?
result.Error                        // Get error (throws if Success)
```

### Operations
```csharp
result.Bind(() => NextOperation())  // Chain operations
result.Match(success: () => "OK", failure: e => e.Message)
result.Ensure(() => condition, "error")     // Add validation
result.EnsureAll(cond1, cond2, cond3)      // Validate all
result.WithValue(42)                // Convert to Result<T>
```

### Side effects
```csharp
result.OnSuccess(() => Console.WriteLine("OK"))
result.OnFailure(e => Console.WriteLine(e))
result.ThrowIfFailure()             // Convert to exception
```

## Result<T>

### Creation
```csharp
Result.Success(value)               // Explicit success
Result.Failure<T>(error)            // Explicit failure
value                                // Implicit success
new ValidationError("msg")          // Implicit failure
Result.For(value)                   // Start validation chain
```

### Properties
```csharp
result.IsSuccess                    // Succeeded?
result.IsFailure                    // Failed?
result.Value                        // Get value (throws if Failure)
result.Error                        // Get error (throws if Success)
```

### Operations
```csharp
result.Map(x => x * 2)              // Transform value
result.Bind(x => GetResult(x))      // Chain Results
result.Match(success: x => x, failure: e => 0)
result.GetValueOrDefault(defaultValue)
result.GetValueOrThrow()            // Unwrap or throw
result.Filter(x => x > 0)           // Convert to failure if false
result.ToOption()                   // Convert to Option
```

### Validation (Ensure)
```csharp
Result.For(value)
    .Ensure.NotNull()
    .Ensure.NotEmpty()
    .Ensure.Matches(pattern)
    .Ensure.GreaterThan(0)
    .Ensure.LessThan(100)
    .Ensure.InRange(1, 10)
    .Ensure.Satisfies(x => x.IsValid)
```

### Error accumulation
```csharp
Result.BindAll(r1, r2, r3)         // Combine if all succeed
Result.BindAllAppend(r1, r2, r3)   // Accumulate all errors
result.EnsureAll(cond1, cond2)     // Validate all conditions
```

## Error Types

### Built-in errors
```csharp
new ValidationError("message", "code")
new NotFoundError("resourceType", "id")
new ConflictError("message")
new AuthenticationError("message")
new AuthorizationError("message")
new CompositeError(error1, error2, error3)
new ErrorWithMetadata(error, metadata)
```

### Error properties
```csharp
error.Message                       // Error message
error.Code                          // Error code
compositeError.Errors               // List of errors
errorWithMeta.InnerError           // Wrapped error
errorWithMeta.Metadata             // Dictionary<string, object>
```

## Predefined validations

### String
```csharp
.Ensure.NotEmpty()
.Ensure.NotWhiteSpace()
.Ensure.MinLength(5)
.Ensure.MaxLength(100)
.Ensure.Matches(@"regex")
.Ensure.MatchesEmail()
.Ensure.StartsWith("prefix")
.Ensure.EndsWith("suffix")
.Ensure.Contains("substring")
```

### Numeric
```csharp
.Ensure.Positive()
.Ensure.Negative()
.Ensure.NonNegative()
.Ensure.NonPositive()
.Ensure.GreaterThan(0)
.Ensure.GreaterThanOrEqualTo(0)
.Ensure.LessThan(100)
.Ensure.LessThanOrEqualTo(100)
.Ensure.InRange(0, 100)
```

### Collections
```csharp
.Ensure.NotEmpty()
.Ensure.HasCount(5)
.Ensure.HasMinCount(1)
.Ensure.HasMaxCount(10)
.Ensure.AllMatch(predicate)
.Ensure.AnyMatch(predicate)
.Ensure.NoneMatch(predicate)
.Ensure.Contains(item)
.Ensure.AllUnique()
```

### DateTime
```csharp
.Ensure.InPast()
.Ensure.InFuture()
.Ensure.IsToday()
.Ensure.After(date)
.Ensure.Before(date)
.Ensure.InRange(start, end)
```

### General
```csharp
.Ensure.NotNull()
.Ensure.Equals(expected)
.Ensure.NotEquals(forbidden)
.Ensure.In(allowedValues)
.Ensure.NotIn(forbiddenValues)
.Ensure.Satisfies(predicate)
```

## Async operations

```csharp
await option.MapAsync(async x => await ProcessAsync(x))
await option.BindAsync(async x => await GetOptionAsync(x))
await option.MatchAsync(some: AsyncProcess, none: AsyncDefault)

await result.MapAsync(async x => await TransformAsync(x))
await result.BindAsync(async x => await GetResultAsync(x))
await result.MatchAsync(success: AsyncProcess, failure: AsyncError)
```

## LINQ support

```csharp
// Select (Map)
from x in option select x * 2
from x in result select x.ToString()

// SelectMany (Bind)
from x in option1
from y in option2
select x + y

// Where (Filter)
from x in option
where x > 0
select x
```

## Extension methods

### Testing (with AwesomeAssertions)
```csharp
option.Should().BeSome()
option.Should().BeSomeWithValue(42)
option.Should().BeNone()

result.Should().Succeed()
result.Should().SucceedWithValue("expected")
result.Should().Fail()
result.Should().FailWith<ValidationError>()
result.Should().FailWithMessage("expected message")
```

---

Previous: [Guide](guide.md) · Next: [Generators](generators.md) · Back to index: [Docs index](README.md)