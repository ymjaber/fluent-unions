# FluentUnions Analyzers

FluentUnions includes a comprehensive set of Roslyn analyzers that help catch common mistakes at compile-time, ensuring safer and more idiomatic use of Option and Result types.

## Overview

The analyzers provide real-time feedback in your IDE, catching potential runtime errors before they happen. They enforce best practices and guide you towards more functional, safer code patterns.

## Option Analyzers

### FU0001: Option.Value Access Without Check

Detects when `Option.Value` is accessed without first checking `IsSome`.

```csharp
// ❌ Warning FU0001
Option<int> option = GetOption();
int value = option.Value; // Unsafe access!

// ✅ Safe patterns
if (option.IsSome)
{
    int value = option.Value; // Safe here
}

// ✅ Using Match
var value = option.Match(
    some: v => v,
    none: () => 0
);
```

### FU0002: Prefer Option.None Over Option.Some(null)

Warns when creating `Option.Some` with a null value.

```csharp
// ❌ Warning FU0002
Option<string> bad = Option.Some(null);

// ✅ Correct approach
Option<string> good = Option<string>.None;
// Or use Option.From for nullable conversion
Option<string> better = Option.From(nullableString);
```

**Code Fix Available**: Automatically converts to `Option<T>.None`.

### FU0003: Option Compared to Null

Detects incorrect null comparisons with Option types.

```csharp
// ❌ Warning FU0003
Option<int> option = GetOption();
if (option == null) { } // Option is a struct, never null!

// ✅ Correct approach
if (option.IsNone) { }
if (option.IsSome) { }
```

**Code Fix Available**: Converts to appropriate `IsNone`/`IsSome` check.

### FU0004: Prefer Match Over If/Else

Suggests using `Match` method instead of if/else patterns for Options.

```csharp
// ⚠️ Info FU0004
if (option.IsSome)
{
    Console.WriteLine(option.Value);
}
else
{
    Console.WriteLine("No value");
}

// ✅ Preferred pattern
option.Match(
    some: value => Console.WriteLine(value),
    none: () => Console.WriteLine("No value")
);
```

### FU0005 & FU0006: Missing Option Case Handlers

Ensures all Option cases are handled in switch expressions.

```csharp
// ❌ Warning FU0005/FU0006
var result = option switch
{
    { IsSome: true } => "Has value"
    // Missing None case!
};

// ✅ Complete pattern
var result = option switch
{
    { IsSome: true } => "Has value",
    { IsNone: true } => "No value"
};
```

### FU0007: FilterBuilder Direct Access

Prevents direct access to `FilterBuilder` properties (internal optimization detail).

```csharp
// ❌ Error FU0007
var builder = new FilterBuilder<int>();
var value = builder._value; // Internal implementation!

// ✅ Use Option methods instead
var option = Option.Some(42).Filter(x => x > 0);
```

### FU0008: Option.None Assignment Misuse

Warns against assigning `Option.None` to non-generic Option variables.

```csharp
// ❌ Warning FU0008
var none = Option.None; // Type is Option, not Option<T>

// ✅ Correct usage
Option<int> none = Option.None; // Type inference
Option<string> empty = Option<string>.None; // Explicit
```

**Code Fix Available**: Converts to `Option<object>`.

## Result Analyzers

### FU0101: Result.Value Access Without Check

Detects when `Result.Value` is accessed without checking `IsSuccess`.

```csharp
// ❌ Warning FU0101
Result<int> result = GetResult();
int value = result.Value; // Unsafe access!

// ✅ Safe patterns
if (result.IsSuccess)
{
    int value = result.Value; // Safe here
}

// ✅ After ThrowIfFailure
result.ThrowIfFailure();
int safeValue = result.Value; // Safe after throw

// ✅ Using Match
var value = result.Match(
    success: v => v,
    failure: error => 0
);
```

### FU0102: Result.Error Access Without Check

Detects when `Result.Error` is accessed without checking `IsFailure`.

```csharp
// ❌ Warning FU0102
Result<int> result = GetResult();
Error error = result.Error; // Unsafe access!

// ✅ Safe patterns
if (result.IsFailure)
{
    Error error = result.Error; // Safe here
}

// ✅ Or check negated success
if (!result.IsSuccess)
{
    Error error = result.Error; // Safe here
}
```

### FU0103: Prefer Match Over If/Else for Result

Suggests using `Match` method for Result handling.

```csharp
// ⚠️ Info FU0103
if (result.IsSuccess)
{
    ProcessValue(result.Value);
}
else
{
    HandleError(result.Error);
}

// ✅ Preferred pattern
result.Match(
    success: value => ProcessValue(value),
    failure: error => HandleError(error)
);
```

### FU0104 & FU0105: Missing Result Case Handlers

Ensures all Result cases are handled in switch expressions.

```csharp
// ❌ Warning FU0104/FU0105
var response = result switch
{
    { IsSuccess: true } => "Success"
    // Missing Failure case!
};

// ✅ Complete pattern
var response = result switch
{
    { IsSuccess: true, Value: var value } => $"Success: {value}",
    { IsFailure: true, Error: var error } => $"Failed: {error.Message}"
};
```

### FU0106: EnsureBuilder Direct Access

