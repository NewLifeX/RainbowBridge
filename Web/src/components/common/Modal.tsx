import { type ReactNode, useEffect, useState, useRef } from 'react'
import { createPortal } from 'react-dom'
import { cn } from '@/lib/utils'
import { Icon } from './Icon'

interface ModalProps {
  open: boolean
  onClose: () => void
  children: ReactNode
  /** 弹窗标题（渲染为顶部标题栏） */
  title?: string
  className?: string
  maxWidth?: string
  'data-testid'?: string
}

const EXIT_ANIMATION_MS = 200

export function Modal({
  open,
  onClose,
  children,
  title,
  className,
  maxWidth = 'max-w-4xl',
  'data-testid': testId,
}: ModalProps) {
  const [visible, setVisible] = useState(false)
  const [leaving, setLeaving] = useState(false)
  const prevOpen = useRef(open)

  useEffect(() => {
    if (open && !prevOpen.current) {
      // 打开：立即显示，无 leaving
      setLeaving(false)
      setVisible(true)
    } else if (!open && prevOpen.current) {
      // 关闭：触发出场动画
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
    return () => {
      document.body.style.overflow = ''
    }
  }, [visible, leaving])

  if (!visible) return null

  return createPortal(
    <div className="fixed inset-0 z-50 flex items-center justify-center p-4 max-md:p-0">
      <div
        className={cn(
          'absolute inset-0 bg-slate-950/45 backdrop-blur-md transition-opacity duration-200',
          leaving ? 'opacity-0' : 'animate-fade-in',
        )}
        onClick={onClose}
      />
      <div
        role="dialog"
        aria-modal="true"
        data-testid={testId}
        className={cn(
          'relative bg-[var(--color-surface-0)] w-full rounded-2xl shadow-modal',
          'border border-[var(--color-border-subtle)]',
          'flex overflow-hidden transition-all duration-200',
          leaving ? 'opacity-0 scale-95' : 'animate-scale-in',
          'max-md:rounded-none max-md:h-full max-md:max-w-none max-md:flex-col',
          maxWidth,
          className,
        )}
      >
        {title && (
          <div className="flex items-center justify-between px-6 py-4 border-b border-[var(--color-border-subtle)] shrink-0">
            <h2 className="text-sm font-semibold text-[var(--color-text-primary)]">{title}</h2>
            <button
              onClick={onClose}
              className="w-7 h-7 flex items-center justify-center text-[var(--color-text-tertiary)] hover:text-[var(--color-text-primary)] transition-colors rounded-full bg-[var(--color-surface-2)] hover:bg-[var(--color-surface-3)] focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-[color:var(--color-brand-500)]/55"
            >
              <Icon name="close" size="sm" />
            </button>
          </div>
        )}
        {!title && (
          <button
            onClick={onClose}
            className="absolute top-4 right-4 z-20 w-7 h-7 flex items-center justify-center text-[var(--color-text-tertiary)] hover:text-[var(--color-text-primary)] transition-colors rounded-full bg-[var(--color-surface-2)] hover:bg-[var(--color-surface-3)] focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-[color:var(--color-brand-500)]/55 max-md:hidden"
          >
            <Icon name="close" size="sm" />
          </button>
        )}
        {children}
      </div>
    </div>,
    document.body,
  )
}
