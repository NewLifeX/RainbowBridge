import { type ReactNode, useEffect, useState, useRef } from 'react'
import { createPortal } from 'react-dom'
import { cn } from '@/lib/utils'
import { Icon } from './Icon'

interface DrawerProps {
  open: boolean
  onClose: () => void
  children: ReactNode
  /** 抽屉标题（渲染为顶部标题栏） */
  title?: string
  className?: string
  maxWidth?: string
}

const EXIT_ANIMATION_MS = 200

export function Drawer({
  open,
  onClose,
  children,
  title,
  className,
  maxWidth = 'max-w-lg',
}: DrawerProps) {
  const [visible, setVisible] = useState(false)
  const [leaving, setLeaving] = useState(false)
  const prevOpen = useRef(open)

  useEffect(() => {
    if (open && !prevOpen.current) {
      setLeaving(false)
      setVisible(true)
    } else if (!open && prevOpen.current) {
      setLeaving(true)
      const timer = setTimeout(() => {
        setVisible(false)
        setLeaving(false)
      }, EXIT_ANIMATION_MS)
      prevOpen.current = open
      return () => clearTimeout(timer)
    }
    prevOpen.current = open
  }, [open])

  useEffect(() => {
    if (!visible) return
    const handler = (e: KeyboardEvent) => {
      if (e.key === 'Escape') onClose()
    }
    document.addEventListener('keydown', handler)
    return () => document.removeEventListener('keydown', handler)
  }, [visible, onClose])

  useEffect(() => {
    if (visible && !leaving) {
      document.body.style.overflow = 'hidden'
    } else {
      document.body.style.overflow = ''
    }
    return () => { document.body.style.overflow = '' }
  }, [visible, leaving])

  if (!visible) return null

  return createPortal(
    <div className="fixed inset-0 z-50 flex justify-end">
      {/* 遮罩层 */}
      <div
        className={cn(
          'absolute inset-0 bg-slate-950/45 backdrop-blur-md transition-opacity duration-200',
          leaving ? 'opacity-0' : 'animate-fade-in',
        )}
        onClick={onClose}
      />
      {/* 抽屉面板 */}
      <div
        role="dialog"
        aria-modal="true"
        className={cn(
          'relative bg-[var(--color-surface-0)] h-full w-full rounded-l-2xl',
          'border-l border-[var(--color-border-subtle)]',
          'flex flex-col overflow-hidden transition-all duration-200',
          'shadow-[-8px_0_32px_-8px_rgba(0,0,0,0.12)]',
          leaving ? 'translate-x-full' : 'animate-slide-in-right',
          'max-md:rounded-none max-md:w-full',
          maxWidth,
          className,
        )}
      >
        {/* 标题栏 */}
        {title && (
          <div className="flex items-center justify-between px-6 py-4 border-b border-[var(--color-border-subtle)] shrink-0">
            <h2 className="text-sm font-semibold text-[var(--color-text-primary)]">{title}</h2>
            <button
              onClick={onClose}
              className="w-7 h-7 flex items-center justify-center text-[var(--color-text-tertiary)] hover:text-[var(--color-text-primary)] transition-colors rounded-full bg-[var(--color-surface-2)] hover:bg-[var(--color-surface-3)] focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-[color:var(--color-brand-500)]/55"
              aria-label="关闭"
            >
              <Icon name="close" size="sm" />
            </button>
          </div>
        )}
        {/* 内容区 */}
        <div className="flex-1 overflow-y-auto overscroll-contain">
          {children}
        </div>
      </div>
    </div>,
    document.body,
  )
}
