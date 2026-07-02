import { type TextareaHTMLAttributes, useCallback, useEffect, useRef } from 'react'
import { cn } from '@/lib/utils'

interface TextareaProps extends Omit<TextareaHTMLAttributes<HTMLTextAreaElement>, 'onChange'> {
  value: string
  onChange: (value: string) => void
  /** 内容增长时自动扩展高度（默认 true） */
  autoResize?: boolean
  /** 最小行数 */
  minRows?: number
  /** 最大行数（超出后显示滚动条） */
  maxRows?: number
  className?: string
}

/** 多行文本输入 —— 无样式基础层，边框/背景由外层容器提供 */
export function Textarea({
  value,
  onChange,
  autoResize = true,
  minRows = 1,
  maxRows = 8,
  className,
  ...props
}: TextareaProps) {
  const ref = useRef<HTMLTextAreaElement>(null)

  const adjustHeight = useCallback(() => {
    const el = ref.current
    if (!el || !autoResize) return

    el.style.height = 'auto'
    const lineHeight = parseInt(getComputedStyle(el).lineHeight) || 24
    const minHeight = lineHeight * minRows
    const maxHeight = lineHeight * maxRows
    const scrollHeight = el.scrollHeight

    el.style.height = `${Math.min(Math.max(scrollHeight, minHeight), maxHeight)}px`
    el.style.overflowY = scrollHeight > maxHeight ? 'auto' : 'hidden'
  }, [autoResize, minRows, maxRows])

  useEffect(() => {
    adjustHeight()
  }, [value, adjustHeight])

  return (
    <textarea
      ref={ref}
      value={value}
      onChange={(e) => onChange(e.target.value)}
      rows={minRows}
      className={cn(
        'w-full bg-transparent border-none',
        'text-[var(--color-text-primary)]',
        'placeholder:text-[var(--color-text-tertiary)]',
        'focus:ring-0 focus:outline-none',
        'resize-none text-sm leading-relaxed',
        className,
      )}
      {...props}
    />
  )
}
