import { useState, useRef } from 'react'
import { NavLink, useLocation } from 'react-router-dom'
import { cn } from '@/lib/utils'
import { Icon } from '@/components/common/Icon'
import { Tooltip } from '@/components/common/Tooltip'
import { UserMenu } from './UserMenu'

export interface NavChild {
  to: string
  label: string
}

export interface NavItem {
  to: string
  label: string
  icon: string
  children?: NavChild[]
}

export const navItems: NavItem[] = [
  { to: '/', label: '仪表盘', icon: 'dashboard' },
  { to: '/network', label: '网络概览', icon: 'monitor' },
  {
    to: '/devices',
    label: '终端管理',
    icon: 'devices',
    children: [
      { to: '/devices', label: '设备列表' },
      { to: '/members', label: '用户档案' },
    ],
  },
  {
    to: '/network/wan',
    label: '网络配置',
    icon: 'router',
    children: [
      { to: '/network/wan', label: '多WAN' },
      { to: '/network/pppoe', label: 'PPPoE 拨号' },
      { to: '/network/dhcp', label: 'DHCP 服务' },
      { to: '/network/ipv6', label: 'IPv6' },
      { to: '/network/vlan', label: 'VLAN' },
      { to: '/network/routes', label: '静态路由' },
      { to: '/network/qos', label: 'QoS 限速' },
      { to: '/network/connections', label: '网络连接' },
    ],
  },
  {
    to: '/firewall',
    label: '安全',
    icon: 'shield',
    children: [
      { to: '/firewall', label: '防火墙' },
      { to: '/firewall/family', label: '家庭管控' },
      { to: '/firewall/dns', label: 'DNS 管控' },
    ],
  },
  {
    to: '/dns',
    label: 'DNS',
    icon: 'dns',
    children: [
      { to: '/firewall/dns', label: 'DNS 管控' },
      { to: '/dns/query-logs', label: 'DNS 查询日志' },
      { to: '/dns/resolutions', label: 'DNS 解析表' },
    ],
  },
  {
    to: '/network/wireguard',
    label: 'VPN 服务',
    icon: 'vpn_key',
    children: [
      { to: '/network/wireguard', label: 'WireGuard' },
      { to: '/network/openvpn', label: 'OpenVPN' },
    ],
  },
  {
    to: '/stats',
    label: '统计',
    icon: 'bar_chart',
    children: [
      { to: '/stats', label: '总览' },
      { to: '/stats/devices', label: '设备流量' },
      { to: '/stats/interfaces', label: '网卡流量' },
      { to: '/stats/members', label: '用户流量' },
    ],
  },
  {
    to: '/logs',
    label: '系统运维',
    icon: 'manage_accounts',
    children: [
      { to: '/logs', label: '操作日志' },
      { to: '/diagnostics', label: '网络诊断' },
      { to: '/settings', label: '系统设置' },
    ],
  },
]

interface SidebarProps {
  userName?: string
  userAvatar?: string
  isAdmin?: boolean
  collapsed?: boolean
  onToggle?: () => void
  onSettingsClick?: () => void
  onAdminClick?: () => void
  onLogout?: () => void
  className?: string
}

