# 星语UI规范

> 本文档是约束本系统及同类项目前端设计风格的唯一基准。基于现有代码提炼并抽象为通用原则。
> 受众：AI 编码助手（主）、前端开发者（次）。
> 所有组件都必须通过 CSS 变量接入主题系统，随系统主题色自动变化。

---

## 一、设计理念

本规范的视觉语言由三个核心维度构成：

**玻璃拟态（Glassmorphism）**：背景使用半透明磨砂效果（`backdrop-blur`），配合极细边框和柔和阴影，营造浮在内容上方的层次感。Toast、Tooltip、下拉菜单均使用 `.glass-panel` 工具类。

**品牌渐变（Brand Gradient）**：主色调从蓝紫（`#5B5BFF`）渐变到紫（`#8B5CF6`），通过 `--gradient-brand` CSS 变量统一使用。渐变用于主按钮背景、AI 头像、激活态指示器、图标按钮填充变体。所有渐变颜色均可由系统管理员在"站点配置"中修改，并通过 `applyBrandTheme()` 实时注入 `:root`，全站自动跟随。

**微动效（Micro-interactions）**：按钮 hover 时微微上浮（`-translate-y-px`），Slider 滑块 hover 时放大（`scale-110`），Modal 入场 `scaleIn`（从 0.96 放大到 1），Toast 从右侧滑入（`slideInRight`）。所有动效遵循统一的缓动曲线变量。

**深色/浅色双模式**：所有颜色必须通过 CSS 变量引用（`var(--color-*)`）。`:root` 定义浅色值，`html.dark` 覆盖为深色值。禁止使用 `dark:` Tailwind 前缀硬编码颜色——除非该颜色不依赖主题色（如固定语义的分隔线 `border-gray-100 dark:border-gray-800`）。

---

## 二、色彩系统

### 2.1 品牌色阶（动态，可被系统配置覆盖）

定义在 `src/styles/index.css` 的 `@theme` 块，可被 `lib/theme.ts` 的 `applyBrandTheme()` 动态覆盖。

| CSS 变量 | 默认值（蓝紫主题） | 用途 |
|---|---|---|
| `--color-brand-50` | `#eef0ff` | 超浅背景（active 状态浅底色） |
| `--color-brand-100` | `#dee1ff` | 浅背景（hover 浅底色） |
| `--color-brand-200` | `#c2c6ff` | 装饰色 |
| `--color-brand-300` | `#9ea3ff` | 装饰色 |
| `--color-brand-400` | `#7a7eff` | 深色模式 active 次要文字 |
| `--color-brand-500` | `#5b5bff` | **主色（primary）** |
| `--color-brand-600` | `#4a4ae6` | 深色变体 |
| `--color-brand-700` | `#3b3bbf` | 浅色模式 active 文字 |
| `--color-brand-800` | `#2f2f99` | 深色 |
| `--color-brand-900` | `#25257a` | 超深（深色模式 active 背景） |
| `--color-primary` | `var(--color-brand-500)` | 快捷别名，用于 `text-primary` / `bg-primary` |

### 2.2 辅助色（accent，紫色系）

| CSS 变量 | 默认值 | 用途 |
|---|---|---|
| `--color-accent-50` | `#f5f0ff` | 渐变 soft 终点 |
| `--color-accent-100` | `#ebe0ff` | 浅辅助背景 |
| `--color-accent-300` | `#c4a3ff` | 装饰色 |
| `--color-accent-400` | `#a87bff` | 装饰色 |
| `--color-accent-500` | `#8b5cf6` | 品牌渐变终点色 |
| `--color-accent-600` | `#7a3ee6` | 深辅助色 |
| `--color-accent-700` | `#6529c2` | 极深辅助 |

### 2.3 高光色（固定，不随主题变化）

| CSS 变量 | 值 | 用途 |
|---|---|---|
| `--color-cyan-glow` | `#22d3ee` | Aurora 装饰光晕 |
| `--color-pink-glow` | `#f472b6` | Aurora 装饰光晕 |

### 2.4 表层色（浅色 / 深色对照）

表层色用于背景层叠，从 surface-0（最亮）到 surface-3（最暗）。

| CSS 变量 | 浅色值 | 深色值 | 用途 |
|---|---|---|---|
| `--color-surface-0` | `#ffffff` | `#0d0d12` | 卡片、弹框、输入框背景 |
| `--color-surface-1` | `#f7f7fb` | `#161620` | 次要面板背景、设置侧边栏 |
| `--color-surface-2` | `#eef0f6` | `#1f1f2c` | 禁用背景、secondary 按钮背景 |
| `--color-surface-3` | `#e2e5ee` | `#2a2a3a` | hover 背景、Toggle 未激活轨道 |

### 2.5 文字色

| CSS 变量 | 浅色值 | 深色值 | 用途 |
|---|---|---|---|
| `--color-text-primary` | `#0f172a` | `#f1f5f9` | 主要文字 |
| `--color-text-secondary` | `#475569` | `#cbd5e1` | 次要文字、标签 |
| `--color-text-tertiary` | `#94a3b8` | `#94a3b8` | 占位符、辅助说明 |
| `--color-text-muted` | `#cbd5e1` | `#64748b` | 极弱文字 |

### 2.6 边框色

| CSS 变量 | 浅色值 | 深色值 | 用途 |
|---|---|---|---|
| `--color-border-subtle` | `rgba(15,23,42,0.06)` | `rgba(255,255,255,0.06)` | 卡片、弹框边框 |
| `--color-border-default` | `rgba(15,23,42,0.10)` | `rgba(255,255,255,0.10)` | 输入框边框 |
| `--color-border-strong` | `rgba(15,23,42,0.18)` | `rgba(255,255,255,0.18)` | 强调边框 |

### 2.7 渐变变量

| CSS 变量 | 含义 | 用途 |
|---|---|---|
| `--gradient-brand` | `linear-gradient(135deg, brand-500, accent-500)` | 主按钮、AI 头像、激活指示器 |
| `--gradient-brand-soft` | `linear-gradient(135deg, brand-50, accent-50)` | soft 按钮背景、激活 Tab 底色 |
| `--gradient-aurora` | 三层径向渐变（蓝+紫+青） | 页面装饰光晕 |
| `--gradient-mesh-bg` | 四角径向渐变（极弱透明） | body 全局底纹装饰 |

> **深色模式差异**：`html.dark` 中 `--gradient-brand` 端点色略亮（`#6b6bff → #9b6dff`）；`--gradient-brand-soft` 改为半透明叠加，避免深色背景下浅色区块过于刺眼。

---

## 三、主题管理机制

### 3.1 品牌色动态注入

`src/lib/theme.ts` 提供 `applyBrandTheme(themeColor, brandGradient)` 函数，管理员在系统设置"站点配置"中修改主题色后自动触发：

1. 解析主色 HEX（如 `#5B5BFF`）为 RGB 三元组
2. 使用 `mixWhite` 生成 `brand-50` → `brand-400`（越靠前混白越多，比例：0.92 / 0.84 / 0.68 / 0.50 / 0.25）
3. 使用 `mixBlack` 生成 `brand-600` → `brand-900`（比例：0.12 / 0.28 / 0.42 / 0.55）
4. 同步更新 `--shadow-brand-glow` 和 `--shadow-glow`（阴影颜色随主色 RGB 分量变化）
5. 若传入 `brandGradient`（如 `"#5B5BFF,#8B5CF6"`），解析并覆盖 `--gradient-brand`

