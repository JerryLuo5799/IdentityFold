using FreeSql;
using IdentityFold.Application.Common.Interfaces;
using IdentityFold.Domain.Entities;

namespace IdentityFold.Infrastructure.Persistence.Repositories;

public class SamlConfigurationRepository : ISamlConfigurationRepository
{
    private readonly IFreeSql _freeSql;
    public SamlConfigurationRepository(IFreeSql freeSql) => _freeSql = freeSql;

    public async Task<SamlConfiguration> CreateAsync(SamlConfiguration config, CancellationToken ct = default)
    {
        await _freeSql.Insert(config).ExecuteAffrowsAsync(ct);
        return config;
    }

    public async Task<SamlConfiguration?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _freeSql.Select<SamlConfiguration>().Where(x => x.Id == id).FirstAsync(ct);

    public async Task<SamlConfiguration?> GetByApplicationIdAsync(Guid applicationId, CancellationToken ct = default)
        => await _freeSql.Select<SamlConfiguration>().Where(x => x.ApplicationId == applicationId).FirstAsync(ct);

    public async Task UpdateAsync(SamlConfiguration config, CancellationToken ct = default)
        => await _freeSql.Update<SamlConfiguration>(config.Id).SetSource(config).ExecuteAffrowsAsync(ct);
}

public class CasConfigurationRepository : ICasConfigurationRepository
{
    private readonly IFreeSql _freeSql;
    public CasConfigurationRepository(IFreeSql freeSql) => _freeSql = freeSql;

    public async Task<CasConfiguration> CreateAsync(CasConfiguration config, CancellationToken ct = default)
    {
        await _freeSql.Insert(config).ExecuteAffrowsAsync(ct);
        return config;
    }

    public async Task<CasConfiguration?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _freeSql.Select<CasConfiguration>().Where(x => x.Id == id).FirstAsync(ct);

    public async Task<CasConfiguration?> GetByApplicationIdAsync(Guid applicationId, CancellationToken ct = default)
        => await _freeSql.Select<CasConfiguration>().Where(x => x.ApplicationId == applicationId).FirstAsync(ct);

    public async Task UpdateAsync(CasConfiguration config, CancellationToken ct = default)
        => await _freeSql.Update<CasConfiguration>(config.Id).SetSource(config).ExecuteAffrowsAsync(ct);
}

public class LdapConfigurationRepository : ILdapConfigurationRepository
{
    private readonly IFreeSql _freeSql;
    public LdapConfigurationRepository(IFreeSql freeSql) => _freeSql = freeSql;

    public async Task<LdapConfiguration> CreateAsync(LdapConfiguration config, CancellationToken ct = default)
    {
        await _freeSql.Insert(config).ExecuteAffrowsAsync(ct);
        return config;
    }

    public async Task<LdapConfiguration?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _freeSql.Select<LdapConfiguration>().Where(x => x.Id == id).FirstAsync(ct);

    public async Task<LdapConfiguration?> GetActiveAsync(CancellationToken ct = default)
        => await _freeSql.Select<LdapConfiguration>().Where(x => x.IsActive).FirstAsync(ct);

    public async Task UpdateAsync(LdapConfiguration config, CancellationToken ct = default)
        => await _freeSql.Update<LdapConfiguration>(config.Id).SetSource(config).ExecuteAffrowsAsync(ct);
}

public class WebAuthnCredentialRepository : IWebAuthnCredentialRepository
{
    private readonly IFreeSql _freeSql;
    public WebAuthnCredentialRepository(IFreeSql freeSql) => _freeSql = freeSql;

    public async Task<WebAuthnCredential> CreateAsync(WebAuthnCredential credential, CancellationToken ct = default)
    {
        await _freeSql.Insert(credential).ExecuteAffrowsAsync(ct);
        return credential;
    }

    public async Task<WebAuthnCredential?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _freeSql.Select<WebAuthnCredential>().Where(x => x.Id == id).FirstAsync(ct);

    public async Task<WebAuthnCredential?> GetByCredentialIdAsync(string credentialId, CancellationToken ct = default)
        => await _freeSql.Select<WebAuthnCredential>().Where(x => x.CredentialId == credentialId).FirstAsync(ct);

    public async Task<List<WebAuthnCredential>> GetByUserIdAsync(Guid userId, CancellationToken ct = default)
        => await _freeSql.Select<WebAuthnCredential>().Where(x => x.UserId == userId).ToListAsync(ct);

    public async Task UpdateAsync(WebAuthnCredential credential, CancellationToken ct = default)
        => await _freeSql.Update<WebAuthnCredential>(credential.Id).SetSource(credential).ExecuteAffrowsAsync(ct);

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
        => await _freeSql.Delete<WebAuthnCredential>(id).ExecuteAffrowsAsync(ct);
}

public class PasswordPolicyRepository : IPasswordPolicyRepository
{
    private readonly IFreeSql _freeSql;
    public PasswordPolicyRepository(IFreeSql freeSql) => _freeSql = freeSql;

