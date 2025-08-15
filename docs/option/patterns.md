# Option<T> Common Patterns

## Repository pattern

```csharp
public interface IUserRepository
{
    Option<User> FindById(int id);
    Option<User> FindByEmail(string email);
}

public class UserRepository : IUserRepository
{
    public Option<User> FindById(int id)
    {
        var user = database.Users.FirstOrDefault(u => u.Id == id);
        return user.AsOption();
    }
}

// Usage
var userName = repository.FindById(123)
    .Map(u => u.Name)
    .Match(
        some: name => name,
        none: () => "Unknown User"
    );
```

## Configuration values

```csharp
public class Config
{
    private readonly Dictionary<string, string> _settings;
    
    public Option<string> GetSetting(string key)
    {
        return _settings.TryGet(key);
    }
    
    public Option<int> GetInt(string key)
    {
        return GetSetting(key).Bind(ParseInt);
    }
    
    private Option<int> ParseInt(string s) =>
        int.TryParse(s, out var i) ? Option.Some(i) : Option.None;
}

// Usage
var timeout = config.GetInt("timeout")
    .Filter(t => t > 0)
    .GetValueOrDefault(30);
```

## Caching pattern

```csharp
public class Cache<T>
{
    private readonly Dictionary<string, (T Value, DateTime Expiry)> _cache = new();
    
    public Option<T> Get(string key)
    {
        if (!_cache.TryGetValue(key, out var entry))
            return Option<T>.None;
            
        if (entry.Expiry < DateTime.UtcNow)
        {
            _cache.Remove(key);
            return Option<T>.None;
        }
        
        return Option.Some(entry.Value);
    }
}

// Usage with fallback
var data = cache.Get("user:123")
    .Match(
        some: cached => cached,
        none: () => {
            var fresh = LoadFromDatabase();
            cache.Set("user:123", fresh);
            return fresh;
        }
    );
```

## Validation chain

```csharp
public Option<ValidatedEmail> ValidateEmail(string input)
{
    return Option.Some(input)
        .Filter(s => !string.IsNullOrWhiteSpace(s))
        .Map(s => s.Trim().ToLower())
        .Filter(s => s.Contains("@"))
        .Filter(s => s.Length <= 255)
        .Map(s => new ValidatedEmail(s));
}

// Usage
var result = ValidateEmail(userInput)
    .Match(
        some: email => SendWelcomeEmail(email),
        none: () => ShowValidationError()
    );
```

## Pipeline with early exit

```csharp
public Option<ProcessedData> ProcessPipeline(RawData data)
{
    return ValidateData(data)
        .Bind(NormalizeData)
        .Bind(EnrichData)
        .Bind(TransformData)
        .Filter(IsQualityAcceptable);
}

Option<ValidData> ValidateData(RawData data) => /* ... */;
Option<NormalizedData> NormalizeData(ValidData data) => /* ... */;
Option<EnrichedData> EnrichData(NormalizedData data) => /* ... */;
Option<ProcessedData> TransformData(EnrichedData data) => /* ... */;
bool IsQualityAcceptable(ProcessedData data) => /* ... */;
```

## Optional dependencies

```csharp
public class Service
{
    private readonly Option<ILogger> _logger;
    private readonly Option<ICache> _cache;
    
    public Service(ILogger? logger = null, ICache? cache = null)
    {
        _logger = logger.AsOption();
        _cache = cache.AsOption();
    }
    
    public Data GetData(int id)
    {
        // Try cache first
        var cached = _cache.Bind(c => c.Get($"data:{id}"));
        if (cached.IsSome)
        {
            _logger.OnSome(l => l.Log("Cache hit"));
            return cached.Value;
        }
        
        // Load from source
        _logger.OnSome(l => l.Log("Cache miss"));
        var data = LoadData(id);
        
        // Update cache if available
        _cache.OnSome(c => c.Set($"data:{id}", data));
        
        return data;
    }
}
```

## Async operations

```csharp
public async Task<Option<User>> GetUserAsync(int id)
{
    try
    {
        var user = await httpClient.GetFromJsonAsync<User>($"/api/users/{id}");
        return user.AsOption();
    }
    catch (HttpRequestException)
    {
        return Option<User>.None;
    }
}

// Chain async operations
var result = await GetUserAsync(123)
    .BindAsync(async user => await GetOrdersAsync(user.Id))
    .MapAsync(async orders => await CalculateTotalAsync(orders));
```

## Combining multiple Options

```csharp
// All must be Some
Option<string> firstName = GetFirstName();
Option<string> lastName = GetLastName();
Option<int> age = GetAge();

var person = firstName.Bind(fn =>
    lastName.Bind(ln =>
        age.Map(a => new Person(fn, ln, a))
    )
);

// Or using LINQ
var person = from fn in firstName
             from ln in lastName
             from a in age
             select new Person(fn, ln, a);
```

## Default value patterns

```csharp
// Lazy default
var value = option.GetValueOrDefault(() => ExpensiveComputation());

// Chained defaults
var config = primaryConfig
    .OrElse(secondaryConfig)
    .OrElse(defaultConfig)
    .GetValueOrDefault(new DefaultConfig());

// Map with default
var displayName = user
    .Bind(u => u.Nickname.AsOption())
    .OrElse(() => user.Bind(u => u.FullName.AsOption()))
    .GetValueOrDefault("Guest");
```

---

Previous: [Conversions](conversions.md) · Back to [Option overview](README.md) · Back to index: [Docs index](../README.md)