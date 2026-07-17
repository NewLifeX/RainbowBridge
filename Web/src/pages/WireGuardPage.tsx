import { useEffect, useState } from 'react'
import { Button, Badge } from '@/components/atoms'
import { EmptyState } from '@/components/common'
import { showToast } from '@/stores/toastStore'
import { getWireGuardStatus, toggleWireGuard, type WireGuardStatus, type WireGuardPeer } from '@/lib/api'

/** WireGuard VPN 管理页面。服务启停、密钥信息、Peer 列表 */
export function WireGuardPage() {
  const [status, setStatus] = useState<WireGuardStatus | null>(null)
  const [loading, setLoading] = useState(true)
  const [toggling, setToggling] = useState(false)

  const fetch = async () => {
    try { setStatus(await getWireGuardStatus()) } catch { /* */ }
    setLoading(false)
  }
  useEffect(() => { fetch() }, [])

  const handleToggle = async () => {
    if (!status) return
    setToggling(true)
    try { await toggleWireGuard(!status.enabled); showToast('success', status.enabled ? '已停止' : '已启动'); await fetch() }
    catch { showToast('error', '操作失败') }
    setToggling(false)
  }

  if (loading) return null
  if (!status) return <EmptyState preset="error" title="加载失败" />

  return (
    <div className="animate-fade-in">
      <div className="flex items-center justify-between mb-4">
        <h1 className="text-lg font-bold text-[var(--color-text-primary)]">WireGuard VPN</h1>
        <Button variant="primary" loading={toggling} onClick={handleToggle}>
          {status.enabled ? '停止服务' : '启动服务'}
        </Button>
      </div>

      <div className="glass-panel p-4 mb-4">
        <div className="flex items-center gap-2 mb-2">
          <Badge variant={status.enabled ? 'success' : 'default'}>{status.enabled ? '运行中' : '已停止'}</Badge>
        </div>
        <div className="grid grid-cols-1 sm:grid-cols-2 gap-2 text-sm">
          <div><span className="text-[var(--color-text-tertiary)]">接口：</span><span className="font-mono">{status.interface || '—'}</span></div>
          <div><span className="text-[var(--color-text-tertiary)]">端口：</span><span className="font-mono">{status.listenPort}</span></div>
          <div className="col-span-full"><span className="text-[var(--color-text-tertiary)]">公钥：</span><span className="font-mono text-xs break-all">{status.publicKey || '—'}</span></div>
        </div>
      </div>

      {status.peers.length > 0 && (
        <>
          <h2 className="text-sm font-semibold text-[var(--color-text-primary)] mb-2">已连接 Peer ({status.peers.length})</h2>
          {status.peers.map((p, i) => <PeerCard key={i} peer={p} />)}
        </>
      )}
    </div>
  )
}

function PeerCard({ peer }: { peer: WireGuardPeer }) {
  const fmtBytes = (b: number) => b > 1_000_000_000 ? `${(b / 1e9).toFixed(1)} GB` : b > 1_000_000 ? `${(b / 1e6).toFixed(1)} MB` : `${(b / 1e3).toFixed(1)} KB`
  return (
    <div className="glass-panel p-3 mb-2">
      <div className="text-xs font-mono break-all text-[var(--color-text-secondary)] mb-1">{peer.publicKey?.slice(0, 16)}…</div>
      <div className="grid grid-cols-2 sm:grid-cols-4 gap-2 text-xs">
        <div><span className="text-[var(--color-text-tertiary)]">端点：</span>{peer.endpoint || '—'}</div>
        <div><span className="text-[var(--color-text-tertiary)]">上次握手：</span>{peer.latestHandshake || '—'}</div>
        <div><span className="text-[var(--color-text-tertiary)]">接收：</span>{fmtBytes(peer.transferRx)}</div>
        <div><span className="text-[var(--color-text-tertiary)]">发送：</span>{fmtBytes(peer.transferTx)}</div>
      </div>
    </div>
  )
}
