# IdentityFold Plan 1: Foundation Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 搭建完整项目脚手架，配置 FreeSQL + OpenIddict FreeSQL Store，实现管理员登录/登出，能打开管理后台首页。

**Architecture:** 单体分层架构，`Web`（Blazor Server）和 `OpenApi`（ASP.NET Core Minimal API）共享 `Core` + `Infrastructure`。FreeSQL 全覆盖，自实现 OpenIddict 4 个 Store 接口替代 EF Core Store。管理员登录使用 Razor Page 表单提交 + Cookie 认证，与 OIDC 流程解耦。

**Tech Stack:** .NET 8, Ant Design Blazor, FreeSQL 3.x, OpenIddict 5.x, Yitter.IdGenerator, BCrypt.Net-Next, MySQL 8, Docker Compose, xUnit + FluentAssertions + NSubstitute

---

## Task 1: Solution Scaffold

**Files:**
- Create: `IdentityFold.sln`
- Create: `src/IdentityFold.Core/IdentityFold.Core.csproj`
- Create: `src/IdentityFold.Infrastructure/IdentityFold.Infrastructure.csproj`
- Create: `src/IdentityFold.Web/IdentityFold.Web.csproj`
- Create: `src/IdentityFold.OpenApi/IdentityFold.OpenApi.csproj`
- Create: `tests/IdentityFold.Core.Tests/IdentityFold.Core.Tests.csproj`
- Create: `tests/IdentityFold.Integration.Tests/IdentityFold.Integration.Tests.csproj`
- Create: `docker-compose.dev.yml`

- [ ] **Step 1: 创建解决方案和项目**

```bash
cd d:/Work/Personal/IdentityFold
dotnet new sln -n IdentityFold
dotnet new classlib -n IdentityFold.Core -o src/IdentityFold.Core -f net8.0
dotnet new classlib -n IdentityFold.Infrastructure -o src/IdentityFold.Infrastructure -f net8.0
dotnet new blazorserver -n IdentityFold.Web -o src/IdentityFold.Web -f net8.0
dotnet new webapi -n IdentityFold.OpenApi -o src/IdentityFold.OpenApi -f net8.0 --use-minimal-apis
dotnet new xunit -n IdentityFold.Core.Tests -o tests/IdentityFold.Core.Tests -f net8.0
dotnet new xunit -n IdentityFold.Integration.Tests -o tests/IdentityFold.Integration.Tests -f net8.0
```

- [ ] **Step 2: 添加项目到解决方案**

```bash
dotnet sln add src/IdentityFold.Core/IdentityFold.Core.csproj
dotnet sln add src/IdentityFold.Infrastructure/IdentityFold.Infrastructure.csproj
dotnet sln add src/IdentityFold.Web/IdentityFold.Web.csproj
dotnet sln add src/IdentityFold.OpenApi/IdentityFold.OpenApi.csproj
dotnet sln add tests/IdentityFold.Core.Tests/IdentityFold.Core.Tests.csproj
dotnet sln add tests/IdentityFold.Integration.Tests/IdentityFold.Integration.Tests.csproj
```

- [ ] **Step 3: 设置项目引用**

```bash
dotnet add src/IdentityFold.Infrastructure/IdentityFold.Infrastructure.csproj reference src/IdentityFold.Core/IdentityFold.Core.csproj
dotnet add src/IdentityFold.Web/IdentityFold.Web.csproj reference src/IdentityFold.Core/IdentityFold.Core.csproj
dotnet add src/IdentityFold.Web/IdentityFold.Web.csproj reference src/IdentityFold.Infrastructure/IdentityFold.Infrastructure.csproj
dotnet add src/IdentityFold.OpenApi/IdentityFold.OpenApi.csproj reference src/IdentityFold.Core/IdentityFold.Core.csproj
dotnet add src/IdentityFold.OpenApi/IdentityFold.OpenApi.csproj reference src/IdentityFold.Infrastructure/IdentityFold.Infrastructure.csproj
dotnet add tests/IdentityFold.Core.Tests/IdentityFold.Core.Tests.csproj reference src/IdentityFold.Core/IdentityFold.Core.csproj
dotnet add tests/IdentityFold.Integration.Tests/IdentityFold.Integration.Tests.csproj reference src/IdentityFold.Core/IdentityFold.Core.csproj
dotnet add tests/IdentityFold.Integration.Tests/IdentityFold.Integration.Tests.csproj reference src/IdentityFold.Infrastructure/IdentityFold.Infrastructure.csproj
```

- [ ] **Step 4: 安装 NuGet 包**

```bash
# Infrastructure
dotnet add src/IdentityFold.Infrastructure package FreeSql
dotnet add src/IdentityFold.Infrastructure package FreeSql.Provider.MySql
dotnet add src/IdentityFold.Infrastructure package FreeSql.Provider.PostgreSQL
dotnet add src/IdentityFold.Infrastructure package FreeSql.Provider.Dameng
dotnet add src/IdentityFold.Infrastructure package FreeSql.Provider.KingbaseES
dotnet add src/IdentityFold.Infrastructure package Yitter.IdGenerator
dotnet add src/IdentityFold.Infrastructure package BCrypt.Net-Next
dotnet add src/IdentityFold.Infrastructure package OpenIddict
dotnet add src/IdentityFold.Infrastructure package OpenIddict.Core

# Web
dotnet add src/IdentityFold.Web package AntDesign
dotnet add src/IdentityFold.Web package OpenIddict.AspNetCore
dotnet add src/IdentityFold.Web package OpenIddict.Core

# OpenApi
dotnet add src/IdentityFold.OpenApi package OpenIddict.Validation.AspNetCore

# Tests
dotnet add tests/IdentityFold.Core.Tests package FluentAssertions
dotnet add tests/IdentityFold.Core.Tests package NSubstitute
dotnet add tests/IdentityFold.Core.Tests package BCrypt.Net-Next
dotnet add tests/IdentityFold.Integration.Tests package FluentAssertions
dotnet add tests/IdentityFold.Integration.Tests package Testcontainers.MySql
```

- [ ] **Step 5: 删除样板文件**

```bash
rm src/IdentityFold.Core/Class1.cs
rm src/IdentityFold.Infrastructure/Class1.cs
```

- [ ] **Step 6: 创建本地开发 docker-compose**

创建 `docker-compose.dev.yml`：

```yaml
version: '3.8'
services:
  mysql:
    image: mysql:8
    environment:
      MYSQL_ROOT_PASSWORD: identityfold
      MYSQL_DATABASE: identityfold_dev
    ports:
      - "3306:3306"
    volumes:
      - mysql_data:/var/lib/mysql
  redis:
    image: redis:7-alpine
    ports:
      - "6379:6379"
volumes:
  mysql_data:
```

- [ ] **Step 7: 验证构建并提交**

```bash
dotnet build IdentityFold.sln
docker compose -f docker-compose.dev.yml up -d
git add -A
git commit -m "feat: initialize solution structure with all projects"
```

期望：`Build succeeded.`

---

## Task 2: Core 枚举与领域实体

**Files:**
- Create: `src/IdentityFold.Core/Enums/UserStatus.cs`
- Create: `src/IdentityFold.Core/Enums/ApplicationStatus.cs`
- Create: `src/IdentityFold.Core/Enums/LoginStatus.cs`
- Create: `src/IdentityFold.Core/Enums/Edition.cs`
- Create: `src/IdentityFold.Core/Enums/Feature.cs`
- Create: `src/IdentityFold.Core/Entities/BaseEntity.cs`
- Create: `src/IdentityFold.Core/Entities/User.cs`
- Create: `src/IdentityFold.Core/Entities/Department.cs`
- Create: `src/IdentityFold.Core/Entities/Application.cs`
- Create: `src/IdentityFold.Core/Entities/Role.cs`
- Create: `src/IdentityFold.Core/Entities/Permission.cs`
- Create: `src/IdentityFold.Core/Entities/RolePermission.cs`
- Create: `src/IdentityFold.Core/Entities/UserRole.cs`
- Create: `src/IdentityFold.Core/Entities/UserPermission.cs`
- Create: `src/IdentityFold.Core/Entities/LoginLog.cs`

- [ ] **Step 1: 创建枚举**

`src/IdentityFold.Core/Enums/UserStatus.cs`:
```csharp
namespace IdentityFold.Core.Enums;
public enum UserStatus { Active = 1, Disabled = 2, Locked = 3 }
```

`src/IdentityFold.Core/Enums/ApplicationStatus.cs`:
```csharp
namespace IdentityFold.Core.Enums;
public enum ApplicationStatus { Active = 1, Disabled = 2, Maintenance = 3 }
```

`src/IdentityFold.Core/Enums/LoginStatus.cs`:
```csharp
namespace IdentityFold.Core.Enums;
public enum LoginStatus { Success = 1, Failed = 2, Locked = 3 }
```

`src/IdentityFold.Core/Enums/Edition.cs`:
```csharp
namespace IdentityFold.Core.Enums;
public enum Edition { Community = 0, Professional = 1, Enterprise = 2 }
```

`src/IdentityFold.Core/Enums/Feature.cs`:
```csharp
namespace IdentityFold.Core.Enums;
public enum Feature
{
    Saml = 1, Cas = 2, Ldap = 3, WebAuthn = 4,
    AdvancedPasswordPolicy = 5, CustomFields = 6, MatrixOrg = 7,
    RoleExpiry = 8, CrossAppPermission = 9, AuditLog = 10,
    Webhook = 11, Abac = 12, ApprovalWorkflow = 13,
    PermissionMatrix = 14, ComplianceReport = 15, BrandCustomization = 16
}
```

- [ ] **Step 2: 创建 BaseEntity**

`src/IdentityFold.Core/Entities/BaseEntity.cs`:
```csharp
using FreeSql.DataAnnotations;

namespace IdentityFold.Core.Entities;

public abstract class BaseEntity
{
    [Column(IsPrimary = true, IsIdentity = false)]
    public long Id { get; set; }
    public long? CreatedBy { get; set; }
    public string? CreatedByName { get; set; }
    public DateTime CreatedAt { get; set; }
}
```

- [ ] **Step 3: 创建业务实体**

`src/IdentityFold.Core/Entities/User.cs`:
```csharp
using FreeSql.DataAnnotations;
using IdentityFold.Core.Enums;

namespace IdentityFold.Core.Entities;

[Table(Name = "users")]
public class User : BaseEntity
{
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string PasswordHash { get; set; } = string.Empty;
    public string? EmployeeId { get; set; }
    public long? DepartmentId { get; set; }
    public UserStatus Status { get; set; } = UserStatus.Active;
    public int FailedLoginCount { get; set; }
    public DateTime? LockoutUntil { get; set; }
    public DateTime UpdatedAt { get; set; }
}
```

