# The Result Type

`Result<T>` is a type that represents the outcome of an operation that can either succeed with a value of type `T` or fail with an `Error`. It provides explicit, type-safe error handling without exceptions.

## Understanding Result<T>

### The Problem It Solves

Traditional error handling in C# relies heavily on exceptions:

```csharp
// Traditional approach with exceptions
public User GetUser(int id)
{
    var user = database.Find<User>(id);
    if (user == null)
        throw new UserNotFoundException($"User {id} not found");
    
    if (!user.IsActive)
        throw new UnauthorizedAccessException("User is not active");
        
    return user;
}

// Caller must know what exceptions to catch
try
{
    var user = GetUser(123);
    ProcessUser(user);
}
catch (UserNotFoundException ex)
{
    // Handle not found
}
catch (UnauthorizedAccessException ex)
{
    // Handle unauthorized
}
```

With `Result<T>`:

```csharp
// Result-based approach
public Result<User> GetUser(int id)
{
    var user = database.Find<User>(id);
    if (user == null)
        return Result.Failure<User>(new NotFoundError($"User {id} not found"));
    
    if (!user.IsActive)
        return Result.Failure<User>(new AuthorizationError("User is not active"));
        
    return Result.Success(user);
}

// Explicit error handling
var result = GetUser(123);
result.Match(
    success: user => ProcessUser(user),
    failure: error => HandleError(error)
);
```

### Core Properties

```csharp
Result<int> success = Result.Success(42);
Result<int> failure = Result.Failure<int>(new Error("Something went wrong"));

// Properties
bool isOk = success.IsSuccess;      // true
bool isFail = success.IsFailure;    // false
bool hasError = failure.IsFailure;  // true

// Safe value access
if (success.IsSuccess)
{
    int value = success.Value; // Safe here
}

if (failure.IsFailure)
{
    Error error = failure.Error; // Safe here
}
```

## Types of Results

### Value Results - Result<T>

For operations that return a value on success:

```csharp
Result<User> GetUser(int id);
Result<int> ParseInteger(string input);
Result<Order> ProcessOrder(OrderRequest request);
```

### Unit Results - Result

For operations that don't return a value (void operations):

```csharp
Result DeleteUser(int id);
Result SendEmail(EmailMessage message);
Result UpdateDatabase();

// Success with no value
Result success = Result.Success();

// Failure with error
Result failure = Result.Failure(new Error("Operation failed"));
```

## Creating Results

### Success Results

```csharp
// With value
Result<string> success1 = Result.Success("Hello");
Result<int> success2 = Result.Success(42);
Result<User> success3 = Result.Success(new User("Alice"));

// Without value (Unit result)
Result success4 = Result.Success();

// Implicit conversion from value
Result<int> success5 = 42; // Implicitly Result.Success(42)
```

### Failure Results

```csharp
// With basic error
Result<int> failure1 = Result.Failure<int>(new Error("Something went wrong"));

// With specific error types
Result<User> failure2 = Result.Failure<User>(new NotFoundError("User not found"));
Result<int> failure3 = Result.Failure<int>(new ValidationError("INVALID_INPUT", "Input must be positive"));

// Implicit conversion from error
Result<int> failure4 = new Error("Failed"); // Implicitly Result.Failure<int>
```

## Error Types

FluentUnions provides a rich hierarchy of error types:

### Built-in Error Types

```csharp
// Basic error
var error = new Error("Something went wrong");

// Validation error with code
var validation = new ValidationError("EMAIL_INVALID", "Email format is invalid");

// Not found error
var notFound = new NotFoundError("User not found");

// Authorization error
var unauthorized = new AuthorizationError("Insufficient permissions");

// Authentication error  
var unauthenticated = new AuthenticationError("Invalid credentials");

// Conflict error
var conflict = new ConflictError("Resource already exists");

// Error with metadata
var detailed = new ErrorWithMetadata(
    "Operation failed",
    new Dictionary<string, object>
    {
        ["userId"] = 123,
        ["timestamp"] = DateTime.UtcNow
    }
);
```

### Custom Error Types

```csharp
// Simple custom error
public record DatabaseError(string Message) : Error(Message);

// Custom error with properties
public record InsufficientFundsError : Error
{
    public decimal Required { get; }
    public decimal Available { get; }
    
    public InsufficientFundsError(decimal required, decimal available)
        : base($"Insufficient funds: required {required}, available {available}")
    {
        Required = required;
        Available = available;
    }
}

// Domain-specific errors
public record InvalidOrderStateError(OrderState Current, OrderState Expected)
    : Error($"Invalid order state: expected {Expected}, but was {Current}");
```

## Pattern Matching

### Match Method

