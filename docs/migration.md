# Migration Guide

Migrating from other Result/Option libraries to FluentUnions.

## From LanguageExt

### Option type

```csharp
// LanguageExt
Option<int> opt = Some(42);
Option<int> none = None;
var value = opt.Match(
    Some: v => v * 2,
    None: () => 0
);

// FluentUnions
Option<int> opt = Option.Some(42);
Option<int> none = Option<int>.None;
var value = opt.Match(
    some: v => v * 2,
    none: () => 0
);
```

### Either type

```csharp
// LanguageExt
Either<Error, int> either = Right(42);
var result = either.Match(
    Right: v => v.ToString(),
    Left: e => e.Message
);

// FluentUnions
Result<int> result = 42;
var value = result.Match(
    success: v => v.ToString(),
    failure: e => e.Message
);
```

### Try type

```csharp
// LanguageExt
Try<int> tryValue = () => int.Parse("42");
var result = tryValue.Match(
    Succ: v => v,
    Fail: ex => 0
);

// FluentUnions
Result<int> Parse(string s) =>
    int.TryParse(s, out var i) 
        ? i 
        : new ValidationError("Invalid number");
var result = Parse("42").GetValueOrDefault(0);
```

## From CSharpFunctionalExtensions

### Result type

```csharp
// CSharpFunctionalExtensions
Result<int> result = Result.Success(42);
Result<int> failure = Result.Failure<int>("Error");
result.OnSuccess(v => Console.WriteLine(v));
result.OnFailure(e => Console.WriteLine(e));

// FluentUnions
Result<int> result = 42;
Result<int> failure = new ValidationError("Error");
result.OnSuccess(v => Console.WriteLine(v));
result.OnFailure(e => Console.WriteLine(e.Message));
```

### Maybe type

```csharp
// CSharpFunctionalExtensions
Maybe<string> maybe = Maybe<string>.From(value);
maybe.HasValue
maybe.Value

// FluentUnions
Option<string> option = value.AsOption();
option.IsSome
option.Value
```

### Ensure methods

```csharp
// CSharpFunctionalExtensions
Result<string> result = Result.Success("test")
    .Ensure(s => s.Length > 0, "Too short");

// FluentUnions
Result<string> result = Result.For("test")
    .Ensure(s => s.Length > 0, "Too short");
// Or use built-in
Result<string> result = Result.For("test")
    .Ensure.NotEmpty();
```

## From FluentResults

### Basic Result

```csharp
// FluentResults
var result = Results.Ok<int>(42);
var failure = Results.Fail<int>("Error");
if (result.IsSuccess) { }
if (result.IsFailed) { }

// FluentUnions
Result<int> result = 42;
Result<int> failure = new ValidationError("Error");
if (result.IsSuccess) { }
if (result.IsFailure) { }
```

### Multiple errors

```csharp
// FluentResults
var result = Results.Fail<int>()
    .WithError("Error 1")
    .WithError("Error 2");

// FluentUnions
var result = Result.Failure<int>(
    new CompositeError(
        new ValidationError("Error 1"),
        new ValidationError("Error 2")
    )
);
// Or use BindAllAppend for accumulation
```

### Metadata

```csharp
// FluentResults
var result = Results.Fail("Error")
    .WithMetadata("key", "value");

// FluentUnions
var result = Result.Failure(
    new ErrorWithMetadata(
        new ValidationError("Error"),
        new Dictionary<string, object> { ["key"] = "value" }
    )
);
```

## From OneOf

```csharp
// OneOf
OneOf<Success, Error> result = new Success();
result.Match(
    success => "OK",
    error => "Failed"
);

// FluentUnions
Result result = Result.Success();
result.Match(
    success: () => "OK",
    failure: error => "Failed"
);
```

## From ErrorOr

```csharp
// ErrorOr
ErrorOr<int> result = 42;
ErrorOr<int> error = Error.Validation();
result.Value
result.Errors

// FluentUnions
Result<int> result = 42;
Result<int> error = new ValidationError("Invalid");
result.Value // When IsSuccess
result.Error // When IsFailure
```

## Common patterns migration

### Repository pattern

```csharp
// Before (exceptions)
public User GetUser(int id)
{
    var user = db.Find(id);
    if (user == null)
        throw new NotFoundException();
    return user;
}

// After (FluentUnions)
public Result<User> GetUser(int id)
{
    var user = db.Find(id);
    return user != null
        ? user
        : new NotFoundError("User", id.ToString());
}
```

### Validation pattern

```csharp
// Before (throwing)
public void Validate(string email)
{
    if (string.IsNullOrEmpty(email))
        throw new ArgumentException("Email required");
    if (!email.Contains("@"))
        throw new ArgumentException("Invalid email");
}

// After (FluentUnions)
public Result Validate(string email)
{
    return Result.For(email)
        .Ensure.NotEmpty("Email required")
        .Ensure.Contains("@", "Invalid email");
}
```

### Async operations

```csharp
// Before (try-catch)
public async Task<User?> GetUserAsync(int id)
{
    try
    {
        return await api.GetUserAsync(id);
    }
    catch (HttpRequestException)
    {
        return null;
    }
}

// After (FluentUnions)
public async Task<Result<User>> GetUserAsync(int id)
{
    try
    {
        var user = await api.GetUserAsync(id);
        return user ?? new NotFoundError("User", id.ToString());
    }
    catch (HttpRequestException ex)
    {
        return new NetworkError(ex.Message);
    }
}
```

## Migration strategy

1. **Start with new code** - Use FluentUnions for new features
2. **Migrate boundaries** - Convert API/service boundaries first
3. **Gradual replacement** - Replace one module at a time
4. **Keep both temporarily** - Run old and new in parallel
5. **Add tests first** - Ensure behavior is preserved
6. **Use analyzers** - Enable all FluentUnions analyzers
7. **Remove old library** - Once fully migrated

## Compatibility layer

During migration, create adapters:

```csharp
// Adapter from LanguageExt to FluentUnions
public static Result<T> ToResult<T>(this Either<Error, T> either)
{
    return either.Match(
        Right: value => Result.Success(value),
        Left: error => Result.Failure<T>(new ValidationError(error.Message))
    );
}

// Adapter from FluentUnions to CSharpFunctionalExtensions
public static CSharpFunctionalExtensions.Result<T> ToCsharpResult<T>(
    this Result<T> result)
{
    return result.Match(
        success: v => CSharpFunctionalExtensions.Result.Success(v),
        failure: e => CSharpFunctionalExtensions.Result.Failure<T>(e.Message)
    );
}
```

---

Previous: [Performance](performance.md) · Next: [Extending](extending.md) · Back to index: [Docs index](README.md)