`src/IdentityFold.Core/Entities/Department.cs`:
```csharp
using FreeSql.DataAnnotations;

namespace IdentityFold.Core.Entities;

[Table(Name = "departments")]
public class Department : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public long? ParentId { get; set; }
    public string Path { get; set; } = string.Empty;
    public int Level { get; set; }
    public long? LeaderId { get; set; }
    public int OrderIndex { get; set; }
}
```

`src/IdentityFold.Core/Entities/Application.cs`:
```csharp
using FreeSql.DataAnnotations;
using IdentityFold.Core.Enums;

namespace IdentityFold.Core.Entities;

[Table(Name = "applications")]
public class Application : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? IconUrl { get; set; }
    public ApplicationStatus Status { get; set; } = ApplicationStatus.Active;
    public string OpenIddictApplicationId { get; set; } = string.Empty;
}
```

`src/IdentityFold.Core/Entities/Role.cs`:
```csharp
using FreeSql.DataAnnotations;

namespace IdentityFold.Core.Entities;

[Table(Name = "roles")]
public class Role : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? Description { get; set; }
    public long? ApplicationId { get; set; }
    public long? ParentRoleId { get; set; }
}
```

`src/IdentityFold.Core/Entities/Permission.cs`:
```csharp
using FreeSql.DataAnnotations;

namespace IdentityFold.Core.Entities;

[Table(Name = "permissions")]
public class Permission : BaseEntity
{
    public long ApplicationId { get; set; }
    public string Resource { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? GroupName { get; set; }
}
```

`src/IdentityFold.Core/Entities/RolePermission.cs`:
```csharp
using FreeSql.DataAnnotations;

namespace IdentityFold.Core.Entities;

[Table(Name = "role_permissions")]
public class RolePermission
{
    [Column(IsPrimary = true)]
    public long RoleId { get; set; }
    [Column(IsPrimary = true)]
    public long PermissionId { get; set; }
    public long? CreatedBy { get; set; }
    public string? CreatedByName { get; set; }
    public DateTime CreatedAt { get; set; }
}
```

`src/IdentityFold.Core/Entities/UserRole.cs`:
```csharp
using FreeSql.DataAnnotations;

namespace IdentityFold.Core.Entities;

[Table(Name = "user_roles")]
public class UserRole : BaseEntity
{
    public long UserId { get; set; }
    public long RoleId { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public string? Conditions { get; set; }
}
```

`src/IdentityFold.Core/Entities/UserPermission.cs`:
```csharp
using FreeSql.DataAnnotations;

namespace IdentityFold.Core.Entities;

[Table(Name = "user_permissions")]
public class UserPermission : BaseEntity
{
    public long UserId { get; set; }
    public long PermissionId { get; set; }
    public DateTime? ExpiresAt { get; set; }
}
```

`src/IdentityFold.Core/Entities/LoginLog.cs`:
```csharp
using FreeSql.DataAnnotations;
using IdentityFold.Core.Enums;

namespace IdentityFold.Core.Entities;

[Table(Name = "login_logs")]
public class LoginLog : BaseEntity
{
    public long? UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public long? ApplicationId { get; set; }
    public string IpAddress { get; set; } = string.Empty;
    public string UserAgent { get; set; } = string.Empty;
    public LoginStatus Status { get; set; }
    public string? FailureReason { get; set; }
}
```

- [ ] **Step 4: 验证并提交**

```bash
dotnet build src/IdentityFold.Core/IdentityFold.Core.csproj
git add -A
git commit -m "feat: add core domain entities and enums"
```

期望：`Build succeeded.`

---

## Task 3: FreeSQL 配置与雪花 ID

**Files:**
- Create: `src/IdentityFold.Infrastructure/Persistence/SnowflakeIdGenerator.cs`
- Create: `src/IdentityFold.Infrastructure/Persistence/FreeSqlFactory.cs`
- Create: `src/IdentityFold.Infrastructure/DependencyInjection.cs`

- [ ] **Step 1: 创建雪花 ID 生成器**

`src/IdentityFold.Infrastructure/Persistence/SnowflakeIdGenerator.cs`:
```csharp
using Yitter.IdGenerator;

namespace IdentityFold.Infrastructure.Persistence;

public static class SnowflakeIdGenerator
{
    public static void Initialize(ushort workerId = 1)
    {
        YitIdHelper.SetIdGenerator(new IdGeneratorOptions(workerId));
    }

    public static long NextId() => YitIdHelper.NextId();
}
```

- [ ] **Step 2: 创建 FreeSQL 工厂**

`src/IdentityFold.Infrastructure/Persistence/FreeSqlFactory.cs`:
```csharp
using FreeSql;

namespace IdentityFold.Infrastructure.Persistence;

public static class FreeSqlFactory
{
    public static IFreeSql Create(string dbType, string connectionString)
    {
        var dataType = dbType.ToLowerInvariant() switch
        {
            "mysql"                    => DataType.MySql,
            "postgresql" or "postgres" => DataType.PostgreSQL,
            "dameng"                   => DataType.Dameng,
            "kingbasees"               => DataType.KingbaseES,
            "gaussdb"                  => DataType.GaussDB,
            _ => throw new ArgumentException($"Unsupported DB_TYPE: {dbType}")
        };

        return new FreeSqlBuilder()
            .UseConnectionString(dataType, connectionString)
            .UseNameConvert(NameConvertType.PascalCaseToUnderscoreWithLower)
            .UseAutoSyncStructure(true)
            .Build();
    }
}
```

- [ ] **Step 3: 创建 DI 注册入口**

`src/IdentityFold.Infrastructure/DependencyInjection.cs`:
```csharp
using FreeSql;
using IdentityFold.Core.Interfaces.Repositories;
using IdentityFold.Core.Interfaces.Services;
using IdentityFold.Infrastructure.License;
using IdentityFold.Infrastructure.OpenIddict.Entities;
using IdentityFold.Infrastructure.OpenIddict.Stores;
using IdentityFold.Infrastructure.Persistence;
using IdentityFold.Infrastructure.Persistence.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace IdentityFold.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var dbType  = configuration["Database:Type"] ?? "mysql";
        var connStr = configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException("Connection string 'Default' is missing.");

        SnowflakeIdGenerator.Initialize(
            ushort.Parse(configuration["Snowflake:WorkerId"] ?? "1"));

        var freeSql = FreeSqlFactory.Create(dbType, connStr);
        services.AddSingleton(freeSql);

        // Repositories
        services.AddScoped<IUserRepository,       UserRepository>();
        services.AddScoped<IDepartmentRepository, DepartmentRepository>();
        services.AddScoped<ILoginLogRepository,   LoginLogRepository>();

        // OpenIddict stores (registered as scoped for DI compatibility)
        services.AddScoped<FreeSqlApplicationStore>();
        services.AddScoped<FreeSqlAuthorizationStore>();
        services.AddScoped<FreeSqlScopeStore>();
        services.AddScoped<FreeSqlTokenStore>();

        // License
        services.AddSingleton<ILicenseService, CommunityLicenseService>();

        // Auth
        services.AddScoped<IAuthService, AuthService>();

        return services;
    }
}
```

> 注意：`IUserRepository`、`IDepartmentRepository`、`ILoginLogRepository`、`ILicenseService`、`IAuthService` 等接口在后续 Task 中定义。此文件会有编译错误，直到 Task 4–5 完成。

- [ ] **Step 4: 验证并提交**

```bash
dotnet build src/IdentityFold.Infrastructure/IdentityFold.Infrastructure.csproj 2>&1 | head -5
git add -A
git commit -m "feat: add FreeSQL factory, snowflake ID, and DI registration skeleton"
```

---

## Task 4: Repository 接口与 FreeSQL 实现

**Files:**
- Create: `src/IdentityFold.Core/Interfaces/Repositories/IUserRepository.cs`
- Create: `src/IdentityFold.Core/Interfaces/Repositories/IDepartmentRepository.cs`
- Create: `src/IdentityFold.Core/Interfaces/Repositories/ILoginLogRepository.cs`
- Create: `src/IdentityFold.Infrastructure/Persistence/Repositories/BaseRepository.cs`
- Create: `src/IdentityFold.Infrastructure/Persistence/Repositories/UserRepository.cs`
- Create: `src/IdentityFold.Infrastructure/Persistence/Repositories/DepartmentRepository.cs`
- Create: `src/IdentityFold.Infrastructure/Persistence/Repositories/LoginLogRepository.cs`

- [ ] **Step 1: 定义 Repository 接口**

`src/IdentityFold.Core/Interfaces/Repositories/IUserRepository.cs`:
```csharp
using IdentityFold.Core.Entities;

namespace IdentityFold.Core.Interfaces.Repositories;

public interface IUserRepository
{
    Task<User?> FindByIdAsync(long id);
    Task<User?> FindByUsernameAsync(string username);
    Task<User?> FindByEmailAsync(string email);
    Task<(List<User> Items, long Total)> ListAsync(int page, int pageSize, string? keyword = null);
    Task<User> CreateAsync(User user);
    Task UpdateAsync(User user);
    Task<bool> ExistsUsernameAsync(string username, long? excludeId = null);
    Task<bool> ExistsEmailAsync(string email, long? excludeId = null);
    Task IncrementFailedLoginAsync(long userId);
    Task ResetFailedLoginAsync(long userId);
}
```

`src/IdentityFold.Core/Interfaces/Repositories/IDepartmentRepository.cs`:
```csharp
using IdentityFold.Core.Entities;

namespace IdentityFold.Core.Interfaces.Repositories;

public interface IDepartmentRepository
{
    Task<Department?> FindByIdAsync(long id);
    Task<List<Department>> ListAllAsync();
    Task<List<Department>> ListSubtreeAsync(long deptId);
    Task<Department> CreateAsync(Department department);
    Task UpdateAsync(Department department);
    Task UpdatePathBatchAsync(List<Department> departments);
    Task<bool> HasChildrenAsync(long id);
}
```

`src/IdentityFold.Core/Interfaces/Repositories/ILoginLogRepository.cs`:
```csharp
using IdentityFold.Core.Entities;

namespace IdentityFold.Core.Interfaces.Repositories;

public interface ILoginLogRepository
{
    Task CreateAsync(LoginLog log);
    Task<(List<LoginLog> Items, long Total)> ListAsync(int page, int pageSize, long? userId = null);
}
```

- [ ] **Step 2: 创建 BaseRepository**

