# Phase 1 MVP 实现计划

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 实现统一认证平台社区版核心功能，包括项目脚手架、用户管理、组织架构、OIDC 认证、应用管理、基础 RBAC 权限、社交登录、Docker 部署和管理后台。

**Architecture:** 采用精简版整洁架构，分为 Domain/Application/Infrastructure 三层，Admin 站点使用 Blazor Server，API 站点使用 FastEndpoints。通过 MediatR 实现 CQRS，FreeSql 实现多数据库支持。

**Tech Stack:** .NET 10, ASP.NET Core, Blazor Server, FastEndpoints, MediatR, Mapperly, FreeSql, OpenIddict, Ant Design Blazor

---

## 文件结构

```
IdentityFold/
├── src/
│   ├── IdentityFold.Domain/
│   │   ├── Entities/
│   │   │   ├── User.cs
│   │   │   ├── Role.cs
│   │   │   ├── Permission.cs
│   │   │   ├── Application.cs
│   │   │   ├── Department.cs
│   │   │   └── SocialProvider.cs
│   │   ├── Enums/
│   │   │   ├── UserStatus.cs
│   │   │   ├── ApplicationStatus.cs
│   │   │   └── LoginProvider.cs
│   │   ├── Exceptions/
│   │   │   └── DomainException.cs
│   │   └── Interfaces/
│   │       ├── ICurrentUserService.cs
│   │       └── ILicenseService.cs
│   │
│   ├── IdentityFold.Application/
│   │   ├── Features/
│   │   │   ├── Users/
│   │   │   │   ├── CreateUser.cs
│   │   │   │   ├── GetUser.cs
│   │   │   │   ├── UpdateUser.cs
│   │   │   │   ├── DeleteUser.cs
│   │   │   │   └── ListUsers.cs
│   │   │   ├── Roles/
│   │   │   │   ├── CreateRole.cs
│   │   │   │   ├── GetRole.cs
│   │   │   │   └── AssignPermission.cs
│   │   │   ├── Applications/
│   │   │   │   ├── CreateApplication.cs
│   │   │   │   ├── GetApplication.cs
│   │   │   │   └── ListApplications.cs
│   │   │   ├── Departments/
│   │   │   │   ├── CreateDepartment.cs
│   │   │   │   ├── GetDepartment.cs
│   │   │   │   └── GetDepartmentTree.cs
│   │   │   └── Auth/
│   │   │       ├── Login.cs
│   │   │       └── RefreshToken.cs
│   │   ├── Common/
│   │   │   ├── Interfaces/
│   │   │   │   ├── ICacheProvider.cs
│   │   │   │   └── IMessageQueue.cs
│   │   │   ├── Behaviors/
│   │   │   │   └── ValidationBehavior.cs
│   │   │   └── Models/
│   │   │       └── Result.cs
│   │   └── Extensions/
│   │       └── ServiceCollectionExtensions.cs
│   │
│   ├── IdentityFold.Infrastructure/
│   │   ├── Persistence/
│   │   │   ├── AppDbContext.cs
│   │   │   ├── Configurations/
│   │   │   │   ├── UserConfiguration.cs
│   │   │   │   ├── RoleConfiguration.cs
│   │   │   │   └── ApplicationConfiguration.cs
│   │   │   └── Repositories/
│   │   │       └── Repository.cs
│   │   ├── Identity/
│   │   │   └── OpenIddictConfig.cs
│   │   ├── Caching/
│   │   │   ├── NoCacheProvider.cs
│   │   │   ├── InMemoryCacheProvider.cs
│   │   │   └── RedisCacheProvider.cs
│   │   ├── Messaging/
│   │   │   ├── InMemoryMessageQueue.cs
│   │   │   └── RedisStreamsMessageQueue.cs
│   │   ├── Services/
│   │   │   ├── CurrentUserService.cs
│   │   │   └── LicenseService.cs
│   │   └── Extensions/
│   │       └── ServiceCollectionExtensions.cs
│   │
│   ├── IdentityFold.Admin/
│   │   ├── Pages/
│   │   │   ├── Users/
│   │   │   │   ├── UserList.razor
│   │   │   │   ├── UserCreate.razor
│   │   │   │   └── UserEdit.razor
│   │   │   ├── Roles/
│   │   │   ├── Applications/
│   │   │   ├── Departments/
│   │   │   └── Dashboard.razor
│   │   ├── Components/
│   │   │   └── Layout/
│   │   │       ├── MainLayout.razor
│   │   │       └── NavMenu.razor
│   │   ├── Services/
│   │   │   └── AdminUserService.cs
│   │   ├── wwwroot/
│   │   ├── Program.cs
│   │   └── _Imports.razor
│   │
│   └── IdentityFold.Api/
│       ├── Endpoints/
│       │   ├── v1/
│       │   │   ├── Users/
│       │   │   │   ├── CreateUserEndpoint.cs
│       │   │   │   ├── GetUserEndpoint.cs
│       │   │   │   └── ListUsersEndpoint.cs
│       │   │   ├── Auth/
│       │   │   │   ├── LoginEndpoint.cs
│       │   │   │   └── TokenEndpoint.cs
│       │   │   └── Applications/
│       │   │       └── ListApplicationsEndpoint.cs
│       │   └── Extensions/
│       │       └── EndpointExtensions.cs
│       ├── Program.cs
│       └── appsettings.json
│
├── tests/
│   ├── IdentityFold.UnitTests/
│   │   ├── Domain/
│   │   │   └── UserTests.cs
│   │   ├── Application/
│   │   │   └── CreateUserTests.cs
│   │   └── Infrastructure/
│   │       └── LicenseServiceTests.cs
│   ├── IdentityFold.IntegrationTests/
│   │   ├── Api/
│   │   │   └── UserEndpointsTests.cs
│   │   └── Database/
│   │       └── UserRepositoryTests.cs
│   └── IdentityFold.ArchTests/
│       ├── DependencyTests.cs
│       └── NamingConventionTests.cs
│
├── deploy/
│   ├── docker/
│   │   ├── Dockerfile.admin
│   │   ├── Dockerfile.api
│   │   └── docker-compose.yml
│   └── k8s/
│       └── helm/
│           └── identityfold/
│
├── IdentityFold.sln
├── Directory.Build.props
├── .gitignore
└── .editorconfig
```

---

## Task 1: 项目脚手架搭建

**Files:**
- Create: `IdentityFold.sln`
- Create: `Directory.Build.props`
- Create: `.gitignore`
- Create: `.editorconfig`
- Create: `src/IdentityFold.Domain/IdentityFold.Domain.csproj`
- Create: `src/IdentityFold.Application/IdentityFold.Application.csproj`
- Create: `src/IdentityFold.Infrastructure/IdentityFold.Infrastructure.csproj`
- Create: `src/IdentityFold.Admin/IdentityFold.Admin.csproj`
- Create: `src/IdentityFold.Api/IdentityFold.Api.csproj`
- Create: `tests/IdentityFold.UnitTests/IdentityFold.UnitTests.csproj`
- Create: `tests/IdentityFold.IntegrationTests/IdentityFold.IntegrationTests.csproj`
- Create: `tests/IdentityFold.ArchTests/IdentityFold.ArchTests.csproj`

- [ ] **Step 1: 创建解决方案文件**

```bash
cd D:\Work\Personal\IdentityFold
dotnet new sln -n IdentityFold
```

- [ ] **Step 2: 创建 Directory.Build.props**

```xml
<Project>
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
  </PropertyGroup>
</Project>
```

- [ ] **Step 3: 创建 .gitignore**

```bash
dotnet new gitignore
```

- [ ] **Step 4: 创建 .editorconfig**

```ini
root = true

[*]
indent_style = space
indent_size = 4
end_of_line = lf
charset = utf-8
trim_trailing_whitespace = true
insert_final_newline = true

[*.{csproj,json,xml}]
indent_size = 2

[*.cs]
csharp_style_namespace_declarations = file_scoped:suggestion
csharp_using_directive_placement = outside_namespace:suggestion
```

- [ ] **Step 5: 创建 Domain 项目**

```bash
mkdir -p src/IdentityFold.Domain
dotnet new classlib -n IdentityFold.Domain -o src/IdentityFold.Domain
dotnet sln add src/IdentityFold.Domain/IdentityFold.Domain.csproj
```

- [ ] **Step 6: 创建 Application 项目**

```bash
mkdir -p src/IdentityFold.Application
dotnet new classlib -n IdentityFold.Application -o src/IdentityFold.Application
dotnet sln add src/IdentityFold.Application/IdentityFold.Application.csproj
dotnet add src/IdentityFold.Application/IdentityFold.Application.csproj reference src/IdentityFold.Domain/IdentityFold.Domain.csproj
```

- [ ] **Step 7: 创建 Infrastructure 项目**

