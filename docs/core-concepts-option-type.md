# The Option Type

`Option<T>` is a container type that represents an optional value - it either contains a value (Some) or it doesn't (None). It's a type-safe alternative to null references and nullable value types.

## Understanding Option<T>

### The Problem It Solves

Consider this common scenario:

```csharp
// Traditional approach with nulls
User? FindUserByEmail(string email)
{
    return users.FirstOrDefault(u => u.Email == email);
}

// Caller might forget to check null
var user = FindUserByEmail("alice@example.com");
var name = user.Name; // 💥 Potential NullReferenceException
```

With `Option<T>`:

```csharp
// Option-based approach
Option<User> FindUserByEmail(string email)
{
    var user = users.FirstOrDefault(u => u.Email == email);
    return Option.From(user);
}

// Compiler ensures safe handling
var userOption = FindUserByEmail("alice@example.com");
var name = userOption.Map(u => u.Name).GetOr("Unknown");
```

### Core Properties

```csharp
Option<int> some = Option.Some(42);
Option<int> none = Option<int>.None;

// Properties
bool hasSome = some.IsSome;  // true
bool hasNone = some.IsNone;  // false
bool isEmpty = none.IsNone;  // true

// Safe value access
if (some.IsSome)
{
    int value = some.Value; // Safe here
}

// Unsafe access triggers analyzer warning
int unsafeValue = none.Value; // ⚠️ FU0001: Option.Value accessed without checking IsSome
```

## Creating Options

### Factory Methods

```csharp
// Create Some
Option<string> name = Option.Some("Alice");
Option<int> age = Option.Some(25);

// Create None
Option<string> empty = Option<string>.None;
Option<int> nothing = Option.None; // Type inference when possible

// From nullable
string? nullable = GetNullableString();
Option<string> fromNullable = Option.From(nullable);

// Conditional creation
Option<int> adult = Option.When(age >= 18, age);
Option<string> validEmail = Option.When(IsValidEmail(email), email);
```

### Extension Methods

```csharp
// Convert nullable to Option
string? nullable = "Hello";
Option<string> option = nullable.AsOption();

// Create from dictionary lookup
var dict = new Dictionary<string, int> { ["key"] = 42 };
Option<int> value = dict.GetOption("key");    // Some(42)
Option<int> missing = dict.GetOption("other"); // None
```

## Pattern Matching

### Match Method

The safest way to work with Options is pattern matching:

```csharp
Option<User> userOption = GetUser();

// Basic matching
string result = userOption.Match(
    some: user => $"Hello, {user.Name}!",
    none: () => "No user found"
);

// With side effects
userOption.Match(
    some: user => Console.WriteLine($"User: {user.Name}"),
    none: () => Console.WriteLine("No user")
);

// Async matching
await userOption.MatchAsync(
    some: async user => await SendEmailAsync(user.Email),
    none: async () => await LogMissingUserAsync()
);
```

### Switch Expressions

```csharp
var message = userOption switch
{
    { IsSome: true } => "User exists",
    { IsNone: true } => "User missing"
};

// With value extraction
var greeting = userOption switch
{
    { IsSome: true, Value: var user } => $"Hello, {user.Name}",
    _ => "Hello, stranger"
};
```

## Transforming Options

### Map - Transform the Value

```csharp
Option<User> userOption = GetUser();

// Transform the inner value
Option<string> nameOption = userOption.Map(user => user.Name);
Option<int> ageOption = userOption.Map(user => user.Age);

// Chain transformations
Option<string> upperEmail = userOption
    .Map(user => user.Email)
    .Map(email => email.ToUpper());
```

### Bind - Chain Operations

```csharp
// When the transformation might also return an Option
Option<User> GetUser(int id);
Option<Address> GetUserAddress(User user);

Option<Address> addressOption = GetUser(123)
    .Bind(user => GetUserAddress(user));

// Practical example
Option<Order> GetLatestOrder(int userId)
{
    return GetUser(userId)
        .Bind(user => user.Orders.LastOrDefault().AsOption());
}
```

### Filter - Conditional Keeping

```csharp
Option<User> userOption = GetUser();

// Keep only if condition is met
Option<User> activeUser = userOption.Filter(user => user.IsActive);
Option<User> premiumUser = userOption.Filter(user => user.IsPremium);

// Chain filters
Option<User> validUser = userOption
    .Filter(user => user.IsActive)
    .Filter(user => user.EmailVerified)
    .Filter(user => user.Age >= 18);
```

## Extracting Values

### Safe Extraction

```csharp
Option<int> option = GetNumber();

// Provide default value
int value1 = option.GetOr(0);
int value2 = option.GetOr(() => ComputeDefault());

// Try to get value
if (option.TryGetValue(out var value))
{
    Console.WriteLine($"Got value: {value}");
}

// Convert to nullable
int? nullable = option.ToNullable();
```

