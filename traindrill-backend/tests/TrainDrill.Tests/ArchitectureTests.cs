using System.Reflection;
using TrainDrill.Application.Abstractions;
using TrainDrill.Domain.Users;

namespace TrainDrill.Tests;

public sealed class ArchitectureTests
{
    [Fact]
    public void Domain_ReferencesOnlyTheBaseLibrary()
    {
        Assert.All(References(typeof(User).Assembly), name => Assert.StartsWith("System.", name));
    }

    [Fact]
    public void Application_ReferencesOnlyDomainAndAbstractions()
    {
        Assert.All(References(typeof(IUnitOfWork).Assembly), name => Assert.True(
            name == "TrainDrill.Domain" || name.StartsWith("System.") ||
            (name.StartsWith("Microsoft.Extensions.") && name.EndsWith(".Abstractions")),
            $"Application must not reference {name}."));
    }

    private static IEnumerable<string> References(Assembly assembly)
    {
        return assembly.GetReferencedAssemblies().Select(a => a.Name!);
    }
}
