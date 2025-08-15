# Extending FluentUnions

Create custom extensions and integrate with your domain.

## Custom extension methods

### Domain-specific validations

```csharp
public static class DomainValidationExtensions
{
    public static Result<Email> ValidateEmail(this Result<string> result)
    {
        return result
            .Ensure.NotEmpty()
            .Ensure.MatchesEmail()
            .Ensure.ShorterThan(255)
            .Map(s => new Email(s));
    }
    
    public static Result<PhoneNumber> ValidatePhoneNumber(
        this Result<string> result,
        string countryCode = "US")
    {
        return result
            .Ensure.NotEmpty()
            .Ensure.Matches(@"^\+?[\d\s\-\(\)]+$")
            .Ensure(s => IsValidForCountry(s, countryCode),
                $"Invalid phone number for {countryCode}")
            .Map(s => new PhoneNumber(s, countryCode));
    }
}

// Usage
var email = Result.For(input)
    .ValidateEmail();
```

### Business rule validations

```csharp
public static class OrderValidationExtensions
{
    public static Result<Order> ValidateForCheckout(this Result<Order> result)
    {
        return result
            .Ensure(o => o.Items.Any(), "Order has no items")
            .Ensure(o => o.Total > 0, "Invalid order total")
            .Ensure(o => o.ShippingAddress != null, "Shipping address required")
            .Ensure(o => o.PaymentMethod != null, "Payment method required");
    }
    
    public static Result<Order> ValidateBusinessRules(this Result<Order> result)
    {
        return result
            .Ensure(o => o.Total >= MinimumOrderAmount,
                $"Minimum order amount is {MinimumOrderAmount}")
            .Ensure(o => o.Items.Count <= MaxItemsPerOrder,
                $"Maximum {MaxItemsPerOrder} items per order")
            .Ensure(o => !IsBlacklistedCustomer(o.CustomerId),
                "Customer is restricted");
    }
}
```

## Custom error types

### Domain errors

```csharp
public class DomainError : Error
{
    public string Domain { get; }
    
    public DomainError(string domain, string message, string? code = null)
        : base(message, code ?? $"{domain.ToUpper()}_ERROR")
    {
        Domain = domain;
    }
}

public class OrderError : DomainError
{
    public string OrderId { get; }
    
    public OrderError(string orderId, string message)
        : base("Order", $"Order {orderId}: {message}")
    {
        OrderId = orderId;
    }
}

public class PaymentError : DomainError
{
    public decimal Amount { get; }
    public string Currency { get; }
    
    public PaymentError(decimal amount, string currency, string message)
        : base("Payment", message, "PAYMENT_FAILED")
    {
        Amount = amount;
        Currency = currency;
    }
}
```

### Error builders

```csharp
public static class ErrorBuilder
{
    public static Error Validation(string field, string message) =>
        new ValidationFieldError(field, message);
    
    public static Error NotFound<T>(string id) =>
        new NotFoundError(typeof(T).Name, id);
    
    public static Error Conflict(string resource, string reason) =>
        new ConflictError($"{resource}: {reason}");
    
    public static Error Business(string rule, string violation) =>
        new BusinessRuleError(rule, violation);
}

// Usage
return ErrorBuilder.NotFound<User>("123");
return ErrorBuilder.Business("MinimumOrder", "Order too small");
```

## Custom operations

### Railway-oriented extensions

```csharp
public static class RailwayExtensions
{
    // Tee - perform side effect, pass through value
    public static Result<T> Tee<T>(
        this Result<T> result,
        Action<T> action)
    {
        if (result.IsSuccess)
            action(result.Value);
        return result;
    }
    
    // BiMap - map both success and failure
    public static Result<TNew> BiMap<T, TNew>(
        this Result<T> result,
        Func<T, TNew> onSuccess,
        Func<Error, Error> onFailure)
    {
        return result.Match(
            success: v => Result.Success(onSuccess(v)),
            failure: e => Result.Failure<TNew>(onFailure(e))
        );
    }
    
    // Flatten nested Results
    public static Result<T> Flatten<T>(
        this Result<Result<T>> nested)
    {
        return nested.Match(
            success: inner => inner,
            failure: error => Result.Failure<T>(error)
        );
    }
}
```

### Async extensions

```csharp
public static class AsyncExtensions
{
    public static async Task<Result<T>> Retry<T>(
        this Task<Result<T>> task,
        int maxAttempts = 3,
        int delayMs = 1000)
    {
        for (int i = 0; i < maxAttempts; i++)
        {
            var result = await task;
            if (result.IsSuccess)
                return result;
            
            if (i < maxAttempts - 1)
                await Task.Delay(delayMs * (i + 1));
        }
        
        return new RetryExhaustedError($"Failed after {maxAttempts} attempts");
    }
    
    public static async Task<Result<T>> Timeout<T>(
        this Task<Result<T>> task,
        TimeSpan timeout)
    {
        using var cts = new CancellationTokenSource(timeout);
        try
        {
            return await task.WaitAsync(cts.Token);
        }
        catch (TaskCanceledException)
        {
            return new TimeoutError($"Operation timed out after {timeout}");
        }
    }
}
```

## Integration patterns

### MediatR integration

```csharp
public interface IResultRequest<T> : IRequest<Result<T>> { }

public class ResultPipelineBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IResultRequest<TResponse>
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        try
        {
            return await next();
        }
        catch (Exception ex)
        {
            // Convert exceptions to Results
            var error = ex switch
            {
                ValidationException v => new ValidationError(v.Message),
                NotFoundException n => new NotFoundError(n.Message),
                _ => new UnexpectedError(ex.Message)
            };
            
            return (TResponse)(object)Result.Failure<object>(error);
        }
    }
}
```

### AutoMapper integration

```csharp
public class ResultTypeConverter<TSource, TDestination>
    : ITypeConverter<Result<TSource>, Result<TDestination>>
{
    private readonly IMapper _mapper;
    
    public ResultTypeConverter(IMapper mapper)
    {
        _mapper = mapper;
    }
    
    public Result<TDestination> Convert(
        Result<TSource> source,
        Result<TDestination> destination,
        ResolutionContext context)
    {
        return source.Map(value => _mapper.Map<TDestination>(value));
    }
}

// Configuration
cfg.CreateMap(typeof(Result<>), typeof(Result<>))
    .ConvertUsing(typeof(ResultTypeConverter<,>));
```

### FluentValidation integration

```csharp
public static class FluentValidationExtensions
{
    public static Result<T> ValidateWith<T>(
        this T instance,
        IValidator<T> validator)
    {
        var result = validator.Validate(instance);
        
        if (result.IsValid)
            return instance;
        
        var errors = result.Errors
            .Select(e => new ValidationFieldError(e.PropertyName, e.ErrorMessage))
            .ToArray();
        
        return new CompositeError(errors);
    }
}

// Usage
var result = dto.ValidateWith(new UserDtoValidator());
```

## Testing helpers

```csharp
public static class ResultTestExtensions
{
    public static T AssertSuccess<T>(this Result<T> result)
    {
        Assert.True(result.IsSuccess, 
            $"Expected success but got: {result.Error?.Message}");
        return result.Value;
    }
    
    public static Error AssertFailure<T>(this Result<T> result)
    {
        Assert.True(result.IsFailure, 
            "Expected failure but got success");
        return result.Error;
    }
    
    public static void AssertError<TError>(this Result result)
        where TError : Error
    {
        Assert.True(result.IsFailure);
        Assert.IsType<TError>(result.Error);
    }
}
```

---

Previous: [Migration guide](migration.md) · Next: [Contributing](contributing.md) · Back to index: [Docs index](README.md)