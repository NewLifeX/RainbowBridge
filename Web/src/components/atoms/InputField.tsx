import { type InputHTMLAttributes } from 'react'
import { cn } from '@/lib/utils'

interface InputFieldProps extends Omit<InputHTMLAttributes<HTMLInputElement>, 'onChange'> {
  label: string
  value: string
  onChange: (value: string) => void
  /** 可选帮助提示，显示在输入框下方 */
  hint?: string
}

/** 带标签的标准输入框，对齐星语UI规范 */
export function InputField({
  label,
  value,
  onChange,
  hint,
  className,
  id,
  ...inputProps
}: InputFieldProps) {
  return (
    <div>
      <label
        htmlFor={id}
        className="block text-xs text-[var(--color-text-secondary)] mb-1"
      >
        {label}
      </label>
      <input
        id={id}
        value={value}
        onChange={(e) => onChange(e.target.value)}
        className={cn(
          'w-full px-3 py-2 text-sm rounded-lg',
          'border border-[var(--color-border-default)]',
          'bg-[var(--color-surface-0)]',
          'text-[var(--color-text-primary)]',
          'placeholder:text-[var(--color-text-tertiary)]',
          'focus:outline-none focus:ring-2 focus:ring-[color:var(--color-brand-500)]/40',
          'transition-[box-shadow,border-color] duration-200',
          className,
        )}
        {...inputProps}
      />
      {hint && (
        <p className="mt-1 text-xs text-[var(--color-text-tertiary)]">{hint}</p>
      )}
    </div>
  )
}
