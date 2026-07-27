import { useEffect, useState, useMemo, useCallback, useRef } from 'react'
import {
  DndContext,
  DragOverlay,
  PointerSensor,
  useSensor,
  useSensors,
  useDraggable,
  pointerWithin,
  type DragStartEvent,
  type DragEndEvent,
} from '@dnd-kit/core'
import { CSS } from '@dnd-kit/utilities'
import { Button, Badge } from '@/components/atoms'
import { DataTable, type DataColumn, type SortState } from '@/components/common/DataTable'
import { Icon } from '@/components/common/Icon'
import { GroupPanel } from '@/components/common/GroupPanel'
import { useDebounce } from '@/hooks/useDebounce'
import {
  getDevices,
  getDeviceGroups,
  getDeviceTraffic,
  refreshDevices,
  updateDeviceDetail,
  updateName,
  getDeviceGroupStats,
  type Device,
  type DeviceGroup,
  type DeviceGroupStats,
} from '@/lib/api'
import { showToast } from '@/stores/toastStore'

// 格式化速率（bytes/s → 可读字符串）
function fmtSpeed(bytesPerSec: number): string {
  if (bytesPerSec >= 1e9) return `${(bytesPerSec / 1e9).toFixed(1)} GB/s`
  if (bytesPerSec >= 1e6) return `${(bytesPerSec / 1e6).toFixed(1)} MB/s`
  if (bytesPerSec >= 1e3) return `${(bytesPerSec / 1e3).toFixed(1)} KB/s`
  if (bytesPerSec >= 1) return `${bytesPerSec.toFixed(0)} B/s`
  return '-'
}

