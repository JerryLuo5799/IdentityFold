# IdentityFold - 统一身份与权限管理平台

## 简介

IdentityFold 是一个国内最易用的私有化部署统一认证平台，为组织提供统一的身份认证、用户管理和权限管理解决方案。

## 核心功能

### 1. 多应用统一管理
- 应用注册与配置
- 单点登录（SSO）
- 应用分组管理

### 2. 用户管理
- 组织架构管理（部门树）
- 用户生命周期管理
- 自定义字段和标签
- 用户批量导入

### 3. 权限管理
- RBAC 权限模型
- 角色管理
- 权限分配
- 审批工作流

### 4. 认证
- OAuth 2.0 / OIDC
- SAML 2.0
- CAS
- LDAP/AD 集成
- 社交登录（钉钉、企微、飞书、微信、GitHub、Google）
- MFA（TOTP）

### 5. 审计与合规
- 登录日志
- 操作审计
- 异常检测

## 技术栈

| 组件 | 技术选型 |
|------|----------|
| 后端框架 | .NET 10 + ASP.NET Core |
| 管理后台 | Blazor Server |
| API 框架 | FastEndpoints |
| ORM | FreeSql |
| 数据库 | MySQL |
| 缓存 | Redis |
| 认证 | OpenIddict + JWT |

## 快速开始

### 环境要求

- .NET 10 SDK
- MySQL 8.0+
- Redis (可选)

### 安装步骤

1. 克隆项目
```bash
git clone https://github.com/your-org/identityfold.git
cd identityfold
```

2. 配置数据库
```json
// src/IdentityFold.Api/appsettings.json
{
  "Database": {
    "Type": "MySql",
    "ConnectionString": "Server=127.0.0.1;Port=3306;Database=identityfold;Uid=root;Pwd=your_password;Allow User Variables=True"
  }
}
```

3. 创建数据库
```sql
CREATE DATABASE identityfold CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
```

4. 运行项目
```bash
# 启动 API 站点
dotnet run --project src/IdentityFold.Api

# 启动管理后台
dotnet run --project src/IdentityFold.Admin
```

5. 访问
- API: http://localhost:5001
- 管理后台: http://localhost:5000
- Swagger 文档: http://localhost:5001/swagger

## Docker 部署

```bash
cd deploy/docker
docker-compose up -d
```

## API 文档

### 认证

#### 用户登录
```http
POST /api/v1/auth/login
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "password123"
}
```

响应：
```json
{
  "userId": "guid",
  "username": "string",
  "email": "string",
  "token": "jwt_token",
  "expiresAt": "datetime"
}
```

#### 社交登录
```http
POST /api/v1/auth/social-login
Content-Type: application/json

{
  "provider": "GitHub",
  "code": "auth_code",
  "redirectUri": "https://your-app.com/callback"
}
```

### 用户管理

#### 创建用户
```http
POST /api/v1/users
Authorization: Bearer {token}
Content-Type: application/json

{
  "username": "newuser",
  "email": "newuser@example.com",
  "phone": "13800138000"
}
```

#### 获取用户列表
```http
GET /api/v1/users?page=1&pageSize=10&keyword=search
Authorization: Bearer {token}
```

#### 批量导入用户
```http
POST /api/v1/users/batch-import
Authorization: Bearer {token}
Content-Type: multipart/form-data

file: users.csv
```

CSV 格式：
```csv
username,email,phone,password
user1,user1@example.com,13800000001,password123
user2,user2@example.com,13800000002,password456
```

### 角色管理

#### 创建角色
```http
POST /api/v1/roles
Authorization: Bearer {token}
Content-Type: application/json

{
  "name": "管理员",
  "code": "admin",
  "description": "系统管理员角色",
  "isGlobal": true
}
```

#### 分配角色给用户
```http
POST /api/v1/roles/assign-to-user
Authorization: Bearer {token}
Content-Type: application/json

{
  "userId": "guid",
  "roleId": "guid",
  "expiresAt": "2026-12-31T23:59:59Z"
}
```

### 权限管理

#### 创建权限
```http
POST /api/v1/permissions
Authorization: Bearer {token}
Content-Type: application/json

{
  "name": "查看用户",
  "code": "user.view",
  "description": "查看用户信息"
}
```

#### 分配权限给角色
```http
POST /api/v1/roles/assign-permission
Authorization: Bearer {token}
Content-Type: application/json

{
  "roleId": "guid",
  "permissionId": "guid"
}
```

### 应用管理

#### 创建应用
```http
POST /api/v1/clients
Authorization: Bearer {token}
Content-Type: application/json

{
  "name": "我的应用",
  "clientId": "my-app",
  "description": "应用描述"
}
```

### 部门管理

#### 创建部门
```http
POST /api/v1/departments
Authorization: Bearer {token}
Content-Type: application/json

{
  "name": "技术部",
  "code": "TECH",
  "parentId": null
}
```

### MFA

#### 启用 MFA
```http
POST /api/v1/mfa/enable
Authorization: Bearer {token}
```

响应：
```json
{
  "secret": "BASE32_SECRET",
  "qrCodeUri": "otpauth://totp/..."
}
```

#### 验证 MFA
```http
POST /api/v1/mfa/verify
Authorization: Bearer {token}
Content-Type: application/json

{
  "code": "123456"
}
```

### 审批工作流

#### 创建审批工作流
```http
POST /api/v1/approval-workflows
Authorization: Bearer {token}
Content-Type: application/json

{
  "name": "权限申请审批",
  "description": "权限申请审批流程",
  "steps": "[{\"step\":1,\"approverType\":\"manager\"},{\"step\":2,\"approverType\":\"admin\"}]"
}
```

#### 提交审批请求
```http
POST /api/v1/approval-requests
Authorization: Bearer {token}
Content-Type: application/json

{
  "workflowId": "guid",
  "requesterId": "guid",
  "requestType": "Permission",
  "requestData": "{\"permissionId\":\"guid\"}"
}
```

#### 处理审批
```http
POST /api/v1/approval-requests/{id}/process
Authorization: Bearer {token}
Content-Type: application/json

{
  "approverId": "guid",
  "action": "Approved",
  "comments": "同意"
}
```

## 版本说明

| 版本 | 价格 | 功能 |
|------|------|------|
| 社区版 | 免费 | 基础认证、用户管理、RBAC |
| 专业版 | ¥4,999/年 | SAML、LDAP、WebAuthn、审计日志 |
| 企业版 | ¥19,999/年 | 审批工作流、权限可视化、生命周期管理 |
| 私有化版 | 联系销售 | 源码授权、白标、定制开发 |

## 许可证

Apache 2.0 (社区版)

## 支持

- 文档: https://docs.identityfold.com
- Issues: https://github.com/your-org/identityfold/issues
- 邮箱: support@identityfold.com
