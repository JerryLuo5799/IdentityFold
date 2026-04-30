namespace IdentityFold.Domain.Entities;

public class LdapConfiguration
{
    public Guid Id { get; private set; }
    public string ServerUrl { get; private set; } = string.Empty;
    public int Port { get; private set; } = 389;
    public string BaseDn { get; private set; } = string.Empty;
    public string BindDn { get; private set; } = string.Empty;
    public string BindPassword { get; private set; } = string.Empty;
    public string UserSearchBase { get; private set; } = string.Empty;
    public string UserSearchFilter { get; private set; } = "(uid={0})";
    public string GroupSearchBase { get; private set; } = string.Empty;
    public string GroupSearchFilter { get; private set; } = "(member={0})";
    public bool UseSsl { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private LdapConfiguration() { }

    public static LdapConfiguration Create(
        string serverUrl,
        int port,
        string baseDn,
        string bindDn,
        string bindPassword,
        string userSearchBase,
        string userSearchFilter,
        string groupSearchBase,
        string groupSearchFilter,
        bool useSsl)
    {
        return new LdapConfiguration
        {
            Id = Guid.NewGuid(),
            ServerUrl = serverUrl,
            Port = port,
            BaseDn = baseDn,
            BindDn = bindDn,
            BindPassword = bindPassword,
            UserSearchBase = userSearchBase,
            UserSearchFilter = userSearchFilter,
            GroupSearchBase = groupSearchBase,
            GroupSearchFilter = groupSearchFilter,
            UseSsl = useSsl,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Update(
        string serverUrl,
        int port,
        string baseDn,
        string bindDn,
        string bindPassword,
        string userSearchBase,
        string userSearchFilter,
        string groupSearchBase,
        string groupSearchFilter,
        bool useSsl)
    {
        ServerUrl = serverUrl;
        Port = port;
        BaseDn = baseDn;
        BindDn = bindDn;
        BindPassword = bindPassword;
        UserSearchBase = userSearchBase;
        UserSearchFilter = userSearchFilter;
        GroupSearchBase = groupSearchBase;
        GroupSearchFilter = groupSearchFilter;
        UseSsl = useSsl;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }
}
