import { type ReactNode } from 'react'
import { cn } from '@/lib/utils'
import { Icon } from '@/components/common/Icon'

export interface RadioOption<T extends string = string> {
  value: T
  label: string
  /** 自定义卡片内容（如主题预览渲染） */
  render?: () => ReactNode
}

interface RadioGroupProps<T extends string = string> {
  name: string
  value: T
  onChange: (value: T) => void
  options: RadioOption<T>[]
  /** 控制网格列数，如 "grid-cols-3" */
  className?: string
  optionClassName?: string
}

/** 卡片式单选组 —— border-2 激活态品牌色边框 + 右下角 check_circle 图标 */
export function RadioGroup<T extends string = string>({
  name,
  value,
  onChange,
  options,
  className,
  optionClassName,
}: RadioGroupProps<T>) {
  return (
    <div className={cn('grid gap-3', className)} role="radiogroup" aria-label={name}>
      {options.map((opt) => {
        const active = opt.value === value
        return (
          <button
            key={opt.value}
            role="radio"
            aria-checked={active}
            onClick={() => onChange(opt.value)}
            className={cn(
              'relative h-24 rounded-xl border-2 overflow-hidden transition-all cursor-pointer text-left',
              'focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-[color:var(--color-brand-500)]/55 focus-visible:ring-offset-1',
              active
                ? 'border-primary'
                : 'border-transparent bg-[var(--color-surface-2)] hover:shadow-md',
              optionClassName,
            )}
          >
            {opt.render?.()}
            {active && (
              <div className="absolute right-2 bottom-2 text-primary">
                <Icon name="check_circle" variant="filled" size="xl" />
              </div>
            )}
          </button>
        )
      })}
      {/* 标签文字在卡片下方 */}
      <div className="contents">
        {options.map((opt) => (
          <span
            key={`label-${opt.value}`}
            className={cn(
              'text-xs text-center font-medium -mt-1',
              opt.value === value
                ? 'text-primary'
                : 'text-[var(--color-text-secondary)]',
            )}
          >
            {opt.label}
          </span>
        ))}
      </div>
    </div>
  )
}
