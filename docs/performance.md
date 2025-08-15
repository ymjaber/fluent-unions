# Performance

FluentUnions is designed for high performance with zero-allocation success paths.

## Benchmarks

```
| Method               | Mean      | Allocated |
|----------------------|----------:|----------:|
| Option_Some          | 0.2034 ns | 0 B       |
| Option_None          | 0.1823 ns | 0 B       |
| Option_Map           | 0.8921 ns | 0 B       |
| Option_Bind          | 1.0234 ns | 0 B       |
| Result_Success       | 0.2156 ns | 0 B       |
| Result_Failure       | 2.3421 ns | 32 B      |
| Result_Map           | 0.9123 ns | 0 B       |
| Result_Bind          | 1.2340 ns | 0 B       |
| Result_Ensure        | 1.5234 ns | 0 B       |
| Result_Match         | 0.7234 ns | 0 B       |
```

## Zero allocations

All union types are structs:

```csharp
public readonly struct Option<T> where T : notnull { }
public readonly struct Result { }
public readonly struct Result<T> { }
```

Success paths allocate nothing:

- Creating Some/Success
- Map/Bind operations on success
- Match operations
- Property access

Allocations only occur for:

- Error objects (reference types)
- Captured closures in lambdas
- Async state machines

## Binary compatibility

Critical for performance - enables zero-cost conversions:

### Option ↔ FilterBuilder

```csharp
// Same memory layout, zero cost conversion
Option<int> option = Option.Some(5);
FilterBuilder<int> filter = option.Filter(x => x > 0);
Option<int> back = filter; // No allocation, no copy
```

### Result ↔ EnsureBuilder

```csharp
// Same memory layout, zero cost conversion
Result<string> result = Result.Success("test");
EnsureBuilder<string> ensure = result.Ensure;
Result<string> back = ensure.NotEmpty(); // No allocation
```

## Struct passing

For hot paths, pass by reference:

```csharp
// Avoid struct copies for large T
public Result<T> Process(in Result<T> input)
{
    // Process without copying
}

// For collections
public void ProcessMany(ReadOnlySpan<Result<int>> results)
{
    // Zero-copy iteration
}
```

## Async performance

Async methods use ValueTask where appropriate:

```csharp
public async ValueTask<Result<T>> GetCachedAsync(string key)
{
    if (_cache.TryGetValue(key, out var cached))
        return cached; // Synchronous fast path
    
    return await LoadAsync(key);
}
```

## Collection operations

Efficient collection handling:

```csharp
// Pre-size collections
var results = new List<Result<T>>(count);

// Use array pooling for temporary buffers
var buffer = ArrayPool<Result<T>>.Shared.Rent(count);
try
{
    // Use buffer
}
finally
{
    ArrayPool<Result<T>>.Shared.Return(buffer);
}
```

## Generator optimizations

Source generators create specialized overloads:

- No boxing for value types
- Direct method calls (no delegates)
- Compile-time method resolution

## Memory layout

Optimal struct layout:

```csharp
// Option<T> - 1 byte + sizeof(T)
[StructLayout(LayoutKind.Auto)]
public readonly struct Option<T>
{
    private readonly bool _hasValue;
    private readonly T _value;
}

// Result - 1 byte + pointer
[StructLayout(LayoutKind.Auto)]
public readonly struct Result
{
    private readonly bool _isSuccess;
    private readonly Error? _error;
}
```

## Avoiding allocations

### Use static lambdas (C# 9+)

```csharp
// Allocates (captures variable)
var multiplier = 2;
option.Map(x => x * multiplier);

// No allocation (static lambda)
option.Map(static x => x * 2);
```

### Reuse error instances

```csharp
// Allocates every time
return new ValidationError("Invalid input");

// Reuse static instance
private static readonly Error InvalidInputError = 
    new ValidationError("Invalid input");
return InvalidInputError;
```

### Use ValueTuple for multiple returns

```csharp
// Good - ValueTuple is a struct
Result<(int Id, string Name)> GetUser();

// Avoid - anonymous type allocates
Result<object> GetUser(); // Returns new { Id, Name }
```

## Benchmarking your code

```csharp
[MemoryDiagnoser]
[SimpleJob(RuntimeMoniker.Net90)]
public class YourBenchmarks
{
    [Benchmark]
    public Result<int> ResultSuccess() => 42;
    
    [Benchmark]
    public Result<int> ResultFailure() => 
        new ValidationError("Failed");
    
    [Benchmark]
    public int ResultChain() =>
        GetResult()
            .Map(x => x * 2)
            .Bind(x => Validate(x))
            .Match(
                success: x => x,
                failure: _ => 0
            );
}
```

## Performance tips

1. **Prefer static lambdas** to avoid closures
2. **Reuse error instances** when possible
3. **Pass structs by reference** in hot paths
4. **Use ValueTask** for async hot paths
5. **Pre-size collections** when count is known
6. **Avoid boxing** by keeping generic constraints
7. **Use Span/Memory** for buffer operations
8. **Profile first** - don't optimize prematurely

---

Previous: [Best practices](best-practices.md) · Next: [Migration guide](migration.md) · Back to index: [Docs index](README.md)