```csharp
Result<Order> result = ProcessOrder(request);

// Transform result
string message = result.Match(
    success: order => $"Order {order.Id} processed successfully",
    failure: error => $"Failed to process order: {error.Message}"
);

// With side effects
result.Match(
    success: order => SendConfirmationEmail(order),
    failure: error => LogError(error)
);

// Async matching
await result.MatchAsync(
    success: async order => await SaveToDatabase(order),
    failure: async error => await NotifyAdmins(error)
);
```

### Switch Expressions

```csharp
var response = result switch
{
    { IsSuccess: true, Value: var order } => Ok(order),
    { IsFailure: true, Error: NotFoundError } => NotFound(),
    { IsFailure: true, Error: ValidationError ve } => BadRequest(ve.Message),
    { IsFailure: true } => StatusCode(500)
};
```

## Transforming Results

### Map - Transform Success Value

```csharp
Result<User> userResult = GetUser(id);

// Transform the success value
Result<string> nameResult = userResult.Map(user => user.Name);
Result<UserDto> dtoResult = userResult.Map(user => new UserDto(user));

// Chain transformations
Result<string> email = userResult
    .Map(user => user.Email)
    .Map(email => email.ToLower());
```

### MapError - Transform Error

```csharp
Result<User> result = GetUser(id);

// Transform the error
Result<User> enriched = result.MapError(error => 
    new ErrorWithMetadata(error.Message, new { Timestamp = DateTime.UtcNow }));

// Map specific error types
Result<User> apiResult = result.MapError(error => error switch
{
    NotFoundError => new ApiError(404, "Not Found"),
    ValidationError => new ApiError(400, "Bad Request"),
    _ => new ApiError(500, "Internal Error")
});
```

### Bind - Chain Operations

```csharp
Result<User> GetUser(int id);
Result<Order> GetLatestOrder(User user);
Result<Payment> ProcessPayment(Order order);

// Chain operations - short-circuits on first failure
Result<Payment> result = GetUser(userId)
    .Bind(user => GetLatestOrder(user))
    .Bind(order => ProcessPayment(order));

// Practical example
Result<string> ProcessUserEmail(int userId)
{
    return GetUser(userId)
        .Ensure(user => user.IsActive, new AuthorizationError("User not active"))
        .Map(user => user.Email)
        .Ensure(email => IsValidEmail(email), new ValidationError("Invalid email"))
        .Map(email => email.ToLower());
}
```

## Validation with Ensure

### Basic Ensure

```csharp
Result<int> result = Result.Success(42);

// Add validation
Result<int> validated = result
    .Ensure(x => x > 0, new ValidationError("Must be positive"))
    .Ensure(x => x < 100, new ValidationError("Must be less than 100"));

// With error factory
Result<User> userResult = GetUser(id)
    .Ensure(
        user => user.EmailVerified, 
        user => new ValidationError($"User {user.Email} has unverified email")
    );
```

### Predefined Validators

```csharp
// Numeric validators
Result<int> positive = Result.Success(42)
    .Ensure(x => x.IsPositive(), NumericErrors.MustBePositive)
    .Ensure(x => x.IsInRange(1, 100), NumericErrors.OutOfRange(1, 100));

// String validators
Result<string> email = Result.Success("test@example.com")
    .Ensure(s => s.IsNotEmpty(), StringErrors.CannotBeEmpty)
    .Ensure(s => s.IsEmail(), StringErrors.InvalidEmailFormat);

// DateTime validators
Result<DateTime> future = Result.Success(DateTime.Now.AddDays(1))
    .Ensure(d => d.IsFuture(), DateTimeErrors.MustBeInFuture);
```

### Multiple Validations with EnsureAll

```csharp
// Collect all validation errors
Result<User> validated = Result.Success(user)
    .EnsureAll(
        (u => u.Email.IsNotEmpty(), new ValidationError("Email required")),
        (u => u.Email.IsEmail(), new ValidationError("Invalid email")),
        (u => u.Age >= 18, new ValidationError("Must be 18+")),
        (u => u.Password.Length >= 8, new ValidationError("Password too short"))
    );

// If multiple validations fail, get CompositeError with all failures
if (validated.IsFailure && validated.Error is CompositeError composite)
{
    foreach (var error in composite.Errors)
    {
        Console.WriteLine(error.Message);
    }
}
```

## Collecting Results

### Multiple Results Handling

```csharp
var results = new[]
{
    ParseInt("42"),     // Success(42)
    ParseInt("abc"),    // Failure
    ParseInt("100"),    // Success(100)
    ParseInt("xyz")     // Failure
};

// Partition into successes and failures
var (successes, failures) = results.Partition();
// successes: [42, 100]
// failures: [ValidationError, ValidationError]

// Convert to single result (fails if any failed)
Result<int[]> all = results.Sequence(); // Failure (because some failed)

// Process until first failure
Result<List<int>> processed = results.TryCollect(); // Failure at first error
```

