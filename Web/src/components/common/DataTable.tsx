import { useState, useMemo, type ReactNode } from 'react'
import { cn } from '@/lib/utils'
import { Icon } from '@/components/common/Icon'
import { Button } from '@/components/atoms/Button'

// ── 列定义 ──

export interface DataColumn<T> {
  key: string
  label: string
  sortable?: boolean
  /** 自定义渲染 */
  render?: (row: T, index: number) => ReactNode
  /** 表头宽度 */
  className?: string
  /** 列宽度（CSS 值，如 '160px'） */
  width?: string | number
}

// ── 排序 ──

type SortDir = 'asc' | 'desc' | null

export interface SortState {
  key: string
  dir: SortDir
}

// ── DataTable Props ──

interface DataTableProps<T> {
  data: T[]
  columns: DataColumn<T>[]
  /** 行唯一键提取（默认使用索引） */
  rowKey?: (row: T, index: number) => string | number
  /** 搜索占位符 */
  searchPlaceholder?: string
  /** 搜索字段（对哪些列做文本匹配） */
  searchFields?: string[]
  /** 每页条数 */
  pageSize?: number
  /** 空数据占位 */
  emptyText?: string
  /** 加载中 */
  loading?: boolean
  /** 工具栏操作区 */
  toolbar?: ReactNode
  /** 额外 class */
  className?: string
  /** 启用批量选择 */
  selectable?: boolean
  /** 已选中行 key 集合 */
  selected?: Set<string | number>
  /** 选中状态变化 */
  onSelectionChange?: (selected: Set<string | number>) => void
  /** 外部控制排序（服务器端排序模式）。传入后客户端不再排序 */
  sort?: SortState
  /** 排序变化回调 */
  onSortChange?: (sort: SortState) => void
  /** 服务端分页总条数。提供此值时使用服务端分页，不传则使用客户端分页 */
  totalCount?: number
  /** 服务端分页当前页（从 1 开始）。与 totalCount 配合使用 */
  page?: number
  /** 服务端分页页变化回调 */
  onPageChange?: (page: number) => void
  /** 外部控制的搜索文本（服务端搜索模式）。提供时禁用内部搜索 state */
  search?: string
  /** 外部搜索文本变化回调 */
  onSearchChange?: (search: string) => void
}

