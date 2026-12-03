# Development Guide

This document provides practical information for setting up a local development environment, running the application, and following development best practices.

## Prerequisites

Before starting development, ensure you have the following installed:

### Required Software

**.NET 10.0 SDK**: The application targets .NET 10.0. Download from the official Microsoft website or use a version manager.

```bash
# Verify installation
dotnet --version
# Should output 10.0.x
```

**Git**: For version control. Configure your user name and email:

```bash
git config --global user.name "Your Name"
git config --global user.email "your.email@example.com"
```

**IDE**: Visual Studio 2022, Visual Studio Code with C# extension, or JetBrains Rider.

### Optional Software

**Docker**: For running the Authorization Service locally or testing containerized builds.

**Azure Data Studio or SQL Server Management Studio**: For database inspection if needed.

## Getting Started

### Clone the Repository

```bash
git clone https://github.com/Stafraen-Heilsa/<your-repo>.git
cd authorization-ui-web
```

### Restore Dependencies

```bash
dotnet restore
```

### Build the Solution

```bash
dotnet build
```

### Run Tests

```bash
dotnet test
```

## Configuration for Local Development

### Create Override Configuration

Create `appsettings.override.json` in the `Clients/AuthorizationWebClient/` directory:

```bash
cp Clients/AuthorizationWebClient/appsettings.json Clients/AuthorizationWebClient/appsettings.override.json
```

Edit `appsettings.override.json` with your local settings. This file is gitignored and will not be committed.

### Configure User Secrets

For sensitive values like the Island.is client secret, use .NET User Secrets:

```bash
cd Clients/AuthorizationWebClient
dotnet user-secrets init
dotnet user-secrets set "Island:ClientSecret" "your-client-secret"
```

The User Secrets ID is `Directorate.Health.AuthorizationWebUI`.

### Configure Authorization Service Connection

Update the `AuthorizationService` section in your override configuration:

```json
{
  "AuthorizationService": {
    "BaseAddress": "https://your-auth-service-url/",
    "TimeoutSec": 300,
    "Authorization": "your-api-key-if-needed"
  }
}
```

For local development, you may need to run the auth-service locally or connect to a development environment.

### Configure Island.is Authentication

For local development, you can either:

1. **Use the Island.is test environment**: Configure the Island section with test environment URLs and credentials.

2. **Bypass authentication for development**: Create a development-only authentication bypass (not recommended for production-like testing).

## Running the Application

### Using the .NET CLI

```bash
cd Clients/AuthorizationWebClient
dotnet run
```

The application will start on `https://localhost:7069` (or the configured port).

### Using Visual Studio

1. Open `AuthorizationWebUI.sln`
2. Set `AuthorizationWebClient` as the startup project
3. Press F5 to run with debugging

### Using Visual Studio Code

1. Open the repository folder
2. Install the C# extension
3. Press F5 and select ".NET Core Launch (web)"

## Development Workflow

### Creating a Feature Branch

```bash
git checkout main
git pull origin main
git checkout -b feature/your-feature-name
```

### Making Changes

1. Make your code changes
2. Build to check for compilation errors: `dotnet build`
3. Run tests: `dotnet test`
4. Check code style: The build will report StyleCop and analyzer warnings

### Committing Changes

```bash
git add <files>
git commit -m "Description of changes"
```

Follow conventional commit messages:
- `feat:` for new features
- `fix:` for bug fixes
- `docs:` for documentation changes
- `refactor:` for code refactoring
- `test:` for test changes

### Creating a Pull Request

1. Push your branch: `git push origin feature/your-feature-name`
2. Create a PR on GitHub
3. Wait for CI checks to pass
4. Request review from team members

## Code Style and Standards

### Code Analyzers

The solution uses multiple code analyzers:

- **StyleCop.Analyzers**: Enforces code style rules
- **SonarAnalyzer.CSharp**: Detects code quality issues
- **Microsoft.CodeAnalysis.NetAnalyzers**: .NET best practices

### Warning Treatment

- **Debug builds**: Warnings are not treated as errors (for development convenience)
- **Release builds**: Warnings are treated as errors (enforced in CI)

### Documentation Requirements

All public APIs must have XML documentation:

```csharp
/// <summary>
/// Gets a user by their unique identifier.
/// </summary>
/// <param name="id">The user's unique identifier.</param>
/// <returns>The user if found; otherwise, null.</returns>
public async Task<User?> GetUserAsync(int id)
{
    // Implementation
}
```

### Naming Conventions

- **Classes and Methods**: PascalCase
- **Interfaces**: IPascalCase (prefix with I)
- **Private fields**: _camelCase (prefix with underscore)
- **Parameters and local variables**: camelCase
- **Constants**: PascalCase

### File Organization

- One class per file (with exceptions for small related classes)
- File name matches the primary class name
- Organize using directives at the top, sorted alphabetically

## Testing

### Running Tests

```bash
# Run all tests
dotnet test

# Run tests with verbose output
dotnet test --logger "console;verbosity=detailed"

# Run tests with coverage
dotnet test --collect:"XPlat Code Coverage"
```

### Writing Tests

Tests are located in `Tests/UnitTests/`. Follow these patterns:

```csharp
public class UserManagerTests
{
    [Fact]
    public async Task GetUserAsync_WhenUserExists_ReturnsUser()
    {
        // Arrange
        var mockApiAccess = new Mock<IUserApiAccess>();
        mockApiAccess.Setup(x => x.GetUserAsync(1))
            .ReturnsAsync(new User { Id = 1, Email = "test@example.com" });
        
        var manager = new UserManager(
            mockApiAccess.Object, 
            Mock.Of<ILogger<UserManager>>());
        
        // Act
        var result = await manager.GetUserAsync(1);
        
        // Assert
        result.Should().NotBeNull();
        result.Email.Should().Be("test@example.com");
    }
}
```

