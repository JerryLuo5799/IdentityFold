using FluentAssertions;
using IdentityFold.Application.Features.Users;
using Xunit;

namespace IdentityFold.UnitTests.Application;

public class GetUserTests
{
    [Fact]
    public void Query_Should_BeValid()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var query = new GetUser.Query(userId);

        // Assert
        query.Id.Should().Be(userId);
    }

    [Fact]
    public void ListQuery_Should_BeValid()
    {
        // Arrange
        var query = new ListUsers.Query(1, 10, "test");

        // Assert
        query.Page.Should().Be(1);
        query.PageSize.Should().Be(10);
        query.Keyword.Should().Be("test");
    }
}
