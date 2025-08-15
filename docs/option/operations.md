# Option<T> Operations

## Map - Transform the value

Transform the value inside Some, None stays None:

```csharp
Option<string> name = Option.Some("Alice");
Option<int> length = name.Map(s => s.Length); // Some(5)

Option<string> none = Option<string>.None;
Option<int> stillNone = none.Map(s => s.Length); // None
```

## Bind - Chain operations

Chain operations that return Option:

```csharp
Option<int> ParseInt(string s) =>
    int.TryParse(s, out var i) ? Option.Some(i) : Option.None;

Option<double> Sqrt(int i) =>
    i >= 0 ? Option.Some(Math.Sqrt(i)) : Option.None;

var result = Option.Some("16")
    .Bind(ParseInt)  // Some(16)
    .Bind(Sqrt);     // Some(4.0)
```

## Filter - Keep if predicate matches

```csharp
Option<int> value = Option.Some(42);

var positive = value.Filter(x => x > 0);  // Some(42)
var negative = value.Filter(x => x < 0);  // None

// Chained filters
var result = Option.Some(42)
    .Filter(x => x > 0)
    .Filter(x => x < 100)
    .Filter(x => x % 2 == 0); // Some(42)
```

## Match - Handle both cases

```csharp
string Display(Option<User> user) =>
    user.Match(
        some: u => $"User: {u.Name}",
        none: () => "No user"
    );

// With async
async Task<string> ProcessAsync(Option<Data> data) =>
    await data.MatchAsync(
        some: async d => await ProcessData(d),
        none: async () => await GetDefault()
    );
```

## OrElse - Provide fallback

```csharp
Option<int> primary = Option<int>.None;
Option<int> fallback = Option.Some(42);

var result = primary.OrElse(fallback); // Some(42)
var result2 = primary.OrElse(() => Option.Some(100)); // Some(100)
```

## Side effects

```csharp
option.OnSome(value => Console.WriteLine($"Got {value}"));
option.OnNone(() => Console.WriteLine("Got nothing"));

// Both
option.OnEither(
    some: v => LogValue(v),
    none: () => LogMissing()
);
```

## ToResult - Convert to Result

```csharp
Option<string> option = GetOption();

// Convert with error for None
Result<string> result = option.ToResult(
    () => new NotFoundError("Value not found")
);

// Or with default error
Result<string> result = option.ToResult("Value required");
```

## Async operations

```csharp
// Async Map
Task<Option<int>> lengthAsync = optionAsync.MapAsync(
    async s => await GetLengthAsync(s)
);

// Async Bind
Task<Option<User>> userAsync = optionAsync.BindAsync(
    async id => await FindUserAsync(id)
);
```

## LINQ support

```csharp
// Select (Map)
var lengths = from s in Option.Some("test")
              select s.Length; // Some(4)

// SelectMany (Bind)
var result = from x in Option.Some(5)
             from y in Option.Some(3)
             select x + y; // Some(8)

// Where (Filter)
var filtered = from x in Option.Some(42)
               where x > 0
               select x; // Some(42)
```

---

Previous: [Core concepts](core-concepts.md) · Next: [Collections](collections.md) · Back to index: [Docs index](../README.md)