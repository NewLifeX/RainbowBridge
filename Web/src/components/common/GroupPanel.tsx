import { useMemo, useState } from 'react'
import { useDroppable } from '@dnd-kit/core'
import { cn } from '@/lib/utils'
import { Icon } from '@/components/common/Icon'
import type { DeviceGroup, Device } from '@/lib/api'

interface GroupPanelProps {
  groups: DeviceGroup[]
  devices: Device[]
  className?: string
}

/** 分组面板：树形展示设备分组，支持拖拽设备到分组 */
export function GroupPanel({ groups, devices, className }: GroupPanelProps) {
  const [collapsed, setCollapsed] = useState<Set<number>>(new Set())

  // 构建设备计数映射
  const groupDeviceCounts = useMemo(() => {
    const map = new Map<number, number>()
    for (const d of devices) {
      if (d.groupID != null && d.groupID > 0) {
        map.set(d.groupID, (map.get(d.groupID) ?? 0) + 1)
      }
    }
    // 递归累加子分组设备数
    const groupMap = new Map<number, DeviceGroup>()
    for (const g of groups) groupMap.set(g.id, g)
    const getTotal = (g: DeviceGroup): number => {
      let count = map.get(g.id) ?? 0
      const children = groups.filter(c => c.parentId === g.id)
      for (const child of children) count += getTotal(child)
      return count
    }
    for (const g of groups) map.set(g.id, getTotal(g))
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

  const renderGroup = (group: DeviceGroup, depth: number) => {
    const children = tree.getChildren(group.id)
    const isCollapsed = collapsed.has(group.id)
    const count = groupDeviceCounts.get(group.id) ?? 0
    const hasChildren = children.length > 0

    return (
      <div key={group.id}>
        <GroupDropTarget group={group} count={count} depth={depth}>
          <button
            onClick={() => hasChildren && toggleCollapse(group.id)}
            className={cn(
              'flex items-center gap-2 w-full px-2 py-1.5 rounded-lg text-sm transition-colors',
              'hover:bg-[var(--color-surface-2)] text-[var(--color-text-secondary)]',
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
                {count}
              </span>
            )}
          </button>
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
      <div className="flex items-center gap-2 px-2 py-2 mb-1">
        <Icon name="folder" size="sm" className="text-[var(--color-text-tertiary)]" />
        <span className="text-xs font-semibold text-[var(--color-text-secondary)] uppercase tracking-wider">设备分组</span>
      </div>
      {/* 未分组 */}
      <GroupDropTarget group={{ id: 0, name: '未分组', parentId: 0 }} count={groupDeviceCounts.get(0) ?? 0} depth={0}>
        <div className="flex items-center gap-2 px-2 py-1.5 rounded-lg text-sm transition-colors hover:bg-[var(--color-surface-2)] text-[var(--color-text-secondary)]">
          <span className="w-4 shrink-0" />
          <Icon name="device_unknown" size="sm" className="text-[var(--color-text-tertiary)] shrink-0" />
          <span className="flex-1 truncate">未分组</span>
          {groupDeviceCounts.get(0) != null && groupDeviceCounts.get(0)! > 0 && (
            <span className="text-xs text-[var(--color-text-tertiary)] bg-[var(--color-surface-2)] px-1.5 py-0.5 rounded-full">
              {groupDeviceCounts.get(0)}
            </span>
          )}
        </div>
      </GroupDropTarget>
      {tree.roots.map(root => renderGroup(root, 0))}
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