`src/IdentityFold.Infrastructure/Persistence/Repositories/BaseRepository.cs`:
```csharp
using FreeSql;
using IdentityFold.Core.Entities;

namespace IdentityFold.Infrastructure.Persistence.Repositories;

public abstract class BaseRepository<T> where T : BaseEntity
{
    protected readonly IFreeSql Db;

    protected BaseRepository(IFreeSql db) => Db = db;

    protected void PrepareInsert(T entity, long? operatorId = null, string? operatorName = null)
    {
        entity.Id            = SnowflakeIdGenerator.NextId();
        entity.CreatedBy     = operatorId;
        entity.CreatedByName = operatorName;
        entity.CreatedAt     = DateTime.UtcNow;
    }
}
```

- [ ] **Step 3: 创建 UserRepository**

`src/IdentityFold.Infrastructure/Persistence/Repositories/UserRepository.cs`:
```csharp
using FreeSql;
using IdentityFold.Core.Entities;
using IdentityFold.Core.Interfaces.Repositories;

namespace IdentityFold.Infrastructure.Persistence.Repositories;

public class UserRepository : BaseRepository<User>, IUserRepository
{
    public UserRepository(IFreeSql db) : base(db) { }

    public Task<User?> FindByIdAsync(long id) =>
        Db.Select<User>().Where(u => u.Id == id).FirstAsync();

    public Task<User?> FindByUsernameAsync(string username) =>
        Db.Select<User>().Where(u => u.Username == username).FirstAsync();

    public Task<User?> FindByEmailAsync(string email) =>
        Db.Select<User>().Where(u => u.Email == email).FirstAsync();

    public async Task<(List<User> Items, long Total)> ListAsync(
        int page, int pageSize, string? keyword = null)
    {
        var q = Db.Select<User>();
        if (!string.IsNullOrWhiteSpace(keyword))
            q = q.Where(u => u.Username.Contains(keyword) || u.Email.Contains(keyword));

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(u => u.CreatedAt).Page(page, pageSize).ToListAsync();
        return (items, total);
    }

    public async Task<User> CreateAsync(User user)
    {
        PrepareInsert(user);
        user.UpdatedAt = user.CreatedAt;
        await Db.Insert(user).ExecuteAffrowsAsync();
        return user;
    }

    public Task UpdateAsync(User user)
    {
        user.UpdatedAt = DateTime.UtcNow;
        return Db.Update<User>().SetSource(user).ExecuteAffrowsAsync();
    }

    public Task<bool> ExistsUsernameAsync(string username, long? excludeId = null) =>
        Db.Select<User>()
          .Where(u => u.Username == username && (excludeId == null || u.Id != excludeId))
          .AnyAsync();

    public Task<bool> ExistsEmailAsync(string email, long? excludeId = null) =>
        Db.Select<User>()
          .Where(u => u.Email == email && (excludeId == null || u.Id != excludeId))
          .AnyAsync();

    public Task IncrementFailedLoginAsync(long userId) =>
        Db.Update<User>().Where(u => u.Id == userId)
          .Set(u => u.FailedLoginCount, it => it.FailedLoginCount + 1)
          .ExecuteAffrowsAsync();

    public Task ResetFailedLoginAsync(long userId) =>
        Db.Update<User>().Where(u => u.Id == userId)
          .Set(u => u.FailedLoginCount, 0)
          .Set(u => u.LockoutUntil, (DateTime?)null)
          .ExecuteAffrowsAsync();
}
```

- [ ] **Step 4: 创建 DepartmentRepository**

`src/IdentityFold.Infrastructure/Persistence/Repositories/DepartmentRepository.cs`:
```csharp
using FreeSql;
using IdentityFold.Core.Entities;
using IdentityFold.Core.Interfaces.Repositories;

namespace IdentityFold.Infrastructure.Persistence.Repositories;

public class DepartmentRepository : BaseRepository<Department>, IDepartmentRepository
{
    public DepartmentRepository(IFreeSql db) : base(db) { }

    public Task<Department?> FindByIdAsync(long id) =>
        Db.Select<Department>().Where(d => d.Id == id).FirstAsync();

    public Task<List<Department>> ListAllAsync() =>
        Db.Select<Department>().OrderBy(d => d.Level).OrderBy(d => d.OrderIndex).ToListAsync();

    public Task<List<Department>> ListSubtreeAsync(long deptId) =>
        Db.Select<Department>()
          .Where(d => d.Id == deptId || d.Path.Contains($"/{deptId}/"))
          .ToListAsync();

    public async Task<Department> CreateAsync(Department department)
    {
        PrepareInsert(department);
        await Db.Insert(department).ExecuteAffrowsAsync();
        return department;
    }

    public Task UpdateAsync(Department department) =>
        Db.Update<Department>().SetSource(department).ExecuteAffrowsAsync();

    public Task UpdatePathBatchAsync(List<Department> departments) =>
        Db.Update<Department>().SetSource(departments)
          .UpdateColumns(d => new { d.Path, d.Level })
          .ExecuteAffrowsAsync();

    public Task<bool> HasChildrenAsync(long id) =>
        Db.Select<Department>().Where(d => d.ParentId == id).AnyAsync();
}
```

- [ ] **Step 5: 创建 LoginLogRepository**

`src/IdentityFold.Infrastructure/Persistence/Repositories/LoginLogRepository.cs`:
```csharp
using FreeSql;
using IdentityFold.Core.Entities;
using IdentityFold.Core.Interfaces.Repositories;

namespace IdentityFold.Infrastructure.Persistence.Repositories;

public class LoginLogRepository : ILoginLogRepository
{
    private readonly IFreeSql _db;
    public LoginLogRepository(IFreeSql db) => _db = db;

    public async Task CreateAsync(LoginLog log)
    {
        log.Id        = SnowflakeIdGenerator.NextId();
        log.CreatedAt = DateTime.UtcNow;
        await _db.Insert(log).ExecuteAffrowsAsync();
    }

    public async Task<(List<LoginLog> Items, long Total)> ListAsync(
        int page, int pageSize, long? userId = null)
    {
        var q = _db.Select<LoginLog>();
        if (userId.HasValue) q = q.Where(l => l.UserId == userId);
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(l => l.CreatedAt).Page(page, pageSize).ToListAsync();
        return (items, total);
    }
}
```

- [ ] **Step 6: 验证并提交**

```bash
dotnet build src/IdentityFold.Infrastructure/IdentityFold.Infrastructure.csproj
git add -A
git commit -m "feat: add repository interfaces and FreeSQL implementations"
```

---

## Task 5: OpenIddict FreeSQL Store 实现

**Files:**
- Create: `src/IdentityFold.Infrastructure/OpenIddict/Entities/OidcApplication.cs`
- Create: `src/IdentityFold.Infrastructure/OpenIddict/Entities/OidcAuthorization.cs`
- Create: `src/IdentityFold.Infrastructure/OpenIddict/Entities/OidcToken.cs`
- Create: `src/IdentityFold.Infrastructure/OpenIddict/Entities/OidcScope.cs`
- Create: `src/IdentityFold.Infrastructure/OpenIddict/Stores/FreeSqlApplicationStore.cs`
- Create: `src/IdentityFold.Infrastructure/OpenIddict/Stores/FreeSqlScopeStore.cs`
- Create: `src/IdentityFold.Infrastructure/OpenIddict/Stores/FreeSqlAuthorizationStore.cs`
- Create: `src/IdentityFold.Infrastructure/OpenIddict/Stores/FreeSqlTokenStore.cs`

- [ ] **Step 1: 创建 OpenIddict 实体**

`src/IdentityFold.Infrastructure/OpenIddict/Entities/OidcApplication.cs`:
```csharp
using FreeSql.DataAnnotations;

namespace IdentityFold.Infrastructure.OpenIddict.Entities;

[Table(Name = "oidc_applications")]
public class OidcApplication
{
    [Column(IsPrimary = true, IsIdentity = false)]
    public long Id { get; set; }
    public string? ClientId { get; set; }
    public string? ClientSecret { get; set; }
    public string? ClientType { get; set; }
    public string? ConsentType { get; set; }
    public string? DisplayName { get; set; }
    public string? DisplayNames { get; set; }
    public string? Permissions { get; set; }
    public string? PostLogoutRedirectUris { get; set; }
    public string? RedirectUris { get; set; }
    public string? Requirements { get; set; }
    public string? Properties { get; set; }
    public string? Settings { get; set; }
    public string? ApplicationType { get; set; }
    public string? JsonWebKeySet { get; set; }
}
```

`src/IdentityFold.Infrastructure/OpenIddict/Entities/OidcAuthorization.cs`:
```csharp
using FreeSql.DataAnnotations;

namespace IdentityFold.Infrastructure.OpenIddict.Entities;

[Table(Name = "oidc_authorizations")]
public class OidcAuthorization
{
    [Column(IsPrimary = true, IsIdentity = false)]
    public long Id { get; set; }
    public long? ApplicationId { get; set; }
    public DateTime? CreationDate { get; set; }
    public DateTime? ExpirationDate { get; set; }
    public string? Scopes { get; set; }
    public string? Status { get; set; }
    public string? Subject { get; set; }
    public string? Type { get; set; }
    public string? Properties { get; set; }
}
```

`src/IdentityFold.Infrastructure/OpenIddict/Entities/OidcToken.cs`:
```csharp
using FreeSql.DataAnnotations;

namespace IdentityFold.Infrastructure.OpenIddict.Entities;

[Table(Name = "oidc_tokens")]
public class OidcToken
{
    [Column(IsPrimary = true, IsIdentity = false)]
    public long Id { get; set; }
    public long? ApplicationId { get; set; }
    public long? AuthorizationId { get; set; }
    public DateTime? CreationDate { get; set; }
    public DateTime? ExpirationDate { get; set; }
    public string? Payload { get; set; }
    public DateTime? RedemptionDate { get; set; }
    public string? ReferenceId { get; set; }
    public string? Status { get; set; }
    public string? Subject { get; set; }
    public string? Type { get; set; }
    public string? Properties { get; set; }
}
```

`src/IdentityFold.Infrastructure/OpenIddict/Entities/OidcScope.cs`:
```csharp
using FreeSql.DataAnnotations;

namespace IdentityFold.Infrastructure.OpenIddict.Entities;

[Table(Name = "oidc_scopes")]
public class OidcScope
{
    [Column(IsPrimary = true, IsIdentity = false)]
    public long Id { get; set; }
    public string? Description { get; set; }
    public string? Descriptions { get; set; }
    public string? DisplayName { get; set; }
    public string? DisplayNames { get; set; }
    public string? Name { get; set; }
    public string? Properties { get; set; }
    public string? Resources { get; set; }
}
```

- [ ] **Step 2: 创建 FreeSqlApplicationStore**

