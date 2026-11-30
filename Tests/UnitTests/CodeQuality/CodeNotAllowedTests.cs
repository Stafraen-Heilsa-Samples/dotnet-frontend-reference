using Directorate.Health.Library.UnitTestFramework;
using FluentAssertions;
using Xunit;

namespace Directorate.Health.AuthorizationUI.Tests.UnitTests.CodeQuality;

public class CodeNotAllowedTests
{
    [Theory]
    [InlineData("Console.Writeline")]
    public void ThisCode_ShouldNot_BeUsedInTheSource(string codeFragment)
    {
        // Find all code files in the solution,
        var allCsharpFiles = SolutionExtensions.GetSolutionDirectory()
                                               .GetFiles("*.cs", SearchOption.AllDirectories);

        // Scan all code files and check if they contain the code fragment in question
        foreach (var csharpFile in allCsharpFiles)
        {
            if (csharpFile.FullName.Contains($"bin{Path.DirectorySeparatorChar}", StringComparison.OrdinalIgnoreCase) ||
                csharpFile.FullName.Contains($"{Path.DirectorySeparatorChar}Tests{Path.DirectorySeparatorChar}", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var contents = File.ReadAllText(csharpFile.FullName);
            contents.Should().NotContainEquivalentOf(codeFragment, $"its usage leads to poor code quality and maintainability, review file '{csharpFile.FullName}'");
        }
    }
}
