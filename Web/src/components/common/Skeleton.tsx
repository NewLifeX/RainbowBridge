import { cn } from '@/lib/utils'

// ── Props ──

interface SkeletonProps {
  /** 骨架屏变体 */
  variant?: 'text' | 'card' | 'table' | 'chart'
  /** 行数（仅 text/table 有效） */
  rows?: number
  /** 列数（仅 table 有效） */
  columns?: number
  /** 额外 class */
  className?: string
}

const shimmerClass = 'bg-gradient-to-r from-[var(--color-surface-2)] via-[var(--color-surface-3)] to-[var(--color-surface-2)] bg-[length:400%_100%] animate-shimmer rounded-lg'

/** 骨架屏组件 —— shimmer 光泽动画加载占位 */
export function Skeleton({ variant = 'text', rows = 3, columns = 4, className }: SkeletonProps) {
  // ── 文字骨架（默认） ──
  if (variant === 'text') {
    return (
      <div className={cn('space-y-3', className)}>
        {Array.from({ length: rows }).map((_, i) => (
          <div
            key={i}
            className={cn(shimmerClass, 'h-4', i === rows - 1 ? 'w-3/4' : 'w-full')}
          />
        ))}
      </div>
    )
  }

  // ── 卡片骨架 ──
  if (variant === 'card') {
    return (
      <div className={cn('grid grid-cols-2 md:grid-cols-4 gap-4', className)}>
        {Array.from({ length: 4 }).map((_, i) => (
          <div key={i} className="glass-panel p-5 space-y-3">
            <div className={cn(shimmerClass, 'h-3 w-16')} />
            <div className={cn(shimmerClass, 'h-8 w-20')} />
            <div className={cn(shimmerClass, 'h-3 w-24')} />
          </div>
        ))}
      </div>
    )
  }

  // ── 表格骨架 ──
  if (variant === 'table') {
    return (
      <div className={cn('space-y-2', className)}>
        {/* 表头 */}
        <div className="flex gap-4 pb-2">
          {Array.from({ length: columns }).map((_, i) => (
            <div key={i} className={cn(shimmerClass, 'h-4', i === 0 ? 'w-32' : i === 1 ? 'w-48' : 'flex-1')} />
          ))}
        </div>
        {/* 数据行 */}
        {Array.from({ length: rows }).map((_, r) => (
          <div key={r} className="flex gap-4 py-3 border-b border-[var(--color-border-subtle)]">
            {Array.from({ length: columns }).map((_, c) => (
              <div
                key={c}
                className={cn(
                  shimmerClass, 'h-3',
                  c === 0 ? 'w-32' : c === 1 ? 'w-48' : 'flex-1',
                )}
              />
            ))}
          </div>
        ))}
      </div>
    )
  }

  // ── 图表骨架 ──
  if (variant === 'chart') {
    return (
      <div className={cn('glass-panel p-5', className)}>
        <div className={cn(shimmerClass, 'h-4 w-32 mb-4')} />
        <div className="flex items-end gap-2 h-48">
          {Array.from({ length: 8 }).map((_, i) => (
            <div
              key={i}
              className={cn(shimmerClass, 'flex-1')}
              style={{ height: `${30 + Math.random() * 70}%` }}
            />
          ))}
        </div>
      </div>
    )
  }

  return null
}
