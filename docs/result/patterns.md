# Result Common Patterns

## Command pattern

```csharp
public interface ICommand
{
    Result Execute();
}

public class CreateUserCommand : ICommand
{
    private readonly string _email;
    private readonly string _password;
    
    public CreateUserCommand(string email, string password)
    {
        _email = email;
        _password = password;
    }
    
    public Result Execute()
    {
        return ValidateEmail(_email)
            .Bind(() => ValidatePassword(_password))
            .Bind(() => CheckDuplicateEmail(_email))
            .Bind(() => SaveUser(_email, _password))
            .Bind(() => SendWelcomeEmail(_email));
    }
}

// Usage
var command = new CreateUserCommand(email, password);
var result = command.Execute()
    .Match(
        success: () => "User created successfully",
        failure: error => $"Failed to create user: {error.Message}"
    );
```

## Validation pipeline

```csharp
public class ValidationPipeline
{
    private readonly List<Func<Result>> _validations = new();
    
    public ValidationPipeline Add(Func<Result> validation)
    {
        _validations.Add(validation);
        return this;
    }
    
    public Result Validate()
    {
        var result = Result.Success();
        foreach (var validation in _validations)
        {
            result = result.Bind(validation);
            if (result.IsFailure)
                break;
        }
        return result;
    }
    
    public Result ValidateAll()
    {
        var results = _validations.Select(v => v()).ToArray();
        return Result.BindAllAppend(results);
    }
}

// Usage
var pipeline = new ValidationPipeline()
    .Add(() => ValidateAge(age))
    .Add(() => ValidateEmail(email))
    .Add(() => ValidatePassword(password));

var result = pipeline.ValidateAll(); // Get all errors
```

## Transaction pattern

```csharp
public class Transaction
{
    private readonly Stack<Action> _rollbacks = new();
    
    public Result Execute(params Func<Result>[] operations)
    {
        foreach (var operation in operations)
        {
            var result = operation();
            
            if (result.IsFailure)
            {
                Rollback();
                return result;
            }
            
            _rollbacks.Push(() => UndoOperation(operation));
        }
        
        _rollbacks.Clear();
        return Result.Success();
    }
    
    private void Rollback()
    {
        while (_rollbacks.Count > 0)
        {
            var rollback = _rollbacks.Pop();
            try { rollback(); }
            catch { /* Log but continue */ }
        }
    }
}

// Usage
var transaction = new Transaction();
var result = transaction.Execute(
    () => DebitAccount(from, amount),
    () => CreditAccount(to, amount),
    () => RecordTransaction(from, to, amount)
);
```

## Retry pattern

```csharp
public static class RetryExtensions
{
    public static Result Retry(
        this Func<Result> operation,
        int maxAttempts = 3,
        int delayMs = 1000)
    {
        Result lastResult = null;
        
        for (int i = 0; i < maxAttempts; i++)
        {
            lastResult = operation();
            
            if (lastResult.IsSuccess)
                return lastResult;
                
            if (i < maxAttempts - 1)
                Thread.Sleep(delayMs * (i + 1));
        }
        
        return new RetryExhaustedError(
            $"Failed after {maxAttempts} attempts",
            lastResult.Error
        );
    }
}

// Usage
var result = (() => CallFlakeyService())
    .Retry(maxAttempts: 3, delayMs: 500);
```

## Workflow orchestration

```csharp
public class OrderWorkflow
{
    public Result ProcessOrder(Order order)
    {
        return ValidateOrder(order)
            .Bind(() => ReserveInventory(order.Items))
            .Bind(() => ChargePayment(order.Payment))
            .Bind(() => CreateShipment(order.Shipping))
            .Bind(() => SendConfirmation(order.Customer))
            .OnFailure(error => LogFailure(order, error))
            .Compensate(() => RollbackOrder(order));
    }
    
    private Result ValidateOrder(Order order) =>
        Result.Success()
            .Ensure(() => order.Items.Any(), "Order has no items")
            .Ensure(() => order.Total > 0, "Invalid total")
            .Ensure(() => order.Customer != null, "Customer required");
}
```

## Health checks

```csharp
public interface IHealthCheck
{
    Result Check();
}

public class DatabaseHealthCheck : IHealthCheck
{
    public Result Check()
    {
        try
        {
            using var connection = new SqlConnection(connectionString);
            connection.Open();
            return Result.Success();
        }
        catch (Exception ex)
        {
            return new HealthCheckError("Database", ex.Message);
        }
    }
}

public class HealthCheckService
{
    private readonly IHealthCheck[] _checks;
    
    public Result CheckAll()
    {
        var results = _checks.Select(c => c.Check()).ToArray();
        return Result.BindAllAppend(results);
    }
}
```

## Migration/upgrade pattern

```csharp
public class MigrationRunner
{
    private readonly List<IMigration> _migrations;
    
    public Result RunMigrations()
    {
        Result result = Result.Success();
        
        foreach (var migration in _migrations.OrderBy(m => m.Version))
        {
            if (IsApplied(migration))
                continue;
                
            result = result
                .Bind(() => migration.Up())
                .OnSuccess(() => MarkAsApplied(migration))
                .OnFailure(error => 
                {
                    logger.LogError(
                        "Migration {Version} failed: {Error}",
                        migration.Version,
                        error
                    );
                });
                
            if (result.IsFailure)
                break;
        }
        
        return result;
    }
}
```

## Batch processing

```csharp
public class BatchProcessor<T>
{
    public Result ProcessBatch(
        IEnumerable<T> items,
        Func<T, Result> process,
        bool stopOnError = true)
    {
        var errors = new List<Error>();
        
        foreach (var item in items)
        {
            var result = process(item);
            
            if (result.IsFailure)
            {
                if (stopOnError)
                    return result;
                    
                errors.Add(result.Error);
            }
        }
        
        return errors.Any()
            ? Result.Failure(new CompositeError(errors))
            : Result.Success();
    }
}

// Usage
var processor = new BatchProcessor<string>();
var result = processor.ProcessBatch(
    emails,
    email => SendEmail(email),
    stopOnError: false
);
```

---

Previous: [Error handling](error-handling.md) · Back to [Result overview](README.md) · Back to index: [Docs index](../README.md)