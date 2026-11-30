using Directorate.Health.Library.UnitTestFramework;
using FluentAssertions;
using Xunit;

namespace Directorate.Health.AuthorizationUI.Tests.UnitTests.Architecture;

public class ProjectReferencesTests
{
    [Theory]
    [InlineData("Library.FastEndpoints", "FastEndpoints")]
    [InlineData("Library.Prometheus", "prometheus-net")]
    [InlineData("Library.Serilog", "Serilog", "Serilog.Sinks.")] // We allow projects to import their own Sink configurations however
    public void InfrastructureLibraries_ShouldBeReferencedByProjects_AndNotExternalLibrariesDirectly(string infrastructureProjectName, string packagePrefix, string excludingPrefix = null)
    {
        // Find all projects, except the infrastructure project being tested
        var projects = SolutionExtensions.GetProjects().Where(x=>!x.Name.Contains(infrastructureProjectName));
        foreach (var project in projects)
        {
            var packageReferences = project.GetPackageReferences()
                                           .Select(x => x.ItemName)
                                           .Where(x => x.Contains(packagePrefix, StringComparison.OrdinalIgnoreCase) &&
                                                       !x.Contains(infrastructureProjectName, StringComparison.OrdinalIgnoreCase) &&
                                                       !x.StartsWith(excludingPrefix, StringComparison.OrdinalIgnoreCase));

            // None of these projects should contain a package reference with the packagePrefix but only include reference to the infrastructure library
            packageReferences.Should().BeEmpty($"Project {project.Name} should include project {infrastructureProjectName} and not include direct references to {packagePrefix} libraries");
        }
    }

    [Fact]
    public void ProjectFiles_MustNotInclude_ReferencesToLocalDotNetSDKInstallations()
    {
        var projects = SolutionExtensions.GetProjects();
        foreach (var project in projects)
        {
            var projectItems = project.Items.Where(x => x.ItemType == "Reference");
            projectItems.Should().BeEmpty($"local references are not allowed, fix '{project.Name}', it contains one or more local SDK framework references on the form <Reference Include=\"...\"> which are not allowed in project files (they cause issues in CI systems). Expected none to be found");
        }
    }

    [Fact]
    public void ProjectFiles_MustNotInclude_HintPathsForReferences()
    {
        var projects = SolutionExtensions.GetProjects();
        foreach (var project in projects)
        {
            var containsHintPath = project.ProjectXml.ToString().Contains("<HintPath>", StringComparison.OrdinalIgnoreCase);
            containsHintPath.Should().BeFalse($"local hintpaths are not allowed, fix '{project.Name}', it contains at least one <HintPath> element that points to a local SDK framework installation, these are not allowed as they cause issues on other developer machines and CI pipelines. Expected False");
        }
    }
}
