# Result<T> Common Patterns

## Repository pattern

```csharp
public interface IUserRepository
{
    Result<User> GetById(int id);
    Result<User> GetByEmail(string email);
    Result<List<User>> GetActiveUsers();
    Result<User> Create(User user);
    Result<User> Update(User user);
    Result Delete(int id);
}

public class UserRepository : IUserRepository
{
    public Result<User> GetById(int id)
    {
        try
        {
            var user = database.Users.FirstOrDefault(u => u.Id == id);
            return user != null
                ? Result.Success(user)
                : new NotFoundError($"User {id} not found");
        }
        catch (DbException ex)
        {
            return new DatabaseError(ex.Message);
        }
    }
    
    public Result<User> Create(User user)
    {
        return ValidateUser(user)
            .Bind(() => CheckDuplicate(user.Email))
            .Map(() =>
            {
                database.Users.Add(user);
                database.SaveChanges();
                return user;
            });
    }
}
```

## Parsing pattern

```csharp
public static class Parser
{
    public static Result<int> ParseInt(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return new ValidationError("Input cannot be empty");
            
        return int.TryParse(input, out var result)
            ? Result.Success(result)
            : new ValidationError($"'{input}' is not a valid integer");
    }
    
    public static Result<DateTime> ParseDate(string input, string format)
    {
        return DateTime.TryParseExact(
            input, 
            format, 
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var result)
            ? Result.Success(result)
            : new ValidationError($"'{input}' is not a valid date in format {format}");
    }
    
    public static Result<T> ParseJson<T>(string json)
    {
        try
        {
            var result = JsonSerializer.Deserialize<T>(json);
            return result != null
                ? Result.Success(result)
                : new ValidationError("JSON deserialized to null");
        }
        catch (JsonException ex)
        {
            return new ValidationError($"Invalid JSON: {ex.Message}");
        }
    }
}

// Usage
var result = Parser.ParseInt(input)
    .Bind(i => i > 0 
        ? Result.Success(i) 
        : new ValidationError("Must be positive"))
    .Map(i => i * 2);
```

## API client pattern

```csharp
public class ApiClient
{
    private readonly HttpClient _httpClient;
    
    public async Task<Result<T>> GetAsync<T>(string endpoint)
    {
        try
        {
            var response = await _httpClient.GetAsync(endpoint);
            
            if (!response.IsSuccessStatusCode)
            {
                return response.StatusCode switch
                {
                    HttpStatusCode.NotFound => new NotFoundError(endpoint),
                    HttpStatusCode.Unauthorized => new AuthenticationError(),
                    HttpStatusCode.Forbidden => new AuthorizationError(),
                    _ => new ApiError($"Request failed: {response.StatusCode}")
                };
            }
            
            var json = await response.Content.ReadAsStringAsync();
            var data = JsonSerializer.Deserialize<T>(json);
            
            return data != null
                ? Result.Success(data)
                : new ValidationError("Response deserialized to null");
        }
        catch (HttpRequestException ex)
        {
            return new NetworkError(ex.Message);
        }
        catch (TaskCanceledException)
        {
            return new TimeoutError("Request timed out");
        }
    }
}

// Usage
var userResult = await apiClient.GetAsync<User>("/api/users/123");
var displayName = userResult
    .Map(u => u.DisplayName)
    .GetValueOrDefault("Unknown User");
```

## Configuration loading

```csharp
public class ConfigurationLoader
{
    public Result<AppConfig> LoadConfiguration(string path)
    {
        return FileExists(path)
            .Bind(() => ReadFile(path))
            .Bind(content => ParseJson<AppConfig>(content))
            .Bind(config => ValidateConfig(config))
            .Map(config => ApplyDefaults(config));
    }
    
    private Result<string> FileExists(string path)
    {
        return File.Exists(path)
            ? Result.Success(path)
            : new NotFoundError($"Config file not found: {path}");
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
    
    private Result<AppConfig> ValidateConfig(AppConfig config)
    {
        return Result.For(config)
            .Ensure(c => c.ConnectionString != null, "Connection string required")
            .Ensure(c => c.Timeout > 0, "Timeout must be positive")
            .Ensure(c => c.MaxRetries >= 0, "Max retries cannot be negative");
    }
}
```