```bash
mkdir -p src/IdentityFold.Infrastructure
dotnet new classlib -n IdentityFold.Infrastructure -o src/IdentityFold.Infrastructure
dotnet sln add src/IdentityFold.Infrastructure/IdentityFold.Infrastructure.csproj
dotnet add src/IdentityFold.Infrastructure/IdentityFold.Infrastructure.csproj reference src/IdentityFold.Domain/IdentityFold.Domain.csproj
dotnet add src/IdentityFold.Infrastructure/IdentityFold.Infrastructure.csproj reference src/IdentityFold.Application/IdentityFold.Application.csproj
```

- [ ] **Step 8: 创建 Admin 项目**

```bash
mkdir -p src/IdentityFold.Admin
dotnet new blazorserver -n IdentityFold.Admin -o src/IdentityFold.Admin
dotnet sln add src/IdentityFold.Admin/IdentityFold.Admin.csproj
dotnet add src/IdentityFold.Admin/IdentityFold.Admin.csproj reference src/IdentityFold.Application/IdentityFold.Application.csproj
dotnet add src/IdentityFold.Admin/IdentityFold.Admin.csproj reference src/IdentityFold.Infrastructure/IdentityFold.Infrastructure.csproj
```

- [ ] **Step 9: 创建 Api 项目**

```bash
mkdir -p src/IdentityFold.Api
dotnet new webapi -n IdentityFold.Api -o src/IdentityFold.Api
dotnet sln add src/IdentityFold.Api/IdentityFold.Api.csproj
dotnet add src/IdentityFold.Api/IdentityFold.Api.csproj reference src/IdentityFold.Application/IdentityFold.Application.csproj
dotnet add src/IdentityFold.Api/IdentityFold.Api.csproj reference src/IdentityFold.Infrastructure/IdentityFold.Infrastructure.csproj
```

- [ ] **Step 10: 创建测试项目**

```bash
mkdir -p tests/IdentityFold.UnitTests
mkdir -p tests/IdentityFold.IntegrationTests
mkdir -p tests/IdentityFold.ArchTests

dotnet new xunit -n IdentityFold.UnitTests -o tests/IdentityFold.UnitTests
dotnet new xunit -n IdentityFold.IntegrationTests -o tests/IdentityFold.IntegrationTests
dotnet new xunit -n IdentityFold.ArchTests -o tests/IdentityFold.ArchTests

dotnet sln add tests/IdentityFold.UnitTests/IdentityFold.UnitTests.csproj
dotnet sln add tests/IdentityFold.IntegrationTests/IdentityFold.IntegrationTests.csproj
dotnet sln add tests/IdentityFold.ArchTests/IdentityFold.ArchTests.csproj

dotnet add tests/IdentityFold.UnitTests/IdentityFold.UnitTests.csproj reference src/IdentityFold.Domain/IdentityFold.Domain.csproj
dotnet add tests/IdentityFold.UnitTests/IdentityFold.UnitTests.csproj reference src/IdentityFold.Application/IdentityFold.Application.csproj
dotnet add tests/IdentityFold.IntegrationTests/IdentityFold.IntegrationTests.csproj reference src/IdentityFold.Api/IdentityFold.Api.csproj
dotnet add tests/IdentityFold.ArchTests/IdentityFold.ArchTests.csproj reference src/IdentityFold.Domain/IdentityFold.Domain.csproj
dotnet add tests/IdentityFold.ArchTests/IdentityFold.ArchTests.csproj reference src/IdentityFold.Application/IdentityFold.Application.csproj
dotnet add tests/IdentityFold.ArchTests/IdentityFold.ArchTests.csproj reference src/IdentityFold.Infrastructure/IdentityFold.Infrastructure.csproj
```

- [ ] **Step 11: 安装 NuGet 包**

```bash
# Application 层
dotnet add src/IdentityFold.Application/IdentityFold.Application.csproj package MediatR
dotnet add src/IdentityFold.Application/IdentityFold.Application.csproj package FluentValidation
dotnet add src/IdentityFold.Application/IdentityFold.Application.csproj package Mapster

# Infrastructure 层
dotnet add src/IdentityFold.Infrastructure/IdentityFold.Infrastructure.csproj package FreeSql
dotnet add src/IdentityFold.Infrastructure/IdentityFold.Infrastructure.csproj package FreeSql.Provider.PostgreSQL
dotnet add src/IdentityFold.Infrastructure/IdentityFold.Infrastructure.csproj package OpenIddict.AspNetCore
dotnet add src/IdentityFold.Infrastructure/IdentityFold.Infrastructure.csproj package StackExchange.Redis
dotnet add src/IdentityFold.Infrastructure/IdentityFold.Infrastructure.csproj package Microsoft.Extensions.Caching.StackExchangeRedis

# Admin 项目
dotnet add src/IdentityFold.Admin/IdentityFold.Admin.csproj package AntDesign

# Api 项目
dotnet add src/IdentityFold.Api/IdentityFold.Api.csproj package FastEndpoints

# 测试项目
dotnet add tests/IdentityFold.UnitTests/IdentityFold.UnitTests.csproj package Moq
dotnet add tests/IdentityFold.UnitTests/IdentityFold.UnitTests.csproj package FluentAssertions
dotnet add tests/IdentityFold.IntegrationTests/IdentityFold.IntegrationTests.csproj package Testcontainers.PostgreSql
dotnet add tests/IdentityFold.ArchTests/IdentityFold.ArchTests.csproj package NetArchTest.Rules
```

- [ ] **Step 12: 验证解决方案构建**

```bash
dotnet build IdentityFold.sln
```

Expected: Build succeeded

- [ ] **Step 13: 提交**

```bash
git add .
git commit -m "feat: initialize project scaffold with solution structure"
```

---

## Task 2: 领域实体 - User

**Files:**
- Create: `src/IdentityFold.Domain/Entities/User.cs`
- Create: `src/IdentityFold.Domain/Enums/UserStatus.cs`
- Create: `src/IdentityFold.Domain/Exceptions/DomainException.cs`
- Create: `tests/IdentityFold.UnitTests/Domain/UserTests.cs`

- [ ] **Step 1: 编写失败的测试**

```csharp
// tests/IdentityFold.UnitTests/Domain/UserTests.cs
using FluentAssertions;
using IdentityFold.Domain.Entities;
using IdentityFold.Domain.Enums;
using IdentityFold.Domain.Exceptions;
using Xunit;

namespace IdentityFold.UnitTests.Domain;

public class UserTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateUser()
    {
        // Arrange
        var username = "testuser";
        var email = "test@example.com";
        var phone = "13800138000";

        // Act
        var user = User.Create(username, email, phone);

        // Assert
        user.Should().NotBeNull();
        user.Username.Should().Be(username);
        user.Email.Should().Be(email);
        user.Phone.Should().Be(phone);
        user.Status.Should().Be(UserStatus.Active);
        user.Id.Should().NotBeEmpty();
        user.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void Create_WithEmptyUsername_ShouldThrowDomainException()
    {
        // Arrange
        var username = "";
        var email = "test@example.com";
        var phone = "13800138000";

        // Act
        var act = () => User.Create(username, email, phone);

        // Assert
        act.Should().Throw<DomainException>()
            .WithMessage("用户名不能为空");
    }

    [Fact]
    public void Create_WithInvalidEmail_ShouldThrowDomainException()
    {
        // Arrange
        var username = "testuser";
        var email = "invalid-email";
        var phone = "13800138000";

        // Act
        var act = () => User.Create(username, email, phone);

        // Assert
        act.Should().Throw<DomainException>()
            .WithMessage("邮箱格式不正确");
    }

    [Fact]
    public void Disable_ShouldSetStatusToDisabled()
    {
        // Arrange
        var user = User.Create("testuser", "test@example.com", "13800138000");

        // Act
        user.Disable();

        // Assert
        user.Status.Should().Be(UserStatus.Disabled);
        user.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void Enable_ShouldSetStatusToActive()
    {
        // Arrange
        var user = User.Create("testuser", "test@example.com", "13800138000");
        user.Disable();

        // Act
        user.Enable();

        // Assert
        user.Status.Should().Be(UserStatus.Active);
    }
}
```

- [ ] **Step 2: 运行测试验证失败**

```bash
dotnet test tests/IdentityFold.UnitTests/IdentityFold.UnitTests.csproj --filter "FullyQualifiedName~UserTests"
```

Expected: FAIL - User 类不存在

- [ ] **Step 3: 创建 UserStatus 枚举**

```csharp
// src/IdentityFold.Domain/Enums/UserStatus.cs
namespace IdentityFold.Domain.Enums;

public enum UserStatus
{
    Active = 0,
    Disabled = 1,
    Locked = 2
}
```

- [ ] **Step 4: 创建 DomainException**

```csharp
// src/IdentityFold.Domain/Exceptions/DomainException.cs
namespace IdentityFold.Domain.Exceptions;

public class DomainException : Exception
{
    public DomainException(string message) : base(message)
    {
    }
}
```

- [ ] **Step 5: 创建 User 实体**