### Unsafe Extraction

```csharp
// Only use when you're certain it has a value
Option<int> definitelyHasValue = Option.Some(42);
int value = definitelyHasValue.Value; // OK, but analyzer will warn if not checked

// Throw if None
int valueOrThrow = option.GetOrThrow(); // Throws InvalidOperationException if None
int valueOrCustom = option.GetOrThrow(() => new CustomException("No value"));
```

## Combining Options

### OrElse - Fallback Values

```csharp
Option<string> primary = Option<string>.None;
Option<string> secondary = Option.Some("fallback");

// Try primary, then secondary
Option<string> result = primary.OrElse(secondary);
Option<string> result2 = primary.OrElse(() => Option.Some("computed"));
```

## Collection Operations

### Options as Collections

```csharp
Option<int> some = Option.Some(42);
Option<int> none = Option<int>.None;

// Convert to enumerable
IEnumerable<int> values1 = some.ToEnumerable(); // [42]
IEnumerable<int> values2 = none.ToEnumerable(); // []

// Use LINQ
var doubled = some.Select(x => x * 2);           // Some(84)
var filtered = some.Where(x => x > 50);          // None
```

### Collections of Options

```csharp
var options = new[]
{
    Option.Some(1),
    Option<int>.None,
    Option.Some(3),
    Option<int>.None,
    Option.Some(5)
};

// Get only the Some values
int[] values = options.Flatten(); // [1, 3, 5]

// Partition into Some and None
var (somes, noneCount) = options.Partition(); // ([1, 3, 5], 2)

// Convert to Option of collection (None if any are None)
Option<int[]> allOrNone = options.Sequence(); // None (because of None values)
```

## Predefined Filters

FluentUnions provides many built-in filters:

```csharp
// Numeric filters
Option<int> positive = Option.Some(42).Filter(x => x.IsPositive());
Option<double> inRange = Option.Some(3.14).Filter(x => x.IsInRange(0, 10));

// String filters
Option<string> notEmpty = Option.Some("hello").Filter(s => s.IsNotEmpty());
Option<string> email = Option.Some("test@example.com").Filter(s => s.IsEmail());

// Boolean filters
Option<bool> isTrue = Option.Some(true).Filter(b => b.IsTrue());

// DateTime filters
Option<DateTime> future = Option.Some(DateTime.Now.AddDays(1))
    .Filter(d => d.IsFuture());
```

## Best Practices

### Do's

```csharp
// ✅ Use pattern matching for safety
var result = option.Match(
    some: value => ProcessValue(value),
    none: () => HandleMissing()
);

// ✅ Chain operations for clarity
var processed = GetUser(id)
    .Filter(u => u.IsActive)
    .Map(u => u.Email)
    .GetOr("no-email");

// ✅ Use specific None reasons in domain logic
Option<User> FindActiveUser(int id)
{
    var user = GetUser(id);
    if (user.IsNone) return Option<User>.None;
    if (!user.Value.IsActive) return Option<User>.None;
    return user;
}
```

### Don'ts

```csharp
// ❌ Don't access Value without checking
var value = option.Value; // Dangerous!

// ❌ Don't use Option<T?> with nullable types
Option<string?> bad = Option.Some<string?>(null); // Confusing!

// ❌ Don't compare Option to null
if (option == null) { } // Option is a struct, never null

// ❌ Don't overuse for error handling
Option<User> GetUser(int id); // OK for "not found"
Option<User> SaveUser(User user); // Bad - use Result<User> for operations that can fail
```

## Advanced Patterns

### Custom Extension Methods

```csharp
public static class OptionExtensions
{
    // Tap into the value without transforming
    public static Option<T> Tap<T>(this Option<T> option, Action<T> action)
        where T : notnull
    {
        if (option.IsSome)
            action(option.Value);
        return option;
    }
    
    // Log and return
    public static Option<T> LogIfNone<T>(this Option<T> option, string message)
        where T : notnull
    {
        if (option.IsNone)
            Console.WriteLine($"None: {message}");
        return option;
    }
}
```

### Option in Domain Models

```csharp
public class User
{
    public string Email { get; }
    public Option<string> PhoneNumber { get; }
    public Option<DateTime> LastLoginDate { get; }
    
    public User(string email, Option<string> phone = default)
    {
        Email = email;
        PhoneNumber = phone.IsNone ? Option<string>.None : phone;
        LastLoginDate = Option<DateTime>.None;
    }
    
    public void RecordLogin()
    {
        LastLoginDate = Option.Some(DateTime.UtcNow);
    }
}
```

## Next Steps

- Learn about [Result Type](./result-type.md) for error handling
- Explore [Pattern Matching](./pattern-matching.md) techniques
- See [API Reference](../api/option-api.md) for complete method list
- Check [Real-World Examples](../examples/data-validation.md)