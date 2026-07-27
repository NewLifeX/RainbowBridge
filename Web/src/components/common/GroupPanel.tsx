import { useMemo, useState, useCallback } from 'react'
import { useDroppable } from '@dnd-kit/core'
import { cn } from '@/lib/utils'
import { Icon } from '@/components/common/Icon'
import { Button } from '@/components/atoms'
import { addDeviceGroup, deleteDeviceGroup, updateDeviceGroup } from '@/lib/api'
import { showToast } from '@/stores/toastStore'
import type { DeviceGroup, Device } from '@/lib/api'

interface GroupPanelProps {
  groups: DeviceGroup[]
  devices: Device[]
  className?: string
  /** 当前选中的分组 ID，null=全部设备，0=未分组 */
  selectedGroupId?: number | null
  /** 分组点击回调 */
  onGroupSelect?: (groupId: number | null) => void
  /** 分组变更后刷新回调 */
  onRefresh?: () => void
  /** 外部提供的分组在线/离线统计（来自 group-stats API） */
  groupStats?: { groupId: number; online: number; total: number }[]
  /** 未分组设备的在线/总数 */
  ungroupedStat?: { online: number; total: number }
  /** 全局设备的在线/总数 */
  globalStat?: { online: number; total: number }
}

/** 分组面板：树形展示设备分组，支持拖拽设备到分组，点击分组过滤设备 */
export function GroupPanel({ groups, devices, className, selectedGroupId, onGroupSelect, onRefresh, groupStats, ungroupedStat, globalStat }: GroupPanelProps) {
  const [collapsed, setCollapsed] = useState<Set<number>>(new Set())
  const [showAddDialog, setShowAddDialog] = useState(false)
  const [newGroupName, setNewGroupName] = useState('')
  const [newGroupParentId, setNewGroupParentId] = useState(0)
  const [renamingId, setRenamingId] = useState<number | null>(null)
  const [renameValue, setRenameValue] = useState('')

  // 构建设备计数映射（含未分组）— 优先使用外部统计
  const groupDeviceCounts = useMemo(() => {
    const map = new Map<number, number>()
    // 如果提供了外部统计，直接使用
    if (groupStats?.length) {
      for (const gs of groupStats) map.set(gs.groupId, gs.total)
      if (ungroupedStat) map.set(0, ungroupedStat.total)
      return map
    }
    // 回退：从 devices 计算
    let ungrouped = 0
    for (const d of devices) {
      if (d.groupId != null && d.groupId > 0) {
        map.set(d.groupId, (map.get(d.groupId) ?? 0) + 1)
      } else {
        ungrouped++
      }
    }
    // 递归累加子分组设备数
    const getTotal = (g: DeviceGroup): number => {
      let count = map.get(g.id) ?? 0
      const children = groups.filter(c => c.parentId === g.id)
      for (const child of children) count += getTotal(child)
      return count
    }
    for (const g of groups) map.set(g.id, getTotal(g))
    map.set(0, ungrouped)
    return map
  }, [groups, devices])

  // 构建树结构
  const tree = useMemo(() => {
    const roots = groups.filter(g => g.parentId == null || g.parentId === 0)
    const getChildren = (parentId: number) => groups.filter(g => g.parentId === parentId)
    return { roots, getChildren }
  }, [groups])

  const toggleCollapse = (id: number) => {
    setCollapsed(prev => {
      const next = new Set(prev)
      if (next.has(id)) next.delete(id)
      else next.add(id)
      return next
    })
  }

  // ── 分组操作 ──

  const handleAddGroup = useCallback(async () => {
    if (!newGroupName.trim()) return
    try {
      await addDeviceGroup({ name: newGroupName.trim(), parentId: newGroupParentId > 0 ? newGroupParentId : undefined })
      setShowAddDialog(false)
      setNewGroupName('')
      setNewGroupParentId(0)
      showToast('success', '分组已创建')
      onRefresh?.()
    } catch {
      showToast('error', '创建分组失败')
    }
  }, [newGroupName, newGroupParentId, onRefresh])

  const handleDeleteGroup = useCallback(async (id: number, name: string) => {
    if (!confirm(`确认删除分组「${name}」？其下的设备不会删除，仅解除分组关联。`)) return
    try {
      await deleteDeviceGroup(id)
      showToast('success', '分组已删除')
      onRefresh?.()
    } catch {
      showToast('error', '删除分组失败')
    }
  }, [onRefresh])

  const handleStartRename = useCallback((group: DeviceGroup) => {
    setRenamingId(group.id)
    setRenameValue(group.name)
  }, [])

  const handleSubmitRename = useCallback(async (id: number) => {
    if (!renameValue.trim()) return
    try {
      await updateDeviceGroup(id, { name: renameValue.trim() })
      setRenamingId(null)
      showToast('success', '分组已重命名')
      onRefresh?.()
    } catch {
      showToast('error', '重命名失败')
    }
  }, [renameValue, onRefresh])

  const isSelected = (id: number | null) => selectedGroupId === id

  const renderGroup = (group: DeviceGroup, depth: number) => {
    const children = tree.getChildren(group.id)
    const isCollapsed = collapsed.has(group.id)
    const count = groupDeviceCounts.get(group.id) ?? 0
    const hasChildren = children.length > 0
    const isRenaming = renamingId === group.id
    const selected = isSelected(group.id)

    return (
      <div key={group.id}>
        <GroupDropTarget group={group} count={count} depth={depth}>
          <div className="group relative">
            {isRenaming ? (
              <div className="flex items-center gap-1 px-2 py-1">
                <input
                  type="text"
                  value={renameValue}
                  onChange={(e) => setRenameValue(e.target.value)}
                  onKeyDown={(e) => {
                    if (e.key === 'Enter') handleSubmitRename(group.id)
                    if (e.key === 'Escape') setRenamingId(null)
                  }}
                  className="flex-1 text-sm px-1.5 py-0.5 rounded border border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-[var(--color-text-primary)] focus:outline-none focus:ring-2 focus:ring-[color:var(--color-brand-500)]/40"
                  autoFocus
                />
                <button onClick={() => handleSubmitRename(group.id)} className="text-[var(--color-brand-500)] hover:text-[var(--color-brand-600)]">
                  <Icon name="check" size="xs" />
                </button>
                <button onClick={() => setRenamingId(null)} className="text-[var(--color-text-tertiary)] hover:text-[var(--color-text-secondary)]">
                  <Icon name="close" size="xs" />
                </button>
              </div>
            ) : (
              <button
                onClick={() => {
                  if (hasChildren) toggleCollapse(group.id)
                  onGroupSelect?.(group.id)
                }}
                className={cn(
                  'flex items-center gap-2 w-full px-2 py-1.5 rounded-lg text-sm transition-colors',
                  selected
                    ? 'text-[var(--color-brand-600)] dark:text-[var(--color-brand-400)] bg-[var(--color-brand-50)] dark:bg-[var(--color-brand-900)]/20'
                    : 'hover:bg-[var(--color-surface-2)] text-[var(--color-text-secondary)]',
                  depth > 0 && 'ml-0'
                )}
              >
                {hasChildren ? (
                  <Icon
                    name={isCollapsed ? 'chevron_right' : 'expand_more'}
                    size="xs"
                    className="text-[var(--color-text-tertiary)] shrink-0"
                  />
                ) : (
                  <span className="w-4 shrink-0" />
                )}
                <Icon name="folder" size="sm" className="text-[var(--color-brand-400)] shrink-0" />
                <span className="flex-1 text-left truncate">{group.name}</span>
                {count > 0 && (
                  <span className="text-xs text-[var(--color-text-tertiary)] bg-[var(--color-surface-2)] px-1.5 py-0.5 rounded-full">
                    {groupStats
                      ? `${groupStats.find(gs => gs.groupId === group.id)?.online ?? 0}/${count}`
                      : count}
                  </span>
                )}
                {/* 操作图标：hover 时显示 */}
                <span className="hidden group-hover:flex items-center gap-0.5 shrink-0">
                  <span
                    onClick={(e) => { e.stopPropagation(); handleStartRename(group) }}
                    className="p-0.5 rounded hover:bg-[var(--color-surface-2)] text-[var(--color-text-tertiary)] hover:text-[var(--color-text-primary)] cursor-pointer"
                    title="重命名"
                  >
                    <Icon name="edit" size="xs" />
                  </span>
                  <span
                    onClick={(e) => { e.stopPropagation(); handleDeleteGroup(group.id, group.name) }}
                    className="p-0.5 rounded hover:bg-[var(--color-surface-2)] text-[var(--color-text-tertiary)] hover:text-red-500 cursor-pointer"
                    title="删除"
                  >
                    <Icon name="delete" size="xs" />
                  </span>
                </span>
              </button>
            )}
          </div>
        </GroupDropTarget>
        {hasChildren && !isCollapsed && (
          <div className="ml-4 border-l border-[var(--color-border-subtle)] pl-2">
            {children.map(child => renderGroup(child, depth + 1))}
          </div>
        )}
      </div>
    )
  }

  return (
    <div className={cn('space-y-1', className)}>
      <div className="flex items-center justify-between px-2 py-2 mb-1">
        <div className="flex items-center gap-2">
          <Icon name="folder" size="sm" className="text-[var(--color-text-tertiary)]" />
          <span className="text-xs font-semibold text-[var(--color-text-secondary)] uppercase tracking-wider">设备分组</span>
        </div>
        <button
          onClick={() => setShowAddDialog(true)}
          className="p-1 rounded hover:bg-[var(--color-surface-2)] text-[var(--color-text-tertiary)] hover:text-[var(--color-text-primary)] transition-colors"
          title="添加分组"
        >
          <Icon name="add" size="sm" />
        </button>
      </div>

      {/* 添加分组对话框 */}
      {showAddDialog && (
        <div className="px-2 py-2 space-y-2 border-b border-[var(--color-border-subtle)] mb-1">
          <input
            type="text"
            value={newGroupName}
            onChange={(e) => setNewGroupName(e.target.value)}
            placeholder="分组名称"
            className="w-full text-sm px-2 py-1.5 rounded-lg border border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-[var(--color-text-primary)] placeholder:text-[var(--color-text-tertiary)] focus:outline-none focus:ring-2 focus:ring-[color:var(--color-brand-500)]/40"
            autoFocus
            onKeyDown={(e) => { if (e.key === 'Enter') handleAddGroup(); if (e.key === 'Escape') setShowAddDialog(false) }}
          />
          <select
            value={newGroupParentId}
            onChange={(e) => setNewGroupParentId(Number(e.target.value))}
            className="w-full text-sm px-2 py-1.5 rounded-lg border border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-[var(--color-text-primary)] focus:outline-none focus:ring-2 focus:ring-[color:var(--color-brand-500)]/40"
          >
            <option value={0}>顶级分组</option>
            {groups.map((g) => (
              <option key={g.id} value={g.id}>{g.name}</option>
            ))}
          </select>
          <div className="flex items-center justify-end gap-2">
            <Button variant="ghost" size="sm" onClick={() => setShowAddDialog(false)}>取消</Button>
            <Button variant="soft" size="sm" onClick={handleAddGroup}>创建</Button>
          </div>
        </div>
      )}

      {tree.roots.map(root => renderGroup(root, 0))}

      {/* 未分组 */}
      <GroupDropTarget group={{ id: 0, name: '未分组', parentId: 0 }} count={groupDeviceCounts.get(0) ?? 0} depth={0}>
        <button
          onClick={() => onGroupSelect?.(0)}
          className={cn(
            'flex items-center gap-2 w-full px-2 py-1.5 rounded-lg text-sm transition-colors',
            isSelected(0)
              ? 'text-[var(--color-brand-600)] dark:text-[var(--color-brand-400)] bg-[var(--color-brand-50)] dark:bg-[var(--color-brand-900)]/20'
              : 'hover:bg-[var(--color-surface-2)] text-[var(--color-text-secondary)]'
          )}
        >
          <span className="w-4 shrink-0" />
          <Icon name="device_unknown" size="sm" className="text-[var(--color-text-tertiary)] shrink-0" />
          <span className="flex-1 text-left truncate">未分组</span>
          {(groupDeviceCounts.get(0) ?? 0) > 0 && (
            <span className="text-xs text-[var(--color-text-tertiary)] bg-[var(--color-surface-2)] px-1.5 py-0.5 rounded-full">
              {ungroupedStat ? `${ungroupedStat.online}/${ungroupedStat.total}` : groupDeviceCounts.get(0)}
            </span>
          )}
        </button>
      </GroupDropTarget>

      {/* 全部设备 */}
      <button
        onClick={() => onGroupSelect?.(null)}
        className={cn(
          'flex items-center gap-2 w-full px-2 py-1.5 rounded-lg text-sm transition-colors',
          isSelected(null)
            ? 'text-[var(--color-brand-600)] dark:text-[var(--color-brand-400)] bg-[var(--color-brand-50)] dark:bg-[var(--color-brand-900)]/20'
            : 'hover:bg-[var(--color-surface-2)] text-[var(--color-text-secondary)]'
        )}
      >
        <span className="w-4 shrink-0" />
        <Icon name="devices" size="sm" className="text-[var(--color-text-tertiary)] shrink-0" />
        <span className="flex-1 text-left truncate">全部设备</span>
        <span className="text-xs text-[var(--color-text-tertiary)] bg-[var(--color-surface-2)] px-1.5 py-0.5 rounded-full">
          {globalStat ? `${globalStat.online}/${globalStat.total}` : devices.length}
        </span>
      </button>
    </div>
  )
}

// ── 可放置的分组项 ──

/**
 * 可拖放分组目标组件。
 * 使用 @dnd-kit/core 的 useDroppable hook 将分组渲染为拖放目标区域，
 * 当设备卡片被拖入分组时触发 onDragEnd 回调，由 DevicesPage 处理设备分组变更。
 * isOver 状态驱动高亮样式（品牌色环 + 背景色变化 + 缩放动画）。
 */
function GroupDropTarget({ group, children }: {
  group: DeviceGroup
  count: number
  depth: number
  children: React.ReactNode
}) {
  const { isOver, setNodeRef } = useDroppable({
    id: `group-${group.id}`,
    data: { groupId: group.id, groupName: group.name },
  })

  return (
    <div
      ref={setNodeRef}
      className={cn(
        'rounded-lg transition-all duration-150',
        isOver && 'bg-[var(--color-brand-50)] dark:bg-[var(--color-brand-900)]/20 ring-2 ring-[var(--color-brand-400)] scale-[1.02]',
      )}
    >
      {children}
    </div>
  )
}
