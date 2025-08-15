# Built-in Error Types

## ValidationError

Input validation failures, format errors, constraint violations.

```csharp
// Simple validation error
var error = new ValidationError("Email is required");

// With custom code
var error = new ValidationError("Invalid format", "FORMAT_ERROR");

// Common usage
public Result<Email> CreateEmail(string input)
{
    if (string.IsNullOrWhiteSpace(input))
        return new ValidationError("Email cannot be empty");
    
    if (!input.Contains("@"))
        return new ValidationError("Invalid email format");
    
    return new Email(input);
}
```

## NotFoundError

Resource not found, failed lookups, missing entities.

```csharp
// Simple not found
var error = new NotFoundError("User not found");

// With resource type and ID
var error = new NotFoundError("User", "123");
// Message: "User with ID '123' not found"

// With custom message
var error = new NotFoundError("No active users in region");

// Common usage
public Result<User> GetUser(int id)
{
    var user = database.FindUser(id);
    if (user == null)
        return new NotFoundError("User", id.ToString());
    
    return user;
}
```

## ConflictError

Business rule violations, duplicate keys, concurrent update conflicts.

```csharp
// Simple conflict
var error = new ConflictError("Email already exists");

// With custom code
var error = new ConflictError("Resource locked", "RESOURCE_LOCKED");

// Common usage
public Result<User> RegisterUser(string email)
{
    if (database.EmailExists(email))
        return new ConflictError($"Email '{email}' is already registered");
    
    // Create user...
}
```

## AuthenticationError

Invalid credentials, expired tokens, authentication failures.

```csharp
// Simple auth error
var error = new AuthenticationError("Invalid credentials");

// With custom code
var error = new AuthenticationError("Token expired", "TOKEN_EXPIRED");

// Common usage
public Result<User> Authenticate(string username, string password)
{
    var user = database.FindByUsername(username);
    if (user == null || !user.VerifyPassword(password))
        return new AuthenticationError("Invalid username or password");
    
    if (user.IsLocked)
        return new AuthenticationError("Account is locked");
    
    return user;
}
```

## AuthorizationError

Insufficient permissions, access denied, role violations.

```csharp
// Simple authorization error
var error = new AuthorizationError("Access denied");

// With custom code
var error = new AuthorizationError("Insufficient permissions", "FORBIDDEN");

// Common usage
public Result<Resource> AccessResource(User user, Resource resource)
{
    if (!user.HasPermission(resource.RequiredPermission))
        return new AuthorizationError($"Requires {resource.RequiredPermission} permission");
    
    if (resource.OwnerId != user.Id && !user.IsAdmin)
        return new AuthorizationError("Can only access own resources");
    
    return resource;
}
```

## Error codes

Each error type has a default code:

```csharp
new ValidationError("msg").Code     // "VALIDATION_ERROR"
new NotFoundError("msg").Code       // "NOT_FOUND"
new ConflictError("msg").Code       // "CONFLICT"
new AuthenticationError("msg").Code // "AUTHENTICATION_ERROR"
new AuthorizationError("msg").Code  // "AUTHORIZATION_ERROR"
```

Custom codes:

```csharp
new ValidationError("msg", "EMAIL_INVALID")
new NotFoundError("msg", "USER_404")
new ConflictError("msg", "DUPLICATE_KEY")
```

## Error equality

Errors compare by type, message, and code:

```csharp
var e1 = new ValidationError("Required");
var e2 = new ValidationError("Required");
e1 == e2 // true

var e3 = new ValidationError("Required", "CUSTOM");
var e4 = new ValidationError("Required", "OTHER");
e3 == e4 // false (different codes)

var e5 = new ValidationError("Message");
var e6 = new NotFoundError("Message");
e5 == e6 // false (different types)
```

## Pattern matching on errors

```csharp
public IActionResult HandleError(Error error)
{
    return error switch
    {
        ValidationError v => BadRequest(new { error = v.Message }),
        NotFoundError n => NotFound(new { error = n.Message }),
        ConflictError c => Conflict(new { error = c.Message }),
        AuthenticationError => Unauthorized(),
        AuthorizationError => Forbid(),
        _ => StatusCode(500, new { error = "Internal server error" })
    };
}
```

## Combining with domain context

```csharp
public class OrderError : Error
{
    public string OrderId { get; }
    
    public OrderError(string orderId, string message, string? code = null)
        : base(message, code ?? "ORDER_ERROR")
    {
        OrderId = orderId;
    }
}

public class InsufficientStockError : OrderError
{
    public string ProductId { get; }
    public int Requested { get; }
    public int Available { get; }
    
    public InsufficientStockError(
        string orderId,
        string productId,
        int requested,
        int available)
        : base(
            orderId,
            $"Insufficient stock for product {productId}: requested {requested}, available {available}",
            "INSUFFICIENT_STOCK")
    {
        ProductId = productId;
        Requested = requested;
        Available = available;
    }
}
```

---

Previous: [Error types overview](README.md) · Next: [Composite error](composite-error.md) · Back to index: [Docs index](../README.md)