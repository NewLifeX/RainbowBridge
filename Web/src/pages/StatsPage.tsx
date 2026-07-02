import { useEffect, useState } from 'react'
import { Badge } from '@/components/atoms'
import { getSystemInfo, getDnsBlockStats, type SystemInfo, type DnsBlockCategory } from '@/lib/api'

export function StatsPage() {
  const [info, setInfo] = useState<SystemInfo | null>(null)
  const [blockStats, setBlockStats] = useState<DnsBlockCategory[]>([])
  const [loading, setLoading] = useState(true)

  useEffect(() => {
    Promise.all([getSystemInfo(), getDnsBlockStats()])
      .then(([i, b]) => { setInfo(i); setBlockStats(b) })
      .catch(() => {})
      .finally(() => setLoading(false))
  }, [])

  if (loading) return <div className="p-6 text-[var(--color-text-tertiary)]">加载中…</div>

  return (
    <div className="p-6 max-w-5xl">
      <h1 className="text-lg font-bold text-[var(--color-text-primary)] mb-4">数据统计</h1>

      {/* 系统概览 */}
      <div className="grid grid-cols-2 md:grid-cols-4 gap-3 mb-6">
        <StatCard label="平台" value={info?.isLinux ? 'Linux' : 'Windows/macOS'} />
        <StatCard label="主机名" value={info?.hostName || '-'} />
        <StatCard label=".NET 版本" value={info?.dotNetVersion || '-'} />
        <StatCard label="系统" value={info?.osVersion?.split(' ')[0] || '-'} />
      </div>

      {/* 功能支持 */}
      {info?.capabilities && (
        <div className="glass-panel p-5 mb-6">
          <h2 className="text-sm font-semibold text-[var(--color-text-primary)] mb-3">功能支持度</h2>
          <div className="grid grid-cols-2 md:grid-cols-4 gap-2">
            {Object.entries(info.capabilities).map(([key, val]) => (
              <div key={key} className="flex items-center gap-2 text-sm">
                <Badge variant={val ? 'success' : 'default'}>{val ? '支持' : '不支持'}</Badge>
                <span className="text-[var(--color-text-secondary)]">{key}</span>
              </div>
            ))}
          </div>
        </div>
      )}

      {/* DNS 拦截统计 */}
      <div className="glass-panel p-5 mb-6">
        <h2 className="text-sm font-semibold text-[var(--color-text-primary)] mb-3">DNS 拦截统计</h2>
        {blockStats.length === 0 ? (
          <p className="text-sm text-[var(--color-text-tertiary)] text-center py-8">暂无拦截数据</p>
        ) : (
          <div className="space-y-2">
            {blockStats.map((s) => {
              const total = blockStats.reduce((sum, x) => sum + x.count, 0)
              const pct = total > 0 ? Math.round((s.count / total) * 100) : 0
              return (
                <div key={s.category}>
                  <div className="flex justify-between text-xs mb-1">
                    <span className="text-[var(--color-text-secondary)]">{s.category}</span>
                    <span className="text-[var(--color-text-tertiary)]">{s.count} 次 ({pct}%)</span>
                  </div>
                  <div className="h-2 rounded-full bg-[var(--color-surface-3)] overflow-hidden">
                    <div className="h-full rounded-full bg-[image:var(--gradient-brand)] transition-all duration-500" style={{ width: `${Math.max(pct, 2)}%` }} />
                  </div>
                </div>
              )
            })}
          </div>
        )}
      </div>

      {/* 数据说明 */}
      <div className="glass-panel p-5">
        <h2 className="text-sm font-semibold text-[var(--color-text-primary)] mb-3">数据说明</h2>
        <ul className="text-xs text-[var(--color-text-tertiary)] space-y-1 list-disc list-inside">
          <li>网口流量每分钟采集一次，数据按天分表存储</li>
          <li>分钟级数据保留 7 天，小时级保留 90 天，日级保留 365 天</li>
          <li>设备级别流量统计需要 Linux 环境，Windows/macOS 仅支持基础系统信息</li>
          <li>详细统计图表请访问 <a href="/admin/Stats" className="text-[var(--color-brand-500)] hover:underline">Cube 后台统计</a></li>
        </ul>
      </div>
    </div>
  )
}

function StatCard({ label, value }: { label: string; value: string }) {
  return (
    <div className="glass-panel p-4 text-center">
      <p className="text-2xl font-bold text-[var(--color-brand-500)]">{value}</p>
      <p className="text-xs text-[var(--color-text-tertiary)] mt-1">{label}</p>
    </div>
  )
}
