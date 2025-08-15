# Best practices and code smells

## Core rules

- Use Result/Option instead of exceptions for expected failures
- Prefer implicit conversions over explicit factory methods
- Use Match for exhaustive handling
- Access Value/Error only after state checks
- Let analyzers guide you to safe patterns

## Option<T>

- Never use `Option<T?>` with nullable reference types
- Prefer `Match` over `IsSome/IsNone` checks
- Use `Map/Bind` for transformations instead of unpacking
- Return `Option<T>` from methods that might not find values

```csharp
// ❌ Bad
public User? GetUser(int id) => database.FindUser(id);

// ✅ Good  
public Option<User> GetUser(int id) => 
    database.FindUser(id).AsOption();
```

## Result types

- Use `Result` for void operations that can fail
- Use `Result<T>` when returning values that might fail
- Prefer domain-specific error types over generic messages
- Chain operations with `Bind` for railway-oriented programming

```csharp
// ❌ Bad
public void Save(Data data)
{
    if (!IsValid(data))
        throw new Exception("Invalid");
    // ...
}

// ✅ Good
public Result Save(Data data)
{
    if (!IsValid(data))
        return new ValidationError("Invalid data");
    // ...
    return Result.Success();
}
```

## Error handling

- Use specific error types for clear intent
- Add metadata at system boundaries
- Prefer CompositeError over multiple exceptions
- Use short-circuit for critical paths, accumulation for validation

```csharp
// ❌ Bad
return new Error("Something went wrong");

// ✅ Good
return new ValidationError("Email format invalid");
```

## Validation patterns

- Validate at boundaries (API, UI, external systems)
- Use built-in Ensure methods for common validations
- Accumulate errors for user-facing validation
- Short-circuit for internal invariants

```csharp
// ❌ Bad - throws multiple exceptions
if (string.IsNullOrEmpty(email)) throw new Exception("Email required");
if (!email.Contains("@")) throw new Exception("Invalid email");

// ✅ Good - accumulates all errors
Result.For(email)
    .EnsureAll(
        e => !string.IsNullOrEmpty(e),
        e => e.Contains("@")
    );
```

## Performance

- Result/Option are structs - pass by reference for hot paths
- Success path allocates nothing
- Use `in` parameter modifier for read-only access
- Avoid boxing by keeping generic constraints

```csharp
// For hot paths with large structs
public Result<T> Process(in Result<T> input) { }
```

## Async patterns

- Use async overloads (MapAsync, BindAsync, MatchAsync)
- Don't await inside Map/Bind - use async variants
- ConfigureAwait(false) in library code

```csharp
// ❌ Bad
result.Map(async v => await ProcessAsync(v));

// ✅ Good
await result.MapAsync(v => ProcessAsync(v));
```

## Testing

- Use FluentUnions.AwesomeAssertions for clear test assertions
- Test both success and failure paths
- Verify specific error types, not just failure
- Check CompositeError contents

```csharp
// ❌ Bad
Assert.False(result.IsSuccess);

// ✅ Good
result.Should().Fail()
    .WithErrorType<ValidationError>()
    .WithErrorMessage("Invalid email");
```

## API design

- Return Result<T> from public APIs
- Accept concrete types, return unions
- Document possible error types
- Provide TryXxx pattern alternatives

```csharp
public interface IUserService
{
    Result<User> GetUser(int id);
    Result<User> CreateUser(UserDto dto);
    Result DeleteUser(int id);
    
    // Optional TryXxx pattern
    bool TryGetUser(int id, out User? user);
}
```

## Common anti-patterns

### Throwing from Result methods

```csharp
// ❌ Bad
public Result<User> GetUser(int id)
{
    if (id <= 0)
        throw new ArgumentException(); // Don't throw!
    // ...
}

// ✅ Good
public Result<User> GetUser(int id)
{
    if (id <= 0)
        return new ValidationError("Invalid ID");
    // ...
}
```

### Ignoring Results

```csharp
// ❌ Bad
GetUser(id); // Result ignored

// ✅ Good
GetUser(id)
    .OnSuccess(user => Process(user))
    .OnFailure(error => Log(error));
```

### Nested Results

```csharp
// ❌ Bad
Result<Result<User>> nested;

// ✅ Good
Result<User> flat;
```

### Over-validating

```csharp
// ❌ Bad - validating everywhere
public Result<User> GetUser(int id)
{
    return ValidateId(id)
        .Bind(_ => LoadUser(id))
        .Bind(user => ValidateUser(user)) // Already validated in DB
        .Bind(user => ValidateAgain(user)); // Too much
}

// ✅ Good - validate at boundaries
public Result<User> GetUser(int id)
{
    return ValidateId(id)
        .Bind(_ => LoadUser(id));
}
```

## Migration tips

- Start with new code, migrate gradually
- Replace exceptions with Results at API boundaries first
- Use analyzers to find unsafe patterns
- Add tests before migrating critical paths

---

Previous: [Examples](examples.md) · Next: [Performance](performance.md) · Back to index: [Docs index](README.md)