**效果**：全站所有引用 `--color-brand-*` 的组件自动跟随新主题色，无需额外操作。

### 3.2 深浅模式切换

`src/stores/settingsStore.ts` 的 `applyTheme(theme)` 函数：

- `'light'`：移除 `html.dark` class
- `'dark'`：添加 `html.dark` class
- `'system'`：根据 `window.matchMedia('(prefers-color-scheme: dark)')` 自动切换，并监听系统变化

切换时自动添加 `html.theme-transitioning` class（持续 400ms），触发所有元素的 `background-color` / `color` / `border-color` / `box-shadow` 过渡动画。

### 3.3 主题预设方案（8 套）

管理员可在系统设置 → 站点配置 → ThemePresetSelector 中一键切换：

| 预设 ID | 名称 | 主色 | 渐变终点 |
|---|---|---|---|
| `default` | 默认蓝紫 | `#5B5BFF` | `#8B5CF6` |
| `green` | 清新绿 | `#10B981` | `#34D399` |
| `orange` | 暖橙 | `#F97316` | `#FBBF24` |
| `blue` | 深邃蓝 | `#3B82F6` | `#06B6D4` |
| `purple` | 暗夜紫 | `#8B5CF6` | `#EC4899` |
| `gray` | 极简灰 | `#6B7280` | `#9CA3AF` |
| `pink` | 樱花粉 | `#EC4899` | `#F472B6` |
| `gold` | 金色阳光 | `#F59E0B` | `#EF4444` |

---

## 四、排版系统

### 4.1 字体变量

| CSS 变量 | 字体栈 | 用途 |
|---|---|---|
| `--font-display` | Inter, PingFang SC, Microsoft YaHei, sans-serif | 标题、展示文字 |
| `--font-body` | 同上 | 正文默认 |
| `--font-mono` | JetBrains Mono, Consolas, Monaco | 代码、HEX 颜色输入 |

`body` 全局应用 `--font-body`，并启用 `-webkit-font-smoothing: antialiased`、`letter-spacing: -0.005em`。

### 4.2 文字大小与颜色语义

| 场景 | 大小 / 粗细 | 颜色变量 |
|---|---|---|
| 页面 / 区块标题 | `text-lg font-bold` | `--color-text-primary` |
| 分组小标题 | `text-sm font-semibold` | `--color-text-primary` |
| 设置项标签 | `text-sm font-medium` | `--color-text-primary` |
| 设置项描述 | `text-xs` | `--color-text-tertiary` |
| 卡片副文本 | `text-xs` | `--color-text-secondary` |
| 大数字（统计值） | `text-2xl font-bold` | `--color-text-primary` |
| 单位 / 标注 | `text-xs` | `--color-text-muted` |
| 代码 / HEX | `font-mono text-sm` | `--color-text-primary` |

---

## 五、间距与圆角

### 5.1 圆角变量

| CSS 变量 | 值 | Tailwind 对应 | 典型场景 |
|---|---|---|---|
| `--radius-xl` | `1rem` (16px) | `rounded-2xl` | 卡片、大面板 |
| `--radius-2xl` | `1.5rem` (24px) | `rounded-2xl` | Modal 容器 |
| `--radius-3xl` | `2rem` (32px) | — | 超大面板（备用） |

**常用圆角对照**：

| Tailwind 类 | 实际 px | 典型场景 |
|---|---|---|
| `rounded-lg` | 8px | 小按钮、输入框、标签 |
| `rounded-xl` | 12px | 设置项卡片、列表项 |
| `rounded-2xl` | 16px | Modal、大卡片 |
| `rounded-full` | 50% | Toggle 轨道、Avatar、图标按钮 |

### 5.2 内边距规范

| 场景 | 内边距 |
|---|---|
| 按钮 sm | `px-2.5 py-1.5` |
| 按钮 md | `px-4 py-2` |
| 按钮 lg | `px-5 py-2.5` |
| 输入框（单行） | `px-3 py-1.5` 或 `px-3 py-2` |
| 卡片 / 面板 | `p-4` 或 `p-5` |
| 列表项 | `p-3` |
| 弹框内容区 | `p-6` |

---

## 六、阴影与层叠

### 6.1 阴影变量

| CSS 变量 | 适用场景 |
|---|---|
| `--shadow-soft` | 普通卡片（轻微投影） |
| `--shadow-input` | 聚焦状态的输入框 |
| `--shadow-modal` | Modal 弹框 |
| `--shadow-menu` | 下拉菜单、Toast |
| `--shadow-message` | 聊天气泡 |
| `--shadow-tooltip` | Tooltip 提示框 |
| `--shadow-glow` | 焦点环发光效果 |
| `--shadow-brand-glow` | 品牌色发光（主按钮、AI 头像、Slider 滑块） |

> 深色模式下阴影变量在 `html.dark` 中自动覆盖为更不透明的深色版本，无需额外处理。

### 6.2 层叠规范（z-index）

| z-index | 用途 |
|---|---|
| 自动 | 普通页面内容 |
| `z-10` | 浮动操作按钮、相对定位叠加 |
| `z-20` | Modal 关闭按钮 |
| `z-50` | Modal 遮罩层 |
| `z-[9999]` | Toast 通知（全局最高层） |

---

## 七、动效系统

### 7.1 缓动曲线

| CSS 变量 | 值 | 用途 |
|---|---|---|
| `--ease-out-expo` | `cubic-bezier(0.22, 1, 0.36, 1)` | 快速减速，用于弹出 / 进入动画 |
| `--ease-out-quart` | `cubic-bezier(0.25, 1, 0.5, 1)` | 标准减速，用于 hover 微动 |

### 7.2 时长变量

| CSS 变量 | 值 | 用途 |
|---|---|---|
| `--duration-fast` | `120ms` | 颜色切换、opacity |
| `--duration-normal` | `200ms` | 按钮 hover、背景色切换（组件默认） |
| `--duration-slow` | `320ms` | 弹出动画、主题切换 |

### 7.3 关键帧动画（Tailwind 工具类）

| 动画类 | 效果 | 时长 | 典型场景 |
|---|---|---|---|
| `animate-scale-in` | scale(0.96) → 1，同时淡入 | 220ms | Modal 入场 |
| `animate-fade-in` | opacity 0 → 1 | 180ms | Modal 遮罩、条件显示 |
| `animate-slide-in-right` | 从右侧 24px 滑入并淡入 | 320ms | Toast 入场 |
| `animate-slide-up` | 从下方 8px 滑入并淡入 | 240ms | 浮层、提示 |
| `animate-shimmer` | 骨架屏光泽扫描 | 1.6s loop | 加载占位 |
| `animate-cursor-blink` | 光标闪烁 | 1s step | 流式文字光标 |
| `animate-aurora` | 极光光晕浮动 | 14s loop | 背景装饰 |

---

## 八、响应式设计

### 8.1 断点定义

项目使用 Tailwind CSS 默认断点，采用移动优先策略（`md` 以下为移动端，`md` 及以上为桌面端）。

| 断点前缀 | 最小宽度 | 典型场景 |
|---|---|---|
| 默认（无前缀） | 0px | 移动端基础样式 |
| `sm:` | 640px | 小屏横屏、大手机 |
| `md:` | 768px | **桌面端分界线**，侧边栏展开、多列网格 |
| `lg:` | 1024px | 宽屏优化 |
| `xl:` | 1280px | 大屏额外优化 |
| `max-md:` | ≤767px | 移动端专属样式（Modal 全屏、隐藏桌面元素） |

