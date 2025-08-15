# Installation

FluentUnions is available as a NuGet package and can be easily added to your .NET projects.

## Requirements

- **.NET 9.0** or later
- **C# 13.0** or later

## Installing FluentUnions

### Package Manager Console

```powershell
Install-Package FluentUnions
```

### .NET CLI

```bash
dotnet add package FluentUnions
```

### PackageReference

Add the following to your `.csproj` file:

```xml
<ItemGroup>
  <PackageReference Include="FluentUnions" Version="2.1.0" />
</ItemGroup>
```

## Optional Packages

### FluentUnions.AwesomeAssertions

Integrates with testing AwesomeAssertions library to provide fluent assertions for testing with FluentUnions:

```bash
dotnet add package FluentUnions.AwesomeAssertions
```

Usage example:

```csharp
// xUnit + FluentUnions.AwesomeAssertions
result.Should().BeSuccess().AndValue.Should().Be(42);
option.Should().BeSome().AndValue.Should().BeGreaterThan(0);
```

## Verifying Installation

Create a simple test file to verify FluentUnions is working:

```csharp
using FluentUnions;

// Test Option<T>
Option<int> some = Option.Some(42);
Option<int> none = Option<int>.None;

Console.WriteLine(some.IsSome); // True
Console.WriteLine(none.IsNone); // True

// Test Result<T>
Result<string> success = Result.Success("Hello, FluentUnions!");
Result<string> failure = Result.Failure<string>(new Error("Something went wrong"));

Console.WriteLine(success.IsSuccess); // True
Console.WriteLine(failure.IsFailure); // True
```

## Analyzer Configuration

FluentUnions includes Roslyn analyzers that help catch common mistakes. They're automatically included when you install the package.

### Configuring Analyzer Severity

You can configure analyzer rules in your `.editorconfig` file:

```ini
# FluentUnions Analyzers
[*.cs]

# FU0001: Option.Value accessed without checking IsSome
dotnet_diagnostic.FU0001.severity = warning

# FU0002: Prefer Option.None over Option.Some(null)
dotnet_diagnostic.FU0002.severity = warning

# FU0003: Option<T> compared to null
dotnet_diagnostic.FU0003.severity = warning

# FU0004: Prefer Match over if/else for Option
dotnet_diagnostic.FU0004.severity = suggestion

# FU0005: Missing Option Some case handler
dotnet_diagnostic.FU0005.severity = warning

# FU0006: Missing Option None case handler
dotnet_diagnostic.FU0006.severity = warning

# FU0007: Do not access FilterBuilder properties directly
dotnet_diagnostic.FU0007.severity = error

# FU0008: Option.None should not be assigned to type Option
dotnet_diagnostic.FU0008.severity = warning

# FU0101: Result.Value accessed without checking IsSuccess
dotnet_diagnostic.FU0101.severity = warning

# FU0102: Result.Error accessed without checking IsFailure
dotnet_diagnostic.FU0102.severity = warning

# FU0103: Prefer Match over if/else for Result
dotnet_diagnostic.FU0103.severity = suggestion

# FU0104: Missing Result Success case handler
dotnet_diagnostic.FU0104.severity = warning

# FU0105: Missing Result Failure case handler
dotnet_diagnostic.FU0105.severity = warning

# FU0106: Do not access EnsureBuilder properties directly
dotnet_diagnostic.FU0106.severity = error
```

### Suppressing Analyzers

If you need to suppress a specific warning:

```csharp
#pragma warning disable FU0001
var value = option.Value; // I know what I'm doing
#pragma warning restore FU0001
```

Or suppress for an entire file:

```csharp
#pragma warning disable FU0001
```

## Global Usings

For convenience, you might want to add FluentUnions to your global usings:

```csharp
// In GlobalUsings.cs or any .cs file
global using FluentUnions;
```

## Source Generator Configuration

FluentUnions uses source generators for performance optimizations. They work automatically, but you can verify they're running by checking the generated files in your IDE's solution explorer under:

```
YourProject
├── Dependencies
│   └── Analyzers
│       └── FluentUnions.Generators
│           └── [Generated files appear here]
```

## Troubleshooting Installation

### Package Not Found

If the package isn't found, ensure you're using a NuGet source that includes nuget.org:

```bash
dotnet nuget list source
```

Add nuget.org if missing:

```bash
dotnet nuget add source https://api.nuget.org/v3/index.json -n nuget.org
```

### Analyzer Not Working

If analyzers aren't showing warnings:

1. Restart your IDE
2. Clean and rebuild your solution
3. Ensure analyzers are enabled in your project:

```xml
<PropertyGroup>
  <EnableNETAnalyzers>true</EnableNETAnalyzers>
  <AnalysisMode>All</AnalysisMode>
</PropertyGroup>
```

### IntelliSense Issues

If IntelliSense isn't showing FluentUnions methods:

1. Close and reopen your solution
2. Delete `.vs`, `bin`, and `obj` folders
3. Restore packages: `dotnet restore`
4. Rebuild: `dotnet build`

## Next Steps

Now that you have FluentUnions installed, check out the [Quick Start Guide](./quick-start.md) to learn the basics!
