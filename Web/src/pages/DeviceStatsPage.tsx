import { useEffect, useState, useRef, useCallback } from 'react'
import * as echarts from 'echarts'
import { getDeviceStats, getDeviceGroups, getDevices, getMembers, type DeviceStatSeries, type DeviceGroup, type Member } from '@/lib/api'
import { formatBytes } from '@/lib/utils'
import { Skeleton } from '@/components/common'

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

export function DeviceStatsPage() {
  const [series, setSeries] = useState<DeviceStatSeries[]>([])
  const [loading, setLoading] = useState(true)
  const [groups, setGroups] = useState<DeviceGroup[]>([])
  const [members, setMembers] = useState<Member[]>([])
  const [allDevices, setAllDevices] = useState<{ id: number; name: string }[]>([])

  // 筛选条件
  const [range, setRange] = useState<Range>('today')
  const [granularity, setGranularity] = useState<Granularity>('auto')
  const [deviceId, setDeviceId] = useState<number | undefined>(undefined)
  const [groupId, setGroupId] = useState<number | undefined>(undefined)
  const [memberId, setMemberId] = useState<number | undefined>(undefined)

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

  // 加载流量数据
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

  // 渲染 ECharts
  useEffect(() => {
    if (!chartRef.current || series.length === 0) return

    if (chartInstance.current) chartInstance.current.dispose()
    const chart = echarts.init(chartRef.current)
    chartInstance.current = chart

    // 构建 ECharts 数据集：每个设备两条线（Rx/Tx）
    const legendData: String[] = []
    const seriesConfig: echarts.SeriesOption[] = []

    // 如果有多个设备，用不同颜色区分
    const colorPalette = ['#60A5FA', '#34D399', '#F87171', '#FBBF24', '#A78BFA', '#FB923C', '#E879F9', '#2DD4BF']
    let colorIdx = 0

    for (const s of series) {
      const rxColor = colorPalette[colorIdx % colorPalette.length]
      const txColor = adjustColor(rxColor, -30) // 同色系稍暗用于上行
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

  return (
    <div>
      <h1 className="text-lg font-bold text-[var(--color-text-primary)] mb-4">设备流量统计</h1>

      {/* 筛选栏 */}
      <div className="glass-panel p-4 mb-4">
        <div className="flex flex-wrap items-end gap-3">
          {/* 时间范围 */}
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

          {/* 粒度选择 */}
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

          {/* 设备选择 */}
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

          {/* 分组选择 */}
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

          {/* 成员选择 */}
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

      {/* 数据明细表格 */}
      {series.length > 0 && (
        <div className="glass-panel p-5">
          <h2 className="text-sm font-semibold text-[var(--color-text-primary)] mb-3">数据明细</h2>
          <div className="overflow-x-auto">
            <table className="w-full text-xs">
              <thead>
                <tr className="border-b border-[var(--color-border-subtle)] text-[var(--color-text-tertiary)]">
                  <th className="text-left py-2 px-2">设备</th>
                  <th className="text-left py-2 px-2">时间</th>
                  <th className="text-right py-2 px-2">下行</th>
                  <th className="text-right py-2 px-2">上行</th>
                  <th className="text-right py-2 px-2">下行峰值</th>
                  <th className="text-right py-2 px-2">上行峰值</th>
                </tr>
              </thead>
              <tbody>
                {series.map((s) =>
                  s.data.map((p, i) => (
                    <tr key={`${s.deviceId}-${i}`} className="border-b border-[var(--color-border-subtle)] hover:bg-[var(--color-surface-1)]">
                      <td className="py-2 px-2 text-[var(--color-text-primary)] font-medium">
                        {s.deviceName}
                      </td>
                      <td className="py-2 px-2 text-[var(--color-text-secondary)] font-mono">{p.time}</td>
                      <td className="py-2 px-2 text-right font-mono text-[var(--color-info)]">{formatBytes(p.rxBytes)}</td>
                      <td className="py-2 px-2 text-right font-mono text-[var(--color-warning)]">{formatBytes(p.txBytes)}</td>
                      <td className="py-2 px-2 text-right font-mono text-[var(--color-text-tertiary)]">{formatBytes(p.rxBytesMax)}</td>
                      <td className="py-2 px-2 text-right font-mono text-[var(--color-text-tertiary)]">{formatBytes(p.txBytesMax)}</td>
                    </tr>
                  ))
                )}
              </tbody>
            </table>
          </div>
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