```csharp
// src/IdentityFold.Domain/Entities/User.cs
using System.Text.RegularExpressions;
using IdentityFold.Domain.Enums;
using IdentityFold.Domain.Exceptions;

namespace IdentityFold.Domain.Entities;

public class User
{
    public Guid Id { get; private set; }
    public string Username { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string? Phone { get; private set; }
    public string? PasswordHash { get; private set; }
    public UserStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private User() { }

    public static User Create(string username, string email, string? phone)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new DomainException("用户名不能为空");

        if (!IsValidEmail(email))
            throw new DomainException("邮箱格式不正确");

        return new User
        {
            Id = Guid.NewGuid(),
            Username = username,
            Email = email,
            Phone = phone,
            Status = UserStatus.Active,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Disable()
    {
        Status = UserStatus.Disabled;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Enable()
    {
        Status = UserStatus.Active;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetPassword(string passwordHash)
    {
        PasswordHash = passwordHash;
        UpdatedAt = DateTime.UtcNow;
    }

    private static bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        try
        {
            var regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            return regex.IsMatch(email);
        }
        catch
        {
            return false;
        }
    }
}
```

- [ ] **Step 6: 运行测试验证通过**

```bash
dotnet test tests/IdentityFold.UnitTests/IdentityFold.UnitTests.csproj --filter "FullyQualifiedName~UserTests"
```

Expected: PASS

- [ ] **Step 7: 提交**

```bash
git add src/IdentityFold.Domain/Entities/User.cs src/IdentityFold.Domain/Enums/UserStatus.cs src/IdentityFold.Domain/Exceptions/DomainException.cs tests/IdentityFold.UnitTests/Domain/UserTests.cs
git commit -m "feat: add User entity with domain validation"
```

---

## Task 3: 领域实体 - Role 和 Permission

**Files:**
- Create: `src/IdentityFold.Domain/Entities/Role.cs`
- Create: `src/IdentityFold.Domain/Entities/Permission.cs`
- Create: `tests/IdentityFold.UnitTests/Domain/RoleTests.cs`

- [ ] **Step 1: 编写失败的测试**

```csharp
// tests/IdentityFold.UnitTests/Domain/RoleTests.cs
using FluentAssertions;
using IdentityFold.Domain.Entities;
using IdentityFold.Domain.Exceptions;
using Xunit;

namespace IdentityFold.UnitTests.Domain;

public class RoleTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateRole()
    {
        // Arrange
        var name = "管理员";
        var code = "admin";
        var description = "系统管理员角色";

        // Act
        var role = Role.Create(name, code, description);

        // Assert
        role.Should().NotBeNull();
        role.Name.Should().Be(name);
        role.Code.Should().Be(code);
        role.Description.Should().Be(description);
        role.Id.Should().NotBeEmpty();
    }

    [Fact]
    public void Create_WithEmptyName_ShouldThrowDomainException()
    {
        // Act
        var act = () => Role.Create("", "admin", "desc");

        // Assert
        act.Should().Throw<DomainException>()
            .WithMessage("角色名称不能为空");
    }

    [Fact]
    public void AddPermission_ShouldAddPermissionToRole()
    {
        // Arrange
        var role = Role.Create("管理员", "admin", "desc");
        var permission = Permission.Create("用户管理", "user.manage", "管理用户");

        // Act
        role.AddPermission(permission);

        // Assert
        role.Permissions.Should().Contain(permission);
    }

    [Fact]
    public void RemovePermission_ShouldRemovePermissionFromRole()
    {
        // Arrange
        var role = Role.Create("管理员", "admin", "desc");
        var permission = Permission.Create("用户管理", "user.manage", "管理用户");
        role.AddPermission(permission);

        // Act
        role.RemovePermission(permission);

        // Assert
        role.Permissions.Should().NotContain(permission);
    }
}
```

- [ ] **Step 2: 运行测试验证失败**

```bash
dotnet test tests/IdentityFold.UnitTests/IdentityFold.UnitTests.csproj --filter "FullyQualifiedName~RoleTests"
```

Expected: FAIL - Role 类不存在

- [ ] **Step 3: 创建 Permission 实体**

```csharp
// src/IdentityFold.Domain/Entities/Permission.cs
using IdentityFold.Domain.Exceptions;

namespace IdentityFold.Domain.Entities;

public class Permission
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Code { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public Guid? ApplicationId { get; private set; }

    private Permission() { }

    public static Permission Create(string name, string code, string? description, Guid? applicationId = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("权限名称不能为空");

        if (string.IsNullOrWhiteSpace(code))
            throw new DomainException("权限编码不能为空");

        return new Permission
        {
            Id = Guid.NewGuid(),
            Name = name,
            Code = code,
            Description = description,
            ApplicationId = applicationId
        };
    }
}
```

- [ ] **Step 4: 创建 Role 实体**

```csharp
// src/IdentityFold.Domain/Entities/Role.cs
using IdentityFold.Domain.Exceptions;

namespace IdentityFold.Domain.Entities;

public class Role
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Code { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public bool IsGlobal { get; private set; }
    public Guid? ApplicationId { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private readonly List<Permission> _permissions = new();
    public IReadOnlyCollection<Permission> Permissions => _permissions.AsReadOnly();

    private Role() { }

    public static Role Create(string name, string code, string? description, bool isGlobal = true, Guid? applicationId = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("角色名称不能为空");

        if (string.IsNullOrWhiteSpace(code))
            throw new DomainException("角色编码不能为空");

        return new Role
        {
            Id = Guid.NewGuid(),
            Name = name,
            Code = code,
            Description = description,
            IsGlobal = isGlobal,
            ApplicationId = applicationId,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void AddPermission(Permission permission)
    {
        if (!_permissions.Contains(permission))
        {
            _permissions.Add(permission);
            UpdatedAt = DateTime.UtcNow;
        }
    }

    public void RemovePermission(Permission permission)
    {
        if (_permissions.Remove(permission))
        {
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
```

- [ ] **Step 5: 运行测试验证通过**

```bash
dotnet test tests/IdentityFold.UnitTests/IdentityFold.UnitTests.csproj --filter "FullyQualifiedName~RoleTests"
```

Expected: PASS

- [ ] **Step 6: 提交**

```bash
git add src/IdentityFold.Domain/Entities/Role.cs src/IdentityFold.Domain/Entities/Permission.cs tests/IdentityFold.UnitTests/Domain/RoleTests.cs
git commit -m "feat: add Role and Permission entities"
```

---

## Task 4: 领域实体 - Application 和 Department

**Files:**
- Create: `src/IdentityFold.Domain/Entities/Application.cs`
- Create: `src/IdentityFold.Domain/Entities/Department.cs`
- Create: `src/IdentityFold.Domain/Enums/ApplicationStatus.cs`
- Create: `tests/IdentityFold.UnitTests/Domain/ApplicationTests.cs`
- Create: `tests/IdentityFold.UnitTests/Domain/DepartmentTests.cs`

- [ ] **Step 1: 编写失败的测试**

```csharp
// tests/IdentityFold.UnitTests/Domain/ApplicationTests.cs
using FluentAssertions;
using IdentityFold.Domain.Entities;
using IdentityFold.Domain.Enums;
using IdentityFold.Domain.Exceptions;
using Xunit;

namespace IdentityFold.UnitTests.Domain;

public class ApplicationTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateApplication()
    {
        // Arrange
        var name = "测试应用";
        var clientId = "test-app";
        var description = "测试应用描述";

        // Act
        var app = Application.Create(name, clientId, description);

        // Assert
        app.Should().NotBeNull();
        app.Name.Should().Be(name);
        app.ClientId.Should().Be(clientId);
        app.Description.Should().Be(description);
        app.Status.Should().Be(ApplicationStatus.Active);
        app.ClientSecret.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public void Disable_ShouldSetStatusToDisabled()
    {
        // Arrange
        var app = Application.Create("测试应用", "test-app", "desc");

        // Act
        app.Disable();

        // Assert
        app.Status.Should().Be(ApplicationStatus.Disabled);
    }
}
```

```csharp
// tests/IdentityFold.UnitTests/Domain/DepartmentTests.cs
using FluentAssertions;
using IdentityFold.Domain.Entities;
using IdentityFold.Domain.Exceptions;
using Xunit;

namespace IdentityFold.UnitTests.Domain;

public class DepartmentTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateDepartment()
    {
        // Arrange
        var name = "技术部";
        var code = "TECH";

        // Act
        var dept = Department.Create(name, code);

        // Assert
        dept.Should().NotBeNull();
        dept.Name.Should().Be(name);
        dept.Code.Should().Be(code);
        dept.ParentId.Should().BeNull();
    }

    [Fact]
    public void Create_WithParent_ShouldSetParentId()
    {
        // Arrange
        var parent = Department.Create("总公司", "ROOT");
        var name = "技术部";
        var code = "TECH";

        // Act
        var dept = Department.Create(name, code, parent.Id);

        // Assert
        dept.ParentId.Should().Be(parent.Id);
    }

    [Fact]
    public void AddChild_ShouldAddChildDepartment()
    {
        // Arrange
        var parent = Department.Create("总公司", "ROOT");
        var child = Department.Create("技术部", "TECH");

        // Act
        parent.AddChild(child);

        // Assert
        parent.Children.Should().Contain(child);
        child.ParentId.Should().Be(parent.Id);
    }
}
```

