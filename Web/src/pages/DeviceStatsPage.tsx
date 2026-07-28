import { useEffect, useState, useRef, useCallback, useMemo } from 'react'
import * as echarts from 'echarts'
import { getDeviceStats, getDeviceStatsDetail, getDeviceGroups, getDevices, getMembers, type DeviceStatSeries, type DeviceStatDetailRecord, type DeviceGroup, type Member } from '@/lib/api'
import { formatBytes } from '@/lib/utils'
import { Skeleton, DataTable, type DataColumn } from '@/components/common'
import { Icon } from '@/components/common/Icon'

type Range = 'today' | '7d' | '30d'
type Granularity = 'auto' | 'minute' | 'hour' | 'day'

const RANGE_OPTIONS: { value: Range; label: String }[] = [
  { value: 'today', label: '今天' },
  { value: '7d', label: '近 7 天' },
  { value: '30d', label: '近 30 天' },
]

const GRANULARITY_OPTIONS: { value: Granularity; label: String }[] = [
  { value: 'auto', label: '自动' },
  { value: 'minute', label: '分钟' },
  { value: 'hour', label: '小时' },
  { value: 'day', label: '天' },
]

// 判断当前粒度是否分钟级（含 connCount 等字段）
function isMinuteGran(gran: Granularity, range: Range): boolean {
  if (gran === 'minute') return true
  if (gran !== 'auto') return false
  return range === 'today'
}

