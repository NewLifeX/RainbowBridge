import type { ReactNode } from 'react'
import { cn } from '@/lib/utils'
import { Icon } from '@/components/common/Icon'

// ── 内置预设 ──

const PRESETS = {
  empty: {
    icon: 'inbox',
    title: '暂无数据',
    description: '当前没有可显示的内容',
  },
  search: {
    icon: 'search_off',
    title: '未找到结果',
    description: '尝试调整搜索条件',
  },
  error: {
    icon: 'error_outline',
    title: '加载失败',
    description: '请检查网络连接后重试',
  },
  offline: {
    icon: 'cloud_off',
    title: '环境未就绪',
    description: '此功能需要在 Debian 环境运行',
  },
  'no-data': {
    icon: 'database_off',
    title: '暂无数据',
    description: '当前没有可显示的内容',
  },
} as const

type PresetKey = keyof typeof PRESETS

// ── Props ──

interface EmptyStateProps {
  /** 预设样式键名，提供 icon/title/description 默认值 */
  preset?: PresetKey
  /** 自定义图标名（覆盖预设） */
  icon?: string
  /** 自定义标题（覆盖预设） */
  title?: string
  /** 自定义描述（覆盖预设） */
  description?: string
  /** 可选的操作按钮 */
  action?: ReactNode
  /** 额外 class */
  className?: string
}

/** 空状态 / 错误状态 / 离线状态占位组件 */
export function EmptyState({
  preset = 'empty',
  icon,
  title,
  description,
  action,
  className,
}: EmptyStateProps) {
  const presetData = PRESETS[preset]
  const resolvedIcon = icon ?? presetData.icon
  const resolvedTitle = title ?? presetData.title
  const resolvedDescription = description ?? presetData.description

  return (
    <div
      className={cn(
        'flex flex-col items-center justify-center py-16 px-6',
        'animate-fade-in',
        className,
      )}
    >
      <div className="w-16 h-16 rounded-2xl bg-[var(--color-surface-2)] flex items-center justify-center mb-4">
        <Icon
          name={resolvedIcon}
          size="xl"
          className="text-[var(--color-text-tertiary)]"
        />
      </div>
      <h3 className="text-base font-semibold text-[var(--color-text-primary)] mb-1">
        {resolvedTitle}
      </h3>
      <p className="text-sm text-[var(--color-text-tertiary)] mb-6 max-w-xs text-center">
        {resolvedDescription}
      </p>
      {action}
    </div>
  )
}