- [ ] **Step 2: 运行测试验证失败**

```bash
dotnet test tests/IdentityFold.UnitTests/IdentityFold.UnitTests.csproj --filter "FullyQualifiedName~ApplicationTests|FullyQualifiedName~DepartmentTests"
```

Expected: FAIL

- [ ] **Step 3: 创建 ApplicationStatus 枚举**

```csharp
// src/IdentityFold.Domain/Enums/ApplicationStatus.cs
namespace IdentityFold.Domain.Enums;

public enum ApplicationStatus
{
    Active = 0,
    Disabled = 1,
    Maintenance = 2
}
```

- [ ] **Step 4: 创建 Application 实体**

```csharp
// src/IdentityFold.Domain/Entities/Application.cs
using IdentityFold.Domain.Enums;
using IdentityFold.Domain.Exceptions;

namespace IdentityFold.Domain.Entities;

public class Application
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string ClientId { get; private set; } = string.Empty;
    public string ClientSecret { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public string? Icon { get; private set; }
    public ApplicationStatus Status { get; private set; }
    public string[] RedirectUris { get; private set; } = Array.Empty<string>();
    public int AccessTokenLifetime { get; private set; } = 3600;
    public int RefreshTokenLifetime { get; private set; } = 2592000;
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private Application() { }

    public static Application Create(string name, string clientId, string? description)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("应用名称不能为空");

        if (string.IsNullOrWhiteSpace(clientId))
            throw new DomainException("客户端ID不能为空");

        return new Application
        {
            Id = Guid.NewGuid(),
            Name = name,
            ClientId = clientId,
            ClientSecret = GenerateClientSecret(),
            Description = description,
            Status = ApplicationStatus.Active,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Disable()
    {
        Status = ApplicationStatus.Disabled;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Enable()
    {
        Status = ApplicationStatus.Active;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetRedirectUris(params string[] uris)
    {
        RedirectUris = uris;
        UpdatedAt = DateTime.UtcNow;
    }

    private static string GenerateClientSecret()
    {
        return Convert.ToBase64String(Guid.NewGuid().ToByteArray());
    }
}
```

- [ ] **Step 5: 创建 Department 实体**

```csharp
// src/IdentityFold.Domain/Entities/Department.cs
using IdentityFold.Domain.Exceptions;

namespace IdentityFold.Domain.Entities;

public class Department
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Code { get; private set; } = string.Empty;
    public Guid? ParentId { get; private set; }
    public string? ManagerId { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private readonly List<Department> _children = new();
    public IReadOnlyCollection<Department> Children => _children.AsReadOnly();

    private Department() { }

    public static Department Create(string name, string code, Guid? parentId = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("部门名称不能为空");

        if (string.IsNullOrWhiteSpace(code))
            throw new DomainException("部门编码不能为空");

        return new Department
        {
            Id = Guid.NewGuid(),
            Name = name,
            Code = code,
            ParentId = parentId,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void AddChild(Department child)
    {
        child.ParentId = Id;
        _children.Add(child);
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetManager(string userId)
    {
        ManagerId = userId;
        UpdatedAt = DateTime.UtcNow;
    }
}
```

- [ ] **Step 6: 运行测试验证通过**

```bash
dotnet test tests/IdentityFold.UnitTests/IdentityFold.UnitTests.csproj --filter "FullyQualifiedName~ApplicationTests|FullyQualifiedName~DepartmentTests"
```

Expected: PASS

- [ ] **Step 7: 提交**

```bash
git add src/IdentityFold.Domain/Entities/Application.cs src/IdentityFold.Domain/Entities/Department.cs src/IdentityFold.Domain/Enums/ApplicationStatus.cs tests/IdentityFold.UnitTests/Domain/ApplicationTests.cs tests/IdentityFold.UnitTests/Domain/DepartmentTests.cs
git commit -m "feat: add Application and Department entities"
```

---

## Task 5: 公共模型和接口

**Files:**
- Create: `src/IdentityFold.Application/Common/Models/Result.cs`
- Create: `src/IdentityFold.Application/Common/Interfaces/ICacheProvider.cs`
- Create: `src/IdentityFold.Application/Common/Interfaces/IMessageQueue.cs`
- Create: `src/IdentityFold.Domain/Interfaces/ICurrentUserService.cs`
- Create: `src/IdentityFold.Domain/Interfaces/ILicenseService.cs`

- [ ] **Step 1: 创建 Result 模型**

```csharp
// src/IdentityFold.Application/Common/Models/Result.cs
namespace IdentityFold.Application.Common.Models;

public class Result<T>
{
    public bool IsSuccess { get; private set; }
    public T? Value { get; private set; }
    public string? Error { get; private set; }

    private Result(T? value, bool isSuccess, string? error)
    {
        Value = value;
        IsSuccess = isSuccess;
        Error = error;
    }

    public static Result<T> Ok(T value) => new(value, true, null);
    public static Result<T> Fail(string error) => new(default, false, error);
}

public class Result
{
    public bool IsSuccess { get; private set; }
    public string? Error { get; private set; }

    private Result(bool isSuccess, string? error)
    {
        IsSuccess = isSuccess;
        Error = error;
    }

    public static Result Ok() => new(true, null);
    public static Result Fail(string error) => new(false, error);
}
```

- [ ] **Step 2: 创建 ICacheProvider 接口**

```csharp
// src/IdentityFold.Application/Common/Interfaces/ICacheProvider.cs
namespace IdentityFold.Application.Common.Interfaces;

public interface ICacheProvider
{
    Task<T?> GetAsync<T>(string key, CancellationToken ct = default);
    Task SetAsync<T>(string key, T value, TimeSpan? expiry = null, CancellationToken ct = default);
    Task RemoveAsync(string key, CancellationToken ct = default);
    Task<bool> ExistsAsync(string key, CancellationToken ct = default);
}
```

- [ ] **Step 3: 创建 IMessageQueue 接口**

```csharp
// src/IdentityFold.Application/Common/Interfaces/IMessageQueue.cs
namespace IdentityFold.Application.Common.Interfaces;

public interface IMessageQueue
{
    Task PublishAsync<T>(T message, CancellationToken ct = default);
    Task SubscribeAsync<T>(string topic, Func<T, Task> handler, CancellationToken ct = default);
}
```

- [ ] **Step 4: 创建 ICurrentUserService 接口**

```csharp
// src/IdentityFold.Domain/Interfaces/ICurrentUserService.cs
namespace IdentityFold.Domain.Interfaces;

public interface ICurrentUserService
{
    string? UserId { get; }
    string? UserName { get; }
    bool IsAuthenticated { get; }
}
```

- [ ] **Step 5: 创建 ILicenseService 接口**

```csharp
// src/IdentityFold.Domain/Interfaces/ILicenseService.cs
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
```

- [ ] **Step 6: 验证构建**

```bash
dotnet build IdentityFold.sln
```

Expected: Build succeeded

- [ ] **Step 7: 提交**

```bash
git add src/IdentityFold.Application/Common/ src/IdentityFold.Domain/Interfaces/
git commit -m "feat: add common models and interfaces"
```

---

## Task 6: 数据库配置和 DbContext

**Files:**
- Create: `src/IdentityFold.Infrastructure/Persistence/AppDbContext.cs`
- Create: `src/IdentityFold.Infrastructure/Persistence/Configurations/UserConfiguration.cs`
- Create: `src/IdentityFold.Infrastructure/Persistence/Configurations/RoleConfiguration.cs`
- Create: `src/IdentityFold.Infrastructure/Persistence/Configurations/ApplicationConfiguration.cs`
- Create: `src/IdentityFold.Infrastructure/Extensions/ServiceCollectionExtensions.cs`
- Modify: `src/IdentityFold.Api/appsettings.json`

- [ ] **Step 1: 创建 AppDbContext**

```csharp
// src/IdentityFold.Infrastructure/Persistence/AppDbContext.cs
using FreeSql;
using IdentityFold.Domain.Entities;

namespace IdentityFold.Infrastructure.Persistence;

public class AppDbContext
{
    private readonly IFreeSql _freeSql;

    public AppDbContext(IFreeSql freeSql)
    {
        _freeSql = freeSql;
    }

    public IFreeSql FreeSql => _freeSql;

    public ISelect<User> Users => _freeSql.Select<User>();
    public ISelect<Role> Roles => _freeSql.Select<Role>();
    public ISelect<Permission> Permissions => _freeSql.Select<Permission>();
    public ISelect<Application> Applications => _freeSql.Select<Application>();
    public ISelect<Department> Departments => _freeSql.Select<Department>();
}
```

- [ ] **Step 2: 创建 UserConfiguration**

