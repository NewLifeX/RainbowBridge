import { type ReactNode } from 'react'
import { cn } from '@/lib/utils'
import { Icon } from '@/components/common/Icon'

interface DataCardProps {
  /** 卡片标题 */
  title?: string
  /** 标题图标名（Material Icons） */
  icon?: string
  /** 右侧操作区 */
  actions?: ReactNode
  /** 变体 */
  variant?: 'default' | 'stat' | 'highlight'
  children?: ReactNode
  className?: string
}

/** 通用数据卡片 —— 玻璃拟态面板封装 */
export function DataCard({
  title,
  icon,
  actions,
  variant = 'default',
  children,
  className,
}: DataCardProps) {
  return (
    <div
      className={cn(
        'rounded-2xl bg-[var(--color-surface-0)] shadow-[var(--shadow-soft)] border border-[var(--color-border-subtle)] p-5',
        variant === 'highlight' && 'border-l-[3px] border-l-primary',
        className,
      )}
    >
      {(title || actions) && (
        <div className="flex items-center justify-between mb-4">
          <div className="flex items-center gap-2">
            {icon && (
              <span className="p-1.5 rounded-lg bg-[color:var(--color-brand-50)] text-[color:var(--color-brand-500)]">
                <Icon name={icon} size="base" />
              </span>
            )}
            {title && (
              <h3 className="text-sm font-semibold text-[var(--color-text-primary)]">{title}</h3>
            )}
          </div>
          {actions && <div className="flex items-center gap-2">{actions}</div>}
        </div>
      )}
      {children}
    </div>
  )
}

// ── StatCard 统计卡片变体 ──

interface StatCardProps {
  icon: string
  label: string
  value: string | number
  subtext?: string
  className?: string
}

export function StatCard({ icon, label, value, subtext, className }: StatCardProps) {
  return (
    <div
      className={cn(
        'rounded-2xl bg-[var(--color-surface-0)] shadow-[var(--shadow-soft)] border border-[var(--color-border-subtle)] p-5 flex flex-col gap-1',
        className,
      )}
    >
      <div className="flex items-center gap-2 mb-1">
        <span className="p-1.5 rounded-lg bg-[color:var(--color-brand-50)] text-[color:var(--color-brand-500)]">
          <Icon name={icon} size="base" />
        </span>
        <span className="text-xs text-[var(--color-text-secondary)]">{label}</span>
      </div>
      <span className="text-2xl font-bold text-[var(--color-text-primary)]">{value}</span>
      {subtext && <span className="text-xs text-[var(--color-text-muted)]">{subtext}</span>}
    </div>
  )
}
