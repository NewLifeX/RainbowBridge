import { useEffect, useState, useRef, useCallback, useMemo } from 'react'
import * as echarts from 'echarts'
import { getMemberStats, getMemberStatsDetail, type MemberStatSeries, type MemberStatDetailRecord } from '@/lib/api'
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

function isMinuteGran(gran: Granularity, range: Range): boolean {
  if (gran === 'minute') return true
  if (gran !== 'auto') return false
  return range === 'today'
}

/** 简单颜色调暗 */
function adjustColor(hex: string, amount: number): string {
  const num = parseInt(hex.replace('#', ''), 16)
  const r = Math.max(0, Math.min(255, ((num >> 16) & 0xFF) + amount))
  const g = Math.max(0, Math.min(255, ((num >> 8) & 0xFF) + amount))
  const b = Math.max(0, Math.min(255, (num & 0xFF) + amount))
  return `#${((r << 16) | (g << 8) | b).toString(16).padStart(6, '0')}`
}

export function MemberStatsPage() {
  const [series, setSeries] = useState<MemberStatSeries[]>([])
  const [loading, setLoading] = useState(true)
  const [range, setRange] = useState<Range>('today')
  const [granularity, setGranularity] = useState<Granularity>('auto')

  // 明细表格分页/排序
  const [detailPage, setDetailPage] = useState(1)
  const [detailPageSize] = useState(20)
  const [detailSort, setDetailSort] = useState<{ key: string; dir: 'asc' | 'desc' | null }>({ key: 'time', dir: 'desc' })
  const [detailData, setDetailData] = useState<MemberStatDetailRecord[]>([])
  const [detailTotal, setDetailTotal] = useState(0)
  const [detailLoading, setDetailLoading] = useState(false)

  const chartRef = useRef<HTMLDivElement>(null)
  const chartInstance = useRef<echarts.ECharts | null>(null)

  // 加载图表数据
  const fetchData = useCallback(async () => {
    setLoading(true)
    try {
      const data = await getMemberStats({ range, granularity })
      setSeries(data ?? [])
    } catch {
      setSeries([])
    } finally {
      setLoading(false)
    }
  }, [range, granularity])

  useEffect(() => { fetchData() }, [fetchData])

  // 加载明细数据
  const fetchDetail = useCallback(async () => {
    setDetailLoading(true)
    try {
      const resp = await getMemberStatsDetail({
        range, granularity,
        pageIndex: detailPage,
        pageSize: detailPageSize,
        sort: detailSort.dir ? detailSort.key : undefined,
        desc: detailSort.dir === 'desc' || undefined,
      })
      setDetailData(resp.data ?? [])
      setDetailTotal(resp.page?.totalCount ?? 0)
    } catch {
      setDetailData([])
      setDetailTotal(0)
    } finally {
      setDetailLoading(false)
    }
  }, [range, granularity, detailPage, detailPageSize, detailSort])

  useEffect(() => { setDetailPage(1) }, [range, granularity])
  useEffect(() => { fetchDetail() }, [fetchDetail])

  // ECharts 渲染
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
      // 跳过全部为 0 的用户
      const allZero = s.data.every(p => (p.rxBytes ?? 0) === 0 && (p.txBytes ?? 0) === 0)
      if (allZero) continue

      const rxColor = colorPalette[colorIdx % colorPalette.length]
      const txColor = adjustColor(rxColor, -30)
      colorIdx++

      legendData.push(`${s.memberName} ↓ 下行`, `${s.memberName} ↑ 上行`)
      seriesConfig.push({
        name: `${s.memberName} ↓ 下行`,
        type: 'line', smooth: true, symbol: 'none', sampling: 'lttb',
        lineStyle: { width: 2 },
        itemStyle: { color: rxColor },
        data: s.data.map(p => ({ value: [p.time, p.rxBytes] })),
      })
      seriesConfig.push({
        name: `${s.memberName} ↑ 上行`,
        type: 'line', smooth: true, symbol: 'none', sampling: 'lttb',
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
      legend: { data: legendData, bottom: 0, type: 'scroll', textStyle: { color: 'var(--color-text-secondary)', fontSize: 11 } },
      grid: { left: 60, right: 20, top: 20, bottom: 50 },
      xAxis: { type: 'category', axisLabel: { color: 'var(--color-text-secondary)', fontSize: 11 }, axisLine: { lineStyle: { color: 'var(--color-border-subtle)' } }, splitLine: { show: false } },
      yAxis: { type: 'value', name: '流量', axisLabel: { color: 'var(--color-text-tertiary)', fontSize: 10, formatter: (v: number) => formatBytes(v) }, splitLine: { lineStyle: { color: 'var(--color-border-subtle)', type: 'dashed' } } },
      series: seriesConfig,
    })

    const handleResize = () => chart.resize()
    window.addEventListener('resize', handleResize)
    return () => { window.removeEventListener('resize', handleResize); chart.dispose() }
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

  const isMinute = useMemo(() => isMinuteGran(granularity, range), [granularity, range])

  const columns: DataColumn<MemberStatDetailRecord>[] = useMemo(() => [
    { key: 'memberName', label: '用户', sortable: true, className: 'max-w-[120px] min-w-0 overflow-hidden', render: (d) => <span className="truncate block text-sm" title={d.memberName}>{d.memberName}</span> },
    { key: 'time', label: '时间', sortable: true, className: 'font-mono text-xs whitespace-nowrap' },
    { key: 'rxBytes', label: '↓ 下行', sortable: true, className: 'font-mono text-xs text-right', render: (d) => <span className="text-[var(--color-info)]">{formatBytes(d.rxBytes)}</span> },
    { key: 'txBytes', label: '↑ 上行', sortable: true, className: 'font-mono text-xs text-right', render: (d) => <span className="text-[var(--color-warning)]">{formatBytes(d.txBytes)}</span> },
    ...(isMinute ? [
      { key: 'dnsQueries' as const, label: 'DNS 查询', sortable: true, className: 'font-mono text-xs text-right' as const, render: (d: MemberStatDetailRecord) => <span>{d.dnsQueries ?? '-'}</span> },
      { key: 'blockedCount' as const, label: '拦截', sortable: true, className: 'font-mono text-xs text-right' as const, render: (d: MemberStatDetailRecord) => <span className={d.blockedCount ? 'text-[var(--color-danger)]' : ''}>{d.blockedCount ?? 0}</span> },
      { key: 'deviceCount' as const, label: '设备数', sortable: true, className: 'font-mono text-xs text-right' as const, render: (d: MemberStatDetailRecord) => <span>{d.deviceCount ?? '-'}</span> },
    ] : [
      { key: 'totalConns' as const, label: '总连接', sortable: true, className: 'font-mono text-xs text-right' as const, render: (d: MemberStatDetailRecord) => <span>{d.totalConns ?? '-'}</span> },
    ]),
    { key: 'rxBytesMax', label: '↓ 峰值', sortable: true, className: 'font-mono text-xs text-right', render: (d) => <span className="text-[var(--color-text-tertiary)]">{formatBytes(d.rxBytesMax ?? 0)}</span> },
    { key: 'txBytesMax', label: '↑ 峰值', sortable: true, className: 'font-mono text-xs text-right', render: (d) => <span className="text-[var(--color-text-tertiary)]">{formatBytes(d.txBytesMax ?? 0)}</span> },
  ], [isMinute])

  return (
    <div>
      <h1 className="text-lg font-bold text-[var(--color-text-primary)] mb-4">用户流量统计</h1>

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
                <button key={opt.value} onClick={() => setGranularity(opt.value)}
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
        </div>
      </div>

      {/* 图表 */}
      {loading ? (
        <Skeleton variant="chart" />
      ) : series.length === 0 ? (
        <div className="glass-panel p-8 text-center text-[var(--color-text-tertiary)] text-sm">
          暂无用户流量统计数据。
        </div>
      ) : (
        <div className="glass-panel p-5 mb-6">
          <div ref={chartRef} className="w-full" style={{ height: 400 }} />
        </div>
      )}

      {/* 数据明细表格 */}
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
            rowKey={(d) => `${d.memberId}-${d.time}`}
            sort={detailSort}
            onSortChange={(s) => { setDetailSort(s); setDetailPage(1) }}
            totalCount={detailTotal}
            page={detailPage}
            onPageChange={setDetailPage}
            pageSize={detailPageSize}
            emptyText="暂无明细数据"
          />
        </div>
      )}
    </div>
  )
}
