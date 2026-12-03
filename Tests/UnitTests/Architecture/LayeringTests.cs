using Directorate.Health.Library.UnitTestFramework;
using FluentAssertions;
using Xunit;

namespace Directorate.Health.AuthorizationUI.Tests.UnitTests.Architecture;


public class LayeringTests
{
    [Fact]
    public void Client_MustNever_ReferenceRepositoriesDirectly()
    {
        NoProjects.In("/Clients/").MayReference("/Repositories/");
    }

    [Fact]
    public void Pages_MustNever_ReferenceRepositoriesDirectly()
    {
        NoProjects.In("/Pages/").MayReference("/Repositories/");
    }

    [Fact]
    public void Pages_MustOnlyBe_ReferencedByClients()
    {
        OnlyProjects.In("/Clients/").MayReference("/Pages/");
    }

    [Fact]
    public void Repositories_MustOnlyBe_ReferencedByManagers()
    {
        OnlyProjects.In("/Managers/").MayReference("/Repositories/");
    }

    [Theory]
    [InlineData("/Clients/")]
    [InlineData("/Pages/")]
    [InlineData("/Managers/")]
    [InlineData("/Services/")]
    [InlineData("/Repositories/")]
    [InlineData("/DependencyInjection/")]
    public void Core_MustNever_ReferenceOuterLayers(string outerLayer)
    {
        NoProjects.In("/Core/").MayReference(outerLayer);
    }

    [Theory]
    [InlineData("/Clients/")]
    [InlineData("/Pages/")]
    public void Managers_MustNever_ReferenceClientsOrPages(string outerLayer)
    {
        NoProjects.In("/Managers/").MayReference(outerLayer);
    }

    internal class NoProjects
    {
        private string projectsInFolder;

        private NoProjects(string projectsInFolder)
        {
            this.projectsInFolder = projectsInFolder?.Replace('/', Path.DirectorySeparatorChar);
        }

        public static NoProjects In(string folder)
        {
            return new NoProjects(folder);
        }

        public void MayReference(string pathSegment)
        {
            pathSegment = pathSegment?.Replace('/', Path.DirectorySeparatorChar);
            var projects = SolutionExtensions.GetProjects(projectsInFolder);
            projects.Should().NotBeEmpty();

            // Check if any of the projects contain project links
            foreach (var project in projects)
            {
                var projectReferences = project.GetProjectReferences();
                foreach (var projectReference in projectReferences)
                {
                    projectReference.Include.Should().NotContain(pathSegment, $"projects under \"{projectsInFolder}\" must not reference projects in \"{pathSegment}\" directly, please fix this in  \"{project.FullPath}\"");
                }
            }
        }
    }

    internal class OnlyProjects
    {
        private string projectsInFolder;

        private OnlyProjects(string projectsInFolder)
        {
            this.projectsInFolder = projectsInFolder?.Replace('/', Path.DirectorySeparatorChar);
        }

        public static OnlyProjects In(string folder)
        {
            return new OnlyProjects(folder);
        }

        public void MayReference(string pathSegment)
        {
            pathSegment = pathSegment?.Replace('/', Path.DirectorySeparatorChar);
            var projects = SolutionExtensions.GetProjects();
            projects.Should().NotBeEmpty();

            // Check if any projects not under the allowed path reference the projects in question
            foreach (var project in projects)
            {
                // Exclude projects that are allowed to reference and projects within the pathsegment from the check
                if (project.FullPath.Contains(projectsInFolder) || project.FullPath.Contains(pathSegment))
                {
                    continue;
                }

                var projectReferences = project.GetProjectReferences();
                foreach (var projectReference in projectReferences)
                {
                    projectReference.Include.Should().NotContain(pathSegment, $"projects under \"{projectsInFolder}\" must not reference projects in \"{pathSegment}\" directly, please fix this in  \"{project.FullPath}\"");
                }
            }
        }
}
}
