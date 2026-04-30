using IdentityFold.Domain.Entities;

namespace IdentityFold.Application.Common.Interfaces;

public interface ISamlConfigurationRepository
{
    Task<SamlConfiguration> CreateAsync(SamlConfiguration config, CancellationToken ct = default);
    Task<SamlConfiguration?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<SamlConfiguration?> GetByApplicationIdAsync(Guid applicationId, CancellationToken ct = default);
    Task UpdateAsync(SamlConfiguration config, CancellationToken ct = default);
}

public interface ICasConfigurationRepository
{
    Task<CasConfiguration> CreateAsync(CasConfiguration config, CancellationToken ct = default);
    Task<CasConfiguration?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<CasConfiguration?> GetByApplicationIdAsync(Guid applicationId, CancellationToken ct = default);
    Task UpdateAsync(CasConfiguration config, CancellationToken ct = default);
}

public interface ILdapConfigurationRepository
{
    Task<LdapConfiguration> CreateAsync(LdapConfiguration config, CancellationToken ct = default);
    Task<LdapConfiguration?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<LdapConfiguration?> GetActiveAsync(CancellationToken ct = default);
    Task UpdateAsync(LdapConfiguration config, CancellationToken ct = default);
}

public interface IWebAuthnCredentialRepository
{
    Task<WebAuthnCredential> CreateAsync(WebAuthnCredential credential, CancellationToken ct = default);
    Task<WebAuthnCredential?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<WebAuthnCredential?> GetByCredentialIdAsync(string credentialId, CancellationToken ct = default);
    Task<List<WebAuthnCredential>> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task UpdateAsync(WebAuthnCredential credential, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}

public interface IPasswordPolicyRepository
{
    Task<PasswordPolicy> CreateAsync(PasswordPolicy policy, CancellationToken ct = default);
    Task<PasswordPolicy?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<PasswordPolicy?> GetDefaultAsync(CancellationToken ct = default);
    Task<List<PasswordPolicy>> GetAllAsync(CancellationToken ct = default);
    Task UpdateAsync(PasswordPolicy policy, CancellationToken ct = default);
}

public interface ICustomFieldRepository
{
    Task<CustomField> CreateAsync(CustomField field, CancellationToken ct = default);
    Task<CustomField?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<List<CustomField>> GetAllAsync(CancellationToken ct = default);
    Task<List<CustomField>> GetByGroupAsync(string group, CancellationToken ct = default);
    Task UpdateAsync(CustomField field, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}

public interface IUserCustomFieldValueRepository
{
    Task<UserCustomFieldValue> CreateAsync(UserCustomFieldValue value, CancellationToken ct = default);
    Task<UserCustomFieldValue?> GetAsync(Guid userId, Guid customFieldId, CancellationToken ct = default);
    Task<List<UserCustomFieldValue>> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task UpdateAsync(UserCustomFieldValue value, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}

public interface ITagRepository
{
    Task<Tag> CreateAsync(Tag tag, CancellationToken ct = default);
    Task<Tag?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<List<Tag>> GetAllAsync(CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}

public interface IUserTagRepository
{
    Task<UserTag> CreateAsync(UserTag userTag, CancellationToken ct = default);
    Task<List<UserTag>> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task<List<UserTag>> GetByTagIdAsync(Guid tagId, CancellationToken ct = default);
    Task DeleteAsync(Guid userId, Guid tagId, CancellationToken ct = default);
}

public interface IAuditLogRepository
{
    Task CreateAsync(AuditLog log, CancellationToken ct = default);
    Task<(List<AuditLog> Logs, int Total)> GetPagedAsync(int page, int pageSize, Guid? userId = null, string? action = null, CancellationToken ct = default);
}

public interface IWebhookConfigurationRepository
{
    Task<WebhookConfiguration> CreateAsync(WebhookConfiguration config, CancellationToken ct = default);
    Task<WebhookConfiguration?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<List<WebhookConfiguration>> GetAllAsync(CancellationToken ct = default);
    Task<List<WebhookConfiguration>> GetActiveByEventAsync(string eventType, CancellationToken ct = default);
    Task UpdateAsync(WebhookConfiguration config, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}

public interface IWebhookLogRepository
{
    Task CreateAsync(WebhookLog log, CancellationToken ct = default);
    Task<(List<WebhookLog> Logs, int Total)> GetPagedAsync(int page, int pageSize, Guid? webhookConfigurationId = null, CancellationToken ct = default);
}

public interface ILicenseRepository
{
    Task<License> CreateAsync(License license, CancellationToken ct = default);
    Task<License?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<License?> GetByLicenseKeyAsync(string licenseKey, CancellationToken ct = default);
    Task<License?> GetActiveAsync(CancellationToken ct = default);
    Task UpdateAsync(License license, CancellationToken ct = default);
}
