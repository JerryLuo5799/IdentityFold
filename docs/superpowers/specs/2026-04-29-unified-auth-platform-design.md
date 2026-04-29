# 统一身份与权限管理平台 — 技术架构设计

> 创建时间：2026-04-29
> 状态：设计已确认

---

## 一、产品定位

单租户多应用的身份与权限管理平台。一个组织部署一套，统一管理所有应用的认证、用户和权限。

### 核心价值

1. **多应用统一管理** — 一套系统管所有应用的登录和权限
2. **深度用户管理** — 组织架构、生命周期、属性扩展、自助服务
3. **深度权限管理** — RBAC + ABAC、策略引擎、跨应用权限、审批工作流
4. **国内生态原生支持** — 钉钉/企微/飞书/微信开箱即用
5. **私有化部署** — 数据不出企业，满足等保合规
6. **信创全面适配** — 国产 OS / CPU / 数据库 / 中间件 / 浏览器全覆盖

### 版本划分

| 版本 | 价格 | 定位 | 一句话 |
|------|------|------|--------|
| 社区版 | 免费（Apache 2.0） | 小团队 / 评估 | 能登录 |
| 专业版 | ¥4,999/年/实例 | 中小企业 | 能用好 |
| 企业版 | ¥19,999/年/实例 | 中大型企业 | 能管好 |
| 私有化版 | 联系销售 | 有源码/定制需求的企业 | 能看代码 |

---

## 二、整体架构

### 2.1 部署架构

采用单体架构，分为两个独立部署的站点：

- **Admin 站点** — Blazor Server + Ant Design Blazor，内部管理使用
- **API 站点** — FastEndpoints Web API，提供给第三方系统调用

```
┌─────────────────────────────────────────────────────────────┐
│                    Nginx / 反向代理                          │
│                   (SSL 终止、负载均衡)                       │
└─────────────┬───────────────────────────────┬───────────────┘
              │                               │
              ▼                               ▼
┌─────────────────────────┐     ┌─────────────────────────────┐
│    Admin 站点            │     │    API 站点                  │
│    (Blazor Server)       │     │    (FastEndpoints Web API)  │
│    Ant Design Blazor     │     │    面向第三方系统            │
│    内部管理使用          │     │    支持水平扩展              │
└───────────┬─────────────┘     └──────────────┬──────────────┘
            │                                  │
            ▼                                  ▼
┌─────────────────────────────────────────────────────────────┐
│                 IdentityFold.Application                     │
│              (业务逻辑、CQRS、MediatR)                       │
└───────────────────────────┬─────────────────────────────────┘
                            │
                            ▼
┌─────────────────────────────────────────────────────────────┐
│                IdentityFold.Infrastructure                   │
│          (FreeSql、OpenIddict、缓存、消息队列)               │
└───────────────────────────┬─────────────────────────────────┘
                            │
            ┌───────────────┼───────────────┐
            ▼               ▼               ▼
      ┌──────────┐   ┌──────────┐   ┌──────────────┐
      │ PostgreSQL│   │  Redis   │   │ 消息队列      │
      │ 达梦     │   │ (可选)   │   │ (可选)       │
      │ 人大金仓 │   │          │   │              │
      └──────────┘   └──────────┘   └──────────────┘
```

### 2.2 项目结构

