import { useEffect, useState, useRef, useCallback } from 'react'
import * as echarts from 'echarts'
import { getInterfaceStats, type InterfaceStatSeries } from '@/lib/api'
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

export function InterfaceStatsPage() {
  const [series, setSeries] = useState<InterfaceStatSeries[]>([])
  const [loading, setLoading] = useState(true)
  const [range, setRange] = useState<Range>('today')
  const [granularity, setGranularity] = useState<Granularity>('auto')
  const [selectedMetric, setSelectedMetric] = useState<string>('traffic')

  const chartRef = useRef<HTMLDivElement>(null)
  const chartInstance = useRef<echarts.ECharts | null>(null)

  const fetchData = useCallback(async () => {
    setLoading(true)
    try {
      const data = await getInterfaceStats({ range, granularity })
      setSeries(data ?? [])
    } catch {
      setSeries([])
    } finally {
      setLoading(false)
    }
  }, [range, granularity])

  useEffect(() => { fetchData() }, [fetchData])

  // ECharts 渲染
  useEffect(() => {
    if (!chartRef.current || series.length === 0) return
    if (chartInstance.current) chartInstance.current.dispose()

    const chart = echarts.init(chartRef.current)
    chartInstance.current = chart

    const legendData: String[] = []
    const seriesConfig: echarts.SeriesOption[] = []
    const colorPalette = ['#60A5FA', '#34D399', '#F87171', '#FBBF24', '#A78BFA', '#FB923C']

    series.forEach((s, idx) => {
      const color = colorPalette[idx % colorPalette.length];

      if (selectedMetric === 'traffic') {
        legendData.push(`${s.interfaceName} ↓ 下行`, `${s.interfaceName} ↑ 上行`)
        seriesConfig.push({
          name: `${s.interfaceName} ↓ 下行`,
          type: 'line', smooth: true, symbol: 'none',
          sampling: 'lttb',
          lineStyle: { width: 2 },
          itemStyle: { color },
          data: s.data.map(p => [p.time, p.rxBytes]),
        })
        seriesConfig.push({
          name: `${s.interfaceName} ↑ 上行`,
          type: 'line', smooth: true, symbol: 'none',
          lineStyle: { width: 2, type: 'dashed' },
          itemStyle: { color: adjustColor(color, -30) },
          data: s.data.map(p => [p.time, p.txBytes]),
        })
      } else if (selectedMetric === 'errors') {
        legendData.push(`${s.interfaceName} 错误`)
        seriesConfig.push({
          name: `${s.interfaceName} 错误`,
          type: 'line', smooth: true, symbol: 'none',
          lineStyle: { width: 2 },
          itemStyle: { color: '#F87171' },
          data: s.data.map(p => [p.time, (p.rxErrors || 0) + (p.txErrors || 0)]),
        })
      } else if (selectedMetric === 'dropped') {
        legendData.push(`${s.interfaceName} 丢包`)
        seriesConfig.push({
          name: `${s.interfaceName} 丢包`,
          type: 'line', smooth: true, symbol: 'none',
          lineStyle: { width: 2 },
          itemStyle: { color: '#FBBF24' },
          data: s.data.map(p => [p.time, (p.rxDropped || 0) + (p.txDropped || 0)]),
        })
      }
    })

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
      legend: { data: legendData, bottom: 0, type: 'scroll', textStyle: { color: 'var(--color-text-secondary)', fontSize: 11 } },
      grid: { left: 60, right: 20, top: 20, bottom: 50 },
      xAxis: { type: 'category', axisLabel: { color: 'var(--color-text-secondary)', fontSize: 11 }, axisLine: { lineStyle: { color: 'var(--color-border-subtle)' } } },
      yAxis: { type: 'value', name: selectedMetric === 'traffic' ? '流量' : '次数', axisLabel: { color: 'var(--color-text-tertiary)', fontSize: 10, formatter: (v: number) => formatBytes(v) }, splitLine: { lineStyle: { color: 'var(--color-border-subtle)', type: 'dashed' } } },
      series: seriesConfig,
    })

    const handleResize = () => chart.resize()
    window.addEventListener('resize', handleResize)
    return () => { window.removeEventListener('resize', handleResize); chart.dispose() }
  }, [series, selectedMetric])

  // 主题变化重置
  useEffect(() => {
    const observer = new MutationObserver(() => {
      if (chartInstance.current) { chartInstance.current.dispose(); chartInstance.current = null }
    })
    observer.observe(document.documentElement, { attributes: true, attributeFilter: ['class'] })
    return () => observer.disconnect()
  }, [])

  return (
    <div>
      <h1 className="text-lg font-bold text-[var(--color-text-primary)] mb-4">网卡流量统计</h1>

      <div className="glass-panel p-4 mb-4">
        <div className="flex flex-wrap items-end gap-3">
          <div className="flex items-center gap-1 bg-[var(--color-surface-1)] rounded-lg p-0.5">
            {RANGE_OPTIONS.map((opt) => (
              <button key={opt.value} onClick={() => setRange(opt.value)}
                className={`px-3 py-1.5 text-xs font-medium rounded-md transition-colors ${range === opt.value ? 'bg-[var(--color-brand-500)] text-white shadow-sm' : 'text-[var(--color-text-tertiary)] hover:text-[var(--color-text-secondary)]'}`}>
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
                <button key={opt.value} onClick={() => setGranularity(opt.value)}
                  className={`px-2.5 py-1 text-xs font-medium rounded-md transition-colors ${granularity === opt.value ? 'bg-[var(--color-brand-500)] text-white shadow-sm' : 'text-[var(--color-text-tertiary)] hover:text-[var(--color-text-secondary)]'}`}>
                  {opt.label}
                </button>
              ))}
            </div>
          </div>

          <div className="w-px h-6 bg-[var(--color-border-subtle)]" />

          {/* 指标选择 */}
          <div className="flex items-center gap-2">
            <label className="text-xs text-[var(--color-text-tertiary)]">指标</label>
            <select value={selectedMetric} onChange={(e) => setSelectedMetric(e.target.value)}
              className="text-xs px-2 py-1.5 rounded-lg border border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-[var(--color-text-primary)] focus:outline-none focus:ring-2 focus:ring-[color:var(--color-brand-500)]/40">
              <option value="traffic">流量（字节）</option>
              <option value="errors">错误计数</option>
              <option value="dropped">丢包计数</option>
            </select>
          </div>
        </div>
      </div>

      {loading ? (
        <Skeleton variant="chart" />
      ) : series.length === 0 ? (
        <div className="glass-panel p-8 text-center text-[var(--color-text-tertiary)] text-sm">
          暂无网卡流量统计数据。
        </div>
      ) : (
        <>
          <div className="glass-panel p-5 mb-6">
            <div ref={chartRef} className="w-full" style={{ height: 400 }} />
          </div>

          <div className="glass-panel p-5">
            <h2 className="text-sm font-semibold text-[var(--color-text-primary)] mb-3">数据明细</h2>
            <div className="overflow-x-auto">
              <table className="w-full text-xs">
                <thead>
                  <tr className="border-b border-[var(--color-border-subtle)] text-[var(--color-text-tertiary)]">
                    <th className="text-left py-2 px-2">网口</th>
                    <th className="text-left py-2 px-2">时间</th>
                    <th className="text-right py-2 px-2">下行</th>
                    <th className="text-right py-2 px-2">上行</th>
                    <th className="text-right py-2 px-2">下行峰值</th>
                    <th className="text-right py-2 px-2">错误</th>
                    <th className="text-right py-2 px-2">丢包</th>
                  </tr>
                </thead>
                <tbody>
                  {series.map((s) =>
                    s.data.map((p, i) => (
                      <tr key={`${s.interfaceName}-${i}`} className="border-b border-[var(--color-border-subtle)] hover:bg-[var(--color-surface-1)]">
                        <td className="py-2 px-2 text-[var(--color-text-primary)] font-medium font-mono">{s.interfaceName}</td>
                        <td className="py-2 px-2 text-[var(--color-text-secondary)] font-mono">{p.time}</td>
                        <td className="py-2 px-2 text-right font-mono text-[var(--color-info)]">{formatBytes(p.rxBytes)}</td>
                        <td className="py-2 px-2 text-right font-mono text-[var(--color-warning)]">{formatBytes(p.txBytes)}</td>
                        <td className="py-2 px-2 text-right font-mono text-[var(--color-text-tertiary)]">{formatBytes(p.rxBytesMax)}</td>
                        <td className="py-2 px-2 text-right font-mono text-[var(--color-danger)]">{p.rxErrors + p.txErrors}</td>
                        <td className="py-2 px-2 text-right font-mono text-[var(--color-text-tertiary)]">{p.rxDropped + p.txDropped}</td>
                      </tr>
                    ))
                  )}
                </tbody>
              </table>
            </div>
          </div>
        </>
      )}
    </div>
  )
}

function adjustColor(hex: string, amount: number): string {
  const num = parseInt(hex.replace('#', ''), 16)
  const r = Math.max(0, Math.min(255, ((num >> 16) & 0xFF) + amount))
  const g = Math.max(0, Math.min(255, ((num >> 8) & 0xFF) + amount))
  const b = Math.max(0, Math.min(255, (num & 0xFF) + amount))
  return `#${((r << 16) | (g << 8) | b).toString(16).padStart(6, '0')}`
}