/** 通用数据表格 —— 组合模式：查询栏 → 工具栏 → 表格 → 分页器。支持批量选择 */
export function DataTable<T>({
  data,
  columns,
  rowKey = (_, i) => i,
  searchPlaceholder = '搜索…',
  searchFields,
  pageSize = 20,
  emptyText = '暂无数据',
  loading = false,
  toolbar,
  className,
  selectable = false,
  selected: selectedProp,
  onSelectionChange,
  sort: externalSort,
  onSortChange,
  totalCount,
  page,
  onPageChange,
  search: externalSearch,
  onSearchChange,
}: DataTableProps<T>) {
  // 搜索 — 支持外部受控模式（服务端搜索）
  const [internalSearch, setInternalSearch] = useState('')
  const isExternalSearch = externalSearch !== undefined && onSearchChange !== undefined
  const search = isExternalSearch ? externalSearch : internalSearch
  const setSearch = isExternalSearch ? onSearchChange : setInternalSearch
  // 排序：支持内部/外部两种模式
  const [internalSort, setInternalSort] = useState<SortState>({ key: '', dir: null })
  const sort = externalSort ?? internalSort
  const setSort = onSortChange ?? setInternalSort
  // 分页 — 支持客户端与服务器端两种模式
  const [internalPage, setInternalPage] = useState(1)
  // 外部受控模式：提供了 totalCount 且提供了 page 时使用外部 page
  const isServerPagination = totalCount !== undefined
  const currentPage = isServerPagination ? (page ?? 1) : internalPage
  const setCurrentPage = isServerPagination ? (onPageChange ?? setInternalPage) : setInternalPage

  // 批量选择（内部状态，受控时使用外部）
  const [internalSelected, setInternalSelected] = useState<Set<string | number>>(new Set())
  const selected = selectedProp ?? internalSelected
  const setSelected = onSelectionChange ?? setInternalSelected

  // 全选/取消全选当前页
  const toggleSelectAll = () => {
    const newSelected = new Set(selected)
    const allKeys = paged.map((row, i) => rowKey(row, i))
    const allSelected = allKeys.every((k) => newSelected.has(k))
    if (allSelected) {
      allKeys.forEach((k) => newSelected.delete(k))
    } else {
      allKeys.forEach((k) => newSelected.add(k))
    }
    setSelected(newSelected)
  }

  const toggleSelect = (key: string | number) => {
    const newSelected = new Set(selected)
    if (newSelected.has(key)) newSelected.delete(key)
    else newSelected.add(key)
    setSelected(newSelected)
  }

  // 搜索过滤
  const safeData = data ?? [];
  const filtered = useMemo(() => {
    // 外部搜索模式下由服务端过滤，跳过客户端过滤
    if (isExternalSearch || !search || !searchFields?.length) return safeData
    const q = search.toLowerCase()
    return safeData.filter((row) =>
      searchFields.some((field) => {
        const val = (row as Record<string, unknown>)[field]
        return val != null && String(val).toLowerCase().includes(q)
      }),
    )
  }, [isExternalSearch, safeData, search, searchFields])

  // 排序：外部控制模式下跳过客户端排序（数据已由服务器排序）
  const sorted = useMemo(() => {
    if (externalSort) return filtered
    if (!sort.dir || !sort.key) return filtered
    return [...filtered].sort((a, b) => {
      const va = (a as Record<string, unknown>)[sort.key]
      const vb = (b as Record<string, unknown>)[sort.key]
      if (va == null && vb == null) return 0
      if (va == null) return 1
      if (vb == null) return -1
      const cmp = va < vb ? -1 : va > vb ? 1 : 0
      return sort.dir === 'asc' ? cmp : -cmp
    })
  }, [externalSort, filtered, sort])

  // 分页
  const totalCount_ = totalCount ?? sorted.length
  const totalPages = Math.max(1, Math.ceil(totalCount_ / pageSize))
  const safePage = Math.min(currentPage, totalPages)
  const paged = isServerPagination ? safeData : sorted.slice((safePage - 1) * pageSize, safePage * pageSize)

  // 排序点击（外部排序模式下由父组件处理页重置，避免用过期 ref 重复拉取）
  const handleSort = (key: string) => {
    const next = sort.key !== key
      ? { key, dir: 'asc' as const }
      : sort.dir === 'asc'
        ? { key, dir: 'desc' as const }
        : { key: '', dir: null }
    setSort(next)
    if (!isServerPagination) setCurrentPage(1)
  }

  const getSortIcon = (key: string): string => {
    if (sort.key !== key) return 'unfold_more'
    return sort.dir === 'asc' ? 'arrow_upward' : 'arrow_downward'
  }

  // 渲染表格主体（提取为函数以兼容 TS 6.0 erasableSyntaxOnly）
  const renderTableBody = () => {
    if (loading) {
      return Array.from({ length: 5 }).map((_, i) => (
        <tr key={`skeleton-${i}`} className="border-b border-[var(--color-border-subtle)]">
          {selectable && <td className="py-3 px-3 w-10"><div className="h-4 w-4 bg-[var(--color-surface-2)] rounded shimmer" /></td>}
          {columns.map((col) => (
            <td key={col.key} className="py-3 px-3">
              <div className="h-4 bg-[var(--color-surface-2)] rounded shimmer" />
            </td>
          ))}
        </tr>
      ))
    }
    if (paged.length === 0) {
      return (
        <tr>
          <td colSpan={selectable ? columns.length + 1 : columns.length} className="py-16 text-center">
            <Icon name="inbox" size="xl" className="text-[var(--color-text-muted)] mb-2" />
            <p className="text-sm text-[var(--color-text-tertiary)]">{emptyText}</p>
          </td>
        </tr>
      )
    }
    return paged.map((row, idx) => {
      const key = rowKey(row, idx)
      return (
        <tr
          key={key}
          className={cn(
            'border-b border-[var(--color-border-subtle)] hover:bg-[var(--color-surface-1)] transition-colors',
            selected.has(key) && 'bg-[color:var(--color-brand-50)] dark:bg-[color:var(--color-brand-900)]/20',
          )}
        >
          {selectable && (
            <td className="py-2.5 px-3 w-10">
              <input
                type="checkbox"
                checked={selected.has(key)}
                onChange={() => toggleSelect(key)}
                className="rounded border-[var(--color-border-default)]"
              />
            </td>
          )}
          {columns.map((col) => (
            <td key={col.key} className={cn('py-2.5 px-3 text-[var(--color-text-primary)]', col.className)} style={col.width ? { width: typeof col.width === 'number' ? `${col.width}px` : col.width } : undefined}>
              {col.render ? col.render(row, idx) : String((row as Record<string, unknown>)[col.key] ?? '-')}
            </td>
          ))}
        </tr>
      )
    })
  }

  return (
    <div className={cn('space-y-3', className)}>
      {/* 查询栏 */}
      {(searchFields && searchFields.length > 0 || isExternalSearch) && (
        <div className="flex items-center gap-2 max-md:flex-col max-md:items-stretch">
          <div className="relative flex-1 max-w-sm max-md:max-w-none">
            <Icon
              name="search"
              size="sm"
              className="absolute left-3 top-1/2 -translate-y-1/2 text-[var(--color-text-tertiary)]"
            />
            <input
              type="text"
              value={search}
              onChange={(e) => { setSearch(e.target.value); setCurrentPage(1) }}
              placeholder={searchPlaceholder}
              className="w-full pl-9 pr-3 py-2.5 text-sm rounded-lg border border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-[var(--color-text-primary)] placeholder:text-[var(--color-text-tertiary)] focus:outline-none focus:ring-2 focus:ring-[color:var(--color-brand-500)]/40"
            />
            {search && (
              <button
                onClick={() => { setSearch(''); setCurrentPage(1) }}
                className="absolute right-2 top-1/2 -translate-y-1/2 text-[var(--color-text-tertiary)] hover:text-[var(--color-text-primary)]"
              >
                <Icon name="close" size="xs" />
              </button>
            )}
          </div>
        </div>
      )}

      {/* 工具栏 */}
      {toolbar && (
        <div className="flex items-center justify-between gap-2">
          {toolbar}
        </div>
      )}

      {/* 表格 */}
      <div className="overflow-x-auto rounded-xl border border-[var(--color-border-subtle)] bg-[var(--color-surface-0)]">
        <table className="w-full text-sm">
          <thead>
            <tr className="border-b border-[var(--color-border-subtle)] bg-[var(--color-surface-1)]">
              {selectable && (
                <th className="py-2.5 px-3 w-10">
                  <input
                    type="checkbox"
                    checked={paged.length > 0 && paged.every((row, i) => selected.has(rowKey(row, i)))}
                    onChange={toggleSelectAll}
                    className="rounded border-[var(--color-border-default)]"
                  />
                </th>
              )}
              {columns.map((col) => (
                <th
                  key={col.key}
                  className={cn(
                    'py-2.5 px-3 text-left font-medium text-[var(--color-text-secondary)] text-xs',
                    col.sortable && 'cursor-pointer select-none hover:text-[var(--color-text-primary)] transition-colors',
                    col.className,
                  )}
                  style={col.width ? { width: typeof col.width === 'number' ? `${col.width}px` : col.width } : undefined}
                  onClick={() => col.sortable && handleSort(col.key)}
                >
                  <span className="inline-flex items-center gap-1">
                    {col.label}
                    {col.sortable && (
                      <Icon
                        name={getSortIcon(col.key)}
                        size="xs"
                        className={cn(
                          sort.key === col.key ? 'text-primary' : 'text-[var(--color-text-muted)]',
                        )}
                      />
                    )}
                  </span>
                </th>
              ))}
            </tr>
          </thead>
          <tbody>
            {renderTableBody()}
          </tbody>
        </table>
      </div>

      {/* 分页器 */}
      {totalPages > 1 && (
        <div className="flex items-center justify-between text-sm max-md:flex-col max-md:gap-2">
          <span className="text-[var(--color-text-tertiary)] max-md:text-xs">
            共 {totalCount_} 条，第 {safePage}/{totalPages} 页
          </span>
          <div className="flex items-center gap-1">
            <Button
              variant="ghost"
              size="sm"
              disabled={safePage <= 1}
              onClick={() => setCurrentPage(safePage - 1)}
            >
              <Icon name="chevron_left" size="sm" />
            </Button>
            {renderPageNumbers(safePage, totalPages).map((p, i) =>
              p === '...' ? (
                <span key={`ellipsis-${i}`} className="px-1 text-[var(--color-text-tertiary)]">…</span>
              ) : (
                <button
                  key={p}
                  onClick={() => setCurrentPage(p as number)}
                  className={cn(
                    'w-8 h-8 flex items-center justify-center rounded-lg text-xs font-medium transition-colors',
                    p === safePage
                      ? 'bg-primary text-white'
                      : 'text-[var(--color-text-secondary)] hover:bg-[var(--color-surface-2)]',
                  )}
                >
                  {p}
                </button>
              ),
            )}
            <Button
              variant="ghost"
              size="sm"
              disabled={safePage >= totalPages}
              onClick={() => setCurrentPage(safePage + 1)}
            >
              <Icon name="chevron_right" size="sm" />
            </Button>
          </div>
        </div>
      )}
    </div>
  )
}

/** 生成页码数组，含省略号 */
function renderPageNumbers(current: number, total: number): (number | '...')[] {
  if (total <= 7) return Array.from({ length: total }, (_, i) => i + 1)

  const pages: (number | '...')[] = [1]

  if (current > 3) pages.push('...')

  const start = Math.max(2, current - 1)
  const end = Math.min(total - 1, current + 1)
  for (let i = start; i <= end; i++) pages.push(i)

  if (current < total - 2) pages.push('...')

  pages.push(total)
  return pages
}