### 8.2 常用响应式模式

**网格列数自适应**（移动端 1~2 列，桌面端 3~4 列）：

```tsx
// 仪表盘统计卡片：2 列 → 4 列
<div className="grid grid-cols-2 md:grid-cols-4 gap-4">...</div>

// 内容列表：1 列 → 3 列
<div className="grid grid-cols-1 md:grid-cols-3 gap-4">...</div>
```

**移动端全屏 Modal**：

```tsx
// Modal 容器上添加 max-md 断点
<div className="rounded-2xl max-md:rounded-none max-md:h-full max-md:max-w-none">
```

**移动端隐藏桌面专属元素**：

```tsx
// 关闭按钮在移动端隐藏（由独立的返回按钮替代）
<button className="... max-md:hidden">
  <Icon name="close" />
</button>
```

**内边距自适应**：

```tsx
// 移动端有内边距，桌面端无边距（侧边栏已占空间）
<div className="px-4 md:px-0">...</div>
```

### 8.3 移动端适配原则

- **触摸目标**：交互元素最小点击区域 44×44px（约 `h-11 w-11`），列表项中的 Toggle/IconButton 允许降至 `size="sm"`
- **Modal**：移动端自动全屏，圆角归零，关闭按钮隐藏在右上角（由独立的返回箭头顶部替代）
- **Sidebar**：移动端折叠为汉堡菜单，点击展开为浮层覆盖；桌面端固定左侧
- **表格/大列表**：移动端使用卡片堆叠替代传统表格，或启用横向滚动（`overflow-x-auto`）
- **输入框**：移动端 `font-size` 不低于 16px，防止 iOS Safari 自动缩放

---

## 九、原子组件规格

> 路径均位于 `src/components/atoms/`，统一从 `@/components/atoms` 引入。

### 8.1 Button

**文件**：[src/components/atoms/Button.tsx](../src/components/atoms/Button.tsx)

**Props**

```typescript
interface ButtonProps extends ButtonHTMLAttributes<HTMLButtonElement> {
  variant?: 'primary' | 'secondary' | 'soft' | 'ghost' | 'danger'  // 默认 'primary'
  size?: 'sm' | 'md' | 'lg'  // 默认 'md'
  icon?: ReactNode            // 放在文字左侧的图标
}
```

**Variant 规格**

| Variant | 外观 | 何时使用 |
|---|---|---|
| `primary` | 品牌渐变背景，白字，浮起阴影，hover 上移 1px | 主要操作（提交、确认、新建） |
| `secondary` | surface-2 背景，subtle 边框，主色文字 | 次要操作（取消、返回） |
| `soft` | brand-soft 渐变背景，brand-700/300 文字 | 功能操作（智能蒸馏、整合记忆等非破坏性操作） |
| `ghost` | 透明背景，hover 显示 surface-2 | 工具栏内联操作 |
| `danger` | `bg-red-500` 红色背景，hover 加深 | 危险操作（删除、清空） |

**Size 规格**

| Size | 内边距 | 圆角 | 字号 |
|---|---|---|---|
| `sm` | `px-2.5 py-1.5` | `rounded-lg` | `text-xs` |
| `md` | `px-4 py-2` | `rounded-lg` | `text-sm` |
| `lg` | `px-5 py-2.5` | `rounded-xl` | `text-base` |

**通用行为**：
- 过渡：`transition-[transform,box-shadow,background-position,background-color,color] duration-200 ease-out`
- 焦点环：`focus-visible:ring-2 focus-visible:ring-[color:var(--color-brand-500)]/55 focus-visible:ring-offset-1`
- 禁用：`opacity-50 cursor-not-allowed shadow-none translate-y-0`
- 图标+文字间距：`space-x-1.5`

✅ **正确用法**

```tsx
// 主操作
<Button variant="primary" size="md" icon={<Icon name="add" size="sm" />}>
  新建对话
</Button>

// 次要操作
<Button variant="secondary" size="sm">取消</Button>

// 危险操作
<Button variant="danger" size="sm" icon={<Icon name="delete" size="sm" />}>
  删除
</Button>

// 功能操作（如记忆蒸馏）
<Button variant="soft" size="sm" icon={<Icon name="auto_fix_high" size="sm" />}>
  智能蒸馏
</Button>
```

❌ **禁止用法**

```tsx
// 禁止：硬编码颜色，不随主题变化
<button className="bg-blue-500 hover:bg-blue-600 text-white px-4 py-2 rounded">
  提交
</button>

// 禁止：自己写渐变按钮，不使用 Button 组件
<button className="bg-gradient-to-r from-blue-500 to-purple-500 text-white px-4 py-2 rounded-lg">
  确认
</button>

// 禁止：将 primary 作为取消按钮默认变体
<Button>取消</Button>  // 取消应用 variant="secondary" 或 variant="ghost"
```

---

### 8.2 Toggle（开关）

**文件**：[src/components/atoms/Toggle.tsx](../src/components/atoms/Toggle.tsx)

**Props**

```typescript
interface ToggleProps {
  checked: boolean
  onChange: (checked: boolean) => void
  size?: 'sm' | 'md'   // 默认 'md'
  disabled?: boolean
  id?: string          // 与外部 label 关联时使用
  className?: string
}
```

**尺寸规格**

| Size | 轨道 | 滑块 | 位移量 |
|---|---|---|---|
| `sm` | `w-9 h-5`（36×20px） | `w-4 h-4` | 16px |
| `md` | `w-11 h-6`（44×24px） | `w-5 h-5` | 20px |

**视觉细节**：
- 激活轨道：`bg-primary`（跟随主题色）+ `shadow-[0_2px_8px_-2px_rgba(91,91,255,0.55)]`（阴影随主色 applyBrandTheme 更新）
- 未激活轨道：`bg-[var(--color-surface-3)]`（深色模式自动变深）
- 滑块：`bg-white shadow-sm`，位移使用 CSS `translate` 属性，`transition: translate 0.3s ease-in-out`
- 焦点环：`focus-visible:ring-2 focus-visible:ring-[color:var(--color-brand-500)]/55 focus-visible:ring-offset-2`
- 语义化：`role="switch"` + `aria-checked`

✅ **正确用法**

```tsx
// 标准用法：外层用 div 关联标签与开关
<div className="flex items-center justify-between">
  <div>
    <div className="text-sm font-medium text-[var(--color-text-primary)]">启用记忆功能</div>
    <div className="text-xs text-[var(--color-text-tertiary)] mt-0.5">AI 将记住你的偏好</div>
  </div>
  <Toggle checked={enabled} onChange={setEnabled} />
</div>

// 列表项中的小尺寸开关
<Toggle checked={item.enable} onChange={() => handleToggle(item)} size="sm" />
```

❌ **禁止用法**

```tsx
// 禁止：用 <label> 包裹 Toggle，点击触发两次 onChange（HTML 规范双重派发）
<label>
  <Toggle checked={val} onChange={setVal} />
  <span>启用</span>
</label>

// 禁止：手写内联开关，无法跟随主题色
<button
  className={`w-11 h-6 rounded-full ${checked ? 'bg-blue-500' : 'bg-gray-300'}`}
  onClick={() => setChecked(!checked)}
>
  <span className={`w-5 h-5 bg-white rounded-full block transition-transform ${checked ? 'translate-x-5' : 'translate-x-0.5'}`} />
</button>
```

---

