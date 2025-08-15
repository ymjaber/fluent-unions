# Introduction to FluentUnions

FluentUnions is a modern C# library that brings functional programming concepts to .NET through discriminated unions, specifically `Option<T>` and `Result<T>` types. It provides a comprehensive solution for handling optional values and error states without relying on null references or exceptions.

## Why FluentUnions?

### The Problem with Nulls

In traditional C# programming, null references are a common source of runtime errors. Consider this typical code:

```csharp
// Traditional approach - prone to NullReferenceException
User? user = GetUserById(id);
string name = user.Name; // 💥 Potential NullReferenceException!
```

Even with nullable reference types, it's easy to forget null checks or handle them inconsistently.

### The Problem with Exceptions

Exceptions for control flow are expensive and make error handling implicit:

```csharp
// Traditional approach - exceptions for control flow
try 
{
    var user = GetUserById(id); // Throws if not found
    ProcessUser(user);
}
catch (UserNotFoundException ex)
{
    // Handle missing user
}
catch (DatabaseException ex) 
{
    // Handle database errors
}
```

This approach has several issues:
- Performance overhead of throwing exceptions
- Implicit error handling - callers might not know what exceptions to expect
- Stack unwinding makes debugging harder
- Difficult to compose operations

## The FluentUnions Solution

FluentUnions provides explicit, type-safe alternatives:

### Option<T> for Optional Values

```csharp
Option<User> userOption = GetUserById(id);

// Explicit handling - compiler enforces safety
string message = userOption.Match(
    some: user => $"Hello, {user.Name}!",
    none: () => "User not found"
);

// Or chain operations safely
var greeting = userOption
    .Map(user => user.Name)
    .Map(name => $"Hello, {name}!")
    .GetOr("User not found");
```

### Result<T> for Success/Failure States

```csharp
Result<User> result = GetUserById(id);

// Explicit error handling
var response = result.Match(
    success: user => Ok(user),
    failure: error => error switch
    {
        NotFoundError => NotFound("User not found"),
        ValidationError ve => BadRequest(ve.Message),
        _ => StatusCode(500, "Internal server error")
    }
);

// Or chain operations with automatic error propagation
var result = GetUserById(id)
    .Ensure(user => user.IsActive, new AuthorizationError("User is not active"))
    .Map(user => new UserDto(user))
    .MapError(error => new ApiError(error));
```

## Key Benefits

### 1. **Compile-Time Safety**
The compiler ensures you handle all cases. You can't accidentally ignore an error or null value.

### 2. **Explicit Error Handling**
Errors are part of the method signature, making them discoverable and forcing conscious decisions about error handling.

### 3. **Composability**
Operations can be chained together with automatic error propagation, leading to cleaner, more maintainable code.

### 4. **Performance**
No exception overhead. FluentUnions uses struct-based types with zero allocations for common operations.

### 5. **Rich Ecosystem**
- **Source Generators**: Eliminate boilerplate with compile-time code generation
- **Analyzers**: Catch common mistakes at compile-time
- **Predefined Validators**: Common validation patterns out of the box
- **Integration Libraries**: Seamless integration with ASP.NET Core, testing frameworks, etc.

## When to Use FluentUnions

FluentUnions is ideal for:
- **API Development**: Explicit error handling for robust APIs
- **Domain Modeling**: Representing optional values and operation results
- **Data Processing**: Chaining operations with automatic error propagation
- **Validation Pipelines**: Building complex validation logic
- **Replacing Null Checks**: Anywhere you currently check for null
- **Replacing Exceptions**: For expected errors and control flow

## Design Philosophy

FluentUnions follows these principles:

1. **Explicit over Implicit**: Make the possibility of absence or failure visible in the type system
2. **Composition over Inheritance**: Small, composable operations that work together
3. **Performance Matters**: Zero-allocation operations where possible, struct-based types
4. **Developer Experience**: Rich IntelliSense, helpful analyzers, clear error messages
5. **Functional-First**: Embrace functional programming patterns while remaining idiomatic C#

## Next Steps

Ready to get started? Head to the [Installation Guide](./installation.md) to add FluentUnions to your project, or jump straight to the [Quick Start](./quick-start.md) to see FluentUnions in action!