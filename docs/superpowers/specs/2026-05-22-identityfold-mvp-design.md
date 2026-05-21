# IdentityFold MVP 设计文档

> 创建时间：2026-05-22  
> 范围：社区版 MVP（Phase 1）  
> 目标：核心认证 + 基础用户权限管理，能跑通 SSO 即可发布

---

## 一、产品定位

单租户多应用的身份与权限管理平台，面向国内企业私有化部署。

**核心差异化：** 深度 ABAC 权限管理（Phase 2 实现，MVP 数据模型预留扩展点）  
**MVP 一句话目标：** 能登录，能跑通 SSO，能管理用户和权限

---

## 二、整体架构

### 2.1 项目结构

```
IdentityFold.sln
│
├── src/
│   ├── IdentityFold.Web/              # Blazor Server — 管理后台 + 登录页 + OpenIddict 端点
│   │   ├── Pages/                     # Blazor 页面（用户/角色/应用/部门管理）
│   │   ├── Components/                # 共享 UI 组件
│   │   └── Program.cs                 # OpenIddict 注册入口
│   │
│   ├── IdentityFold.OpenApi/          # ASP.NET Core Web API — 第三方查询接口（只读）
│   │   ├── Endpoints/                 # Minimal API 端点
│   │   └── Program.cs
│   │
│   ├── IdentityFold.Core/             # 领域层 — 无任何框架依赖
│   │   ├── Entities/                  # 领域实体
│   │   ├── Interfaces/                # 仓储接口、服务接口
│   │   └── Services/                  # 业务逻辑（权限计算、账户锁定等）
│   │
│   └── IdentityFold.Infrastructure/   # 基础设施层
│       ├── Persistence/
│       │   ├── FreeSqlContext.cs      # FreeSQL 实例配置（多数据库切换）
│       │   ├── Repositories/         # 仓储实现
│       │   └── Migrations/           # FreeSQL CodeFirst 迁移
│       ├── OpenIddict/
│       │   ├── Stores/               # 自实现 4 个 OpenIddict Store 接口
│       │   │   ├── FreeSqlApplicationStore.cs
│       │   │   ├── FreeSqlAuthorizationStore.cs
│       │   │   ├── FreeSqlTokenStore.cs
│       │   │   └── FreeSqlScopeStore.cs
│       │   └── Entities/             # OpenIddict 对应的 FreeSQL 实体
│       └── Identity/                 # 密码哈希、Token 验证
│
└── tests/
    ├── IdentityFold.Core.Tests/        # 业务逻辑单元测试
    └── IdentityFold.Integration.Tests/ # API 集成测试
```

### 2.2 双输出设计

| 项目 | 面向对象 | 职责 |
|------|---------|------|
| `IdentityFold.Web` | 管理员（人机交互）| 管理后台 + 登录页 + OpenIddict OIDC 端点 |
| `IdentityFold.OpenApi` | 第三方系统（机机交互）| 只读资源查询 API，appId+appSecret 鉴权 |

两个项目共享同一套 `Core` + `Infrastructure`，不重复业务逻辑。

### 2.3 技术选型

| 层级 | 选型 | 说明 |
|------|------|------|
| 管理后台框架 | Ant Design Blazor | 全栈 C#，国内企业 UI 风格 |
| ORM | FreeSQL | 国产数据库原生支持，替代 EF Core |
| 认证引擎 | OpenIddict | MIT 开源，无许可证费用 |
| 默认数据库 | MySQL | 国内最广泛，可切换至 PostgreSQL / 达梦 / 人大金仓 / GaussDB |
| 缓存 | Redis | Session / Token 缓存 |
| 容器化 | Docker + Docker Compose | 一键启动 |

---

## 三、OpenIddict 集成方案

OpenIddict 官方仅提供 EF Core Store，本项目自实现 FreeSQL Store 以保证国产数据库全兼容。

需实现 4 个接口：
- `IOpenIddictApplicationStore` — 管理 OAuth 客户端（即应用）
- `IOpenIddictAuthorizationStore` — 管理授权记录
- `IOpenIddictTokenStore` — 管理 Token
- `IOpenIddictScopeStore` — 管理 Scope