### 8.3 Select（下拉选择）

**文件**：[src/components/atoms/Select.tsx](../src/components/atoms/Select.tsx)

**Props**

```typescript
interface SelectOption {
  value: string
  label: string
  icon?: string         // Material Icons 图标名
  description?: string
}

interface SelectProps {
  options: SelectOption[]
  value: string
  onChange: (value: string) => void
  placeholder?: string
  disabled?: boolean
  className?: string
}
```

**视觉规格**：
- 触发按钮：`bg-gray-50 dark:bg-gray-800 min-h-[36px] rounded-lg border`
- 聚焦：`ring-2 ring-primary/50`
- 下拉菜单：`glass-panel shadow-menu rounded-xl animate-slide-up`
- 选项 hover：`bg-[var(--color-surface-2)]`
- 选中项：`text-primary font-medium`

**键盘导航**：Enter / Space 打开；↑↓ 导航；Enter 选中；Escape 关闭。

✅ **正确用法**

```tsx
<Select
  options={[
    { value: 'zh', label: '简体中文' },
    { value: 'en', label: 'English' },
  ]}
  value={language}
  onChange={onLanguageChange}
  className="w-40"
/>
```

❌ **禁止用法**

```tsx
// 禁止：使用原生 <select>（样式无法适配主题，键盘体验差）
<select value={val} onChange={e => setVal(e.target.value)}>
  <option value="zh">简体中文</option>
</select>
```

---

### 8.4 Slider（数字滑动条）

**文件**：[src/components/atoms/Slider.tsx](../src/components/atoms/Slider.tsx)

**Props**

```typescript
interface SliderProps {
  value: number
  onChange: (value: number) => void
  min?: number        // 默认 0
  max?: number        // 默认 100
  step?: number       // 默认 1
  labelLeft?: string  // 左侧标签（如 "小"）
  labelRight?: string // 右侧标签（如 "大"）
  className?: string
}
```

**视觉规格**：
- 轨道：`h-2 rounded-lg`，底色 `var(--slider-track)`（浅色 `#e5e7eb`，深色 `#2a2a36`）
- 已填充部分：动态 `linear-gradient`，从 `brand-500` 到 `accent-500`，随 `percent` 延伸
- 滑块（thumb）：`w-4 h-4 rounded-full bg-[var(--color-brand-500)]`，阴影 `var(--shadow-brand-glow)`
- 滑块 hover：`scale-110`（CSS transition-transform）
- 标签：`text-[10px] text-gray-400`，左右对齐

✅ **正确用法**

```tsx
// 字体大小滑动条
<Slider
  value={fontSize}
  onChange={onFontSizeChange}
  min={12}
  max={24}
  labelLeft="小"
  labelRight="大"
/>

// 温度参数（0~2，步长 0.1）
<Slider value={temperature} onChange={setTemperature} min={0} max={2} step={0.1} />
```

❌ **禁止用法**

```tsx
// 禁止：使用原生 input[type=range]，无品牌渐变轨道和滑块发光效果
<input type="range" value={val} onChange={e => setVal(+e.target.value)} />
```

---

### 8.5 RadioGroup（圆角选择卡片组）

**文件**：[src/components/atoms/RadioGroup.tsx](../src/components/atoms/RadioGroup.tsx)

**适用场景**：卡片式单选，如外观主题选择（浅色 / 深色 / 跟随系统）、内容宽度选择。选项数量建议 2~5 个。

**Props**

```typescript
interface RadioOption<T extends string> {
  value: T
  label: string
  render?: () => ReactNode   // 自定义卡片内容（如主题预览）
}

interface RadioGroupProps<T extends string> {
  name: string
  value: T
  onChange: (value: T) => void
  options: RadioOption<T>[]
  className?: string          // 控制网格列数，如 "grid-cols-3"
  optionClassName?: string
}
```

**视觉规格**：
- 卡片：`h-24 rounded-xl border-2 overflow-hidden`
- 未选中：`border-transparent bg-gray-100 dark:bg-gray-800`，hover `shadow-md`
- 选中：`border-primary`（品牌色边框）+ 右下角 `check_circle` 图标（`text-primary`）
- 标签：`text-xs mt-2 text-center font-medium`，选中时 `text-primary`

✅ **正确用法**

```tsx
<RadioGroup
  name="theme"
  value={theme}
  onChange={onThemeChange}
  className="grid-cols-3"
  options={[
    {
      value: 'light',
      label: '浅色',
      render: () => (
        <div className="absolute inset-x-2 top-2 bottom-0 bg-white rounded-t-lg shadow-sm">
          <div className="p-2 space-y-1">
            <div className="w-8 h-2 bg-gray-100 rounded" />
            <div className="w-12 h-2 bg-gray-100 rounded" />
          </div>
        </div>
      ),
    },
    { value: 'dark', label: '深色' },
    { value: 'system', label: '跟随系统' },
  ]}
/>
```

❌ **禁止用法**

```tsx
// 禁止：用普通 radio input 代替，激活边框不跟随主题色
<div>
  <input type="radio" name="theme" value="light" checked={theme === 'light'} />
  <label className="border-2 rounded-xl h-24 ...">浅色</label>
</div>
```

---

### 8.6 Textarea（多行文本输入）

**文件**：[src/components/atoms/Textarea.tsx](../src/components/atoms/Textarea.tsx)

> `Textarea` 组件本身是**无样式基础层**（无边框、无背景），文字颜色内置 `dark:` 适配。需在外层容器添加视觉样式。

**Props**

```typescript
interface TextareaProps {
  value: string
  onChange: (value: string) => void
  autoResize?: boolean  // 默认 true，内容增长时自动扩展高度（最大 maxRows 行）
  minRows?: number      // 默认 1
  maxRows?: number      // 默认 8
  className?: string
  // 继承 HTMLTextAreaElement 其余属性（placeholder、disabled 等）
}
```

**设置面板中的标准搭配样式**（外层容器提供边框和背景）：

```tsx
<div className="rounded-xl border border-[var(--color-border-default)] bg-[var(--color-surface-0)] px-3 py-2">
  <Textarea
    value={content}
    onChange={setContent}
    minRows={3}
    maxRows={8}
    placeholder="请输入内容..."
  />
</div>
```

**固定高度的简单输入**（不需要自动高度，直接用 textarea + className）：

```tsx
<textarea
  className="w-full px-3 py-2 text-sm rounded-lg resize-none
             border border-[var(--color-border-default)]
             bg-[var(--color-surface-0)]
             text-[var(--color-text-primary)]
             placeholder:text-[var(--color-text-tertiary)]
             focus:outline-none focus:ring-2 focus:ring-[color:var(--color-brand-500)]/40"
  rows={3}
/>
```

✅ **正确用法**

```tsx
// 带字数计数
<div className="relative rounded-xl border border-[var(--color-border-default)] bg-[var(--color-surface-0)] px-3 py-2">
  <Textarea value={text} onChange={setText} maxRows={6} placeholder="描述你的背景..." />
  <span className="absolute bottom-2 right-3 text-xs text-[var(--color-text-muted)]">
    {text.length}/500
  </span>
</div>
```

❌ **禁止用法**

```tsx
// 禁止：直接在 Textarea 上加 border（内外间距不一致，样式混乱）
<Textarea className="border rounded-lg px-3 py-2" value={val} onChange={setVal} />

// 禁止：硬编码文字颜色（深色模式下文字不可见）
<textarea className="text-gray-900 bg-white" />
```

---