```
IdentityFold/
├── src/
│   ├── IdentityFold.Domain/              # 领域层
│   │   ├── Entities/                     # 实体（带业务规则）
│   │   ├── Enums/                        # 枚举
│   │   ├── Exceptions/                   # 领域异常
│   │   └── Interfaces/                   # 领域接口
│   │
│   ├── IdentityFold.Application/         # 应用层
│   │   ├── Features/                     # CQRS 命令/查询
│   │   │   ├── Users/
│   │   │   │   ├── CreateUser.cs
│   │   │   │   ├── GetUser.cs
│   │   │   │   └── UpdateUser.cs
│   │   │   ├── Roles/
│   │   │   ├── Applications/
│   │   │   └── Auth/
│   │   ├── Common/                       # 公共服务、接口
│   │   └── Extensions/
│   │
│   ├── IdentityFold.Infrastructure/      # 基础设施层
│   │   ├── Persistence/                  # FreeSql DbContext、Repository
│   │   ├── Identity/                     # OpenIddict 配置
│   │   ├── Caching/                      # 缓存抽象
│   │   ├── Messaging/                    # 消息队列抽象
│   │   ├── ExternalServices/             # 外部服务集成
│   │   └── Extensions/
│   │
│   ├── IdentityFold.Admin/               # 管理后台 (Blazor Server)
│   │   ├── Pages/
│   │   ├── Components/
│   │   ├── Services/
│   │   └── wwwroot/
│   │
│   └── IdentityFold.Api/                 # API 站点
│       ├── Endpoints/                    # FastEndpoints
│       │   ├── v1/
│       │   │   ├── Users/
│       │   │   ├── Roles/
│       │   │   └── Auth/
│       └── Extensions/
│
├── tests/
│   ├── IdentityFold.UnitTests/           # 单元测试
│   ├── IdentityFold.IntegrationTests/    # 集成测试
│   └── IdentityFold.ArchTests/           # 架构测试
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
└── .github/
    └── workflows/
        ├── ci.yml
        ├── release.yml
        └── docker.yml
```

---

## 三、技术栈

| 层级 | 技术选型 | 说明 |
|------|----------|------|
| **后端框架** | .NET 10 + ASP.NET Core | LTS 版本 |
| **管理后台** | Blazor Server + Ant Design Blazor | 内部管理 UI |
| **API 框架** | FastEndpoints | 替代 Controller，内置验证 |
| **CQRS** | MediatR | 命令/查询分发 |
| **验证** | FastEndpoints 内置 | Source Generator |
| **对象映射** | Mapperly | Source Generator |
| **ORM** | FreeSql | 多数据库支持 |
| **认证协议** | OpenIddict | OIDC/OAuth 2.0 |
| **日志** | OpenTelemetry + Serilog | 可观测性标准 |
| **缓存** | 可扩展（无/内存/Redis） | 依赖注入 |
| **消息队列** | 可扩展（进程内/Redis Streams/RabbitMQ） | 依赖注入 |
| **测试** | xUnit + Moq + TestContainers | 测试框架 |
| **部署** | Docker + Docker Compose + Helm | 容器化部署 |

---

## 四、关键设计决策

### 4.1 精简版整洁架构

采用整洁架构，但进行精简优化：

- **接口最小化** — 仅在需要解耦时定义
- **DTO 简化** — 直接使用 `record` 类型
- **Command/Query 一体** — Handler 和 Validator 放在同一个文件中
- **实体自包含** — 业务规则放在实体内部

**单文件示例：**

```csharp
public static class CreateUser
{
    public record Command(string Username, string Email, string Phone) 
        : IRequest<Result<Guid>>;

    public class Handler : IRequestHandler<Command, Result<Guid>>
    {
        private readonly AppDbContext _db;
        public Handler(AppDbContext db) => _db = db;

        public async Task<Result<Guid>> Handle(Command request, CancellationToken ct)
        {
            if (await _db.Users.AnyAsync(u => u.Email == request.Email, ct))
                return Result.Fail<Guid>("邮箱已存在");

            var user = User.Create(request.Username, request.Email, request.Phone);
            _db.Users.Add(user);
            await _db.SaveChangesAsync(ct);
            return Result.Ok(user.Id);
        }
    }

    public class Validator : Validator<Command>
    {
        public Validator()
        {
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
            RuleFor(x => x.Username).NotEmpty().MaximumLength(50);
        }
    }
}
```

### 4.2 可扩展基础设施

缓存和消息队列采用抽象接口，支持运行时切换：

**缓存抽象：**

