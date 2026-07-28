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
import { formatRelativeTime, formatBytes } from '@/lib/utils'
import { DataTable, type DataColumn, type SortState } from '@/components/common/DataTable'
import { Icon } from '@/components/common/Icon'
import { GroupPanel } from '@/components/common/GroupPanel'
import { useDebounce } from '@/hooks/useDebounce'
import { DeviceDetailDrawer } from '@/components/devices/DeviceDetailDrawer'
import {
  getDevices,
  getDeviceGroups,
  getDeviceTraffic,
  refreshDevices,
  updateDeviceDetail,
  getDeviceGroupStats,
  blockDevice,
  unblockDevice,
  updateOuiDatabase,
  updateOuiDatabaseFromNewLife,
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
  // 详情 Drawer
  const [selectedDeviceId, setSelectedDeviceId] = useState<number | null>(null)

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

  // 自动刷新
  const [autoRefresh, setAutoRefresh] = useState(true)
  const REFRESH_INTERVALS = [5, 10, 15, 30, 60]
  const [refreshInterval, setRefreshInterval] = useState(10)

  // OUI 厂商库更新状态
  const [updatingOui, setUpdatingOui] = useState(false)
  const [updatingNewLifeOui, setUpdatingNewLifeOui] = useState(false)

  const handleOuiUpdate = useCallback(async () => {
    setUpdatingOui(true)
    try {
      const res = await updateOuiDatabase()
      if (res.success) {
        showToast('success', `厂商库更新成功，共 ${res.count} 条`)
        // 更新后刷新设备列表，Vendor 字段可能已变
        fetchDataWithRefresh()
      } else {
        showToast('error', res.message || '更新失败')
      }
    } catch {
      // request() 已自动显示 toast 错误信息
    } finally {
      setUpdatingOui(false)
    }
  }, [])

  const handleNewLifeOuiUpdate = useCallback(async () => {
    setUpdatingNewLifeOui(true)
    try {
      const res = await updateOuiDatabaseFromNewLife()
      if (res.success) {
        showToast('success', `NewLife 厂商库更新成功，共 ${res.count} 条`)
        fetchDataWithRefresh()
      } else {
        showToast('error', res.message || '更新失败')
      }
    } catch {
      // request() 已自动显示 toast 错误信息
    } finally {
      setUpdatingNewLifeOui(false)
    }
  }, [])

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

  // 标记是否已完成首次加载（用于 fetchDataWithRefresh 区分是否骨架屏）
  const hasLoadedRef = useRef(false)

  /** 服务端支持的排序字段（rxSpeed/txSpeed/connCount 为客户端计算，不发送到 API） */
  // 服务端实体属性名为 PascalCase，前端用 camelCase 发送后 XCode 无法识别含大写驼峰字段
  // 经验证仅 name/ip/hostName/online/mac 可服务端排序，rxBytes/txBytes/connections 需客户端排序
  const SERVER_SORT_KEYS = new Set(['name', 'ip', 'hostName', 'online', 'mac'])

  /** 从 API 加载设备和分组数据（服务器端分页+筛选+排序） */
  const fetchData = useCallback(async (pg: number, st: StatusTab, gid: number | null, srch: string, srt: SortState) => {
    try {
      const onlineParam = st === 'online' ? true : st === 'offline' ? false : undefined
      const groupIdParam = gid != null ? gid : undefined

      // 仅发送服务端支持的排序字段
      const serverKey = srt.key && SERVER_SORT_KEYS.has(srt.key) ? srt.key : undefined
      const resp = await getDevices(
        pg, pageSize,
        serverKey, serverKey ? srt.dir === 'desc' : undefined,
        groupIdParam, onlineParam, srch || undefined,
      )
      setDevices(resp.data ?? [])
      setTotalCount(resp.page?.totalCount ?? (resp.data ?? []).length)
      if (resp.stat) setApiStat(resp.stat as { online: number; offline: number; blocked: number; total: number })
    } catch { /* 静默 */ }
  }, [])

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
   * 全量刷新：触发 ARP 采集 + 本机注册，获取最新数据。
   * 注意：不设 loading=true 避免表格闪烁（灰块→数据），用 refreshing 文本替代。
   */
  const fetchDataWithRefresh = useCallback(async () => {
    const isInitial = !hasLoadedRef.current
    if (isInitial) { setLoading(true); hasLoadedRef.current = true }
    setRefreshing(true)

    // 先加载分组和已有数据
    await fetchGroupsAndStats()

    const s = sortRef.current
    const onlineParam = statusTab === 'online' ? true : statusTab === 'offline' ? false : undefined
    const groupIdParam = selectedGroupId != null ? selectedGroupId : undefined

    // 先加载已有数据（快速展示）
    try {
      const resp = await getDevices(1, pageSize, s.key || undefined, s.dir === 'desc', groupIdParam, onlineParam, debouncedSearch || undefined)
      setDevices(resp.data ?? [])
      setTotalCount(resp.page?.totalCount ?? (resp.data ?? []).length)
      if (resp.stat) setApiStat(resp.stat as { online: number; offline: number; blocked: number; total: number })
    } catch { /* 静默 */ }

    // 触发后台 ARP 采集 + 本机注册（后端已无等待循环，响应迅速）
    try {
      const refreshed = await refreshDevices(1, pageSize, s.key || undefined, s.dir === 'desc', groupIdParam, onlineParam, debouncedSearch || undefined)
      if (refreshed?.data) {
        setDevices(refreshed.data ?? [])
        setTotalCount(refreshed.page?.totalCount ?? refreshed.data.length)
        if (refreshed.stat) setApiStat(refreshed.stat as { online: number; offline: number; blocked: number; total: number })
      }
    } catch { /* 静默 */ }

    setRefreshing(false)
    if (isInitial) setLoading(false)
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

  // 自动刷新：autoRefresh / refreshInterval 变化时重建定时器
  useEffect(() => {
    // 首次加载
    fetchGroupsAndStats()
    fetchDataWithRefresh()
    fetchTraffic()

    const t1 = autoRefresh ? setInterval(() => {
      const f = filterRef.current
      fetchData(pageRef.current, f.statusTab, f.selectedGroupId, f.debouncedSearch, sortRef.current)
    }, refreshInterval * 1000) : null

    const t2 = setInterval(fetchTraffic, 3000)
    return () => {
      if (t1) clearInterval(t1)
      clearInterval(t2)
    }
  }, [fetchDataWithRefresh, fetchTraffic, fetchGroupsAndStats, fetchData, autoRefresh, refreshInterval])

  // 排序变化时重新拉取第 1 页数据
  useEffect(() => {
    setPage(1)
    // 客户端排序字段（rxSpeed/txSpeed/connCount）不发送到 API
    if (sort.key && SERVER_SORT_KEYS.has(sort.key)) {
      fetchData(1, statusTab, selectedGroupId, debouncedSearch, sort)
    } else if (!sort.key) {
      // 清除排序 → 重新拉取默认排序
      fetchData(1, statusTab, selectedGroupId, debouncedSearch, sort)
    }
    // 客户端排序（rxSpeed/txSpeed）在渲染层处理，无需 API 请求
  }, [sort.key, sort.dir])

  // Tab、分组、搜索（防抖后）变化时重新拉取第 1 页数据
  useEffect(() => {
    setPage(1)
    fetchData(1, statusTab, selectedGroupId, debouncedSearch, sortRef.current)
  }, [statusTab, selectedGroupId, debouncedSearch])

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

  /** 获取设备显示名：别名 > 主机名 > 厂商 > MAC */
  function deviceDisplayName(d: Device): string {
    return d.name || d.hostName || d.vendor || d.mac || '-'
  }

  // 设备种类图标映射
  const kindIconMap: Record<number, string> = {
    0: 'devices',
    1: 'phone_android',
    2: 'computer',
    3: 'tablet',
    4: 'tv',
    5: 'smart_toy',
    6: 'other_houses',
    7: 'router',
    8: 'power',
    9: 'videocam',
    10: 'light',
    11: 'sensors',
    12: 'printer',
    13: 'speaker',
    14: 'gamepad',
    15: 'watch',
    16: 'ac_unit',
    17: 'kitchen',
  }

  const columns: DataColumn<Device>[] = useMemo(() => [
    {
      key: 'drag',
      label: '',
      width: 36,
      render: (d) => <DragHandle device={d} />,
    },
    {
      key: 'name',
      label: '名称',
      sortable: true,
      width: 180,
      className: 'max-w-[180px] min-w-0 overflow-hidden',
      render: (d) => (
        <span className="inline-flex items-center gap-1.5 min-w-0 w-full">
          <Icon name={kindIconMap[d.kind ?? 0] ?? 'devices'} size="sm" className="text-[var(--color-text-tertiary)] shrink-0" />
          <span className="truncate text-sm" title={`${deviceDisplayName(d)} (${d.mac})`}>{deviceDisplayName(d)}</span>
        </span>
      ),
    },
    {
      key: 'ip',
      label: 'IP',
      sortable: true,
      className: 'font-mono text-xs',
      render: (d) => d.ip || '-',
    },
    {
      key: 'online',
      label: '状态',
      sortable: true,
      render: (d) => (
        <div className="flex items-center gap-1">
          {d.online ? (
            <Badge variant="success">在线</Badge>
          ) : (
            <span title={d.lastOnline ? `最后在线: ${formatRelativeTime(d.lastOnline)}` : '未曾在线'}>
              <Badge variant="default">离线</Badge>
            </span>
          )}
          {!d.enable && <Badge variant="danger">已拉黑</Badge>}
        </div>
      ),
    },
    {
      key: 'rxSpeed',
      label: '↓ 速率',
      sortable: true,
      width: 96,
      className: 'font-mono text-xs text-right',
      render: (d) => {
        const s = (d as unknown as Record<string, number>).rxSpeed ?? speedMap.get(d.mac)?.rxSpeed
        return d.online && s ? <span className="text-[var(--color-info)]">{fmtSpeed(s)}</span> : <span className="text-[var(--color-text-tertiary)]">-</span>
      },
    },
    {
      key: 'txSpeed',
      label: '↑ 速率',
      sortable: true,
      width: 96,
      className: 'font-mono text-xs text-right',
      render: (d) => {
        const s = (d as unknown as Record<string, number>).txSpeed ?? speedMap.get(d.mac)?.txSpeed
        return d.online && s ? <span className="text-[var(--color-warning)]">{fmtSpeed(s)}</span> : <span className="text-[var(--color-text-tertiary)]">-</span>
      },
    },
    {
      key: 'connections',
      label: '连接',
      sortable: true,
      width: 64,
      className: 'font-mono text-xs text-right',
      render: (d) => {
        const count = d.connections ?? (d as unknown as Record<string, number>).connCount ?? speedMap.get(d.mac)?.connCount
        return d.online && count != null
          ? <a href={`/network/connections?deviceId=${d.id}`} className="hover:underline text-[var(--color-brand-500)]">{count}</a>
          : <span className="text-[var(--color-text-tertiary)]">-</span>
      },
    },
    {
      key: 'rxBytes',
      label: '今日↓',
      sortable: true,
      width: 80,
      className: 'font-mono text-xs text-right',
      render: (d) => d.online && d.rxBytes != null
        ? <span className="text-[var(--color-info)]">{formatBytes(d.rxBytes)}</span>
        : <span className="text-[var(--color-text-tertiary)]">-</span>,
    },
    {
      key: 'txBytes',
      label: '今日↑',
      sortable: true,
      width: 80,
      className: 'font-mono text-xs text-right',
      render: (d) => d.online && d.txBytes != null
        ? <span className="text-[var(--color-warning)]">{formatBytes(d.txBytes)}</span>
        : <span className="text-[var(--color-text-tertiary)]">-</span>,
    },
    {
      key: 'actions',
      label: '',
      width: 80,
      className: 'text-center',
      render: (d) => (
        <div className="flex items-center justify-center gap-0.5">
          <button
            onClick={async () => {
              try {
                if (d.enable) { await blockDevice(d.mac); showToast('success', `已拉黑 ${d.name || d.hostName || d.mac}`) }
                else { await unblockDevice(d.mac); showToast('success', `已解封 ${d.name || d.hostName || d.mac}`) }
                const f = filterRef.current
                fetchData(pageRef.current, f.statusTab, f.selectedGroupId, f.debouncedSearch, sortRef.current)
              } catch { showToast('error', '操作失败') }
            }}
            className="inline-flex items-center justify-center w-7 h-7 rounded-lg text-[var(--color-text-tertiary)] hover:text-[var(--color-danger)] hover:bg-[var(--color-surface-2)] transition-colors focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-[color:var(--color-brand-500)]/40"
            title={d.enable ? '拉黑设备（阻断上网）' : '解封设备（恢复上网）'}
          >
            <Icon name={d.enable ? 'block' : 'check_circle'} size="sm" />
          </button>
          <button
            onClick={() => setSelectedDeviceId(d.id)}
            className="inline-flex items-center justify-center w-7 h-7 rounded-lg text-[var(--color-text-tertiary)] hover:text-[var(--color-brand-500)] hover:bg-[var(--color-surface-2)] transition-colors focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-[color:var(--color-brand-500)]/40"
            title="查看/编辑设备详情"
          >
            <Icon name="info" size="sm" />
          </button>
        </div>
      ),
    },
  ], [speedMap])

  // 分组面板折叠（桌面端可手动收起，移动端自动隐藏）
  const [sidebarCollapsed, setSidebarCollapsed] = useState(false)
  const [showMobileGroups, setShowMobileGroups] = useState(false)

  // 当前选中的分组名（用于移动端显示）
  const currentGroupName = useMemo(() => {
    if (selectedGroupId == null) return '全部设备'
    if (selectedGroupId === 0) return '未分组'
    const g = groups.find(g => g.id === selectedGroupId)
    return g?.name ?? '全部设备'
  }, [selectedGroupId, groups])

  return (
    <DndContext sensors={sensors} collisionDetection={pointerWithin} onDragStart={handleDragStart} onDragEnd={handleDragEnd}>
      <div className="flex h-full -m-6 max-md:-m-4">
        {/* 左侧分组面板 - 桌面端可收起 */}
        {(!sidebarCollapsed) && (
          <aside className="hidden md:flex flex-col w-56 shrink-0 border-r border-[var(--color-border-subtle)] bg-[var(--color-surface-1)] overflow-y-auto">
            <div className="flex items-center justify-between p-2 pb-0">
              <span className="text-xs font-semibold text-[var(--color-text-tertiary)] tracking-wider uppercase px-1">分组</span>
              <button
                onClick={() => setSidebarCollapsed(true)}
                className="inline-flex items-center justify-center w-6 h-6 rounded-lg text-[var(--color-text-tertiary)] hover:text-[var(--color-text-secondary)] hover:bg-[var(--color-surface-2)] transition-colors"
                title="收起分组面板"
              >
                <Icon name="chevron_left" size="sm" />
              </button>
            </div>
            <div className="p-3 pt-2 flex-1 overflow-y-auto">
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
            </div>
          </aside>
        )}
        {/* 收起后展开按钮 */}
        {sidebarCollapsed && (
          <button
            onClick={() => setSidebarCollapsed(false)}
            className="hidden md:inline-flex items-center justify-center w-6 shrink-0 border-r border-[var(--color-border-subtle)] bg-[var(--color-surface-1)] text-[var(--color-text-tertiary)] hover:text-[var(--color-text-secondary)] transition-colors"
            title="展开分组面板"
          >
            <Icon name="chevron_right" size="sm" />
          </button>
        )}

        {/* 右侧设备表格 */}
        <main className="flex-1 min-w-0 p-4 md:p-6">
          <div className="flex items-center justify-between mb-3 gap-2 flex-wrap">
            <h1 className="text-lg font-bold text-[var(--color-text-primary)]">终端管理</h1>
            <div className="flex items-center gap-2 flex-wrap">
              {/* 移动端：分组选择器 */}
              <div className="md:hidden relative">
                <button
                  onClick={() => setShowMobileGroups(v => !v)}
                  className="flex items-center gap-1 px-2.5 py-1.5 text-xs rounded-lg border border-[var(--color-border-subtle)] bg-[var(--color-surface-1)] text-[var(--color-text-secondary)] whitespace-nowrap"
                >
                  <Icon name="folder" size="xs" />
                  {currentGroupName}
                  <Icon name={showMobileGroups ? 'expand_less' : 'expand_more'} size="xs" />
                </button>
                {showMobileGroups && (
                  <>
                    <div className="fixed inset-0 z-10" onClick={() => setShowMobileGroups(false)} />
                    <div className="absolute right-0 top-full mt-1 z-20 w-44 rounded-xl border border-[var(--color-border-subtle)] bg-[var(--color-surface-0)] shadow-xl p-1.5 max-h-64 overflow-y-auto">
                      <button
                        onClick={() => { handleGroupSelect(null); setShowMobileGroups(false) }}
                        className={`w-full text-left px-2.5 py-1.5 text-xs rounded-lg ${selectedGroupId == null ? 'bg-[var(--color-brand-50)] dark:bg-[var(--color-brand-900)]/30 text-brand' : 'text-[var(--color-text-secondary)] hover:bg-[var(--color-surface-2)]'}`}
                      >
                        <Icon name="devices" size="xs" className="mr-1.5" />全部设备
                      </button>
                      <button
                        onClick={() => { handleGroupSelect(0); setShowMobileGroups(false) }}
                        className={`w-full text-left px-2.5 py-1.5 text-xs rounded-lg ${selectedGroupId === 0 ? 'bg-[var(--color-brand-50)] dark:bg-[var(--color-brand-900)]/30 text-brand' : 'text-[var(--color-text-secondary)] hover:bg-[var(--color-surface-2)]'}`}
                      >
                        <Icon name="device_unknown" size="xs" className="mr-1.5" />未分组
                      </button>
                      {groups.map(g => (
                        <button
                          key={g.id}
                          onClick={() => { handleGroupSelect(g.id); setShowMobileGroups(false) }}
                          className={`w-full text-left px-2.5 py-1.5 text-xs rounded-lg ${selectedGroupId === g.id ? 'bg-[var(--color-brand-50)] dark:bg-[var(--color-brand-900)]/30 text-brand' : 'text-[var(--color-text-secondary)] hover:bg-[var(--color-surface-2)]'}`}
                        >
                          <Icon name="folder" size="xs" className="mr-1.5" />{g.name}
                        </button>
                      ))}
                    </div>
                  </>
                )}
              </div>

              {/* 自动刷新控制 */}
              <div className="flex items-center gap-1.5 px-2 py-1 rounded-lg bg-[var(--color-surface-1)] border border-[var(--color-border-subtle)]">
                <button
                  onClick={() => setAutoRefresh(v => !v)}
                  className={`relative inline-flex items-center h-4 w-7 shrink-0 rounded-full transition-colors ${autoRefresh ? 'bg-[color:var(--color-brand-500)]' : 'bg-[var(--color-surface-3)]'}`}
                >
                  <span className={`pointer-events-none absolute inline-block h-3 w-3 rounded-full bg-white shadow-sm transition-all ${autoRefresh ? 'left-[14px]' : 'left-0.5'}`} />
                </button>
                <span className="text-xs text-[var(--color-text-tertiary)] whitespace-nowrap">自动</span>
                <select
                  value={refreshInterval}
                  onChange={e => setRefreshInterval(Number(e.target.value))}
                  disabled={!autoRefresh}
                  className="text-xs bg-transparent text-[var(--color-text-secondary)] border-0 outline-none focus:ring-0 cursor-pointer disabled:opacity-40 appearance-none"
                >
                  {REFRESH_INTERVALS.map(sec => (
                    <option key={sec} value={sec}>{sec}s</option>
                  ))}
                </select>
              </div>

              {refreshing && (
                <span className="text-xs text-[var(--color-text-tertiary)] animate-pulse">
                  刷新中…
                </span>
              )}
              <Button variant="soft" size="sm" onClick={handleOuiUpdate} disabled={updatingOui}>
                {updatingOui ? '更新中…' : '厂商库(IEEE)'}
              </Button>
              <Button variant="soft" size="sm" onClick={handleNewLifeOuiUpdate} disabled={updatingNewLifeOui}>
                {updatingNewLifeOui ? '更新中…' : '厂商库(NewLife)'}
              </Button>
              <Button variant="soft" size="sm" onClick={fetchDataWithRefresh}>
                刷新
              </Button>
            </div>
          </div>

          {/* 在线/离线/全部 Tab 栏 + 搜索框（同行） */}
          <div className="flex items-center gap-2 mb-3 flex-wrap">
            <div className="flex items-center gap-1">
              {(['online', 'offline', 'all'] as StatusTab[]).map((tab) => {
                const label = tab === 'online' ? '在线' : tab === 'offline' ? '离线' : '全部'
                const count = tab === 'online' ? statusCounts.online : tab === 'offline' ? statusCounts.offline : statusCounts.all
                return (
                  <button
                    key={tab}
                    onClick={() => setStatusTab(tab)}
                    className={`
                      relative px-2.5 py-1.5 text-xs font-medium rounded-lg transition-colors whitespace-nowrap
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
            <div className="relative flex-1 min-w-[160px] max-w-xs">
              <Icon name="search" size="sm" className="absolute left-2.5 top-1/2 -translate-y-1/2 text-[var(--color-text-tertiary)]" />
              <input
                type="text"
                value={search}
                onChange={e => { setSearch(e.target.value); setPage(1) }}
                placeholder="搜索 MAC / IP / 名称…"
                className="w-full pl-8 pr-7 py-1.5 text-xs rounded-lg border border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-[var(--color-text-primary)] placeholder:text-[var(--color-text-tertiary)] focus:outline-none focus:ring-2 focus:ring-[color:var(--color-brand-500)]/40"
              />
              {search && (
                <button
                  onClick={() => { setSearch(''); setPage(1) }}
                  className="absolute right-1.5 top-1/2 -translate-y-1/2 text-[var(--color-text-tertiary)] hover:text-[var(--color-text-primary)]"
                >
                  <Icon name="close" size="xs" />
                </button>
              )}
            </div>
          </div>

          {/* 注入实时速率/连接数到设备对象，使 rxSpeed/txSpeed 列可排序 */}
          <DataTable
            data={(() => {
              let list = (devices ?? []).map(d => ({
                ...d,
                rxSpeed: speedMap.get(d.mac)?.rxSpeed ?? 0,
                txSpeed: speedMap.get(d.mac)?.txSpeed ?? 0,
                connCount: speedMap.get(d.mac)?.connCount ?? 0,
              })) as unknown as Device[]
              // 客户端排序（仅对非服务端字段）
              if (sort.key && !SERVER_SORT_KEYS.has(sort.key) && sort.dir) {
                list = [...list].sort((a, b) => {
                  const va = (a as unknown as Record<string, unknown>)[sort.key]
                  const vb = (b as unknown as Record<string, unknown>)[sort.key]
                  if (va == null && vb == null) return 0
                  if (va == null) return 1
                  if (vb == null) return -1
                  const cmp = va < vb ? -1 : va > vb ? 1 : 0
                  return sort.dir === 'asc' ? cmp : -cmp
                })
              }
              return list
            })()}
            columns={columns}
            rowKey={(d) => d.id}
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

      {/* 设备详情 Drawer */}
      <DeviceDetailDrawer
        deviceId={selectedDeviceId}
        onClose={() => setSelectedDeviceId(null)}
        onSaved={() => {
          const f = filterRef.current
          fetchData(pageRef.current, f.statusTab, f.selectedGroupId, f.debouncedSearch, sortRef.current)
          fetchGroupsAndStats()
        }}
      />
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