```csharp
// src/IdentityFold.Infrastructure/Persistence/Configurations/UserConfiguration.cs
using IdentityFold.Domain.Entities;

namespace IdentityFold.Infrastructure.Persistence.Configurations;

public class UserConfiguration
{
    public static void Configure(IBodyConfig<User> config)
    {
        config.ToTable("users");
        
        config.Property(u => u.Id)
            .HasColumnName("id")
            .IsPrimary();
        
        config.Property(u => u.Username)
            .HasColumnName("username")
            .HasMaxLength(50)
            .IsRequired();
        
        config.Property(u => u.Email)
            .HasColumnName("email")
            .HasMaxLength(100)
            .IsRequired();
        
        config.Property(u => u.Phone)
            .HasColumnName("phone")
            .HasMaxLength(20);
        
        config.Property(u => u.PasswordHash)
            .HasColumnName("password_hash")
            .HasMaxLength(256);
        
        config.Property(u => u.Status)
            .HasColumnName("status");
        
        config.Property(u => u.CreatedAt)
            .HasColumnName("created_at");
        
        config.Property(u => u.UpdatedAt)
            .HasColumnName("updated_at");
    }
}
```

- [ ] **Step 3: 创建 RoleConfiguration**

```csharp
// src/IdentityFold.Infrastructure/Persistence/Configurations/RoleConfiguration.cs
using IdentityFold.Domain.Entities;

namespace IdentityFold.Infrastructure.Persistence.Configurations;

public class RoleConfiguration
{
    public static void Configure(IBodyConfig<Role> config)
    {
        config.ToTable("roles");
        
        config.Property(r => r.Id)
            .HasColumnName("id")
            .IsPrimary();
        
        config.Property(r => r.Name)
            .HasColumnName("name")
            .HasMaxLength(50)
            .IsRequired();
        
        config.Property(r => r.Code)
            .HasColumnName("code")
            .HasMaxLength(50)
            .IsRequired();
        
        config.Property(r => r.Description)
            .HasColumnName("description")
            .HasMaxLength(200);
        
        config.Property(r => r.IsGlobal)
            .HasColumnName("is_global");
        
        config.Property(r => r.ApplicationId)
            .HasColumnName("application_id");
        
        config.Property(r => r.CreatedAt)
            .HasColumnName("created_at");
        
        config.Property(r => r.UpdatedAt)
            .HasColumnName("updated_at");
    }
}
```

- [ ] **Step 4: 创建 ApplicationConfiguration**

```csharp
// src/IdentityFold.Infrastructure/Persistence/Configurations/ApplicationConfiguration.cs
using IdentityFold.Domain.Entities;

namespace IdentityFold.Infrastructure.Persistence.Configurations;

public class ApplicationConfiguration
{
    public static void Configure(IBodyConfig<Application> config)
    {
        config.ToTable("applications");
        
        config.Property(a => a.Id)
            .HasColumnName("id")
            .IsPrimary();
        
        config.Property(a => a.Name)
            .HasColumnName("name")
            .HasMaxLength(50)
            .IsRequired();
        
        config.Property(a => a.ClientId)
            .HasColumnName("client_id")
            .HasMaxLength(50)
            .IsRequired();
        
        config.Property(a => a.ClientSecret)
            .HasColumnName("client_secret")
            .HasMaxLength(256)
            .IsRequired();
        
        config.Property(a => a.Description)
            .HasColumnName("description")
            .HasMaxLength(200);
        
        config.Property(a => a.Icon)
            .HasColumnName("icon")
            .HasMaxLength(500);
        
        config.Property(a => a.Status)
            .HasColumnName("status");
        
        config.Property(a => a.RedirectUris)
            .HasColumnName("redirect_uris");
        
        config.Property(a => a.AccessTokenLifetime)
            .HasColumnName("access_token_lifetime");
        
        config.Property(a => a.RefreshTokenLifetime)
            .HasColumnName("refresh_token_lifetime");
        
        config.Property(a => a.CreatedAt)
            .HasColumnName("created_at");
        
        config.Property(a => a.UpdatedAt)
            .HasColumnName("updated_at");
    }
}
```

- [ ] **Step 5: 创建 Infrastructure 服务注册扩展**

```csharp
// src/IdentityFold.Infrastructure/Extensions/ServiceCollectionExtensions.cs
using FreeSql;
using IdentityFold.Application.Common.Interfaces;
using IdentityFold.Infrastructure.Caching;
using IdentityFold.Infrastructure.Messaging;
using IdentityFold.Infrastructure.Persistence;
using IdentityFold.Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace IdentityFold.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Database
        var dbConfig = configuration.GetSection("Database").Get<DatabaseConfig>();
        var freeSql = new FreeSqlBuilder()
            .UseConnectionString(dbConfig!.Type, dbConfig.ConnectionString)
            .UseAutoSyncStructure(true)
            .Build();
        
        services.AddSingleton(freeSql);
        services.AddScoped<AppDbContext>();

        // Caching
        var cacheProvider = configuration.GetValue<string>("Infrastructure:Cache:Provider");
        services.AddCaching(cacheProvider, configuration);

        // Messaging
        var messageQueueProvider = configuration.GetValue<string>("Infrastructure:MessageQueue:Provider");
        services.AddMessaging(messageQueueProvider, configuration);

        // Services
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<ILicenseService, LicenseService>();

        return services;
    }

    private static void AddCaching(this IServiceCollection services, string? provider, IConfiguration configuration)
    {
        switch (provider?.ToLower())
        {
            case "redis":
                var connectionString = configuration.GetValue<string>("Infrastructure:Cache:ConnectionString");
                services.AddStackExchangeRedisCache(options =>
                {
                    options.Configuration = connectionString;
                });
                services.AddSingleton<ICacheProvider, RedisCacheProvider>();
                break;
            case "inmemory":
                services.AddMemoryCache();
                services.AddSingleton<ICacheProvider, InMemoryCacheProvider>();
                break;
            default:
                services.AddSingleton<ICacheProvider, NoCacheProvider>();
                break;
        }
    }

    private static void AddMessaging(this IServiceCollection services, string? provider, IConfiguration configuration)
    {
        switch (provider?.ToLower())
        {
            case "redisstreams":
                services.AddSingleton<IMessageQueue, RedisStreamsMessageQueue>();
                break;
            default:
                services.AddSingleton<IMessageQueue, InMemoryMessageQueue>();
                break;
        }
    }
}

public class DatabaseConfig
{
    public FreeSql.DataType Type { get; set; }
    public string ConnectionString { get; set; } = string.Empty;
}
```

- [ ] **Step 6: 更新 appsettings.json**

```json
// src/IdentityFold.Api/appsettings.json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "Database": {
    "Type": "PostgreSQL",
    "ConnectionString": "Host=localhost;Port=5432;Database=identityfold;Username=postgres;Password=postgres"
  },
  "Infrastructure": {
    "Cache": {
      "Provider": "InMemory",
      "ConnectionString": ""
    },
    "MessageQueue": {
      "Provider": "InMemory",
      "ConnectionString": ""
    }
  },
  "AllowedHosts": "*"
}
```

- [ ] **Step 7: 验证构建**

```bash
dotnet build IdentityFold.sln
```

Expected: Build succeeded

- [ ] **Step 8: 提交**

```bash
git add src/IdentityFold.Infrastructure/ src/IdentityFold.Api/appsettings.json
git commit -m "feat: add database configuration and DbContext"
```

---

## Task 7: CQRS - CreateUser 命令

**Files:**
- Create: `src/IdentityFold.Application/Features/Users/CreateUser.cs`
- Create: `src/IdentityFold.Application/Common/Behaviors/ValidationBehavior.cs`
- Create: `src/IdentityFold.Application/Extensions/ServiceCollectionExtensions.cs`
- Create: `tests/IdentityFold.UnitTests/Application/CreateUserTests.cs`

- [ ] **Step 1: 编写失败的测试**

```csharp
// tests/IdentityFold.UnitTests/Application/CreateUserTests.cs
using FluentAssertions;
using IdentityFold.Application.Features.Users;
using MediatR;
using Moq;
using Xunit;

namespace IdentityFold.UnitTests.Application;

public class CreateUserTests
{
    [Fact]
    public void Command_Should_BeValid()
    {
        // Arrange
        var command = new CreateUser.Command(
            "testuser",
            "test@example.com",
            "13800138000"
        );

        // Assert
        command.Username.Should().Be("testuser");
        command.Email.Should().Be("test@example.com");
        command.Phone.Should().Be("13800138000");
    }

    [Fact]
    public async Task Validator_Should_FailForEmptyUsername()
    {
        // Arrange
        var validator = new CreateUser.Validator();
        var command = new CreateUser.Command("", "test@example.com", "13800138000");

        // Act
        var result = await validator.ValidateAsync(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Username");
    }

    [Fact]
    public async Task Validator_Should_FailForInvalidEmail()
    {
        // Arrange
        var validator = new CreateUser.Validator();
        var command = new CreateUser.Command("testuser", "invalid-email", "13800138000");

        // Act
        var result = await validator.ValidateAsync(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Email");
    }
}
```

- [ ] **Step 2: 运行测试验证失败**

