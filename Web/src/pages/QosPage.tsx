import { useEffect, useState } from 'react'
import { Button, Badge } from '@/components/atoms'
import { DataTable, type DataColumn } from '@/components/common/DataTable'
import { Modal } from '@/components/common/Modal'
import { EmptyState } from '@/components/common'
import { showToast } from '@/stores/toastStore'
import { getQosRules, addQosRule, updateQosRule, deleteQosRule, type QosRule } from '@/lib/api'

const EMPTY: Partial<QosRule> = { name: '', interface: '', direction: 'upload', srcIP: '', bandwidthUp: 1024, bandwidthDown: 1024, queueType: 'fq_codel', priority: 10, enable: true }

/** QoS 流量整形管理页面。限速规则 CRUD */
export function QosPage() {
  const [rules, setRules] = useState<QosRule[]>([])
  const [loading, setLoading] = useState(true)
  const [showModal, setShowModal] = useState(false)
  const [editing, setEditing] = useState<QosRule | null>(null)
  const [form, setForm] = useState(EMPTY)

  const fetch = async () => { try { const resp = await getQosRules(); setRules(resp.data) } catch { /* */ }; setLoading(false) }
  useEffect(() => { fetch() }, [])

  const openAdd = () => { setEditing(null); setForm(EMPTY); setShowModal(true) }
  const openEdit = (r: QosRule) => { setEditing(r); setForm({ name: r.name, interface: r.interface, direction: r.direction, srcIP: r.srcIP, dstIP: r.dstIP, bandwidthUp: r.bandwidthUp, bandwidthDown: r.bandwidthDown, queueType: r.queueType, priority: r.priority, enable: r.enable }); setShowModal(true) }

  const handleSave = async () => {
    if (!form.name) { showToast('warning', '请输入规则名称'); return }
    try {
      if (editing) { await updateQosRule(editing.id, form); showToast('success', '已更新') }
      else { await addQosRule(form); showToast('success', '已添加') }
      setShowModal(false); await fetch()
    } catch { showToast('error', '操作失败') }
  }
  const handleDelete = async (id: number) => { try { await deleteQosRule(id); showToast('success', '已删除'); await fetch() } catch { showToast('error', '删除失败') } }

  const cols: DataColumn<QosRule>[] = [
    { key: 'name', label: '名称' },
    { key: 'interface', label: '接口' },
    { key: 'bandwidthUp', label: '上行(Kbps)', sortable: true },
    { key: 'bandwidthDown', label: '下行(Kbps)', sortable: true },
    { key: 'queueType', label: '算法' },
    { key: 'enable', label: '状态', render: r => <Badge variant={r.enable ? 'success' : 'default'}>{r.enable ? '启用' : '禁用'}</Badge> },
    { key: 'actions', label: '操作', render: r => <><Button variant="ghost" size="sm" onClick={() => openEdit(r)}>编辑</Button><Button variant="ghost" size="sm" onClick={() => handleDelete(r.id)}>删除</Button></> },
  ]

  if (loading) return null
  return (
    <div className="animate-fade-in">
      <div className="flex items-center justify-between mb-4">
        <h1 className="text-lg font-bold text-[var(--color-text-primary)]">QoS 流量整形</h1>
        <Button variant="primary" size="sm" onClick={openAdd}>+ 新增规则</Button>
      </div>
      {rules.length === 0 ? <EmptyState preset="no-data" title="暂无 QoS 规则" /> : <DataTable columns={cols} data={rules} />}
      <Modal open={showModal} onClose={() => setShowModal(false)} title={editing ? '编辑规则' : '新增规则'}>
        <div className="space-y-3">
          <div><label className="text-xs text-[var(--color-text-secondary)]">规则名称</label><input className="input" value={form.name || ''} onChange={e => setForm({ ...form, name: e.target.value })} /></div>
          <div className="grid grid-cols-2 gap-2">
            <div><label className="text-xs text-[var(--color-text-secondary)]">上行 (Kbps)</label><input type="number" className="input" value={form.bandwidthUp} onChange={e => setForm({ ...form, bandwidthUp: +e.target.value })} /></div>
            <div><label className="text-xs text-[var(--color-text-secondary)]">下行 (Kbps)</label><input type="number" className="input" value={form.bandwidthDown} onChange={e => setForm({ ...form, bandwidthDown: +e.target.value })} /></div>
          </div>
          <div><label className="text-xs text-[var(--color-text-secondary)]">源 IP（可选，留空=全部）</label><input className="input" value={form.srcIP || ''} onChange={e => setForm({ ...form, srcIP: e.target.value })} /></div>
          <Button variant="primary" className="w-full" onClick={handleSave}>{editing ? '保存' : '创建'}</Button>
        </div>
      </Modal>
    </div>
  )
}