`src/IdentityFold.Infrastructure/OpenIddict/Stores/FreeSqlApplicationStore.cs`:
```csharp
using System.Collections.Immutable;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.Json;
using FreeSql;
using IdentityFold.Infrastructure.OpenIddict.Entities;
using IdentityFold.Infrastructure.Persistence;
using OpenIddict.Abstractions;

namespace IdentityFold.Infrastructure.OpenIddict.Stores;

public class FreeSqlApplicationStore : IOpenIddictApplicationStore<OidcApplication>
{
    private readonly IFreeSql _db;
    public FreeSqlApplicationStore(IFreeSql db) => _db = db;

    public ValueTask<long> CountAsync(CancellationToken ct) =>
        new(_db.Select<OidcApplication>().CountAsync(ct));
    public ValueTask<long> CountAsync<TResult>(Func<IQueryable<OidcApplication>, IQueryable<TResult>> q, CancellationToken ct) =>
        throw new NotSupportedException();

    public async ValueTask CreateAsync(OidcApplication app, CancellationToken ct)
    {
        app.Id = SnowflakeIdGenerator.NextId();
        await _db.Insert(app).ExecuteAffrowsAsync(ct);
    }

    public async ValueTask DeleteAsync(OidcApplication app, CancellationToken ct) =>
        await _db.Delete<OidcApplication>(app.Id).ExecuteAffrowsAsync(ct);

    public ValueTask<OidcApplication?> FindByClientIdAsync(string id, CancellationToken ct) =>
        new(_db.Select<OidcApplication>().Where(a => a.ClientId == id).FirstAsync(ct));

    public ValueTask<OidcApplication?> FindByIdAsync(string id, CancellationToken ct) =>
        long.TryParse(id, out var lid)
            ? new(_db.Select<OidcApplication>().Where(a => a.Id == lid).FirstAsync(ct))
            : new((OidcApplication?)null);

    public async IAsyncEnumerable<OidcApplication> FindByPostLogoutRedirectUriAsync(
        string uri, [EnumeratorCancellation] CancellationToken ct)
    {
        var list = await _db.Select<OidcApplication>()
            .Where(a => a.PostLogoutRedirectUris != null && a.PostLogoutRedirectUris.Contains(uri))
            .ToListAsync(ct);
        foreach (var a in list) yield return a;
    }

    public async IAsyncEnumerable<OidcApplication> FindByRedirectUriAsync(
        string uri, [EnumeratorCancellation] CancellationToken ct)
    {
        var list = await _db.Select<OidcApplication>()
            .Where(a => a.RedirectUris != null && a.RedirectUris.Contains(uri))
            .ToListAsync(ct);
        foreach (var a in list) yield return a;
    }

    public ValueTask<string?> GetApplicationTypeAsync(OidcApplication a, CancellationToken ct) => new(a.ApplicationType);
    public ValueTask<string?> GetClientIdAsync(OidcApplication a, CancellationToken ct) => new(a.ClientId);
    public ValueTask<string?> GetClientSecretAsync(OidcApplication a, CancellationToken ct) => new(a.ClientSecret);
    public ValueTask<string?> GetClientTypeAsync(OidcApplication a, CancellationToken ct) => new(a.ClientType);
    public ValueTask<string?> GetConsentTypeAsync(OidcApplication a, CancellationToken ct) => new(a.ConsentType);
    public ValueTask<string?> GetDisplayNameAsync(OidcApplication a, CancellationToken ct) => new(a.DisplayName);
    public ValueTask<string?> GetIdAsync(OidcApplication a, CancellationToken ct) => new(a.Id.ToString(CultureInfo.InvariantCulture));
    public ValueTask<string?> GetJsonWebKeySetAsync(OidcApplication a, CancellationToken ct) => new(a.JsonWebKeySet);

    public ValueTask<ImmutableDictionary<CultureInfo, string>> GetDisplayNamesAsync(OidcApplication a, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(a.DisplayNames)) return new(ImmutableDictionary<CultureInfo, string>.Empty);
        var d = JsonSerializer.Deserialize<Dictionary<string, string>>(a.DisplayNames) ?? new();
        return new(d.ToImmutableDictionary(kv => CultureInfo.GetCultureInfo(kv.Key), kv => kv.Value));
    }

    public ValueTask<ImmutableArray<string>> GetPermissionsAsync(OidcApplication a, CancellationToken ct) =>
        new(string.IsNullOrEmpty(a.Permissions) ? ImmutableArray<string>.Empty : JsonSerializer.Deserialize<ImmutableArray<string>>(a.Permissions));

    public ValueTask<ImmutableArray<string>> GetPostLogoutRedirectUrisAsync(OidcApplication a, CancellationToken ct) =>
        new(string.IsNullOrEmpty(a.PostLogoutRedirectUris) ? ImmutableArray<string>.Empty : JsonSerializer.Deserialize<ImmutableArray<string>>(a.PostLogoutRedirectUris));

    public ValueTask<ImmutableDictionary<string, JsonElement>> GetPropertiesAsync(OidcApplication a, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(a.Properties)) return new(ImmutableDictionary<string, JsonElement>.Empty);
        return new(JsonSerializer.Deserialize<ImmutableDictionary<string, JsonElement>>(a.Properties) ?? ImmutableDictionary<string, JsonElement>.Empty);
    }

    public ValueTask<ImmutableArray<string>> GetRedirectUrisAsync(OidcApplication a, CancellationToken ct) =>
        new(string.IsNullOrEmpty(a.RedirectUris) ? ImmutableArray<string>.Empty : JsonSerializer.Deserialize<ImmutableArray<string>>(a.RedirectUris));

    public ValueTask<ImmutableArray<string>> GetRequirementsAsync(OidcApplication a, CancellationToken ct) =>
        new(string.IsNullOrEmpty(a.Requirements) ? ImmutableArray<string>.Empty : JsonSerializer.Deserialize<ImmutableArray<string>>(a.Requirements));

    public ValueTask<ImmutableDictionary<string, string>> GetSettingsAsync(OidcApplication a, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(a.Settings)) return new(ImmutableDictionary<string, string>.Empty);
        return new(JsonSerializer.Deserialize<ImmutableDictionary<string, string>>(a.Settings) ?? ImmutableDictionary<string, string>.Empty);
    }

    public ValueTask<OidcApplication> InstantiateAsync(CancellationToken ct) => new(new OidcApplication());

    public async IAsyncEnumerable<OidcApplication> ListAsync(int? count, int? offset, [EnumeratorCancellation] CancellationToken ct)
    {
        var q = _db.Select<OidcApplication>().OrderBy(a => a.Id);
        if (offset.HasValue) q = q.Skip(offset.Value);
        if (count.HasValue) q = q.Take(count.Value);
        foreach (var a in await q.ToListAsync(ct)) yield return a;
    }

    public async IAsyncEnumerable<TResult> ListAsync<TState, TResult>(
        Func<IQueryable<OidcApplication>, TState, IQueryable<TResult>> q, TState state,
        [EnumeratorCancellation] CancellationToken ct) { yield break; }

    public ValueTask SetApplicationTypeAsync(OidcApplication a, string? v, CancellationToken ct) { a.ApplicationType = v; return default; }
    public ValueTask SetClientIdAsync(OidcApplication a, string? v, CancellationToken ct) { a.ClientId = v; return default; }
    public ValueTask SetClientSecretAsync(OidcApplication a, string? v, CancellationToken ct) { a.ClientSecret = v; return default; }
    public ValueTask SetClientTypeAsync(OidcApplication a, string? v, CancellationToken ct) { a.ClientType = v; return default; }
    public ValueTask SetConsentTypeAsync(OidcApplication a, string? v, CancellationToken ct) { a.ConsentType = v; return default; }
    public ValueTask SetDisplayNameAsync(OidcApplication a, string? v, CancellationToken ct) { a.DisplayName = v; return default; }
    public ValueTask SetJsonWebKeySetAsync(OidcApplication a, string? v, CancellationToken ct) { a.JsonWebKeySet = v; return default; }

    public ValueTask SetDisplayNamesAsync(OidcApplication a, ImmutableDictionary<CultureInfo, string> names, CancellationToken ct)
    { a.DisplayNames = names.Count > 0 ? JsonSerializer.Serialize(names.ToDictionary(kv => kv.Key.Name, kv => kv.Value)) : null; return default; }

    public ValueTask SetPermissionsAsync(OidcApplication a, ImmutableArray<string> v, CancellationToken ct)
    { a.Permissions = v.IsDefaultOrEmpty ? null : JsonSerializer.Serialize(v); return default; }

    public ValueTask SetPostLogoutRedirectUrisAsync(OidcApplication a, ImmutableArray<string> v, CancellationToken ct)
    { a.PostLogoutRedirectUris = v.IsDefaultOrEmpty ? null : JsonSerializer.Serialize(v); return default; }

    public ValueTask SetPropertiesAsync(OidcApplication a, ImmutableDictionary<string, JsonElement> v, CancellationToken ct)
    { a.Properties = v.Count > 0 ? JsonSerializer.Serialize(v) : null; return default; }

    public ValueTask SetRedirectUrisAsync(OidcApplication a, ImmutableArray<string> v, CancellationToken ct)
    { a.RedirectUris = v.IsDefaultOrEmpty ? null : JsonSerializer.Serialize(v); return default; }

    public ValueTask SetRequirementsAsync(OidcApplication a, ImmutableArray<string> v, CancellationToken ct)
    { a.Requirements = v.IsDefaultOrEmpty ? null : JsonSerializer.Serialize(v); return default; }

    public ValueTask SetSettingsAsync(OidcApplication a, ImmutableDictionary<string, string> v, CancellationToken ct)
    { a.Settings = v.Count > 0 ? JsonSerializer.Serialize(v) : null; return default; }

    public async ValueTask UpdateAsync(OidcApplication app, CancellationToken ct) =>
        await _db.Update<OidcApplication>().SetSource(app).ExecuteAffrowsAsync(ct);

    public ValueTask PopulateAsync(OidcApplication a, OpenIddictApplicationDescriptor d, CancellationToken ct)
    { a.ClientId = d.ClientId; a.ClientSecret = d.ClientSecret; a.ClientType = d.ClientType; a.ConsentType = d.ConsentType; a.DisplayName = d.DisplayName; a.ApplicationType = d.ApplicationType; return default; }

    public ValueTask PopulateAsync(OpenIddictApplicationDescriptor d, OidcApplication a, CancellationToken ct)
    { d.ClientId = a.ClientId; d.ClientSecret = a.ClientSecret; d.ClientType = a.ClientType; d.ConsentType = a.ConsentType; d.DisplayName = a.DisplayName; d.ApplicationType = a.ApplicationType; return default; }
}
```

