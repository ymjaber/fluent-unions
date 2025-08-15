# Result<T> Validation

## Built-in Ensure methods

FluentUnions provides extensive built-in validation methods through the Ensure property:

### String validations

```csharp
Result<string> email = Result.For(input)
    .Ensure.NotEmpty()              // Not null or empty
    .Ensure.NotWhiteSpace()          // Not null, empty, or whitespace
    .Ensure.MinLength(5)             // At least 5 characters
    .Ensure.MaxLength(100)           // At most 100 characters
    .Ensure.Matches(@"^[A-Za-z]+$") // Regex pattern
    .Ensure.MatchesEmail()           // Valid email format
    .Ensure.StartsWith("user_")     // Prefix check
    .Ensure.EndsWith(".com")         // Suffix check
    .Ensure.Contains("@");           // Contains substring
```

### Numeric validations

```csharp
Result<int> age = Result.For(input)
    .Ensure.Positive()                    // > 0
    .Ensure.Negative()                    // < 0
    .Ensure.NonNegative()                  // >= 0
    .Ensure.NonPositive()                  // <= 0
    .Ensure.GreaterThan(18)               // > 18
    .Ensure.GreaterThanOrEqualTo(18)      // >= 18
    .Ensure.LessThan(100)                 // < 100
    .Ensure.LessThanOrEqualTo(100)        // <= 100
    .Ensure.InRange(18, 100)               // 18 <= x <= 100
    .Ensure.InRange(18, 100, RangeBounds.Exclusive); // 18 < x < 100
```

### Collection validations

```csharp
Result<List<Item>> items = Result.For(list)
    .Ensure.NotEmpty()                    // Has elements
    .Ensure.HasCount(5)                   // Exactly 5 elements
    .Ensure.HasMinCount(1)                // At least 1 element
    .Ensure.HasMaxCount(10)               // At most 10 elements
    .Ensure.AllMatch(i => i.IsValid)     // All elements satisfy
    .Ensure.AnyMatch(i => i.IsPriority)  // At least one satisfies
    .Ensure.NoneMatch(i => i.IsExpired)  // None satisfy
    .Ensure.Contains(specificItem)        // Contains element
    .Ensure.AllUnique()                   // No duplicates
    .Ensure.AllUnique(i => i.Id);        // No duplicate IDs
```

### DateTime validations

```csharp
Result<DateTime> date = Result.For(input)
    .Ensure.InPast()                     // Before now
    .Ensure.InFuture()                   // After now
    .Ensure.IsToday()                    // Today's date
    .Ensure.After(startDate)             // After specific date
    .Ensure.Before(endDate)              // Before specific date
    .Ensure.InRange(start, end);         // Between dates
```

### General validations

```csharp
Result<T> value = Result.For(input)
    .Ensure.NotNull()                    // Not null
    .Ensure.Equals(expected)             // Equals value
    .Ensure.NotEquals(forbidden)         // Not equals
    .Ensure.In(allowedValues)            // In set
    .Ensure.NotIn(forbiddenValues)       // Not in set
    .Ensure.Satisfies(x => x.IsValid);   // Custom predicate
```

## Custom validation messages

```csharp
// Default messages
var result = Result.For(age)
    .Ensure.GreaterThanOrEqualTo(18); // "Value must be greater than or equal to 18"

// Custom messages
var result = Result.For(age)
    .Ensure.GreaterThanOrEqualTo(18, "Must be an adult");

// Dynamic messages
var result = Result.For(age)
    .Ensure.GreaterThanOrEqualTo(18, $"Age {age} is too young");
```

## Custom error types

```csharp
// Use specific error types
var result = Result.For(email)
    .Ensure(
        e => e.Contains("@"),
        () => new ValidationError("Invalid email format")
    )
    .Ensure(
        e => !IsBlacklisted(e),
        () => new ConflictError("Email is blacklisted")
    );
```

## Validation chains