```csharp
public interface ICacheProvider
{
    Task<T?> GetAsync<T>(string key, CancellationToken ct = default);
    Task SetAsync<T>(string key, T value, TimeSpan? expiry = null, CancellationToken ct = default);
    Task RemoveAsync(string key, CancellationToken ct = default);
}

// 实现：
// - NoCacheProvider          # 无缓存（开发/测试）
// - InMemoryCacheProvider    # 进程内存（小规模部署）
// - RedisCacheProvider       # Redis（生产环境）
```

**消息队列抽象：**

```csharp
public interface IMessageQueue
{
    Task PublishAsync<T>(T message, CancellationToken ct = default);
    Task SubscribeAsync<T>(Func<T, Task> handler, CancellationToken ct = default);
}

// 实现：
// - InMemoryMessageQueue     # 进程内（开发/小规模）
// - RedisStreamsMessageQueue # Redis Streams（中等规模）
// - RabbitMqMessageQueue     # RabbitMQ（大规模生产）
```

**配置示例：**

```json
{
  "Infrastructure": {
    "Cache": {
      "Provider": "Redis",
      "ConnectionString": "..."
    },
    "MessageQueue": {
      "Provider": "RedisStreams",
      "ConnectionString": "..."
    }
  }
}
```

### 4.3 多版本管理（开放核心）

采用两个仓库：

```
identityfold-community/          # 开源仓库 (Apache 2.0)
├── src/
│   ├── IdentityFold.Domain/
│   ├── IdentityFold.Application/
│   ├── IdentityFold.Infrastructure/
│   ├── IdentityFold.Admin/
│   └── IdentityFold.Api/
└── LICENSE

identityfold-commercial/         # 商业仓库 (闭源)
├── src/
│   ├── IdentityFold.Professional/   # 专业版功能模块
│   ├── IdentityFold.Enterprise/     # 企业版功能模块
│   └── IdentityFold.Licensing/      # License 验证模块
└── LICENSE
```

**扩展点接口（社区版定义）：**

```csharp
public interface ISamlAuthenticationProvider
{
    Task<SamlResult> AuthenticateAsync(SamlRequest request);
}
```

**商业版实现：**

```csharp
[Feature(FeatureTier.Professional)]
public class SamlAuthenticationProvider : ISamlAuthenticationProvider
{
    // 实现...
}
```

**License 服务：**

```csharp
public interface ILicenseService
{
    bool IsFeatureEnabled(Feature feature);
    LicenseTier GetCurrentTier();
}
```

### 4.4 多数据库支持

通过配置切换数据库类型，统一使用 FreeSql 操作数据库：

**配置：**

```json
{
  "Database": {
    "Type": "PostgreSQL",
    "ConnectionString": "..."
  }
}
```

**FreeSql 初始化：**

```csharp
public static class FreeSqlConfig
{
    public static IFreeSql Create(DatabaseConfig config)
    {
        return new FreeSqlBuilder()
            .UseConnectionString(config.Type, config.ConnectionString)
            .UseAutoSyncStructure(true)
            .Build();
    }
}
```

**支持的数据库：**

| 数据库 | 说明 |
|--------|------|
| PostgreSQL | 默认推荐 |
| 达梦 DM8 | 信创数据库主流 |
| 人大金仓 KingBase ES | 政务市场 |
| OceanBase | 兼容 MySQL 协议 |
| TiDB | 兼容 MySQL 协议 |
| GaussDB | 华为生态 |
| MySQL | 通用 |

**约束：** 开发过程中统一使用 FreeSql API，不手写 SQL 语句，确保跨数据库兼容性。

### 4.5 API 版本管理

采用 URL 路径版本：

```
/api/v1/users
/api/v1/applications
/api/v1/auth/authorize
```

---

## 五、日志与监控

采用 OpenTelemetry 标准，支持多种后端：