- [ ] **Step 3: 创建 FreeSqlScopeStore**

`src/IdentityFold.Infrastructure/OpenIddict/Stores/FreeSqlScopeStore.cs`:
```csharp
using System.Collections.Immutable;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.Json;
using FreeSql;
using IdentityFold.Infrastructure.OpenIddict.Entities;
using IdentityFold.Infrastructure.Persistence;
using OpenIddict.Abstractions;

namespace IdentityFold.Infrastructure.OpenIddict.Stores;

public class FreeSqlScopeStore : IOpenIddictScopeStore<OidcScope>
{
    private readonly IFreeSql _db;
    public FreeSqlScopeStore(IFreeSql db) => _db = db;

    public ValueTask<long> CountAsync(CancellationToken ct) => new(_db.Select<OidcScope>().CountAsync(ct));
    public ValueTask<long> CountAsync<TResult>(Func<IQueryable<OidcScope>, IQueryable<TResult>> q, CancellationToken ct) => throw new NotSupportedException();

    public async ValueTask CreateAsync(OidcScope scope, CancellationToken ct)
    { scope.Id = SnowflakeIdGenerator.NextId(); await _db.Insert(scope).ExecuteAffrowsAsync(ct); }

    public async ValueTask DeleteAsync(OidcScope scope, CancellationToken ct) =>
        await _db.Delete<OidcScope>(scope.Id).ExecuteAffrowsAsync(ct);

    public ValueTask<OidcScope?> FindByIdAsync(string id, CancellationToken ct) =>
        long.TryParse(id, out var lid) ? new(_db.Select<OidcScope>().Where(s => s.Id == lid).FirstAsync(ct)) : new((OidcScope?)null);

    public ValueTask<OidcScope?> FindByNameAsync(string name, CancellationToken ct) =>
        new(_db.Select<OidcScope>().Where(s => s.Name == name).FirstAsync(ct));

    public async IAsyncEnumerable<OidcScope> FindByNamesAsync(ImmutableArray<string> names, [EnumeratorCancellation] CancellationToken ct)
    { foreach (var s in await _db.Select<OidcScope>().Where(s => names.Contains(s.Name!)).ToListAsync(ct)) yield return s; }

    public async IAsyncEnumerable<OidcScope> FindByResourceAsync(string resource, [EnumeratorCancellation] CancellationToken ct)
    { foreach (var s in await _db.Select<OidcScope>().Where(s => s.Resources != null && s.Resources.Contains(resource)).ToListAsync(ct)) yield return s; }

    public ValueTask<string?> GetDescriptionAsync(OidcScope s, CancellationToken ct) => new(s.Description);
    public ValueTask<string?> GetDisplayNameAsync(OidcScope s, CancellationToken ct) => new(s.DisplayName);
    public ValueTask<string?> GetIdAsync(OidcScope s, CancellationToken ct) => new(s.Id.ToString());
    public ValueTask<string?> GetNameAsync(OidcScope s, CancellationToken ct) => new(s.Name);

    public ValueTask<ImmutableDictionary<CultureInfo, string>> GetDescriptionsAsync(OidcScope s, CancellationToken ct)
    { if (string.IsNullOrEmpty(s.Descriptions)) return new(ImmutableDictionary<CultureInfo, string>.Empty); var d = JsonSerializer.Deserialize<Dictionary<string, string>>(s.Descriptions) ?? new(); return new(d.ToImmutableDictionary(kv => CultureInfo.GetCultureInfo(kv.Key), kv => kv.Value)); }

    public ValueTask<ImmutableDictionary<CultureInfo, string>> GetDisplayNamesAsync(OidcScope s, CancellationToken ct)
    { if (string.IsNullOrEmpty(s.DisplayNames)) return new(ImmutableDictionary<CultureInfo, string>.Empty); var d = JsonSerializer.Deserialize<Dictionary<string, string>>(s.DisplayNames) ?? new(); return new(d.ToImmutableDictionary(kv => CultureInfo.GetCultureInfo(kv.Key), kv => kv.Value)); }

    public ValueTask<ImmutableDictionary<string, JsonElement>> GetPropertiesAsync(OidcScope s, CancellationToken ct)
    { if (string.IsNullOrEmpty(s.Properties)) return new(ImmutableDictionary<string, JsonElement>.Empty); return new(JsonSerializer.Deserialize<ImmutableDictionary<string, JsonElement>>(s.Properties) ?? ImmutableDictionary<string, JsonElement>.Empty); }

    public ValueTask<ImmutableArray<string>> GetResourcesAsync(OidcScope s, CancellationToken ct) =>
        new(string.IsNullOrEmpty(s.Resources) ? ImmutableArray<string>.Empty : JsonSerializer.Deserialize<ImmutableArray<string>>(s.Resources));

    public ValueTask<OidcScope> InstantiateAsync(CancellationToken ct) => new(new OidcScope());

    public async IAsyncEnumerable<OidcScope> ListAsync(int? count, int? offset, [EnumeratorCancellation] CancellationToken ct)
    { var q = _db.Select<OidcScope>().OrderBy(s => s.Id); if (offset.HasValue) q = q.Skip(offset.Value); if (count.HasValue) q = q.Take(count.Value); foreach (var s in await q.ToListAsync(ct)) yield return s; }

    public async IAsyncEnumerable<TResult> ListAsync<TState, TResult>(Func<IQueryable<OidcScope>, TState, IQueryable<TResult>> q, TState state, [EnumeratorCancellation] CancellationToken ct) { yield break; }

    public ValueTask SetDescriptionAsync(OidcScope s, string? v, CancellationToken ct) { s.Description = v; return default; }
    public ValueTask SetDisplayNameAsync(OidcScope s, string? v, CancellationToken ct) { s.DisplayName = v; return default; }
    public ValueTask SetNameAsync(OidcScope s, string? v, CancellationToken ct) { s.Name = v; return default; }

    public ValueTask SetDescriptionsAsync(OidcScope s, ImmutableDictionary<CultureInfo, string> v, CancellationToken ct)
    { s.Descriptions = v.Count > 0 ? JsonSerializer.Serialize(v.ToDictionary(kv => kv.Key.Name, kv => kv.Value)) : null; return default; }

    public ValueTask SetDisplayNamesAsync(OidcScope s, ImmutableDictionary<CultureInfo, string> v, CancellationToken ct)
    { s.DisplayNames = v.Count > 0 ? JsonSerializer.Serialize(v.ToDictionary(kv => kv.Key.Name, kv => kv.Value)) : null; return default; }

    public ValueTask SetPropertiesAsync(OidcScope s, ImmutableDictionary<string, JsonElement> v, CancellationToken ct)
    { s.Properties = v.Count > 0 ? JsonSerializer.Serialize(v) : null; return default; }

    public ValueTask SetResourcesAsync(OidcScope s, ImmutableArray<string> v, CancellationToken ct)
    { s.Resources = v.IsDefaultOrEmpty ? null : JsonSerializer.Serialize(v); return default; }

    public async ValueTask UpdateAsync(OidcScope scope, CancellationToken ct) =>
        await _db.Update<OidcScope>().SetSource(scope).ExecuteAffrowsAsync(ct);

    public ValueTask PopulateAsync(OidcScope s, OpenIddictScopeDescriptor d, CancellationToken ct)
    { s.Name = d.Name; s.Description = d.Description; s.DisplayName = d.DisplayName; return default; }

    public ValueTask PopulateAsync(OpenIddictScopeDescriptor d, OidcScope s, CancellationToken ct)
    { d.Name = s.Name; d.Description = s.Description; d.DisplayName = s.DisplayName; return default; }
}
```

- [ ] **Step 4: 创建 FreeSqlAuthorizationStore**