### 8.7 Badge（标签徽章）

**文件**：[src/components/atoms/Badge.tsx](../src/components/atoms/Badge.tsx)

**Props**

```typescript
interface BadgeProps {
  children: ReactNode
  variant?: 'default' | 'primary' | 'success' | 'warning' | 'info'  // 默认 'default'
  className?: string
}
```

**Variant 规格**（均支持深浅模式）

| Variant | 背景 | 文字 | 用途 |
|---|---|---|---|
| `default` | `surface-2` | `text-secondary` | 通用分类标签、来源标注 |
| `primary` | `brand-50` / 深色 `brand-900/40` | `brand-700` / `brand-200` | 品牌相关标签 |
| `success` | `emerald-50` / 深色 `emerald-900/25` | `emerald-700` / `emerald-300` | 成功、激活状态 |
| `warning` | `amber-50` / 深色 `amber-900/25` | `amber-700` / `amber-300` | 警告、待处理 |
| `info` | `cyan-50` / 深色 `cyan-900/25` | `cyan-700` / `cyan-300` | 信息提示 |

**视觉规格**：`text-[10px] font-medium px-1.5 py-0.5 rounded`，配合细边框

✅ **正确用法**

```tsx
<Badge variant="primary">记忆</Badge>
<Badge variant="success">已激活</Badge>
<Badge variant="warning">待审核</Badge>
<Badge>分类名</Badge>
```

---

### 8.8 IconButton（图标按钮）

**文件**：[src/components/atoms/IconButton.tsx](../src/components/atoms/IconButton.tsx)

**Props**

```typescript
interface IconButtonProps extends ButtonHTMLAttributes<HTMLButtonElement> {
  icon: string              // Material Icons 图标名
  iconVariant?: 'outlined' | 'filled' | 'symbols'  // 默认 'outlined'
  size?: 'xs' | 'sm' | 'md' | 'lg'   // 默认 'md'
  variant?: 'ghost' | 'filled' | 'circle'          // 默认 'ghost'
  label?: string            // aria-label 和 title（无障碍必填）
}
```

**Variant 规格**

| Variant | 外观 | 用途 |
|---|---|---|
| `ghost` | 透明，hover 显示 surface-2 圆形背景 | 内联操作（删除、编辑、关闭） |
| `filled` | 品牌渐变背景，白色图标，浮起阴影 | 主要入口（如聊天发送按钮） |
| `circle` | surface-2 背景，hover surface-3，圆形 | 工具栏操作 |

**Size 规格**

| Size | 内边距 | Icon 大小 |
|---|---|---|
| `xs` | `p-0.5` | `xs` (12px) |
| `sm` | `p-1` | `sm` (14px) |
| `md` | `p-1.5` | `base` (16px) |
| `lg` | `p-2` | `lg` (18px) |

✅ **正确用法**

```tsx
// 删除图标（列表项）
<IconButton
  icon="delete"
  variant="ghost"
  size="sm"
  label="删除"
  onClick={() => handleDelete(id)}
  className="text-red-400 hover:text-red-600 hover:bg-red-100 dark:hover:bg-red-900/30"
/>

// 编辑图标
<IconButton icon="edit" variant="ghost" size="sm" label="编辑" onClick={handleEdit} />

// 主发送按钮
<IconButton icon="send" variant="filled" size="lg" label="发送" />
```

❌ **禁止用法**

```tsx
// 禁止：缺少 label（无障碍不合格，屏幕阅读器无法识别）
<IconButton icon="delete" onClick={handleDelete} />

// 禁止：手写图标按钮（缺少焦点环、disabled 状态、统一动效）
<button onClick={handleDelete}>
  <span className="material-icons text-red-500">delete</span>
</button>
```

---

## 十、通用组件规格

> 路径均位于 `src/components/common/`，统一从 `@/components/common` 引入。

### 9.1 Modal（模态弹框）

**文件**：[src/components/common/Modal.tsx](../src/components/common/Modal.tsx)

**Props**

```typescript
interface ModalProps {
  open: boolean
  onClose: () => void
  children: ReactNode
  maxWidth?: string      // 默认 'max-w-4xl'，如 'max-w-2xl'、'max-w-lg'
  className?: string
  'data-testid'?: string
}
```

**视觉规格**：
- 遮罩：`bg-slate-950/45 backdrop-blur-md`，`animate-fade-in`
- 容器：`bg-[var(--color-surface-0)] rounded-2xl shadow-modal border border-[var(--color-border-subtle)]`
- 入场：`animate-scale-in`（scale 0.96 → 1，220ms）
- 关闭按钮：右上角，`w-7 h-7 rounded-full bg-[var(--color-surface-2)] hover:bg-[var(--color-surface-3)]`，移动端隐藏
- 移动端：全屏（`max-md:rounded-none max-md:h-full`）
- 键盘：ESC 关闭；`createPortal` 到 `document.body`

✅ **正确用法**

```tsx
<Modal open={isOpen} onClose={() => setIsOpen(false)} maxWidth="max-w-2xl">
  <div className="p-6">
    <h2 className="text-lg font-bold text-[var(--color-text-primary)] mb-4">标题</h2>
    <p className="text-sm text-[var(--color-text-secondary)]">内容描述。</p>
    <div className="flex justify-end gap-2 mt-6">
      <Button variant="secondary" onClick={() => setIsOpen(false)}>取消</Button>
      <Button variant="primary" onClick={handleConfirm}>确认</Button>
    </div>
  </div>
</Modal>
```

❌ **禁止用法**

```tsx
// 禁止：手写 fixed 遮罩（缺 ESC 关闭、portal 渲染、入场动效、深色支持）
{isOpen && (
  <div className="fixed inset-0 bg-black/50 flex items-center justify-center">
    <div className="bg-white rounded-xl p-6">内容</div>
  </div>
)}

// 禁止：硬编码背景色（深色模式不切换）
<div className="bg-white rounded-2xl">...</div>
// 应使用 bg-[var(--color-surface-0)]
```

---

### 9.2 Toast（全局通知）

**文件**：[src/components/common/Toast.tsx](../src/components/common/Toast.tsx)（由 `ToastContainer` 渲染，已在根布局挂载）

**触发方式**：通过 `useToastStore` 的 `addToast` 方法，不要手写 Toast UI。

```typescript
import { useToastStore } from '@/stores/toastStore'
const { addToast } = useToastStore()

addToast({ message: '保存成功', type: 'success' })
addToast({ message: '网络错误，请重试', type: 'error' })
addToast({ message: '注意：此操作不可撤销', type: 'warning' })
addToast({ message: '已同步至云端', type: 'info' })
```

**Type 规格**

| Type | 图标 | 左边条 | 图标色 | 适用场景 |
|---|---|---|---|---|
| `success` | `check_circle` | `emerald-500` | `emerald-500` | 操作成功 |
| `error` | `error` | `red-500` | `red-500` | 操作失败、异常 |
| `warning` | `warning` | `amber-500` | `amber-500` | 潜在问题、不可撤销提醒 |
| `info` | `info` | `brand-500` | `brand-500` | 普通信息（跟随主题色） |

**视觉规格**：
- 位置：`fixed top-4 right-4 z-[9999]`，堆叠排列，`gap-2`
- 容器：`glass-panel shadow-menu rounded-xl`，`animate-slide-in-right`
- 左边条：`before:` 伪元素，`w-1 rounded-full`，绝对定位在左侧内边
- 最大宽度：`max-w-sm`（384px）

