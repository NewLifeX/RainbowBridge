import { useEffect, useState } from 'react'
import { Button, Badge, Toggle } from '@/components/atoms'
import { EmptyState } from '@/components/common'
import { showToast } from '@/stores/toastStore'
import { getIPv6Info, toggleIPv6, type IPv6Info } from '@/lib/api'

/** IPv6 双栈管理页面。展示 IPv6 状态、地址、前缀委派，支持一键开关 */
export function IPv6Page() {
  const [info, setInfo] = useState<IPv6Info | null>(null)
  const [loading, setLoading] = useState(true)
  const [toggling, setToggling] = useState(false)

  const fetch = async () => {
    try { setInfo(await getIPv6Info()) } catch { /* */ }
    setLoading(false)
  }
  useEffect(() => { fetch() }, [])

  const handleToggle = async () => {
    if (!info) return
    setToggling(true)
    try {
      await toggleIPv6(!info.enabled)
      showToast('success', info.enabled ? 'IPv6 已禁用' : 'IPv6 已启用')
      await fetch()
    } catch { showToast('error', '操作失败') }
    setToggling(false)
  }

  if (loading) return null
  if (!info) return <EmptyState preset="error" title="加载失败" description="IPv6 接口不可用" />

  return (
    <div className="animate-fade-in">
      <h1 className="text-lg font-bold text-[var(--color-text-primary)] mb-4">IPv6 双栈管理</h1>

      <div className="glass-panel p-4 mb-4 flex items-center justify-between">
        <div>
          <span className="text-sm text-[var(--color-text-secondary)]">IPv6 状态：</span>
          <Badge variant={info.enabled ? 'success' : 'default'} className="ml-2">
            {info.enabled ? '已启用' : '已禁用'}
          </Badge>
        </div>
        <Button variant="primary" loading={toggling} onClick={handleToggle}>
          {info.enabled ? '禁用 IPv6' : '启用 IPv6'}
        </Button>
      </div>

      {info.enabled && (
        <>
          <div className="glass-panel p-4 mb-4">
            <h2 className="text-sm font-semibold text-[var(--color-text-primary)] mb-2">WAN 口 IPv6 地址</h2>
            {info.wanAddresses.length > 0
              ? info.wanAddresses.map((a, i) => <div key={i} className="font-mono text-xs text-[var(--color-text-secondary)]">{a}</div>)
              : <p className="text-xs text-[var(--color-text-tertiary)]">暂无 IPv6 地址</p>}
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-3 gap-4 mb-4">
            <div className="glass-panel p-3">
              <p className="text-xs text-[var(--color-text-tertiary)]">LAN 前缀</p>
              <p className="font-mono text-sm text-[var(--color-text-primary)]">{info.lanPrefix || '—'}</p>
            </div>
            <div className="glass-panel p-3">
              <p className="text-xs text-[var(--color-text-tertiary)]">DHCPv6</p>
              <Badge variant={info.dhcpv6Enabled ? 'success' : 'default'}>{info.dhcpv6Enabled ? '启用' : '禁用'}</Badge>
            </div>
            <div className="glass-panel p-3">
              <p className="text-xs text-[var(--color-text-tertiary)]">RA (路由通告)</p>
              <Badge variant={info.raEnabled ? 'success' : 'default'}>{info.raEnabled ? '启用' : '禁用'}</Badge>
            </div>
          </div>
        </>
      )}
    </div>
  )
}