`src/IdentityFold.Infrastructure/OpenIddict/Stores/FreeSqlAuthorizationStore.cs`:
```csharp
using System.Collections.Immutable;
using System.Runtime.CompilerServices;
using System.Text.Json;
using FreeSql;
using IdentityFold.Infrastructure.OpenIddict.Entities;
using IdentityFold.Infrastructure.Persistence;
using OpenIddict.Abstractions;

namespace IdentityFold.Infrastructure.OpenIddict.Stores;

public class FreeSqlAuthorizationStore : IOpenIddictAuthorizationStore<OidcAuthorization>
{
    private readonly IFreeSql _db;
    public FreeSqlAuthorizationStore(IFreeSql db) => _db = db;

    public ValueTask<long> CountAsync(CancellationToken ct) => new(_db.Select<OidcAuthorization>().CountAsync(ct));
    public ValueTask<long> CountAsync<TResult>(Func<IQueryable<OidcAuthorization>, IQueryable<TResult>> q, CancellationToken ct) => throw new NotSupportedException();

    public async ValueTask CreateAsync(OidcAuthorization a, CancellationToken ct)
    { a.Id = SnowflakeIdGenerator.NextId(); await _db.Insert(a).ExecuteAffrowsAsync(ct); }

    public async ValueTask DeleteAsync(OidcAuthorization a, CancellationToken ct) =>
        await _db.Delete<OidcAuthorization>(a.Id).ExecuteAffrowsAsync(ct);

    public async IAsyncEnumerable<OidcAuthorization> FindAsync(string subject, string client, [EnumeratorCancellation] CancellationToken ct)
    { if (!long.TryParse(client, out var cid)) yield break; foreach (var a in await _db.Select<OidcAuthorization>().Where(a => a.Subject == subject && a.ApplicationId == cid).ToListAsync(ct)) yield return a; }

    public async IAsyncEnumerable<OidcAuthorization> FindAsync(string subject, string client, string status, [EnumeratorCancellation] CancellationToken ct)
    { if (!long.TryParse(client, out var cid)) yield break; foreach (var a in await _db.Select<OidcAuthorization>().Where(a => a.Subject == subject && a.ApplicationId == cid && a.Status == status).ToListAsync(ct)) yield return a; }

    public async IAsyncEnumerable<OidcAuthorization> FindAsync(string subject, string client, string status, string type, [EnumeratorCancellation] CancellationToken ct)
    { if (!long.TryParse(client, out var cid)) yield break; foreach (var a in await _db.Select<OidcAuthorization>().Where(a => a.Subject == subject && a.ApplicationId == cid && a.Status == status && a.Type == type).ToListAsync(ct)) yield return a; }

    public async IAsyncEnumerable<OidcAuthorization> FindAsync(string subject, string client, string status, string type, ImmutableArray<string> scopes, [EnumeratorCancellation] CancellationToken ct)
    { await foreach (var a in FindAsync(subject, client, status, type, ct)) yield return a; }

    public async IAsyncEnumerable<OidcAuthorization> FindByApplicationIdAsync(string id, [EnumeratorCancellation] CancellationToken ct)
    { if (!long.TryParse(id, out var aid)) yield break; foreach (var a in await _db.Select<OidcAuthorization>().Where(a => a.ApplicationId == aid).ToListAsync(ct)) yield return a; }

    public ValueTask<OidcAuthorization?> FindByIdAsync(string id, CancellationToken ct) =>
        long.TryParse(id, out var lid) ? new(_db.Select<OidcAuthorization>().Where(a => a.Id == lid).FirstAsync(ct)) : new((OidcAuthorization?)null);

    public async IAsyncEnumerable<OidcAuthorization> FindBySubjectAsync(string subject, [EnumeratorCancellation] CancellationToken ct)
    { foreach (var a in await _db.Select<OidcAuthorization>().Where(a => a.Subject == subject).ToListAsync(ct)) yield return a; }

    public ValueTask<string?> GetApplicationIdAsync(OidcAuthorization a, CancellationToken ct) => new(a.ApplicationId?.ToString());
    public ValueTask<DateTimeOffset?> GetCreationDateAsync(OidcAuthorization a, CancellationToken ct) => new(a.CreationDate.HasValue ? new DateTimeOffset(a.CreationDate.Value) : null);
    public ValueTask<DateTimeOffset?> GetExpirationDateAsync(OidcAuthorization a, CancellationToken ct) => new(a.ExpirationDate.HasValue ? new DateTimeOffset(a.ExpirationDate.Value) : null);
    public ValueTask<string?> GetIdAsync(OidcAuthorization a, CancellationToken ct) => new(a.Id.ToString());
    public ValueTask<string?> GetStatusAsync(OidcAuthorization a, CancellationToken ct) => new(a.Status);
    public ValueTask<string?> GetSubjectAsync(OidcAuthorization a, CancellationToken ct) => new(a.Subject);
    public ValueTask<string?> GetTypeAsync(OidcAuthorization a, CancellationToken ct) => new(a.Type);

    public ValueTask<ImmutableArray<string>> GetScopesAsync(OidcAuthorization a, CancellationToken ct) =>
        new(string.IsNullOrEmpty(a.Scopes) ? ImmutableArray<string>.Empty : JsonSerializer.Deserialize<ImmutableArray<string>>(a.Scopes));

    public ValueTask<ImmutableDictionary<string, JsonElement>> GetPropertiesAsync(OidcAuthorization a, CancellationToken ct)
    { if (string.IsNullOrEmpty(a.Properties)) return new(ImmutableDictionary<string, JsonElement>.Empty); return new(JsonSerializer.Deserialize<ImmutableDictionary<string, JsonElement>>(a.Properties) ?? ImmutableDictionary<string, JsonElement>.Empty); }

    public ValueTask<OidcAuthorization> InstantiateAsync(CancellationToken ct) => new(new OidcAuthorization());

    public async IAsyncEnumerable<OidcAuthorization> ListAsync(int? count, int? offset, [EnumeratorCancellation] CancellationToken ct)
    { var q = _db.Select<OidcAuthorization>().OrderBy(a => a.Id); if (offset.HasValue) q = q.Skip(offset.Value); if (count.HasValue) q = q.Take(count.Value); foreach (var a in await q.ToListAsync(ct)) yield return a; }

    public async IAsyncEnumerable<TResult> ListAsync<TState, TResult>(Func<IQueryable<OidcAuthorization>, TState, IQueryable<TResult>> q, TState state, [EnumeratorCancellation] CancellationToken ct) { yield break; }

    public async ValueTask<long> PruneAsync(DateTimeOffset threshold, CancellationToken ct) =>
        await _db.Delete<OidcAuthorization>().Where(a => a.ExpirationDate < threshold.UtcDateTime).ExecuteAffrowsAsync(ct);

    public ValueTask SetApplicationIdAsync(OidcAuthorization a, string? id, CancellationToken ct) { a.ApplicationId = long.TryParse(id, out var lid) ? lid : null; return default; }
    public ValueTask SetCreationDateAsync(OidcAuthorization a, DateTimeOffset? d, CancellationToken ct) { a.CreationDate = d?.UtcDateTime; return default; }
    public ValueTask SetExpirationDateAsync(OidcAuthorization a, DateTimeOffset? d, CancellationToken ct) { a.ExpirationDate = d?.UtcDateTime; return default; }
    public ValueTask SetStatusAsync(OidcAuthorization a, string? v, CancellationToken ct) { a.Status = v; return default; }
    public ValueTask SetSubjectAsync(OidcAuthorization a, string? v, CancellationToken ct) { a.Subject = v; return default; }
    public ValueTask SetTypeAsync(OidcAuthorization a, string? v, CancellationToken ct) { a.Type = v; return default; }
    public ValueTask SetScopesAsync(OidcAuthorization a, ImmutableArray<string> v, CancellationToken ct) { a.Scopes = v.IsDefaultOrEmpty ? null : JsonSerializer.Serialize(v); return default; }
    public ValueTask SetPropertiesAsync(OidcAuthorization a, ImmutableDictionary<string, JsonElement> v, CancellationToken ct) { a.Properties = v.Count > 0 ? JsonSerializer.Serialize(v) : null; return default; }

    public async ValueTask UpdateAsync(OidcAuthorization a, CancellationToken ct) =>
        await _db.Update<OidcAuthorization>().SetSource(a).ExecuteAffrowsAsync(ct);

    public ValueTask PopulateAsync(OidcAuthorization a, OpenIddictAuthorizationDescriptor d, CancellationToken ct)
    { a.Subject = d.Subject; a.Type = d.Type; a.Status = d.Status; return default; }

    public ValueTask PopulateAsync(OpenIddictAuthorizationDescriptor d, OidcAuthorization a, CancellationToken ct)
    { d.Subject = a.Subject; d.Type = a.Type; d.Status = a.Status; return default; }
}
```

- [ ] **Step 5: 创建 FreeSqlTokenStore**

