# Rainbow（彩虹桥）— 通用 Linux 软路由 Web 管理平台

![License](https://img.shields.io/github/license/newlifex/Rainbow?logo=github)
![.NET](https://img.shields.io/badge/.NET-10.0-blueviolet?logo=dotnet)

**Rainbow（彩虹桥）** 是一款**纯国产自主研发、MIT 开源**的通用 Linux 软路由 Web 管理平台，基于 NewLife.Cube 体系构建。运行在 Debian/Ubuntu/CentOS 等 Linux 发行版上，适用于**家庭、工作室、中小企业**等场景。通过 Web 界面管理多 WAN 负载均衡、PPPoE 拨号、DHCP/DNS、IPv6、VLAN、静态路由、VPN、防火墙/NAT，并提供儿童上网防沉迷管控功能。

📖 详细文档：[需求文档](Doc/需求文档.md) | [功能模块清单](Doc/功能模块清单.md) | [架构设计](Doc/架构设计.md) | [竞品分析](Doc/竞品分析.md)

---

## 核心特性

| 特性 | 说明 |
|------|------|
| **多 WAN 负载均衡** | 多线宽带接入，策略路由、故障切换、权重/轮询/源地址哈希 |
| **IPv6 全支持** | DHCPv6/RA/SLAAC、DHCPv6-PD 前缀委派、ip6tables 防火墙 |
| **DHCP/DNS 管理** | 在线设备、静态绑定、DNS 劫持、广告过滤、儿童模式白名单 |
| **防火墙/NAT** | 端口映射、IP/MAC 黑名单、时间段规则、IPv4/IPv6 双栈 |
| **VLAN + 静态路由** | 802.1Q VLAN 子接口、IPv4/IPv6 静态路由、策略路由 |
| **VPN** | WireGuard 客户端/服务端 + OpenVPN 客户端/服务端 |
| **上网防沉迷** | 设备分组、定时断网（学习模式）、时长统计 |
| **认证安全** | Cube RBAC + OAuth2.0/OIDC SSO + 防暴力破解 |
| **零依赖** | 仅依赖 NewLife.Core 系列，NuGet 无第三方包 |
| **StarAgent 守护** | 自动发现 .NET 项目，崩溃重启，远程管理 |

---

## 快速开始

```bash
# 克隆
git clone https://github.com/newlifex/Rainbow.git
cd Rainbow

# 编译
dotnet build -c Release

# 启动（StarAgent 守护，无需 systemd）
dotnet run --project Rainbow.Web
```

打开 `http://{IP}:8080`，默认账号 `admin` / `admin`。系统服务由 StarAgent 自动管理。

---

## 项目结构

```
Rainbow/
├── Rainbow.Data/          # 数据层（netstandard2.0）：Config<T> 配置类 + 桥接服务
├── Rainbow.Web/           # Cube MVC 管理后台（net10.0）：Area 区域 + 控制器 + 视图
├── XUnitTest/             # 单元测试：xUnit
├── Doc/                   # 项目文档
└── Rainbow.sln
```

---

## 技术栈

| 组件 | 选型 |
|------|------|
| Web 框架 | NewLife.Cube（MVC） |
| 运行时 | .NET 10.0 |
| 进程守护 | StarAgent（星尘代理） |
| 前端 | jQuery + Bootstrap 5（Cube 自带）+ ECharts |
| 持久化 | SQLite + `Config<T>` JSON |
| 日志 | NewLife.Core XTrace |

---

## 许可证

MIT License
