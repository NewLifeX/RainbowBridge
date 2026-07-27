import { useEffect, useState } from 'react'
import { Button, Badge } from '@/components/atoms'
import { DataTable, type DataColumn } from '@/components/common/DataTable'
import { Modal } from '@/components/common/Modal'
import { EmptyState } from '@/components/common'
import { showToast } from '@/stores/toastStore'
import { getVlans, addVlan, deleteVlan, type VlanInfo } from '@/lib/api'

const EMPTY = { vlanId: 1, parentInterface: '', ip: '', netmask: '255.255.255.0' }

/** VLAN 管理页面。创建/删除 802.1Q VLAN 子接口 */
export function VlanPage() {
  const [vlans, setVlans] = useState<VlanInfo[]>([])
  const [loading, setLoading] = useState(true)
  const [showAdd, setShowAdd] = useState(false)
  const [form, setForm] = useState(EMPTY)

  const fetch = async () => {
    try { const resp = await getVlans(); setVlans(resp.data) } catch { /* */ }
    setLoading(false)
  }
  useEffect(() => { fetch() }, [])

  const handleAdd = async () => {
    if (!form.parentInterface) { showToast('warning', '请填写父接口'); return }
    try { await addVlan(form); showToast('success', 'VLAN 已创建'); setShowAdd(false); setForm(EMPTY); await fetch() }
    catch { showToast('error', '创建失败') }
  }
  const handleDelete = async (id: number) => {
    try { await deleteVlan(id); showToast('success', '已删除'); await fetch() }
    catch { showToast('error', '删除失败') }
  }

  const cols: DataColumn<VlanInfo>[] = [
    { key: 'vlanId', label: 'VLAN ID', sortable: true },
    { key: 'parentInterface', label: '父接口' },
    { key: 'ip', label: 'IP 地址', render: r => <span className="font-mono text-xs">{r.ip || '—'}</span> },
    { key: 'netmask', label: '子网掩码' },
    { key: 'enable', label: '状态', render: r => <Badge variant={r.enable ? 'success' : 'default'}>{r.enable ? '启用' : '禁用'}</Badge> },
    { key: 'actions', label: '操作', render: r => <Button variant="ghost" size="sm" onClick={() => handleDelete(r.id)}>删除</Button> },
  ]

  if (loading) return null
  return (
    <div className="animate-fade-in">
      <div className="flex items-center justify-between mb-4">
        <h1 className="text-lg font-bold text-[var(--color-text-primary)]">VLAN 管理</h1>
        <Button variant="primary" size="sm" onClick={() => setShowAdd(true)}>+ 新建 VLAN</Button>
      </div>
      {vlans.length === 0 ? <EmptyState preset="no-data" title="暂无 VLAN" description="点击上方按钮创建第一个 VLAN" /> : <DataTable columns={cols} data={vlans} />}
      <Modal open={showAdd} onClose={() => setShowAdd(false)} title="新建 VLAN">
        <div className="space-y-3">
          <div><label className="text-xs text-[var(--color-text-secondary)]">VLAN ID</label><input type="number" className="input" value={form.vlanId} onChange={e => setForm({ ...form, vlanId: +e.target.value })} /></div>
          <div><label className="text-xs text-[var(--color-text-secondary)]">父接口 (如 eth0)</label><input className="input" value={form.parentInterface} onChange={e => setForm({ ...form, parentInterface: e.target.value })} /></div>
          <div><label className="text-xs text-[var(--color-text-secondary)]">IP 地址</label><input className="input" value={form.ip} onChange={e => setForm({ ...form, ip: e.target.value })} /></div>
          <div><label className="text-xs text-[var(--color-text-secondary)]">子网掩码</label><input className="input" value={form.netmask} onChange={e => setForm({ ...form, netmask: e.target.value })} /></div>
          <Button variant="primary" className="w-full" onClick={handleAdd}>创建</Button>
        </div>
      </Modal>
    </div>
  )
}
