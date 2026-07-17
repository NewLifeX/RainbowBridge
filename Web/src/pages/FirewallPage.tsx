import { useEffect, useState, useCallback } from 'react'
import { Button, Badge } from '@/components/atoms'
import { DataTable, type DataColumn } from '@/components/common/DataTable'
import { Modal } from '@/components/common/Modal'
import { showToast } from '@/stores/toastStore'
import {
  getFirewallRules,
  addFirewallRule,
  deleteFirewallRule,
  saveFirewallRules,
  type FirewallRule,
} from '@/lib/api'

const KIND_OPTIONS = [
  { value: '0', label: '端口转发' },
  { value: '1', label: 'DMZ' },
  { value: '2', label: '自定义' },
]

const PROTOCOL_OPTIONS = [
  { value: 'TCP', label: 'TCP' },
  { value: 'UDP', label: 'UDP' },
  { value: 'TCP/UDP', label: 'TCP/UDP' },
  { value: 'ICMP', label: 'ICMP' },
]

const EMPTY_FORM = { kind: 0, protocol: 'TCP', extPort: 0, intIP: '', intPort: 0, enable: true }

export function FirewallPage() {
  const [rules, setRules] = useState<FirewallRule[]>([])
  const [loading, setLoading] = useState(true)
  const [showModal, setShowModal] = useState(false)
  const [form, setForm] = useState(EMPTY_FORM)

  const fetchData = useCallback(async () => {
    setLoading(true)
    try { setRules(await getFirewallRules()) } catch { /* 静默 */ }
    setLoading(false)
  }, [])

  useEffect(() => { fetchData() }, [fetchData])

  const openAdd = () => { setForm(EMPTY_FORM); setShowModal(true) }

  const handleSave = async () => {
    if (!form.intIP) { showToast('warning', '请输入内网 IP'); return }
    if (!form.extPort) { showToast('warning', '请输入外部端口'); return }
    try {
      await addFirewallRule(form as FirewallRule)
      showToast('success', '规则已添加')
      setShowModal(false)
      await fetchData()
    } catch { showToast('error', '添加失败') }
  }

  const handleDelete = async (id: number) => {
    try { await deleteFirewallRule(id); showToast('success', '已删除'); await fetchData() }
    catch { showToast('error', '删除失败') }
  }

  const handleSaveAll = async () => {
    try { await saveFirewallRules(); showToast('success', '规则已持久化') }
    catch { showToast('error', '持久化失败') }
  }

  const columns: DataColumn<FirewallRule>[] = [
    {
      key: 'kind', label: '类型', sortable: true,
      render: (r) => <Badge variant="primary">{KIND_OPTIONS[r.kind]?.label || `类型${r.kind}`}</Badge>,
    },
    { key: 'protocol', label: '协议', sortable: true },
    { key: 'extPort', label: '外部端口' },
    { key: 'intIP', label: '内网 IP', render: (r) => `${r.intIP}:${r.intPort}` },
    {
      key: 'enable', label: '状态', sortable: true,
      render: (r) => <Badge variant={r.enable ? 'success' : 'default'}>{r.enable ? '启用' : '禁用'}</Badge>,
    },
    {
      key: 'actions', label: '操作',
      render: (r) => (
        <Button variant="ghost" size="sm" onClick={() => handleDelete(r.id)}>删除</Button>
      ),
    },
  ]

  return (
    <div>
      <div className="flex items-center justify-between mb-4">
        <h1 className="text-lg font-bold text-[var(--color-text-primary)]">防火墙规则</h1>
        <div className="flex gap-2">
          <Button variant="soft" size="sm" onClick={handleSaveAll}>保存到系统</Button>
          <Button variant="primary" size="sm" onClick={openAdd}>新增规则</Button>
        </div>
      </div>
      <DataTable
        data={rules}
        columns={columns}
        rowKey={(r) => r.id}
        searchFields={['protocol', 'intIP']}
        searchPlaceholder="搜索协议 / IP…"
        loading={loading}
        emptyText="暂无规则"
      />

      <Modal
        open={showModal}
        onClose={() => setShowModal(false)}
        title="新增防火墙规则"
      >
        <div className="space-y-4">
          <div>
            <label className="block text-sm font-medium mb-1">类型</label>
            <select
              className="w-full px-3 py-2 rounded-lg border border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-sm"
              value={String(form.kind)}
              onChange={(e) => setForm({ ...form, kind: Number(e.target.value) })}
            >
              {KIND_OPTIONS.map((o) => <option key={o.value} value={o.value}>{o.label}</option>)}
            </select>
          </div>
          <div>
            <label className="block text-sm font-medium mb-1">协议</label>
            <select
              className="w-full px-3 py-2 rounded-lg border border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-sm"
              value={form.protocol}
              onChange={(e) => setForm({ ...form, protocol: e.target.value })}
            >
              {PROTOCOL_OPTIONS.map((o) => <option key={o.value} value={o.value}>{o.label}</option>)}
            </select>
          </div>
          <div>
            <label className="block text-sm font-medium mb-1">外部端口</label>
            <input
              type="number"
              className="w-full px-3 py-2 rounded-lg border border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-sm"
              value={form.extPort || ''}
              onChange={(e) => setForm({ ...form, extPort: Number(e.target.value) })}
              placeholder="8080"
            />
          </div>
          <div>
            <label className="block text-sm font-medium mb-1">内网 IP</label>
            <input
              className="w-full px-3 py-2 rounded-lg border border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-sm"
              value={form.intIP}
              onChange={(e) => setForm({ ...form, intIP: e.target.value })}
              placeholder="192.168.1.100"
            />
          </div>
          <div>
            <label className="block text-sm font-medium mb-1">内网端口</label>
            <input
              type="number"
              className="w-full px-3 py-2 rounded-lg border border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-sm"
              value={form.intPort || ''}
              onChange={(e) => setForm({ ...form, intPort: Number(e.target.value) })}
              placeholder="80"
            />
          </div>
          <div className="flex justify-end gap-2 pt-2">
            <Button variant="ghost" onClick={() => setShowModal(false)}>取消</Button>
            <Button variant="primary" onClick={handleSave}>添加</Button>
          </div>
        </div>
      </Modal>
    </div>
  )
}
