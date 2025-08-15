# Code Fixes

FluentUnions provides automatic code fixes for analyzer warnings. These are available in IDEs that support Roslyn code fixes.

## Available code fixes

### Option code fixes

#### Fix unsafe Value access (FU0001)

```csharp
// Before
var value = option.Value;

// After (Fix 1: Add if check)
if (option.IsSome)
{
    var value = option.Value;
}

// After (Fix 2: Use Match)
var value = option.Match(
    some: v => v,
    none: () => default
);
```

#### Fix null comparison (FU0002)

```csharp
// Before
if (option == null)

// After
if (option.IsNone)
```

#### Fix nullable type (FU0006)

```csharp
// Before
Option<string?> option;

// After
Option<string> option;
```

#### Fix negative form (FU0008)

```csharp
// Before
if (!option.IsNone)

// After
if (option.IsSome)
```

### Result code fixes

#### Fix unsafe Value access (FU0101)

```csharp
// Before
var value = result.Value;

// After (Fix 1: Add if check)
if (result.IsSuccess)
{
    var value = result.Value;
}

// After (Fix 2: Use Match)
var value = result.Match(
    success: v => v,
    failure: _ => default
);
```

#### Fix unsafe Error access (FU0103)

```csharp
// Before
var error = result.Error;

// After
if (result.IsFailure)
{
    var error = result.Error;
}
```

#### Fix negative form (FU0106)

```csharp
// Before
if (!result.IsFailure)

// After
if (result.IsSuccess)
```

## IDE integration

### Visual Studio

1. Hover over squiggly line
2. Click lightbulb or press `Ctrl+.`
3. Select fix from menu

### VS Code

1. Hover over warning
2. Click "Quick Fix" or press `Ctrl+.`
3. Choose fix option

### Rider

1. Place cursor on warning
2. Press `Alt+Enter`
3. Select fix

### Command line

```bash
# Apply fixes during build
dotnet build --fix

# Apply specific fix
dotnet format analyzers --diagnostics FU0001
```

## Bulk fixes

Apply fixes to entire solution:

```bash
# All FluentUnions fixes
dotnet format analyzers --diagnostics FU0001,FU0002,FU0101

# Style fixes only
dotnet format analyzers --diagnostics FU0008,FU0106
```

## Custom fix preferences

Configure preferred fixes in `.editorconfig`:

```ini
# Prefer Match over if checks
[*.cs]
fluentunions_prefer_match = true

# Prefer positive forms
fluentunions_prefer_positive = true
```

## Fix scenarios

### Chained access

```csharp
// Before
var name = GetOption().Value.Name;

// After (with safety)
var name = GetOption()
    .Map(v => v.Name)
    .GetValueOrDefault("Unknown");
```

### Multiple checks

```csharp
// Before
if (r1.IsSuccess && r2.IsSuccess)
{
    Process(r1.Value, r2.Value);
}

// After (using BindAll)
Result.BindAll(r1, r2)
    .Match(
        success: (v1, v2) => Process(v1, v2),
        failure: error => HandleError(error)
    );
```

### Nested access

```csharp
// Before
if (option.IsSome)
{
    if (option.Value.Inner.IsSome)
    {
        Process(option.Value.Inner.Value);
    }
}

// After (flattened)
option
    .Bind(v => v.Inner)
    .OnSome(Process);
```

## Suppressing fixes

```csharp
// Suppress specific fix
// fluentunions:disable-fix FU0001

// Suppress all fixes for file
// fluentunions:disable-all-fixes
```

---

Previous: [Analyzers](analyzers.md) · Next: [Examples](examples.md) · Back to index: [Docs index](README.md)