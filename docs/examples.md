# Real-world Examples

Practical patterns you can drop into production.

## User registration flow

```csharp
public class UserService
{
    private readonly IUserRepository _repository;
    private readonly IEmailService _emailService;
    
    public async Task<Result<User>> RegisterUserAsync(RegistrationRequest request)
    {
        // Validate all inputs (accumulate errors)
        var validationResult = ValidateRegistration(request);
        if (validationResult.IsFailure)
            return validationResult.Error;
        
        // Check for existing user
        var existingUser = await _repository.FindByEmailAsync(request.Email);
        if (existingUser.IsSome)
            return new ConflictError($"Email {request.Email} already registered");
        
        // Create and save user
        var user = new User(request.Email, request.HashedPassword, request.Name);
        var saveResult = await _repository.SaveAsync(user);
        
        if (saveResult.IsFailure)
            return saveResult.Error;
        
        // Send welcome email (non-critical)
        await _emailService.SendWelcomeEmailAsync(user.Email)
            .OnFailure(error => _logger.LogWarning("Failed to send welcome email: {Error}", error));
        
        return user;
    }
    
    private Result ValidateRegistration(RegistrationRequest request)
    {
        return Result.BindAllAppend(
            Result.For(request.Email)
                .Ensure.NotEmpty("Email is required")
                .Ensure.MatchesEmail("Invalid email format")
                .Ensure.ShorterThan(255),
            
            Result.For(request.Password)
                .Ensure.MinLength(8, "Password must be at least 8 characters")
                .Ensure.Matches(@"[A-Z]", "Password must contain uppercase")
                .Ensure.Matches(@"[0-9]", "Password must contain number"),
            
            Result.For(request.Name)
                .Ensure.NotEmpty("Name is required")
                .Ensure.MinLength(2)
                .Ensure.MaxLength(100)
        ).Map(_ => Result.Success());
    }
}
```

## ASP.NET Core API endpoint

```csharp
[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    [HttpGet("{id}")]
    public async Task<IActionResult> GetUser([FromRoute] int id)
    {
        Result<User> result = await _service.GetUserAsync(id);

        return result.Match(
            success: user => Ok(new { user.Id, user.Email }),
            failure: error => error switch
            {
                NotFoundError => NotFound(error.Message),
                ValidationError => BadRequest(error.Message),
                AuthorizationError => Forbid(error.Message),
                _ => StatusCode(500, error.Message)
            }
        );
    }
    
    [HttpPost]
    public async Task<IActionResult> CreateUser([FromBody] UserDto dto)
    {
        var result = await _service.CreateUserAsync(dto);
        
        return result.Match(
            success: user => CreatedAtAction(nameof(GetUser), new { id = user.Id }, user),
            failure: error => error switch
            {
                ValidationError v when v.Error is CompositeError c => 
                    BadRequest(new { errors = c.Errors.Select(e => e.Message) }),
                ConflictError => Conflict(error.Message),
                _ => StatusCode(500)
            }
        );
    }
}
```

## File processing pipeline

```csharp
public class FileProcessor
{
    public Result<ProcessedFile> ProcessFile(string path)
    {
        return ValidatePath(path)
            .Bind(ReadFile)
            .Bind(ParseContent)
            .Bind(ValidateContent)
            .Bind(TransformData)
            .Bind(SaveResults)
            .OnFailure(error => LogError(error, path));
    }
    
    private Result<string> ValidatePath(string path)
    {
        if (!File.Exists(path))
            return new NotFoundError("File", path);
        
        var extension = Path.GetExtension(path);
        if (extension != ".csv" && extension != ".json")
            return new ValidationError($"Unsupported file type: {extension}");
        
        return path;
    }
    
    private Result<string> ReadFile(string path)
    {
        try
        {
            return File.ReadAllText(path);
        }
        catch (IOException ex)
        {
            return new FileError($"Cannot read file: {ex.Message}");
        }
    }
}
```

## Repository pattern with Result

```csharp
public class UserRepository : IUserRepository
{
    private readonly DbContext _context;
    
    public async Task<Result<User>> GetByIdAsync(int id)
    {
        try
        {
            var user = await _context.Users
                .Include(u => u.Roles)
                .FirstOrDefaultAsync(u => u.Id == id);
                
            return user != null
                ? Result.Success(user)
                : new NotFoundError("User", id.ToString());
        }
        catch (DbException ex)
        {
            _logger.LogError(ex, "Database error getting user {Id}", id);
            return new DatabaseError($"Failed to retrieve user: {ex.Message}");
        }
    }
    
    public async Task<Result<User>> SaveAsync(User user)
    {
        try
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }
        catch (DbUpdateConcurrencyException)
        {
            return new ConflictError("User was modified by another process");
        }
        catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("UNIQUE") ?? false)
        {
            return new ConflictError("User with this email already exists");
        }
    }
}
```

