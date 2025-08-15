# Option<T> Core Concepts

## What it is

Option<T> is a discriminated union with two states:

- **Some(T value)**: Contains a value
- **None**: No value present

This makes the absence of values explicit and type-safe.

## Creating Options

```csharp
// Explicit creation
Option<int> some = Option.Some(42);
Option<int> none = Option<int>.None;

// From nullable
string? nullable = GetNullableString();
Option<string> option = nullable.AsOption(); // null → None

// From value
Option<User> user = new User().AsOption(); // Never None

// Conditional creation
Option<int> maybe = condition ? Option.Some(5) : Option.None;
```

## Checking state

```csharp
if (option.IsSome)
{
    // Safe to access Value here
    var value = option.Value;
}

if (option.IsNone)
{
    // Handle absence
}

// Pattern matching (C# 8+)
var message = option switch
{
    { IsSome: true } => $"Value: {option.Value}",
    _ => "No value"
};
```

## Match - Handle both cases

```csharp
// Must handle both Some and None
string result = option.Match(
    some: value => $"Got {value}",
    none: () => "Got nothing"
);

// With different return types
object result = option.Match<object>(
    some: value => value,
    none: () => new MissingValue()
);
```

## Struct implementation

Option<T> is a struct for performance:

- Zero heap allocations
- Stack allocated for better cache locality
- Efficient copying

```csharp
// This is efficient - no boxing
Option<int> opt1 = Option.Some(42);
Option<int> opt2 = opt1; // Struct copy
```

## Equality

Options compare by their state and value:

```csharp
Option.Some(5) == Option.Some(5)  // true
Option.Some(5) == Option.Some(6)  // false
Option.Some(5) == Option.None     // false
Option<int>.None == Option<int>.None // true
```

## Edge cases

- Option<T> where T : struct still distinguishes Some(default) from None
- Never compare Option with null - use IsNone instead
- Value property throws InvalidOperationException when None

---

Previous: [Option overview](README.md) · Next: [Operations](operations.md) · Back to index: [Docs index](../README.md)