❌ **禁止用法**

```tsx
// 禁止：手写弹出通知
<div className="fixed top-4 right-4 bg-green-500 text-white px-4 py-2 rounded">
  保存成功
</div>
```

---

### 9.3 Avatar（头像）

**文件**：[src/components/common/Avatar.tsx](../src/components/common/Avatar.tsx)

**Props**

```typescript
interface AvatarProps {
  type: 'user' | 'ai'
  src?: string       // 用户头像 URL
  alt?: string
  size?: 'sm' | 'md' | 'lg'  // 默认 'md'
  letter?: string    // 回退文字（1 个字符）
  className?: string
}
```

**尺寸规格**

| Size | 样式 | 实际大小 |
|---|---|---|
| `sm` | `w-7 h-7 text-[8px]` | 28×28px |
| `md` | `w-8 h-8 text-xs` | 32×32px |
| `lg` | `w-10 h-10 text-sm` | 40×40px |

- **AI 头像**：`bg-[image:var(--gradient-brand)]`，白色字母，自动跟随主题色
- **用户头像**：有图片 → 显示图片（`object-cover`）；图片加载失败或无图片 → 显示文字（`bg-blue-100 text-blue-600`）

✅ **正确用法**

```tsx
<Avatar type="ai" size="md" letter="N" />
<Avatar type="user" src={user.avatar} letter={user.name[0]} size="lg" />
```

---

### 9.4 Tooltip（悬浮提示）

**文件**：[src/components/common/Tooltip.tsx](../src/components/common/Tooltip.tsx)

**Props**

```typescript
interface TooltipProps {
  content: ReactNode
  children: ReactNode
  position?: 'top' | 'bottom' | 'left' | 'right'  // 默认 'top'
  className?: string
}
```

**视觉规格**：
- 延迟：200ms 后显示，离开立即消失
- 背景：`bg-gray-800 dark:bg-gray-200`（高对比反转色）
- 文字：`text-white dark:text-gray-800 text-xs`
- 圆角：`rounded-lg`，阴影 `shadow-tooltip`，`animate-fade-in`

✅ **正确用法**

```tsx
<Tooltip content="删除此记忆" position="top">
  <IconButton icon="delete" variant="ghost" size="sm" label="删除" />
</Tooltip>
```

---

## 十一、复合组件规格

> 以下为页面中常用的复合 UI 模式，无独立组件文件，但必须遵循统一规格。**所有颜色使用 CSS 变量，禁止硬编码。**

### 10.1 StatCard（数值卡片）

**用途**：仪表盘统计数据，图标 + 名称 + 大数字竖排。

```tsx
<div className="rounded-2xl bg-[var(--color-surface-0)] shadow-[var(--shadow-soft)] border border-[var(--color-border-subtle)] p-5 flex flex-col gap-1">
  <div className="flex items-center gap-2 mb-1">
    <span className="p-1.5 rounded-lg bg-[color:var(--color-brand-50)] text-[color:var(--color-brand-500)]">
      <Icon name="chat" size="base" />
    </span>
    <span className="text-xs text-[var(--color-text-secondary)]">对话数</span>
  </div>
  <span className="text-2xl font-bold text-[var(--color-text-primary)]">1,234</span>
  <span className="text-xs text-[var(--color-text-muted)]">本月累计</span>
</div>
```

**响应式布局**：`grid grid-cols-2 md:grid-cols-4 gap-4`

❌ **禁止**

```tsx
// 禁止：硬编码颜色（深色模式下文字不可见，主题切换后图标色不变）
<div className="bg-white shadow p-5 rounded-2xl">
  <span className="text-gray-500 text-xs">对话数</span>
  <span className="text-2xl font-bold text-gray-900">1,234</span>
</div>
```

---

### 10.2 ProgressBar（进度条）

**用途**：使用量统计、完成度、配额占比。

```tsx
{/* 标准品牌渐变进度条 */}
<div className="w-full bg-[var(--color-surface-3)] rounded-full h-2">
  <div
    className="bg-[image:var(--gradient-brand)] h-2 rounded-full transition-all duration-500"
    style={{ width: `${Math.min(percent, 100)}%` }}
  />
</div>

{/* 超量警告（超过 80% 变为橙色） */}
<div className="w-full bg-[var(--color-surface-3)] rounded-full h-2">
  <div
    className={`h-2 rounded-full transition-all duration-500 ${
      percent > 80
        ? 'bg-amber-500'
        : 'bg-[image:var(--gradient-brand)]'
    }`}
    style={{ width: `${Math.min(percent, 100)}%` }}
  />
</div>
```

❌ **禁止**

```tsx
// 禁止：硬编码蓝色，不跟随主题
<div className="bg-blue-500 h-2 rounded-full" style={{ width: '60%' }} />
```

---

### 10.3 OptionCard（选项卡片）

**用途**：`border-2` 激活边框的单选切换，如内容宽度选择（窄版 / 标准 / 宽版）、回复风格选择。

```tsx
<button
  onClick={() => onChange(value)}
  className={cn(
    'flex items-center justify-center gap-2 px-4 py-3 rounded-xl border-2 transition-all text-sm font-medium',
    isActive
      ? 'border-primary bg-primary/5 text-primary'
      : 'border-[var(--color-border-default)] text-[var(--color-text-secondary)] hover:border-[var(--color-border-strong)]',
  )}
>
  <Icon name="density_small" />
  窄版
</button>
```

**典型布局**：`grid grid-cols-3 gap-3`

❌ **禁止**

```tsx
// 禁止：激活态边框颜色硬编码，不跟随主题
className={isActive ? 'border-blue-500 text-blue-500' : 'border-gray-200'}
```

---

### 10.4 ListItem（列表项）

**用途**：记忆列表、技能列表等每行数据，左侧内容 + 右侧操作区。

```tsx
<div className={cn(
  'p-3 rounded-xl border transition-colors',
  enabled
    ? 'border-[var(--color-border-subtle)] bg-[var(--color-surface-1)]'
    : 'border-[var(--color-border-subtle)] bg-[var(--color-surface-1)] opacity-60',
)}>
  <div className="flex items-start justify-between gap-2">
    {/* 左侧内容 */}
    <div className="flex-1 min-w-0">
      {/* 分类 / 来源标签行 */}
      <div className="flex items-center gap-2 mb-1 flex-wrap">
        <span className="text-xs px-1.5 py-0.5 rounded bg-[var(--color-surface-2)] text-[var(--color-text-secondary)] font-mono">
          分类名
        </span>
        <span className="text-xs text-[var(--color-text-tertiary)] truncate max-w-[200px]">来源</span>
      </div>
      {/* 主文本（最多 3 行截断） */}
      <p className="text-sm text-[var(--color-text-primary)] line-clamp-3">内容正文</p>
    </div>

    {/* 右侧操作 */}
    <div className="flex items-center gap-1 flex-shrink-0">
      <Toggle checked={enabled} onChange={handleToggle} size="sm" />
      <IconButton
        icon="delete"
        variant="ghost"
        size="sm"
        label="删除"
        className="text-red-400 hover:text-red-600 hover:bg-red-100 dark:hover:bg-red-900/30"
      />
    </div>
  </div>
</div>
```

---

### 10.5 SettingsRow（设置项行）

**用途**：设置面板中"左侧标签+描述 / 右侧控件"的标准布局。

