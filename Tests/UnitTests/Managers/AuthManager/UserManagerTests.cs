using Directorate.Health.Authorization.Contracts.Authorization.Roles;
using Directorate.Health.Authorization.Contracts.Authorization.Users;
using Directorate.Health.AuthorizationUI.Core.Providers.Interfaces.Providers;
using Directorate.Health.AuthorizationUI.DataAccess.AuthorizationServiceApiAccess.Auth.Interfaces;
using Directorate.Health.AuthorizationUI.Managers.AuthManager;
using FluentAssertions;
using Moq;
using Xunit;

namespace Directorate.Health.AuthorizationUI.Tests.UnitTests.Managers.AuthManager;

public class UserManagerTests
{
    [Theory]
    [InlineData("010130-2989", "0101302989")]
    [InlineData("0101302989", "0101302989")]
    [InlineData(" 010130 2989 ", "0101302989")]
    public async Task CreateUserAsync_NationalIdWithFormatting_IsSentAsDigitsOnly(string enteredNationalId, string expectedNationalId)
    {
        // Setup
        var mockUserApiAccess = new Mock<IUserApiAccess>();
        mockUserApiAccess.Setup(x => x.CreateUserAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<bool>(), It.IsAny<string?>(), It.IsAny<UserRole[]>()))
                         .ReturnsAsync(new User { Id = 1, NationalId = expectedNationalId });

        // Test
        var underTest = new UserManager(mockUserApiAccess.Object, SetupAuthenticatedUserProvider().Object);
        var observed = await underTest.CreateUserAsync(enteredNationalId, "Test User", "test@example.is", true, []);

        // Verify
        observed.Should().NotBeNull();
        mockUserApiAccess.Verify(x => x.CreateUserAsync(expectedNationalId, "Test User", "test@example.is", true, "tester", It.IsAny<UserRole[]>()), Times.Once);
        mockUserApiAccess.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData("010130-2989", "0101302989")]
    [InlineData("0101302989", "0101302989")]
    [InlineData(null, null)]
    public async Task UpdateUserAsync_NationalIdWithFormatting_IsSentAsDigitsOnly(string? enteredNationalId, string? expectedNationalId)
    {
        // Setup
        var mockUserApiAccess = new Mock<IUserApiAccess>();
        mockUserApiAccess.Setup(x => x.UpdateUserAsync(It.IsAny<long>(), It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<bool?>(), It.IsAny<string?>(), It.IsAny<UserRole[]?>()))
                         .ReturnsAsync(new User { Id = 1, NationalId = "0101302989" });

        // Test
        var underTest = new UserManager(mockUserApiAccess.Object, SetupAuthenticatedUserProvider().Object);
        var observed = await underTest.UpdateUserAsync(new User { Id = 1, NationalId = enteredNationalId }, []);

        // Verify
        observed.Should().NotBeNull();
        mockUserApiAccess.Verify(x => x.UpdateUserAsync(1, It.Is<string?>(a => a == expectedNationalId), It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<bool?>(), "tester", It.IsAny<UserRole[]?>()), Times.Once);
        mockUserApiAccess.VerifyNoOtherCalls();
    }

    private static Mock<IAuthenticatedUserProvider> SetupAuthenticatedUserProvider()
    {
        var mockAuthenticatedUserProvider = new Mock<IAuthenticatedUserProvider>();
        mockAuthenticatedUserProvider.Setup(x => x.UserName).Returns("tester");
        return mockAuthenticatedUserProvider;
    }
}