每个接口约 20+ 个方法，均为基础 CRUD，FreeSQL 实现直接。

**OIDC 端点（由 OpenIddict 在 Web 项目提供）：**
- `POST /connect/token` — 签发 token（authorization_code / client_credentials）
- `GET /connect/authorize` — 授权页面
- `GET /connect/userinfo` — 用户信息
- `POST /connect/logout` — 登出

---

## 四、OpenApi 设计

### 4.1 认证流程

```
第三方系统                              IdentityFold
────────────────────────────────────────────────────
1. appId + appSecret
   ────────────────────────────→  POST /connect/token (client_credentials)
                                  ←────────────────────────
                                   access_token（含 appId scope）

2. access_token + userId
   ────────────────────────────→  GET /api/users/{userId}
                                  ←────────────────────────
                                   用户基本信息（限当前 appId 可见字段）

3. access_token + userId
   ────────────────────────────→  GET /api/users/{userId}/permissions
                                  ←────────────────────────
                                   该用户在此应用的权限列表

4. access_token + authCode        ← 用户在 IdentityFold 登录后跳回
   ────────────────────────────→  POST /connect/token (authorization_code)
                                  ←────────────────────────
                                   user access_token + 用户信息
```

### 4.2 MVP 端点清单

| 方法 | 路径 | 说明 |
|------|------|------|
| POST | `/connect/token` | appId+appSecret 换 token（OpenIddict 处理）|
| GET | `/api/users/{userId}` | 查用户基本信息 |
| GET | `/api/users/{userId}/permissions` | 查用户在此应用的权限列表 |
| GET | `/api/users/{userId}/roles` | 查用户在此应用的角色列表 |

**约束：**
- access_token 携带 appId，所有查询自动限定在该应用范围，A 应用无法查询 B 应用数据
- 全部只读，无写操作

---

## 五、数据库模型

### 5.1 命名规范

| 层面 | 规范 | 示例 |
|------|------|------|
| 表名 | 全小写 + 下划线 | `user_roles` |
| 字段名 | 全小写 + 下划线 | `department_id` |
| C# 实体类名 | PascalCase | `UserRole` |
| C# 属性名 | PascalCase | `DepartmentId` |

FreeSQL 通过 `[Table(Name = "user_roles")]` 和 `[Column(Name = "department_id")]` 做映射。

### 5.2 主键策略

所有表使用**雪花 ID（Snowflake ID）**，类型为 `long`（数据库 `bigint`）。

- 有序、时间戳组成，索引性能优于 GUID
- 分布式安全，无中心计数器依赖
- FreeSQL 内置雪花 ID 生成支持

### 5.3 公共审计字段

**所有业务表**统一包含以下三个字段：

| 字段名（DB）| 属性名（C#）| 类型 | 说明 |
|------------|------------|------|------|
| `created_by` | `CreatedBy` | long? | 创建人 ID，系统自动写入时为 null |
| `created_by_name` | `CreatedByName` | string? | 创建人姓名（冗余存储，防止用户改名后日志失真）|
| `created_at` | `CreatedAt` | DateTime | 创建时间 |

> `LoginLogs` 的 `created_by` / `created_by_name` 与 `user_id` / `username` 语义重合（登录行为的发起人即记录的创建人），实体中保留统一字段，写入时同步赋值。

### 5.4 实体清单

```
users
departments
applications
roles
permissions
role_permissions
user_roles
user_permissions
login_logs

OpenIddict 内部表（由 FreeSQL Store 管理）：
  oidc_applications
  oidc_authorizations
  oidc_tokens
  oidc_scopes
```

### 5.5 实体详情

> 以下用「属性名（字段名）」格式列出，公共审计字段不重复列出。

**users**