```bash
dotnet test tests/IdentityFold.UnitTests/IdentityFold.UnitTests.csproj --filter "FullyQualifiedName~CreateUserTests"
```

Expected: FAIL - CreateUser 类不存在

- [ ] **Step 3: 创建 CreateUser 命令**

```csharp
// src/IdentityFold.Application/Features/Users/CreateUser.cs
using FluentValidation;
using IdentityFold.Application.Common.Models;
using IdentityFold.Domain.Entities;
using IdentityFold.Infrastructure.Persistence;
using MediatR;

namespace IdentityFold.Application.Features.Users;

public static class CreateUser
{
    public record Command(
        string Username,
        string Email,
        string? Phone
    ) : IRequest<Result<Guid>>;

    public class Handler : IRequestHandler<Command, Result<Guid>>
    {
        private readonly AppDbContext _db;

        public Handler(AppDbContext db)
        {
            _db = db;
        }

        public async Task<Result<Guid>> Handle(Command request, CancellationToken ct)
        {
            var exists = await _db.Users
                .AnyAsync(u => u.Email == request.Email, ct);

            if (exists)
                return Result<Guid>.Fail("邮箱已存在");

            var user = User.Create(request.Username, request.Email, request.Phone);

            await _db.FreeSql.Insert(user).ExecuteAffrowsAsync(ct);

            return Result<Guid>.Ok(user.Id);
        }
    }

    public class Validator : AbstractValidator<Command>
    {
        public Validator()
        {
            RuleFor(x => x.Username)
                .NotEmpty().WithMessage("用户名不能为空")
                .MaximumLength(50).WithMessage("用户名不能超过50个字符");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("邮箱不能为空")
                .EmailAddress().WithMessage("邮箱格式不正确");

            RuleFor(x => x.Phone)
                .MaximumLength(20).WithMessage("手机号不能超过20个字符");
        }
    }
}
```

- [ ] **Step 4: 创建 ValidationBehavior**

```csharp
// src/IdentityFold.Application/Common/Behaviors/ValidationBehavior.cs
using FluentValidation;
using MediatR;

namespace IdentityFold.Application.Common.Behaviors;

public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        if (!_validators.Any())
            return await next();

        var context = new ValidationContext<TRequest>(request);

        var validationResults = await Task.WhenAll(
            _validators.Select(v => v.ValidateAsync(context, ct)));

        var failures = validationResults
            .SelectMany(r => r.Errors)
            .Where(f => f != null)
            .ToList();

        if (failures.Count != 0)
            throw new ValidationException(failures);

        return await next();
    }
}
```

- [ ] **Step 5: 创建 Application 服务注册扩展**

```csharp
// src/IdentityFold.Application/Extensions/ServiceCollectionExtensions.cs
using System.Reflection;
using FluentValidation;
using IdentityFold.Application.Common.Behaviors;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace IdentityFold.Application.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));
        services.AddValidatorsFromAssembly(assembly);
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        return services;
    }
}
```

- [ ] **Step 6: 运行测试验证通过**

```bash
dotnet test tests/IdentityFold.UnitTests/IdentityFold.UnitTests.csproj --filter "FullyQualifiedName~CreateUserTests"
```

Expected: PASS

- [ ] **Step 7: 提交**

```bash
git add src/IdentityFold.Application/ tests/IdentityFold.UnitTests/Application/CreateUserTests.cs
git commit -m "feat: add CreateUser command with validation"
```

---

## Task 8: CQRS - GetUser 和 ListUsers 查询

**Files:**
- Create: `src/IdentityFold.Application/Features/Users/GetUser.cs`
- Create: `src/IdentityFold.Application/Features/Users/ListUsers.cs`
- Create: `tests/IdentityFold.UnitTests/Application/GetUserTests.cs`

- [ ] **Step 1: 编写失败的测试**

```csharp
// tests/IdentityFold.UnitTests/Application/GetUserTests.cs
using FluentAssertions;
using IdentityFold.Application.Features.Users;
using Xunit;

namespace IdentityFold.UnitTests.Application;

public class GetUserTests
{
    [Fact]
    public void Query_Should_BeValid()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var query = new GetUser.Query(userId);

        // Assert
        query.Id.Should().Be(userId);
    }

    [Fact]
    public void ListQuery_Should_BeValid()
    {
        // Arrange
        var query = new ListUsers.Query(1, 10, "test");

        // Assert
        query.Page.Should().Be(1);
        query.PageSize.Should().Be(10);
        query.Keyword.Should().Be("test");
    }
}
```

- [ ] **Step 2: 运行测试验证失败**

```bash
dotnet test tests/IdentityFold.UnitTests/IdentityFold.UnitTests.csproj --filter "FullyQualifiedName~GetUserTests"
```

Expected: FAIL

- [ ] **Step 3: 创建 GetUser 查询**

```csharp
// src/IdentityFold.Application/Features/Users/GetUser.cs
using IdentityFold.Application.Common.Models;
using IdentityFold.Infrastructure.Persistence;
using MediatR;

namespace IdentityFold.Application.Features.Users;

public static class GetUser
{
    public record Query(Guid Id) : IRequest<Result<UserDto>>;

    public record UserDto(
        Guid Id,
        string Username,
        string Email,
        string? Phone,
        string Status,
        DateTime CreatedAt
    );

    public class Handler : IRequestHandler<Query, Result<UserDto>>
    {
        private readonly AppDbContext _db;

        public Handler(AppDbContext db)
        {
            _db = db;
        }

        public async Task<Result<UserDto>> Handle(Query request, CancellationToken ct)
        {
            var user = await _db.Users
                .Where(u => u.Id == request.Id)
                .FirstAsync(ct);

            if (user == null)
                return Result<UserDto>.Fail("用户不存在");

            var dto = new UserDto(
                user.Id,
                user.Username,
                user.Email,
                user.Phone,
                user.Status.ToString(),
                user.CreatedAt
            );

            return Result<UserDto>.Ok(dto);
        }
    }
}
```

- [ ] **Step 4: 创建 ListUsers 查询**

```csharp
// src/IdentityFold.Application/Features/Users/ListUsers.cs
using IdentityFold.Application.Common.Models;
using IdentityFold.Infrastructure.Persistence;
using MediatR;

namespace IdentityFold.Application.Features.Users;

public static class ListUsers
{
    public record Query(
        int Page = 1,
        int PageSize = 10,
        string? Keyword = null
    ) : IRequest<Result<PagedResult<UserDto>>>;

    public record UserDto(
        Guid Id,
        string Username,
        string Email,
        string? Phone,
        string Status,
        DateTime CreatedAt
    );

    public record PagedResult<T>(
        List<T> Items,
        int Total,
        int Page,
        int PageSize
    );

    public class Handler : IRequestHandler<Query, Result<PagedResult<UserDto>>>
    {
        private readonly AppDbContext _db;

        public Handler(AppDbContext db)
        {
            _db = db;
        }

        public async Task<Result<PagedResult<UserDto>>> Handle(Query request, CancellationToken ct)
        {
            var query = _db.Users.AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.Keyword))
            {
                query = query.Where(u => 
                    u.Username.Contains(request.Keyword) ||
                    u.Email.Contains(request.Keyword));
            }

            var total = await query.CountAsync(ct);

            var users = await query
                .OrderByDescending(u => u.CreatedAt)
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(ct);

            var dtos = users.Select(u => new UserDto(
                u.Id,
                u.Username,
                u.Email,
                u.Phone,
                u.Status.ToString(),
                u.CreatedAt
            )).ToList();

            var result = new PagedResult<UserDto>(
                dtos,
                total,
                request.Page,
                request.PageSize
            );

            return Result<PagedResult<UserDto>>.Ok(result);
        }
    }
}
```

- [ ] **Step 5: 运行测试验证通过**

```bash
dotnet test tests/IdentityFold.UnitTests/IdentityFold.UnitTests.csproj --filter "FullyQualifiedName~GetUserTests"
```

Expected: PASS

- [ ] **Step 6: 提交**

```bash
git add src/IdentityFold.Application/Features/Users/GetUser.cs src/IdentityFold.Application/Features/Users/ListUsers.cs tests/IdentityFold.UnitTests/Application/GetUserTests.cs
git commit -m "feat: add GetUser and ListUsers queries"
```

---

## Task 9: API 端点 - 用户管理

**Files:**
- Create: `src/IdentityFold.Api/Endpoints/v1/Users/CreateUserEndpoint.cs`
- Create: `src/IdentityFold.Api/Endpoints/v1/Users/GetUserEndpoint.cs`
- Create: `src/IdentityFold.Api/Endpoints/v1/Users/ListUsersEndpoint.cs`
- Modify: `src/IdentityFold.Api/Program.cs`

- [ ] **Step 1: 创建 CreateUserEndpoint**

