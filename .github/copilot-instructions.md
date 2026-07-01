# NewLife Copilot 协作指令

本说明适用于新生命团队（NewLife）及其全部开源/衍生项目，规范 Copilot 及类似智能助手在 C#/.NET 项目中的协作行为。
本项目为 Rainbow（彩虹桥）—— 家庭软路由 Web 管理平台。

---

## 1. 触发指令（按需加载）

| 触发信号 | 指令文件 |
|---------|---------|
| Cube/魔方/Web开发/EntityController/Area/区域控制器 | `cube.instructions.md` |
| XCode/实体生成/Model.xml/数据库CRUD | `xcode.instructions.md` |
| 需求分析/架构设计/功能拆分/任务分解/迭代开发 | `development.instructions.md` |

---

## 2. 核心原则

检索优先、风格一致、兼容友好、主动优化。

---

## 3. 项目特定规则

### 3.1 目标框架
- `Rainbow.Data`: netstandard2.0（供全平台共用）
- `Rainbow.Web`: net10.0（Linux 部署）
- `XUnitTest`: net10.0

### 3.2 项目架构
- 两层架构：Data（配置类+模型）+ Web（Cube控制器+视图）
- Shell 命令通过 Service 层封装，Controller 不直接执行 Shell
- 配置类使用 `Config<T>` 模式，自动 JSON 持久化

### 3.3 命名约定
- 类型名使用 .NET 正式名：`String`/`Int32`/`Boolean`/`Int64`
- 私有字段: `_camelCase`
- 文件级命名空间: `namespace Rainbow.Web.Areas.Admin;`
