# Source Generators

FluentUnions uses source generators internally to create overloads for tuple operations. These are compiled within the `FluentUnions` package and do not affect the compile time of the consumer project.

## What gets generated

### Map overloads (2-8 parameters)

The generator creates overloads for mapping multiple Results:

```csharp
// Generated code (simplified)
public static Result<TResult> Map<T1, T2, TResult>(
    Result<T1> result1,
    Result<T2> result2,
    Func<T1, T2, TResult> mapper)
{
    if (result1.IsFailure) return result1.Error;
    if (result2.IsFailure) return result2.Error;
    return mapper(result1.Value, result2.Value);
}

// Up to 8 parameters (for consistency with the generic Tuple type)
public static Result<TResult> Map<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(
    Result<T1> r1, Result<T2> r2, Result<T3> r3, Result<T4> r4,
    Result<T5> r5, Result<T6> r6, Result<T7> r7, Result<T8> r8,
    Func<T1, T2, T3, T4, T5, T6, T7, T8, TResult> mapper);
```

### Bind overloads (2-8 parameters)

```csharp
// Generated code (simplified)
public static Result<TResult> Bind<T1, T2, TResult>(
    Result<T1> result1,
    Result<T2> result2,
    Func<T1, T2, Result<TResult>> binder)
{
    if (result1.IsFailure) return result1.Error;
    if (result2.IsFailure) return result2.Error;
    return binder(result1.Value, result2.Value);
}
```

### BindAll overloads

```csharp
// Short-circuit version
public static Result<(T1, T2, T3)> BindAll<T1, T2, T3>(
    Result<T1> r1,
    Result<T2> r2,
    Result<T3> r3);

// Accumulate errors version
public static Result<(T1, T2, T3)> BindAllAppend<T1, T2, T3>(
    Result<T1> r1,
    Result<T2> r2,
    Result<T3> r3);
```

### Match overloads for tuples

```csharp
// Generated for Option
public static TResult Match<T1, T2, TResult>(
    Option<T1> option1,
    Option<T2> option2,
    Func<T1, T2, TResult> some,
    Func<TResult> none);

// Generated for Result
public static TResult Match<T1, T2, TResult>(
    Result<T1> result1,
    Result<T2> result2,
    Func<T1, T2, TResult> success,
    Func<Error, TResult> failure);
```

## Performance benefits

- **Zero runtime overhead**: All code generated at compile time
- **No reflection**: Direct method calls
- **Type safety**: Full IntelliSense and compile-time checking

## Internal use only

Generators are internal to FluentUnions:

```csharp
// You write
var result = Result.BindAll(r1, r2, r3)
    .Map((v1, v2, v3) => new Data(v1, v2, v3));

// Generator provides the BindAll overload
// No manual tuple handling needed
```

## Build-time impact

- Minimal increase in build time (~100ms)
- Generated code is cached
- Only regenerates on source changes
- Can view generated code in IDE

## Viewing generated code

### Visual Studio

1. Solution Explorer → Project → Dependencies → Analyzers
2. Expand FluentUnions.Generators
3. View generated files

### VS Code/Rider

Look in `obj/Debug/net9.0/generated/` folder

### Command line

```bash
# Generate and save to file
dotnet build /p:EmitCompilerGeneratedFiles=true
```

## Generator diagnostics

The generator reports issues during build:

```
FUG001: Cannot generate overload for more than 8 parameters
FUG002: Conflicting method signature already exists
```

## Customization

Not available - generators are internal implementation details.

## How it works

1. **Scan**: Find Result/Option types at compile time
2. **Generate**: Create overload methods for 2-8 parameters
3. **Emit**: Add generated code to compilation
4. **Compile**: Include generated code in assembly

## Example generated method

```csharp
// What you see in IDE (simplified)
[GeneratedCode("FluentUnions.Generators", "1.0.0")]
public static Result<(T1, T2, T3)> BindAll<T1, T2, T3>(
    Result<T1> result1,
    Result<T2> result2,
    Result<T3> result3)
{
    if (result1.IsFailure) return result1.Error;
    if (result2.IsFailure) return result2.Error;
    if (result3.IsFailure) return result3.Error;

    return (result1.Value, result2.Value, result3.Value);
}
```

## Invariants

The generator maintains these invariants:

```csharp
public const int MinArity = 2;
public const int MaxArity = 8;
public const string OptionTypeName = "Option`1";
public const string ResultTypeName = "Result`1";
public const string UnitResultTypeName = "Result";
```

---

Previous: [API reference](reference.md) · Next: [Analyzers](analyzers.md) · Back to index: [Docs index](README.md)