```csharp
public Result<ValidatedUser> ValidateUser(UserDto dto)
{
    return Result.For(dto)
        // Basic validations
        .Ensure(d => d != null, "User data required")
        
        // Nested validations
        .Ensure(d => !string.IsNullOrEmpty(d.Email), "Email required")
        .Ensure(d => d.Email.Contains("@"), "Invalid email")
        .Ensure(d => d.Email.Length <= 255, "Email too long")
        
        // Age validations
        .Ensure(d => d.Age >= 18, "Must be 18 or older")
        .Ensure(d => d.Age <= 120, "Invalid age")
        
        // Convert to domain object
        .Map(d => new ValidatedUser(d));
}
```

## Conditional validation

```csharp
public Result<Order> ValidateOrder(Order order)
{
    var result = Result.For(order)
        .Ensure.NotNull()
        .Ensure(o => o.Items.Any(), "Order must have items");
    
    // Conditional validation based on order type
    if (order.IsExpress)
    {
        result = result
            .Ensure(o => o.Items.Count <= 5, "Express orders limited to 5 items")
            .Ensure(o => o.Total <= 500, "Express orders limited to $500");
    }
    
    // Different validation for different regions
    result = order.Region switch
    {
        "EU" => result.Ensure(o => o.HasVAT, "VAT required for EU orders"),
        "US" => result.Ensure(o => o.HasStateTax, "State tax required"),
        _ => result
    };
    
    return result;
}
```

## Validation with context

```csharp
public class ValidationContext
{
    public bool StrictMode { get; set; }
    public List<string> Warnings { get; set; } = new();
}

public Result<Product> ValidateProduct(Product product, ValidationContext context)
{
    var result = Result.For(product)
        .Ensure.NotNull()
        .Ensure(p => !string.IsNullOrEmpty(p.Name), "Name required");
    
    if (context.StrictMode)
    {
        result = result
            .Ensure(p => p.Description?.Length >= 100, "Description too short")
            .Ensure(p => p.Images.Count >= 3, "Need at least 3 images");
    }
    else
    {
        // In non-strict mode, just add warnings
        if (product.Description?.Length < 100)
            context.Warnings.Add("Description is short");
    }
    
    return result;
}
```

## Reusable validation rules

```csharp
public static class ValidationRules
{
    public static Result<string> ValidateEmail(string email)
    {
        return Result.For(email)
            .Ensure.NotEmpty()
            .Ensure.MatchesEmail()
            .Ensure.ShorterThan(255);
    }
    
    public static Result<string> ValidatePassword(string password)
    {
        return Result.For(password)
            .Ensure.MinLength(8)
            .Ensure.Matches(@"[A-Z]", "Must contain uppercase")
            .Ensure.Matches(@"[a-z]", "Must contain lowercase")
            .Ensure.Matches(@"[0-9]", "Must contain number")
            .Ensure.Matches(@"[!@#$%^&*]", "Must contain special character");
    }
    
    public static Result<decimal> ValidatePrice(decimal price)
    {
        return Result.For(price)
            .Ensure.NonNegative()
            .Ensure.LessThanOrEqualTo(1_000_000m)
            .Ensure(p => p == Math.Round(p, 2), "Max 2 decimal places");
    }
}

// Usage
var result = ValidationRules.ValidateEmail(input)
    .Bind(_ => ValidationRules.ValidatePassword(password))
    .Bind(_ => ValidationRules.ValidatePrice(price));
```

## Performance considerations

```csharp
// Efficient: validations stop at first failure
var result = Result.For(value)
    .Ensure.NotNull()        // If this fails...
    .Ensure.NotEmpty()       // ...this doesn't run
    .Ensure.MatchesEmail();  // ...neither does this

// Use EnsureAll to validate everything
var result = Result.For(value)
    .EnsureAll(
        v => v != null,
        v => !string.IsNullOrEmpty(v),
        v => v.Contains("@")
    ); // All conditions checked, errors accumulated
```

---

Previous: [Operations](operations.md) · Next: [Error accumulation](error-accumulation.md) · Back to index: [Docs index](../README.md)