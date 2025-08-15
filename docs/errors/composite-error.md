# CompositeError

CompositeError combines multiple errors into a single error object. It's used when operations accumulate errors rather than failing fast.

## Creating CompositeError

```csharp
// From multiple errors
var composite = new CompositeError(
    new ValidationError("Name required"),
    new ValidationError("Email invalid"),
    new ValidationError("Age out of range")
);

// From error collection
var errors = new List<Error>
{
    new ValidationError("Field1 invalid"),
    new ValidationError("Field2 required")
};
var composite = new CompositeError(errors);

// From array
Error[] errorArray = GetErrors();
var composite = new CompositeError(errorArray);
```

## Properties

```csharp
public class CompositeError : Error
{
    public IReadOnlyList<Error> Errors { get; }
    public override string Message { get; } // Combined message
    public override string Code => "COMPOSITE_ERROR";
}

// Usage
var composite = new CompositeError(error1, error2, error3);
Console.WriteLine($"Total errors: {composite.Errors.Count}");
foreach (var error in composite.Errors)
{
    Console.WriteLine($"- {error.Message}");
}
```

## When CompositeError is created

### EnsureAll operations

```csharp
var result = Result.For(user)
    .EnsureAll(
        u => !string.IsNullOrEmpty(u.Name),
        u => u.Age >= 18,
        u => u.Email.Contains("@")
    );
// Creates CompositeError if multiple conditions fail
```

### BindAllAppend operations

```csharp
var result = Result.BindAllAppend(
    ValidateName(name),      // Returns ValidationError
    ValidateEmail(email),    // Returns ValidationError
    ValidateAge(age)         // Returns ValidationError
);
// Combines all failures into CompositeError
```

### Manual creation

```csharp
public Result ValidateForm(FormData data)
{
    var errors = new List<Error>();
    
    if (string.IsNullOrEmpty(data.Name))
        errors.Add(new ValidationError("Name required"));
    
    if (!IsValidEmail(data.Email))
        errors.Add(new ValidationError("Invalid email"));
    
    if (data.Age < 18)
        errors.Add(new ValidationError("Must be 18 or older"));
    
    return errors.Any()
        ? Result.Failure(new CompositeError(errors))
        : Result.Success();
}
```

## Extracting errors

```csharp
public static List<string> GetAllMessages(Error error)
{
    if (error is CompositeError composite)
    {
        return composite.Errors
            .SelectMany(GetAllMessages) // Recursive for nested composites
            .ToList();
    }
    return new List<string> { error.Message };
}

// Usage
if (result.IsFailure)
{
    var messages = GetAllMessages(result.Error);
    foreach (var message in messages)
        Console.WriteLine($"• {message}");
}
```

## Flattening nested CompositeErrors

```csharp
public static IEnumerable<Error> FlattenErrors(Error error)
{
    if (error is CompositeError composite)
    {
        foreach (var innerError in composite.Errors)
        {
            foreach (var flat in FlattenErrors(innerError))
                yield return flat;
        }
    }
    else
    {
        yield return error;
    }
}

// Usage
var allErrors = FlattenErrors(result.Error).ToList();
var validationErrors = allErrors.OfType<ValidationError>().ToList();
var notFoundErrors = allErrors.OfType<NotFoundError>().ToList();
```

## Filtering specific error types

```csharp
public static class CompositeErrorExtensions
{
    public static IEnumerable<T> GetErrors<T>(this CompositeError composite)
        where T : Error
    {
        return composite.Errors.OfType<T>();
    }
    
    public static bool ContainsError<T>(this CompositeError composite)
        where T : Error
    {
        return composite.Errors.Any(e => e is T);
    }
    
    public static bool ContainsCode(this CompositeError composite, string code)
    {
        return composite.Errors.Any(e => e.Code == code);
    }
}

// Usage
if (result.Error is CompositeError composite)
{
    var validations = composite.GetErrors<ValidationError>();
    if (composite.ContainsError<AuthenticationError>())
    {
        // Handle auth errors specially
    }
}
```

## Form validation example

```csharp
public class FormValidator
{
    public Result<ValidatedForm> ValidateRegistration(RegistrationForm form)
    {
        // Validate all fields independently
        var results = new[]
        {
            ValidateEmail(form.Email),
            ValidatePassword(form.Password),
            ValidatePasswordConfirm(form.Password, form.PasswordConfirm),
            ValidateAge(form.DateOfBirth),
            ValidateTermsAccepted(form.TermsAccepted)
        };
        
        // Combine all results
        return Result.BindAllAppend(results)
            .Map(_ => new ValidatedForm(form));
    }
    
    private Result ValidateEmail(string email) =>
        Result.Success()
            .Ensure(() => !string.IsNullOrEmpty(email), "Email is required")
            .Ensure(() => email.Contains("@"), "Email must contain @")
            .Ensure(() => email.Length <= 255, "Email too long");
}

// Usage shows all errors at once
var result = validator.ValidateRegistration(form);
if (result.IsFailure && result.Error is CompositeError composite)
{
    return Json(new
    {
        success = false,
        errors = composite.Errors.Select(e => new
        {
            code = e.Code,
            message = e.Message
        })
    });
}
```

## Grouping errors by type

```csharp
public class ErrorSummary
{
    public List<ValidationError> ValidationErrors { get; set; } = new();
    public List<NotFoundError> NotFoundErrors { get; set; } = new();
    public List<Error> OtherErrors { get; set; } = new();
    
    public static ErrorSummary From(CompositeError composite)
    {
        var summary = new ErrorSummary();
        
        foreach (var error in composite.Errors)
        {
            switch (error)
            {
                case ValidationError v:
                    summary.ValidationErrors.Add(v);
                    break;
                case NotFoundError n:
                    summary.NotFoundErrors.Add(n);
                    break;
                default:
                    summary.OtherErrors.Add(error);
                    break;
            }
        }
        
        return summary;
    }
}
```

## Testing CompositeError

With AwesomeAssertions:

```csharp
// Check for CompositeError
result.Should().Fail()
    .WithErrorType<CompositeError>();

// Check error count
result.Should().Fail()
    .WithCompositeErrorCount(3);

// Check for specific errors
result.Should().Fail()
    .WithCompositeErrorContaining<ValidationError>()
    .WithCompositeErrorContainingMessage("Email required");

// Check all errors
var composite = result.Error as CompositeError;
composite.Errors.Should().AllBeOfType<ValidationError>();
```

---

Previous: [Built-in errors](built-in-errors.md) · Next: [Custom errors](custom-errors.md) · Back to index: [Docs index](../README.md)