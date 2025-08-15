# FluentUnions Guide

If you just want the package: NuGet `FluentUnions` and you're set. If you want to understand what you get and how to use it well, read on.

## Table of contents

- [Overview and install](#overview-and-install)
- [Core concepts: discriminated unions](#core-concepts-discriminated-unions)
- [Option type for null safety](#option-type-for-null-safety)
- [Result types for error handling](#result-types-for-error-handling)
- [Error types and hierarchy](#error-types-and-hierarchy)
- [Monadic operations (Map, Bind, Match)](#monadic-operations-map-bind-match)
- [Validation with Ensure](#validation-with-ensure)
- [Error accumulation strategies](#error-accumulation-strategies)
- [Static analyzers and code fixes](#static-analyzers-and-code-fixes)
- [Source generators (internal)](#source-generators-internal)
- [Performance and binary compatibility](#performance-and-binary-compatibility)
- [Testing with AwesomeAssertions](#testing-with-awesomeassertions)
- [Integration patterns](#integration-patterns)
- [Migration from other libraries](#migration-from-other-libraries)

---

## Overview and install

FluentUnions provides pragmatic discriminated unions for .NET:

- `Option<T>` for null safety (Some/None)
- `Result` and `Result<T>` for error handling (Success/Failure)
- Rich error types with metadata
- Source generators for performance
- Roslyn analyzers for compile-time safety

Install:

```bash
dotnet add package FluentUnions
```

Targets: app `net9.0` (generators/analyzers `netstandard2.0`).

Notes:

- All types are structs for zero-allocation success paths
- Full async/await support throughout
- AOT-friendly with no runtime code generation

---

## Core concepts: discriminated unions

- A discriminated union is a type that can be exactly one of several named cases
- You must handle all cases explicitly - no forgotten null checks or unhandled exceptions
- FluentUnions provides three main discriminated unions:
  - `Option<T>`: Some(T) | None
  - `Result`: Success | Failure(Error)
  - `Result<T>`: Success(T) | Failure(Error)

```csharp
// Option forces you to handle both Some and None
Option<string> name = GetName();
var display = name.Match(
    some: n => $"Hello, {n}",
    none: () => "Hello, stranger"
);

// Result forces you to handle both Success and Failure
Result<int> calc = Calculate();
var message = calc.Match(
    success: v => $"Result: {v}",
    failure: e => $"Error: {e.Message}"
);
```

Edge cases:

- Never use `Option<T?>` with nullable reference types
- Prefer `Result` over exceptions for expected failures
- Use exceptions only for programming errors

---

## Option type for null safety

- `Option<T>` replaces nullable references with explicit Some/None states
- Eliminates null reference exceptions at compile time
- Full suite of functional operations

Entry points:

```csharp
Option<string> some = Option.Some("value");
Option<string> none = Option<string>.None;
Option<string> maybe = nullable.AsOption(); // null → None
```

Operations:

```csharp
var result = option
    .Map(s => s.ToUpper())           // Transform value if Some
    .Bind(s => ParseInt(s))          // Chain operations that return Option
    .Filter(i => i > 0)              // Keep only if predicate matches
    .Match(                           // Handle both cases
        some: i => i.ToString(),
        none: () => "N/A"
    );
```

See: [Option documentation](option/README.md)

---

## Result types for error handling

- `Result<T>` represents operations that can fail with a value
- `Result` represents operations that can fail without a value (unit result)
- Makes errors explicit in the type system

Entry points:

```csharp
Result<int> success = Result.Success(42);
Result<int> failure = Result.Failure<int>(new ValidationError("Invalid"));
Result<int> implicit = 42; // Implicit conversion from T
Result<int> implicitError = new ValidationError("Invalid"); // From Error
```

Operations:

```csharp
var result = GetUser(id)
    .Map(u => u.Email)               // Transform success value
    .Bind(e => SendEmail(e))         // Chain operations that return Result
    .Ensure.NotEmpty()               // Add validations
    .Match(                          // Handle both cases
        success: _ => "Sent",
        failure: e => $"Failed: {e}"
    );
```

See: [Result documentation](result/README.md) and [Result<T> documentation](result-t/README.md)

---

## Error types and hierarchy

FluentUnions provides a rich error hierarchy:

```
Error (abstract base)
├── ValidationError        // Input validation failures
├── NotFoundError         // Resource not found
├── ConflictError         // Business rule conflicts
├── AuthenticationError   // Auth failures
├── AuthorizationError    // Authz failures
├── ErrorWithMetadata     // Error with additional context
└── CompositeError        // Multiple errors combined
```

Creating errors:

```csharp
var error = new ValidationError("Email required");
var notFound = new NotFoundError("User", "123");
var conflict = new ConflictError("Email already exists");

// With metadata
var withMeta = new ErrorWithMetadata(
    new ValidationError("Invalid"),
    new Dictionary<string, object> { ["field"] = "email" }
);

// Multiple errors
var composite = new CompositeError(error1, error2, error3);
```

See: [Error types documentation](errors/README.md)

---

## Monadic operations (Map, Bind, Match)

Three fundamental operations for composing unions:

### Map - Transform the success value

```csharp
Result<string> result = GetNumber()
    .Map(n => n.ToString());  // int → string

Option<int> option = GetString()
    .Map(s => s.Length);      // string → int
```

### Bind - Chain operations that return unions

```csharp
Result<Order> result = GetUserId()
    .Bind(id => GetUser(id))        // Returns Result<User>
    .Bind(user => GetOrder(user));  // Returns Result<Order>

Option<int> option = GetString()
    .Bind(s => ParseInt(s));        // Returns Option<int>
```

### Match - Handle all cases

```csharp
string message = result.Match(
    success: value => $"Got {value}",
    failure: error => $"Failed: {error}"
);

int length = option.Match(
    some: s => s.Length,
    none: () => 0
);
```

---

## Validation with Ensure

Built-in validation methods for common scenarios:

```csharp
// Single value validation
Result<string> validated = Result.For(email)
    .Ensure.NotEmpty()
    .Ensure.Matches(@"^[^@]+@[^@]+$")
    .Ensure.ShorterThan(255);

// Chained validations with custom messages
Result<int> age = Result.For(input)
    .Ensure.GreaterThanOrEqualTo(0, "Age cannot be negative")
    .Ensure.LessThan(150, "Invalid age");
```

Predefined validations:

- **String**: NotEmpty, NotWhiteSpace, Matches, ShorterThan, LongerThan
- **Numeric**: Positive, Negative, InRange, GreaterThan, LessThan
- **Collections**: NotEmpty, HasCount, HasMinCount, HasMaxCount
- **General**: NotNull, In, NotIn, Satisfies

See: [Validation reference](result-t/validation.md)

---

## Error accumulation strategies

Two strategies for handling multiple operations:

### Short-circuit (default)

Stops at first error:

```csharp
var result = Result.For(email)
    .Ensure.NotEmpty()          // If this fails...
    .Ensure.Matches(@"@")       // ...this never runs
    .Bind(e => CheckDomain(e)); // ...and neither does this
```

### Accumulate all errors

Collects all errors into CompositeError:

```csharp
// BindAll - combine multiple Results
var result = Result.BindAll(
    ValidateEmail(email),
    ValidatePassword(password),
    ValidateAge(age)
).Map((e, p, a) => new User(e, p, a));

// BindAllAppend - accumulate errors
var result = Result.BindAllAppend(
    ValidateEmail(email),      // Returns ValidationError
    ValidatePassword(password), // Returns ValidationError
    ValidateAge(age)            // Returns ValidationError
); // Returns CompositeError with all failures

// EnsureAll - validate all conditions
var result = Result.For(user)
    .EnsureAll(
        u => u.Email.Contains("@"),
        u => u.Age >= 18,
        u => u.Password.Length >= 8
    );
```

---

## Static analyzers and code fixes

FluentUnions includes Roslyn analyzers that prevent common mistakes:

### Option analyzers (FU0001-FU0008)

```csharp
// FU0001: Unsafe Value access
Option<int> opt = GetOption();
var value = opt.Value; // ⚠️ Warning

// FU0002: Null comparison
if (option == null) // ⚠️ Use IsNone instead

// FU0008: Prefer positive form
if (!option.IsNone) // ⚠️ Use IsSome instead
```

### Result analyzers (FU0101-FU0106)

```csharp
// FU0101: Unsafe Value access
Result<string> res = GetResult();
var value = res.Value; // ⚠️ Warning

// FU0103: Unsafe Error access
var error = res.Error; // ⚠️ Check IsFailure first

// FU0106: Prefer positive form
if (!result.IsFailure) // ⚠️ Use IsSuccess instead
```

The analyzers understand:

- Control flow (if/else, switch, ternary)
- Early returns (return, throw, yield break)
- Assertion libraries (xUnit, NUnit, AwesomeAssertions)
- Negated conditions (!IsSome, !IsSuccess)

See: [Analyzers documentation](analyzers.md)

---

## Source generators (internal)

- Generators run at compile time to create overloads for tuple operations
- Used internally for Map, Bind, and other operations up to 8 parameters
- Not exposed to consumer code - internal optimization only
- Enables efficient tuple operations without manual overloads

Example generated code (simplified):

```csharp
// Generator creates Map overloads for 2-8 parameters
public static Result<(T1, T2)> Map<T1, T2>(
    this Result<T1> r1,
    Result<T2> r2,
    Func<T1, T2, TResult> mapper);
```

---

## Performance and binary compatibility

### Zero allocations

- All union types are structs
- Success path allocates nothing

### Binary compatibility

Critical for performance - allows zero-cost conversions:

```csharp
// Option<T> ↔ FilterBuilder<T> (same memory layout)
FilterBuilder<int> filter = Option.Some(5).Filter(x => x > 0);
Option<int> option = filter; // Zero cost

// Result<T> ↔ EnsureBuilder<T> (same memory layout)
EnsureBuilder<string> ensure = Result.For("test").Ensure;
Result<string> result = ensure.NotEmpty(); // Zero cost
```

### Benchmarks

```
| Method         | Mean      | Allocated |
|--------------- |----------:|----------:|
| Option_Some    | 0.2034 ns | 0 B       |
| Option_Map     | 0.8921 ns | 0 B       |
| Result_Success | 0.2156 ns | 0 B       |
| Result_Bind    | 1.2340 ns | 0 B       |
```

---

## Testing with AwesomeAssertions

FluentUnions.AwesomeAssertions provides fluent test assertions:

```csharp
// Option assertions
option.Should().BeSome();
option.Should().BeSomeWithValue(42);
none.Should().BeNone();

// Result assertions
result.Should().Succeed();
result.Should().SucceedWithValue("expected");
failure.Should().Fail()
    .WithErrorType<ValidationError>()
    .WithErrorMessage("Invalid");

// CompositeError assertions
composite.Should().Fail()
    .WithCompositeErrorCount(3)
    .WithCompositeErrorContaining<ValidationError>();
```

See: [Testing documentation](testing.md)

---

## Integration patterns

### ASP.NET Core

```csharp
[ApiController]
public class UserController : ControllerBase
{
    [HttpGet("{id}")]
    public IActionResult Get(int id)
    {
        return userService.GetUser(id).Match<IActionResult>(
            success: user => Ok(user),
            failure: error => error switch
            {
                NotFoundError => NotFound(error.Message),
                ValidationError => BadRequest(error.Message),
                _ => StatusCode(500, error.Message)
            }
        );
    }
}
```

### Entity Framework

```csharp
public async Task<Result<User>> GetUserAsync(int id)
{
    var user = await context.Users
        .FirstOrDefaultAsync(u => u.Id == id);
    
    return user?.AsResult() 
        ?? new NotFoundError($"User {id} not found");
}
```

### MediatR

```csharp
public record GetUserQuery(int Id) : IRequest<Result<UserDto>>;

public class GetUserHandler : IRequestHandler<GetUserQuery, Result<UserDto>>
{
    public async Task<Result<UserDto>> Handle(
        GetUserQuery request,
        CancellationToken cancellationToken)
    {
        return await repository.GetUserAsync(request.Id)
            .Map(user => user.ToDto());
    }
}
```

---

## Migration from other libraries

### From LanguageExt

```csharp
// LanguageExt
Either<Error, int> either = Right(42);
var result = either.Match(
    Right: v => v * 2,
    Left: e => 0
);

// FluentUnions
Result<int> result = 42;
var value = result.Match(
    success: v => v * 2,
    failure: e => 0
);
```

### From CSharpFunctionalExtensions

```csharp
// CSharpFunctionalExtensions
Result<int> result = Result.Success(42);
result.OnSuccess(v => Console.WriteLine(v));

// FluentUnions
Result<int> result = 42;
result.OnSuccess(v => Console.WriteLine(v));
```

### From FluentResults

```csharp
// FluentResults
var result = Results.Ok<int>(42)
    .WithReason(new Success("Done"));

// FluentUnions
Result<int> result = 42;
// Metadata via ErrorWithMetadata if needed
```

---

Previous: [README](README.md) · Next: [Option Type](option/README.md) · Index: [Docs index](README.md)