export function Devices() {
  const [devices, setDevices] = useState<Device[]>([])
  const [groups, setGroups] = useState<DeviceGroup[]>([])
  const [loading, setLoading] = useState(true)
  const [refreshing, setRefreshing] = useState(false)
  const [activeDevice, setActiveDevice] = useState<Device | null>(null)
  // 别名行内编辑
  const [editingNameId, setEditingNameId] = useState<number | null>(null)
  const [editingNameValue, setEditingNameValue] = useState('')

  // 设备实时流量速度（MAC → { rxBytes, txBytes } 累计值），用于前后帧差值计算速率
  const prevTrafficRef = useRef<Map<string, { rxBytes: number; txBytes: number; time: number }>>(new Map())
  // 计算后的速率（MAC → { rxSpeed, txSpeed }）
  const [speedMap, setSpeedMap] = useState<Map<string, { rxSpeed: number; txSpeed: number; connCount: number }>>(new Map())

  // 在线/离线/全部 tab 筛选
  type StatusTab = 'online' | 'offline' | 'all'
  const [statusTab, setStatusTab] = useState<StatusTab>('online')

  // 分组选择：null=全部设备，0=未分组，>0=具体分组ID
  const [selectedGroupId, setSelectedGroupId] = useState<number | null>(null)

  // 搜索（服务端，400ms 防抖）
  const [search, setSearch] = useState('')
  const debouncedSearch = useDebounce(search, 400)

  // 分组统计（来自 group-stats API）
  const [groupStats, setGroupStats] = useState<DeviceGroupStats | null>(null)

  // API 响应 stat 缓存（用于 Tab 计数）
  const [apiStat, setApiStat] = useState<{ online: number; offline: number; blocked: number; total: number } | null>(null)

  // 服务器端排序状态
  const [sort, setSort] = useState<SortState>({ key: '', dir: null })

  // 服务器端分页
  const [page, setPage] = useState(1)
  const [totalCount, setTotalCount] = useState(0)
  const pageSize = 20

  const handleGroupSelect = useCallback((groupId: number | null) => {
    setSelectedGroupId(groupId)
    setPage(1)
  }, [])

  // 指针传感器：5px 移动阈值防止误触
  const sensors = useSensors(
    useSensor(PointerSensor, { activationConstraint: { distance: 5 } })
  )

  // 保存排序引用，避免 fetchData 重建导致轮询失效
  const sortRef = useRef(sort)
  sortRef.current = sort

  // 当前筛选参数引用（供列渲染回调中调用 fetchData 使用）
  const filterRef = useRef({ statusTab, selectedGroupId, debouncedSearch })
  filterRef.current = { statusTab, selectedGroupId, debouncedSearch }
  const pageRef = useRef(page)
  pageRef.current = page

  /** 从 API 加载设备和分组数据（服务器端分页+筛选+排序） */
  const fetchData = useCallback(async (pg: number, st: StatusTab, gid: number | null, srch: string, srt: SortState) => {
    try {
      const onlineParam = st === 'online' ? true : st === 'offline' ? false : undefined
      const groupIdParam = gid != null ? gid : undefined

      const resp = await getDevices(
        pg, pageSize,
        srt.key || undefined, srt.dir === 'desc',
        groupIdParam, onlineParam, srch || undefined,
      )
      setDevices(resp.data)
      setTotalCount(resp.page?.totalCount ?? resp.data.length)
      if (resp.stat) setApiStat(resp.stat as { online: number; offline: number; blocked: number; total: number })
    } catch { /* 静默 */ }
  }, [])

  /** 便捷重取：使用当前筛选条件重新加载当前页（供列渲染回调使用） */
  const refetchCurrent = useCallback(() => {
    const f = filterRef.current
    fetchData(pageRef.current, f.statusTab, f.selectedGroupId, f.debouncedSearch, sortRef.current)
  }, [fetchData])

  /** 加载分组列表 + 分组统计 */
  const fetchGroupsAndStats = useCallback(async () => {
    try {
      const [grps, stats] = await Promise.all([
        getDeviceGroups(),
        getDeviceGroupStats(),
      ])
      setGroups(grps.data)
      setGroupStats(stats)
    } catch { /* 静默 */ }
  }, [])

  /**
   * 全量刷新：触发 ARP 采集 + 本机注册，等待 ~1000ms 获取最新数据。
   */
  const fetchDataWithRefresh = useCallback(async () => {
    setLoading(true)
    setRefreshing(true)

    // 先加载分组和已有数据
    await fetchGroupsAndStats()

    const s = sortRef.current
    const onlineParam = statusTab === 'online' ? true : statusTab === 'offline' ? false : undefined
    const groupIdParam = selectedGroupId != null ? selectedGroupId : undefined

    // 先加载已有数据（快速展示）
    try {
      const resp = await getDevices(1, pageSize, s.key || undefined, s.dir === 'desc', groupIdParam, onlineParam, debouncedSearch || undefined)
      setDevices(resp.data)
      setTotalCount(resp.page?.totalCount ?? resp.data.length)
      if (resp.stat) setApiStat(resp.stat as { online: number; offline: number; blocked: number; total: number })
    } catch { /* 静默 */ }

    // 触发后台 ARP 采集 + 本机注册，最多等 1200ms
    try {
      const timeout = new Promise<null>((resolve) => setTimeout(() => resolve(null), 1200))
      const refreshed = await Promise.race([
        refreshDevices(1, pageSize, s.key || undefined, s.dir === 'desc', groupIdParam, onlineParam, debouncedSearch || undefined),
        timeout,
      ])
      if (refreshed) {
        setDevices(refreshed.data)
        setTotalCount(refreshed.page?.totalCount ?? refreshed.data.length)
        if (refreshed.stat) setApiStat(refreshed.stat as { online: number; offline: number; blocked: number; total: number })
      }
    } catch { /* 静默 */ }

    setRefreshing(false)
    setLoading(false)
    setPage(1)
  }, [fetchGroupsAndStats, statusTab, selectedGroupId, debouncedSearch])

  // 轮询设备流量
  const fetchTraffic = useCallback(async () => {
    try {
      const raw = await getDeviceTraffic()
      const now = Date.now()
      const newSpeed = new Map<string, { rxSpeed: number; txSpeed: number; connCount: number }>()
      const prev = prevTrafficRef.current

      for (const [mac, data] of Object.entries(raw)) {
        const last = prev.get(mac)
        const elapsed = last ? (now - last.time) / 1000 : 1
        const rxSpeed = last ? Math.max(0, (data.rxBytes - last.rxBytes) / elapsed) : 0
        const txSpeed = last ? Math.max(0, (data.txBytes - last.txBytes) / elapsed) : 0

        newSpeed.set(mac, { rxSpeed, txSpeed, connCount: data.connCount })
      }

      setSpeedMap(newSpeed)
      prevTrafficRef.current = new Map(
        Object.entries(raw).map(([mac, data]) => [mac, { rxBytes: data.rxBytes, txBytes: data.txBytes, time: now }])
      )
    } catch { /* 静默 */ }
  }, [])

  /** 处理分页变化 */
  const handlePageChange = useCallback((newPage: number) => {
    setPage(newPage)
    fetchData(newPage, statusTab, selectedGroupId, debouncedSearch, sortRef.current)
  }, [fetchData, statusTab, selectedGroupId, debouncedSearch])

  useEffect(() => {
    // 首次加载：加载分组+统计，触发全量刷新
    fetchGroupsAndStats()
    fetchDataWithRefresh()
    // 定时轮询：仅读取已有数据（不触发采集），保持当前筛选条件
    const t1 = setInterval(() => {
      const f = filterRef.current
      fetchData(pageRef.current, f.statusTab, f.selectedGroupId, f.debouncedSearch, sortRef.current)
    }, 10000)
    const t2 = setInterval(fetchTraffic, 3000)
    fetchTraffic()
    return () => { clearInterval(t1); clearInterval(t2) }
  }, [fetchDataWithRefresh, fetchTraffic, fetchGroupsAndStats, fetchData])

  // 排序变化时重新拉取第 1 页数据
  useEffect(() => {
    if (!sort.key) return
    setPage(1)
    fetchData(1, statusTab, selectedGroupId, debouncedSearch, sort)
  }, [sort.key, sort.dir])

  // Tab、分组、搜索（防抖后）变化时重新拉取第 1 页数据
  useEffect(() => {
    setPage(1)
    fetchData(1, statusTab, selectedGroupId, debouncedSearch, sortRef.current)
  }, [statusTab, selectedGroupId, debouncedSearch])

  // 分组名称映射
  const groupNameMap = useMemo(() => {
    const map = new Map<number, string>()
    for (const g of groups) map.set(g.id, g.name)
    return map
  }, [groups])

  // 各状态设备计数（使用服务端 stat，随分组联动）
  const statusCounts = useMemo(() => {
    if (apiStat) return { online: apiStat.online, offline: apiStat.offline, all: apiStat.total }
    // 回退：无 stat 时用当前页估算
    let online = 0, offline = 0
    for (const d of devices) {
      if (!d.enable) continue
      if (d.online) online++
      else offline++
    }
    return { online, offline, all: totalCount }
  }, [apiStat, devices, totalCount])

  // 拖拽开始
  const handleDragStart = useCallback((event: DragStartEvent) => {
    const deviceId = event.active.data?.current?.deviceId as number | undefined
    if (deviceId != null) {
      setActiveDevice(devices.find((d) => d.id === deviceId) ?? null)
    }
  }, [devices])

  // 拖拽结束：移动设备到目标分组
  const handleDragEnd = useCallback(async (event: DragEndEvent) => {
    setActiveDevice(null)
    const { active, over } = event
    if (!over) return

    const deviceId = active.data?.current?.deviceId as number | undefined
    const groupId = over.data?.current?.groupId as number | undefined
    const groupName = over.data?.current?.groupName as string | undefined

    if (deviceId == null || groupId == null) return

    // 未分组用 0 表示
    try {
      await updateDeviceDetail(deviceId, { groupId: groupId > 0 ? groupId : 0 })
      showToast('success', `已移至 ${groupName ?? '未分组'}`)
      await fetchData(page, statusTab, selectedGroupId, debouncedSearch, sortRef.current)
      await fetchGroupsAndStats()
    } catch (e) {
      console.error('[DragEnd] 移动设备失败:', e)
      showToast('error', '移动失败')
    }
  }, [fetchData, fetchGroupsAndStats, page, statusTab, selectedGroupId, debouncedSearch])

  const columns: DataColumn<Device>[] = useMemo(() => [
    {
      key: 'drag',
      label: '',
      render: (d) => <DragHandle device={d} />,
    },
    {
      key: 'mac',
      label: 'MAC',
      sortable: true,
      className: 'font-mono text-xs',
      render: (d) => d.mac || '-',
    },
    {
      key: 'ip',
      label: 'IP',
      sortable: true,
      render: (d) => d.ip || '-',
    },
    {
      key: 'interfaceName',
      label: '接口',
      sortable: true,
      className: 'font-mono text-xs',
      render: (d) => d.interfaceName || '-',
    },
    {
      key: 'hostName',
      label: '主机名',
      sortable: true,
      render: (d) => d.hostName || '-',
    },
    {
      key: 'name',
      label: '别名',
      sortable: true,
      render: (d) => {
        if (editingNameId === d.id) {
          return (
            <div className="flex items-center gap-1">
              <input
                type="text"
                value={editingNameValue}
                onChange={(e) => setEditingNameValue(e.target.value)}
                onKeyDown={(e) => {
                  if (e.key === 'Enter') {
                    updateName(d.mac, editingNameValue)
                      .then(() => { setEditingNameId(null); refetchCurrent() })
                      .catch(() => showToast('error', '保存失败'))
                  }
                  if (e.key === 'Escape') setEditingNameId(null)
                }}
                onBlur={() => setEditingNameId(null)}
                className="w-28 text-sm px-1.5 py-0.5 rounded border border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-[var(--color-text-primary)] focus:outline-none focus:ring-2 focus:ring-[color:var(--color-brand-500)]/40"
                autoFocus
              />
            </div>
          )
        }
        return (
          <span
            className="cursor-pointer hover:text-[var(--color-brand-500)] border-b border-dashed border-transparent hover:border-[var(--color-brand-300)] transition-colors"
            onDoubleClick={() => { setEditingNameId(d.id); setEditingNameValue(d.name ?? '') }}
            title="双击编辑别名"
          >
            {d.name || '-'}
          </span>
        )
      },
    },
    {
      key: 'member',
      label: '所属用户',
      sortable: true,
      render: (d) => (
        <span className="text-xs text-[var(--color-text-tertiary)]">
          {d.memberName || '-'}
        </span>
      ),
    },
    {
      key: 'group',
      label: '分组',
      sortable: true,
      render: (d) => (
        <span className="text-xs text-[var(--color-text-tertiary)]">
          {d.groupId != null && d.groupId > 0 ? (groupNameMap.get(d.groupId) ?? '-') : '未分组'}
        </span>
      ),
    },
    {
      key: 'staticIP',
      label: '静态IP',
      render: (d) => (
        <input
          type="checkbox"
          checked={d.staticIP}
          onChange={(e) => {
            updateDeviceDetail(d.id, { staticIp: e.target.checked })
              .then(() => refetchCurrent())
              .catch(() => showToast('error', '操作失败'))
          }}
          className="w-4 h-4 accent-[var(--color-brand-500)] cursor-pointer"
          title="锁定此设备IP"
        />
      ),
    },
    {
      key: 'online',
      label: '状态',
      sortable: true,
      render: (d) => (
        <div className="flex items-center gap-1.5">
          <Badge variant={d.online ? 'success' : 'default'}>
            {d.online ? '在线' : '离线'}
          </Badge>
          {!d.enable && <Badge variant="danger">已拉黑</Badge>}
        </div>
      ),
    },
    {
      key: 'rxSpeed',
      label: '↓ 速率',
      sortable: false,
      className: 'font-mono text-xs text-right',
      render: (d) => {
        const s = speedMap.get(d.mac)
        return d.online && s ? <span className="text-[var(--color-info)]">{fmtSpeed(s.rxSpeed)}</span> : <span className="text-[var(--color-text-tertiary)]">-</span>
      },
    },
    {
      key: 'txSpeed',
      label: '↑ 速率',
      sortable: false,
      className: 'font-mono text-xs text-right',
      render: (d) => {
        const s = speedMap.get(d.mac)
        return d.online && s ? <span className="text-[var(--color-warning)]">{fmtSpeed(s.txSpeed)}</span> : <span className="text-[var(--color-text-tertiary)]">-</span>
      },
    },
    {
      key: 'connections',
      label: '连接数',
      sortable: true,
      className: 'font-mono text-xs text-right',
      render: (d) => {
        // 优先用 DeviceOnline 持久化的连接数（每分钟同步），回退到实时 speedMap
        const count = d.connections ?? speedMap.get(d.mac)?.connCount
        return d.online && count != null
          ? <a href={`/network/connections?deviceId=${d.id}`} className="hover:underline text-[var(--color-brand-500)]">{count}</a>
          : <span className="text-[var(--color-text-tertiary)]">-</span>
      },
    },
  ], [groupNameMap, refetchCurrent, speedMap, editingNameId, editingNameValue])

  return (
    <DndContext sensors={sensors} collisionDetection={pointerWithin} onDragStart={handleDragStart} onDragEnd={handleDragEnd}>
      <div className="flex h-full -m-6 max-md:-m-4">
        {/* 左侧分组面板 */}
        <aside className="w-56 shrink-0 border-r border-[var(--color-border-subtle)] bg-[var(--color-surface-1)] p-3 overflow-y-auto">
          <GroupPanel
            groups={groups}
            devices={devices}
            selectedGroupId={selectedGroupId}
            onGroupSelect={handleGroupSelect}
            onRefresh={fetchGroupsAndStats}
            groupStats={groupStats?.groups.map(g => ({ groupId: g.groupId, online: g.online, total: g.total }))}
            ungroupedStat={groupStats ? { online: groupStats.ungrouped.online, total: groupStats.ungrouped.total } : undefined}
            globalStat={groupStats ? { online: groupStats.global.online, total: groupStats.global.total } : undefined}
          />
        </aside>

        {/* 右侧设备表格 */}
        <main className="flex-1 min-w-0 p-6">
          <div className="flex items-center justify-between mb-4">
            <h1 className="text-lg font-bold text-[var(--color-text-primary)]">终端管理</h1>
            <div className="flex items-center gap-2">
              <span className="text-xs text-[var(--color-text-tertiary)]">
                拖拽设备前的 <Icon name="drag_indicator" size="xs" className="inline align-middle" /> 图标到左侧分组即可移动
              </span>
              {refreshing && (
                <span className="text-xs text-[var(--color-text-tertiary)] animate-pulse mr-2">
                  正在刷新终端数据…
                </span>
              )}
              <Button variant="soft" size="sm" onClick={fetchDataWithRefresh}>
                刷新
              </Button>
            </div>
          </div>

          {/* 在线/离线/全部 Tab 栏 */}
          <div className="flex items-center gap-1 mb-3">
            {(['online', 'offline', 'all'] as StatusTab[]).map((tab) => {
              const label = tab === 'online' ? '在线' : tab === 'offline' ? '离线' : '全部'
              const count = tab === 'online' ? statusCounts.online : tab === 'offline' ? statusCounts.offline : statusCounts.all
              return (
                <button
                  key={tab}
                  onClick={() => setStatusTab(tab)}
                  className={`
                    relative px-3 py-1.5 text-xs font-medium rounded-lg transition-colors
                    ${statusTab === tab
                      ? 'text-[color:var(--color-brand-600)] dark:text-[color:var(--color-brand-400)] bg-[color:var(--color-brand-50)]/70 dark:bg-[color:var(--color-brand-900)]/30'
                      : 'text-[var(--color-text-tertiary)] hover:text-[var(--color-text-secondary)] hover:bg-[var(--color-surface-2)]'}
                  `}
                >
                  {label}
                  <span className="ml-1 opacity-60">({count})</span>
                </button>
              )
            })}
          </div>

          <DataTable
            data={devices}
            columns={columns}
            rowKey={(d) => d.id}
            searchPlaceholder="搜索 MAC / IP / 主机名 / 别名…"
            search={search}
            onSearchChange={setSearch}
            loading={loading}
            emptyText="暂无设备数据（需在 Debian 环境运行）"
            sort={sort}
            onSortChange={setSort}
            totalCount={totalCount}
            page={page}
            onPageChange={handlePageChange}
          />
        </main>
      </div>

      {/* 拖拽覆盖层 */}
      <DragOverlay>
        {activeDevice ? (
          <div className="flex items-center gap-2 px-3 py-2 rounded-lg bg-[var(--color-surface-0)] border border-[var(--color-brand-400)] shadow-lg text-sm">
            <Icon name="drag_indicator" size="sm" className="text-[var(--color-brand-400)]" />
            <span className="font-mono text-xs">{activeDevice.mac}</span>
            <span className="text-[var(--color-text-tertiary)]">{activeDevice.name || activeDevice.hostName || activeDevice.ip}</span>
          </div>
        ) : null}
      </DragOverlay>
    </DndContext>
  )
}

// ── 可拖拽的拖拽手柄 ──

function DragHandle({ device }: { device: Device }) {
  const { attributes, listeners, setNodeRef, transform, isDragging } = useDraggable({
    id: `device-${device.id}`,
    data: { deviceId: device.id, mac: device.mac, name: device.name },
  })

  const style = transform ? { transform: CSS.Translate.toString(transform) } : undefined

  return (
    <button
      ref={setNodeRef}
      {...listeners}
      {...attributes}
      style={style}
      className={`
        flex items-center justify-center w-6 h-6 rounded cursor-grab active:cursor-grabbing
        transition-opacity hover:bg-[var(--color-surface-2)]
        ${isDragging ? 'opacity-50' : 'opacity-100'}
      `}
      title="拖拽到左侧分组移动设备"
    >
      <Icon name="drag_indicator" size="sm" className="text-[var(--color-text-tertiary)]" />
    </button>
  )
}