```tsx
{/* 带描述文字的设置项行 */}
<div className="flex items-center justify-between">
  <div>
    <div className="text-sm font-medium text-[var(--color-text-primary)]">默认模型</div>
    <div className="text-xs text-[var(--color-text-tertiary)] mt-0.5">新对话使用的默认 AI 模型</div>
  </div>
  <Select options={modelOptions} value={model} onChange={setModel} className="w-48" />
</div>

{/* 无描述的简单设置项行 */}
<div className="flex items-center justify-between">
  <div className="text-sm font-medium text-[var(--color-text-primary)]">发送快捷键</div>
  <Select options={shortcutOptions} value={shortcut} onChange={setShortcut} className="w-40" />
</div>

{/* 分组分隔线 */}
<div className="border-b border-[var(--color-border-subtle)]" />
```

**右侧控件宽度约定**：

| 控件类型 | 宽度 |
|---|---|
| 小型 Select | `w-40` (160px) |
| 中型 Select | `w-48` (192px) |
| 大型 Select / 文本输入 | `w-52` (208px) |
| Toggle | 自适应 |

---

### 10.6 SectionHeader（分组标题）

**用途**：设置面板各功能区的标题，彩色图标背景 + 粗体文字。

```tsx
<h3 className="text-lg font-bold text-[var(--color-text-primary)] mb-6 flex items-center">
  <span className="bg-[color:var(--color-brand-50)] text-[color:var(--color-brand-500)] p-1 rounded mr-3">
    <Icon name="tune" variant="filled" size="lg" />
  </span>
  常规设置
</h3>
```

**图标背景色约定**（按功能语义区分，非主题色绑定）：

| 功能模块 | 图标背景色 | 图标色 |
|---|---|---|
| 常规 / 常用 | `brand-50`（主题色） | `brand-500` |
| 对话 / 聊天 | `bg-purple-100 dark:bg-purple-900/40` | `text-purple-600` |
| 个性化 / 外观 | `bg-pink-100 dark:bg-pink-900/40` | `text-pink-600` |
| 学习 / 记忆 | `bg-emerald-100 dark:bg-emerald-900/40` | `text-emerald-600` |
| 数据 / 存储 | `bg-orange-100 dark:bg-orange-900/40` | `text-orange-600` |
| 安全 / 密钥 | `bg-red-100 dark:bg-red-900/40` | `text-red-600` |

---

### 10.7 Tab 导航

**竖向侧边 Tab**（用于 SettingsModal / SystemSettingsModal）：

```tsx
{/* Tab 按钮 */}
<button
  onClick={() => setActiveTab(tab.id)}
  className={cn(
    'relative w-full flex items-center gap-3 px-3 py-2.5 rounded-xl text-sm font-medium transition-all text-left',
    activeTab === tab.id
      ? 'bg-[image:var(--gradient-brand-soft)] text-[color:var(--color-brand-700)] dark:text-[color:var(--color-brand-200)]'
      : 'text-[var(--color-text-secondary)] hover:bg-[var(--color-surface-2)]',
  )}
>
  {/* 左侧激活指示线 */}
  {activeTab === tab.id && (
    <span className="absolute left-0 top-2 bottom-2 w-0.5 rounded-full bg-[image:var(--gradient-brand)]" />
  )}
  <Icon name={tab.icon} variant={activeTab === tab.id ? 'filled' : 'outlined'} size="base" />
  {tab.label}
</button>
```

**横向顶部 Tab**（用于项目详情、知识管理等内容页）：

```tsx
<div className="flex border-b border-[var(--color-border-subtle)]">
  {tabs.map(tab => (
    <button
      key={tab.id}
      onClick={() => setActiveTab(tab.id)}
      className={cn(
        'px-4 py-2.5 text-sm font-medium border-b-2 transition-colors -mb-px',
        activeTab === tab.id
          ? 'border-[color:var(--color-brand-500)] text-[color:var(--color-brand-500)]'
          : 'border-transparent text-[var(--color-text-secondary)] hover:text-[var(--color-text-primary)]',
      )}
    >
      {tab.label}
    </button>
  ))}
</div>
```

❌ **禁止**

```tsx
// 禁止：激活态颜色硬编码
className={activeTab === id ? 'border-blue-500 text-blue-500' : 'border-transparent'}
```

---

## 十二、图标系统

**来源**：Material Icons（`material-icons-outlined` / `material-icons`）

**组件**：[src/components/common/Icon.tsx](../src/components/common/Icon.tsx)

```typescript
interface IconProps {
  name: string                                           // Material Icons 图标名（如 "delete"、"edit"）
  variant?: 'outlined' | 'filled' | 'symbols'           // 默认 'outlined'
  size?: 'xs' | 'sm' | 'base' | 'lg' | 'xl'            // 默认 'base'
  className?: string
}
```

**尺寸对照**

| Size | px | 典型用途 |
|---|---|---|
| `xs` | 12px | 极小图标 |
| `sm` | 14px | 标签内图标、小按钮 |
| `base` | 16px | 默认内联图标 |
| `lg` | 18px | 分组标题图标 |
| `xl` | 20px | 选中状态 check 图标 |

**使用规范**：
- 激活 / 选中状态：`variant="filled"`；普通状态：`variant="outlined"`
- 颜色通过父元素的 `text-*` 控制，图标本身不单独设颜色
- 按钮内图标优先 `size="sm"` 或 `size="base"`

✅ **正确用法**

```tsx
<Icon name="settings" />
<Icon name="home" variant="filled" className="text-primary" />
<Icon name="psychology" variant="filled" size="lg" />
```

❌ **禁止用法**

```tsx
// 禁止：直接用 span class，绕过尺寸和变体统一管理
<span className="material-icons text-blue-500" style={{ fontSize: 20 }}>delete</span>
```

---

## 十三、全局工具类

定义在 `src/styles/index.css`，直接作为 Tailwind 工具类使用：

| 类名 | 效果 | 典型场景 |
|---|---|---|
| `.glass-panel` | 半透明磨砂背景 + 细边框（浅深自适应） | Toast、Tooltip、DropdownMenu |
| `.text-gradient-brand` | 品牌渐变文字（`background-clip: text`） | 页面主标题、品牌强调 |
| `.aurora-blob` | 极光光晕装饰（缓慢浮动动效） | 背景装饰元素 |
| `.shimmer` | 骨架屏扫光效果 | 加载占位符 |
| `.typing-cursor` | 流式输出光标（闪烁） | AI 回复流式渲染末尾 |
| `.custom-scrollbar` | 品牌色细滚动条 | 长内容区域 |
| `.no-scrollbar` | 隐藏滚动条（保留滚动功能） | 横向滚动区、侧边栏 |
| `.streaming-prose` | 流式 Markdown 内容样式 | AI 消息内容区 |

---

## 十四、UX 交互规范

### 14.1 焦点环（Focus Ring）

所有可交互元素必须有焦点环，统一规格：

```
focus-visible:outline-none
focus-visible:ring-2
focus-visible:ring-[color:var(--color-brand-500)]/55
focus-visible:ring-offset-1
focus-visible:ring-offset-[var(--color-surface-0)]
```

- 使用 `focus-visible:` 前缀，仅键盘导航时显示（鼠标点击不显示）
- 颜色跟随主题色（`brand-500`），透明度 55%
- 所有原子组件已内置；自定义交互元素必须手动补充

### 14.2 Hover 状态

