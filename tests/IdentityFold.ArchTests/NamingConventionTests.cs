using FluentAssertions;
using NetArchTest.Rules;
using Xunit;

namespace IdentityFold.ArchTests;

public class NamingConventionTests
{
    [Fact]
    public void Domain_Entities_Should_Be_In_Entities_Namespace()
    {
        var domainAssembly = typeof(IdentityFold.Domain.Entities.User).Assembly;

        var result = Types.InAssembly(domainAssembly)
            .That()
            .ResideInNamespace("IdentityFold.Domain.Entities")
            .Should()
            .BePublic()
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Interfaces_Should_StartWith_I()
    {
        var applicationAssembly = typeof(IdentityFold.Application.Common.Interfaces.ICacheProvider).Assembly;

        var result = Types.InAssembly(applicationAssembly)
            .That()
            .AreInterfaces()
            .Should()
            .HaveNameStartingWith("I")
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }
}
