import { useEffect, useState } from 'react'
import { Button, Badge } from '@/components/atoms'
import { EmptyState } from '@/components/common'
import { showToast } from '@/stores/toastStore'
import { getOpenVpnStatus, toggleOpenVpn, exportOvnConfig, type OpenVpnStatus } from '@/lib/api'

/** OpenVPN 服务管理页面。启停、状态、客户端配置导出 */
export function OpenVpnPage() {
  const [status, setStatus] = useState<OpenVpnStatus | null>(null)
  const [loading, setLoading] = useState(true)
  const [toggling, setToggling] = useState(false)

  const fetch = async () => {
    try { setStatus(await getOpenVpnStatus()) } catch { /* */ }
    setLoading(false)
  }
  useEffect(() => { fetch() }, [])

  const handleToggle = async () => {
    if (!status) return
    setToggling(true)
    try { await toggleOpenVpn(!status.enabled); showToast('success', status.enabled ? '已停止' : '已启动'); await fetch() }
    catch { showToast('error', '操作失败') }
    setToggling(false)
  }

  if (loading) return null
  if (!status) return <EmptyState preset="error" title="加载失败" />

  return (
    <div className="animate-fade-in">
      <div className="flex items-center justify-between mb-4">
        <h1 className="text-lg font-bold text-[var(--color-text-primary)]">OpenVPN 服务</h1>
        <div className="flex gap-2">
          <Button variant="ghost" size="sm" onClick={exportOvnConfig}>导出配置</Button>
          <Button variant="primary" loading={toggling} onClick={handleToggle}>
            {status.enabled ? '停止服务' : '启动服务'}
          </Button>
        </div>
      </div>

      <div className="glass-panel p-4 mb-4">
        <div className="flex items-center gap-2 mb-2">
          <Badge variant={status.enabled ? 'success' : 'default'}>{status.enabled ? '运行中' : '已停止'}</Badge>
        </div>
        <div className="grid grid-cols-1 sm:grid-cols-3 gap-4 text-sm">
          <div><span className="text-[var(--color-text-tertiary)]">客户端数：</span><span className="font-semibold">{status.clients}</span></div>
          <div><span className="text-[var(--color-text-tertiary)]">端口：</span><span className="font-mono">{status.port}</span></div>
          <div><span className="text-[var(--color-text-tertiary)]">协议：</span><span className="font-mono">{status.protocol?.toUpperCase() || '—'}</span></div>
        </div>
      </div>
    </div>
  )
}
