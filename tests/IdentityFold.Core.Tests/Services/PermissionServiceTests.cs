using FluentAssertions;
using IdentityFold.Core.Entities;
using IdentityFold.Core.Interfaces.Repositories;
using IdentityFold.Core.Services;
using NSubstitute;

namespace IdentityFold.Core.Tests.Services;

public class PermissionServiceTests
{
    private readonly IPermissionRepository _permRepo = Substitute.For<IPermissionRepository>();
    private readonly PermissionService _sut;

    public PermissionServiceTests() => _sut = new PermissionService(_permRepo);

    [Fact]
    public async Task GetUserPermissions_ReturnsRepoResult()
    {
        var expected = new List<Permission>
        {
            new() { Id = 1, Code = "users:read", Resource = "users", Action = "read" },
            new() { Id = 2, Code = "users:write", Resource = "users", Action = "write" }
        };
        _permRepo.ListByUserAsync(1L).Returns(expected);

        var result = await _sut.GetUserPermissionsAsync(1L);

        result.Should().BeEquivalentTo(expected);
    }

    [Fact]
    public async Task GetUserPermissionCodes_ReturnsCodesOnly()
    {
        var perms = new List<Permission>
        {
            new() { Id = 1, Code = "users:read" },
            new() { Id = 2, Code = "users:write" }
        };
        _permRepo.ListByUserAsync(1L).Returns(perms);

        var result = await _sut.GetUserPermissionCodesAsync(1L);

        result.Should().Equal("users:read", "users:write");
    }

    [Fact]
    public async Task HasPermission_WhenUserHasPermission_ReturnsTrue()
    {
        var perms = new List<Permission>
        {
            new() { Id = 1, Code = "users:read" },
            new() { Id = 2, Code = "users:write" }
        };
        _permRepo.ListByUserAsync(1L).Returns(perms);

        var result = await _sut.HasPermissionAsync(1L, "users:write");

        result.Should().BeTrue();
    }

    [Fact]
    public async Task HasPermission_WhenUserLacksPermission_ReturnsFalse()
    {
        var perms = new List<Permission>
        {
            new() { Id = 1, Code = "users:read" }
        };
        _permRepo.ListByUserAsync(1L).Returns(perms);

        var result = await _sut.HasPermissionAsync(1L, "users:write");

        result.Should().BeFalse();
    }
}