| 属性名（字段名）| 类型 | 说明 |
|----------------|------|------|
| Id（`id`）| long | 主键，雪花 ID |
| Username（`username`）| string | 唯一 |
| Email（`email`）| string | 唯一 |
| PhoneNumber（`phone_number`）| string? | 可空 |
| PasswordHash（`password_hash`）| string | BCrypt |
| EmployeeId（`employee_id`）| string? | 员工编号，可空 |
| DepartmentId（`department_id`）| long? | 所属部门 |
| Status（`status`）| enum | Active / Disabled / Locked |
| FailedLoginCount（`failed_login_count`）| int | 连续登录失败次数 |
| LockoutUntil（`lockout_until`）| DateTime? | 锁定到期时间 |
| UpdatedAt（`updated_at`）| DateTime | 最后修改时间 |
| + 公共审计字段 | | |

**departments**

| 属性名（字段名）| 类型 | 说明 |
|----------------|------|------|
| Id（`id`）| long | 主键，雪花 ID |
| Name（`name`）| string | 部门名称 |
| Code（`code`）| string | 部门编码 |
| ParentId（`parent_id`）| long? | 直属父部门，null = 根节点 |
| Path（`path`）| string | ID 路径：`/rootId/.../selfId/`，用于子树查询 |
| Level（`level`）| int | 层级深度，根节点 = 0 |
| LeaderId（`leader_id`）| long? | 部门负责人 |
| OrderIndex（`order_index`）| int | 同级排序 |
| + 公共审计字段 | | |

> 查询某部门及所有子孙：`WHERE path LIKE '/deptId/%'`  
> 名称面包屑在应用层动态生成，不存储名称路径

**applications**

| 属性名（字段名）| 类型 | 说明 |
|----------------|------|------|
| Id（`id`）| long | 主键，雪花 ID |
| Name（`name`）| string | 应用名称 |
| Description（`description`）| string? | 可空 |
| IconUrl（`icon_url`）| string? | 可空 |
| Status（`status`）| enum | Active / Disabled / Maintenance |
| OpenIddictApplicationId（`openiddict_application_id`）| string | 关联 OpenIddict 内部表 |
| + 公共审计字段 | | |

**roles**

| 属性名（字段名）| 类型 | 说明 |
|----------------|------|------|
| Id（`id`）| long | 主键，雪花 ID |
| Name（`name`）| string | |
| Code（`code`）| string | 唯一编码 |
| Description（`description`）| string? | 可空 |
| ApplicationId（`application_id`）| long? | null = 全局角色，有值 = 应用角色 |
| ParentRoleId（`parent_role_id`）| long? | 角色继承 |
| + 公共审计字段 | | |

**permissions**

| 属性名（字段名）| 类型 | 说明 |
|----------------|------|------|
| Id（`id`）| long | 主键，雪花 ID |
| ApplicationId（`application_id`）| long | 所属应用 |
| Resource（`resource`）| string | 资源名，如 `Order` |
| Action（`action`）| string | 操作名，如 `View` |
| Code（`code`）| string | 唯一编码，如 `order:view` |
| GroupName（`group_name`）| string? | 分组显示用 |
| + 公共审计字段 | | |

**role_permissions**

| 属性名（字段名）| 类型 | 说明 |
|----------------|------|------|
| RoleId（`role_id`）| long | 联合主键 |
| PermissionId（`permission_id`）| long | 联合主键 |
| + 公共审计字段 | | |

**user_roles**

| 属性名（字段名）| 类型 | 说明 |
|----------------|------|------|
| Id（`id`）| long | 主键，雪花 ID |
| UserId（`user_id`）| long | |
| RoleId（`role_id`）| long | |
| ExpiresAt（`expires_at`）| DateTime? | 可空，Pro 功能预留（角色有效期）|
| Conditions（`conditions`）| string? | JSON，**ABAC 扩展点**，MVP 始终为 null |
| + 公共审计字段 | | |

**user_permissions**

| 属性名（字段名）| 类型 | 说明 |
|----------------|------|------|
| Id（`id`）| long | 主键，雪花 ID |
| UserId（`user_id`）| long | |
| PermissionId（`permission_id`）| long | |
| ExpiresAt（`expires_at`）| DateTime? | 可空 |
| + 公共审计字段 | | |

**login_logs**