```
应用日志 → OpenTelemetry Collector → 后端存储
                                        ├── 文件（默认）
                                        ├── Seq（可选）
                                        ├── Elasticsearch（可选）
                                        ├── Loki（可选）
                                        └── 国产日志平台（可选）
```

**配置示例：**

```json
{
  "OpenTelemetry": {
    "OtlpEndpoint": "http://otel-collector:4317",
    "Headers": {
      "X-Seq-ApiKey": "xxx"
    }
  }
}
```

**默认行为：**
- 开发环境：Console + File
- 生产环境：File + 可配置高级日志平台

---

## 六、安全策略

| 安全措施 | 实现方式 |
|----------|----------|
| HTTPS | Nginx SSL 终止 + 应用层强制 HTTPS |
| CORS | 配置允许的源、方法、头部 |
| Rate Limiting | ASP.NET Core 内置限流中间件 |
| CSRF | Blazor Server 内置 + API Token 验证 |
| XSS | 输入验证 + 输出编码 |
| SQL 注入 | FreeSql 参数化查询 |
| 审计日志 | 关键操作记录到数据库 + OpenTelemetry |

---

## 七、测试策略

```
tests/
├── IdentityFold.UnitTests/           # 单元测试（快速、无外部依赖）
│   ├── Domain/                       # 实体、值对象测试
│   ├── Application/                  # Handler、Validator 测试
│   └── Infrastructure/               # 服务测试
│
├── IdentityFold.IntegrationTests/    # 集成测试（数据库、缓存）
│   ├── Api/                          # API 端点测试
│   └── Database/                     # 数据库操作测试
│
└── IdentityFold.ArchTests/           # 架构测试
    ├── DependencyTests.cs            # 依赖规则
    └── NamingConventionTests.cs      # 命名规范
```

**架构测试示例：**

```csharp
[Fact]
public void Domain_Should_Not_Depend_On_Infrastructure()
{
    var domainAssembly = typeof(User).Assembly;
    var result = Types.InAssembly(domainAssembly)
        .ShouldNot()
        .HaveDependencyOn("IdentityFold.Infrastructure")
        .GetResult();
    
    result.IsSuccessful.Should().BeTrue();
}
```

---

## 八、部署架构

### 8.1 Docker 部署

```yaml
version: '3.8'
services:
  admin:
    build:
      context: .
      dockerfile: deploy/docker/Dockerfile.admin
    ports:
      - "5000:8080"
    depends_on:
      - db
      - redis

  api:
    build:
      context: .
      dockerfile: deploy/docker/Dockerfile.api
    ports:
      - "5001:8080"
    depends_on:
      - db
      - redis

  db:
    image: postgres:16
    environment:
      POSTGRES_DB: identityfold
      POSTGRES_PASSWORD: ${DB_PASSWORD}

  redis:
    image: redis:7-alpine
```

### 8.2 Kubernetes 部署

提供 Helm Chart，支持：
- 可配置副本数
- 资源限制
- 健康检查
- 水平扩展

---

## 九、开发阶段规划

### Phase 1（Month 1-3）：MVP（社区版核心）

目标：核心认证 + 基础用户管理，能跑通 SSO

- [ ] 项目脚手架 + 数据库设计
- [ ] 用户注册/登录（邮箱/手机）
- [ ] 基础组织架构（部门管理）
- [ ] OAuth 2.0 + OIDC 认证引擎
- [ ] 应用注册与配置
- [ ] 基础 RBAC 权限
- [ ] 钉钉/企微/飞书社交登录
- [ ] Docker 一键部署
- [ ] 管理后台（用户/角色/应用管理）
- [ ] 基础 API

### Phase 2（Month 3-6）：专业版

目标：社区版完善 + 专业版功能，开始第一次收费

社区版完善：
- [ ] MFA（TOTP、短信）
- [ ] 登录日志
- [ ] 用户批量导入
- [ ] 自助服务（个人中心、忘记密码）
- [ ] 中文文档 + 接入指南
- [ ] SDK（Java / .NET / Go / Node.js）
- [ ] GitHub 开源 + 社区运营