export function DeviceStatsPage() {
  const [series, setSeries] = useState<DeviceStatSeries[]>([])
  const [loading, setLoading] = useState(true)
  const [groups, setGroups] = useState<DeviceGroup[]>([])
  const [members, setMembers] = useState<Member[]>([])
  const [allDevices, setAllDevices] = useState<{ id: number; name: string }[]>([])

  // 筛选条件（图表共用）
  const [range, setRange] = useState<Range>('today')
  const [granularity, setGranularity] = useState<Granularity>('auto')
  const [deviceId, setDeviceId] = useState<number | undefined>(undefined)
  const [groupId, setGroupId] = useState<number | undefined>(undefined)
  const [memberId, setMemberId] = useState<number | undefined>(undefined)

  // 明细表格分页/排序/搜索
  const [detailPage, setDetailPage] = useState(1)
  const [detailPageSize] = useState(20)
  const [detailSort, setDetailSort] = useState<{ key: string; dir: 'asc' | 'desc' | null }>({ key: 'time', dir: 'desc' })
  const [detailSearch, setDetailSearch] = useState('')
  const [detailData, setDetailData] = useState<DeviceStatDetailRecord[]>([])
  const [detailTotal, setDetailTotal] = useState(0)
  const [detailLoading, setDetailLoading] = useState(false)

  const chartRef = useRef<HTMLDivElement>(null)
  const chartInstance = useRef<echarts.ECharts | null>(null)

  // 加载辅助数据（分组/成员/设备列表）
  useEffect(() => {
    Promise.all([
      getDeviceGroups(),
      getMembers(),
      getDevices(1, 200, undefined, undefined, undefined, undefined, undefined),
    ])
      .then(([grpRes, memRes, devRes]) => {
        setGroups(grpRes.data)
        setMembers(memRes.data)
        setAllDevices((devRes.data ?? []).map((d: { id: number; name?: string; hostName?: string; mac?: string }) => ({
          id: d.id,
          name: d.name || d.hostName || d.mac || `设备#${d.id}`,
        })))
      })
      .catch(() => {})
  }, [])

  // 加载图表流量数据
  const fetchData = useCallback(async () => {
    setLoading(true)
    try {
      const data = await getDeviceStats({ deviceId, groupId, memberId, range, granularity })
      setSeries(data ?? [])
    } catch {
      setSeries([])
    } finally {
      setLoading(false)
    }
  }, [deviceId, groupId, memberId, range, granularity])

  useEffect(() => {
    fetchData()
  }, [fetchData])

  // 明细表格数据加载（服务端分页/排序/搜索）
  const fetchDetail = useCallback(async () => {
    setDetailLoading(true)
    try {
      const resp = await getDeviceStatsDetail({
        deviceId, groupId, memberId, range, granularity,
        pageIndex: detailPage,
        pageSize: detailPageSize,
        sort: detailSort.dir ? detailSort.key : undefined,
        desc: detailSort.dir === 'desc' || undefined,
        search: detailSearch || undefined,
      })
      setDetailData(resp.data ?? [])
      setDetailTotal(resp.page?.totalCount ?? 0)
    } catch {
      setDetailData([])
      setDetailTotal(0)
    } finally {
      setDetailLoading(false)
    }
  }, [deviceId, groupId, memberId, range, granularity, detailPage, detailPageSize, detailSort, detailSearch])

  // 当筛选条件变化时重置到第一页并重新加载明细
  useEffect(() => {
    setDetailPage(1)
  }, [deviceId, groupId, memberId, range, granularity, detailSearch])

  useEffect(() => {
    fetchDetail()
  }, [fetchDetail])

  // 渲染 ECharts
  useEffect(() => {
    if (!chartRef.current || series.length === 0) return

    if (chartInstance.current) chartInstance.current.dispose()
    const chart = echarts.init(chartRef.current)
    chartInstance.current = chart

    const legendData: String[] = []
    const seriesConfig: echarts.SeriesOption[] = []

    const colorPalette = ['#60A5FA', '#34D399', '#F87171', '#FBBF24', '#A78BFA', '#FB923C', '#E879F9', '#2DD4BF']
    let colorIdx = 0

    for (const s of series) {
      // 跳过全部为 0 的设备（下行和上行都无流量）
      const allZero = s.data.every(p => (p.rxBytes ?? 0) === 0 && (p.txBytes ?? 0) === 0)
      if (allZero) continue

      const rxColor = colorPalette[colorIdx % colorPalette.length]
      const txColor = adjustColor(rxColor, -30)
      colorIdx++

      legendData.push(`${s.deviceName} ↓ 下行`)
      legendData.push(`${s.deviceName} ↑ 上行`)

      seriesConfig.push({
        name: `${s.deviceName} ↓ 下行`,
        type: 'line',
        smooth: true,
        symbol: 'none',
        sampling: 'lttb',
        lineStyle: { width: 2 },
        itemStyle: { color: rxColor },
        data: s.data.map(p => ({ value: [p.time, p.rxBytes] })),
      })

      seriesConfig.push({
        name: `${s.deviceName} ↑ 上行`,
        type: 'line',
        smooth: true,
        symbol: 'none',
        sampling: 'lttb',
        lineStyle: { width: 2, type: 'dashed' },
        itemStyle: { color: txColor },
        data: s.data.map(p => ({ value: [p.time, p.txBytes] })),
      })
    }

    chart.setOption({
      tooltip: {
        trigger: 'axis',
        backgroundColor: 'var(--color-surface-0)',
        borderColor: 'var(--color-border-subtle)',
        textStyle: { color: 'var(--color-text-primary)', fontSize: 12 },
        formatter: (params: { seriesName: String; value: String[]; color: String }[]) => {
          if (!params || params.length === 0) return ''
          const time = params[0].value[0]
          let html = `<div style="font-weight:600;margin-bottom:6px">${time}</div>`
          for (const p of params) {
            const val = Number(p.value[1])
            html += `<div style="display:flex;justify-content:space-between;gap:16px">
              <span><span style="display:inline-block;width:8px;height:8px;border-radius:50%;background:${p.color};margin-right:4px"></span>${p.seriesName}</span>
              <span style="font-weight:500;font-family:monospace">${formatBytes(val)}</span>
            </div>`
          }
          return html
        },
      },
      legend: {
        data: legendData,
        bottom: 0,
        type: 'scroll',
        textStyle: { color: 'var(--color-text-secondary)', fontSize: 11 },
      },
      grid: { left: 60, right: 20, top: 20, bottom: 50 },
      xAxis: {
        type: 'category',
        axisLabel: { color: 'var(--color-text-secondary)', fontSize: 11 },
        axisLine: { lineStyle: { color: 'var(--color-border-subtle)' } },
        splitLine: { show: false },
      },
      yAxis: {
        type: 'value',
        name: '流量',
        axisLabel: {
          color: 'var(--color-text-tertiary)',
          fontSize: 10,
          formatter: (v: number) => formatBytes(v),
        },
        splitLine: { lineStyle: { color: 'var(--color-border-subtle)', type: 'dashed' } },
      },
      series: seriesConfig,
    })

    const handleResize = () => chart.resize()
    window.addEventListener('resize', handleResize)
    return () => {
      window.removeEventListener('resize', handleResize)
      chart.dispose()
    }
  }, [series])

  // 主题变化时重置图表
  useEffect(() => {
    const observer = new MutationObserver(() => {
      if (chartInstance.current) {
        chartInstance.current.dispose()
        chartInstance.current = null
        if (chartRef.current && series.length > 0) {
          const chart = echarts.init(chartRef.current)
          chartInstance.current = chart
        }
      }
    })
    observer.observe(document.documentElement, { attributes: true, attributeFilter: ['class'] })
    return () => observer.disconnect()
  }, [series.length])

  // 明细表格列定义
  const isMinute = useMemo(() => isMinuteGran(granularity, range), [granularity, range])
  const isDay = useMemo(() => {
    if (granularity === 'day') return true
    if (granularity !== 'auto') return false
    return range === '7d' || range === '30d'
  }, [granularity, range])

  const columns: DataColumn<DeviceStatDetailRecord>[] = useMemo(() => [
    {
      key: 'deviceName',
      label: '设备',
      sortable: true,
      className: 'max-w-[160px] min-w-0 overflow-hidden',
      render: (d) => (
        <span className="truncate block text-sm" title={d.deviceName}>{d.deviceName}</span>
      ),
    },
    {
      key: 'time',
      label: '时间',
      sortable: true,
      className: 'font-mono text-xs whitespace-nowrap',
    },
    {
      key: 'rxBytes',
      label: '↓ 下行',
      sortable: true,
      className: 'font-mono text-xs text-right',
      render: (d) => <span className="text-[var(--color-info)]">{formatBytes(d.rxBytes)}</span>,
    },
    {
      key: 'txBytes',
      label: '↑ 上行',
      sortable: true,
      className: 'font-mono text-xs text-right',
      render: (d) => <span className="text-[var(--color-warning)]">{formatBytes(d.txBytes)}</span>,
    },
    ...(isMinute ? [{
      key: 'connCount' as const,
      label: '连接数',
      sortable: true,
      className: 'font-mono text-xs text-right' as const,
      render: (d: DeviceStatDetailRecord) => <span>{d.connCount ?? '-'}</span>,
    }] : isDay ? [{
      key: 'totalConns' as const,
      label: '总连接',
      sortable: true,
      className: 'font-mono text-xs text-right' as const,
      render: (d: DeviceStatDetailRecord) => <span>{d.totalConns ?? '-'}</span>,
    }] : [{
      key: 'connCountMax' as const,
      label: '最大连接',
      sortable: true,
      className: 'font-mono text-xs text-right' as const,
      render: (d: DeviceStatDetailRecord) => <span>{d.connCountMax ?? '-'}</span>,
    }]),
    {
      key: 'rxBytesMax',
      label: '↓ 峰值',
      sortable: true,
      className: 'font-mono text-xs text-right',
      render: (d) => <span className="text-[var(--color-text-tertiary)]">{formatBytes(d.rxBytesMax ?? 0)}</span>,
    },
    {
      key: 'txBytesMax',
      label: '↑ 峰值',
      sortable: true,
      className: 'font-mono text-xs text-right',
      render: (d) => <span className="text-[var(--color-text-tertiary)]">{formatBytes(d.txBytesMax ?? 0)}</span>,
    },
    ...(isMinute ? [{
      key: 'ip' as const,
      label: 'IP',
      sortable: false,
      className: 'font-mono text-xs' as const,
      render: (d: DeviceStatDetailRecord) => <span className="text-[var(--color-text-tertiary)]">{d.ip ?? '-'}</span>,
    }] : []),
  ], [isMinute, isDay])

  return (
    <div>
      <h1 className="text-lg font-bold text-[var(--color-text-primary)] mb-4">设备流量统计</h1>

      {/* 筛选栏 */}
      <div className="glass-panel p-4 mb-4">
        <div className="flex flex-wrap items-end gap-3">
          <div className="flex items-center gap-1 bg-[var(--color-surface-1)] rounded-lg p-0.5">
            {RANGE_OPTIONS.map((opt) => (
              <button
                key={opt.value}
                onClick={() => setRange(opt.value)}
                className={`px-3 py-1.5 text-xs font-medium rounded-md transition-colors ${
                  range === opt.value
                    ? 'bg-[var(--color-brand-500)] text-white shadow-sm'
                    : 'text-[var(--color-text-tertiary)] hover:text-[var(--color-text-secondary)]'
                }`}
              >
                {opt.label}
              </button>
            ))}
          </div>

          <div className="w-px h-6 bg-[var(--color-border-subtle)]" />

          <div className="flex items-center gap-2">
            <label className="text-xs text-[var(--color-text-tertiary)]">粒度</label>
            <div className="flex items-center gap-1 bg-[var(--color-surface-1)] rounded-lg p-0.5">
              {GRANULARITY_OPTIONS.map((opt) => (
                <button
                  key={opt.value}
                  onClick={() => setGranularity(opt.value)}
                  className={`px-2.5 py-1 text-xs font-medium rounded-md transition-colors ${
                    granularity === opt.value
                      ? 'bg-[var(--color-brand-500)] text-white shadow-sm'
                      : 'text-[var(--color-text-tertiary)] hover:text-[var(--color-text-secondary)]'
                  }`}
                >
                  {opt.label}
                </button>
              ))}
            </div>
          </div>

          <div className="w-px h-6 bg-[var(--color-border-subtle)]" />

          <div className="flex items-center gap-2">
            <label className="text-xs text-[var(--color-text-tertiary)]">设备</label>
            <select
              value={deviceId ?? ''}
              onChange={(e) => setDeviceId(e.target.value ? Number(e.target.value) : undefined)}
              className="text-xs px-2 py-1.5 rounded-lg border border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-[var(--color-text-primary)] focus:outline-none focus:ring-2 focus:ring-[color:var(--color-brand-500)]/40"
            >
              <option value="">全部设备</option>
              {allDevices.map((d) => (
                <option key={d.id} value={d.id}>{d.name}</option>
              ))}
            </select>
          </div>

          <div className="flex items-center gap-2">
            <label className="text-xs text-[var(--color-text-tertiary)]">分组</label>
            <select
              value={groupId ?? ''}
              onChange={(e) => setGroupId(e.target.value ? Number(e.target.value) : undefined)}
              className="text-xs px-2 py-1.5 rounded-lg border border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-[var(--color-text-primary)] focus:outline-none focus:ring-2 focus:ring-[color:var(--color-brand-500)]/40"
            >
              <option value="">全部分组</option>
              {groups.map((g) => (
                <option key={g.id} value={g.id}>{g.name}</option>
              ))}
            </select>
          </div>

          <div className="flex items-center gap-2">
            <label className="text-xs text-[var(--color-text-tertiary)]">成员</label>
            <select
              value={memberId ?? ''}
              onChange={(e) => setMemberId(e.target.value ? Number(e.target.value) : undefined)}
              className="text-xs px-2 py-1.5 rounded-lg border border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-[var(--color-text-primary)] focus:outline-none focus:ring-2 focus:ring-[color:var(--color-brand-500)]/40"
            >
              <option value="">全部成员</option>
              {members.map((m) => (
                <option key={m.id} value={m.id}>{m.displayName || m.name}</option>
              ))}
            </select>
          </div>
        </div>
      </div>

      {/* 图表 */}
      {loading ? (
        <Skeleton variant="chart" />
      ) : series.length === 0 ? (
        <div className="glass-panel p-8 text-center text-[var(--color-text-tertiary)] text-sm">
          暂无流量统计数据。需要 Linux 环境且 StatCollector 运行中。
        </div>
      ) : (
        <div className="glass-panel p-5 mb-6">
          <div ref={chartRef} className="w-full" style={{ height: 400 }} />
        </div>
      )}

      {/* 数据明细表格（服务端分页/排序/搜索） */}
      {series.length > 0 && (
        <div className="glass-panel p-5">
          <h2 className="text-sm font-semibold text-[var(--color-text-primary)] mb-3 flex items-center gap-2">
            <Icon name="table" size="sm" />
            数据明细
          </h2>
          <DataTable
            columns={columns}
            data={detailData}
            loading={detailLoading}
            rowKey={(d) => `${d.deviceId}-${d.time}`}
            sort={detailSort}
            onSortChange={(s) => { setDetailSort(s); setDetailPage(1) }}
            totalCount={detailTotal}
            page={detailPage}
            onPageChange={setDetailPage}
            pageSize={detailPageSize}
            search={detailSearch}
            onSearchChange={(s) => { setDetailSearch(s); setDetailPage(1) }}
            searchPlaceholder="搜索设备名…"
            emptyText="暂无明细数据"
          />
        </div>
      )}
    </div>
  )
}

/** 简单颜色调暗（用于区分同一设备的上下行） */
function adjustColor(hex: string, amount: number): string {
  const num = parseInt(hex.replace('#', ''), 16)
  const r = Math.max(0, Math.min(255, ((num >> 16) & 0xFF) + amount))
  const g = Math.max(0, Math.min(255, ((num >> 8) & 0xFF) + amount))
  const b = Math.max(0, Math.min(255, (num & 0xFF) + amount))
  return `#${((r << 16) | (g << 8) | b).toString(16).padStart(6, '0')}`
}