`src/IdentityFold.Infrastructure/OpenIddict/Stores/FreeSqlTokenStore.cs`:
```csharp
using System.Collections.Immutable;
using System.Runtime.CompilerServices;
using System.Text.Json;
using FreeSql;
using IdentityFold.Infrastructure.OpenIddict.Entities;
using IdentityFold.Infrastructure.Persistence;
using OpenIddict.Abstractions;

namespace IdentityFold.Infrastructure.OpenIddict.Stores;

public class FreeSqlTokenStore : IOpenIddictTokenStore<OidcToken>
{
    private readonly IFreeSql _db;
    public FreeSqlTokenStore(IFreeSql db) => _db = db;

    public ValueTask<long> CountAsync(CancellationToken ct) => new(_db.Select<OidcToken>().CountAsync(ct));
    public ValueTask<long> CountAsync<TResult>(Func<IQueryable<OidcToken>, IQueryable<TResult>> q, CancellationToken ct) => throw new NotSupportedException();

    public async ValueTask CreateAsync(OidcToken t, CancellationToken ct)
    { t.Id = SnowflakeIdGenerator.NextId(); await _db.Insert(t).ExecuteAffrowsAsync(ct); }

    public async ValueTask DeleteAsync(OidcToken t, CancellationToken ct) =>
        await _db.Delete<OidcToken>(t.Id).ExecuteAffrowsAsync(ct);

    public async IAsyncEnumerable<OidcToken> FindAsync(string subject, string client, [EnumeratorCancellation] CancellationToken ct)
    { if (!long.TryParse(client, out var cid)) yield break; foreach (var t in await _db.Select<OidcToken>().Where(t => t.Subject == subject && t.ApplicationId == cid).ToListAsync(ct)) yield return t; }

    public async IAsyncEnumerable<OidcToken> FindAsync(string subject, string client, string status, [EnumeratorCancellation] CancellationToken ct)
    { if (!long.TryParse(client, out var cid)) yield break; foreach (var t in await _db.Select<OidcToken>().Where(t => t.Subject == subject && t.ApplicationId == cid && t.Status == status).ToListAsync(ct)) yield return t; }

    public async IAsyncEnumerable<OidcToken> FindAsync(string subject, string client, string status, string type, [EnumeratorCancellation] CancellationToken ct)
    { if (!long.TryParse(client, out var cid)) yield break; foreach (var t in await _db.Select<OidcToken>().Where(t => t.Subject == subject && t.ApplicationId == cid && t.Status == status && t.Type == type).ToListAsync(ct)) yield return t; }

    public async IAsyncEnumerable<OidcToken> FindByApplicationIdAsync(string id, [EnumeratorCancellation] CancellationToken ct)
    { if (!long.TryParse(id, out var aid)) yield break; foreach (var t in await _db.Select<OidcToken>().Where(t => t.ApplicationId == aid).ToListAsync(ct)) yield return t; }

    public async IAsyncEnumerable<OidcToken> FindByAuthorizationIdAsync(string id, [EnumeratorCancellation] CancellationToken ct)
    { if (!long.TryParse(id, out var aid)) yield break; foreach (var t in await _db.Select<OidcToken>().Where(t => t.AuthorizationId == aid).ToListAsync(ct)) yield return t; }

    public ValueTask<OidcToken?> FindByIdAsync(string id, CancellationToken ct) =>
        long.TryParse(id, out var lid) ? new(_db.Select<OidcToken>().Where(t => t.Id == lid).FirstAsync(ct)) : new((OidcToken?)null);

    public ValueTask<OidcToken?> FindByReferenceIdAsync(string id, CancellationToken ct) =>
        new(_db.Select<OidcToken>().Where(t => t.ReferenceId == id).FirstAsync(ct));

    public async IAsyncEnumerable<OidcToken> FindBySubjectAsync(string subject, [EnumeratorCancellation] CancellationToken ct)
    { foreach (var t in await _db.Select<OidcToken>().Where(t => t.Subject == subject).ToListAsync(ct)) yield return t; }

    public ValueTask<string?> GetApplicationIdAsync(OidcToken t, CancellationToken ct) => new(t.ApplicationId?.ToString());
    public ValueTask<string?> GetAuthorizationIdAsync(OidcToken t, CancellationToken ct) => new(t.AuthorizationId?.ToString());
    public ValueTask<DateTimeOffset?> GetCreationDateAsync(OidcToken t, CancellationToken ct) => new(t.CreationDate.HasValue ? new DateTimeOffset(t.CreationDate.Value) : null);
    public ValueTask<DateTimeOffset?> GetExpirationDateAsync(OidcToken t, CancellationToken ct) => new(t.ExpirationDate.HasValue ? new DateTimeOffset(t.ExpirationDate.Value) : null);
    public ValueTask<string?> GetIdAsync(OidcToken t, CancellationToken ct) => new(t.Id.ToString());
    public ValueTask<string?> GetPayloadAsync(OidcToken t, CancellationToken ct) => new(t.Payload);
    public ValueTask<DateTimeOffset?> GetRedemptionDateAsync(OidcToken t, CancellationToken ct) => new(t.RedemptionDate.HasValue ? new DateTimeOffset(t.RedemptionDate.Value) : null);
    public ValueTask<string?> GetReferenceIdAsync(OidcToken t, CancellationToken ct) => new(t.ReferenceId);
    public ValueTask<string?> GetStatusAsync(OidcToken t, CancellationToken ct) => new(t.Status);
    public ValueTask<string?> GetSubjectAsync(OidcToken t, CancellationToken ct) => new(t.Subject);
    public ValueTask<string?> GetTypeAsync(OidcToken t, CancellationToken ct) => new(t.Type);

    public ValueTask<ImmutableDictionary<string, JsonElement>> GetPropertiesAsync(OidcToken t, CancellationToken ct)
    { if (string.IsNullOrEmpty(t.Properties)) return new(ImmutableDictionary<string, JsonElement>.Empty); return new(JsonSerializer.Deserialize<ImmutableDictionary<string, JsonElement>>(t.Properties) ?? ImmutableDictionary<string, JsonElement>.Empty); }

    public ValueTask<OidcToken> InstantiateAsync(CancellationToken ct) => new(new OidcToken());

    public async IAsyncEnumerable<OidcToken> ListAsync(int? count, int? offset, [EnumeratorCancellation] CancellationToken ct)
    { var q = _db.Select<OidcToken>().OrderBy(t => t.Id); if (offset.HasValue) q = q.Skip(offset.Value); if (count.HasValue) q = q.Take(count.Value); foreach (var t in await q.ToListAsync(ct)) yield return t; }

    public async IAsyncEnumerable<TResult> ListAsync<TState, TResult>(Func<IQueryable<OidcToken>, TState, IQueryable<TResult>> q, TState state, [EnumeratorCancellation] CancellationToken ct) { yield break; }

    public async ValueTask<long> PruneAsync(DateTimeOffset threshold, CancellationToken ct) =>
        await _db.Delete<OidcToken>().Where(t => t.ExpirationDate < threshold.UtcDateTime).ExecuteAffrowsAsync(ct);

    public ValueTask SetApplicationIdAsync(OidcToken t, string? id, CancellationToken ct) { t.ApplicationId = long.TryParse(id, out var lid) ? lid : null; return default; }
    public ValueTask SetAuthorizationIdAsync(OidcToken t, string? id, CancellationToken ct) { t.AuthorizationId = long.TryParse(id, out var lid) ? lid : null; return default; }
    public ValueTask SetCreationDateAsync(OidcToken t, DateTimeOffset? d, CancellationToken ct) { t.CreationDate = d?.UtcDateTime; return default; }
    public ValueTask SetExpirationDateAsync(OidcToken t, DateTimeOffset? d, CancellationToken ct) { t.ExpirationDate = d?.UtcDateTime; return default; }
    public ValueTask SetPayloadAsync(OidcToken t, string? v, CancellationToken ct) { t.Payload = v; return default; }
    public ValueTask SetRedemptionDateAsync(OidcToken t, DateTimeOffset? d, CancellationToken ct) { t.RedemptionDate = d?.UtcDateTime; return default; }
    public ValueTask SetReferenceIdAsync(OidcToken t, string? v, CancellationToken ct) { t.ReferenceId = v; return default; }
    public ValueTask SetStatusAsync(OidcToken t, string? v, CancellationToken ct) { t.Status = v; return default; }
    public ValueTask SetSubjectAsync(OidcToken t, string? v, CancellationToken ct) { t.Subject = v; return default; }
    public ValueTask SetTypeAsync(OidcToken t, string? v, CancellationToken ct) { t.Type = v; return default; }
    public ValueTask SetPropertiesAsync(OidcToken t, ImmutableDictionary<string, JsonElement> v, CancellationToken ct) { t.Properties = v.Count > 0 ? JsonSerializer.Serialize(v) : null; return default; }

    public async ValueTask UpdateAsync(OidcToken t, CancellationToken ct) =>
        await _db.Update<OidcToken>().SetSource(t).ExecuteAffrowsAsync(ct);

    public ValueTask PopulateAsync(OidcToken t, OpenIddictTokenDescriptor d, CancellationToken ct)
    { t.Subject = d.Subject; t.Type = d.Type; t.Status = d.Status; t.Payload = d.Payload; return default; }

    public ValueTask PopulateAsync(OpenIddictTokenDescriptor d, OidcToken t, CancellationToken ct)
    { d.Subject = t.Subject; d.Type = t.Type; d.Status = t.Status; d.Payload = t.Payload; return default; }
}
```

- [ ] **Step 6: 验证并提交**

```bash
dotnet build src/IdentityFold.Infrastructure/IdentityFold.Infrastructure.csproj
git add -A
git commit -m "feat: add OpenIddict FreeSQL stores for all four interfaces"
```

---

## Task 6: ILicenseService + AuthService + Web Program.cs

**Files:**
- Create: `src/IdentityFold.Core/Interfaces/Services/ILicenseService.cs`
- Create: `src/IdentityFold.Core/Interfaces/Services/IAuthService.cs`
- Create: `src/IdentityFold.Core/Services/AuthService.cs`
- Create: `src/IdentityFold.Infrastructure/License/CommunityLicenseService.cs`
- Create: `tests/IdentityFold.Core.Tests/Services/AuthServiceTests.cs`
- Modify: `src/IdentityFold.Web/Program.cs`
- Modify: `src/IdentityFold.Web/appsettings.json`

- [ ] **Step 1: 创建服务接口**

`src/IdentityFold.Core/Interfaces/Services/ILicenseService.cs`:
```csharp
using IdentityFold.Core.Enums;

namespace IdentityFold.Core.Interfaces.Services;

public interface ILicenseService
{
    Edition GetCurrentEdition();
    bool IsFeatureEnabled(Feature feature);
}
```

`src/IdentityFold.Core/Interfaces/Services/IAuthService.cs`:
```csharp
using IdentityFold.Core.Entities;

namespace IdentityFold.Core.Interfaces.Services;

public interface IAuthService
{
    Task<User?> ValidateCredentialsAsync(string username, string password);
    string HashPassword(string password);
}
```

- [ ] **Step 2: 写失败测试**

`tests/IdentityFold.Core.Tests/Services/AuthServiceTests.cs`:
```csharp
using FluentAssertions;
using IdentityFold.Core.Entities;
using IdentityFold.Core.Enums;
using IdentityFold.Core.Interfaces.Repositories;
using IdentityFold.Core.Services;
using NSubstitute;

namespace IdentityFold.Core.Tests.Services;

public class AuthServiceTests
{
    private readonly IUserRepository _repo = Substitute.For<IUserRepository>();
    private readonly AuthService _sut;

    public AuthServiceTests() => _sut = new AuthService(_repo);

    [Fact]
    public async Task ValidateCredentials_UserNotFound_ReturnsNull()
    {
        _repo.FindByUsernameAsync("nobody").Returns((User?)null);
        (await _sut.ValidateCredentialsAsync("nobody", "pass")).Should().BeNull();
    }

    [Fact]
    public async Task ValidateCredentials_UserDisabled_ReturnsNull()
    {
        var user = new User { Status = UserStatus.Disabled,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("pass") };
        _repo.FindByUsernameAsync("test").Returns(user);
        (await _sut.ValidateCredentialsAsync("test", "pass")).Should().BeNull();
    }

    [Fact]
    public async Task ValidateCredentials_WrongPassword_ReturnsNull()
    {
        var user = new User { Status = UserStatus.Active,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("correct") };
        _repo.FindByUsernameAsync("test").Returns(user);
        (await _sut.ValidateCredentialsAsync("test", "wrong")).Should().BeNull();
    }

    [Fact]
    public async Task ValidateCredentials_Locked_ReturnsNull()
    {
        var user = new User { Status = UserStatus.Active,
            LockoutUntil = DateTime.UtcNow.AddHours(1),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("pass") };
        _repo.FindByUsernameAsync("test").Returns(user);
        (await _sut.ValidateCredentialsAsync("test", "pass")).Should().BeNull();
    }

    [Fact]
    public async Task ValidateCredentials_ValidCredentials_ReturnsUser()
    {
        var user = new User { Id = 1, Username = "admin", Status = UserStatus.Active,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123") };
        _repo.FindByUsernameAsync("admin").Returns(user);
        var result = await _sut.ValidateCredentialsAsync("admin", "Admin@123");
        result.Should().NotBeNull();
        result!.Id.Should().Be(1);
    }
}
```

- [ ] **Step 3: 运行测试确认失败**

```bash
dotnet test tests/IdentityFold.Core.Tests/IdentityFold.Core.Tests.csproj
```

期望：编译错误 `AuthService not found`

- [ ] **Step 4: 实现 AuthService 和 CommunityLicenseService**

`src/IdentityFold.Core/Services/AuthService.cs`:
```csharp
using BCrypt.Net;
using IdentityFold.Core.Entities;
using IdentityFold.Core.Enums;
using IdentityFold.Core.Interfaces.Repositories;
using IdentityFold.Core.Interfaces.Services;

namespace IdentityFold.Core.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepo;
    public AuthService(IUserRepository userRepo) => _userRepo = userRepo;

    public async Task<User?> ValidateCredentialsAsync(string username, string password)
    {
        var user = await _userRepo.FindByUsernameAsync(username);
        if (user is null) return null;
        if (user.Status != UserStatus.Active) return null;
        if (user.LockoutUntil.HasValue && user.LockoutUntil > DateTime.UtcNow) return null;
        if (!BCrypt.Verify(password, user.PasswordHash)) return null;
        return user;
    }

    public string HashPassword(string password) => BCrypt.HashPassword(password, workFactor: 12);
}
```

`src/IdentityFold.Infrastructure/License/CommunityLicenseService.cs`:
```csharp
using IdentityFold.Core.Enums;
using IdentityFold.Core.Interfaces.Services;

namespace IdentityFold.Infrastructure.License;

public class CommunityLicenseService : ILicenseService
{
    public Edition GetCurrentEdition() => Edition.Community;
    public bool IsFeatureEnabled(Feature feature) => false;
}
```

- [ ] **Step 5: 运行测试确认通过**

```bash
dotnet test tests/IdentityFold.Core.Tests/IdentityFold.Core.Tests.csproj
```

期望：`Passed! - 5 tests passed, 0 failed`

- [ ] **Step 6: 配置 appsettings.json**

