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
import {
  getDevices,
  getDeviceGroups,
  getDeviceTraffic,
  refreshDevices,
  updateDeviceDetail,
  updateName,
  type Device,
  type DeviceGroup,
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

  // 服务器端排序状态
  const [sort, setSort] = useState<SortState>({ key: '', dir: null })

  // 服务器端分页
  const [page, setPage] = useState(1)
  const [totalCount, setTotalCount] = useState(0)
  const pageSize = 20

  const handleGroupSelect = useCallback((groupId: number | null) => {
    setSelectedGroupId(groupId)
  }, [])

  // 指针传感器：5px 移动阈值防止误触
  const sensors = useSensors(
    useSensor(PointerSensor, { activationConstraint: { distance: 5 } })
  )

  // 保存排序与分页引用于异步回调，不触发 useCallback 重建
  const pageRef = useRef(page)
  pageRef.current = page
  const sortRef = useRef(sort)
  sortRef.current = sort

  /** 估算总记录数：服务端 totalCount 为 0 时用启发式回退 */
  const estimateTotal = (tc: number, dataLen: number, pg: number) =>
    tc > 0 ? tc
      : dataLen === pageSize ? pg * pageSize + 1
      : (pg - 1) * pageSize + dataLen

  /** 从 API 加载设备和分组数据（服务器端分页） */
  const fetchData = useCallback(async (pg?: number) => {
    const p = pg ?? pageRef.current
    const s = sortRef.current
    try {
      const [resp, grps] = await Promise.all([
        getDevices(p, pageSize, s.key || undefined, s.dir === 'desc'),
        getDeviceGroups(),
      ])
      setDevices(resp.data)
      setTotalCount(estimateTotal(resp.page?.totalCount ?? 0, resp.data.length, p))
      setGroups(grps.data)
    } catch { /* 静默 */ }
  }, [])

  /**
   * 全量刷新：触发 ARP 采集 + 本机注册，等待 ~1000ms 获取最新数据。
   * - 1000ms 内完成 → 直接展示最新数据
   * - 超时 → 展示已有缓存数据，后台静默继续刷新
   */
  const fetchDataWithRefresh = useCallback(async () => {
    setLoading(true)

    // 先加载已有数据（快速展示）
    try {
      const [resp, grps] = await Promise.all([
        getDevices(1, pageSize, sortRef.current.key || undefined, sortRef.current.dir === 'desc'),
        getDeviceGroups(),
      ])
      setDevices(resp.data)
      setTotalCount(estimateTotal(resp.page?.totalCount ?? 0, resp.data.length, 1))
      setGroups(grps.data)
    } catch { /* 静默 */ }
    setPage(1)

    // 触发后台 ARP 采集 + 本机注册，最多等 1200ms
    setRefreshing(true)
    try {
      const timeout = new Promise<null>((resolve) => setTimeout(() => resolve(null), 1200))
      const refreshed = await Promise.race([refreshDevices(1, pageSize, sortRef.current.key || undefined, sortRef.current.dir === 'desc'), timeout])

      if (refreshed) {
        // 刷新在超时前完成 → 直接展示最新数据
        setDevices(refreshed.data)
        setTotalCount(estimateTotal(refreshed.page?.totalCount ?? 0, refreshed.data.length, 1))
      }
      // 超时：已有数据已在前面设置，后台继续刷新
    } catch { /* 静默 */ }

    setRefreshing(false)
    setLoading(false)
  }, [])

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
    fetchData(newPage)
  }, [fetchData])

  // 轮询引用，确保定时器始终调用最新的 fetchData
  const fetchDataRef = useRef(fetchData)
  fetchDataRef.current = fetchData

  useEffect(() => {
    // 首次加载：触发全量刷新（ARP 采集 + 本机注册 + ~1000ms 等待）
    fetchDataWithRefresh()
    // 定时轮训：仅读取已有数据（不触发采集）
    const t1 = setInterval(() => fetchDataRef.current(pageRef.current), 10000)
    const t2 = setInterval(fetchTraffic, 3000)
    fetchTraffic()
    return () => { clearInterval(t1); clearInterval(t2) }
  }, [fetchDataWithRefresh, fetchTraffic])

  // 排序变化时重新拉取第 1 页数据（不触发 ARP 刷新）
  useEffect(() => {
    setPage(1)
    if (sort.key) fetchData(1)
  }, [sort.key, sort.dir])

  // 分组名称映射
  const groupNameMap = useMemo(() => {
    const map = new Map<number, string>()
    for (const g of groups) map.set(g.id, g.name)
    return map
  }, [groups])

  // 筛选或分组变化时重置页码
  useEffect(() => {
    setPage(1)
  }, [statusTab, selectedGroupId])

  // 各状态设备计数（在线/离线来自当前页统计；总数来自服务端 totalCount）
  const statusCounts = useMemo(() => {
    let online = 0, offline = 0, blocked = 0
    for (const d of devices) {
      if (!d.enable) blocked++
      else if (d.online) online++
      else offline++
    }
    return { online, offline, all: totalCount }
  }, [devices, totalCount])

  // 按当前 tab + 分组过滤设备
  const filteredDevices = useMemo(() => {
    let list = devices
    // 按在线/离线分类
    switch (statusTab) {
      case 'online':
        list = list.filter((d) => d.online && d.enable)
        break
      case 'offline':
        list = list.filter((d) => !d.online && d.enable)
        break
    }
    // 按分组过滤
    if (selectedGroupId != null) {
      list = list.filter((d) => {
        const gid = d.groupID ?? 0
        return selectedGroupId === 0 ? gid === 0 : gid === selectedGroupId
      })
    }
    return list
  }, [devices, statusTab, selectedGroupId])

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
      await fetchData()
    } catch {
      showToast('error', '移动失败')
    }
  }, [fetchData])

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
                      .then(() => { setEditingNameId(null); fetchData() })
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
          {d.groupID != null && d.groupID > 0 ? (groupNameMap.get(d.groupID) ?? '-') : '未分组'}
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
              .then(() => fetchData())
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
  ], [groupNameMap, fetchData, speedMap, editingNameId, editingNameValue])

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
            onRefresh={fetchData}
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
            data={filteredDevices}
            columns={columns}
            rowKey={(d) => d.id}
            searchFields={['mac', 'ip', 'hostName', 'name']}
            searchPlaceholder="搜索 MAC / IP / 主机名 / 别名…"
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
