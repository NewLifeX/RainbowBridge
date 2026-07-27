import { useEffect, useState } from 'react'
import { Button, Badge } from '@/components/atoms'
import { DataTable, type DataColumn } from '@/components/common/DataTable'
import { Modal } from '@/components/common/Modal'
import { EmptyState } from '@/components/common'
import { showToast } from '@/stores/toastStore'
import { getStaticRoutes, addStaticRoute, deleteStaticRoute, type StaticRoute } from '@/lib/api'

const EMPTY = { network: '', gateway: '', interface: '', metric: 0 }

/** 静态路由管理页面。IPv4/IPv6 静态路由 CRUD */
export function StaticRoutePage() {
  const [routes, setRoutes] = useState<StaticRoute[]>([])
  const [loading, setLoading] = useState(true)
  const [showAdd, setShowAdd] = useState(false)
  const [form, setForm] = useState(EMPTY)

  const fetch = async () => {
    try { const resp = await getStaticRoutes(); setRoutes(resp.data) } catch { /* */ }
    setLoading(false)
  }
  useEffect(() => { fetch() }, [])

  const handleAdd = async () => {
    if (!form.network || !form.gateway) { showToast('warning', '请填写目标网络和网关'); return }
    try { await addStaticRoute(form); showToast('success', '路由已添加'); setShowAdd(false); setForm(EMPTY); await fetch() }
    catch { showToast('error', '添加失败') }
  }
  const handleDelete = async (id: number) => {
    try { await deleteStaticRoute(id); showToast('success', '已删除'); await fetch() }
    catch { showToast('error', '删除失败') }
  }

  const cols: DataColumn<StaticRoute>[] = [
    { key: 'network', label: '目标网络', render: r => <span className="font-mono text-xs">{r.network}</span> },
    { key: 'gateway', label: '网关', render: r => <span className="font-mono text-xs">{r.gateway}</span> },
    { key: 'interface', label: '接口' },
    { key: 'metric', label: 'Metric', sortable: true },
    { key: 'enable', label: '状态', render: r => <Badge variant={r.enable ? 'success' : 'default'}>{r.enable ? '启用' : '禁用'}</Badge> },
    { key: 'actions', label: '操作', render: r => <Button variant="ghost" size="sm" onClick={() => handleDelete(r.id)}>删除</Button> },
  ]

  if (loading) return null
  return (
    <div className="animate-fade-in">
      <div className="flex items-center justify-between mb-4">
        <h1 className="text-lg font-bold text-[var(--color-text-primary)]">静态路由</h1>
        <Button variant="primary" size="sm" onClick={() => setShowAdd(true)}>+ 添加路由</Button>
      </div>
      {routes.length === 0 ? <EmptyState preset="no-data" title="暂无静态路由" description="点击上方按钮添加第一条路由" /> : <DataTable columns={cols} data={routes} />}
      <Modal open={showAdd} onClose={() => setShowAdd(false)} title="添加静态路由">
        <div className="space-y-3">
          <div><label className="text-xs text-[var(--color-text-secondary)]">目标网络 (如 192.168.2.0/24)</label><input className="input" value={form.network} onChange={e => setForm({ ...form, network: e.target.value })} /></div>
          <div><label className="text-xs text-[var(--color-text-secondary)]">网关</label><input className="input" value={form.gateway} onChange={e => setForm({ ...form, gateway: e.target.value })} /></div>
          <div><label className="text-xs text-[var(--color-text-secondary)]">出口接口</label><input className="input" value={form.interface} onChange={e => setForm({ ...form, interface: e.target.value })} /></div>
          <div><label className="text-xs text-[var(--color-text-secondary)]">Metric</label><input type="number" className="input" value={form.metric} onChange={e => setForm({ ...form, metric: +e.target.value })} /></div>
          <Button variant="primary" className="w-full" onClick={handleAdd}>添加</Button>
        </div>
      </Modal>
    </div>
  )
}
