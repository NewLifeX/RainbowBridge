import { useRef, useState, useEffect } from 'react'
import { cn } from '@/lib/utils'
import { Avatar } from '@/components/common/Avatar'
import { Icon } from '@/components/common/Icon'

interface UserMenuProps {
  name: string
  avatarUrl?: string
  isAdmin?: boolean
  collapsed?: boolean
  onSettingsClick?: () => void
  onAdminClick?: () => void
  onLogoutClick?: () => void
  className?: string
}

export function UserMenu({ name, avatarUrl, isAdmin, collapsed = false, onSettingsClick, onAdminClick, onLogoutClick, className }: UserMenuProps) {
  const letter = name ? name.charAt(0).toUpperCase() : 'U'
  const [open, setOpen] = useState(false)
  const containerRef = useRef<HTMLDivElement>(null)

  useEffect(() => {
    if (!open) return
    const handleClick = (e: MouseEvent) => {
      if (containerRef.current && !containerRef.current.contains(e.target as Node)) {
        setOpen(false)
      }
    }
    document.addEventListener('mousedown', handleClick)
    return () => document.removeEventListener('mousedown', handleClick)
  }, [open])

  const handleMenuItem = (action?: () => void) => {
    setOpen(false)
    action?.()
  }

  return (
    <div ref={containerRef} className={cn('p-3 border-t border-[var(--color-border-subtle)] relative', className)}>
      {open && (
        <div className="absolute bottom-full left-3 right-3 mb-1 bg-[var(--color-surface-0)] border border-[var(--color-border-subtle)] rounded-xl shadow-menu py-1 z-50">
          <button
            onClick={() => handleMenuItem(onSettingsClick)}
            className="w-full flex items-center gap-2.5 px-3 py-2 text-sm text-[var(--color-text-primary)] hover:bg-[var(--color-surface-2)] rounded-lg"
          >
            <Icon name="settings" size="base" className="text-[var(--color-text-tertiary)]" />
            系统设置
          </button>
          {isAdmin && (
            <button
              onClick={() => handleMenuItem(onAdminClick)}
              className="w-full flex items-center gap-2.5 px-3 py-2 text-sm text-[var(--color-text-primary)] hover:bg-[var(--color-surface-2)] rounded-lg"
            >
              <Icon name="admin_panel_settings" size="base" className="text-[var(--color-text-tertiary)]" />
              后台管理
            </button>
          )}
          <div className="my-1 mx-2 border-t border-[var(--color-border-subtle)]" />
          <button
            onClick={() => handleMenuItem(onLogoutClick)}
            className="w-full flex items-center gap-2.5 px-3 py-2 text-sm text-red-500 hover:bg-red-50 dark:hover:bg-red-900/20 rounded-lg"
          >
            <Icon name="logout" size="base" className="text-red-400" />
            退出登录
          </button>
        </div>
      )}

      <button
        onClick={() => setOpen((v) => !v)}
        className={collapsed
          ? 'w-10 h-10 flex items-center justify-center rounded-lg hover:bg-[var(--color-surface-2)] transition-colors focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-primary/50'
          : 'w-full flex items-center space-x-3 px-2 py-2 rounded-lg hover:bg-[var(--color-surface-2)] text-sm text-[var(--color-text-secondary)] focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-primary/50'
        }
        title={name}
      >
        <Avatar type="user" src={avatarUrl} letter={letter} size="sm" />
        {!collapsed && (
          <>
            <span className="font-medium truncate flex-1 text-left">{name}</span>
            <Icon name="more_horiz" size="base" className="text-[var(--color-text-tertiary)] flex-shrink-0" />
          </>
        )}
      </button>
    </div>
  )
}