Prevents direct access to `EnsureBuilder` properties.

```csharp
// ❌ Error FU0106
var builder = new EnsureBuilder<int>();
var value = builder._value; // Internal implementation!

// ✅ Use Result methods instead
var result = Result.Success(42).Ensure(x => x > 0, new Error("Must be positive"));
```

## Configuring Analyzers

### In .editorconfig

Configure analyzer severity levels:

```ini
# Set all FluentUnions analyzers to warning
dotnet_analyzer_diagnostic.category-FluentUnions.severity = warning

# Configure individual analyzers
dotnet_diagnostic.FU0001.severity = error      # Treat as error
dotnet_diagnostic.FU0004.severity = suggestion # Less intrusive
dotnet_diagnostic.FU0008.severity = none       # Disable
```

### Suppressing Warnings

For specific cases where you need to suppress a warning:

```csharp
// Suppress for next line
#pragma warning disable FU0001
var value = option.Value; // I know this is safe here
#pragma warning restore FU0001

// Suppress with justification
[SuppressMessage("FluentUnions", "FU0101", Justification = "Value is guaranteed by previous logic")]
public int GetGuaranteedValue(Result<int> result)
{
    // Complex logic that ensures success...
    return result.Value;
}
```

### Global Suppressions

In a `GlobalSuppressions.cs` file:

```csharp
using System.Diagnostics.CodeAnalysis;

[assembly: SuppressMessage("FluentUnions", "FU0004", Justification = "Prefer if/else in this project")]
```

## Analyzer Patterns

### Control Flow Analysis

The analyzers understand control flow to reduce false positives:

```csharp
Option<int> option = GetOption();

// Analyzer understands these patterns:

// Early return
if (option.IsNone) return;
var value1 = option.Value; // Safe - None case already returned

// Exception throwing
if (option.IsNone) throw new InvalidOperationException();
var value2 = option.Value; // Safe - None case throws

// Logical AND
if (option.IsSome && option.Value > 0)
{
    // Both conditions must be true
}

// Conditional operator
var message = option.IsSome ? option.Value.ToString() : "None";
```

### Safe Method Patterns

The analyzers recognize safe method patterns:

```csharp
// Inside Match callbacks
option.Match(
    some: value => value * 2,  // 'value' is safe here
    none: () => 0
);

// After validation methods
result.ThrowIfFailure();
var value = result.Value; // Safe after ThrowIfFailure

// In validated contexts
if (result.IsSuccess)
{
    // Inside this block, Value access is safe
    ProcessValue(result.Value);
    
    // Even in nested calls
    list.ForEach(item => Console.WriteLine(result.Value));
}
```

## Writing Analyzer-Friendly Code

### Use Explicit Patterns

```csharp
// ✅ Clear intent, analyzer-friendly
var message = user.Match(
    some: u => $"Welcome, {u.Name}",
    none: () => "Please log in"
);

// ❌ Complex control flow, harder to analyze
string message;
if (user.IsSome)
{
    var u = user.Value;
    if (u.IsActive)
        message = $"Welcome, {u.Name}";
    else
        message = "Account inactive";
}
else
{
    message = "Please log in";
}
```

### Leverage Type System

```csharp
// ✅ Return Result to make errors explicit
public Result<User> GetUser(int id)
{
    var user = database.FindById(id);
    return user != null
        ? Result.Success(user)
        : Result.Failure<User>(new NotFoundError($"User {id} not found"));
}

// ❌ Null return loses information
public User? GetUser(int id)
{
    return database.FindById(id);
}
```

### Consistent Error Handling

```csharp
// ✅ Consistent pattern throughout codebase
public Result<Order> ProcessOrder(OrderRequest request)
{
    return ValidateRequest(request)
        .Bind(CreateOrder)
        .Bind(ChargePayment)
        .Bind(SendConfirmation);
}

// Each step returns Result<T>
private Result<Order> ValidateRequest(OrderRequest request) { }
private Result<Order> CreateOrder(OrderRequest request) { }
private Result<Order> ChargePayment(Order order) { }
private Result<Order> SendConfirmation(Order order) { }
```

## Troubleshooting

### Analyzer Not Working

1. **Restart IDE**: Sometimes IDEs need a restart to pick up analyzer changes
2. **Clean and Rebuild**: Clear obj/bin folders and rebuild
3. **Check .editorconfig**: Ensure analyzers aren't disabled
4. **Verify Package**: Ensure FluentUnions package is properly installed

### Too Many Warnings

If you're migrating existing code:

1. **Gradual Adoption**: Suppress warnings initially, fix incrementally
2. **Configure Severity**: Set to `suggestion` instead of `warning`
3. **Focus on Critical**: Prioritize FU0001, FU0101 (unsafe access)

### False Positives

If analyzer reports incorrect warnings:

1. **Check Version**: Ensure you have the latest FluentUnions version
2. **Simplify Code**: Complex control flow might confuse analysis
3. **Report Issue**: File a GitHub issue with a minimal reproduction

## Next Steps

- See [Source Generators](./source-generators.md) for performance optimizations
- Explore [API Reference](../api/option-api.md) for all available methods
- Check [Best Practices](./performance.md) for optimal usage