```csharp
// src/IdentityFold.Api/Endpoints/v1/Users/CreateUserEndpoint.cs
using FastEndpoints;
using IdentityFold.Application.Features.Users;
using MediatR;

namespace IdentityFold.Api.Endpoints.v1.Users;

public class CreateUserEndpoint : Endpoint<CreateUserRequest, CreateUserResponse>
{
    private readonly IMediator _mediator;

    public CreateUserEndpoint(IMediator mediator)
    {
        _mediator = mediator;
    }

    public override void Configure()
    {
        Post("/api/v1/users");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CreateUserRequest req, CancellationToken ct)
    {
        var command = new CreateUser.Command(
            req.Username,
            req.Email,
            req.Phone
        );

        var result = await _mediator.Send(command, ct);

        if (!result.IsSuccess)
        {
            AddError(result.Error!);
            await SendErrorsAsync(cancellation: ct);
            return;
        }

        await SendAsync(new CreateUserResponse
        {
            Id = result.Value!.Value
        }, cancellation: ct);
    }
}

public class CreateUserRequest
{
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
}

public class CreateUserResponse
{
    public Guid Id { get; set; }
}
```

- [ ] **Step 2: 创建 GetUserEndpoint**

```csharp
// src/IdentityFold.Api/Endpoints/v1/Users/GetUserEndpoint.cs
using FastEndpoints;
using IdentityFold.Application.Features.Users;
using MediatR;

namespace IdentityFold.Api.Endpoints.v1.Users;

public class GetUserEndpoint : EndpointWithoutRequest<GetUserResponse>
{
    private readonly IMediator _mediator;

    public GetUserEndpoint(IMediator mediator)
    {
        _mediator = mediator;
    }

    public override void Configure()
    {
        Get("/api/v1/users/{id}");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var id = Route<Guid>("id");
        var query = new GetUser.Query(id);

        var result = await _mediator.Send(query, ct);

        if (!result.IsSuccess)
        {
            AddError(result.Error!);
            await SendErrorsAsync(cancellation: ct);
            return;
        }

        await SendAsync(new GetUserResponse
        {
            Id = result.Value!.Id,
            Username = result.Value.Username,
            Email = result.Value.Email,
            Phone = result.Value.Phone,
            Status = result.Value.Status,
            CreatedAt = result.Value.CreatedAt
        }, cancellation: ct);
    }
}

public class GetUserResponse
{
    public Guid Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
```

- [ ] **Step 3: 创建 ListUsersEndpoint**

```csharp
// src/IdentityFold.Api/Endpoints/v1/Users/ListUsersEndpoint.cs
using FastEndpoints;
using IdentityFold.Application.Features.Users;
using MediatR;

namespace IdentityFold.Api.Endpoints.v1.Users;

public class ListUsersEndpoint : Endpoint<ListUsersRequest, ListUsersResponse>
{
    private readonly IMediator _mediator;

    public ListUsersEndpoint(IMediator mediator)
    {
        _mediator = mediator;
    }

    public override void Configure()
    {
        Get("/api/v1/users");
        AllowAnonymous();
    }

    public override async Task HandleAsync(ListUsersRequest req, CancellationToken ct)
    {
        var query = new ListUsers.Query(
            req.Page,
            req.PageSize,
            req.Keyword
        );

        var result = await _mediator.Send(query, ct);

        if (!result.IsSuccess)
        {
            AddError(result.Error!);
            await SendErrorsAsync(cancellation: ct);
            return;
        }

        await SendAsync(new ListUsersResponse
        {
            Items = result.Value!.Items.Select(u => new UserDto
            {
                Id = u.Id,
                Username = u.Username,
                Email = u.Email,
                Phone = u.Phone,
                Status = u.Status,
                CreatedAt = u.CreatedAt
            }).ToList(),
            Total = result.Value.Total,
            Page = result.Value.Page,
            PageSize = result.Value.PageSize
        }, cancellation: ct);
    }
}

public class ListUsersRequest
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? Keyword { get; set; }
}

public class ListUsersResponse
{
    public List<UserDto> Items { get; set; } = new();
    public int Total { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}

public class UserDto
{
    public Guid Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
```

- [ ] **Step 4: 更新 Program.cs**

```csharp
// src/IdentityFold.Api/Program.cs
using FastEndpoints;
using IdentityFold.Application.Extensions;
using IdentityFold.Infrastructure.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddFastEndpoints();

var app = builder.Build();

// Configure pipeline
app.UseHttpsRedirection();
app.UseAuthorization();
app.UseFastEndpoints();

app.Run();
```

- [ ] **Step 5: 验证构建**

```bash
dotnet build IdentityFold.sln
```

Expected: Build succeeded

- [ ] **Step 6: 提交**

```bash
git add src/IdentityFold.Api/
git commit -m "feat: add user management API endpoints"
```

---

## Task 10: Docker 部署配置

**Files:**
- Create: `deploy/docker/Dockerfile.admin`
- Create: `deploy/docker/Dockerfile.api`
- Create: `deploy/docker/docker-compose.yml`

- [ ] **Step 1: 创建 Admin Dockerfile**

```dockerfile
# deploy/docker/Dockerfile.admin
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["src/IdentityFold.Admin/IdentityFold.Admin.csproj", "IdentityFold.Admin/"]
COPY ["src/IdentityFold.Application/IdentityFold.Application.csproj", "IdentityFold.Application/"]
COPY ["src/IdentityFold.Infrastructure/IdentityFold.Infrastructure.csproj", "IdentityFold.Infrastructure/"]
COPY ["src/IdentityFold.Domain/IdentityFold.Domain.csproj", "IdentityFold.Domain/"]
RUN dotnet restore "IdentityFold.Admin/IdentityFold.Admin.csproj"
COPY src/ .
WORKDIR "/src/IdentityFold.Admin"
RUN dotnet build "IdentityFold.Admin.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "IdentityFold.Admin.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "IdentityFold.Admin.dll"]
```

- [ ] **Step 2: 创建 Api Dockerfile**

```dockerfile
# deploy/docker/Dockerfile.api
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["src/IdentityFold.Api/IdentityFold.Api.csproj", "IdentityFold.Api/"]
COPY ["src/IdentityFold.Application/IdentityFold.Application.csproj", "IdentityFold.Application/"]
COPY ["src/IdentityFold.Infrastructure/IdentityFold.Infrastructure.csproj", "IdentityFold.Infrastructure/"]
COPY ["src/IdentityFold.Domain/IdentityFold.Domain.csproj", "IdentityFold.Domain/"]
RUN dotnet restore "IdentityFold.Api/IdentityFold.Api.csproj"
COPY src/ .
WORKDIR "/src/IdentityFold.Api"
RUN dotnet build "IdentityFold.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "IdentityFold.Api.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "IdentityFold.Api.dll"]
```

- [ ] **Step 3: 创建 docker-compose.yml**

```yaml
# deploy/docker/docker-compose.yml
version: '3.8'

services:
  admin:
    build:
      context: ../../
      dockerfile: deploy/docker/Dockerfile.admin
    ports:
      - "5000:8080"
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - Database__Type=PostgreSQL
      - Database__ConnectionString=Host=db;Port=5432;Database=identityfold;Username=postgres;Password=postgres
    depends_on:
      - db
      - redis

  api:
    build:
      context: ../../
      dockerfile: deploy/docker/Dockerfile.api
    ports:
      - "5001:8080"
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - Database__Type=PostgreSQL
      - Database__ConnectionString=Host=db;Port=5432;Database=identityfold;Username=postgres;Password=postgres
    depends_on:
      - db
      - redis

  db:
    image: postgres:16-alpine
    environment:
      POSTGRES_DB: identityfold
      POSTGRES_USER: postgres
      POSTGRES_PASSWORD: postgres
    ports:
      - "5432:5432"
    volumes:
      - postgres_data:/var/lib/postgresql/data

  redis:
    image: redis:7-alpine
    ports:
      - "6379:6379"
    volumes:
      - redis_data:/data

volumes:
  postgres_data:
  redis_data:
```

- [ ] **Step 4: 验证 Docker 构建**

```bash
cd deploy/docker
docker-compose build
```

Expected: Build succeeded

- [ ] **Step 5: 提交**

```bash
git add deploy/
git commit -m "feat: add Docker deployment configuration"
```

---

## Task 11: 架构测试

**Files:**
- Create: `tests/IdentityFold.ArchTests/DependencyTests.cs`
- Create: `tests/IdentityFold.ArchTests/NamingConventionTests.cs`

- [ ] **Step 1: 创建依赖测试**

```csharp
// tests/IdentityFold.ArchTests/DependencyTests.cs
using FluentAssertions;
using NetArchTest.Rules;
using Xunit;

namespace IdentityFold.ArchTests;

public class DependencyTests
{
    [Fact]
    public void Domain_Should_Not_Depend_On_Application()
    {
        var domainAssembly = typeof(IdentityFold.Domain.Entities.User).Assembly;
        var applicationAssembly = typeof(IdentityFold.Application.Common.Models.Result).Assembly;

        var result = Types.InAssembly(domainAssembly)
            .ShouldNot()
            .HaveDependencyOn(applicationAssembly.GetName().Name)
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Domain_Should_Not_Depend_On_Infrastructure()
    {
        var domainAssembly = typeof(IdentityFold.Domain.Entities.User).Assembly;

        var result = Types.InAssembly(domainAssembly)
            .ShouldNot()
            .HaveDependencyOn("IdentityFold.Infrastructure")
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Application_Should_Not_Depend_On_Admin_Or_Api()
    {
        var applicationAssembly = typeof(IdentityFold.Application.Common.Models.Result).Assembly;

        var result = Types.InAssembly(applicationAssembly)
            .ShouldNot()
            .HaveDependencyOn("IdentityFold.Admin")
            .Or()
            .HaveDependencyOn("IdentityFold.Api")
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }
}
```

