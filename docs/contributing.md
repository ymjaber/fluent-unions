# Contributing

We welcome contributions! This guide helps you get started.

## Getting started

### Prerequisites

- .NET 9.0 SDK or later

### Setup

```bash
# Clone repository
git clone https://github.com/ymjaber/fluent-unions.git
cd fluent-unions

# Build
dotnet build

# Run tests
dotnet test

# Run specific tests
dotnet test --filter "FullyQualifiedName~OptionTests"
```

## Project structure

```
fluent-unions/
├── src/
│   ├── FluentUnions/              # Main library
│   ├── FluentUnions.Analyzers/    # Roslyn analyzers
│   ├── FluentUnions.Generators/   # Source generators
│   └── FluentUnions.AwesomeAssertions/
├── tests/
│   ├── FluentUnions.Tests/
│   ├── FluentUnions.Analyzers.Tests/
│   ├── FluentUnions.Generators.Tests/
│   └── FluentUnions.AwesomeAssertions.Tests/
├── benchmarks/
│   └── FluentUnions.Benchmarks/
└── docs/                          # Documentation
```

## Development workflow

### 1. Create an issue

Before starting work, create or find an issue describing the change.

### 2. Fork and branch

```bash
# Fork on GitHub, then clone your fork
git clone https://github.com/yourusername/fluent-unions.git

# Create feature branch
git checkout -b feature/your-feature-name
```

### 3. Make changes

Follow the coding standards and ensure:

- All tests pass
- New features have tests
- Documentation is updated
- No compiler warnings

### 4. Test your changes

```bash
# Run all tests
dotnet test

# Run with coverage
dotnet test --collect:"XPlat Code Coverage"

# Run benchmarks
dotnet run -c Release --project benchmarks/FluentUnions.Benchmarks
```

### 5. Submit pull request

- Push your branch
- Create PR against `main`
- Fill out PR template
- Wait for review

## Coding standards

### Style

- Use .editorconfig settings
- Run `dotnet format` before committing
- Follow C# naming conventions
- Keep methods small and focused

### Documentation

- XML comments on public APIs
- Update relevant docs in `/docs`
- Include examples in comments
- Update CHANGELOG.md

### Tests

- Test naming: `MethodName_Scenario_ExpectedBehavior`
- One assert per test preferred
- Use xUnit for main tests
- Cover edge cases

Example test:

```csharp
[Fact]
public void Map_WithSomeValue_TransformsValue()
{
    // Arrange
    var option = Option.Some(5);

    // Act
    var result = option.Map(x => x * 2);

    // Assert
    result.Should().BeSomeWithValue(10);
}
```

## Adding features

### New Option/Result method

1. Add method to appropriate type
2. Add tests covering all cases
3. Add analyzer if needed
4. Update documentation
5. Consider performance impact

### New analyzer

1. Create analyzer in `FluentUnions.Analyzers`
2. Define diagnostic descriptor
3. Implement analyzer logic
4. Add tests using test framework
5. Add code fix if applicable
6. Document in `/docs/analyzers.md`

### New error type

1. Inherit from `Error` base class
2. Add appropriate constructors
3. Override `Equals` and `GetHashCode` if needed
4. Add tests
5. Document usage

## Performance considerations

- Keep structs small (< 16 bytes ideal)
- Avoid allocations in success path
- Use `in` parameters for large structs
- Benchmark changes that might impact performance
- Run benchmarks before and after changes

## Testing guidelines

### Unit tests

- Test both success and failure paths
- Test edge cases (null, empty, boundaries)
- Test async variants separately
- Mock external dependencies

### Analyzer tests

- Test that diagnostics are reported correctly
- Test that diagnostics are NOT reported when correct
- Test code fixes produce expected output
- Test different language versions

### Integration tests

- Test real-world scenarios
- Test interop with other libraries
- Test performance characteristics

## Documentation

### API documentation

```csharp
/// <summary>
/// Transforms the value inside Option if Some.
/// </summary>
/// <typeparam name="TResult">The type of the result.</typeparam>
/// <param name="mapper">Function to transform the value.</param>
/// <returns>Some with transformed value if original was Some; otherwise, None.</returns>
/// <example>
/// <code>
/// var option = Option.Some(5);
/// var doubled = option.Map(x => x * 2); // Some(10)
/// </code>
/// </example>
public Option<TResult> Map<TResult>(Func<T, TResult> mapper)
```

### Docs folder

- Keep examples practical
- Show both what to do and what not to do
- Include migration guides for breaking changes
- Update table of contents

## Commit messages

Follow conventional commits:

```
feat: add new Ensure.Between method
fix: correct Option.Match null handling
docs: update Result examples
test: add coverage for edge cases
perf: optimize Map operation
refactor: simplify Bind implementation
```

## Review process

PRs are reviewed for:

1. **Correctness** - Does it work as intended?
2. **Tests** - Adequate coverage?
3. **Performance** - No regressions?
4. **Documentation** - Updated and clear?
5. **Style** - Follows conventions?
6. **Breaking changes** - Documented and justified?

## Release process

1. Update version in `.csproj` files
2. Update CHANGELOG.md
3. Create release PR
4. After merge, tag release
5. GitHub Actions publishes to NuGet

## Getting help

- Create an issue for questions
- Join discussions in issues/PRs
- Check existing issues first
- Be respectful and constructive

## License

By contributing, you agree that your contributions will be licensed under the MIT License.

---

Previous: [Extending](extending.md) · Back to index: [Docs index](README.md)