### Test Naming Convention

Use the pattern: `MethodName_Scenario_ExpectedBehavior`

Examples:
- `GetUserAsync_WhenUserExists_ReturnsUser`
- `CreateUserAsync_WithInvalidEmail_ThrowsValidationException`
- `UpdateUserAsync_WhenUserNotFound_ThrowsResourceNotFoundException`

## Debugging

### Logging

Add logging statements to trace execution:

```csharp
_logger.LogInformation("Processing user {UserId}", userId);
_logger.LogDebug("User details: {@User}", user);
_logger.LogError(ex, "Failed to process user {UserId}", userId);
```

### Browser Developer Tools

For UI debugging:
1. Open browser developer tools (F12)
2. Check the Network tab for HTMX requests
3. Check the Console for JavaScript errors
4. Use the Elements tab to inspect rendered HTML

### HTMX Debugging

Enable HTMX logging in the browser console:

```javascript
htmx.logAll();
```

## Common Development Tasks

### Adding a New Page

1. Create the Razor Page in the appropriate area:
   ```
   Pages/AuthorizationPages/Areas/Authorization/Pages/NewPage.cshtml
   Pages/AuthorizationPages/Areas/Authorization/Pages/NewPage.cshtml.cs
   ```

2. Create the page model with necessary dependencies:
   ```csharp
   public class NewPageModel : PageModel
   {
       private readonly IYourManager _manager;
       
       public NewPageModel(IYourManager manager)
       {
           _manager = manager;
       }
       
       public async Task<IActionResult> OnGetAsync()
       {
           // Load data
           return Page();
       }
   }
   ```

3. Add localization resources if needed

### Adding a New Manager

1. Create the interface in `Managers/YourManager/Interfaces/`:
   ```csharp
   public interface IYourManager
   {
       Task<YourEntity> GetEntityAsync(int id);
   }
   ```

2. Create the implementation:
   ```csharp
   public class YourManager : IYourManager
   {
       private readonly IYourApiAccess _apiAccess;
       
       public YourManager(IYourApiAccess apiAccess)
       {
           _apiAccess = apiAccess;
       }
       
       public async Task<YourEntity> GetEntityAsync(int id)
       {
           return await _apiAccess.GetEntityAsync(id);
       }
   }
   ```

3. Register in `ServiceRegistry.cs`:
   ```csharp
   services.AddTransient<IYourManager, YourManager>();
   ```

### Adding a New API Access

1. Create the interface in `Repositories/AuthorizationServiceApiAccess/YourDomain/Interfaces/`:
   ```csharp
   public interface IYourApiAccess
   {
       Task<YourEntity> GetEntityAsync(int id);
   }
   ```

2. Create the implementation:
   ```csharp
   public class YourApiAccess : IYourApiAccess
   {
       private readonly IHttpClientFactory _httpClientFactory;
       
       public YourApiAccess(IHttpClientFactory httpClientFactory)
       {
           _httpClientFactory = httpClientFactory;
       }
       
       public async Task<YourEntity> GetEntityAsync(int id)
       {
           var client = _httpClientFactory.CreateClient(Constants.HttpClientName);
           var response = await client.GetAsync($"api/your-endpoint/{id}");
           await response.EnsureSuccessAsync();
           return await response.Content.ReadFromJsonAsync<YourEntity>();
       }
   }
   ```

3. Register in `ServiceRegistry.cs`:
   ```csharp
   services.AddTransient<IYourApiAccess, YourApiAccess>();
   ```

## Troubleshooting

### Build Errors

**Missing SDK**: Ensure .NET 10.0 SDK is installed and in your PATH.

**NuGet restore failures**: Try clearing the NuGet cache:
```bash
dotnet nuget locals all --clear
dotnet restore
```

**Analyzer errors**: Check that all analyzer packages are restored correctly.

### Runtime Errors

**Authentication failures**: Verify Island.is configuration and client secret.

**API connection failures**: Check the Authorization Service URL and ensure it's accessible.

**HTTPS certificate errors**: Trust the development certificate:
```bash
dotnet dev-certs https --trust
```

### Test Failures

**Flaky tests**: Check for async timing issues or shared state between tests.

**Mock setup issues**: Verify mock setups match the actual method signatures.

## IDE Configuration

### Visual Studio

Recommended extensions:
- CodeMaid (code cleanup)
- Productivity Power Tools

Settings:
- Enable "Format document on save"
- Configure code cleanup profile

### Visual Studio Code

Recommended extensions:
- C# (ms-dotnettools.csharp)
- C# Dev Kit (ms-dotnettools.csdevkit)
- EditorConfig for VS Code

Settings in `.vscode/settings.json`:
```json
{
  "editor.formatOnSave": true,
  "omnisharp.enableRoslynAnalyzers": true
}
```

### JetBrains Rider

Settings:
- Enable "Reformat code on save"
- Configure code style from EditorConfig

## Additional Resources

### Internal Documentation

- [Architecture](ARCHITECTURE.md) - System design overview
- [Backend Integration](BACKEND-INTEGRATION.md) - API integration details
- [Glossary](GLOSSARY.md) - Term definitions

### External Resources

- [ASP.NET Core Documentation](https://docs.microsoft.com/aspnet/core)
- [HTMX Documentation](https://htmx.org/docs/)
- [FluentValidation Documentation](https://docs.fluentvalidation.net/)
- [Serilog Documentation](https://serilog.net/)