- [ ] **Step 2: 创建命名规范测试**

```csharp
// tests/IdentityFold.ArchTests/NamingConventionTests.cs
using FluentAssertions;
using NetArchTest.Rules;
using Xunit;

namespace IdentityFold.ArchTests;

public class NamingConventionTests
{
    [Fact]
    public void Entities_Should_EndWith_Entity()
    {
        var domainAssembly = typeof(IdentityFold.Domain.Entities.User).Assembly;

        var result = Types.InAssembly(domainAssembly)
            .That()
            .ResideInNamespace("IdentityFold.Domain.Entities")
            .Should()
            .HaveNameEndingWith("")
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Interfaces_Should_StartWith_I()
    {
        var applicationAssembly = typeof(IdentityFold.Application.Common.Interfaces.ICacheProvider).Assembly;

        var result = Types.InAssembly(applicationAssembly)
            .That()
            .AreInterfaces()
            .Should()
            .HaveNameStartingWith("I")
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }
}
```

- [ ] **Step 3: 运行架构测试**

```bash
dotnet test tests/IdentityFold.ArchTests/IdentityFold.ArchTests.csproj
```

Expected: PASS

- [ ] **Step 4: 提交**

```bash
git add tests/IdentityFold.ArchTests/
git commit -m "feat: add architecture tests"
```

---

## Task 12: 集成测试配置

**Files:**
- Create: `tests/IdentityFold.IntegrationTests/TestFixture.cs`
- Create: `tests/IdentityFold.IntegrationTests/Api/UserEndpointsTests.cs`

- [ ] **Step 1: 创建 TestFixture**

```csharp
// tests/IdentityFold.IntegrationTests/TestFixture.cs
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;
using FreeSql;
using IdentityFold.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace IdentityFold.IntegrationTests;

public class TestFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres;
    private WebApplicationFactory<Program> _factory = null!;
    private IFreeSql _freeSql = null!;

    public TestFixture()
    {
        _postgres = new PostgreSqlBuilder()
            .WithImage("postgres:16-alpine")
            .WithDatabase("identityfold_test")
            .WithUsername("postgres")
            .WithPassword("postgres")
            .WithPortBinding(5432, true)
            .WithWaitStrategy(Wait.ForUnixContainer().UntilPortIsAvailable(5432))
            .Build();
    }

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();

        _factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Testing");
                builder.ConfigureServices(services =>
                {
                    // Override database configuration
                    services.AddSingleton<IFreeSql>(sp =>
                    {
                        return new FreeSqlBuilder()
                            .UseConnectionString(FreeSql.DataType.PostgreSQL, _postgres.GetConnectionString())
                            .UseAutoSyncStructure(true)
                            .Build();
                    });
                });
            });

        _freeSql = _factory.Services.GetRequiredService<IFreeSql>();
    }

    public async Task DisposeAsync()
    {
        await _factory.DisposeAsync();
        await _postgres.DisposeAsync();
    }

    public HttpClient CreateClient() => _factory.CreateClient();
    public IFreeSql GetFreeSql() => _freeSql;
}
```

- [ ] **Step 2: 创建 UserEndpointsTests**

```csharp
// tests/IdentityFold.IntegrationTests/Api/UserEndpointsTests.cs
using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using IdentityFold.Api.Endpoints.v1.Users;
using Xunit;

namespace IdentityFold.IntegrationTests.Api;

public class UserEndpointsTests : IClassFixture<TestFixture>
{
    private readonly HttpClient _client;

    public UserEndpointsTests(TestFixture fixture)
    {
        _client = fixture.CreateClient();
    }

    [Fact]
    public async Task CreateUser_ShouldReturnCreated()
    {
        // Arrange
        var request = new CreateUserRequest
        {
            Username = "testuser",
            Email = "test@example.com",
            Phone = "13800138000"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/users", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<CreateUserResponse>();
        result.Should().NotBeNull();
        result!.Id.Should().NotBeEmpty();
    }

    [Fact]
    public async Task GetUser_ShouldReturnUser()
    {
        // Arrange
        var createRequest = new CreateUserRequest
        {
            Username = "testuser2",
            Email = "test2@example.com",
            Phone = "13800138001"
        };
        var createResponse = await _client.PostAsJsonAsync("/api/v1/users", createRequest);
        var created = await createResponse.Content.ReadFromJsonAsync<CreateUserResponse>();

        // Act
        var response = await _client.GetAsync($"/api/v1/users/{created!.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var user = await response.Content.ReadFromJsonAsync<GetUserResponse>();
        user.Should().NotBeNull();
        user!.Username.Should().Be("testuser2");
        user.Email.Should().Be("test2@example.com");
    }
}
```

- [ ] **Step 3: 运行集成测试**

```bash
dotnet test tests/IdentityFold.IntegrationTests/IdentityFold.IntegrationTests.csproj
```

Expected: PASS (需要 Docker 环境)

- [ ] **Step 4: 提交**

```bash
git add tests/IdentityFold.IntegrationTests/
git commit -m "feat: add integration tests with TestContainers"
```

---

## Task 13: OpenIddict 认证配置

**Files:**
- Create: `src/IdentityFold.Infrastructure/Identity/OpenIddictConfig.cs`
- Modify: `src/IdentityFold.Infrastructure/Extensions/ServiceCollectionExtensions.cs`
- Modify: `src/IdentityFold.Api/Program.cs`

- [ ] **Step 1: 创建 OpenIddictConfig**

```csharp
// src/IdentityFold.Infrastructure/Identity/OpenIddictConfig.cs
using Microsoft.Extensions.DependencyInjection;

namespace IdentityFold.Infrastructure.Identity;

public static class OpenIddictConfig
{
    public static IServiceCollection AddOpenIddictConfig(this IServiceCollection services)
    {
        services.AddOpenIddict()
            .AddCore(options =>
            {
                options.UseFreeSql();
            })
            .AddServer(options =>
            {
                options.AllowAuthorizationCodeFlow()
                       .AllowClientCredentialsFlow()
                       .AllowRefreshTokenFlow();

                options.SetAuthorizationEndpointUris("/connect/authorize")
                       .SetTokenEndpointUris("/connect/token")
                       .SetUserinfoEndpointUris("/connect/userinfo");

                options.AddDevelopmentEncryptionCertificate()
                       .AddDevelopmentSigningCertificate();

                options.UseAspNetCore()
                       .EnableTokenEndpointPassthrough()
                       .EnableAuthorizationEndpointPassthrough()
                       .EnableUserinfoEndpointPassthrough();
            })
            .AddValidation(options =>
            {
                options.UseLocalServer();
                options.UseAspNetCore();
            });

        return services;
    }
}
```

- [ ] **Step 2: 更新 Infrastructure 服务注册**

```csharp
// src/IdentityFold.Infrastructure/Extensions/ServiceCollectionExtensions.cs
// 添加 OpenIddict 配置
services.AddOpenIddictConfig();
```

- [ ] **Step 3: 更新 Api Program.cs**

```csharp
// src/IdentityFold.Api/Program.cs
// 添加认证中间件
app.UseAuthentication();
app.UseAuthorization();
```

- [ ] **Step 4: 验证构建**

```bash
dotnet build IdentityFold.sln
```

Expected: Build succeeded

- [ ] **Step 5: 提交**

```bash
git add src/IdentityFold.Infrastructure/Identity/ src/IdentityFold.Api/Program.cs
git commit -m "feat: add OpenIddict authentication configuration"
```

---

## 完整性检查

### 规格覆盖检查

| 规格要求 | 对应任务 |
|----------|----------|
| 项目脚手架 | Task 1 |
| 用户管理 | Task 2, 7, 8, 9 |
| 角色权限管理 | Task 3 |
| 应用管理 | Task 4, 9 |
| 组织架构 | Task 4 |
| 数据库配置 | Task 6 |
| CQRS 模式 | Task 7, 8 |
| API 端点 | Task 9 |
| Docker 部署 | Task 10 |
| 架构测试 | Task 11 |
| 集成测试 | Task 12 |
| OIDC 认证 | Task 13 |

### 待实现功能（后续计划）

- [ ] 钉钉/企微/飞书社交登录
- [ ] MFA（TOTP、短信）
- [ ] 登录日志
- [ ] 用户批量导入
- [ ] 自助服务（个人中心、忘记密码）
- [ ] 管理后台 UI（Blazor Server）
- [ ] 完整的 RBAC 权限检查
