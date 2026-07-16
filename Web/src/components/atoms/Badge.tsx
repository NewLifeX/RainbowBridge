import { type ReactNode } from 'react'
import { cn } from '@/lib/utils'

export type BadgeVariant = 'default' | 'primary' | 'success' | 'warning' | 'danger' | 'info'

interface BadgeProps {
  children: ReactNode
  variant?: BadgeVariant
  className?: string
}

const variantStyles: Record<BadgeVariant, string> = {
  default: 'bg-[var(--color-surface-2)] text-[var(--color-text-secondary)] border border-[var(--color-border-subtle)]',
  primary: 'bg-[color:var(--color-brand-50)] dark:bg-[color:var(--color-brand-900)]/40 text-[color:var(--color-brand-700)] dark:text-[color:var(--color-brand-200)] border border-[color:var(--color-brand-100)]/60 dark:border-[color:var(--color-brand-700)]/40',
  success: 'bg-[var(--color-success-soft)] text-[var(--color-success)] border border-[var(--color-success)]/20',
  warning: 'bg-[var(--color-warning-soft)] text-[var(--color-warning)] border border-[var(--color-warning)]/20',
  danger: 'bg-[var(--color-danger-soft)] text-[var(--color-danger)] border border-[var(--color-danger)]/20',
  info: 'bg-[var(--color-info-soft)] text-[var(--color-info)] border border-[var(--color-info)]/20',
}

export function Badge({ children, variant = 'default', className }: BadgeProps) {
  return (
    <span
      className={cn(
        'inline-flex items-center text-[10px] font-medium px-1.5 py-0.5 rounded',
        variantStyles[variant],
        className,
      )}
    >
      {children}
    </span>
  )
}
