using IdentityFold.Core.Entities;

namespace IdentityFold.Core.Interfaces.Services;

public interface IPermissionService
{
    Task<IReadOnlyList<Permission>> GetUserPermissionsAsync(long userId);
    Task<IReadOnlyList<string>> GetUserPermissionCodesAsync(long userId);
    Task<bool> HasPermissionAsync(long userId, string permissionCode);
}
