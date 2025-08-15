# Option<T> Collections

## Working with collections of Options

### Sequence - Convert collection to Option of collection

```csharp
// All must be Some for result to be Some
List<Option<int>> options = [Option.Some(1), Option.Some(2), Option.Some(3)];
Option<List<int>> result = options.Sequence(); // Some([1, 2, 3])

// Any None makes result None
List<Option<int>> withNone = [Option.Some(1), Option.None, Option.Some(3)];
Option<List<int>> none = withNone.Sequence(); // None
```

### Traverse - Map and sequence

```csharp
Option<int> ParseInt(string s) =>
    int.TryParse(s, out var i) ? Option.Some(i) : Option.None;

List<string> strings = ["1", "2", "3"];
Option<List<int>> numbers = strings.Traverse(ParseInt); // Some([1, 2, 3])

List<string> invalid = ["1", "abc", "3"];
Option<List<int>> none = invalid.Traverse(ParseInt); // None
```

### Flatten - Filter and unwrap

```csharp
// Keep only Some values
List<Option<int>> mixed = [
    Option.Some(1),
    Option.None,
    Option.Some(2),
    Option.None,
    Option.Some(3)
];

List<int> values = mixed.Flatten(); // [1, 2, 3]
```

### FirstOrNone - Safe head

```csharp
var list = new List<int> { 1, 2, 3 };
Option<int> first = list.FirstOrNone(); // Some(1)

var empty = new List<int>();
Option<int> none = empty.FirstOrNone(); // None

// With predicate
Option<int> even = list.FirstOrNone(x => x % 2 == 0); // Some(2)
```

### SingleOrNone - Exactly one element

```csharp
var single = new[] { 42 };
Option<int> value = single.SingleOrNone(); // Some(42)

var multiple = new[] { 1, 2, 3 };
Option<int> none1 = multiple.SingleOrNone(); // None (too many)

var empty = Array.Empty<int>();
Option<int> none2 = empty.SingleOrNone(); // None (too few)
```

### TryGet - Dictionary safe access

```csharp
var dict = new Dictionary<string, int> { ["key"] = 42 };

Option<int> value = dict.TryGet("key"); // Some(42)
Option<int> missing = dict.TryGet("missing"); // None
```

## Collection operations on Option

### ToList/ToArray

```csharp
Option<int> some = Option.Some(42);
List<int> list = some.ToList(); // [42]
int[] array = some.ToArray(); // [42]

Option<int> none = Option.None;
List<int> empty = none.ToList(); // []
```

### AsEnumerable

```csharp
Option<string> option = Option.Some("test");

foreach (var value in option.AsEnumerable())
{
    Console.WriteLine(value); // Prints "test"
}

// None produces empty enumerable
foreach (var value in Option<string>.None.AsEnumerable())
{
    // Never executes
}
```

## Pattern: Optional chaining with collections

```csharp
Option<Order> GetOrder(int id) => /* ... */;
Option<List<Item>> GetItems(Order order) => /* ... */;
Option<decimal> CalculateTotal(List<Item> items) => /* ... */;

var total = GetOrder(123)
    .Bind(GetItems)
    .Bind(CalculateTotal)
    .Match(
        some: t => $"Total: ${t}",
        none: () => "Order not found or invalid"
    );
```

## Pattern: Aggregating Options

```csharp
// Sum all present values
List<Option<decimal>> prices = GetPrices();
decimal total = prices
    .Flatten() // Get only Some values
    .Sum();   // Standard LINQ

// Or with default for None
decimal totalWithDefault = prices
    .Select(p => p.Match(some: v => v, none: () => 0m))
    .Sum();
```

---

Previous: [Operations](operations.md) · Next: [Conversions](conversions.md) · Back to index: [Docs index](../README.md)