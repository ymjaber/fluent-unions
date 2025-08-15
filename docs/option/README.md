# Option<T> Type

Option<T> is a discriminated union representing Some(T value) | None. It eliminates null reference exceptions by making the absence of values explicit in the type system.

## In this section

- [Core concepts](core-concepts.md) - Some vs None, discriminated union fundamentals
- [Operations](operations.md) - Map, Bind, Match, Filter, and more
- [Collections](collections.md) - Working with collections of Options
- [Conversions](conversions.md) - ToResult, implicit conversions, AsOption
- [Patterns](patterns.md) - Common usage patterns and idioms

## Quick example

```csharp
// Replace nullable references
public Option<User> FindUser(int id)
{
    var user = database.GetUser(id);
    return user.AsOption(); // null becomes None
}

// Chain operations safely
var email = FindUser(123)
    .Map(u => u.Email)
    .Filter(e => e.Contains("@"))
    .Match(
        some: e => e,
        none: () => "no-email@example.com"
    );
```

## When to use

- Replace nullable reference types
- Model optional values explicitly
- Chain operations that might not produce values
- Avoid defensive null checking

## Rules

- Never use `Option<T?>` with nullable types
- Prefer Match over direct Value access
- Use analyzers to catch unsafe access patterns
- Chain operations with Map/Bind for cleaner code

---

Back to index: [Docs index](../README.md) · Next: [Core concepts](core-concepts.md)