| 属性名（字段名）| 类型 | 说明 |
|----------------|------|------|
| Id（`id`）| long | 主键，雪花 ID |
| UserId（`user_id`）| long? | 可空（登录失败时用户可能不存在）|
| Username（`username`）| string | 直接存储，防止用户删除后日志失真 |
| ApplicationId（`application_id`）| long? | 来自哪个应用的登录 |
| IpAddress（`ip_address`）| string | |
| UserAgent（`user_agent`）| string | |
| Status（`status`）| enum | Success / Failed / Locked |
| FailureReason（`failure_reason`）| string? | 可空 |
| + 公共审计字段（created_by 同 user_id）| | |

### 5.3 权限计算规则

用户最终权限 = 通过角色获得的权限 ∪ 直接分配的权限

```
用户权限来源：
  UserRoles → Roles → RolePermissions → Permissions
  UserPermissions → Permissions
```

ABAC 阶段（Phase 2）：在角色权限的基础上叠加 `UserRoles.Conditions` 的属性条件判断，在应用层（`Core/Services`）执行，不依赖数据库 JSON 查询能力。

---

## 六、数据库切换

通过环境变量切换，代码零改动：

```
DB_TYPE=MySql           # 默认
DB_TYPE=PostgreSQL
DB_TYPE=Dameng
DB_TYPE=KingbaseES
DB_TYPE=GaussDB
```

`FreeSqlContext.cs` 根据 `DB_TYPE` 初始化对应的 FreeSQL 实例。

---

## 七、License 架构（扩展点预留）

### 7.1 两仓库策略

| 仓库 | 许可证 | 内容 |
|------|--------|------|
| `identityfold-community`（公开）| Apache 2.0 | Core + Infrastructure + Web + OpenApi 社区版功能 |
| `identityfold-commercial`（私有）| 商业 | 引用 community 包，叠加专业版/企业版功能 |

发布产物由 commercial-repo 构建，包含全部程序集，License Key 决定功能解锁范围。

### 7.2 MVP 预留接口

```csharp
// IdentityFold.Core/Interfaces/ILicenseService.cs
public interface ILicenseService
{
    Edition GetCurrentEdition();
    bool IsFeatureEnabled(Feature feature);
}

// MVP 实现：永远返回社区版
public class CommunityLicenseService : ILicenseService
{
    public Edition GetCurrentEdition() => Edition.Community;
    public bool IsFeatureEnabled(Feature feature) => false;
}
```

商业功能入口统一检查：

```csharp
if (!_licenseService.IsFeatureEnabled(Feature.SAML))
    return UpgradeRequired();
```

---

## 八、MVP 功能范围

### 包含

| 模块 | 功能 |
|------|------|
| 认证 | 用户名/密码登录、OAuth 2.0 + OIDC、SSO、单点登出 |
| 用户管理 | 创建/编辑/禁用、批量导入 CSV、密码重置、账户锁定 |
| 组织架构 | 部门树形管理（含子树查询）|
| 应用管理 | 应用注册、Client Secret、回调地址、应用状态 |
| 角色权限 | 角色 CRUD、权限点定义、角色继承、用户角色分配 |
| 日志 | 登录日志、登录失败日志 |
| OpenApi | 用户信息查询、权限查询、角色查询（只读）|
| 部署 | Docker + Docker Compose 一键启动 |

### 明确不做（Phase 2+）

- 社交登录（钉钉/企微/飞书）
- MFA
- ABAC 条件引擎（数据模型已预留）
- SAML 2.0 / CAS
- Webhook 事件通知
- 岗位管理
- License 签发与验证系统
- Commercial repo

---

## 九、部署方案

### 本地开发

```yaml
# docker-compose.dev.yml
services:
  mysql:
    image: mysql:8
  redis:
    image: redis:7
```

- `IdentityFold.Web` → `https://localhost:5001`
- `IdentityFold.OpenApi` → `https://localhost:5002`

### 生产部署

```yaml
# docker-compose.yml
services:
  identityfold-web:
    image: identityfold/web:latest
    ports: ["5001:5001"]
  identityfold-api:
    image: identityfold/openapi:latest
    ports: ["5002:5002"]
  mysql:
    image: mysql:8
  redis:
    image: redis:7
```

信创环境替换 mysql 镜像为对应国产数据库，修改 `DB_TYPE` 环境变量即可。
