using IdentityFold.Core.Entities;
using IdentityFold.Core.Interfaces.Repositories;
using IdentityFold.Core.Interfaces.Services;

namespace IdentityFold.Core.Services;

public class PermissionService : IPermissionService
{
    private readonly IPermissionRepository _permRepo;
    public PermissionService(IPermissionRepository permRepo) => _permRepo = permRepo;

    public async Task<IReadOnlyList<Permission>> GetUserPermissionsAsync(long userId)
    {
        var perms = await _permRepo.ListByUserAsync(userId);
        return perms.AsReadOnly();
    }

    public async Task<IReadOnlyList<string>> GetUserPermissionCodesAsync(long userId)
    {
        var perms = await _permRepo.ListByUserAsync(userId);
        return perms.Select(p => p.Code).ToList().AsReadOnly();
    }

    public async Task<bool> HasPermissionAsync(long userId, string permissionCode)
    {
        var codes = await GetUserPermissionCodesAsync(userId);
        return codes.Contains(permissionCode);
    }
}
