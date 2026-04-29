namespace IdentityFold.Domain.Interfaces;

public interface ILicenseService
{
    bool IsFeatureEnabled(Feature feature);
    LicenseTier GetCurrentTier();
}

public enum Feature
{
    Saml,
    Cas,
    Ldap,
    WebAuthn,
    CustomFields,
    MatrixOrganization,
    AuditLogs,
    ApprovalWorkflow
}

public enum LicenseTier
{
    Community,
    Professional,
    Enterprise,
    Private
}
