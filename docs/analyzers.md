# Analyzers

FluentUnions includes Roslyn analyzers that catch common mistakes at compile time. These work in any IDE supporting Roslyn analyzers - Visual Studio, VS Code, Rider, Neovim, and more.

## Option analyzers (FU0001-FU0008)

### FU0001: Unsafe Value access

```csharp
// ⚠️ Warning
Option<int> option = GetOption();
var value = option.Value; // Accessing Value without checking IsSome

// ✅ Fixed
if (option.IsSome)
{
    var value = option.Value;
}
```

### FU0002: Option null comparison

```csharp
// ⚠️ Warning
if (option == null) // Options should not be compared to null

// ✅ Fixed
if (option.IsNone)
```

### FU0003: Unhandled Option

```csharp
// ⚠️ Warning
GetOption(); // Option not used

// ✅ Fixed
var result = GetOption().Match(
    some: v => Process(v),
    none: () => Default()
);
```

### FU0006: Nullable type in Option

```csharp
// ⚠️ Warning
Option<string?> option; // Nullable reference type in Option

// ✅ Fixed
Option<string> option;
```

### FU0007: Prefer Match over IsNone

```csharp
// ⚠️ Info
if (option.IsNone)
    return "none";
else
    return option.Value.ToString();

// ✅ Preferred
return option.Match(
    some: v => v.ToString(),
    none: () => "none"
);
```

### FU0008: Prefer positive form

```csharp
// ⚠️ Style
if (!option.IsNone) // Use IsSome instead

// ✅ Fixed
if (option.IsSome)
```

## Result analyzers (FU0101-FU0106)

### FU0101: Unsafe Value access

```csharp
// ⚠️ Warning
Result<string> result = GetResult();
var value = result.Value; // Accessing Value without checking IsSuccess

// ✅ Fixed
if (result.IsSuccess)
{
    var value = result.Value;
}
```

### FU0102: Unhandled Result

```csharp
// ⚠️ Warning
GetResult(); // Result not used

// ✅ Fixed
GetResult().Match(
    success: v => Process(v),
    failure: e => HandleError(e)
);
```

### FU0103: Unsafe Error access

```csharp
// ⚠️ Warning
Result<int> result = GetResult();
var error = result.Error; // Accessing Error without checking IsFailure

// ✅ Fixed
if (result.IsFailure)
{
    var error = result.Error;
}
```

### FU0105: Prefer Match over IsFailure

```csharp
// ⚠️ Info
if (result.IsFailure)
    return result.Error.Message;
else
    return result.Value.ToString();

// ✅ Preferred
return result.Match(
    success: v => v.ToString(),
    failure: e => e.Message
);
```

### FU0106: Prefer positive form

```csharp
// ⚠️ Style
if (!result.IsFailure) // Use IsSuccess instead

// ✅ Fixed
if (result.IsSuccess)
```

## Control flow understanding

The analyzers understand various control flow patterns:

### Early returns

```csharp
// No warning - analyzer understands early return
if (option.IsNone)
    return;

var value = option.Value; // Safe
```

### Negated conditions

```csharp
// No warning - analyzer understands negation
if (!option.IsSome)
    throw new Exception();

var value = option.Value; // Safe
```

### Assertion libraries

```csharp
// No warning - analyzer recognizes assertions
Assert.True(result.IsSuccess);
var value = result.Value; // Safe

// Also recognizes:
// - xUnit: Assert, Fact attributes
// - NUnit: Assert, Test attributes  
// - AwesomeAssertions: Should().Succeed()
```

### Side-effect methods

```csharp
// No warning for side-effect methods
result.OnSuccess(v => Console.WriteLine(v));
option.OnSome(v => Process(v));
```

## Configuration

Create `.editorconfig` to customize analyzer behavior:

```ini
# Treat all FluentUnions warnings as errors
[*.cs]
dotnet_diagnostic.FU0001.severity = error
dotnet_diagnostic.FU0101.severity = error

# Disable style suggestions
dotnet_diagnostic.FU0008.severity = none
dotnet_diagnostic.FU0106.severity = none

# Customize specific analyzers
dotnet_diagnostic.FU0003.severity = warning
```

## Suppressing warnings

```csharp
// Suppress for a line
#pragma warning disable FU0001
var value = option.Value; // I know what I'm doing
#pragma warning restore FU0001

// Suppress for a method
[SuppressMessage("FluentUnions", "FU0001")]
public void DangerousMethod()
{
    var value = option.Value;
}
```

## Common patterns detected

### Builder pattern misuse

```csharp
// ⚠️ Warning
var builder = Result.For(value).Ensure;
// EnsureBuilder not used

// ✅ Fixed
var result = Result.For(value)
    .Ensure.NotNull()
    .Ensure.NotEmpty();
```

### Mixed access patterns

```csharp
// ⚠️ Warning - inconsistent access
if (result.IsSuccess)
    Process(result.Value);
else
    Process(result.Value); // Bug!

// ✅ Fixed
if (result.IsSuccess)
    Process(result.Value);
else
    HandleError(result.Error);
```

## Performance

- Analyzers run at compile time only
- No runtime overhead
- Minimal impact on build times
- Can be disabled for release builds if needed

---

Previous: [Code fixes](code-fixes.md) · Next: [Examples](examples.md) · Back to index: [Docs index](README.md)