### Bind Multiple Results

```csharp
// When you have multiple operations that all must succeed
Result ValidateOrder(Order order);
Result CheckInventory(Order order);
Result ProcessPayment(Order order);

Result<Order> ProcessOrder(Order order)
{
    return Result.Success(order)
        .Bind(_ => ValidateOrder(order))
        .Bind(_ => CheckInventory(order))
        .Bind(_ => ProcessPayment(order))
        .Map(_ => order);
}

// Or use BindAll for parallel validation
Result<Order> ProcessOrderParallel(Order order)
{
    return Result.Success(order)
        .BindAll(
            _ => ValidateOrder(order),
            _ => CheckInventory(order),
            _ => ProcessPayment(order)
        )
        .Map(_ => order);
}
```

## Error Recovery

### OrElse - Provide Fallback

```csharp
Result<User> primary = GetUserFromCache(id);
Result<User> fallback = GetUserFromDatabase(id);

// Try primary, then fallback
Result<User> user = primary.OrElse(fallback);
Result<User> user2 = primary.OrElse(() => GetUserFromDatabase(id));
```

### Recover - Handle Specific Errors

```csharp
Result<Config> LoadConfig()
{
    return ReadConfigFile()
        .OrElse(error => error switch
        {
            NotFoundError => Result.Success(Config.Default),
            _ => Result.Failure<Config>(error)
        });
}
```

## Best Practices

### Do's

```csharp
// ✅ Use specific error types
Result.Failure<User>(new NotFoundError($"User {id} not found"));
Result.Failure<int>(new ValidationError("NEGATIVE_VALUE", "Value must be positive"));

// ✅ Chain operations for readability
var result = GetUser(id)
    .Ensure(u => u.IsActive, new AuthorizationError("User not active"))
    .Bind(u => GetUserProfile(u.Id))
    .Map(p => new ProfileDto(p));

// ✅ Handle all error cases
result.Match(
    success: value => ProcessValue(value),
    failure: error => error switch
    {
        ValidationError ve => HandleValidation(ve),
        NotFoundError nf => HandleNotFound(nf),
        _ => HandleGenericError(error)
    }
);
```

### Don'ts

```csharp
// ❌ Don't use generic errors when specific ones exist
Result.Failure<User>(new Error("Not found")); // Use NotFoundError

// ❌ Don't access Value/Error without checking
var value = result.Value; // Dangerous!
var error = result.Error; // Dangerous!

// ❌ Don't ignore errors
var result = GetUser(id);
ProcessUser(result.Value); // What if it failed?

// ❌ Don't throw exceptions from Result methods
Result<int> Bad() => throw new Exception(); // Defeats the purpose!
```

## Advanced Patterns

### Railway-Oriented Programming

```csharp
public class OrderService
{
    public Result<OrderConfirmation> ProcessOrder(OrderRequest request)
    {
        return ValidateRequest(request)
            .Bind(CreateOrder)
            .Bind(CheckInventory)
            .Bind(CalculatePricing)
            .Bind(ProcessPayment)
            .Bind(UpdateInventory)
            .Bind(SendConfirmation);
    }
    
    private Result<Order> CreateOrder(OrderRequest request) { ... }
    private Result<Order> CheckInventory(Order order) { ... }
    private Result<Order> CalculatePricing(Order order) { ... }
    private Result<Order> ProcessPayment(Order order) { ... }
    private Result<Order> UpdateInventory(Order order) { ... }
    private Result<OrderConfirmation> SendConfirmation(Order order) { ... }
}
```

### Result in Domain Models

```csharp
public class BankAccount
{
    public decimal Balance { get; private set; }
    
    public Result Withdraw(decimal amount)
    {
        if (amount <= 0)
            return Result.Failure(new ValidationError("Amount must be positive"));
            
        if (amount > Balance)
            return Result.Failure(new InsufficientFundsError(amount, Balance));
            
        Balance -= amount;
        return Result.Success();
    }
    
    public Result<Transaction> Transfer(BankAccount to, decimal amount)
    {
        return Withdraw(amount)
            .Bind(() => to.Deposit(amount))
            .Map(() => new Transaction(this, to, amount));
    }
}
```

## Next Steps

- Explore [Error Types](./error-types.md) in detail
- Master [Pattern Matching](./pattern-matching.md) with Result
- See [API Reference](../api/result-api.md) for complete method list
- Check [Real-World Examples](../examples/api-development.md)