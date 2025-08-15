# Result<T> Operations

## Map - Transform the success value

```csharp
Result<int> number = Result.Success(42);
Result<string> text = number.Map(n => n.ToString()); // Success("42")

Result<int> failure = new ValidationError("Failed");
Result<string> stillFailure = failure.Map(n => n.ToString()); // Failure
```

## Bind - Chain operations that return Result

```csharp
Result<User> GetUser(int id) => /* ... */;
Result<Order> GetLatestOrder(User user) => /* ... */;
Result<Invoice> GetInvoice(Order order) => /* ... */;

var invoice = GetUser(123)
    .Bind(user => GetLatestOrder(user))
    .Bind(order => GetInvoice(order));

// With different types
Result<string> ParseString(string input) => /* ... */;
Result<int> ParseInt(string s) => /* ... */;
Result<DateTime> ParseDate(int timestamp) => /* ... */;

var date = ParseString(input)
    .Bind(ParseInt)
    .Bind(ParseDate);
```

## Match - Handle both cases

```csharp
// Return value
int statusCode = result.Match(
    success: value => 200,
    failure: error => error switch
    {
        ValidationError => 400,
        NotFoundError => 404,
        AuthorizationError => 403,
        _ => 500
    }
);

// Perform actions
await result.MatchAsync(
    success: async value => await SaveToDatabase(value),
    failure: async error => await LogError(error)
);
```

## Ensure - Add validations

```csharp
// Built-in validations
var validated = Result.For(email)
    .Ensure.NotEmpty()
    .Ensure.MatchesEmail()
    .Ensure.ShorterThan(255);

// Custom validations
var result = GetUser(id)
    .Ensure(u => u.IsActive, "User is not active")
    .Ensure(u => u.EmailVerified, "Email not verified")
    .Ensure(u => u.Age >= 18, "Must be 18 or older");

// With error factories
var result = GetValue()
    .Ensure(
        v => v > 0,
        () => new ValidationError($"Value must be positive, was {v}")
    );
```

## Side effects

```csharp
// On success only
result.OnSuccess(value => 
{
    Console.WriteLine($"Success: {value}");
    UpdateCache(value);
});

// On failure only
result.OnFailure(error => 
{
    Logger.LogError(error);
    SendAlert(error);
});

// Both cases
result.OnEither(
    success: value => LogSuccess(value),
    failure: error => LogError(error)
);
```

## GetValueOrDefault

```csharp
Result<int> result = GetNumber();

// With default value
int value = result.GetValueOrDefault(0);

// With factory
int computed = result.GetValueOrDefault(() => ComputeDefault());

// With Match
int value = result.Match(
    success: v => v,
    failure: _ => 42
);
```

## GetValueOrThrow

```csharp
// Throw on failure (use sparingly)
Result<string> result = GetString();
string value = result.GetValueOrThrow(); // Throws if failure

// Custom exception
string value = result.GetValueOrThrow(
    error => new ApplicationException($"Failed: {error.Message}")
);
```

## Error operations

```csharp
// Transform error
var result = operation()
    .MapError(error => new ApplicationError(
        $"Operation failed: {error.Message}"
    ));

// Add metadata to error
var result = operation()
    .MapError(error => new ErrorWithMetadata(
        error,
        new Dictionary<string, object>
        {
            ["operation"] = "UserCreation",
            ["timestamp"] = DateTime.UtcNow
        }
    ));

// Compensate with fallback
var result = primary()
    .Compensate(error => fallback());
```

## Filtering

```csharp
// Filter success values
Result<int> result = Result.Success(42);
Result<int> filtered = result.Filter(x => x > 0); // Still Success(42)
Result<int> filtered2 = result.Filter(x => x < 0); // Failure

// With custom error
Result<int> filtered = result.Filter(
    x => x > 0,
    () => new ValidationError("Value must be positive")
);
```

## ToOption - Convert to Option

```csharp
Result<string> result = GetResult();

// Success → Some, Failure → None
Option<string> option = result.ToOption();

// Can also use Match
Option<string> option = result.Match(
    success: value => Option.Some(value),
    failure: _ => Option<string>.None
);
```

## Async operations

```csharp
// Async Map
Task<Result<string>> textAsync = resultAsync.MapAsync(
    async value => await TransformAsync(value)
);

// Async Bind
Task<Result<User>> userAsync = resultAsync.BindAsync(
    async id => await GetUserAsync(id)
);

// Async Match
string message = await resultAsync.MatchAsync(
    success: async v => await FormatAsync(v),
    failure: async e => await FormatErrorAsync(e)
);
```

## LINQ support

```csharp
// Select (Map)
var lengths = from s in Result.Success("test")
              select s.Length; // Success(4)

// SelectMany (Bind)
var result = from user in GetUser(id)
             from order in GetOrder(user)
             from invoice in GetInvoice(order)
             select invoice;

// Where (Filter)
var filtered = from x in Result.Success(42)
               where x > 0
               select x; // Success(42)
```

## Tuple operations (via generators)

```csharp
// Combine multiple Results
Result<int> r1 = 42;
Result<string> r2 = "test";
Result<bool> r3 = true;

Result<(int, string, bool)> combined = Result.Bind(
    r1, r2, r3,
    (i, s, b) => (i, s, b)
);

// Map multiple values
var result = Result.Map(
    GetInt(),
    GetString(),
    GetBool(),
    (i, s, b) => new Data(i, s, b)
);
```

---

Previous: [Core concepts](core-concepts.md) · Next: [Validation](validation.md) · Back to index: [Docs index](../README.md)