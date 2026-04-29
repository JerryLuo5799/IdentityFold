using IdentityFold.Domain.Interfaces;

namespace IdentityFold.Infrastructure.Services;

public class LicenseService : ILicenseService
{
    public LicenseTier GetCurrentTier()
    {
        // Default to Community edition
        return LicenseTier.Community;
    }

    public bool IsFeatureEnabled(Feature feature)
    {
        // Community edition - only basic features enabled
        return feature switch
        {
            Feature.Saml => false,
            Feature.Cas => false,
            Feature.Ldap => false,
            Feature.WebAuthn => false,
            Feature.CustomFields => false,
            Feature.MatrixOrganization => false,
            Feature.AuditLogs => false,
            Feature.ApprovalWorkflow => false,
            _ => false
        };
    }
}
