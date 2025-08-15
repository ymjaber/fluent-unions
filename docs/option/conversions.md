# Option<T> Conversions

## From nullable to Option

```csharp
// Extension method
string? nullable = GetNullableString();
Option<string> option = nullable.AsOption(); // null → None

// Generic constraint ensures non-nullable T
public Option<T> Process<T>(T? value) where T : class
{
    return value.AsOption();
}
```

## From value to Option

```csharp
// Direct creation
Option<int> some = Option.Some(42);

// Extension method
var user = new User();
Option<User> option = user.AsOption(); // Always Some

// Conditional
Option<int> maybe = hasValue 
    ? Option.Some(value) 
    : Option<int>.None;
```

## To Result

```csharp
Option<string> option = GetOption();

// With error factory
Result<string> result = option.ToResult(
    () => new NotFoundError("Value not found")
);

// With error message
Result<string> result = option.ToResult("Value is required");

// Custom error
Result<string> result = option.Match<Result<string>>(
    some: v => v,
    failure: () => new ValidationError("Missing value")
);
```

## To nullable

```csharp
Option<string> option = GetOption();

// Reference types
string? nullable = option.Match(
    some: v => v,
    none: () => null
);

// Value types
Option<int> intOption = GetIntOption();
int? nullableInt = intOption.Match(
    some: v => (int?)v,
    none: () => null
);
```

## To default value

```csharp
// GetValueOrDefault
Option<int> option = Option<int>.None;
int value = option.GetValueOrDefault(); // 0
int custom = option.GetValueOrDefault(42); // 42

// Or with Match
string text = option.Match(
    some: v => v.ToString(),
    none: () => "default"
);
```

## Binary compatibility with FilterBuilder

Option<T> is binary compatible with FilterBuilder<T> for performance:

```csharp
// Zero-cost conversion
Option<int> option = Option.Some(42);
FilterBuilder<int> filter = option.Filter(x => x > 0);
Option<int> back = filter; // Same memory layout

// This enables efficient chaining
var result = Option.Some(10)
    .Filter(x => x > 0)
    .Filter(x => x < 100)
    .Filter(x => x % 2 == 0); // Still Option<int>
```

## Collection conversions

```csharp
// To collection
Option<int> some = Option.Some(42);
List<int> list = some.ToList(); // [42]
int[] array = some.ToArray(); // [42]

Option<int> none = Option.None;
List<int> empty = none.ToList(); // []

// From collection
var numbers = new[] { 1, 2, 3 };
Option<int> first = numbers.FirstOrNone(); // Some(1)
Option<int> single = numbers.SingleOrNone(); // None (multiple)
```

## Implicit conversions

```csharp
// From value to Some (implicit)
Option<int> option = 42; // Some(42)

// Must be explicit for None
Option<int> none = Option<int>.None;

// In method calls
void Process(Option<string> value) { }
Process("test"); // Implicit Some("test")
Process(Option<string>.None); // Explicit None
```

## Try pattern conversions

```csharp
// TryParse pattern
Option<int> ParseInt(string s)
{
    return int.TryParse(s, out var result) 
        ? Option.Some(result) 
        : Option<int>.None;
}

// TryGet pattern
Option<V> TryGet<K, V>(Dictionary<K, V> dict, K key)
{
    return dict.TryGetValue(key, out var value)
        ? Option.Some(value)
        : Option<V>.None;
}

// Extension method available
var dict = new Dictionary<string, int>();
Option<int> value = dict.TryGet("key");
```

---

Previous: [Collections](collections.md) · Next: [Patterns](patterns.md) · Back to index: [Docs index](../README.md)