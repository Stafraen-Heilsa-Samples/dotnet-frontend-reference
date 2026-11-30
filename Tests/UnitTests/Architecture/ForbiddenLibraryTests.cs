using Directorate.Health.Library.UnitTestFramework;
using FluentAssertions;
using Xunit;

namespace Directorate.Health.AuthorizationUI.Tests.UnitTests.Architecture;

public class ForbiddenLibraryTests
{
    [Theory]
    [InlineData("AutoMapper", "promotes bad coding practices, lower unit-test coverage")]
    [InlineData("Swashbuckle", "is obsolete, superseded by built in .NET features")]
    public void Packages_ThatAreNotAllowed_BecauseThePromoteCodeSmellandBadCodingPractices(string packageName, string banReasons)
    {
        var projects = SolutionExtensions.GetProjects();
        foreach (var project in projects)
        {
            var hasPackageName = project.GetPackageReferences().Any(x => x.ItemName.Contains(packageName, StringComparison.OrdinalIgnoreCase));
            hasPackageName.Should().BeFalse($"nuget package '{packageName}' is not allowed in project '{project.Name}' beacause it {banReasons}");
        }
    }
}
