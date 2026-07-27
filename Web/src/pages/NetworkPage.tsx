import { useEffect, useState } from 'react'
import { getNetworkOverview, type NetworkOverview, type InterfaceDetail } from '@/lib/api'
import { Badge } from '@/components/atoms'
import { Icon, DataCard, EmptyState } from '@/components/common'
import { AppSkeleton } from '@/components/common/AppSkeleton'

export function NetworkPage() {
  const [overview, setOverview] = useState<NetworkOverview | null>(null)
  const [error, setError] = useState(false)

  useEffect(() => {
    getNetworkOverview()
      .then(setOverview)
      .catch(() => setError(true))
  }, [])

  if (error) {
    return <EmptyState preset="error" title="加载失败" description="网络概览接口不可用" />
  }

  if (!overview) return <AppSkeleton />

  // 按角色排序：WAN → LAN → Unknown
  const sorted = [...overview.interfaces].sort((a, b) => a.role - b.role)

  return (
    <div className="animate-fade-in">
      {/* 页面标题 */}
      <div className="flex items-center gap-3 mb-1">
        <span className="p-2 rounded-xl bg-[var(--color-brand-50)] dark:bg-[var(--color-brand-900)]/40 text-[var(--color-brand-500)]">
          <Icon name="lan" size="xl" />
        </span>
        <div>
          <h1 className="text-xl font-bold text-[var(--color-text-primary)]">网口概览</h1>
          <p className="text-sm text-[var(--color-text-tertiary)]">
            {overview.hostName} ｜ 接口数：{overview.interfaces.length}
            {overview.dnsResolvers.length > 0 && ` ｜ DNS：${overview.dnsResolvers.join(', ')}`}
          </p>
        </div>
      </div>

      {/* 网口卡片列表 - 自适应列数 */}
      <div className="grid gap-4 mt-6" style={{ gridTemplateColumns: 'repeat(auto-fill, minmax(min(100%, 420px), 1fr))' }}>
        {sorted.map((iface) => (
          <InterfaceCard key={iface.name} iface={iface} />
        ))}
      </div>

      {/* 路由表 */}
      {overview.routes.length > 0 && (
        <div className="mt-6">
          <DataCard title="路由表" icon="route">
            <div className="overflow-x-auto -mx-1">
              <table className="w-full text-sm">
                <thead>
                  <tr className="border-b border-[var(--color-border-subtle)]">
                    <th className="text-left p-2 text-[var(--color-text-secondary)] text-xs font-medium">目标网络</th>
                    <th className="text-left p-2 text-[var(--color-text-secondary)] text-xs font-medium">网关</th>
                    <th className="text-left p-2 text-[var(--color-text-secondary)] text-xs font-medium">接口</th>
                    <th className="text-right p-2 text-[var(--color-text-secondary)] text-xs font-medium">Metric</th>
                  </tr>
                </thead>
                <tbody>
                  {overview.routes.filter(r => r.isDefault).map((r, i) => (
                    <tr key={`def-${i}`} className="border-b border-[var(--color-border-subtle)] last:border-0">
                      <td className="p-2 font-mono text-xs">
                        {r.network}
                        <Badge variant="success" className="ml-2">默认</Badge>
                      </td>
                      <td className="p-2 font-mono text-xs">{r.gateway}</td>
                      <td className="p-2 font-mono text-xs">{r.interfaceName}</td>
                      <td className="p-2 text-right font-mono text-xs">{r.metric}</td>
                    </tr>
                  ))}
                  {overview.routes.filter(r => !r.isDefault).slice(0, 10).map((r, i) => (
                    <tr key={`rt-${i}`} className="border-b border-[var(--color-border-subtle)] last:border-0 hover:bg-[var(--color-surface-1)] transition-colors">
                      <td className="p-2 font-mono text-xs">{r.network}</td>
                      <td className="p-2 font-mono text-xs">{r.gateway}</td>
                      <td className="p-2 font-mono text-xs">{r.interfaceName}</td>
                      <td className="p-2 text-right font-mono text-xs">{r.metric}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </DataCard>
        </div>
      )}
    </div>
  )
}

// ── 网口卡片 ──

function InterfaceCard({ iface }: { iface: InterfaceDetail }) {
  const roleLabel = ['未知', 'WAN', 'LAN', '管理'][iface.role] || '未知'
  const roleVariant: Record<number, 'success' | 'primary' | 'default' | 'warning'> = {
    1: 'success',
    2: 'primary',
    3: 'warning',
  }

  // 带宽占用率（相对于链路速率）
  const maxSpeed = iface.speedMbps > 0 ? iface.speedMbps * 125_000 : 0
  const rxPercent = maxSpeed > 0 ? Math.min((iface.rxSpeed / maxSpeed) * 100, 100) : 0
  const txPercent = maxSpeed > 0 ? Math.min((iface.txSpeed / maxSpeed) * 100, 100) : 0

  // 立方根映射：将 0~100% 真实利用率映射到视觉显示比例，使低利用率（如 0.001%）也有可见宽度
  const rxDisplay = rxPercent > 0 ? Math.cbrt(rxPercent / 100) * 100 : 0
  const txDisplay = txPercent > 0 ? Math.cbrt(txPercent / 100) * 100 : 0

  return (
    <div className="glass-panel rounded-2xl overflow-hidden">
      {/* ── Header ── */}
      <div className="flex items-center justify-between px-5 pt-4 pb-2">
        <div className="flex items-center gap-2.5 min-w-0">
          <span className={`flex-shrink-0 text-xl ${iface.status === 'Up' ? 'text-[var(--color-success)]' : 'text-[var(--color-danger)]'}`}>
            {iface.status === 'Up' ? '●' : '○'}
          </span>
          <h3 className="font-semibold text-[var(--color-text-primary)] truncate">{iface.displayName || iface.name}</h3>
          {iface.displayName && <span className="text-xs text-[var(--color-text-tertiary)] ml-1">{iface.name}</span>}
          {!iface.isPhysical && (
            <Badge variant="default">虚拟</Badge>
          )}
        </div>
        <div className="flex items-center gap-2 flex-shrink-0">
          <Badge variant={roleVariant[iface.role] || 'default'}>{roleLabel}</Badge>
          <Badge variant={iface.status === 'Up' ? 'success' : 'default'}>{iface.status}</Badge>
        </div>
      </div>

      {/* ── Primary info: IP + MAC ── */}
      <div className="px-5 pb-2">
        <div className="flex flex-wrap items-center gap-x-4 gap-y-1">
          <div className="flex items-center gap-2">
            <Icon name="lan" size="xs" className="text-[var(--color-text-tertiary)] flex-shrink-0" />
            <span className="text-xs text-[var(--color-text-tertiary)]">IP 地址</span>
            <span className="font-mono text-sm font-medium text-[var(--color-text-primary)]">
              {iface.iPv4Addresses.join(', ') || '—'}
            </span>
          </div>
          <div className="flex items-center gap-2">
            <Icon name="badge" size="xs" className="text-[var(--color-text-tertiary)] flex-shrink-0" />
            <span className="text-xs text-[var(--color-text-tertiary)]">MAC</span>
            <span className="font-mono text-sm text-[var(--color-text-primary)]">
              {iface.mac || '—'}
            </span>
          </div>
        </div>
      </div>

      {/* ── Row 2: 网关 / DNS ── */}
      <div className="px-5 pb-2">
        <div className="flex flex-wrap items-center gap-x-4 gap-y-1">
          <div className="flex items-center gap-2">
            <Icon name="signpost" size="xs" className="text-[var(--color-text-tertiary)] flex-shrink-0" />
            <span className="text-xs text-[var(--color-text-tertiary)]">网关</span>
            <span className="font-mono text-sm text-[var(--color-text-primary)]">
              {iface.gateway || '—'}
            </span>
          </div>
          <div className="flex items-center gap-2">
            <Icon name="dns" size="xs" className="text-[var(--color-text-tertiary)] flex-shrink-0" />
            <span className="text-xs text-[var(--color-text-tertiary)]">DNS</span>
            <span className="font-mono text-sm text-[var(--color-text-primary)]">
              {iface.dnsServers.length > 0 ? iface.dnsServers.join(', ') : '—'}
            </span>
          </div>
        </div>
      </div>

      {/* ── Row 3: 速率 / DHCP ── */}
      <div className="px-5 pb-3">
        <div className="flex flex-wrap items-center gap-x-4 gap-y-1">
          <div className="flex items-center gap-2">
            <Icon name="speed" size="xs" className="text-[var(--color-text-tertiary)] flex-shrink-0" />
            <span className="text-xs text-[var(--color-text-tertiary)]">速率</span>
            <span className="font-mono text-sm text-[var(--color-text-primary)]">
              {iface.speedMbps} Mbps
            </span>
          </div>
          <div className="flex items-center gap-2">
            <Icon name="dns" size="xs" className="text-[var(--color-text-tertiary)] flex-shrink-0" />
            <span className="text-xs text-[var(--color-text-tertiary)]">DHCP</span>
            <div className="font-mono text-sm text-[var(--color-text-primary)]">
              {iface.dhcpEnabled ? (
                <span className="flex items-center gap-1.5">
                  <Badge variant="success" className="shrink-0">启用</Badge>
                  {iface.dhcpServer && <span className="font-mono">{iface.dhcpServer}</span>}
                </span>
              ) : (
                <Badge variant="default">禁用</Badge>
              )}
            </div>
          </div>
        </div>
      </div>

      {/* ── Traffic section ── */}
      <div className="px-5 pb-4">
        <div className="rounded-xl bg-[var(--color-surface-1)] p-3 space-y-2.5">
          <TrafficRow
            label="下载"
            total={iface.rxBytes}
            speed={iface.rxSpeed}
            percent={rxPercent}
            displayPercent={rxDisplay}
            barClass="rx"
            color="var(--color-info)"
          />
          <TrafficRow
            label="上传"
            total={iface.txBytes}
            speed={iface.txSpeed}
            percent={txPercent}
            displayPercent={txDisplay}
            barClass="tx"
            color="var(--color-warning)"
          />
        </div>
      </div>

      {/* ── DHCP Lease ── */}
      {iface.dhcpEnabled && (iface.dhcpLeaseObtained || iface.dhcpLeaseExpires) && (
        <div className="px-5 pb-4">
          <div className="flex flex-wrap gap-x-6 gap-y-1 text-xs text-[var(--color-text-tertiary)]">
            {iface.dhcpLeaseObtained && (
              <span>
                <Icon name="calendar" size="xs" className="inline align-middle mr-1" />
                租约获取：<span className="text-[var(--color-text-primary)]">{iface.dhcpLeaseObtained}</span>
              </span>
            )}
            {iface.dhcpLeaseExpires && (
              <span>
                <Icon name="calendar" size="xs" className="inline align-middle mr-1" />
                租约过期：<span className="text-[var(--color-text-primary)]">{iface.dhcpLeaseExpires}</span>
              </span>
            )}
          </div>
        </div>
      )}
    </div>
  )
}

// ── 次要信息条目 ──

function InfoItem({ icon, label, value, mono }: {
  icon: string
  label: string
  value: React.ReactNode
  mono?: boolean
}) {
  return (
    <div className="flex items-center gap-1.5 min-w-0">
      <Icon name={icon} size="xs" className="text-[var(--color-text-tertiary)] flex-shrink-0" />
      <span className="text-xs text-[var(--color-text-tertiary)] whitespace-nowrap">{label}</span>
      <div className={`text-xs text-[var(--color-text-primary)] truncate ${mono ? 'font-mono' : ''}`}>
        {value}
      </div>
    </div>
  )
}

// ── 流量行（带进度条） ──

function TrafficRow({ label, total, speed, percent, displayPercent, barClass, color }: {
  label: string
  total: number
  speed: number
  percent: number
  displayPercent: number
  barClass: string
  color: string
}) {
  return (
    <div>
      <div className="flex items-center justify-between mb-1.5">
        <div className="flex items-center gap-2 text-xs">
          <span className="font-medium text-[var(--color-text-primary)]">{label}</span>
          <span className="font-mono text-[var(--color-text-secondary)]">{fmtBytes(total)}</span>
        </div>
        <div className="flex items-center gap-3">
          <span className="font-mono text-xs font-medium" style={{ color }}>
            {fmtSpeed(speed)}
          </span>
          {percent > 0 && (
            <span className="text-[10px] text-[var(--color-text-tertiary)] w-10 text-right">
              {percent.toFixed(1)}%
            </span>
          )}
        </div>
      </div>
      <div className="traffic-bar-track">
        <div
          className={`traffic-bar-fill ${barClass}`}
          style={{ width: `${Math.max(displayPercent, 0.5)}%` }}
        />
      </div>
    </div>
  )
}

// ── 格式化工具 ──

function fmtBytes(bytes: number): string {
  if (bytes >= 1e12) return `${(bytes / 1e12).toFixed(2)} TB`
  if (bytes >= 1e9) return `${(bytes / 1e9).toFixed(2)} GB`
  if (bytes >= 1e6) return `${(bytes / 1e6).toFixed(2)} MB`
  if (bytes >= 1e3) return `${(bytes / 1e3).toFixed(2)} KB`
  return `${bytes} B`
}

function fmtSpeed(bytesPerSec: number): string {
  if (bytesPerSec >= 1e9) return `${(bytesPerSec / 1e9).toFixed(1)} GB/s`
  if (bytesPerSec >= 1e6) return `${(bytesPerSec / 1e6).toFixed(1)} MB/s`
  if (bytesPerSec >= 1e3) return `${(bytesPerSec / 1e3).toFixed(1)} KB/s`
  return `${bytesPerSec} B/s`
}