export function Sidebar({
  userName = '用户',
  userAvatar,
  isAdmin = false,
  collapsed = false,
  onToggle,
  onSettingsClick,
  onAdminClick,
  onLogout,
  className,
}: SidebarProps) {
  const location = useLocation()
  // 默认展开包含当前路由的父级菜单
  const [expandedItems, setExpandedItems] = useState<Set<String>>(() => {
    const initial = new Set<String>()
    for (const item of navItems) {
      if (item.children?.some((c) => location.pathname.startsWith(c.to))) {
        initial.add(item.to)
      }
    }
    return initial
  })

  const toggleExpand = (key: string) => {
    setExpandedItems((prev) => {
      const next = new Set(prev)
      if (next.has(key)) next.delete(key)
      else next.add(key)
      return next
    })
  }

  const [flyoutOpen, setFlyoutOpen] = useState<string | null>(null)
  const showFlyoutRef = useRef<ReturnType<typeof setTimeout>>(undefined)
  const hideFlyoutRef = useRef<ReturnType<typeof setTimeout>>(undefined)

  const handleFlyoutEnter = (key: string) => {
    if (hideFlyoutRef.current) clearTimeout(hideFlyoutRef.current)
    showFlyoutRef.current = setTimeout(() => setFlyoutOpen(key), 200)
  }

  const handleFlyoutLeave = () => {
    if (showFlyoutRef.current) clearTimeout(showFlyoutRef.current)
    hideFlyoutRef.current = setTimeout(() => setFlyoutOpen(null), 200)
  }

  // 折叠态：仅图标竖栏（60px 宽）
  if (collapsed) {
    return (
      <aside
        className={cn(
          'w-[60px] h-full bg-[var(--color-surface-1)]',
          'flex flex-col items-center border-r border-[var(--color-border-subtle)]',
          'flex-shrink-0 relative z-20 py-3',
          className,
        )}
      >
        {/* Logo + toggle */}
        <div className="flex items-center justify-between w-full px-2 mb-4">
          <span className="text-2xl">🌈</span>
          {onToggle && (
            <button
              onClick={onToggle}
              className="w-8 h-8 flex items-center justify-center rounded-lg text-[var(--color-text-tertiary)] hover:text-[var(--color-text-primary)] hover:bg-[var(--color-surface-2)] transition-colors"
              title="展开侧边栏"
            >
              <Icon name="menu" variant="outlined" size="sm" />
            </button>
          )}
        </div>

        {/* Nav icons */}
        <nav className="flex-1 flex flex-col items-center gap-1 py-2 overflow-y-auto custom-scrollbar w-full">
          {navItems.map((item) => {
            const hasChildren = item.children && item.children.length > 0
            const isActive = hasChildren
              ? item.children!.some((c) => location.pathname === c.to || location.pathname.startsWith(c.to + '/'))
              : location.pathname === item.to

            if (hasChildren) {
              return (
                <div
                  key={item.to}
                  className="relative"
                  onMouseEnter={() => handleFlyoutEnter(item.to)}
                  onMouseLeave={handleFlyoutLeave}
                >
                  <button
                    className={cn(
                      'w-10 h-10 flex items-center justify-center rounded-lg transition-colors',
                      isActive
                        ? 'bg-[image:var(--gradient-brand-soft)] text-[color:var(--color-brand-500)]'
                        : 'text-[var(--color-text-tertiary)] hover:bg-[var(--color-surface-2)] hover:text-[var(--color-text-primary)]',
                    )}
                    title={item.label}
                  >
                    <Icon name={item.icon} size="base" />
                  </button>
                  {/* Flyout submenu */}
                  {flyoutOpen === item.to && (
                    <div
                      className="absolute left-full top-0 ml-2 min-w-[168px] bg-[var(--color-surface-0)] dark:bg-[var(--color-surface-1)] border border-[var(--color-border-subtle)] rounded-xl shadow-menu py-1.5 z-50"
                      onMouseEnter={() => { if (hideFlyoutRef.current) clearTimeout(hideFlyoutRef.current) }}
                      onMouseLeave={handleFlyoutLeave}
                    >
                      <div className="px-3 py-1.5 text-xs font-medium text-[var(--color-text-tertiary)] border-b border-[var(--color-border-subtle)] mb-1 mx-1">
                        {item.label}
                      </div>
                      {item.children!.map((child) => (
                        <NavLink
                          key={child.to}
                          to={child.to}
                          end
                          onClick={() => setFlyoutOpen(null)}
                          className={({ isActive: active }) =>
                            cn(
                              'block px-3 py-1.5 mx-1 rounded-lg text-xs transition-colors',
                              active
                                ? 'text-[color:var(--color-brand-600)] dark:text-[color:var(--color-brand-400)] font-medium bg-[color:var(--color-brand-50)]/50 dark:bg-[color:var(--color-brand-900)]/20'
                                : 'text-[var(--color-text-tertiary)] hover:text-[var(--color-text-secondary)] hover:bg-[var(--color-surface-2)]',
                            )
                          }
                        >
                          {child.label}
                        </NavLink>
                      ))}
                    </div>
                  )}
                </div>
              )
            }

            return (
              <Tooltip key={item.to} content={item.label} position="right">
                <NavLink
                  to={item.to}
                  end={item.to === '/'}
                  className={({ isActive: active }) =>
                    cn(
                      'w-10 h-10 flex items-center justify-center rounded-lg transition-colors',
                      active
                        ? 'bg-[image:var(--gradient-brand-soft)] text-[color:var(--color-brand-500)]'
                        : 'text-[var(--color-text-tertiary)] hover:bg-[var(--color-surface-2)] hover:text-[var(--color-text-primary)]',
                    )
                  }
                >
                  <Icon name={item.icon} size="base" />
                </NavLink>
              </Tooltip>
            )
          })}
        </nav>

        {/* User avatar (compact) */}
        <UserMenu
          name={userName}
          avatarUrl={userAvatar}
          isAdmin={isAdmin}
          onSettingsClick={onSettingsClick}
          onAdminClick={onAdminClick}
          onLogoutClick={onLogout}
          collapsed
        />
      </aside>
    )
  }

  return (
    <aside
      className={cn(
        'w-[240px] h-full bg-[var(--color-surface-1)]',
        'flex flex-col border-r border-[var(--color-border-subtle)]',
        'flex-shrink-0 relative z-20',
        className,
      )}
    >
      {/* Logo */}
      <div className="px-4 pt-4 pb-2 flex items-center justify-between">
        <div className="flex items-center space-x-2">
          <span className="text-2xl">🌈</span>
          <span className="font-bold text-lg tracking-tight text-gradient-brand">彩虹桥</span>
        </div>
        {onToggle && (
          <button
            onClick={onToggle}
            className="p-1 text-[var(--color-text-tertiary)] hover:text-[var(--color-text-primary)] hover:bg-[var(--color-surface-2)] rounded-md transition-colors"
            title="收起侧边栏"
          >
            <Icon name="menu_open" variant="outlined" size="lg" />
          </button>
        )}
      </div>

      {/* Navigation */}
      <nav className="flex-1 px-3 py-2 overflow-y-auto custom-scrollbar">
        {navItems.map((item) => (
          <SidebarNavItem
            key={item.to}
            item={item}
            expandedItems={expandedItems}
            onToggleExpand={toggleExpand}
          />
        ))}
      </nav>

      {/* User Menu */}
      <UserMenu
        name={userName}
        avatarUrl={userAvatar}
        isAdmin={isAdmin}
        onSettingsClick={onSettingsClick}
        onAdminClick={onAdminClick}
        onLogoutClick={onLogout}
      />
    </aside>
  )
}