- 纯色背景按钮 / 选项：hover 时背景变深一级（surface-2 → surface-3）
- 渐变按钮（primary）：hover 上浮 1px（`-translate-y-px`），阴影加深
- 图标按钮：hover 时显示圆形背景
- 列表项：hover 时 `shadow-md`
- 所有 hover 动画时长统一 `duration-200 ease-out`

### 14.3 Disabled 状态

统一规格：`opacity-50 cursor-not-allowed`，同时：
- 移除 hover 上浮动效（`disabled:translate-y-0`）
- 移除阴影加深（`disabled:shadow-none`）

### 14.4 加载状态

- 按钮加载：替换图标为 `<Icon name="hourglass_empty" className="animate-spin" />`，按钮整体 `disabled`
- 全局骨架屏：使用 `.shimmer` 类（`bg-[var(--color-surface-2)]` 底色 + 扫光动效）

### 14.5 表单验证

- 输入框 error 状态：`border-red-500 ring-2 ring-red-500/40`
- 错误提示文字：`text-xs text-red-500 mt-1`
- 字数计数：`text-xs text-[var(--color-text-muted)]`，超限变 `text-red-500`

### 14.6 键盘导航

- Select：方向键导航，ESC 关闭，Enter / Space 确认
- Modal：ESC 关闭
- Toggle：Space 切换状态
- Tab 键：顺序焦点切换，焦点环可见

### 14.7 深色模式兼容原则

1. **颜色必须用 CSS 变量**（`var(--color-*)`），禁止硬编码 HEX 或直接写 `bg-gray-800`
2. **允许例外**：固定语义的分隔线（`border-gray-100 dark:border-gray-800`）；状态色（`text-red-500 dark:text-red-400`）
3. **图片 / 媒体**：深色模式下适当降低亮度 `dark:brightness-90`
4. **阴影**：深色模式变量在 `html.dark` 中已覆盖，无需额外处理

### 14.8 性能注意事项

- **动画性能**：优先使用 `transform` 和 `opacity` 做动画（GPU 加速），避免 `width`/`height`/`left`/`top` 等触发布局的属性。已在 `App.css` 中对动画元素添加 `will-change: filter`。
- **减少Motion**：系统已适配 `prefers-reduced-motion: reduce` 媒体查询，对动画敏感的用户自动禁用非必要动效。
- **React 优化**：高频事件回调使用 `useCallback` 包裹，计算密集型派生数据使用 `useMemo` 缓存，避免每次渲染重新计算。
- **懒加载**：非首屏的页面组件使用 `React.lazy()` + `Suspense` 代码分割，减少首屏包体积。
- **骨架屏**：列表和数据面板加载中统一使用 `.shimmer` 类（品牌色扫光动效），而非空白等待。

### 14.9 国际化（i18n）说明

- **翻译方案**：使用 `react-i18next`，翻译文本通过 `useTranslation()` hook 获取，键名以 `t('namespace.key')` 格式使用。
- **语言检测**：支持浏览器语言自动检测，用户可在设置中手动切换（目前支持简体中文、英文）。
- **日期时间**：统一使用 `toLocaleDateString()` / `toLocaleTimeString()` 根据当前语言环境格式化。
- **字体回退**：中文字体栈已包含 `PingFang SC`、`Microsoft YaHei`，确保中英文混排美观。
- **RTL（从右到左）**：当前无 RTL 语言需求，组件未做 RTL 适配。若未来需要支持阿拉伯语等，需在 `html` 标签添加 `dir="rtl"` 并补充 RTL 样式覆盖。

---

## 十五、禁止事项汇总

| 禁止行为 | 正确做法 |
|---|---|
| 硬编码颜色（`bg-white`、`text-gray-900`） | 使用 CSS 变量（`bg-[var(--color-surface-0)]`） |
| 用 `<label>` 包裹 `<Toggle>` 或 `<button>` | 外层改用 `<div>` |
| 手写内联开关滑块 | 使用 `<Toggle>` 组件 |
| 手写渐变按钮 | 使用 `<Button variant="primary">` |
| 使用原生 `<select>` | 使用 `<Select>` 组件 |
| 使用原生 `<input type="range">` | 使用 `<Slider>` 组件 |
| 图标直接写 `<span className="material-icons">` | 使用 `<Icon>` 组件 |
| `IconButton` 不写 `label` prop | 必须提供 `label`（无障碍要求） |
| 自定义交互元素遗漏焦点环 | 手动补充 `focus-visible:ring-*` |
| 模态框不用 `<Modal>` 组件 | 统一使用 `<Modal>` |
| 手写 Toast 弹出通知 | 通过 `useToastStore().addToast()` 触发 |
| 进度条使用蓝色硬编码 | 使用 `bg-[image:var(--gradient-brand)]` |
| StatCard / 卡片用 `dark:bg-gray-800` | 使用 `bg-[var(--color-surface-0)]` 或 `surface-1` |
| Tab 激活态颜色硬编码 | 使用 `var(--color-brand-500)` / `text-primary` |

---

## 十六、设计资源

| 资源 | 链接 / 说明 |
|---|---|
| Material Icons 图标库 | [fonts.google.com/icons](https://fonts.google.com/icons) — 搜索图标名，选择 `Outlined` / `Filled` 变体 |
| Tailwind CSS 文档 | [tailwindcss.com/docs](https://tailwindcss.com/docs) — 工具类速查 |
| 色彩对比度检查 | [WebAIM Contrast Checker](https://webaim.org/resources/contrastchecker/) — WCAG AA/AAA 合规验证 |
| 无障碍检查工具 | [axe DevTools](https://www.deque.com/axe/devtools/) — 浏览器扩展，自动检测 A11y 问题 |
| 色彩调色板生成 | [TinyColor](https://github.com/bgrins/TinyColor) — 颜色变体计算库 |
| 项目 Figma 设计稿 | 联系设计团队获取访问权限 |

---

## 附录：Design Token 速查

```css
/* === 背景 === */
--color-surface-0   /* 卡片、弹框、输入框 */
--color-surface-1   /* 页面次要背景、侧边栏 */
--color-surface-2   /* 禁用、secondary 按钮背景 */
--color-surface-3   /* hover 背景、Toggle 轨道 */

/* === 文字 === */
--color-text-primary    /* 主要文字 */
--color-text-secondary  /* 次要文字、标签 */
--color-text-tertiary   /* 描述、占位符 */
--color-text-muted      /* 极弱文字、字数计数 */

/* === 边框 === */
--color-border-subtle   /* 卡片细边框 */
--color-border-default  /* 输入框边框 */
--color-border-strong   /* 强调边框 */

/* === 品牌色（最常用） === */
--color-brand-500    /* 主色（text-primary / bg-primary 别名） */
--color-brand-50     /* 极浅（active 卡片背景） */
--color-brand-700    /* 浅色模式 active 文字 */
--color-brand-300    /* 深色模式 active 文字 */
--color-brand-900    /* 深色模式 active 背景 */

/* === 渐变 === */
--gradient-brand         /* 主渐变（主按钮、AI 头像） */
--gradient-brand-soft    /* 柔和渐变（soft 按钮、激活 Tab 背景） */

/* === 阴影 === */
--shadow-soft         /* 通用卡片 */
--shadow-modal        /* 弹框 */
--shadow-menu         /* 菜单、Toast */
--shadow-brand-glow   /* 品牌色发光（主按钮、Slider 滑块） */

/* === 动效 === */
--duration-fast        /* 120ms */
--duration-normal      /* 200ms（组件默认） */
--duration-slow        /* 320ms */
--ease-out-expo        /* 弹出动画缓动 */
```
