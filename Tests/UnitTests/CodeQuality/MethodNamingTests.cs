using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using FluentAssertions;
using Xunit;

namespace Directorate.Health.AuthorizationUI.Tests.UnitTests.CodeQuality;

public class MethodNamingTests
{
    [Fact]
    public void AwaitableFunctions_MustHaveName_ThatEndsWithAsync()
    {
        // Only load our custom types and not testing libraries
        var allTypes = Directorate.Health.Library.UnitTestFramework.AssemblyExtensions.LoadedSolutionTypes.Value;

        foreach (var type in allTypes)
        {
            // See https://stackoverflow.com/a/50205807/26773106 for a way to get all AWAITABLE methods
            // Note: We omit static void main functions (they are an entry point and a special case)
            var allAwaitableMethods = type.GetMethods().Where(method => method.ReturnType.GetMethod(nameof(Task.GetAwaiter)) != null && method is not { Name: "Main", IsStatic: true });

            foreach (var awaitableMethod in allAwaitableMethods)
            {
                awaitableMethod.Name.Should().EndWith("Async", $"all awaitable method names must end with 'Async', please review {type.FullName}");
            }
        }
    }

    [Fact]
    public void FunctionsReturningBoolean_MustNotHaveName_ThatStartsWithIS()
    {
        // Only load our custom types and not testing libraries
        var allTypes = Directorate.Health.Library.UnitTestFramework.AssemblyExtensions.LoadedSolutionTypes.Value;

        foreach (var type in allTypes)
        {
            // Omit all types that are excluded from code coverage
            if (type.GetCustomAttribute<ExcludeFromCodeCoverageAttribute>() != null)
            {
                continue;
            }

            var allMethodsReturningBoolean = type.GetMethods()
                                                 .Where(method => method.ReturnType == typeof(bool) || method.ReturnType == typeof(Boolean) )
                                                 .Where(method => method.GetBaseDefinition().DeclaringType == type && !method.IsAbstract); // Exclude all methods that are overriding functionality from a base class, i.e. if the function name is dictated from inheritance

            foreach (var method in allMethodsReturningBoolean)
            {
                method.Name.Should().NotStartWith("Is", $"boolean method names should not start with the string 'Is' followed by a capital letter, please review {type.FullName}");
            }
        }
    }
}
