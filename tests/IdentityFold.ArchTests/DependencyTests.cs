using FluentAssertions;
using NetArchTest.Rules;
using Xunit;

namespace IdentityFold.ArchTests;

public class DependencyTests
{
    [Fact]
    public void Domain_Should_Not_Depend_On_Application()
    {
        var domainAssembly = typeof(IdentityFold.Domain.Entities.User).Assembly;
        var applicationAssembly = typeof(IdentityFold.Application.Common.Models.Result).Assembly;

        var result = Types.InAssembly(domainAssembly)
            .ShouldNot()
            .HaveDependencyOn(applicationAssembly.GetName().Name)
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Domain_Should_Not_Depend_On_Infrastructure()
    {
        var domainAssembly = typeof(IdentityFold.Domain.Entities.User).Assembly;

        var result = Types.InAssembly(domainAssembly)
            .ShouldNot()
            .HaveDependencyOn("IdentityFold.Infrastructure")
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Application_Should_Not_Depend_On_Admin_Or_Api()
    {
        var applicationAssembly = typeof(IdentityFold.Application.Common.Models.Result).Assembly;

        var result = Types.InAssembly(applicationAssembly)
            .ShouldNot()
            .HaveDependencyOn("IdentityFold.Admin")
            .Or()
            .HaveDependencyOn("IdentityFold.Api")
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }
}
