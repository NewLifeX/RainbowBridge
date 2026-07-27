import { useState, useEffect } from 'react'

/**
 * 防抖 Hook：值变化后延迟 delay 毫秒才更新，用于减少搜索 API 调用频率。
 * @param value 原始值
 * @param delay 防抖延迟（毫秒），默认 400
 * @returns 防抖后的值
 */
export function useDebounce<T>(value: T, delay = 400): T {
  const [debounced, setDebounced] = useState(value)

  useEffect(() => {
    const timer = setTimeout(() => setDebounced(value), delay)
    return () => clearTimeout(timer)
  }, [value, delay])

  return debounced
}