## Pipeline processing

```csharp
public class DataPipeline<T>
{
    private readonly List<Func<T, Result<T>>> _stages = new();
    
    public DataPipeline<T> AddStage(Func<T, Result<T>> stage)
    {
        _stages.Add(stage);
        return this;
    }
    
    public Result<T> Process(T input)
    {
        var result = Result.Success(input);
        
        foreach (var stage in _stages)
        {
            result = result.Bind(stage);
            if (result.IsFailure)
                break;
        }
        
        return result;
    }
}

// Usage
var pipeline = new DataPipeline<Order>()
    .AddStage(order => ValidateOrder(order))
    .AddStage(order => EnrichOrder(order))
    .AddStage(order => CalculateTaxes(order))
    .AddStage(order => ApplyDiscounts(order));

var result = pipeline.Process(order);
```

## Async workflow

```csharp
public class OrderService
{
    public async Task<Result<OrderConfirmation>> ProcessOrderAsync(OrderRequest request)
    {
        return await ValidateRequest(request)
            .BindAsync(async req => await CreateOrder(req))
            .BindAsync(async order => await ReserveInventory(order))
            .BindAsync(async order => await ProcessPayment(order))
            .MapAsync(async order => await SendConfirmation(order))
            .OnFailureAsync(async error => await LogError(error))
            .CompensateAsync(async error => await HandleFailure(error));
    }
    
    private async Task<Result<Order>> CreateOrder(OrderRequest request)
    {
        // Async operation that might fail
        await Task.Delay(100);
        return new Order(request);
    }
}
```

## Caching with Result

```csharp
public class CachedRepository<T>
{
    private readonly Dictionary<string, (T Value, DateTime Expiry)> _cache = new();
    private readonly TimeSpan _ttl;
    
    public Result<T> Get(string key, Func<Result<T>> factory)
    {
        // Try cache first
        if (_cache.TryGetValue(key, out var cached) && cached.Expiry > DateTime.UtcNow)
        {
            return Result.Success(cached.Value);
        }
        
        // Factory might fail
        return factory()
            .OnSuccess(value =>
            {
                _cache[key] = (value, DateTime.UtcNow.Add(_ttl));
            });
    }
}

// Usage
var repository = new CachedRepository<User> { _ttl = TimeSpan.FromMinutes(5) };
var user = repository.Get($"user:{id}", () => LoadUserFromDatabase(id));
```

## Retry with exponential backoff

```csharp
public static class RetryPolicy
{
    public static async Task<Result<T>> ExecuteAsync<T>(
        Func<Task<Result<T>>> operation,
        int maxAttempts = 3)
    {
        var delay = TimeSpan.FromSeconds(1);
        
        for (int attempt = 1; attempt <= maxAttempts; attempt++)
        {
            var result = await operation();
            
            if (result.IsSuccess)
                return result;
            
            // Check if error is retryable
            if (result.Error is not NetworkError && 
                result.Error is not TimeoutError)
                return result; // Don't retry non-transient errors
            
            if (attempt < maxAttempts)
            {
                await Task.Delay(delay);
                delay = TimeSpan.FromSeconds(delay.TotalSeconds * 2); // Exponential backoff
            }
        }
        
        return new RetryExhaustedError($"Failed after {maxAttempts} attempts");
    }
}
```

## Mapping to DTOs

```csharp
public static class ResultExtensions
{
    public static Result<TDto> ToDto<T, TDto>(
        this Result<T> result,
        Func<T, TDto> mapper)
    {
        return result.Map(mapper);
    }
    
    public static Result<ApiResponse<T>> ToApiResponse<T>(
        this Result<T> result)
    {
        return result.Match<Result<ApiResponse<T>>>(
            success: value => new ApiResponse<T>
            {
                Success = true,
                Data = value
            },
            failure: error => new ApiResponse<T>
            {
                Success = false,
                Error = error.Message,
                ErrorCode = error.Code
            }
        );
    }
}

// Usage
var response = repository.GetUser(id)
    .ToDto(user => new UserDto(user))
    .ToApiResponse();
```

---

Previous: [Error accumulation](error-accumulation.md) · Back to [Result<T> overview](README.md) · Back to index: [Docs index](../README.md)