using IdentityFold.Core.Enums;

namespace IdentityFold.Core.Interfaces.Services;

public interface ILicenseService
{
    Edition GetCurrentEdition();
    bool IsFeatureEnabled(Feature feature);
}