    public async Task<PasswordPolicy> CreateAsync(PasswordPolicy policy, CancellationToken ct = default)
    {
        await _freeSql.Insert(policy).ExecuteAffrowsAsync(ct);
        return policy;
    }

    public async Task<PasswordPolicy?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _freeSql.Select<PasswordPolicy>().Where(x => x.Id == id).FirstAsync(ct);

    public async Task<PasswordPolicy?> GetDefaultAsync(CancellationToken ct = default)
        => await _freeSql.Select<PasswordPolicy>().Where(x => x.IsDefault).FirstAsync(ct);

    public async Task<List<PasswordPolicy>> GetAllAsync(CancellationToken ct = default)
        => await _freeSql.Select<PasswordPolicy>().ToListAsync(ct);

    public async Task UpdateAsync(PasswordPolicy policy, CancellationToken ct = default)
        => await _freeSql.Update<PasswordPolicy>(policy.Id).SetSource(policy).ExecuteAffrowsAsync(ct);
}

public class CustomFieldRepository : ICustomFieldRepository
{
    private readonly IFreeSql _freeSql;
    public CustomFieldRepository(IFreeSql freeSql) => _freeSql = freeSql;

    public async Task<CustomField> CreateAsync(CustomField field, CancellationToken ct = default)
    {
        await _freeSql.Insert(field).ExecuteAffrowsAsync(ct);
        return field;
    }

    public async Task<CustomField?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _freeSql.Select<CustomField>().Where(x => x.Id == id).FirstAsync(ct);

    public async Task<List<CustomField>> GetAllAsync(CancellationToken ct = default)
        => await _freeSql.Select<CustomField>().OrderBy(x => x.SortOrder).ToListAsync(ct);

    public async Task<List<CustomField>> GetByGroupAsync(string group, CancellationToken ct = default)
        => await _freeSql.Select<CustomField>().Where(x => x.Group == group).OrderBy(x => x.SortOrder).ToListAsync(ct);

    public async Task UpdateAsync(CustomField field, CancellationToken ct = default)
        => await _freeSql.Update<CustomField>(field.Id).SetSource(field).ExecuteAffrowsAsync(ct);

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
        => await _freeSql.Delete<CustomField>(id).ExecuteAffrowsAsync(ct);
}

public class UserCustomFieldValueRepository : IUserCustomFieldValueRepository
{
    private readonly IFreeSql _freeSql;
    public UserCustomFieldValueRepository(IFreeSql freeSql) => _freeSql = freeSql;

    public async Task<UserCustomFieldValue> CreateAsync(UserCustomFieldValue value, CancellationToken ct = default)
    {
        await _freeSql.Insert(value).ExecuteAffrowsAsync(ct);
        return value;
    }

    public async Task<UserCustomFieldValue?> GetAsync(Guid userId, Guid customFieldId, CancellationToken ct = default)
        => await _freeSql.Select<UserCustomFieldValue>().Where(x => x.UserId == userId && x.CustomFieldId == customFieldId).FirstAsync(ct);

    public async Task<List<UserCustomFieldValue>> GetByUserIdAsync(Guid userId, CancellationToken ct = default)
        => await _freeSql.Select<UserCustomFieldValue>().Where(x => x.UserId == userId).ToListAsync(ct);

    public async Task UpdateAsync(UserCustomFieldValue value, CancellationToken ct = default)
        => await _freeSql.Update<UserCustomFieldValue>(value.Id).SetSource(value).ExecuteAffrowsAsync(ct);

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
        => await _freeSql.Delete<UserCustomFieldValue>(id).ExecuteAffrowsAsync(ct);
}

public class TagRepository : ITagRepository
{
    private readonly IFreeSql _freeSql;
    public TagRepository(IFreeSql freeSql) => _freeSql = freeSql;

    public async Task<Tag> CreateAsync(Tag tag, CancellationToken ct = default)
    {
        await _freeSql.Insert(tag).ExecuteAffrowsAsync(ct);
        return tag;
    }

    public async Task<Tag?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _freeSql.Select<Tag>().Where(x => x.Id == id).FirstAsync(ct);

    public async Task<List<Tag>> GetAllAsync(CancellationToken ct = default)
        => await _freeSql.Select<Tag>().ToListAsync(ct);

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
        => await _freeSql.Delete<Tag>(id).ExecuteAffrowsAsync(ct);
}

public class UserTagRepository : IUserTagRepository
{
    private readonly IFreeSql _freeSql;
    public UserTagRepository(IFreeSql freeSql) => _freeSql = freeSql;

    public async Task<UserTag> CreateAsync(UserTag userTag, CancellationToken ct = default)
    {
        await _freeSql.Insert(userTag).ExecuteAffrowsAsync(ct);
        return userTag;
    }

