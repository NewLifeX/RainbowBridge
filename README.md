# RainbowBridge（彩虹桥）— 家庭软路由 Web 管理平台

![License](https://img.shields.io/github/license/newlifex/rainbowbridge?logo=github)
![.NET](https://img.shields.io/badge/.NET-8.0%20%7C%209.0%20%7C%2010.0-blueviolet?logo=dotnet)

**RainbowBridge（彩虹桥）** 是一款**纯国产自主研发、MIT 开源**的家庭软路由 Web 管理平台，基于 NewLife.Cube 体系构建。安装在 Debian 软路由上，通过 Web 界面管理 PPPoE 拨号、DHCP/DNS、防火墙/NAT，并提供儿童上网防沉迷管控功能。

---

## 核心特性

| 特性 | 说明 |
|------|------|
| **Web 可视化管理** | 所有网络管理操作均通过 Cube 后台页面完成，告别 SSH 命令行 |
| **实时监控 Dashboard** | 接口流量速率、CPU/内存/磁盘负载、在线设备、连接数 |
| **PPPoE 拨号管理** | 一键拨号/断开、状态查看、自动重拨、公网 IP 显示 |
| **DHCP 设备管理** | 在线设备列表、静态 IP 绑定、MAC 黑名单、设备备注 |
| **DNS 控制** | 上游 DNS 切换、域名劫持、广告过滤、儿童模式白名单 |
| **防火墙/NAT** | 端口映射、IP/MAC 黑白名单、时间段规则 |
| **上网防沉迷** | 设备分组、定时断网（学习模式）、上网时长统计、周报推送 |
| **零依赖** | 仅依赖 NewLife.Core 系列包，NuGet 依赖链中无第三方包 |
| **MIT 开源** | 纯国产自主研发，无商业限制，可自由修改和分发 |

---

## 差异化优势

### 🧒 深度家庭管控
现有软路由系统都缺乏"以家庭为中心"的设计理念。RainbowBridge 独创：
- **学习模式**：为不同设备分组设置每日可用时间段，到点自动断网
- **临时奖励**：家长可为孩子一键"奖励"额外上网时长
- **周报推送**：每周自动生成孩子上网行为报告

### 🖥️ .NET 技术栈
软路由管理领域目前无一款 .NET 开源方案。RainbowBridge 让 .NET 开发者用自己熟悉的技术栈管理家庭网络。

### 📦 低门槛部署
不需刷机、不需替换系统。在已有 Debian 软路由上 `dotnet run` 或 systemd 服务一键启动。

---

## 快速开始

### 环境要求

- Debian 13+ / Ubuntu 22.04+
- .NET 8.0 / 9.0 / 10.0
- 已配置 pppoe / dnsmasq / iptables

### 安装

```bash
# 克隆仓库
git clone https://github.com/newlifex/rainbowbridge.git
cd rainbowbridge

# 发布
dotnet publish -c Release -o /opt/rainbowbridge RainbowBridge.Web/

# 配置 sudo 权限
sudo cp deploy/rainbowbridge.sudoers /etc/sudoers.d/rainbowbridge

# 安装 systemd 服务
sudo cp deploy/rainbowbridge.service /etc/systemd/system/
sudo systemctl enable rainbowbridge
sudo systemctl start rainbowbridge
```

### 访问

打开浏览器访问 `http://{软路由IP}:8080`，默认账号 `admin` / 密码 `admin`。

---

## 项目结构

```
RainbowBridge/
├── RainbowBridge.Web/         # Cube MVC 管理后台
│   ├── Areas/                 # 功能区域（Admin / Network）
│   ├── Controllers/           # 控制器
│   ├── Views/                 # 视图模板
│   ├── wwwroot/               # 静态资源
│   └── Program.cs             # 启动入口
├── RainbowBridge.Service/     # 桥接服务层
│   ├── ShellExecutor.cs       # Shell 命令安全执行器
│   ├── PppManager.cs          # PPPoE 管理
│   ├── DnsmasqManager.cs      # DHCP/DNS 管理
│   ├── FirewallManager.cs     # 防火墙管理
│   ├── MonitorCollector.cs    # 系统监控采集
│   └── DeviceTracker.cs       # 设备追踪统计
├── RainbowBridge.Tests/       # 单元测试（xUnit）
├── Doc/                       # 项目文档
│   ├── 需求文档.md
│   ├── 架构设计.md
│   ├── 功能模块清单.md
│   └── 竞品分析.md
├── deploy/                    # 部署配置
│   ├── rainbowbridge.service  # systemd 服务文件
│   └── rainbowbridge.sudoers  # sudo 权限配置
└── README.md
```

---

## 文档

| 文档 | 说明 |
|------|------|
| [需求文档](Doc/需求文档.md) | 项目背景、目标、用户角色、功能需求、非功能需求 |
| [架构设计](Doc/架构设计.md) | 分层架构、数据模型、桥接服务层设计、部署架构 |
| [功能模块清单](Doc/功能模块清单.md) | 16 个功能模块的详细子任务拆解与依赖关系 |
| [竞品分析](Doc/竞品分析.md) | OpenWrt / pfSense / RouterOS / iKuai 功能对比与差距分析 |

---

## 技术栈

| 组件 | 选型 |
|------|------|
| Web 框架 | NewLife.Cube（MVC） |
| 后端运行时 | .NET 8.0 / 9.0 / 10.0 |
| 前端 | jQuery + Bootstrap 5（Cube 自带） |
| 图表库 | ECharts |
| 数据持久化 | SQLite + Config\<T\> JSON |
| 日志 | NewLife.Core XTrace |
| 定时任务 | TimerX（NewLife.Core） |

---

## 许可证

MIT License - 完全开源，自由使用、修改和分发。
