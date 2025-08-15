# Error Types

FluentUnions provides a rich hierarchy of error types for explicit error handling. All errors inherit from the abstract `Error` base class and provide structured information about failures.

## In this section

- [Built-in errors](built-in-errors.md) - ValidationError, NotFoundError, and more
- [Composite error](composite-error.md) - Handling multiple errors
- [Custom errors](custom-errors.md) - Creating domain-specific error types
- [Metadata](metadata.md) - Adding context with ErrorWithMetadata

## Error hierarchy

```
Error (abstract base)
├── ValidationError        // Input validation failures
├── NotFoundError         // Resource not found
├── ConflictError         // Business rule conflicts
├── AuthenticationError   // Authentication failures
├── AuthorizationError    // Authorization failures
├── ErrorWithMetadata     // Error with additional context
└── CompositeError        // Multiple errors combined
```

## Quick examples

```csharp
// Built-in errors
var validation = new ValidationError("Email is required");
var notFound = new NotFoundError("User", "123");
var conflict = new ConflictError("Email already exists");

// With metadata
var withContext = new ErrorWithMetadata(
    new ValidationError("Invalid input"),
    new Dictionary<string, object>
    {
        ["field"] = "email",
        ["value"] = input,
        ["timestamp"] = DateTime.UtcNow
    }
);

// Multiple errors
var composite = new CompositeError(
    new ValidationError("Name required"),
    new ValidationError("Email invalid"),
    new ValidationError("Age out of range")
);
```

## Base Error class

All errors inherit from:

```csharp
public abstract class Error
{
    public string Message { get; }
    public string Code { get; }
    
    protected Error(string message, string? code = null)
    {
        Message = message;
        Code = code ?? GetDefaultCode();
    }
}
```

## When to use each error type

- **ValidationError**: Input validation, format errors, constraint violations
- **NotFoundError**: Missing resources, failed lookups, 404 scenarios
- **ConflictError**: Duplicate keys, concurrent updates, business rule violations
- **AuthenticationError**: Invalid credentials, expired tokens, login failures
- **AuthorizationError**: Insufficient permissions, access denied
- **CompositeError**: Multiple validation errors, batch processing failures
- **ErrorWithMetadata**: When you need to attach context to any error

## Rules

- Errors are immutable - create new instances for different contexts
- Use specific error types for clear intent
- Add metadata when context is important for debugging
- Prefer CompositeError over throwing multiple exceptions

---

Back to index: [Docs index](../README.md) · Next: [Built-in errors](built-in-errors.md)