    public async Task<List<UserTag>> GetByUserIdAsync(Guid userId, CancellationToken ct = default)
        => await _freeSql.Select<UserTag>().Where(x => x.UserId == userId).ToListAsync(ct);

    public async Task<List<UserTag>> GetByTagIdAsync(Guid tagId, CancellationToken ct = default)
        => await _freeSql.Select<UserTag>().Where(x => x.TagId == tagId).ToListAsync(ct);

    public async Task DeleteAsync(Guid userId, Guid tagId, CancellationToken ct = default)
        => await _freeSql.Delete<UserTag>().Where(x => x.UserId == userId && x.TagId == tagId).ExecuteAffrowsAsync(ct);
}

public class AuditLogRepository : IAuditLogRepository
{
    private readonly IFreeSql _freeSql;
    public AuditLogRepository(IFreeSql freeSql) => _freeSql = freeSql;

    public async Task CreateAsync(AuditLog log, CancellationToken ct = default)
        => await _freeSql.Insert(log).ExecuteAffrowsAsync(ct);

    public async Task<(List<AuditLog> Logs, int Total)> GetPagedAsync(int page, int pageSize, Guid? userId = null, string? action = null, CancellationToken ct = default)
    {
        var query = _freeSql.Select<AuditLog>();
        if (userId.HasValue) query = query.Where(x => x.UserId == userId.Value);
        if (!string.IsNullOrEmpty(action)) query = query.Where(x => x.Action == action);

        var total = (int)await query.CountAsync(ct);
        var logs = await query.OrderByDescending(x => x.CreatedAt).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return (logs, total);
    }
}

public class WebhookConfigurationRepository : IWebhookConfigurationRepository
{
    private readonly IFreeSql _freeSql;
    public WebhookConfigurationRepository(IFreeSql freeSql) => _freeSql = freeSql;

    public async Task<WebhookConfiguration> CreateAsync(WebhookConfiguration config, CancellationToken ct = default)
    {
        await _freeSql.Insert(config).ExecuteAffrowsAsync(ct);
        return config;
    }

    public async Task<WebhookConfiguration?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _freeSql.Select<WebhookConfiguration>().Where(x => x.Id == id).FirstAsync(ct);

    public async Task<List<WebhookConfiguration>> GetAllAsync(CancellationToken ct = default)
        => await _freeSql.Select<WebhookConfiguration>().ToListAsync(ct);

    public async Task<List<WebhookConfiguration>> GetActiveByEventAsync(string eventType, CancellationToken ct = default)
        => await _freeSql.Select<WebhookConfiguration>().Where(x => x.IsActive && x.Events.Contains(eventType)).ToListAsync(ct);

    public async Task UpdateAsync(WebhookConfiguration config, CancellationToken ct = default)
        => await _freeSql.Update<WebhookConfiguration>(config.Id).SetSource(config).ExecuteAffrowsAsync(ct);

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
        => await _freeSql.Delete<WebhookConfiguration>(id).ExecuteAffrowsAsync(ct);
}

public class WebhookLogRepository : IWebhookLogRepository
{
    private readonly IFreeSql _freeSql;
    public WebhookLogRepository(IFreeSql freeSql) => _freeSql = freeSql;

    public async Task CreateAsync(WebhookLog log, CancellationToken ct = default)
        => await _freeSql.Insert(log).ExecuteAffrowsAsync(ct);

    public async Task<(List<WebhookLog> Logs, int Total)> GetPagedAsync(int page, int pageSize, Guid? webhookConfigurationId = null, CancellationToken ct = default)
    {
        var query = _freeSql.Select<WebhookLog>();
        if (webhookConfigurationId.HasValue) query = query.Where(x => x.WebhookConfigurationId == webhookConfigurationId.Value);

        var total = (int)await query.CountAsync(ct);
        var logs = await query.OrderByDescending(x => x.SentAt).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return (logs, total);
    }
}

public class LicenseRepository : ILicenseRepository
{
    private readonly IFreeSql _freeSql;
    public LicenseRepository(IFreeSql freeSql) => _freeSql = freeSql;

    public async Task<License> CreateAsync(License license, CancellationToken ct = default)
    {
        await _freeSql.Insert(license).ExecuteAffrowsAsync(ct);
        return license;
    }

    public async Task<License?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _freeSql.Select<License>().Where(x => x.Id == id).FirstAsync(ct);

    public async Task<License?> GetByLicenseKeyAsync(string licenseKey, CancellationToken ct = default)
        => await _freeSql.Select<License>().Where(x => x.LicenseKey == licenseKey).FirstAsync(ct);

    public async Task<License?> GetActiveAsync(CancellationToken ct = default)
        => await _freeSql.Select<License>().Where(x => x.IsActive && !x.IsExpired).FirstAsync(ct);

    public async Task UpdateAsync(License license, CancellationToken ct = default)
        => await _freeSql.Update<License>(license.Id).SetSource(license).ExecuteAffrowsAsync(ct);
}
