# Quick Start Guide

This guide will get you up and running with FluentUnions in just a few minutes. We'll cover the basics of `Option<T>` and `Result<T>` with practical examples.

## Your First Option<T>

`Option<T>` represents a value that might or might not exist. It's a safe alternative to null.

### Creating Options

```csharp
using FluentUnions;

// Creating Some (has value)
Option<string> name = Option.Some("Alice");
Option<int> age = Option.Some(25);

// Creating None (no value)
Option<string> noName = Option<string>.None;
Option<int> noAge = Option.None; // Type inference when possible

// From nullable values
string? nullableName = GetNameOrNull();
Option<string> optionName = Option.From(nullableName);

// Conditional creation
Option<int> adult = Option.When(age >= 18, age);
```

### Working with Options

```csharp
// Pattern matching - the safest approach
Option<User> userOption = FindUserById(123);

string message = userOption.Match(
    some: user => $"Found user: {user.Name}",
    none: () => "User not found"
);

// Checking state
if (userOption.IsSome)
{
    // Safe to access Value here
    var user = userOption.Value;
    Console.WriteLine(user.Name);
}

// Transforming values
Option<string> upperName = userOption
    .Map(user => user.Name)
    .Map(name => name.ToUpper());

// Providing defaults
string displayName = userOption
    .Map(user => user.Name)
    .GetOr("Anonymous");

// Chaining operations
var result = FindUserById(123)
    .Filter(user => user.IsActive)
    .Map(user => user.Email)
    .GetOr("no-email@example.com");
```

## Your First Result<T>

`Result<T>` represents an operation that can either succeed with a value or fail with an error.

### Creating Results

```csharp
// Success results
Result<int> success = Result.Success(42);
Result<User> userResult = Result.Success(new User("Alice"));

// Failure results
Result<int> failure = Result.Failure<int>(new Error("Invalid input"));
Result<User> notFound = Result.Failure<User>(new NotFoundError("User not found"));

// From operations that might fail
Result<int> Parse(string input)
{
    if (int.TryParse(input, out var number))
        return Result.Success(number);
    else
        return Result.Failure<int>(new ValidationError("PARSE_ERROR", $"'{input}' is not a valid number"));
}
```

### Working with Results

```csharp
// Pattern matching
Result<Order> orderResult = ProcessOrder(orderId);

var response = orderResult.Match(
    success: order => Ok(new { order.Id, order.Total }),
    failure: error => error switch
    {
        NotFoundError => NotFound(),
        ValidationError ve => BadRequest(ve.Message),
        _ => StatusCode(500)
    }
);

// Checking state
if (orderResult.IsSuccess)
{
    var order = orderResult.Value;
    Console.WriteLine($"Order total: {order.Total}");
}
else
{
    var error = orderResult.Error;
    Console.WriteLine($"Error: {error.Message}");
}

// Transforming success values
Result<string> orderSummary = orderResult
    .Map(order => $"Order #{order.Id}: ${order.Total}");

// Chaining operations
var result = GetUserById(userId)
    .Ensure(user => user.IsActive, new AuthorizationError("User is not active"))
    .Bind(user => GetUserOrders(user.Id))
    .Map(orders => orders.Sum(o => o.Total));
```

## Common Patterns

### Null to Option Conversion

```csharp
// Extension method for nullable values
string? nullable = GetNullableString();
Option<string> option = nullable.AsOption();

// Or use Option.From
Option<string> option2 = Option.From(nullable);
```

### Option to Result Conversion

```csharp
Option<User> userOption = FindUserById(id);

// Convert with specific error
Result<User> userResult = userOption.ToResult(
    () => new NotFoundError($"User {id} not found")
);

// Or with simple error message
Result<User> userResult2 = userOption.ToResult("User not found");
```

### Collecting Multiple Results

```csharp
// Process multiple operations
var userIds = new[] { 1, 2, 3, 4, 5 };
var results = userIds.Select(id => GetUserById(id));

// Partition into successes and failures
var (users, errors) = results.Partition();

// Fail fast - if any failed, return failure
Result<User[]> allUsers = results.Sequence();
```

### Validation Pipelines

```csharp
Result<User> ValidateAndCreateUser(UserInput input)
{
    return Result.Success(input)
        .Ensure(i => !string.IsNullOrWhiteSpace(i.Email), 
                "Email is required")
        .Ensure(i => i.Email.Contains("@"), 
                "Invalid email format")
        .Ensure(i => i.Age >= 18, 
                "Must be 18 or older")
        .Map(i => new User(i.Email, i.Age));
}
```

### Async Operations

```csharp
// Async methods return Task<Option<T>> or Task<Result<T>>
async Task<Option<User>> FindUserAsync(int id)
{
    var user = await database.FindAsync<User>(id);
    return Option.From(user);
}

async Task<Result<Order>> ProcessOrderAsync(OrderRequest request)
{
    try
    {
        var order = await orderService.ProcessAsync(request);
        return Result.Success(order);
    }
    catch (ValidationException ex)
    {
        return Result.Failure<Order>(new ValidationError(ex.Message));
    }
}

// Chain async operations
var result = await GetUserAsync(userId)
    .ThenAsync(user => GetOrdersAsync(user.Id))
    .ThenAsync(orders => ProcessOrdersAsync(orders));
```

## Error Handling Best Practices

### Use Specific Error Types

```csharp
// ❌ Don't use generic errors
Result.Failure<User>(new Error("Not found"));

// ✅ Use specific error types
Result.Failure<User>(new NotFoundError("User not found"));
Result.Failure<User>(new ValidationError("EMAIL_INVALID", "Invalid email format"));
Result.Failure<User>(new AuthorizationError("Insufficient permissions"));
```

### Create Domain-Specific Errors

```csharp
public record InsufficientFundsError(decimal Required, decimal Available) 
    : Error($"Insufficient funds: required {Required}, available {Available}");

public record DuplicateEmailError(string Email) 
    : Error($"Email '{Email}' is already registered");
```

### Handle All Error Cases

```csharp
// Use pattern matching for comprehensive error handling
var result = ProcessPayment(request);

var response = result.Match(
    success: payment => Ok(payment),
    failure: error => error switch
    {
        ValidationError ve => BadRequest(new { ve.Code, ve.Message }),
        InsufficientFundsError ife => BadRequest(new 
        { 
            error = "insufficient_funds",
            required = ife.Required,
            available = ife.Available 
        }),
        NotFoundError => NotFound(),
        AuthorizationError => Forbid(),
        _ => StatusCode(500, "An unexpected error occurred")
    }
);
```

## What's Next?

Now that you understand the basics:

1. Explore [Option Type](../core-concepts/option-type.md) in depth
2. Learn about [Result Type](../core-concepts/result-type.md) patterns
3. Master [Pattern Matching](../core-concepts/pattern-matching.md)
4. Discover [Predefined Filters & Validators](../api/filters-validators.md)
5. See [Real-World Examples](../examples/file-processing.md)

Happy coding with FluentUnions! 🚀