`src/IdentityFold.Web/appsettings.json`:
```json
{
  "ConnectionStrings": {
    "Default": "Server=localhost;Port=3306;Database=identityfold_dev;Uid=root;Pwd=identityfold;"
  },
  "Database": { "Type": "mysql" },
  "Snowflake": { "WorkerId": "1" },
  "Logging": {
    "LogLevel": { "Default": "Information", "Microsoft.AspNetCore": "Warning" }
  },
  "AllowedHosts": "*"
}
```

- [ ] **Step 7: 配置 Web Program.cs**

`src/IdentityFold.Web/Program.cs`:
```csharp
using IdentityFold.Core.Entities;
using IdentityFold.Core.Enums;
using IdentityFold.Core.Interfaces.Repositories;
using IdentityFold.Core.Interfaces.Services;
using IdentityFold.Infrastructure;
using IdentityFold.Infrastructure.OpenIddict.Entities;
using IdentityFold.Infrastructure.OpenIddict.Stores;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
builder.Services.AddAntDesign();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath  = "/login";
        options.LogoutPath = "/logout";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
    });

builder.Services.AddAuthorization();

builder.Services.AddOpenIddict()
    .AddCore(options =>
    {
        options.SetDefaultApplicationEntity<OidcApplication>()
               .SetDefaultAuthorizationEntity<OidcAuthorization>()
               .SetDefaultScopeEntity<OidcScope>()
               .SetDefaultTokenEntity<OidcToken>()
               .AddApplicationStore<FreeSqlApplicationStore>()
               .AddAuthorizationStore<FreeSqlAuthorizationStore>()
               .AddScopeStore<FreeSqlScopeStore>()
               .AddTokenStore<FreeSqlTokenStore>();
    })
    .AddServer(options =>
    {
        options.SetAuthorizationEndpointUris("/connect/authorize")
               .SetTokenEndpointUris("/connect/token")
               .SetUserinfoEndpointUris("/connect/userinfo")
               .SetLogoutEndpointUris("/connect/logout");

        options.AllowAuthorizationCodeFlow()
               .AllowClientCredentialsFlow()
               .AllowRefreshTokenFlow();

        options.AddDevelopmentEncryptionCertificate()
               .AddDevelopmentSigningCertificate();

        options.UseAspNetCore()
               .EnableAuthorizationEndpointPassthrough()
               .EnableTokenEndpointPassthrough()
               .EnableUserinfoEndpointPassthrough()
               .EnableLogoutEndpointPassthrough();
    })
    .AddValidation(options =>
    {
        options.UseLocalServer();
        options.UseAspNetCore();
    });

var app = builder.Build();

// 初始化默认管理员
using (var scope = app.Services.CreateScope())
{
    var userRepo    = scope.ServiceProvider.GetRequiredService<IUserRepository>();
    var authService = scope.ServiceProvider.GetRequiredService<IAuthService>();
    if (await userRepo.FindByUsernameAsync("admin") is null)
    {
        await userRepo.CreateAsync(new User
        {
            Username     = "admin",
            Email        = "admin@identityfold.local",
            PasswordHash = authService.HashPassword("Admin@123456"),
            Status       = UserStatus.Active
        });
    }
}

if (!app.Environment.IsDevelopment()) { app.UseExceptionHandler("/Error"); app.UseHsts(); }
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();
app.MapBlazorHub();
app.MapFallbackToPage("/_Host");
app.Run();
```

- [ ] **Step 8: 验证并提交**

```bash
dotnet build src/IdentityFold.Web/IdentityFold.Web.csproj
git add -A
git commit -m "feat: add AuthService, LicenseService, and configure Web Program.cs"
```

---

## Task 7: 管理员登录页面

**Files:**
- Create: `src/IdentityFold.Web/Pages/Login.cshtml`
- Create: `src/IdentityFold.Web/Pages/Login.cshtml.cs`
- Create: `src/IdentityFold.Web/Pages/Logout.cshtml`
- Create: `src/IdentityFold.Web/Pages/Logout.cshtml.cs`

- [ ] **Step 1: 创建登录页**

`src/IdentityFold.Web/Pages/Login.cshtml`:
```html
@page
@model IdentityFold.Web.Pages.LoginModel
<!DOCTYPE html>
<html lang="zh-CN">
<head>
    <meta charset="utf-8" />
    <title>登录 - IdentityFold</title>
    <style>
        body{font-family:-apple-system,sans-serif;background:#f0f2f5;display:flex;align-items:center;justify-content:center;min-height:100vh;margin:0}
        .box{background:#fff;border-radius:8px;padding:40px;width:360px;box-shadow:0 2px 8px rgba(0,0,0,.15)}
        h1{font-size:24px;text-align:center;margin-bottom:32px;color:#262626}
        label{display:block;margin-bottom:4px;color:#595959;font-size:14px}
        input[type=text],input[type=password]{width:100%;padding:8px 12px;border:1px solid #d9d9d9;border-radius:6px;font-size:14px;box-sizing:border-box;margin-bottom:16px}
        button{width:100%;padding:10px;background:#1677ff;color:#fff;border:none;border-radius:6px;font-size:16px;cursor:pointer}
        .error{color:#ff4d4f;font-size:13px;margin-bottom:12px}
    </style>
</head>
<body>
<div class="box">
    <h1>IdentityFold</h1>
    <form method="post">
        @if (!string.IsNullOrEmpty(Model.ErrorMessage))
        {
            <p class="error">@Model.ErrorMessage</p>
        }
        <label>用户名</label>
        <input type="text" name="Username" value="@Model.Username" required autofocus />
        <label>密码</label>
        <input type="password" name="Password" required />
        <input type="hidden" name="ReturnUrl" value="@Model.ReturnUrl" />
        @Html.AntiForgeryToken()
        <button type="submit">登录</button>
    </form>
</div>
</body>
</html>
```

`src/IdentityFold.Web/Pages/Login.cshtml.cs`:
```csharp
using System.Security.Claims;
using IdentityFold.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IdentityFold.Web.Pages;

public class LoginModel : PageModel
{
    private readonly IAuthService _auth;
    public LoginModel(IAuthService auth) => _auth = auth;

    [BindProperty] public string Username { get; set; } = string.Empty;
    public string? ErrorMessage { get; set; }
    public string ReturnUrl { get; set; } = "/";

    public void OnGet(string? returnUrl = null) => ReturnUrl = returnUrl ?? "/";

    public async Task<IActionResult> OnPostAsync(string password, string? returnUrl = null)
    {
        ReturnUrl = returnUrl ?? "/";
        var user = await _auth.ValidateCredentialsAsync(Username, password);
        if (user is null) { ErrorMessage = "用户名或密码错误"; return Page(); }

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name,           user.Username),
            new Claim(ClaimTypes.Email,          user.Email)
        };
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)));

        return LocalRedirect(ReturnUrl);
    }
}
```

`src/IdentityFold.Web/Pages/Logout.cshtml`:
```html
@page
@model IdentityFold.Web.Pages.LogoutModel
```

`src/IdentityFold.Web/Pages/Logout.cshtml.cs`:
```csharp
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IdentityFold.Web.Pages;

public class LogoutModel : PageModel
{
    public async Task<IActionResult> OnGetAsync()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Redirect("/login");
    }
}
```

- [ ] **Step 2: 验证并提交**

```bash
dotnet build src/IdentityFold.Web/IdentityFold.Web.csproj
git add -A
git commit -m "feat: add login and logout Razor pages"
```

---

## Task 8: Docker 生产配置与烟雾测试

**Files:**
- Create: `src/IdentityFold.Web/Dockerfile`
- Create: `docker-compose.yml`

- [ ] **Step 1: 烟雾测试 — 启动应用验证登录**

```bash
docker compose -f docker-compose.dev.yml up -d
dotnet run --project src/IdentityFold.Web/IdentityFold.Web.csproj
```

打开 `https://localhost:5001/login`，用 `admin` / `Admin@123456` 登录。

期望：登录成功跳转到 `/`，浏览器无报错，数据库中 `users` 表有一条记录。

- [ ] **Step 2: 创建 Web Dockerfile**

`src/IdentityFold.Web/Dockerfile`:
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 5001

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/IdentityFold.Web/IdentityFold.Web.csproj",             "src/IdentityFold.Web/"]
COPY ["src/IdentityFold.Core/IdentityFold.Core.csproj",           "src/IdentityFold.Core/"]
COPY ["src/IdentityFold.Infrastructure/IdentityFold.Infrastructure.csproj", "src/IdentityFold.Infrastructure/"]
RUN dotnet restore "src/IdentityFold.Web/IdentityFold.Web.csproj"
COPY . .
RUN dotnet publish "src/IdentityFold.Web/IdentityFold.Web.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "IdentityFold.Web.dll"]
```

- [ ] **Step 3: 创建生产 docker-compose**

`docker-compose.yml`:
```yaml
version: '3.8'
services:
  identityfold-web:
    build:
      context: .
      dockerfile: src/IdentityFold.Web/Dockerfile
    ports:
      - "5001:5001"
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - ASPNETCORE_URLS=http://+:5001
      - ConnectionStrings__Default=Server=mysql;Port=3306;Database=identityfold;Uid=root;Pwd=${MYSQL_ROOT_PASSWORD};
      - Database__Type=${DB_TYPE:-mysql}
      - Snowflake__WorkerId=1
    depends_on:
      - mysql
      - redis

  mysql:
    image: mysql:8
    environment:
      MYSQL_ROOT_PASSWORD: ${MYSQL_ROOT_PASSWORD:-identityfold}
      MYSQL_DATABASE: identityfold
    volumes:
      - mysql_data:/var/lib/mysql

  redis:
    image: redis:7-alpine
    volumes:
      - redis_data:/data

volumes:
  mysql_data:
  redis_data:
```

- [ ] **Step 4: 运行全部测试**

```bash
dotnet test IdentityFold.sln
```

期望：`Passed! - 5 tests passed, 0 failed`

- [ ] **Step 5: 最终提交**

```bash
git add -A
git commit -m "feat: add Dockerfile and production docker-compose — Plan 1 complete"
```

---

## Plan 1 交付检查清单

- [ ] `dotnet build IdentityFold.sln` 无错误
- [ ] `dotnet test IdentityFold.sln` 全部通过
- [ ] `docker compose -f docker-compose.dev.yml up -d` 启动 MySQL 和 Redis
- [ ] `dotnet run --project src/IdentityFold.Web` 后能打开 `/login`
- [ ] `admin` / `Admin@123456` 登录成功跳转首页
- [ ] FreeSQL AutoSyncStructure 自动建表（可在 MySQL 中执行 `SHOW TABLES` 确认）
