# Custom Error Types

## Creating custom errors

Inherit from `Error` base class:

```csharp
public class DomainError : Error
{
    public DomainError(string message, string? code = null)
        : base(message, code ?? "DOMAIN_ERROR")
    {
    }
}

public class BusinessRuleError : Error
{
    public string RuleName { get; }
    
    public BusinessRuleError(string ruleName, string message)
        : base(message, $"RULE_{ruleName.ToUpper()}")
    {
        RuleName = ruleName;
    }
}
```

## Domain-specific errors

```csharp
public class PaymentError : Error
{
    public decimal Amount { get; }
    public string Currency { get; }
    
    public PaymentError(decimal amount, string currency, string message)
        : base(message, "PAYMENT_ERROR")
    {
        Amount = amount;
        Currency = currency;
    }
}

public class InsufficientFundsError : PaymentError
{
    public decimal Available { get; }
    
    public InsufficientFundsError(decimal requested, decimal available, string currency)
        : base(
            requested,
            currency,
            $"Insufficient funds: requested {requested} {currency}, available {available} {currency}")
    {
        Available = available;
    }
}
```

## Hierarchical error types

```csharp
// Base domain error
public abstract class OrderError : Error
{
    public string OrderId { get; }
    
    protected OrderError(string orderId, string message, string code)
        : base(message, code)
    {
        OrderId = orderId;
    }
}

// Specific order errors
public class OrderNotFoundError : OrderError
{
    public OrderNotFoundError(string orderId)
        : base(orderId, $"Order {orderId} not found", "ORDER_NOT_FOUND")
    {
    }
}

public class OrderCancelledError : OrderError
{
    public DateTime CancelledAt { get; }
    
    public OrderCancelledError(string orderId, DateTime cancelledAt)
        : base(orderId, $"Order {orderId} was cancelled", "ORDER_CANCELLED")
    {
        CancelledAt = cancelledAt;
    }
}

public class OrderExpiredError : OrderError
{
    public DateTime ExpiryDate { get; }
    
    public OrderExpiredError(string orderId, DateTime expiryDate)
        : base(
            orderId,
            $"Order {orderId} expired on {expiryDate:yyyy-MM-dd}",
            "ORDER_EXPIRED")
    {
        ExpiryDate = expiryDate;
    }
}
```

## Technical errors

```csharp
public class NetworkError : Error
{
    public string Endpoint { get; }
    public int? StatusCode { get; }
    
    public NetworkError(string endpoint, int? statusCode = null, string? message = null)
        : base(
            message ?? $"Network error accessing {endpoint}",
            "NETWORK_ERROR")
    {
        Endpoint = endpoint;
        StatusCode = statusCode;
    }
}

public class TimeoutError : Error
{
    public TimeSpan Timeout { get; }
    
    public TimeoutError(TimeSpan timeout, string operation)
        : base(
            $"Operation '{operation}' timed out after {timeout.TotalSeconds}s",
            "TIMEOUT")
    {
        Timeout = timeout;
    }
}

public class DatabaseError : Error
{
    public string? Query { get; }
    
    public DatabaseError(string message, string? query = null)
        : base(message, "DATABASE_ERROR")
    {
        Query = query;
    }
}
```

## Errors with structured data

```csharp
public class ValidationFieldError : ValidationError
{
    public string FieldName { get; }
    public object? AttemptedValue { get; }
    public List<string> Violations { get; }
    
    public ValidationFieldError(
        string fieldName,
        object? attemptedValue,
        params string[] violations)
        : base(
            $"Field '{fieldName}' validation failed: {string.Join(", ", violations)}",
            $"FIELD_{fieldName.ToUpper()}_INVALID")
    {
        FieldName = fieldName;
        AttemptedValue = attemptedValue;
        Violations = violations.ToList();
    }
}

// Usage
public Result ValidateField(string fieldName, object value)
{
    var violations = new List<string>();
    
    if (value == null)
        violations.Add("Required");
    else if (value.ToString().Length < 3)
        violations.Add("Too short");
    
    return violations.Any()
        ? new ValidationFieldError(fieldName, value, violations.ToArray())
        : Result.Success();
}
```

## Serializable errors

```csharp
public class ApiError : Error
{
    public int HttpStatusCode { get; }
    public Dictionary<string, object> Details { get; }
    
    public ApiError(int statusCode, string message, string code)
        : base(message, code)
    {
        HttpStatusCode = statusCode;
        Details = new Dictionary<string, object>();
    }
    
    public ApiError WithDetail(string key, object value)
    {
        Details[key] = value;
        return this;
    }
    
    public object ToJson()
    {
        return new
        {
            error = new
            {
                code = Code,
                message = Message,
                statusCode = HttpStatusCode,
                details = Details
            }
        };
    }
}
```

## Error factory pattern

```csharp
public static class ErrorFactory
{
    public static Error InvalidInput(string field, object? value = null)
    {
        return new ValidationFieldError(field, value, "Invalid input");
    }
    
    public static Error ResourceNotFound(string resourceType, string id)
    {
        return new NotFoundError(resourceType, id);
    }
    
    public static Error Unauthorized(string reason)
    {
        return new AuthorizationError($"Unauthorized: {reason}");
    }
    
    public static Error BusinessRule(string rule, string details)
    {
        return new BusinessRuleError(rule, details);
    }
}

// Usage
public Result<User> GetUser(int id, User currentUser)
{
    if (!currentUser.IsAdmin)
        return ErrorFactory.Unauthorized("Admin access required");
    
    var user = repository.Find(id);
    if (user == null)
        return ErrorFactory.ResourceNotFound("User", id.ToString());
    
    return user;
}
```

## Pattern matching custom errors

```csharp
public string FormatError(Error error)
{
    return error switch
    {
        OrderNotFoundError e => $"Cannot find order {e.OrderId}",
        OrderCancelledError e => $"Order cancelled on {e.CancelledAt:g}",
        InsufficientFundsError e => $"Need {e.Amount - e.Available} more {e.Currency}",
        NetworkError e when e.StatusCode == 404 => "Resource not found",
        NetworkError e when e.StatusCode >= 500 => "Server error",
        TimeoutError e => $"Request timed out after {e.Timeout.TotalSeconds}s",
        ValidationFieldError e => $"{e.FieldName}: {string.Join(", ", e.Violations)}",
        _ => error.Message
    };
}
```

## Testing custom errors

```csharp
[Fact]
public void CustomError_Should_HaveCorrectProperties()
{
    var error = new InsufficientFundsError(100, 75, "USD");
    
    error.Amount.Should().Be(100);
    error.Available.Should().Be(75);
    error.Currency.Should().Be("USD");
    error.Code.Should().Be("PAYMENT_ERROR");
    error.Message.Should().Contain("Insufficient funds");
}

[Fact]
public void Result_Should_FailWithCustomError()
{
    Result<Payment> result = ProcessPayment(100);
    
    result.Should().Fail()
        .WithErrorType<InsufficientFundsError>()
        .Which.Available.Should().BeLessThan(100);
}
```

---

Previous: [Composite error](composite-error.md) · Next: [Metadata](metadata.md) · Back to index: [Docs index](../README.md)