// ── 导航项组件 ──

function SidebarNavItem({
  item,
  expandedItems,
  onToggleExpand,
}: {
  item: NavItem
  expandedItems: Set<String>
  onToggleExpand: (key: string) => void
}) {
  const location = useLocation()
  const hasChildren = item.children && item.children.length > 0
  const isExpanded = expandedItems.has(item.to)

  // 判断父级是否激活（任一子路由匹配）
  const isParentActive = hasChildren
    ? item.children!.some((c) => location.pathname === c.to || location.pathname.startsWith(c.to + '/'))
    : false

  return (
    <div className="mb-0.5">
      {hasChildren ? (
        /* 有子菜单：点击展开/折叠，不导航 */
        <button
          onClick={() => onToggleExpand(item.to)}
          className={cn(
            'relative w-full flex items-center gap-3 px-3 py-2 rounded-lg text-sm font-medium transition-colors',
            'focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-[color:var(--color-brand-500)]/55',
            isParentActive
              ? 'bg-[image:var(--gradient-brand-soft)] text-[color:var(--color-brand-700)] dark:text-[color:var(--color-brand-200)]'
              : 'text-[var(--color-text-secondary)] hover:bg-[var(--color-surface-2)] hover:text-[var(--color-text-primary)]',
          )}
        >
          {/* 左侧激活指示线 */}
          {isParentActive && (
            <span className="absolute left-0 top-2 bottom-2 w-[3px] rounded-full bg-[image:var(--gradient-brand)]" />
          )}
          <Icon name={item.icon} size="base" />
          <span className="flex-1 text-left">{item.label}</span>
          <Icon
            name={isExpanded ? 'expand_less' : 'expand_more'}
            size="sm"
            className="text-[var(--color-text-tertiary)] flex-shrink-0"
          />
        </button>
      ) : (
        /* 无子菜单：直接导航 */
        <NavLink
          to={item.to}
          end={item.to === '/'}
          className={({ isActive }) =>
            cn(
              'relative flex items-center gap-3 px-3 py-2 rounded-lg text-sm font-medium transition-colors',
              isActive
                ? 'bg-[image:var(--gradient-brand-soft)] text-[color:var(--color-brand-700)] dark:text-[color:var(--color-brand-200)]'
                : 'text-[var(--color-text-secondary)] hover:bg-[var(--color-surface-2)] hover:text-[var(--color-text-primary)]',
            )
          }
        >
          {({ isActive }) => (
            <>
              {isActive && (
                <span className="absolute left-0 top-2 bottom-2 w-[3px] rounded-full bg-[image:var(--gradient-brand)]" />
              )}
              <Icon name={item.icon} size="base" />
              <span>{item.label}</span>
            </>
          )}
        </NavLink>
      )}

      {/* 子菜单区域（展开/折叠动画） */}
      {hasChildren && (
        <div
          className={cn(
            'grid transition-all duration-200 ease-out',
            isExpanded ? 'grid-rows-[1fr] opacity-100' : 'grid-rows-[0fr] opacity-0 pointer-events-none',
          )}
        >
          <div className={cn(isExpanded ? 'overflow-visible' : 'overflow-hidden')}>
            <div className="ml-9 mt-0.5 space-y-0.5 pb-0.5">
              {item.children!.map((child) => (
                <NavLink
                  key={child.to}
                  to={child.to}
                  end
                  className={({ isActive }) =>
                    cn(
                      'block px-3 py-1.5 rounded-lg text-xs transition-colors',
                      isActive
                        ? 'text-[color:var(--color-brand-600)] dark:text-[color:var(--color-brand-400)] font-medium bg-[color:var(--color-brand-50)]/50 dark:bg-[color:var(--color-brand-900)]/20'
                        : 'text-[var(--color-text-tertiary)] hover:text-[var(--color-text-secondary)] hover:bg-[var(--color-surface-2)]',
                    )
                  }
                >
                  {child.label}
                </NavLink>
              ))}
            </div>
          </div>
        </div>
      )}
    </div>
  )
}
