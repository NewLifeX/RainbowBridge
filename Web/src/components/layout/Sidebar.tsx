import { NavLink } from 'react-router-dom'
import { cn } from '@/lib/utils'
import { Icon } from '@/components/common/Icon'
import { UserMenu } from './UserMenu'

interface NavItem {
  to: string
  label: string
  icon: string
  children?: { to: string; label: string }[]
}

const navItems: NavItem[] = [
  { to: '/', label: '仪表盘', icon: 'dashboard' },
  {
    to: '/devices',
    label: '终端管理',
    icon: 'devices',
    children: [
      { to: '/devices', label: '设备列表' },
    ],
  },
  {
    to: '/wan',
    label: '网络接入',
    icon: 'lan',
    children: [
      { to: '/wan', label: '多WAN' },
      { to: '/wan/pppoe', label: 'PPPoE' },
      { to: '/wan/dhcp', label: 'DHCP' },
    ],
  },
  {
    to: '/firewall',
    label: '安全策略',
    icon: 'shield',
    children: [
      { to: '/firewall', label: '防火墙' },
      { to: '/firewall/dns', label: 'DNS 管控' },
    ],
  },
  { to: '/members', label: '用户管理', icon: 'group' },
  { to: '/stats', label: '数据统计', icon: 'bar_chart' },
  { to: '/settings', label: '系统设置', icon: 'settings' },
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
  if (collapsed) return null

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
          <SidebarNavItem key={item.to} item={item} />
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

function SidebarNavItem({ item }: { item: NavItem }) {
  const hasChildren = item.children && item.children.length > 0

  return (
    <div className="mb-0.5">
      <NavLink
        to={item.to}
        end={item.to === '/'}
        className={({ isActive }) =>
          cn(
            'flex items-center gap-3 px-3 py-2 rounded-lg text-sm font-medium transition-colors',
            isActive
              ? 'bg-[color:var(--color-brand-50)] dark:bg-[color:var(--color-brand-900)]/30 text-[color:var(--color-brand-700)] dark:text-[color:var(--color-brand-300)]'
              : 'text-[var(--color-text-secondary)] hover:bg-[var(--color-surface-2)] hover:text-[var(--color-text-primary)]',
          )
        }
      >
        <Icon name={item.icon} size="base" />
        <span>{item.label}</span>
      </NavLink>

      {hasChildren && (
        <div className="ml-9 mt-0.5 space-y-0.5">
          {item.children!.map((child) => (
            <NavLink
              key={child.to}
              to={child.to}
              end
              className={({ isActive }) =>
                cn(
                  'block px-3 py-1.5 rounded-lg text-xs transition-colors',
                  isActive
                    ? 'text-[color:var(--color-brand-600)] dark:text-[color:var(--color-brand-400)] font-medium'
                    : 'text-[var(--color-text-tertiary)] hover:text-[var(--color-text-secondary)]',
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