专业版功能：
- [ ] SAML 2.0 + CAS 支持
- [ ] LDAP/AD 集成
- [ ] WebAuthn
- [ ] 高级密码策略
- [ ] 自定义字段 + 标签
- [ ] 矩阵组织架构
- [ ] 角色有效期
- [ ] 跨应用权限 + 权限委托
- [ ] 管理操作审计 + 异常登录检测
- [ ] Webhook 事件通知
- [ ] License 签发与验证（专业版）

### Phase 3（Month 6-12）：企业版

目标：深度管控功能，提升客单价

- [ ] 用户生命周期管理（入职/调岗/离职自动化）
- [ ] 汇报关系 + 审批链推导
- [ ] 通讯录可见性控制
- [ ] ABAC 属性条件
- [ ] 权限策略引擎
- [ ] 审批工作流
- [ ] 权限可视化（矩阵/关系图）
- [ ] HR 系统对接
- [ ] MFA 策略 + 信任设备
- [ ] 异常行为告警
- [ ] 等保合规报表
- [ ] 品牌定制
- [ ] License 签发与验证（企业版）

### Phase 4（Month 12+）：私有化版 + 商业扩展

目标：源码授权和 OEM，扩大收入

- [ ] 私有化版源码交付流程
- [ ] 白标 + 嵌入式部署
- [ ] OEM 许可协议
- [ ] 合作伙伴计划
- [ ] 更多 SDK
- [ ] Kubernetes Helm Chart
- [ ] 性能优化（大规模用户）
- [ ] 考虑全职投入

---

## 附录：功能模块总览

```
统一身份与权限管理平台
│
├── 1. 多应用管理
│   ├── 1.1 应用注册与配置
│   ├── 1.2 应用分组
│   ├── 1.3 单点登录（SSO）
│   └── 1.4 应用接入引导
│
├── 2. 用户管理
│   ├── 2.1 组织架构
│   ├── 2.2 用户生命周期
│   ├── 2.3 用户属性扩展
│   ├── 2.4 自助服务
│   ├── 2.5 通讯录可见性控制
│   └── 2.6 用户同步
│
├── 3. 权限管理
│   ├── 3.1 RBAC + ABAC 混合模型
│   ├── 3.2 权限策略引擎
│   ├── 3.3 跨应用权限
│   ├── 3.4 审批工作流
│   └── 3.5 权限可视化
│
├── 4. 认证
│   ├── 4.1 认证协议
│   ├── 4.2 社交登录
│   ├── 4.3 多因素认证（MFA）
│   ├── 4.4 密码策略
│   └── 4.5 LDAP/AD 集成
│
├── 5. 审计与合规
│   ├── 5.1 操作审计日志
│   ├── 5.2 登录审计
│   ├── 5.3 异常检测
│   └── 5.4 合规报表
│
├── 6. 基础设施
│   ├── 6.1 部署
│   ├── 6.2 API / SDK
│   ├── 6.3 管理后台
│   └── 6.4 高可用
│
└── 7. 信创适配
    ├── 7.1 操作系统
    ├── 7.2 CPU 架构
    ├── 7.3 数据库
    ├── 7.4 中间件
    └── 7.5 浏览器
```

---

## 附录：技术选型理由

| 选型 | 理由 |
|------|------|
| .NET 10 | 性能好、LTS 版本、国内企业信任 |
| Blazor Server | 单一部署、全 .NET 栈、适合内部管理 |
| FastEndpoints | Source Generator 验证、性能优秀 |
| MediatR | 成熟的 CQRS 实现 |
| Mapperly | Source Generator 映射、编译时生成 |
| FreeSql | 国产 ORM、多数据库支持好 |
| OpenIddict | 开源免费、ASP.NET Core 集成 |
| OpenTelemetry | 云原生可观测性标准 |
