using IdentityFold.Core.Enums;
using IdentityFold.Core.Interfaces.Services;

namespace IdentityFold.Infrastructure.License;

public class CommunityLicenseService : ILicenseService
{
    public Edition GetCurrentEdition() => Edition.Community;
    public bool IsFeatureEnabled(Feature feature) => false;
}
