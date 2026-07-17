import { useEffect, useState } from 'react'
import { getNetworkOverview, type NetworkOverview, type InterfaceDetail } from '@/lib/api'
import { Badge } from '@/components/atoms'
import { AppSkeleton } from '@/components/common/AppSkeleton'
import { EmptyState } from '@/components/common'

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
      <h1 className="text-lg font-bold text-[var(--color-text-primary)] mb-4">网口概览</h1>
      <p className="text-sm text-[var(--color-text-tertiary)] mb-4">
        主机名：{overview.hostName} ｜ 接口数：{overview.interfaces.length}
      </p>

      <div className="grid grid-cols-1 gap-4">
        {sorted.map((iface) => (
          <InterfaceCard key={iface.name} iface={iface} />
        ))}
      </div>

      {overview.routes.length > 0 && (
        <>
          <h2 className="text-base font-semibold text-[var(--color-text-primary)] mt-6 mb-3">路由表</h2>
          <div className="glass-panel overflow-x-auto">
            <table className="w-full text-sm">
              <thead>
                <tr className="border-b border-[var(--color-border-subtle)]">
                  <th className="text-left p-2 text-[var(--color-text-secondary)]">目标网络</th>
                  <th className="text-left p-2 text-[var(--color-text-secondary)]">网关</th>
                  <th className="text-left p-2 text-[var(--color-text-secondary)]">接口</th>
                  <th className="text-right p-2 text-[var(--color-text-secondary)]">Metric</th>
                </tr>
              </thead>
              <tbody>
                {overview.routes.filter(r => r.isDefault).map((r, i) => (
                  <tr key={i} className="border-b border-[var(--color-border-subtle)] last:border-0">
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
                  <tr key={i} className="border-b border-[var(--color-border-subtle)] last:border-0">
                    <td className="p-2 font-mono text-xs">{r.network}</td>
                    <td className="p-2 font-mono text-xs">{r.gateway}</td>
                    <td className="p-2 font-mono text-xs">{r.interfaceName}</td>
                    <td className="p-2 text-right font-mono text-xs">{r.metric}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </>
      )}
    </div>
  )
}

function InterfaceCard({ iface }: { iface: InterfaceDetail }) {
  const roleLabel = ['未知', 'WAN', 'LAN', '管理'][iface.role] || '未知'
  const roleVariant: Record<number, 'success' | 'primary' | 'default' | 'warning'> = {
    1: 'success',
    2: 'primary',
    3: 'warning',
  }
  const statusColor = iface.status === 'Up' ? 'text-green-500' : 'text-red-400'

  return (
    <div className="glass-panel p-4">
      <div className="flex items-center justify-between mb-3">
        <div className="flex items-center gap-2">
          <span className={`text-lg ${statusColor}`}>
            {iface.status === 'Up' ? '●' : '○'}
          </span>
          <h3 className="font-semibold text-[var(--color-text-primary)]">{iface.name}</h3>
          {iface.isPhysical ? null : <span className="text-xs text-[var(--color-text-tertiary)]">虚拟</span>}
        </div>
        <div className="flex items-center gap-2">
          <Badge variant={roleVariant[iface.role] || 'default'}>{roleLabel}</Badge>
          <Badge variant={iface.status === 'Up' ? 'success' : 'default'}>{iface.status}</Badge>
        </div>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-3 text-sm">
        <div className="space-y-1">
          <div className="text-[var(--color-text-tertiary)]">MAC</div>
          <div className="font-mono text-xs text-[var(--color-text-primary)]">{iface.mac || '-'}</div>
        </div>
        <div className="space-y-1">
          <div className="text-[var(--color-text-tertiary)]">IP 地址</div>
          <div className="font-mono text-xs text-[var(--color-text-primary)]">
            {iface.iPv4Addresses.join(', ') || '-'}
          </div>
        </div>
        <div className="space-y-1">
          <div className="text-[var(--color-text-tertiary)]">网关</div>
          <div className="font-mono text-xs text-[var(--color-text-primary)]">{iface.gateway || '-'}</div>
        </div>
        <div className="space-y-1">
          <div className="text-[var(--color-text-tertiary)]">速率</div>
          <div className="font-mono text-xs text-[var(--color-text-primary)]">{iface.speedMbps} Mbps</div>
        </div>
        <div className="space-y-1">
          <div className="text-[var(--color-text-tertiary)]">DHCP</div>
          <div className="text-[var(--color-text-primary)]">
            {iface.dhcpEnabled ? (
              <span>
                <Badge variant="success" className="mr-1">启用</Badge>
                <span className="font-mono text-xs">{iface.dhcpServer || ''}</span>
              </span>
            ) : (
              <Badge variant="default">禁用</Badge>
            )}
          </div>
        </div>
        <div className="space-y-1">
          <div className="text-[var(--color-text-tertiary)]">DNS 服务器</div>
          <div className="font-mono text-xs text-[var(--color-text-primary)]">
            {iface.dnsServers.length > 0 ? iface.dnsServers.join(', ') : '-'}
          </div>
        </div>
      </div>

      {/* 流量 */}
      <div className="mt-3 pt-3 border-t border-[var(--color-border-subtle)]">
        <div className="grid grid-cols-2 md:grid-cols-4 gap-3 text-sm">
          <div>
            <div className="text-[var(--color-text-tertiary)]">下载</div>
            <div className="font-mono text-xs text-[var(--color-text-primary)]">
              {fmtBytes(iface.rxBytes)}
            </div>
          </div>
          <div>
            <div className="text-[var(--color-text-tertiary)]">上传</div>
            <div className="font-mono text-xs text-[var(--color-text-primary)]">
              {fmtBytes(iface.txBytes)}
            </div>
          </div>
          <div>
            <div className="text-[var(--color-text-tertiary)]">下载速率</div>
            <div className="font-mono text-xs text-[var(--color-text-primary)]">
              {fmtSpeed(iface.rxSpeed)}
            </div>
          </div>
          <div>
            <div className="text-[var(--color-text-tertiary)]">上传速率</div>
            <div className="font-mono text-xs text-[var(--color-text-primary)]">
              {fmtSpeed(iface.txSpeed)}
            </div>
          </div>
        </div>
      </div>

      {/* DHCP 租约 */}
      {iface.dhcpEnabled && (iface.dhcpLeaseObtained || iface.dhcpLeaseExpires) && (
        <div className="mt-2 pt-2 border-t border-[var(--color-border-subtle)]">
          <div className="grid grid-cols-2 gap-3 text-xs">
            {iface.dhcpLeaseObtained && (
              <div>
                <span className="text-[var(--color-text-tertiary)]">租约获取：</span>
                <span className="text-[var(--color-text-primary)]">{iface.dhcpLeaseObtained}</span>
              </div>
            )}
            {iface.dhcpLeaseExpires && (
              <div>
                <span className="text-[var(--color-text-tertiary)]">租约过期：</span>
                <span className="text-[var(--color-text-primary)]">{iface.dhcpLeaseExpires}</span>
              </div>
            )}
          </div>
        </div>
      )}
    </div>
  )
}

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
