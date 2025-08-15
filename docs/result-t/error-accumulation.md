# Result<T> Error Accumulation

## Short-circuit vs Accumulation

FluentUnions provides two strategies for handling multiple operations that can fail:

### Short-circuit (default)

Stops at the first error:

```csharp
var result = Result.For(input)
    .Ensure.NotEmpty()          // If this fails, stop here
    .Ensure.MatchesEmail()      // Not checked if above fails
    .Ensure.ShorterThan(255);   // Not checked if any above fail

// Only see first error
if (result.IsFailure)
    Console.WriteLine(result.Error.Message); // Single error
```

### Accumulate all errors

Collects all errors:

```csharp
var result = Result.For(input)
    .EnsureAll(
        x => !string.IsNullOrEmpty(x),
        x => x.Contains("@"),
        x => x.Length <= 255
    );

// See all errors
if (result.IsFailure && result.Error is CompositeError composite)
{
    foreach (var error in composite.Errors)
        Console.WriteLine(error.Message);
}
```

## BindAll - Combine multiple Results

### Basic BindAll

```csharp
Result<string> r1 = ValidateEmail(email);
Result<string> r2 = ValidatePassword(password);
Result<int> r3 = ValidateAge(age);

// Combine if all succeed
Result<(string, string, int)> combined = Result.BindAll(r1, r2, r3);

// With transformation
var user = Result.BindAll(r1, r2, r3)
    .Map((email, password, age) => new User(email, password, age));
```

### BindAllAppend - Accumulate errors

```csharp
// All operations run, errors accumulated
var result = Result.BindAllAppend(
    ValidateEmail(email),      // Might return ValidationError
    ValidatePassword(password), // Might return ValidationError
    ValidateAge(age)            // Might return ValidationError
);

if (result.IsFailure && result.Error is CompositeError composite)
{
    Console.WriteLine($"Found {composite.Errors.Count} errors:");
    foreach (var error in composite.Errors)
        Console.WriteLine($"- {error.Message}");
}
```

## EnsureAll - Validate all conditions

```csharp
public Result<User> ValidateUser(User user)
{
    return Result.For(user)
        .EnsureAll(
            u => !string.IsNullOrEmpty(u.Email),
            u => u.Age >= 18,
            u => u.Password.Length >= 8,
            u => u.AcceptedTerms
        );
    // Returns CompositeError if multiple conditions fail
}

// With custom errors
public Result<User> ValidateUserWithMessages(User user)
{
    return Result.For(user)
        .EnsureAll(
            (u => !string.IsNullOrEmpty(u.Email), "Email required"),
            (u => u.Age >= 18, "Must be 18 or older"),
            (u => u.Password.Length >= 8, "Password too short"),
            (u => u.AcceptedTerms, "Must accept terms")
        );
}
```

## Form validation pattern

Perfect for showing all validation errors at once:

```csharp
public Result<RegisterRequest> ValidateRegistration(RegisterDto dto)
{
    // Validate all fields independently
    var emailResult = Result.For(dto.Email)
        .Ensure.NotEmpty("Email is required")
        .Ensure.MatchesEmail("Invalid email format");
    
    var passwordResult = Result.For(dto.Password)
        .Ensure.MinLength(8, "Password must be at least 8 characters")
        .Ensure.Matches(@"[A-Z]", "Password must contain uppercase")
        .Ensure.Matches(@"[0-9]", "Password must contain a number");
    
    var confirmResult = Result.For(dto.ConfirmPassword)
        .Ensure(c => c == dto.Password, "Passwords don't match");
    
    var ageResult = Result.For(dto.Age)
        .Ensure.GreaterThanOrEqualTo(18, "Must be 18 or older");
    
    // Combine all validations
    return Result.BindAllAppend(
        emailResult,
        passwordResult,
        confirmResult,
        ageResult
    ).Map((email, password, confirm, age) => 
        new RegisterRequest(email, password, age)
    );
}

// Usage shows all errors at once
var result = ValidateRegistration(dto);
if (result.IsFailure)
{
    var errors = GetAllErrors(result.Error);
    return BadRequest(new { errors });
}
```

## Batch processing with error accumulation

```csharp
public Result<List<ProcessedItem>> ProcessItems(List<Item> items)
{
    var results = items
        .Select(item => ProcessItem(item))
        .ToArray();
    
    // Option 1: Fail if any item fails (short-circuit)
    var allOrNothing = Result.BindAll(results);
    
    // Option 2: Accumulate all errors
    var accumulated = Result.BindAllAppend(results);
    
    // Option 3: Process what we can, report failures
    var successes = results.Where(r => r.IsSuccess).Select(r => r.Value).ToList();
    var failures = results.Where(r => r.IsFailure).Select(r => r.Error).ToList();
    
    if (failures.Any())
        return new CompositeError(failures);
    
    return successes;
}
```

## Parallel validation with accumulation

```csharp
public async Task<Result<Order>> ValidateOrderAsync(Order order)
{
    // Run validations in parallel
    var tasks = new[]
    {
        Task.Run(() => ValidateCustomer(order.CustomerId)),
        Task.Run(() => ValidateItems(order.Items)),
        Task.Run(() => ValidatePayment(order.Payment)),
        Task.Run(() => ValidateShipping(order.Shipping))
    };
    
    var results = await Task.WhenAll(tasks);
    
    // Accumulate all errors
    return Result.BindAllAppend(results)
        .Map(_ => order);
}
```

## Extracting all errors from CompositeError

```csharp
public static List<string> GetAllErrorMessages(Error error)
{
    return error switch
    {
        CompositeError composite => composite.Errors
            .SelectMany(GetAllErrorMessages)
            .ToList(),
        _ => new List<string> { error.Message }
    };
}

// Usage
var result = ValidateEverything();
if (result.IsFailure)
{
    var messages = GetAllErrorMessages(result.Error);
    foreach (var message in messages)
        Console.WriteLine($"- {message}");
}
```

## Conditional accumulation

```csharp
public Result<Config> ValidateConfig(Config config, bool strict)
{
    if (strict)
    {
        // In strict mode, accumulate all errors
        return Result.For(config)
            .EnsureAll(
                c => c.Timeout > 0,
                c => c.MaxRetries >= 0,
                c => !string.IsNullOrEmpty(c.ConnectionString),
                c => c.BufferSize >= 1024
            );
    }
    else
    {
        // In lenient mode, stop at first error
        return Result.For(config)
            .Ensure(c => c.Timeout > 0, "Invalid timeout")
            .Ensure(c => !string.IsNullOrEmpty(c.ConnectionString), "Connection required");
    }
}
```

## Warning accumulation pattern

```csharp
public class ValidationResult
{
    public Result<T> Result { get; set; }
    public List<string> Warnings { get; set; } = new();
}

public ValidationResult ValidateWithWarnings(Product product)
{
    var validation = new ValidationResult();
    
    // Critical validations (errors)
    validation.Result = Result.For(product)
        .Ensure.NotNull()
        .Ensure(p => !string.IsNullOrEmpty(p.Name), "Name required")
        .Ensure(p => p.Price >= 0, "Price cannot be negative");
    
    // Non-critical validations (warnings)
    if (product.Description?.Length < 100)
        validation.Warnings.Add("Description is short");
    
    if (product.Images?.Count < 3)
        validation.Warnings.Add("Consider adding more images");
    
    if (product.Price > 1000)
        validation.Warnings.Add("High price might affect sales");
    
    return validation;
}
```

---

Previous: [Validation](validation.md) · Next: [Patterns](patterns.md) · Back to index: [Docs index](../README.md)