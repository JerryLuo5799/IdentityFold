# Changelog

All notable changes to this project will be documented in this file.

## [1.0.0] - 2026-04-30

### Added

#### Phase 1 - 社区版核心功能
- 项目脚手架搭建
- 用户管理（创建、查询、更新、禁用/启用）
- 角色管理（创建、查询、权限分配）
- 权限管理（创建、分配给角色）
- 应用管理（创建、查询）
- 部门管理（创建、查询）
- 认证功能
  - 用户登录（邮箱/密码）
  - JWT Token 认证
  - 忘记密码/重置密码
- 社交登录
  - 钉钉登录
  - 企业微信登录
  - 飞书登录
  - 微信登录
  - GitHub 登录
  - Google 登录
- MFA（多因素认证）
  - TOTP（Google Authenticator）
- 登录日志
  - 登录成功/失败记录
  - 防暴力破解（连续失败锁定）
- 用户批量导入（CSV 格式）
- 管理后台
  - Dashboard（统计概览）
  - 用户管理界面
  - 角色管理界面
  - 应用管理界面
  - 部门管理界面
  - 登录日志查看

#### Phase 2 - 专业版功能
- SAML 2.0 配置
- CAS 配置
- LDAP/AD 集成配置
- WebAuthn 凭证管理
- 高级密码策略
- 自定义字段
- 标签系统
- 审计日志
- Webhook 通知配置
- License 管理

#### Phase 3 - 企业版功能
- 用户生命周期管理
- 审批工作流
- 审批请求处理

#### 基础设施
- Docker 部署配置
- Docker Compose 配置
- API 版本管理
- Swagger/OpenAPI 文档
- 健康检查端点
- 响应压缩
- 响应缓存
- CORS 配置

### Technical Stack
- .NET 10
- ASP.NET Core
- Blazor Server
- FastEndpoints
- MediatR
- FreeSql
- MySQL
- Redis
- OpenIddict
- JWT