## Optional configuration with Option

```csharp
public class ConfigService
{
    private readonly IConfiguration _configuration;
    
    public Option<string> GetConnectionString(string name)
    {
        return _configuration
            .GetConnectionString(name)
            .AsOption();
    }
    
    public Option<T> GetSection<T>(string key) where T : class, new()
    {
        var section = _configuration.GetSection(key);
        if (!section.Exists())
            return Option<T>.None;
            
        var value = new T();
        section.Bind(value);
        return value.AsOption();
    }
}

// Usage
var dbConnection = configService
    .GetConnectionString("DefaultConnection")
    .GetValueOrDefault("Server=localhost;Database=default");

var smtpConfig = configService
    .GetSection<SmtpConfig>("Smtp")
    .Match(
        some: config => config,
        none: () => new SmtpConfig { Host = "localhost", Port = 25 }
    );
```

## Shopping cart with validation

```csharp
public class ShoppingCart
{
    private readonly List<CartItem> _items = new();
    
    public Result<CartItem> AddItem(Product product, int quantity)
    {
        return ValidateProduct(product)
            .Bind(() => ValidateQuantity(quantity))
            .Bind(() => CheckStock(product, quantity))
            .Map(() =>
            {
                var existing = _items.FirstOrDefault(i => i.ProductId == product.Id);
                if (existing != null)
                {
                    existing.Quantity += quantity;
                    return existing;
                }
                
                var item = new CartItem(product, quantity);
                _items.Add(item);
                return item;
            });
    }
    
    public Result<Order> Checkout(PaymentInfo payment, ShippingAddress address)
    {
        if (!_items.Any())
            return new ValidationError("Cart is empty");
        
        // Validate all items still in stock
        var stockChecks = _items
            .Select(item => CheckStock(item.Product, item.Quantity))
            .ToArray();
            
        return Result.BindAllAppend(stockChecks)
            .Bind(_ => CalculateTotals())
            .Bind(totals => ProcessPayment(payment, totals))
            .Bind(transaction => CreateOrder(transaction, address));
    }
}
```

## Batch import with error reporting

```csharp
public class DataImporter
{
    public async Task<ImportResult> ImportCsvAsync(string filePath)
    {
        var errors = new List<ImportError>();
        var imported = new List<ImportedRecord>();
        var lineNumber = 0;
        
        using var reader = new StreamReader(filePath);
        
        // Skip header
        await reader.ReadLineAsync();
        lineNumber++;
        
        while (!reader.EndOfStream)
        {
            lineNumber++;
            var line = await reader.ReadLineAsync();
            
            if (string.IsNullOrWhiteSpace(line))
                continue;
            
            var result = ParseLine(line, lineNumber)
                .Bind(data => ValidateData(data))
                .Bind(data => TransformData(data))
                .Bind(record => SaveRecord(record));
            
            result.Match(
                success: record => imported.Add(record),
                failure: error => errors.Add(new ImportError(lineNumber, line, error))
            );
        }
        
        return new ImportResult
        {
            TotalLines = lineNumber,
            SuccessCount = imported.Count,
            ErrorCount = errors.Count,
            Errors = errors,
            ImportedIds = imported.Select(r => r.Id).ToList()
        };
    }
}
```

## API client with retry

```csharp
public class ResilientApiClient
{
    private readonly HttpClient _httpClient;
    
    public async Task<Result<T>> GetWithRetryAsync<T>(string endpoint, int maxRetries = 3)
    {
        var attempt = 0;
        var delay = TimeSpan.FromSeconds(1);
        
        while (attempt < maxRetries)
        {
            var result = await GetAsync<T>(endpoint);
            
            if (result.IsSuccess)
                return result;
            
            // Check if error is retryable
            if (result.Error is not NetworkError && result.Error is not TimeoutError)
                return result; // Don't retry non-transient errors
            
            attempt++;
            if (attempt < maxRetries)
            {
                await Task.Delay(delay);
                delay = TimeSpan.FromSeconds(delay.TotalSeconds * 2); // Exponential backoff
            }
        }
        
        return new RetryExhaustedError($"Failed after {maxRetries} attempts");
    }
}
```

---

Previous: [Code fixes](code-fixes.md) · Next: [Best practices](best-practices.md) · Back to index: [Docs index](README.md)