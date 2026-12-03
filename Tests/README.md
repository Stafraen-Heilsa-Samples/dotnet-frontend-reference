# Tests - Unit Tests

This folder contains the test projects for the application. In the Onion Architecture, tests are considered an external concern that validates the behavior of all layers. The primary focus is on unit tests for the Managers layer, which contains the core business logic.

## Place in Onion Architecture

The Tests layer sits outside the Onion Architecture rings as an external concern. It has visibility into all layers and is responsible for:

- Unit testing business logic in the Managers layer
- Testing data transformations and validation logic
- Mocking dependencies to isolate units under test
- Verifying correct behavior of providers and utilities

## Relationship to Other Layers

The Tests layer has the following relationships:

- **Managers** - Primary target for unit tests; business logic validation
- **Core** - Tests providers and configuration utilities
- **Services** - Tests validators and cross-cutting services
- **Repositories** - May test data transformation logic (not HTTP calls)

The Tests layer should not test the Pages or Clients layers directly, as these are better suited for integration or end-to-end testing.

## Internal Libraries Used in This Layer

| Package | Description |
|---------|-------------|
| Directorate.Health.Library.UnitTestFramework | Base implementations and utilities for unit tests written using xUnit and Moq, providing common test patterns and helpers |

## Structure

The Tests folder contains unit test projects organized by the layer being tested:

```
Tests/
├── Directory.Build.props           # Test-specific build configuration
└── UnitTests/
    ├── UnitTests.csproj            # Test project file
    ├── Managers/
    │   ├── AuthManager/
    │   │   ├── UserManagerTests.cs
    │   │   ├── RoleManagerTests.cs
    │   │   └── ApplicationManagerTests.cs
    │   └── ApikeyManager/
    │       ├── ApikeySearchManagerTests.cs
    │       └── ApikeyEditorManagerTests.cs
    ├── Core/
    │   └── Providers/
    │       ├── SessionProviderTests.cs
    │       └── AuthenticatedUserProviderTests.cs
    └── Services/
        └── Validators/
            └── CreateUserRequestValidatorTests.cs
```

### Directory.Build.props

The Tests folder has its own Directory.Build.props that overrides the solution-level settings:

```xml
<Project>
    <PropertyGroup>
        <IsTestProject>true</IsTestProject>
    </PropertyGroup>
</Project>
```

### Test Project Configuration

The UnitTests.csproj includes the necessary test frameworks and mocking libraries:

```xml
<ItemGroup>
    <PackageReference Include="coverlet.collector" Version="6.0.4" />
    <PackageReference Include="coverlet.msbuild" Version="6.0.4" />
    <PackageReference Include="Directorate.Health.Library.UnitTestFramework" Version="2025.11.18.932" />
    <PackageReference Include="FluentAssertions" Version="7.2.0" />
    <PackageReference Include="Moq" Version="4.20.72" />
    <PackageReference Include="xunit" Version="2.9.3" />
    <PackageReference Include="xunit.runner.visualstudio" Version="3.1.5" />
</ItemGroup>
```

### Unit Test Pattern

Unit tests follow the Arrange-Act-Assert pattern with Moq for mocking:

```csharp
public class UserManagerTests
{
    private readonly Mock<IUserApiAccess> _userApiAccessMock;
    private readonly Mock<IAuthenticatedUserProvider> _authenticatedUserProviderMock;
    private readonly UserManager _sut;

    public UserManagerTests()
    {
        _userApiAccessMock = new Mock<IUserApiAccess>();
        _authenticatedUserProviderMock = new Mock<IAuthenticatedUserProvider>();
        _sut = new UserManager(
            _userApiAccessMock.Object,
            _authenticatedUserProviderMock.Object);
    }

    [Fact]
    public async Task UpdateUserAsync_ShouldPopulateAuditFields()
    {
        // Arrange
        var user = new User { Id = 1, NationalId = "0101302989" };
        var roles = Array.Empty<UserRole>();
        _authenticatedUserProviderMock
            .Setup(x => x.UserName)
            .Returns("test-user");
        _userApiAccessMock
            .Setup(x => x.UpdateUserAsync(
                It.IsAny<long>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<bool>(),
                It.IsAny<string>(),
                It.IsAny<UserRole[]>()))
            .ReturnsAsync(user);

        // Act
        var result = await _sut.UpdateUserAsync(user, roles);

        // Assert
        _userApiAccessMock.Verify(x => x.UpdateUserAsync(
            user.Id,
            user.NationalId,
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<bool>(),
            "test-user",  // Verify audit field was populated
            roles), Times.Once);
    }
}
```

### FluentAssertions

Use FluentAssertions for readable assertions:

```csharp
result.Should().NotBeNull();
result.Id.Should().Be(expectedId);
result.Roles.Should().HaveCount(3);
result.Roles.Should().Contain(r => r.Name == "Administrator");
```

## Do's and Don'ts

### Do's

- Focus unit tests on the Managers layer where business logic resides
- Use Moq to mock dependencies and isolate units under test
- Follow the Arrange-Act-Assert pattern for clear test structure
- Use FluentAssertions for readable, expressive assertions
- Test edge cases and error conditions, not just happy paths
- Use meaningful test method names that describe the scenario
- Configure code coverage collection with Coverlet
- Run tests as part of the CI/CD pipeline

### Don'ts

- Don't test private methods directly; test through public interfaces
- Don't test framework code (ASP.NET, Entity Framework, etc.)
- Don't write tests that depend on external services or databases
- Don't skip testing error handling and exception scenarios
- Don't use magic numbers; use constants or clearly named variables
- Don't create tests that are brittle or dependent on implementation details
- Don't forget to verify mock interactions when testing orchestration logic
