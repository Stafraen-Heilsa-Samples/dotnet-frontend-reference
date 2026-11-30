using System.Reflection;
using FluentAssertions;
using Xunit;

namespace Directorate.Health.AuthorizationUI.Tests.UnitTests.CodeQuality;

/// <summary>
/// Verifies that all validators in the system inherit from <c>FluentValidation.AbstractValidator&lt;T&gt;</c>.
/// This is a Razor Pages UI project and does not use FastEndpoints, so <c>AbstractValidator&lt;T&gt;</c> is the correct base class.
/// </summary>
public class ValidatorTypeTests
{
    [Fact]
    public void Validators_MustInherit_FluentValidationAbstractValidator()
    {
        var ourAssemblyNamespace = string.Join(".", Assembly.GetExecutingAssembly().FullName?.Split('.').Take(2).ToArray()!);
        var allAssemblies = Directorate.Health.Library.UnitTestFramework.AssemblyExtensions.LoadedAssemblies.Value;
        // Check every type that looks like a validator to see if they inherit from the FluentValidation library
        foreach (var assembly in allAssemblies.Where(r => r.FullName.StartsWith(ourAssemblyNamespace)))
        {
            var allTypes = assembly.GetExportedTypes();
            foreach (var type in allTypes.Where(x => x.Name.EndsWith("Validator") && x.BaseType != null && !string.IsNullOrEmpty(x.BaseType.FullName)))
            {
                type.BaseType.FullName.Should().StartWith("FluentValidation.AbstractValidator", $"all validators in this Razor Pages UI project must inherit AbstractValidator<T> from FluentValidation (type: {type.FullName})");
            }
        }
    }
}
